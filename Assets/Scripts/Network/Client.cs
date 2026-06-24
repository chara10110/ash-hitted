using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class Client : MainThreadDispatcher
{
    [SerializeField] private string _serverIp = "127.0.0.1";
    [SerializeField] private int _port = 8888;

    private TcpClient _tcpClient;
    private NetworkStream _stream;
    private Thread _receiveThread;
    private bool _running;
    private int _nextSendSeq = 1;
    private readonly Dictionary<int, PendingAck> _pendingAcks = new Dictionary<int, PendingAck>();
    private readonly object _sendLock = new object();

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
    public event Action<int> OnGameTurnBanner;
    public event Action<ConfirmRequestDTO> OnGameConfirmRequest;
    public event Action<int> OnRejoinDetected;
    public event Action<bool, string> OnNameChangeResult;
    public event Action<InitialSelectConfirmInfo> OnInitialSelectConfirm;
    public event Action<IronConfigsData> OnIronConfigsData;
    public event Action<int> OnInitialSelectOpponentDone;
    public event Action<ResolveDTO> OnGameResolve;
    public event Action<ClientGameState> OnGameStateUpdate;
    public event Action<GameEndInfo> OnGameEnd;
    public event Action OnPlayCardSent;
    public event Action OnResolveAnimComplete;
    public event Action<ChoiceRequestInfo> OnChoiceRequest;
    public event Action<string> OnGameError;
    public event Action<int, int> OnGameResponseInfo;
    public event Action OnGameNoResponse;
    public event Action OnGameEndTurnRequest;
    public event Action OnGamePlayCardRequest;
    public event Action<int> OnGameSituationChange;
    public event Action<SituationDrawInfo> OnGameSituationDraw;
    public event Action OnGameSituationSelectConfirm;
    public event Action<EffectStepInfo> OnGameEffectStep;
    public event Action<Dictionary<string, bool>> OnReadyStatusUpdate;
    public event Action<string> OnKickedIdle;
    public event Action<TutorialReadyDTO> OnTutorialReady;

    public bool IsConnected { get; private set; }
    public bool IsLoggedIn { get; private set; }
    public int PlayerId { get; private set; }
    public string PlayerName { get; private set; }
    public List<IronConfig> IronConfigs { get; private set; }
    public int LastSelectedConfigIndex { get; private set; }
    public bool HasCompletedTutorial { get; private set; }

    private Dictionary<string, Action<NetworkMessage>> _messageHandlers;

    private void OnDestroy()
    {
        Disconnect();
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
            _tcpClient.NoDelay = true;
            _tcpClient.Connect(ip, port);

            if (!_tcpClient.Connected)
            {
                Debug.LogError($"[Client] Failed to connect to {ip}:{port}");
                return;
            }

            _stream = _tcpClient.GetStream();
            IsConnected = true;
            _running = true;

            _messageHandlers = new Dictionary<string, Action<NetworkMessage>>
            {
                { NetworkMessage.TYPE_REGISTER_RESULT, HandleRegisterResult },
                { NetworkMessage.TYPE_LOGIN_RESULT, HandleLoginResult },
                { NetworkMessage.TYPE_CHAT_BROADCAST, HandleChatBroadcast },
                { NetworkMessage.TYPE_PLAYER_JOINED, HandlePlayerJoined },
                { NetworkMessage.TYPE_PLAYER_LEFT, HandlePlayerLeft },
                { NetworkMessage.TYPE_CREATE_ROOM_RESULT, HandleCreateRoomResult },
                { NetworkMessage.TYPE_JOIN_ROOM_RESULT, HandleJoinRoomResult },
                { NetworkMessage.TYPE_SPECTATE_ROOM_RESULT, HandleSpectateRoomResult },
                { NetworkMessage.TYPE_ROOM_LIST_DATA, HandleRoomListData },
                { NetworkMessage.TYPE_ROOM_UPDATE, HandleRoomUpdate },
                { NetworkMessage.TYPE_GAME_INITIAL_DRAW, HandleGameInitialDraw },
                { NetworkMessage.TYPE_GAME_START, HandleGameStart },
                { NetworkMessage.TYPE_GAME_TURN_START, HandleGameTurnStart },
                { NetworkMessage.TYPE_GAME_CONFIRM_REQUEST, HandleGameConfirmRequest },
                { NetworkMessage.TYPE_GAME_RESOLVE, HandleGameResolve },
                { NetworkMessage.TYPE_GAME_STATE_UPDATE, HandleGameStateUpdate },
                { NetworkMessage.TYPE_GAME_END, HandleGameEnd },
                { NetworkMessage.TYPE_GAME_CHOICE_REQUEST, HandleGameChoiceRequest },
                { NetworkMessage.TYPE_ERROR, HandleGameError },
                { NetworkMessage.TYPE_GAME_RESPONSE_INFO, HandleGameResponseInfo },
                { NetworkMessage.TYPE_GAME_NO_RESPONSE, HandleGameNoResponse },
                { NetworkMessage.TYPE_GAME_RESPONSE_ACK, HandleGameResponseAck },
                { NetworkMessage.TYPE_GAME_RESOLVE_COMPLETE, HandleGameResolveComplete },
                { NetworkMessage.TYPE_GAME_END_TURN_REQUEST, HandleGameEndTurnRequest },
                { NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST, HandleGamePlayCardRequest },
                { NetworkMessage.TYPE_GAME_SITUATION_CHANGE, HandleGameSituationChange },
                { NetworkMessage.TYPE_GAME_SITUATION_DRAW, HandleGameSituationDraw },
                { NetworkMessage.TYPE_GAME_SITUATION_SELECT, HandleGameSituationSelect },
                { NetworkMessage.TYPE_GAME_EFFECT_STEP, HandleGameEffectStep },
                { NetworkMessage.TYPE_GAME_TURN_BANNER, HandleGameTurnBanner },
                { NetworkMessage.TYPE_PING, HandlePing },
                { NetworkMessage.TYPE_ACK, HandleAck },
                { NetworkMessage.TYPE_CHANGE_NAME_RESULT, HandleChangeNameResult },
                { NetworkMessage.TYPE_INITIAL_SELECT_CONFIRM, HandleInitialSelectConfirm },
                { NetworkMessage.TYPE_INITIAL_SELECT_OPPONENT_DONE, HandleInitialSelectOpponentDone },
                { NetworkMessage.TYPE_IRON_CONFIGS_DATA, HandleIronConfigsData },
                { NetworkMessage.TYPE_READY_STATUS, HandleReadyStatus },
                { NetworkMessage.TYPE_KICK_IDLE, HandleKickIdle },
                { NetworkMessage.TYPE_TUTORIAL_READY, HandleTutorialReady },
            };

            _receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true
            };
            _receiveThread.Start();

            Debug.Log($"[Client] Connected to {ip}:{port}");
            EnqueueAction(() => OnConnected?.Invoke());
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

    public void ForfeitGame()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_FORFEIT };
        SendJson(msg);
    }

    public void ChangeName(string newName)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_CHANGE_NAME, playerName = newName };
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

    public void SendAIGameStart()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_AI_GAME_START };
        SendJson(msg);
    }

    public void SendTutorialStart(int step = 1)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_TUTORIAL_START,
            handIndex = step
        };
        SendTracked(msg);
    }

    public void SendTutorialProceed()
    {
        if (!IsConnected || !IsLoggedIn) return;
        SendTracked(new NetworkMessage { type = NetworkMessage.TYPE_TUTORIAL_PROCEED });
    }

    public void SendTutorialComplete()
    {
        if (!IsConnected || !IsLoggedIn) return;
        HasCompletedTutorial = true;
        SendJson(new NetworkMessage { type = NetworkMessage.TYPE_TUTORIAL_COMPLETE });
    }

    public void SendReady()
    {
        if (!IsConnected || !IsLoggedIn) return;
        SendJson(new NetworkMessage { type = NetworkMessage.TYPE_READY });
    }

    public void SendUnready()
    {
        if (!IsConnected || !IsLoggedIn) return;
        SendJson(new NetworkMessage { type = NetworkMessage.TYPE_UNREADY });
    }

    public void SendConfigIndexSelect(int configIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        LastSelectedConfigIndex = configIndex;
        SendJson(new NetworkMessage
        {
            type = NetworkMessage.TYPE_CONFIG_INDEX_SELECT,
            lastSelectedConfigIndex = configIndex
        });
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
        SendTracked(msg);
    }

    public void SelectSituationHand(List<int> keptIndices)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var wrapper = new InitialSelectWrapper { keptIndices = keptIndices };
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_SITUATION_SELECT,
            data = JsonUtility.ToJson(wrapper)
        };
        SendTracked(msg);
    }

    public void PlayCard(int handIndex, int choiceIndex = -1)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_PLAY_CARD,
            handIndex = handIndex,
            choiceIndex = choiceIndex
        };
        SendTracked(msg);
        OnPlayCardSent?.Invoke();
    }

    public void ConfirmPlay()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_CONFIRM_PLAY };
        SendTracked(msg);
    }

    public void EndTurn()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_END_TURN };
        SendTracked(msg);
    }

    public void SendResponseAck()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_RESPONSE_ACK };
        SendTracked(msg);
    }

    public void SendResolveComplete()
    {
        OnResolveAnimComplete?.Invoke();
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_RESOLVE_COMPLETE };
        SendTracked(msg);
    }

    public void SendEffectComplete()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_EFFECT_COMPLETE };
        SendTracked(msg);
    }

    private void SendJson(NetworkMessage msg)
    {
        Send(JsonUtility.ToJson(msg));
    }

    private void SendTracked(NetworkMessage msg)
    {
        msg.seq = _nextSendSeq++;
        var json = JsonUtility.ToJson(msg);

        lock (_pendingAcks)
        {
            _pendingAcks[msg.seq] = new PendingAck
            {
                seq = msg.seq,
                message = msg,
                sendTime = Time.time,
                retryCount = 0
            };
        }

        Send(json);
    }


    private void ReceiveLoop()
    {
        var reader = new NetworkStreamReader(_stream);

        while (_running)
        {
            string rawJson = reader.ReadNextLine();
            if (rawJson == null)
                break;
            if (!string.IsNullOrEmpty(rawJson))
            {
                ProcessMessage(rawJson);
            }
        }

        DisconnectInternal();
    }

    private void ProcessMessage(string rawJson)
    {
        EnqueueAction(() => OnMessageReceived?.Invoke(rawJson));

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

        if (_messageHandlers.TryGetValue(message.type, out var handler))
        {
            handler(message);
        }
    }

    private void HandleRegisterResult(NetworkMessage message)
    {
        EnqueueAction(() => OnRegisterResult?.Invoke(message.success, message.msg));
    }

    private void HandleLoginResult(NetworkMessage message)
    {
        if (message.success)
        {
            PlayerId = message.playerId;
            PlayerName = message.playerName;
            IsLoggedIn = true;

            IronConfigs = new List<IronConfig> { null, null, null, null };
            if (!string.IsNullOrEmpty(message.ironConfigsData))
            {
                try
                {
                    var data = JsonUtility.FromJson<IronConfigsData>(message.ironConfigsData);
                    if (data?.configs != null)
                    {
                        IronConfigs = data.configs;
                    }
                }
                catch { }
            }
            while (IronConfigs.Count < 4)
                IronConfigs.Add(null);
            LastSelectedConfigIndex = message.lastSelectedConfigIndex;
            HasCompletedTutorial = message.hasCompletedTutorial;
        }
        EnqueueAction(() => OnLoginResult?.Invoke(message.success, message.playerId, message.playerName, message.msg));
    }

    private void HandleChatBroadcast(NetworkMessage message)
    {
        EnqueueAction(() => OnChatBroadcast?.Invoke(message.playerId, message.playerName, message.content));
    }

    private void HandlePlayerJoined(NetworkMessage message)
    {
        EnqueueAction(() => OnPlayerJoined?.Invoke(message.playerId, message.playerName));
    }

    private void HandlePlayerLeft(NetworkMessage message)
    {
        EnqueueAction(() => OnPlayerLeft?.Invoke(message.playerId, message.playerName));
    }

    private void HandleChangeNameResult(NetworkMessage message)
    {
        if (message.success)
        {
            PlayerName = message.playerName;
        }
        EnqueueAction(() => OnNameChangeResult?.Invoke(message.success, message.msg));
    }

    private void HandleInitialSelectConfirm(NetworkMessage message)
    {
        InitialSelectConfirmInfo info = null;
        try
        {
            if (!string.IsNullOrEmpty(message.data))
                info = JsonUtility.FromJson<InitialSelectConfirmInfo>(message.data);
        }
        catch (Exception ex)
        {
            Debug.LogError("[Client] Failed to parse InitialSelectConfirmInfo: " + ex.Message);
        }
        if (info != null)
            EnqueueAction(() => OnInitialSelectConfirm?.Invoke(info));
    }

    private void HandleInitialSelectOpponentDone(NetworkMessage message)
    {
        EnqueueAction(() => OnInitialSelectOpponentDone?.Invoke(message.opponentHandCount));
    }

    private void HandleIronConfigsData(NetworkMessage message)
    {
        IronConfigsData data = null;
        if (!string.IsNullOrEmpty(message.data))
        {
            try { data = JsonUtility.FromJson<IronConfigsData>(message.data); }
            catch { }
        }
        var captured = data;
        EnqueueAction(() => OnIronConfigsData?.Invoke(captured));
    }

    private void HandleReadyStatus(NetworkMessage message)
    {
        var status = new Dictionary<string, bool>();
        if (!string.IsNullOrEmpty(message.data))
        {
            try
            {
                var parsed = JsonUtility.FromJson<ReadyStatusData>(message.data);
                if (parsed?.playerNames != null && parsed?.readyStates != null)
                {
                    for (int i = 0; i < parsed.playerNames.Count && i < parsed.readyStates.Count; i++)
                        status[parsed.playerNames[i]] = parsed.readyStates[i];
                }
            }
            catch { }
        }
        var captured = status;
        EnqueueAction(() => OnReadyStatusUpdate?.Invoke(captured));
    }

    private void HandleCreateRoomResult(NetworkMessage message)
    {
        if (message.success)
        {
            var roomInfo = new RoomInfo
            {
                roomId = message.roomId,
                roomName = message.roomName,
                hostName = message.hostName,
                playerCount = message.playerCount,
                maxPlayers = message.maxPlayers,
                playerNames = message.playerNames
            };
            EnqueueAction(() => OnCreateRoomResult?.Invoke(roomInfo));
        }
        else
        {
            EnqueueAction(() => OnCreateRoomResult?.Invoke(null));
        }
    }

    private void HandleJoinRoomResult(NetworkMessage message)
    {
        if (message.success)
        {
            var ri = new RoomInfo
            {
                roomId = message.roomId,
                roomName = message.roomName,
                hostName = message.hostName,
                playerCount = message.playerCount,
                maxPlayers = message.maxPlayers,
                playerNames = message.playerNames
            };
            if (message.isRejoin)
            {
                Debug.Log($"[Client] Rejoin detected for room {message.roomId}");
                EnqueueAction(() => OnRejoinDetected?.Invoke(message.roomId));
            }
            EnqueueAction(() => OnJoinRoomResult?.Invoke(true, message.msg, ri));
        }
        else
        {
            EnqueueAction(() => OnJoinRoomResult?.Invoke(false, message.msg, null));
        }
    }

    private void HandleSpectateRoomResult(NetworkMessage message)
    {
        if (message.success)
        {
            var sri = new RoomInfo
            {
                roomId = message.roomId,
                roomName = message.roomName
            };
            EnqueueAction(() => OnSpectateRoomResult?.Invoke(true, message.msg, sri));
        }
        else
        {
            EnqueueAction(() => OnSpectateRoomResult?.Invoke(false, message.msg, null));
        }
    }

    private void HandleRoomListData(NetworkMessage message)
    {
        ParseRoomList(message.data);
    }

    private void HandleRoomUpdate(NetworkMessage message)
    {
        ParseRoomUpdate(message);
    }

    private void HandleGameInitialDraw(NetworkMessage message)
    {
        ParseInitialDraw(message);
    }

    private void HandleGameStart(NetworkMessage message)
    {
        ParseGameStart(message);
    }

    private void HandleGameTurnStart(NetworkMessage message)
    {
        ParseTurnStart(message);
    }

    private void HandleGameTurnBanner(NetworkMessage message)
    {
        int turnPlayerId = message.turnPlayerId;
        EnqueueAction(() => OnGameTurnBanner?.Invoke(turnPlayerId));
    }

    public void SendBannerAck()
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage { type = NetworkMessage.TYPE_GAME_TURN_BANNER_ACK };
        SendTracked(msg);
    }

    private void HandleGameConfirmRequest(NetworkMessage message)
    {
        ParseConfirmRequest(message);
    }

    private void HandleGameResolve(NetworkMessage message)
    {
        ParseResolve(message);
    }

    private void HandleGameStateUpdate(NetworkMessage message)
    {
        ParseStateUpdate(message);
    }

    private void HandleGameEnd(NetworkMessage message)
    {
        ParseGameEnd(message);
    }

    private void HandleGameChoiceRequest(NetworkMessage message)
    {
        ParseChoiceRequest(message);
    }

    private void HandleGameError(NetworkMessage message)
    {
        EnqueueAction(() => OnGameError?.Invoke(message.msg ?? "游戏错误"));
    }

    private void HandleGameResponseInfo(NetworkMessage message)
    {
        int pendingCardId = message.cardId;
        int respondCardId = message.handIndex;
        EnqueueAction(() => OnGameResponseInfo?.Invoke(pendingCardId, respondCardId));
    }

    private void HandleGameNoResponse(NetworkMessage message)
    {
        EnqueueAction(() => OnGameNoResponse?.Invoke());
    }

    private void HandleGameResponseAck(NetworkMessage message)
    {
    }

    private void HandleGameResolveComplete(NetworkMessage message)
    {
    }

    private void HandleGameEndTurnRequest(NetworkMessage message)
    {
        EnqueueAction(() => OnGameEndTurnRequest?.Invoke());
    }

    private void HandleGamePlayCardRequest(NetworkMessage message)
    {
        EnqueueAction(() => OnGamePlayCardRequest?.Invoke());
    }

    private void HandleGameSituationChange(NetworkMessage message)
    {
        EnqueueAction(() => OnGameSituationChange?.Invoke(message.situation));
    }

    private void HandleGameSituationDraw(NetworkMessage message)
    {
        ParseSituationDraw(message);
    }

    private void ParseSituationDraw(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<SituationDrawInfo>(message.data);
            EnqueueAction(() => OnGameSituationDraw?.Invoke(info ?? new SituationDrawInfo()));
        }
        catch { }
    }

    private void HandleGameSituationSelect(NetworkMessage message)
    {
        EnqueueAction(() => OnGameSituationSelectConfirm?.Invoke());
    }

    private void HandleGameEffectStep(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<EffectStepInfo>(message.data);
            EnqueueAction(() => OnGameEffectStep?.Invoke(info ?? new EffectStepInfo()));
        }
        catch { }
    }

    private void HandlePing(NetworkMessage message)
    {
        var pong = new NetworkMessage { type = NetworkMessage.TYPE_PONG };
        Send(JsonUtility.ToJson(pong));
    }

    private void HandleKickIdle(NetworkMessage message)
    {
        string reason = string.IsNullOrEmpty(message.msg) ? "因长时间未操作,已断开连接" : message.msg;
        EnqueueAction(() => OnKickedIdle?.Invoke(reason));
    }

    private void HandleTutorialReady(NetworkMessage message)
    {
        if (string.IsNullOrEmpty(message.data)) return;
        try
        {
            var dto = JsonUtility.FromJson<TutorialReadyDTO>(message.data);
            if (dto != null)
                EnqueueAction(() => OnTutorialReady?.Invoke(dto));
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Client] HandleTutorialReady parse error: {ex.Message}");
        }
    }

    private void HandleAck(NetworkMessage message)
    {
        if (message.seq > 0)
        {
            lock (_pendingAcks)
            {
                _pendingAcks.Remove(message.seq);
            }
        }
    }

    private void ParseRoomList(string data)
    {
        if (string.IsNullOrEmpty(data)) return;
        try
        {
            var wrapper = JsonUtility.FromJson<RoomListWrapper>(data);
            EnqueueAction(() => OnRoomListReceived?.Invoke(wrapper?.rooms ?? new List<RoomInfo>()));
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

        EnqueueAction(() => OnRoomUpdate?.Invoke(info));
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
    private class ReadyStatusData
    {
        public List<string> playerNames;
        public List<bool> readyStates;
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
            EnqueueAction(() => OnGameInitialDraw?.Invoke(info ?? new InitialDrawInfo()));
        }
        catch { }
    }

    private void ParseGameStart(NetworkMessage message)
    {
        try
        {
            var state = JsonUtility.FromJson<ClientGameState>(message.data);
            EnqueueAction(() => OnGameStart?.Invoke(state ?? new ClientGameState()));
        }
        catch { }
    }

    private void ParseTurnStart(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<TurnStartInfo>(message.data);
            EnqueueAction(() => OnGameTurnStart?.Invoke(info ?? new TurnStartInfo()));
        }
        catch { }
    }

    private void ParseConfirmRequest(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<ConfirmRequestDTO>(message.data);
            EnqueueAction(() => OnGameConfirmRequest?.Invoke(info ?? new ConfirmRequestDTO()));
        }
        catch { }
    }

    private void ParseResolve(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<ResolveDTO>(message.data);
            EnqueueAction(() => OnGameResolve?.Invoke(info ?? new ResolveDTO()));
        }
        catch { }
    }

    private void ParseStateUpdate(NetworkMessage message)
    {
        try
        {
            var state = JsonUtility.FromJson<ClientGameState>(message.data);
            EnqueueAction(() => OnGameStateUpdate?.Invoke(state ?? new ClientGameState()));
        }
        catch { }
    }

    private void ParseGameEnd(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<GameEndInfo>(message.data);
            EnqueueAction(() => OnGameEnd?.Invoke(info ?? new GameEndInfo()));
        }
        catch { }
    }

    private void ParseChoiceRequest(NetworkMessage message)
    {
        try
        {
            var info = JsonUtility.FromJson<ChoiceRequestInfo>(message.data);
            EnqueueAction(() => OnChoiceRequest?.Invoke(info ?? new ChoiceRequestInfo()));
        }
        catch { }
    }

    public void SelectChoice(int choiceIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_CHOICE_SELECT,
            choiceIndex = choiceIndex
        };
        SendTracked(msg);
    }

    public void PlayRespond(int handIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_RESPOND,
            handIndex = handIndex
        };
        SendTracked(msg);
    }

    public void SendDiscardSelect(int[] handIndices)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_DISCARD_SELECT,
            handIndices = handIndices
        };
        SendTracked(msg);
    }

    public void SendProjectionSelect(int discardIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_PROJECTION_SELECT,
            handIndex = discardIndex
        };
        SendTracked(msg);
    }

    public void SendDivinationSelect(List<int> keptIndices)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_DIVINATION_SELECT,
            data = JsonUtility.ToJson(new DivinationSelectData { keptIndices = keptIndices ?? new List<int>() })
        };
        SendTracked(msg);
    }

    public void SendDeckSelect(int selectedIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_DECK_SELECT,
            data = JsonUtility.ToJson(new DeckSelectData { selectedIndex = selectedIndex })
        };
        SendTracked(msg);
    }

    public void SendOpponentHandSelect(int selectedIndex)
    {
        if (!IsConnected || !IsLoggedIn) return;
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_OPPONENT_HAND_SELECT,
            data = JsonUtility.ToJson(new OpponentHandSelectData { selectedIndex = selectedIndex })
        };
        SendTracked(msg);
    }

    public void Send(string rawData)
    {
        if (!IsConnected) return;

        try
        {
            var data = Encoding.UTF8.GetBytes(rawData + "\n");
            lock (_sendLock)
            {
                _stream.Write(data, 0, data.Length);
                _stream.Flush();
            }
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

        lock (_pendingAcks)
        {
            _pendingAcks.Clear();
        }

        try
        {
            _stream?.Close();
            _tcpClient?.Close();
        }
        catch { }

        _receiveThread?.Join(500);

        Debug.Log("[Client] Disconnected");
        EnqueueAction(() => OnDisconnected?.Invoke());
    }

    protected override void Update()
    {
        base.Update();

        lock (_pendingAcks)
        {
            if (_pendingAcks.Count == 0) return;

            float now = Time.time;
            List<PendingAck> toRetry = null;
            bool shouldDisconnect = false;

            foreach (var kv in _pendingAcks)
            {
                var ack = kv.Value;
                if (now - ack.sendTime > 3f)
                {
                    if (ack.retryCount >= 2)
                    {
                        shouldDisconnect = true;
                        break;
                    }
                    if (toRetry == null)
                        toRetry = new List<PendingAck>();
                    toRetry.Add(ack);
                }
            }

            if (shouldDisconnect)
            {
                _pendingAcks.Clear();
                EnqueueAction(() => Disconnect());
                return;
            }

            if (toRetry != null)
            {
                foreach (var ack in toRetry)
                {
                    ack.retryCount++;
                    ack.sendTime = now;
                    Send(JsonUtility.ToJson(ack.message));
                }
            }
        }
    }

    private class PendingAck
    {
        public int seq;
        public NetworkMessage message;
        public float sendTime;
        public int retryCount;
    }
}
