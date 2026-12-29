using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public partial class Server : MainThreadDispatcher
{
    [SerializeField] private int _port = 8888;

    private TcpListener _listener;
    private Thread _listenThread;
    private readonly List<ClientConnection> _clients = new List<ClientConnection>();
    private readonly object _lock = new object();
    private int _nextClientId;

    private Coroutine _heartbeatCoroutine;

    private AccountManager _accountManager;
    private GameManager _gameManager;

    private readonly Dictionary<int, Room> _rooms = new Dictionary<int, Room>();
    private readonly object _roomLock = new object();
    private int _nextRoomId = 1;

    public event Action OnServerStarted;
    public event Action OnServerStopped;
    public event Action<int> OnClientConnected;
    public event Action<int> OnClientDisconnected;
    public event Action<int, string> OnPlayerLogin;
    public event Action<int, string> OnPlayerLogout;
    public event Action<int, string, string> OnChatReceived;

    public bool IsRunning { get; private set; }
    public int Port { get => _port; set => _port = value; }
    public AccountManager AccountManager => _accountManager;

    private void Awake()
    {
        _accountManager = new AccountManager();
        _gameManager = new GameManager(this);
    }

    private void OnDestroy()
    {
        StopServer();
    }

    public void StartServer()
    {
        if (IsRunning) return;

        try
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            IsRunning = true;

            _listenThread = new Thread(ListenLoop)
            {
                IsBackground = true
            };
            _listenThread.Start();

            Debug.Log($"[Server] Started on port {_port}");
            EnqueueAction(() => OnServerStarted?.Invoke());
            _heartbeatCoroutine = StartCoroutine(HeartbeatLoop());
        }
        catch (Exception e)
        {
            Debug.LogError($"[Server] Failed to start: {e.Message}");
        }
    }

    public void StopServer()
    {
        if (!IsRunning) return;

        IsRunning = false;

        if (_heartbeatCoroutine != null)
        {
            StopCoroutine(_heartbeatCoroutine);
            _heartbeatCoroutine = null;
        }

        try
        {
            _listener?.Stop();
        }
        catch { }

        lock (_lock)
        {
            foreach (var client in _clients)
            {
                LeaveCurrentRoom(client);
                _accountManager.LogoutByConnection(client);
                client.Disconnect();
            }
            _clients.Clear();
            _rooms.Clear();
            _gameManager = new GameManager(this);
        }

        StopAllCoroutines();
        _listenThread?.Join(1000);
        _listener = null;

        Debug.Log("[Server] Stopped");
        EnqueueAction(() => OnServerStopped?.Invoke());
    }

    private void ListenLoop()
    {
        while (IsRunning)
        {
            try
            {
                var tcpClient = _listener.AcceptTcpClient();
                var connection = new ClientConnection(_nextClientId++, tcpClient);
                connection.OnMessageReceived += HandleClientMessage;
                connection.OnDisconnected += HandleClientDisconnected;

                lock (_lock)
                {
                    _clients.Add(connection);
                }

                connection.StartReceive();

                var clientId = connection.Id;
                Debug.Log($"[Server] Client {clientId} connected");
                EnqueueAction(() => OnClientConnected?.Invoke(clientId));
            }
            catch (SocketException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
        }
    }

    private void HandleClientMessage(int connectionId, string rawJson)
    {
        EnqueueAction(() => HandleClientMessageInternal(connectionId, rawJson));
    }

    private const int ResumeSeconds = 60;

    // Keep the logical connection (including its room, host role and ACK history)
    // alive. Only the current TCP socket may submit messages or signal a loss.
    private ClientConnection CurrentSession(int wireId)
    {
        lock (_lock)
            return _clients.Find(c => (c.Wire ?? c).Id == wireId);
    }

    private void Resume(ClientConnection incoming, string request)
    {
        string[] parts = request.Split(' ');
        ClientConnection session;
        lock (_lock)
            session = parts.Length == 3 ? _clients.Find(c => c.IsLoggedIn && c.Window?.Token == parts[1]) : null;
        if (session == null || session.Window.Overflow || session.ResumeUntil <= DateTime.UtcNow ||
            !long.TryParse(parts[2], out long received) || !session.Window.CanReplay(received))
        {
            incoming.WriteFrame("!expired");
            incoming.Disconnect();
            return;
        }

        bool wasOffline = session.ResumeUntil.HasValue;
        lock (_lock) _clients.Remove(incoming);
        session.Disconnect();
        session.Wire = incoming;
        session.ResumeUntil = null;
        session.UpdateLastActivityTime();
        incoming.WriteFrame("!ok " + session.Window.Received);
        session.Window.Replay(received, incoming.WriteFrame);
        if (wasOffline)
        {
            NotifyRoom(session, NetworkMessage.TYPE_PLAYER_JOINED);
            var room = GetRoom(session.RoomId);
            if (room != null) { BroadcastRoomUpdate(room); BroadcastReadyStatus(room); }
        }
        if (session.HasRoomId)
        {
            var room = GetRoom(session.RoomId);
            if (room != null && room.HasPlayer(session.PlayerId)) StartIfReady(room, session);
        }
    }

    private void NotifyRoom(ClientConnection client, string type)
    {
        if (!client.HasRoomId) return;
        var room = GetRoom(client.RoomId);
        if (room == null || !room.HasPlayer(client.PlayerId)) return;
        room.SendToPlayers(JsonUtility.ToJson(new NetworkMessage {
            type = type, playerId = client.PlayerId, playerName = client.AccountName
        }), client);
    }

    protected override void Update()
    {
        base.Update();
        if (!IsRunning) return;
        List<ClientConnection> expired = null;
        lock (_lock)
        {
            var now = DateTime.UtcNow;
            foreach (var c in _clients)
                if (c.ResumeUntil <= now)
                    (expired ?? (expired = new List<ClientConnection>())).Add(c);
        }
        if (expired != null)
            foreach (var c in expired) EndSession(c, "重连超时");
    }

    private void HandleClientMessageInternal(int connectionId, string rawJson)
    {
        var connection = CurrentSession(connectionId);
        if (connection == null || connection.ResumeUntil.HasValue) return;
        connection.UpdateLastActivityTime();
        if (connection.Window != null)
        {
            if (!connection.Window.Accept(rawJson, out var payload))
            {
                connection.Disconnect();
                return;
            }
            if (payload == null) return;
            rawJson = payload;
        }
        else if (!connection.IsLoggedIn && rawJson.StartsWith("!resume "))
        {
            Resume(connection, rawJson);
            return;
        }

        NetworkMessage message;
        try
        {
            message = JsonUtility.FromJson<NetworkMessage>(rawJson);
            if (message == null || string.IsNullOrEmpty(message.type)) return;
        }
        catch
        {
            SendError(connectionId, "消息格式错误");
            return;
        }


        if (message.type != NetworkMessage.TYPE_PONG)
            connection.UpdateUserActivity();

        try
        {
            switch (message.type)
            {
                case NetworkMessage.TYPE_REGISTER:
                    HandleRegister(connection, message);
                    break;
                case NetworkMessage.TYPE_LOGIN:
                    HandleLogin(connection, message);
                    break;
                case NetworkMessage.TYPE_CHAT:
                    HandleChat(connection, message);
                    break;
                case NetworkMessage.TYPE_CREATE_ROOM:
                    HandleCreateRoom(connection, message);
                    break;
                case NetworkMessage.TYPE_JOIN_ROOM:
                    HandleJoinRoom(connection, message);
                    break;
                case NetworkMessage.TYPE_LEAVE_ROOM:
                    HandleLeaveRoom(connection);
                    break;
                case NetworkMessage.TYPE_SPECTATE_ROOM:
                    HandleSpectateRoom(connection, message);
                    break;
                case NetworkMessage.TYPE_ROOM_LIST_REQUEST:
                    HandleRoomListRequest(connection);
                    break;
                case NetworkMessage.TYPE_PONG:
                    break;
                case NetworkMessage.TYPE_GAME_START_REQUEST:
                    HandleReady(connection, true);
                    break;
                case NetworkMessage.TYPE_AI_GAME_START:
                case NetworkMessage.TYPE_TUTORIAL_START:
                case NetworkMessage.TYPE_TUTORIAL_PROCEED:
                case NetworkMessage.TYPE_GAME_INITIAL_SELECT:
                case NetworkMessage.TYPE_GAME_PLAY_CARD:
                case NetworkMessage.TYPE_GAME_CONFIRM_PLAY:
                case NetworkMessage.TYPE_GAME_CHOICE_SELECT:
                case NetworkMessage.TYPE_GAME_RESPOND:
                case NetworkMessage.TYPE_GAME_END_TURN:
                case NetworkMessage.TYPE_GAME_DISCARD_SELECT:
                case NetworkMessage.TYPE_GAME_RESPONSE_ACK:
                case NetworkMessage.TYPE_GAME_RESOLVE_COMPLETE:
                case NetworkMessage.TYPE_GAME_SITUATION_SELECT:
                case NetworkMessage.TYPE_GAME_PROJECTION_SELECT:
                case NetworkMessage.TYPE_GAME_DIVINATION_SELECT:
                case NetworkMessage.TYPE_GAME_OPPONENT_HAND_SELECT:
                case NetworkMessage.TYPE_GAME_DECK_SELECT:
                case NetworkMessage.TYPE_GAME_FORFEIT:
                case NetworkMessage.TYPE_GAME_EFFECT_COMPLETE:
                case NetworkMessage.TYPE_GAME_TURN_BANNER_ACK:
                case NetworkMessage.TYPE_IRON_CONFIG:
                case NetworkMessage.TYPE_IRON_CONFIG_LOAD:
                case NetworkMessage.TYPE_CONFIG_INDEX_SELECT:
                _gameManager.HandleGameMessage(connection, message);
                break;
                case NetworkMessage.TYPE_CHANGE_NAME:
                HandleChangeName(connection, message);
                break;
                case NetworkMessage.TYPE_TUTORIAL_COMPLETE:
                HandleTutorialComplete(connection);
                break;
                case NetworkMessage.TYPE_READY:
                HandleReady(connection, true);
                break;
                case NetworkMessage.TYPE_UNREADY:
                HandleReady(connection, false);
                break;
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Server] Handler exception for message type={message.type} from client {connectionId}: {ex.Message}\n{ex.StackTrace}");
            try
            {
                var ack = new NetworkMessage { type = NetworkMessage.TYPE_ACK, seq = message.seq };
                connection.Send(JsonUtility.ToJson(ack));
            }
            catch { }
        }
    }

    private void HandleRegister(ClientConnection connection, NetworkMessage message)
    {
        var success = _accountManager.Register(message.account, message.password, message.playerName, out var error);

        var reply = new NetworkMessage
        {
            type = NetworkMessage.TYPE_REGISTER_RESULT,
            success = success,
            msg = success ? "注册成功" : error
        };
        connection.Send(JsonUtility.ToJson(reply));
    }

    private void HandleLogin(ClientConnection connection, NetworkMessage message)
    {
        if (connection.IsLoggedIn) return;
        var previous = string.IsNullOrEmpty(message.account) ? null : _accountManager.GetConnection(message.account);
        if (previous != null && previous != connection &&
            _accountManager.GetAccount(message.account)?.password == message.password)
        {
            if (previous.HasRoomId && _gameManager.HasGame(previous.RoomId))
            {
                connection.Send(JsonUtility.ToJson(new NetworkMessage {
                    type = NetworkMessage.TYPE_LOGIN_RESULT, msg = "原对局仍在进行，请使用原客户端重连或等待断线结算"
                }));
                return;
            }
            EndSession(previous, "账号重新登录");
        }
        var success = _accountManager.Login(message.account, message.password, connection, out var playerAccount, out var error);

        if (success)
        {
            var configsData = new IronConfigsData { configs = playerAccount.ironConfigs ?? new List<IronConfig>() };
            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_LOGIN_RESULT,
                success = true,
                msg = "登录成功",
                account = connection.AccountName,
                playerId = playerAccount.playerId,
                playerName = playerAccount.playerName,
                ironConfigsData = JsonUtility.ToJson(configsData),
                lastSelectedConfigIndex = playerAccount.lastSelectedConfigIndex,
                hasCompletedTutorial = playerAccount.hasCompletedTutorial
            };
            if (message.content == ReplayWindow.Version)
            {
                reply.content = Guid.NewGuid().ToString("N");
                connection.WriteFrame(JsonUtility.ToJson(reply));
                connection.Window = new ReplayWindow(reply.content);
            }
            else connection.Send(JsonUtility.ToJson(reply));

            EnqueueAction(() => OnPlayerLogin?.Invoke(playerAccount.playerId, playerAccount.playerName));
        }
        else
        {
            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_LOGIN_RESULT,
                success = false,
                msg = error
            };
            connection.Send(JsonUtility.ToJson(reply));
        }
    }

    private void HandleChangeName(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_CHANGE_NAME_RESULT,
                success = false,
                msg = "未登录"
            };
            connection.Send(JsonUtility.ToJson(reply));
            return;
        }

        string newName = message.playerName;
        bool success = _accountManager.ChangePlayerName(connection.AccountName, newName, out string error);

        var result = new NetworkMessage
        {
            type = NetworkMessage.TYPE_CHANGE_NAME_RESULT,
            success = success,
            playerName = success ? newName : null,
            msg = success ? "昵称修改成功" : error
        };
        connection.Send(JsonUtility.ToJson(result));
    }

    private void HandleTutorialComplete(ClientConnection connection)
    {
        if (!connection.IsLoggedIn) return;
        _accountManager.MarkTutorialComplete(connection.AccountName);

        if (connection.HasRoomId)
        {
            int roomId = connection.RoomId;
            if (_gameManager.IsTutorialGame(roomId))
            {
                _gameManager.RemoveGameByRoom(roomId);
                connection.ClearRoomId();
            }
        }
    }

    private void HandleReady(ClientConnection connection, bool ready)
    {
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        lock (_roomLock)
        {
            if (!_rooms.TryGetValue(connection.RoomId, out var room)) return;
            if (!room.HasPlayer(connection.PlayerId) || _gameManager.HasGame(connection.RoomId)) return;
            room.SetReady(connection.AccountName, ready);
            BroadcastReadyStatus(room);
            StartIfReady(room, connection);
        }
    }

    private void StartIfReady(Room room, ClientConnection connection)
    {
        if (room == null || !room.AreAllPlayersReady() || _gameManager.HasGame(room.roomId)) return;
        foreach (int id in room.GetPlayerIds())
            if (_accountManager.GetConnectionById(id)?.Connected != true) return;
        _gameManager.HandleGameMessage(connection, new NetworkMessage { type = NetworkMessage.TYPE_GAME_START_REQUEST });
    }

    private void BroadcastReadyStatus(Room room)
    {
        var status = room.GetReadyStatus();
        var data = new ReadyStatusData
        {
            playerNames = new List<string>(status.Keys),
            readyStates = new List<bool>(status.Values)
        };

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_READY_STATUS,
            data = JsonUtility.ToJson(data)
        };
        room.SendToPlayers(JsonUtility.ToJson(msg));
    }

    private void HandleChat(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn) return;

        var playerName = connection.AccountName;

        EnqueueAction(() => OnChatReceived?.Invoke(connection.PlayerId, playerName, message.content));

        var broadcast = new NetworkMessage
        {
            type = NetworkMessage.TYPE_CHAT_BROADCAST,
            playerId = connection.PlayerId,
            playerName = playerName,
            content = message.content
        };
        Broadcast(JsonUtility.ToJson(broadcast));
    }

    private void HandleCreateRoom(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn) return;

        if (connection.HasRoomId)
        {
            connection.Send(JsonUtility.ToJson(new NetworkMessage
            {
                type = NetworkMessage.TYPE_ERROR,
                msg = "已在房间中,无法创建新房间"
            }));
            return;
        }

        lock (_roomLock)
        {
            var roomName = string.IsNullOrEmpty(message.roomName)
                ? connection.AccountName + "的房间"
                : message.roomName;

            var room = new Room(_nextRoomId++, roomName, connection);
            _rooms[room.roomId] = room;
            connection.SetRoomId(room.roomId);

            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_CREATE_ROOM_RESULT,
                success = true,
                msg = "房间创建成功",
                roomId = room.roomId,
                roomName = roomName,
                hostName = connection.AccountName,
                playerCount = room.GetPlayerCount(),
                maxPlayers = room.maxPlayers,
                playerNames = room.GetPlayerNames()
            };
            connection.Send(JsonUtility.ToJson(reply));

            Debug.Log($"[Server] Room created: {roomName} (id={room.roomId})");
            BroadcastRoomList();
        }
    }

    private void HandleJoinRoom(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn) return;

        lock (_roomLock)
        {
            // Check for rejoin: player has an active game in this room
            bool isRejoinCandidate = _gameManager.HasGame(message.roomId) && _gameManager.IsPlayerInGame(message.roomId, connection.PlayerId);
            bool alreadyInRoom = connection.HasRoomId && connection.RoomId == message.roomId;
            bool roomExists = _rooms.TryGetValue(message.roomId, out var room);
            bool playerInRoom = roomExists && room.HasPlayer(connection.PlayerId);

            Debug.Log($"[Server] HandleJoinRoom: roomId={message.roomId}, playerId={connection.PlayerId}, " +
                $"isRejoinCandidate={isRejoinCandidate}, alreadyInRoom={alreadyInRoom}, " +
                $"HasRoomId={connection.HasRoomId}, roomExists={roomExists}, playerInRoom={playerInRoom}");

            // Case 1: Already in the same room with an active game → rejoin
            if (alreadyInRoom && isRejoinCandidate)
            {
                var rejoinDirectReply = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_JOIN_ROOM_RESULT,
                    success = true,
                    msg = "加入成功",
                    roomId = message.roomId,
                    roomName = room?.roomName ?? "",
                    hostName = room?.hostName ?? "",
                    playerCount = room?.GetPlayerCount() ?? 0,
                    maxPlayers = room?.maxPlayers ?? 0,
                    playerNames = room?.GetPlayerNames() ?? new List<string>(),
                    isRejoin = true
                };
                connection.Send(JsonUtility.ToJson(rejoinDirectReply));
                _gameManager.ResumeGameForPlayer(message.roomId, connection);
                return;
            }

            // Case 2: In a different room → reject
            if (connection.HasRoomId && !alreadyInRoom)
            {
                SendRoomResult(connection, NetworkMessage.TYPE_JOIN_ROOM_RESULT, false, "已在房间中,无法加入其他房间");
                return;
            }

            if (!roomExists)
            {
                SendRoomResult(connection, NetworkMessage.TYPE_JOIN_ROOM_RESULT, false, "房间不存在");
                return;
            }

            // Case 3: Has active game but not in room → rejoin
            if (isRejoinCandidate && !playerInRoom)
            {
                room.AddPlayer(connection);
                connection.SetRoomId(room.roomId);
                var rejoinReply = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_JOIN_ROOM_RESULT,
                    success = true,
                    msg = "加入成功",
                    roomId = room.roomId,
                    roomName = room.roomName,
                    hostName = room.hostName,
                    playerCount = room.GetPlayerCount(),
                    maxPlayers = room.maxPlayers,
                    playerNames = room.GetPlayerNames(),
                    isRejoin = true
                };
                connection.Send(JsonUtility.ToJson(rejoinReply));
                _gameManager.ResumeGameForPlayer(room.roomId, connection);

                var rejoinNotifyMsg = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_PLAYER_JOINED,
                    playerId = connection.PlayerId,
                    playerName = connection.AccountName
                };
                room.SendToPlayers(JsonUtility.ToJson(rejoinNotifyMsg), connection);
                BroadcastRoomList();
                return;
            }

            // Case 4: Normal join
            if (!room.AddPlayer(connection))
            {
                SendRoomResult(connection, NetworkMessage.TYPE_JOIN_ROOM_RESULT, false, "房间已满");
                return;
            }

            connection.SetRoomId(room.roomId);

            var isRejoin = _gameManager.HasGame(room.roomId) && _gameManager.IsPlayerInGame(room.roomId, connection.PlayerId);

            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_JOIN_ROOM_RESULT,
                success = true,
                msg = "加入成功",
                roomId = room.roomId,
                roomName = room.roomName,
                hostName = room.hostName,
                playerCount = room.GetPlayerCount(),
                maxPlayers = room.maxPlayers,
                playerNames = room.GetPlayerNames(),
                isRejoin = isRejoin
            };
            connection.Send(JsonUtility.ToJson(reply));

            if (isRejoin)
            {
                _gameManager.ResumeGameForPlayer(room.roomId, connection);
            }

            var joinMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_PLAYER_JOINED,
                playerId = connection.PlayerId,
                playerName = connection.AccountName
            };
            room.SendToPlayers(JsonUtility.ToJson(joinMsg), exclude: connection);

            BroadcastRoomUpdate(room);
            BroadcastRoomList();
        }
    }

    private void HandleLeaveRoom(ClientConnection connection)
    {
        NotifyRoom(connection, NetworkMessage.TYPE_PLAYER_LEFT);
        LeaveCurrentRoom(connection);
        BroadcastRoomList();
    }

    private void HandleSpectateRoom(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn) return;

        if (connection.HasRoomId)
        {
            SendRoomResult(connection, NetworkMessage.TYPE_SPECTATE_ROOM_RESULT, false, "已在房间中,无法观战其他房间");
            return;
        }

        lock (_roomLock)
        {
            if (!_rooms.TryGetValue(message.roomId, out var room))
            {
                SendRoomResult(connection, NetworkMessage.TYPE_SPECTATE_ROOM_RESULT, false, "房间不存在");
                return;
            }

            room.AddSpectator(connection);
            connection.SetRoomId(room.roomId);

            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_SPECTATE_ROOM_RESULT,
                success = true,
                msg = "观战中",
                roomId = room.roomId,
                roomName = room.roomName
            };
            connection.Send(JsonUtility.ToJson(reply));
        }
    }

    private void HandleRoomListRequest(ClientConnection connection)
    {
        if (connection == null) return;
        SendRoomList(connection);
    }

    private void LeaveCurrentRoom(ClientConnection connection, string reason = "主动退出")
    {
        if (!connection.HasRoomId) return;

        lock (_roomLock)
        {
            var roomId = connection.RoomId;
            if (IsRunning) _gameManager.Forfeit(roomId, connection.PlayerId, reason, false);
            if (_rooms.TryGetValue(roomId, out var room))
            {
                room.RemovePlayer(connection);
                room.RemoveSpectator(connection);

                if (room.GetPlayerCount() == 0 && room.GetSpectatorCount() == 0)
                {
                    _gameManager.RemoveGameByRoom(roomId);
                    _rooms.Remove(roomId);
                    Debug.Log($"[Server] Room {roomId} closed (empty)");
                }
                else
                {
                    if (room.hostName == connection.AccountName)
                    {
                        room.AssignNewHost();
                    }
                    BroadcastRoomUpdate(room);
                    BroadcastReadyStatus(room);
                }
            }

            connection.ClearRoomId();
        }
    }

    private void SendRoomResult(ClientConnection connection, string type, bool success, string msg)
    {
        var reply = new NetworkMessage
        {
            type = type,
            success = success,
            msg = msg
        };
        connection.Send(JsonUtility.ToJson(reply));
    }

    private void SendRoomList(ClientConnection connection)
    {
        var roomList = new List<RoomInfo>();
        lock (_roomLock)
        {
            foreach (var room in _rooms.Values)
            {
                roomList.Add(room.ToInfo());
            }
        }

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_ROOM_LIST_DATA,
            data = JsonUtility.ToJson(new RoomListWrapper { rooms = roomList })
        };
        connection.Send(JsonUtility.ToJson(msg));
    }

    private void BroadcastRoomList()
    {
        var roomList = new List<RoomInfo>();
        lock (_roomLock)
        {
            foreach (var room in _rooms.Values)
            {
                roomList.Add(room.ToInfo());
            }
        }

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_ROOM_LIST_DATA,
            data = JsonUtility.ToJson(new RoomListWrapper { rooms = roomList })
        };
        Broadcast(JsonUtility.ToJson(msg));
    }

    private void BroadcastRoomUpdate(Room room)
    {
        var info = room.ToInfo();
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_ROOM_UPDATE,
            roomId = info.roomId,
            roomName = info.roomName,
            hostName = info.hostName,
            playerCount = info.playerCount,
            maxPlayers = info.maxPlayers,
            data = JsonUtility.ToJson(new RoomUpdateData { playerNames = info.playerNames, spectatorNames = info.spectatorNames })
        };
        Broadcast(JsonUtility.ToJson(msg));
    }

    private void BroadcastPlayerJoined(PlayerAccount playerAccount)
    {
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_PLAYER_JOINED,
            playerId = playerAccount.playerId,
            playerName = playerAccount.playerName
        };
        Broadcast(JsonUtility.ToJson(msg));
    }

    private void HandleClientDisconnected(int connectionId)
    {
        EnqueueAction(() => HandleClientDisconnectedInternal(connectionId));
    }

    private void HandleClientDisconnectedInternal(int connectionId)
    {
        var disconnected = CurrentSession(connectionId);
        if (disconnected == null || disconnected.ResumeUntil.HasValue) return;
        if (disconnected.IsLoggedIn && disconnected.Window != null && !disconnected.Window.Overflow)
        {
            disconnected.ResumeUntil = DateTime.UtcNow.AddSeconds(ResumeSeconds);
            NotifyRoom(disconnected, NetworkMessage.TYPE_PLAYER_LEFT);
            return;
        }
        EndSession(disconnected, "连接断开");
    }

    private void EndSession(ClientConnection disconnected, string reason)
    {
        int connectionId = disconnected.Id;
        lock (_lock)
        {
            if (!_clients.Remove(disconnected)) return;
        }
        disconnected.Disconnect();
        _gameManager.ForgetConnection(connectionId);
        LeaveCurrentRoom(disconnected, reason);

        if (disconnected.IsLoggedIn)
        {
            var playerId = disconnected.PlayerId;
            var playerName = disconnected.AccountName;

            _accountManager.LogoutByConnection(disconnected);

            var msg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_PLAYER_LEFT,
                playerId = playerId,
                playerName = playerName
            };
            Broadcast(JsonUtility.ToJson(msg));

            EnqueueAction(() => OnPlayerLogout?.Invoke(playerId, playerName));
        }

        Debug.Log($"[Server] Client {connectionId} disconnected");
        EnqueueAction(() => OnClientDisconnected?.Invoke(connectionId));

        BroadcastRoomList();
    }

    private ClientConnection GetConnectionById(int connectionId)
    {
        lock (_lock)
        {
            return _clients.Find(c => c.Id == connectionId);
        }
    }

    private void SendError(int connectionId, string error)
    {
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_ERROR,
            msg = error
        };
        SendToClient(connectionId, JsonUtility.ToJson(msg));
    }

    public void SendToClient(int clientId, string jsonMessage)
    {
        var target = GetConnectionById(clientId);
        target?.Send(jsonMessage);
    }

    public void SendToClientById(int playerId, string jsonMessage)
    {
        var conn = _accountManager.GetConnectionById(playerId);
        conn?.Send(jsonMessage);
    }

    public Room GetRoom(int roomId)
    {
        lock (_roomLock)
        {
            _rooms.TryGetValue(roomId, out var room);
            return room;
        }
    }

    public void Broadcast(string jsonMessage)
    {
        lock (_lock)
        {
            foreach (var client in _clients)
            {
                client.Send(jsonMessage);
            }
        }
    }

    public int ClientCount
    {
        get
        {
            lock (_lock)
            {
                return _clients.Count;
            }
        }
    }

    public void SendToSpectators(int roomId, string jsonMessage)
    {
        lock (_roomLock)
        {
            if (!_rooms.TryGetValue(roomId, out var room)) return;
            var spectatorIds = room.GetSpectatorIds();
            foreach (var id in spectatorIds)
            {
                SendToClientById(id, jsonMessage);
            }
        }
    }

    private IEnumerator HeartbeatLoop()
    {
        var pingMsg = JsonUtility.ToJson(new NetworkMessage { type = NetworkMessage.TYPE_PING });
        var kickIdleMsg = JsonUtility.ToJson(new NetworkMessage { type = NetworkMessage.TYPE_KICK_IDLE, msg = "因长时间未操作,已断开连接" });

        while (IsRunning)
        {
            yield return new WaitForSeconds(5f);

            if (!IsRunning) yield break;

            List<ClientConnection> heartbeatDead = null;
            List<ClientConnection> idleKick = null;

            lock (_lock)
            {
                var now = DateTime.UtcNow;
                foreach (var client in _clients)
                {
                    if (!client.IsLoggedIn || client.ResumeUntil.HasValue)
                        continue;

                    if ((now - client.LastActivityTime).TotalSeconds > 15)
                    {
                        if (heartbeatDead == null)
                            heartbeatDead = new List<ClientConnection>();
                        heartbeatDead.Add(client);
                    }
                    else if ((now - client.LastUserActivityTime).TotalSeconds > 600)
                    {
                        if (idleKick == null)
                            idleKick = new List<ClientConnection>();
                        idleKick.Add(client);
                    }
                    else
                    {
                        client.Send(pingMsg);
                    }
                }
            }

            if (heartbeatDead != null)
            {
                foreach (var client in heartbeatDead)
                {
                    Debug.Log($"[Server] Client {client.Id} heartbeat timeout, disconnecting");
                    client.Disconnect();
                }
            }

            if (idleKick != null)
            {
                foreach (var client in idleKick)
                {
                    Debug.Log($"[Server] Client {client.Id} idle timeout, disconnecting");
                    client.Send(kickIdleMsg);
                    EndSession(client, "长时间未操作");
                }
            }
        }
    }


}

[Serializable]
public class RoomInfo
{
    public int roomId;
    public string roomName;
    public string hostName;
    public int playerCount;
    public int maxPlayers;
    public List<string> playerNames;
    public List<string> spectatorNames;
}
