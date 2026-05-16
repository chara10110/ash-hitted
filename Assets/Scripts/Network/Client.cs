using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class Client : MonoBehaviour
{
    [SerializeField] private string _serverIp = "127.0.0.1";
    [SerializeField] private int _port = 8888;

    private TcpClient _tcpClient;
    private NetworkStream _stream;
    private Thread _receiveThread;
    private bool _running;

    private readonly ConcurrentQueue<Action> _mainThreadActions = new ConcurrentQueue<Action>();

    public event Action OnConnected;
    public event Action OnDisconnected;
    public event Action<string> OnMessageReceived;
    public event Action<bool, string> OnRegisterResult;
    public event Action<bool, int, string, string> OnLoginResult;
    public event Action<int, string, string> OnChatBroadcast;
    public event Action<int, string> OnPlayerJoined;
    public event Action<int, string> OnPlayerLeft;

    public event Action<RoomInfo> OnCreateRoomResult;
    public event Action<bool, string, RoomInfo> OnJoinRoomResult;
    public event Action<bool, string, RoomInfo> OnSpectateRoomResult;
    public event Action<List<RoomInfo>> OnRoomListReceived;
    public event Action<RoomInfo> OnRoomUpdate;

    public event Action<InitialDrawInfo> OnGameInitialDraw;
    public event Action<ClientGameState> OnGameStart;
    public event Action<TurnStartInfo> OnGameTurnStart;
    public event Action<ConfirmRequestInfo> OnGameConfirmRequest;
    public event Action<ResolveInfo> OnGameResolve;
    public event Action<ClientGameState> OnGameStateUpdate;
    public event Action<GameEndInfo> OnGameEnd;

    public bool IsConnected { get; private set; }
    public bool IsLoggedIn { get; private set; }
    public int PlayerId { get; private set; }
    public string PlayerName { get; private set; }

    private void OnDestroy()
    {
        Disconnect();
    }

    private void Update()
    {
        while (_mainThreadActions.TryDequeue(out var action))
        {
            action?.Invoke();
        }
    }

    public void Connect()
    {
        Connect(_serverIp, _port);
    }

    public void Connect(string ip, int port)
    {
        if (IsConnected) return;

        _serverIp = ip;
        _port = port;

        try
        {
            _tcpClient = new TcpClient();
            _tcpClient.Connect(ip, port);

            if (!_tcpClient.Connected)
            {
                Debug.LogError($"[Client] Failed to connect to {ip}:{port}");
                return;
            }

            _stream = _tcpClient.GetStream();
            IsConnected = true;
            _running = true;

            _receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true
            };
            _receiveThread.Start();

            Debug.Log($"[Client] Connected to {ip}:{port}");
            _mainThreadActions.Enqueue(() => OnConnected?.Invoke());
        }
        catch (Exception e)
        {
            Debug.LogError($"[Client] Connection failed: {e.Message}");
        }
    }

    public void Register(string account, string password, string playerName)
    {
        if (!IsConnected) return;

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_REGISTER,
            account = account,
            password = password,
            playerName = playerName
        };
        SendJson(msg);
    }

    public void Login(string account, string password)
    {
        if (!IsConnected) return;

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_LOGIN,
            account = account,
            password = password
        };
        SendJson(msg);
    }

    public void SendChat(string content)
    {
        if (!IsConnected || !IsLoggedIn) return;

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_CHAT,
            content = content
        };
        SendJson(msg);
    }

    public void RequestRoomList()
    {
        if (!IsConnected) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_ROOM_LIST_REQUEST };
        SendJson(msg);
    }

    public void CreateRoom(string roomName)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_CREATE_ROOM,
            roomName = roomName
        };
        SendJson(msg);
    }

    public void JoinRoom(int roomId)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_JOIN_ROOM,
            roomId = roomId
        };
        SendJson(msg);
    }

    public void LeaveRoom()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_LEAVE_ROOM };
        SendJson(msg);
    }

    public void SpectateRoom(int roomId)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_SPECTATE_ROOM,
            roomId = roomId
        };
        SendJson(msg);
    }

    public void RequestGameStart()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_START_REQUEST };
        SendJson(msg);
    }

    public void SelectInitialHand(List<int> keptIndices)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var wrapper = new InitialSelectWrapper { keptIndices = keptIndices };
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_INITIAL_SELECT,
            data = JsonUtility.ToJson(wrapper)
        };
        SendJson(msg);
    }

    public void PlayCard(int handIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_PLAY_CARD,
            handIndex = handIndex
        };
        SendJson(msg);
    }

    public void ConfirmPlay()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_CONFIRM_PLAY };
        SendJson(msg);
    }

    public void EndTurn()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_END_TURN };
        SendJson(msg);
    }

    private void SendJson(NetworkMessage msg)
    {
        Send(JsonUtility.ToJson(msg));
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

                var rawJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                ProcessMessage(rawJson);
            }
            catch
            {
                break;
            }
        }

        DisconnectInternal();
    }

    private void ProcessMessage(string rawJson)
    {
        _mainThreadActions.Enqueue(() => OnMessageReceived?.Invoke(rawJson));

        NetworkMessage message;
        try
        {
            message = JsonUtility.FromJson<NetworkMessage>(rawJson);
            if (message == null || string.IsNullOrEmpty(message.type)) return;
        }
        catch
        {
            return;
        }

        switch (message.type)
        {
            case NetworkMessage.TYPE_REGISTER_RESULT:
                _mainThreadActions.Enqueue(() => OnRegisterResult?.Invoke(message.success, message.msg));
                break;

            case NetworkMessage.TYPE_LOGIN_RESULT:
                if (message.success)
                {
                    PlayerId = message.playerId;
                    PlayerName = message.playerName;
                    IsLoggedIn = true;
                }
                _mainThreadActions.Enqueue(() => OnLoginResult?.Invoke(message.success, message.playerId, message.playerName, message.msg));
                break;

            case NetworkMessage.TYPE_CHAT_BROADCAST:
                _mainThreadActions.Enqueue(() => OnChatBroadcast?.Invoke(message.playerId, message.playerName, message.content));
                break;

            case NetworkMessage.TYPE_PLAYER_JOINED:
                _mainThreadActions.Enqueue(() => OnPlayerJoined?.Invoke(message.playerId, message.playerName));
                break;

            case NetworkMessage.TYPE_PLAYER_LEFT:
                _mainThreadActions.Enqueue(() => OnPlayerLeft?.Invoke(message.playerId, message.playerName));
                break;

            case NetworkMessage.TYPE_CREATE_ROOM_RESULT:
                if (message.success)
                {
                    var roomInfo = new RoomInfo
                    {
                        roomId = message.roomId,
                        roomName = message.roomName,
                        hostName = message.hostName,
                        playerCount = message.playerCount,
                        maxPlayers = message.maxPlayers
                    };
                    _mainThreadActions.Enqueue(() => OnCreateRoomResult?.Invoke(roomInfo));
                }
                else
                {
                    _mainThreadActions.Enqueue(() => OnCreateRoomResult?.Invoke(null));
                }
                break;

            case NetworkMessage.TYPE_JOIN_ROOM_RESULT:
                if (message.success)
                {
                    var ri = new RoomInfo
                    {
                        roomId = message.roomId,
                        roomName = message.roomName,
                        hostName = message.hostName,
                        playerCount = message.playerCount,
                        maxPlayers = message.maxPlayers
                    };
                    _mainThreadActions.Enqueue(() => OnJoinRoomResult?.Invoke(true, message.msg, ri));
                }
                else
                {
                    _mainThreadActions.Enqueue(() => OnJoinRoomResult?.Invoke(false, message.msg, null));
                }
                break;

            case NetworkMessage.TYPE_SPECTATE_ROOM_RESULT:
                if (message.success)
                {
                    var sri = new RoomInfo
                    {
                        roomId = message.roomId,
                        roomName = message.roomName
                    };
                    _mainThreadActions.Enqueue(() => OnSpectateRoomResult?.Invoke(true, message.msg, sri));
                }
                else
                {
                    _mainThreadActions.Enqueue(() => OnSpectateRoomResult?.Invoke(false, message.msg, null));
                }
                break;

            case NetworkMessage.TYPE_ROOM_LIST_DATA:
                ParseRoomList(message.data);
                break;

            case NetworkMessage.TYPE_ROOM_UPDATE:
                ParseRoomUpdate(message);
                break;

            case NetworkMessage.TYPE_GAME_INITIAL_DRAW:
                ParseInitialDraw(message);
                break;
            case NetworkMessage.TYPE_GAME_START:
                ParseGameStart(message);
                break;
            case NetworkMessage.TYPE_GAME_TURN_START:
                ParseTurnStart(message);
                break;
            case NetworkMessage.TYPE_GAME_CONFIRM_REQUEST:
                ParseConfirmRequest(message);
                break;
            case NetworkMessage.TYPE_GAME_RESOLVE:
                ParseResolve(message);
                break;
            case NetworkMessage.TYPE_GAME_STATE_UPDATE:
                ParseStateUpdate(message);
                break;
            case NetworkMessage.TYPE_GAME_END:
                ParseGameEnd(message);
                break;
        }
    }

    private void ParseRoomList(string data)
    {
        if (string.IsNullOrEmpty(data)) return;
        try
        {
            var wrapper = JsonUtility.FromJson<RoomListWrapper>(data);
            _mainThreadActions.Enqueue(() => OnRoomListReceived?.Invoke(wrapper?.rooms ?? new List<RoomInfo>()));
        }
        catch (Exception e)
        {
            Debug.LogError($"[Client] Failed to parse room list: {e.Message}");
        }
    }

    private void ParseRoomUpdate(NetworkMessage message)
    {
        var info = new RoomInfo
        {
            roomId = message.roomId,
            roomName = message.roomName,
            hostName = message.hostName,
            playerCount = message.playerCount,
            maxPlayers = message.maxPlayers
        };

        if (!string.IsNullOrEmpty(message.data))
        {
            try
            {
                var updateData = JsonUtility.FromJson<RoomUpdateData>(message.data);
                info.playerNames = updateData?.playerNames ?? new List<string>();
                info.spectatorNames = updateData?.spectatorNames ?? new List<string>();
            }
            catch { }
        }

        _mainThreadActions.Enqueue(() => OnRoomUpdate?.Invoke(info));
    }

    [Serializable]
    private class RoomListWrapper
    {
        public List<RoomInfo> rooms;
    }

    [Serializable]
    private class RoomUpdateData
    {
        public List<string> playerNames;
        public List<string> spectatorNames;
    }

    [Serializable]
    private class InitialSelectWrapper
    {
        public List<int> keptIndices;
    }

    private void ParseInitialDraw(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<InitialDrawInfo>(message.data);
            _mainThreadActions.Enqueue(() => OnGameInitialDraw?.Invoke(info ?? new InitialDrawInfo()));
        }
        catch { }
    }

    private void ParseGameStart(NetworkMessage message)
    {
        try
        {
            var state = JsonUtility.FromJson<ClientGameState>(message.data);
            _mainThreadActions.Enqueue(() => OnGameStart?.Invoke(state ?? new ClientGameState()));
        }
        catch { }
    }

    private void ParseTurnStart(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<TurnStartInfo>(message.data);
            _mainThreadActions.Enqueue(() => OnGameTurnStart?.Invoke(info ?? new TurnStartInfo()));
        }
        catch { }
    }

    private void ParseConfirmRequest(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<ConfirmRequestInfo>(message.data);
            _mainThreadActions.Enqueue(() => OnGameConfirmRequest?.Invoke(info ?? new ConfirmRequestInfo()));
        }
        catch { }
    }

    private void ParseResolve(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<ResolveInfo>(message.data);
            _mainThreadActions.Enqueue(() => OnGameResolve?.Invoke(info ?? new ResolveInfo()));
        }
        catch { }
    }

    private void ParseStateUpdate(NetworkMessage message)
    {
        try
        {
            var state = JsonUtility.FromJson<ClientGameState>(message.data);
            _mainThreadActions.Enqueue(() => OnGameStateUpdate?.Invoke(state ?? new ClientGameState()));
        }
        catch { }
    }

    private void ParseGameEnd(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<GameEndInfo>(message.data);
            _mainThreadActions.Enqueue(() => OnGameEnd?.Invoke(info ?? new GameEndInfo()));
        }
        catch { }
    }

    public void Send(string rawData)
    {
        if (!IsConnected) return;

        try
        {
            var data = Encoding.UTF8.GetBytes(rawData);
            _stream.Write(data, 0, data.Length);
            _stream.Flush();
        }
        catch (Exception e)
        {
            Debug.LogError($"[Client] Send failed: {e.Message}");
            Disconnect();
        }
    }

    public void Disconnect()
    {
        if (!IsConnected) return;
        DisconnectInternal();
    }

    private void DisconnectInternal()
    {
        IsConnected = false;
        IsLoggedIn = false;
        _running = false;

        try
        {
            _stream?.Close();
            _tcpClient?.Close();
        }
        catch { }

        _receiveThread?.Join(500);

        Debug.Log("[Client] Disconnected");
        _mainThreadActions.Enqueue(() => OnDisconnected?.Invoke());
    }
}
