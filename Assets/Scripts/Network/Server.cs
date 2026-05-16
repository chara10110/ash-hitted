using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class Server : MonoBehaviour
{
    [SerializeField] private int _port = 8888;

    private TcpListener _listener;
    private Thread _listenThread;
    private readonly List<ClientConnection> _clients = new List<ClientConnection>();
    private readonly object _lock = new object();
    private int _nextClientId;

    private AccountManager _accountManager;
    private GameManager _gameManager;
    private readonly ConcurrentQueue<Action> _mainThreadActions = new ConcurrentQueue<Action>();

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

    private void Update()
    {
        while (_mainThreadActions.TryDequeue(out var action))
        {
            action?.Invoke();
        }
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
            _mainThreadActions.Enqueue(() => OnServerStarted?.Invoke());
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
        }

        _listenThread?.Join(1000);
        _listener = null;

        Debug.Log("[Server] Stopped");
        _mainThreadActions.Enqueue(() => OnServerStopped?.Invoke());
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
                _mainThreadActions.Enqueue(() => OnClientConnected?.Invoke(clientId));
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

        var connection = GetConnectionById(connectionId);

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
            case NetworkMessage.TYPE_GAME_START_REQUEST:
            case NetworkMessage.TYPE_GAME_INITIAL_SELECT:
            case NetworkMessage.TYPE_GAME_PLAY_CARD:
            case NetworkMessage.TYPE_GAME_CONFIRM_PLAY:
            case NetworkMessage.TYPE_GAME_END_TURN:
                _gameManager.HandleGameMessage(connection, message);
                break;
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
        var success = _accountManager.Login(message.account, message.password, connection, out var playerAccount, out var error);

        if (success)
        {
            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_LOGIN_RESULT,
                success = true,
                msg = "登录成功",
                playerId = playerAccount.playerId,
                playerName = playerAccount.playerName
            };
            connection.Send(JsonUtility.ToJson(reply));

            _mainThreadActions.Enqueue(() => OnPlayerLogin?.Invoke(playerAccount.playerId, playerAccount.playerName));
            BroadcastPlayerJoined(playerAccount);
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

    private void HandleChat(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn) return;

        var playerName = connection.AccountName;

        _mainThreadActions.Enqueue(() => OnChatReceived?.Invoke(connection.PlayerId, playerName, message.content));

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
                maxPlayers = room.maxPlayers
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
            if (!_rooms.TryGetValue(message.roomId, out var room))
            {
                SendRoomResult(connection, NetworkMessage.TYPE_JOIN_ROOM_RESULT, false, "房间不存在");
                return;
            }

            if (!room.AddPlayer(connection))
            {
                SendRoomResult(connection, NetworkMessage.TYPE_JOIN_ROOM_RESULT, false, "房间已满");
                return;
            }

            connection.SetRoomId(room.roomId);

            var reply = new NetworkMessage
            {
                type = NetworkMessage.TYPE_JOIN_ROOM_RESULT,
                success = true,
                msg = "加入成功",
                roomId = room.roomId,
                roomName = room.roomName,
                hostName = room.hostName,
                playerCount = room.GetPlayerCount(),
                maxPlayers = room.maxPlayers
            };
            connection.Send(JsonUtility.ToJson(reply));

            BroadcastRoomUpdate(room);
            BroadcastRoomList();
        }
    }

    private void HandleLeaveRoom(ClientConnection connection)
    {
        LeaveCurrentRoom(connection);
        BroadcastRoomList();
    }

    private void HandleSpectateRoom(ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn) return;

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
        SendRoomList(connection);
    }

    private void LeaveCurrentRoom(ClientConnection connection)
    {
        if (!connection.HasRoomId) return;

        lock (_roomLock)
        {
            var roomId = connection.RoomId;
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
        ClientConnection disconnected;
        lock (_lock)
        {
            disconnected = _clients.Find(c => c.Id == connectionId);
            _clients.RemoveAll(c => c.Id == connectionId);
        }

        if (disconnected != null)
        {
            LeaveCurrentRoom(disconnected);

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

                _mainThreadActions.Enqueue(() => OnPlayerLogout?.Invoke(playerId, playerName));
            }

            Debug.Log($"[Server] Client {connectionId} disconnected");
            _mainThreadActions.Enqueue(() => OnClientDisconnected?.Invoke(connectionId));

            BroadcastRoomList();
        }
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

    public Server.Room GetRoom(int roomId)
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

    [Serializable]
    public class RoomListWrapper
    {
        public List<RoomInfo> rooms;
    }

    [Serializable]
    private class RoomUpdateData
    {
        public List<string> playerNames;
        public List<string> spectatorNames;
    }

    public class Room
    {
        public int roomId;
        public string roomName;
        public string hostName;
        public int maxPlayers = 4;
        private readonly List<ClientConnection> _players = new List<ClientConnection>();
        private readonly List<ClientConnection> _spectators = new List<ClientConnection>();

        public Room(int roomId, string roomName, ClientConnection host)
        {
            this.roomId = roomId;
            this.roomName = roomName;
            this.hostName = host.AccountName;
            _players.Add(host);
        }

        public bool AddPlayer(ClientConnection connection)
        {
            if (_players.Count >= maxPlayers) return false;
            _players.RemoveAll(p => p == null || p.AccountName == connection.AccountName);
            _players.Add(connection);
            return true;
        }

        public void RemovePlayer(ClientConnection connection)
        {
            _players.RemoveAll(p => p.AccountName == connection.AccountName);
        }

        public void AddSpectator(ClientConnection connection)
        {
            _spectators.RemoveAll(s => s == null || s.AccountName == connection.AccountName);
            _spectators.Add(connection);
        }

        public void RemoveSpectator(ClientConnection connection)
        {
            _spectators.RemoveAll(s => s.AccountName == connection.AccountName);
        }

        public int GetPlayerCount() => _players.Count;
        public int GetSpectatorCount() => _spectators.Count;

        public List<int> GetPlayerIds()
        {
            var ids = new List<int>();
            foreach (var p in _players)
            {
                if (p != null && p.IsLoggedIn) ids.Add(p.PlayerId);
            }
            return ids;
        }

        public void AssignNewHost()
        {
            if (_players.Count > 0)
            {
                hostName = _players[0].AccountName;
            }
        }

        public RoomInfo ToInfo()
        {
            var playerNames = new List<string>();
            foreach (var p in _players)
            {
                if (p != null) playerNames.Add(p.AccountName);
            }

            var spectatorNames = new List<string>();
            foreach (var s in _spectators)
            {
                if (s != null) spectatorNames.Add(s.AccountName);
            }

            return new RoomInfo
            {
                roomId = roomId,
                roomName = roomName,
                hostName = hostName,
                playerCount = _players.Count,
                maxPlayers = maxPlayers,
                playerNames = playerNames,
                spectatorNames = spectatorNames
            };
        }
    }

    public class ClientConnection
    {
        public int Id { get; }
        public string AccountName { get; private set; }
        public int PlayerId { get; private set; }
        public bool IsLoggedIn { get; private set; }
        public int RoomId { get; private set; }
        public bool HasRoomId { get; private set; }

        private readonly TcpClient _tcpClient;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private bool _running;

        public event Action<int, string> OnMessageReceived;
        public event Action<int> OnDisconnected;

        public ClientConnection(int id, TcpClient tcpClient)
        {
            Id = id;
            _tcpClient = tcpClient;
            _stream = tcpClient.GetStream();
        }

        public void BindAccount(string accountName, int playerId)
        {
            AccountName = accountName;
            PlayerId = playerId;
            IsLoggedIn = true;
        }

        public void UnbindAccount()
        {
            AccountName = null;
            PlayerId = 0;
            IsLoggedIn = false;
        }

        public void SetRoomId(int roomId)
        {
            RoomId = roomId;
            HasRoomId = true;
        }

        public void ClearRoomId()
        {
            RoomId = 0;
            HasRoomId = false;
        }

        public void StartReceive()
        {
            _running = true;
            _receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true
            };
            _receiveThread.Start();
        }

        private void ReceiveLoop()
        {
            var buffer = new byte[4096];

            while (_running)
            {
                try
                {
                    var bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        break;
                    }

                    var message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    OnMessageReceived?.Invoke(Id, message);
                }
                catch
                {
                    break;
                }
            }

            Disconnect();
        }

        public void Send(string message)
        {
            try
            {
                if (!_tcpClient.Connected) return;
                var data = Encoding.UTF8.GetBytes(message);
                _stream.Write(data, 0, data.Length);
                _stream.Flush();
            }
            catch
            {
                Disconnect();
            }
        }

        public void Disconnect()
        {
            if (!_running) return;
            _running = false;

            try
            {
                _stream?.Close();
                _tcpClient?.Close();
            }
            catch { }

            _receiveThread?.Join(500);
            OnDisconnected?.Invoke(Id);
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
