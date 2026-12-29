using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager
{
    private readonly Dictionary<int, GameState> _games = new Dictionary<int, GameState>();
    private readonly object _lock = new object();
    private int _nextGameId = 1;
    private readonly Dictionary<int, HashSet<int>> _processedSeqs = new Dictionary<int, HashSet<int>>();

    private readonly Server _server;
    private readonly Dictionary<int, AIPlayer> _aiPlayersByPlayerId = new Dictionary<int, AIPlayer>();
    private readonly HashSet<int> _aiRoomIds = new HashSet<int>();
    private readonly HashSet<int> _tutorialGameIds = new HashSet<int>();

    public GameManager(Server server)
    {
        _server = server;
    }

    public GameState GetGameState(int roomId)
    {
        lock (_lock)
        {
            _games.TryGetValue(roomId, out var state);
            return state;
        }
    }

    private bool IsAIPlayer(int playerId)
    {
        return _aiPlayersByPlayerId.ContainsKey(playerId);
    }

    private void SendToGamePlayer(GameState state, int playerId, string json)
    {
        if (IsAIPlayer(playerId))
        {
            if (_aiPlayersByPlayerId.TryGetValue(playerId, out var ai))
            {
                var msg = JsonUtility.FromJson<NetworkMessage>(json);
                ai.HandleMessage(msg);
            }
            return;
        }
        _server.SendToClientById(playerId, json);
    }

    private void BroadcastToGamePlayers(GameState state, string json)
    {
        SendToGamePlayer(state, state.playerA.playerId, json);
        SendToGamePlayer(state, state.playerB.playerId, json);
    }

    private bool TryGetGame(int roomId, out GameState state)
    {
        lock (_lock)
        {
            return _games.TryGetValue(roomId, out state);
        }
    }

    private bool RequireLoggedInAndInRoom(Server.ClientConnection connection, out int roomId)
    {
        roomId = 0;
        if (!connection.IsLoggedIn || !connection.HasRoomId) return false;
        roomId = connection.RoomId;
        return true;
    }

    private void SendAck(Server.ClientConnection connection, int seq)
    {
        if (seq <= 0) return;
        var ack = new NetworkMessage { type = NetworkMessage.TYPE_ACK, seq = seq };
        connection.Send(JsonUtility.ToJson(ack));
    }

    private bool IsDuplicateSeq(int clientId, int seq)
    {
        if (seq <= 0) return false;
        lock (_processedSeqs)
        {
            if (!_processedSeqs.TryGetValue(clientId, out var set))
            {
                set = new HashSet<int>();
                _processedSeqs[clientId] = set;
            }
            if (set.Contains(seq)) return true;
            set.Add(seq);
            return false;
        }
    }

    private IEnumerator SafeRun(IEnumerator inner, Action<Exception> onError)
    {
        while (true)
        {
            bool moveOk;
            try
            {
                moveOk = inner.MoveNext();
            }
            catch (Exception ex)
            {
                onError(ex);
                moveOk = false;
            }
            if (!moveOk)
                break;
            yield return inner.Current;
        }
    }

    private IEnumerator WaitUntilWithTimeout(Func<bool> condition, float timeoutSeconds, string label)
    {
        float elapsed = 0f;
        while (!condition())
        {
            yield return null;
            elapsed += Time.deltaTime;
            if (elapsed >= timeoutSeconds)
            {
                Debug.LogError($"[GameManager] WaitUntil TIMEOUT ({timeoutSeconds}s): {label}");
                break;
            }
        }
    }

    public void HandleGameMessage(Server.ClientConnection connection, NetworkMessage message)
    {
        if (message.seq > 0)
        {
            if (IsDuplicateSeq(connection.Id, message.seq))
            {
                SendAck(connection, message.seq);
                return;
            }
        }

        try
        {
            switch (message.type)
            {
                case NetworkMessage.TYPE_GAME_START_REQUEST:
                    HandleGameStartRequest(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_INITIAL_SELECT:
                    HandleInitialSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_PLAY_CARD:
                    HandlePlayCard(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_CONFIRM_PLAY:
                    HandleConfirmPlay(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_END_TURN:
                    HandleEndTurn(connection, message);
                    break;

                case NetworkMessage.TYPE_GAME_RESPOND:
                    HandleRespond(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_DISCARD_SELECT:
                    HandleDiscardSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_PROJECTION_SELECT:
                    HandleProjectionSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_RESPONSE_ACK:
                    HandleResponseAck(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_RESOLVE_COMPLETE:
                    HandleResolveComplete(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_CHOICE_SELECT:
                    HandleChoiceSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_SITUATION_SELECT:
                    HandleSituationSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_DIVINATION_SELECT:
                    HandleDivinationSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_OPPONENT_HAND_SELECT:
                    HandleOpponentHandSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_DECK_SELECT:
                    HandleDeckSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_GAME_FORFEIT:
                    HandleForfeit(connection, message);
                    break;
                case NetworkMessage.TYPE_IRON_CONFIG:
                    HandleIronConfig(connection, message);
                    break;
                case NetworkMessage.TYPE_IRON_CONFIG_LOAD:
                    HandleIronConfigLoad(connection, message);
                    break;
                case NetworkMessage.TYPE_CONFIG_INDEX_SELECT:
                    HandleConfigIndexSelect(connection, message);
                    break;
                case NetworkMessage.TYPE_AI_GAME_START:
                    HandleAIGameStart(connection, message); break;
                case NetworkMessage.TYPE_TUTORIAL_START:
                    HandleTutorialStart(connection, message); break;
                case NetworkMessage.TYPE_TUTORIAL_PROCEED:
                    HandleTutorialProceed(connection, message); break;
                case NetworkMessage.TYPE_GAME_EFFECT_COMPLETE:
                    HandleEffectComplete(connection, message); break;
                case NetworkMessage.TYPE_GAME_TURN_BANNER_ACK:
                    HandleBannerComplete(connection, message); break;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[GameManager] HandleGameMessage CRASHED (type={message.type}, seq={message.seq}): {ex}");
            if (message.seq > 0)
                SendAck(connection, message.seq);
        }
    }

    private void HandleIronConfig(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendGameError(connection, "请先登录");
            SendAck(connection, message.seq);
            return;
        }

        try
        {
            var saveData = JsonUtility.FromJson<IronConfigSaveData>(message.data);
            var config = saveData?.config;
            int slotIndex = saveData != null ? saveData.slotIndex : 0;
            if (slotIndex < 0) slotIndex = 0;
            if (slotIndex > 3) slotIndex = 3;

            if (config != null && !string.IsNullOrEmpty(config.characterId))
            {
                if (config.selectedCardIds == null || config.selectedCardIds.Count != 3)
                {
                    SendGameError(connection, "必须选择3张角色牌");
                    SendAck(connection, message.seq);
                    return;
                }
                foreach (int cardId in config.selectedCardIds)
                {
                    if (!CharacterLibrary.IsCardInCharacterPool(config.characterId, cardId))
                    {
                        SendGameError(connection, $"卡牌{cardId}不在角色卡池中");
                        SendAck(connection, message.seq);
                        return;
                    }
                }
                if (config.selectedPassiveIndices == null || config.selectedPassiveIndices.Count != 3)
                {
                    config.selectedPassiveIndices = new List<int> { 0, 0, 0 };
                }

                var account = _server.AccountManager.GetAccount(connection.AccountName);
                if (account != null)
                {
                    while (account.ironConfigs.Count <= slotIndex)
                        account.ironConfigs.Add(null);
                    account.ironConfigs[slotIndex] = config;
                    _server.AccountManager.SaveToFile();
                    Debug.Log($"[GameManager] Player {connection.AccountName} saved iron config slot {slotIndex}: {config.characterId}");
                }
            }
        }
        catch
        {
            SendGameError(connection, "配置数据格式错误");
        }

        SendAck(connection, message.seq);
    }

    private void HandleIronConfigLoad(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendAck(connection, message.seq);
            return;
        }

        var account = _server.AccountManager.GetAccount(connection.AccountName);
        var configsData = new IronConfigsData { configs = account?.ironConfigs ?? new List<IronConfig>() };
        var configJson = JsonUtility.ToJson(configsData);

        var reply = new NetworkMessage
        {
            type = NetworkMessage.TYPE_IRON_CONFIGS_DATA,
            data = configJson
        };
        connection.Send(JsonUtility.ToJson(reply));

        SendAck(connection, message.seq);
    }

    private void HandleConfigIndexSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendAck(connection, message.seq);
            return;
        }

        int index = message.lastSelectedConfigIndex;
        if (index < 0) index = 0;
        if (index > 3) index = 3;

        var account = _server.AccountManager.GetAccount(connection.AccountName);
        if (account != null)
        {
            account.lastSelectedConfigIndex = index;
            _server.AccountManager.SaveToFile();
        }

        SendAck(connection, message.seq);
    }

    private void HandleGameStartRequest(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendGameError(connection, "请先登录");
            SendAck(connection, message.seq);
            return;
        }
        if (!connection.HasRoomId)
        {
            SendGameError(connection, "请先加入房间");
            SendAck(connection, message.seq);
            return;
        }

        var roomId = connection.RoomId;

        lock (_lock)
        {
            if (_games.ContainsKey(roomId))
            {
                SendGameError(connection, "该房间已有一局游戏进行中");
                SendAck(connection, message.seq);
                return;
            }
        }

        var room = _server.GetRoom(roomId);
        if (room == null)
        {
            SendGameError(connection, "房间不存在");
            SendAck(connection, message.seq);
            return;
        }

        var playerIds = room.GetPlayerIds();
        if (playerIds.Count < 2)
        {
            SendGameError(connection, "需要两名玩家才能开始游戏");
            SendAck(connection, message.seq);
            return;
        }

        var playerAId = playerIds[0];
        var playerBId = playerIds[1];
        var playerAName = _server.AccountManager.GetAccountById(playerAId)?.playerName ?? "玩家A";
        var playerBName = _server.AccountManager.GetAccountById(playerBId)?.playerName ?? "玩家B";

        var state = new GameState { gameId = _nextGameId++, roomId = roomId };

        var accountA = _server.AccountManager.GetAccountById(playerAId);
        var accountB = _server.AccountManager.GetAccountById(playerBId);

        IronConfig configA = accountA?.ironConfigs != null && accountA.ironConfigs.Count > 0
            ? accountA.ironConfigs[Mathf.Clamp(accountA.lastSelectedConfigIndex, 0, accountA.ironConfigs.Count - 1)]
            : null;
        IronConfig configB = accountB?.ironConfigs != null && accountB.ironConfigs.Count > 0
            ? accountB.ironConfigs[Mathf.Clamp(accountB.lastSelectedConfigIndex, 0, accountB.ironConfigs.Count - 1)]
            : null;

        GameLogic.InitializeGame(state, playerAId, playerAName, playerBId, playerBName,
            configA, configB);

        lock (_lock)
        {
            _games[roomId] = state;
        }

        SendInitialDrawToPlayer(state, playerAId);
        SendInitialDrawToPlayer(state, playerBId);

        SendAck(connection, message.seq);

        Debug.Log($"[GameManager] Game {state.gameId} started in room {roomId}, first player: {state.firstPlayerId}");
    }

    private void HandleAIGameStart(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendGameError(connection, "请先登录");
            SendAck(connection, message.seq);
            return;
        }

        int aiPlayerId = -1;
        var roomId = -1;

        lock (_lock)
        {
            roomId = _nextGameId;
        }

        var humanPlayerId = connection.PlayerId;
        var humanPlayerName = _server.AccountManager.GetAccountById(humanPlayerId)?.playerName ?? "玩家";
        var aiPlayerName = "AI 对手";

        var state = new GameState { gameId = _nextGameId++, roomId = roomId };

        var accountA = _server.AccountManager.GetAccountById(humanPlayerId);
        IronConfig configA = accountA?.ironConfigs != null && accountA.ironConfigs.Count > 0
            ? accountA.ironConfigs[Mathf.Clamp(accountA.lastSelectedConfigIndex, 0, accountA.ironConfigs.Count - 1)]
            : null;

        var characters = CharacterLibrary.GetAllCharacters();
        IronConfig configB = null;
        if (characters != null && characters.Count > 0)
        {
            var rng = new System.Random();
            var chosenChar = characters[rng.Next(characters.Count)];
            var cardPool = chosenChar.cardPoolCardIds;
            var selectedCards = new List<int>();
            if (cardPool != null && cardPool.Count >= 3)
            {
                var indices = new List<int>();
                for (int i = 0; i < cardPool.Count; i++) indices.Add(i);
                for (int i = indices.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    int tmp = indices[i]; indices[i] = indices[j]; indices[j] = tmp;
                }
                for (int i = 0; i < 3; i++) selectedCards.Add(cardPool[indices[i]]);
            }
            var passiveSlots = CharacterLibrary.GetPassiveSlots(chosenChar.characterId);
            var passiveIndices = new List<int>();
            if (passiveSlots != null)
            {
                foreach (var slot in passiveSlots)
                    passiveIndices.Add(slot.options != null && slot.options.Count > 0 ? rng.Next(slot.options.Count) : 0);
            }
            configB = new IronConfig
            {
                characterId = chosenChar.characterId,
                selectedCardIds = selectedCards,
                selectedPassiveIndices = passiveIndices
            };
        }

        GameLogic.InitializeGame(state, humanPlayerId, humanPlayerName, aiPlayerId, aiPlayerName, configA, configB);

        var ai = new AIPlayer(this, _server, aiPlayerId, roomId);

        lock (_lock)
        {
            _games[roomId] = state;
            _aiPlayersByPlayerId[aiPlayerId] = ai;
            _aiRoomIds.Add(roomId);
        }

        connection.SetRoomId(roomId);

        SendInitialDrawToPlayer(state, humanPlayerId);
        GameLogic.DrawInitialCards(state, aiPlayerId);

        var aiDrawn = state.GetPlayer(aiPlayerId).initialDrawCardIds;
        var aiKept = new List<int>();
        for (int i = 0; i < 5 && i < aiDrawn.Count; i++) aiKept.Add(i);
        AISelectInitialHand(state, aiPlayerId, aiKept);

        SendAck(connection, message.seq);
        Debug.Log($"[GameManager] AI Game {state.gameId} started, human={humanPlayerId}, ai={aiPlayerId}");
    }

    private void HandleTutorialStart(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendGameError(connection, "请先登录");
            SendAck(connection, message.seq);
            return;
        }

        int step = message.handIndex > 0 ? message.handIndex : 1;
        int aiPlayerId = -2;
        int roomId = _nextGameId;

        var humanPlayerId = connection.PlayerId;
        var humanPlayerName = _server.AccountManager.GetAccountById(humanPlayerId)?.playerName ?? "玩家";
        var aiPlayerName = "教学对手";

        var state = new GameState { gameId = _nextGameId++, roomId = roomId };

        var tutorialAIConfig = new IronConfig
        {
            characterId = CharacterLibrary.CHARACTER_WIND_ALLEY_GUARD,
            selectedCardIds = new List<int> { 130, 131, 132 },
            selectedPassiveIndices = new List<int> { 0, 0, 0 }
        };

        bool playerFirst = (step == 1);
        int firstPlayerId = playerFirst ? humanPlayerId : aiPlayerId;

        GameLogic.InitializeGame(state, humanPlayerId, humanPlayerName, aiPlayerId, aiPlayerName, null, tutorialAIConfig);
        state.firstPlayerId = firstPlayerId;
        state.currentTurnPlayerId = firstPlayerId;

        state.sharedDrawPileCardIds = new List<int>();

        var humanPlayer = state.GetPlayer(humanPlayerId);
        var aiPlayer = state.GetPlayer(aiPlayerId);

        if (step == 1)
        {
            humanPlayer.handCardIds = new List<int> { 1 };
            aiPlayer.handCardIds = new List<int>();
        }
        else
        {
            humanPlayer.handCardIds = new List<int> { 79 };
            aiPlayer.handCardIds = new List<int> { 31 };
        }

        humanPlayer.hasSelectedInitialHand = true;
        aiPlayer.hasSelectedInitialHand = true;

        var tutorialAI = new TutorialAI(this, _server, aiPlayerId, roomId);
        tutorialAI.SetStep(step);

        lock (_lock)
        {
            _games[roomId] = state;
            _aiPlayersByPlayerId[aiPlayerId] = tutorialAI;
            _aiRoomIds.Add(roomId);
            _tutorialGameIds.Add(roomId);
        }

        connection.SetRoomId(roomId);

        var myAccount = _server.AccountManager.GetAccountById(humanPlayerId);
        var readyDto = new TutorialReadyDTO
        {
            step = step,
            gameId = state.gameId,
            myPlayerName = myAccount?.playerName ?? "玩家",
            opponentPlayerName = aiPlayerName,
            myCharacterId = humanPlayer.characterId,
            opponentCharacterId = aiPlayer.characterId,
            initialHp = humanPlayer.maxHp,
            firstPlayerId = firstPlayerId
        };

        var readyMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_TUTORIAL_READY,
            gameId = state.gameId,
            data = JsonUtility.ToJson(readyDto)
        };
        SendToGamePlayer(state, humanPlayerId, JsonUtility.ToJson(readyMsg));

        SendAck(connection, message.seq);
        Debug.Log($"[GameManager] Tutorial step {step} ready, game={state.gameId}, human={humanPlayerId}");
    }

    private void HandleTutorialProceed(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        SendAck(connection, message.seq);

        GameLogic.StartPlayingPhase(state);

        SendGameStart(state);
        SendTurnStart(state, state.currentTurnPlayerId);
        SendActionRequestToTurnPlayer(state);

        Debug.Log($"[GameManager] Tutorial proceed, game={state.gameId}, turn={state.currentTurnPlayerId}");
    }

    private List<int> CreateTutorialDeck()
    {
        var deck = new List<int>();
        for (int i = 0; i < 6; i++) deck.Add(1);
        for (int i = 0; i < 4; i++) deck.Add(2);
        for (int i = 0; i < 3; i++) deck.Add(3);
        for (int i = 0; i < 3; i++) deck.Add(7);
        for (int i = 0; i < 2; i++) deck.Add(9);
        for (int i = 0; i < 2; i++) deck.Add(10);
        for (int i = 0; i < 3; i++) deck.Add(11);
        deck.Add(31);

        var rng = new System.Random();
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int tmp = deck[i]; deck[i] = deck[j]; deck[j] = tmp;
        }
        return deck;
    }

    public bool IsTutorialGame(int roomId)
    {
        return _tutorialGameIds.Contains(roomId);
    }

    private void SendInitialDrawToPlayer(GameState state, int playerId)
    {
        var drawnCards = GameLogic.DrawInitialCards(state, playerId);
        var cardDataList = new List<CardInfo>();

        foreach (var cardId in drawnCards)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card != null)
            {
                cardDataList.Add(new CardInfo
                {
                    cardId = card.cardId,
                    cardName = card.cardName,
                    cardType = (int)card.cardType,
                    level = card.level,
                    effects = card.effects
                });
            }
        }

        var opponent = state.GetOpponent(playerId);
        var opponentAccount = _server.AccountManager.GetAccountById(opponent?.playerId ?? 0);
        var myAccount = _server.AccountManager.GetAccountById(playerId);
        var myPlayer = state.GetPlayer(playerId);

        var wrapper = new InitialDrawData
        {
            gameId = state.gameId,
            cards = cardDataList,
            firstPlayerId = state.firstPlayerId,
            myPlayerName = myAccount?.playerName ?? "玩家",
            opponentPlayerName = opponentAccount?.playerName ?? "对手",
            initialHp = myPlayer?.maxHp ?? 50,
            myCharacterId = myPlayer?.characterId,
            opponentCharacterId = opponent?.characterId
        };

        var reply = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_INITIAL_DRAW,
            gameId = state.gameId,
            data = JsonUtility.ToJson(wrapper)
        };
        SendToGamePlayer(state, playerId, JsonUtility.ToJson(reply));
    }

    private void HandleInitialSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        List<int> keptIndices;
        try
        {
            var selectData = JsonUtility.FromJson<InitialSelectData>(message.data);
            keptIndices = selectData?.keptIndices ?? new List<int>();
        }
        catch
        {
            SendGameError(connection, "选择的卡牌数据格式错误");
            SendAck(connection, message.seq);
            return;
        }

        if (!GameLogic.SelectInitialHand(state, connection.PlayerId, keptIndices))
        {
            SendGameError(connection, "手牌选择失败");
            SendAck(connection, message.seq);
            return;
        }

        // Send confirmation to the selecting player with their hand cards
        SendInitialSelectConfirm(state, connection.PlayerId);

        if (state.BothInitialSelected())
        {
            GameLogic.StartPlayingPhase(state);
            SendGameStart(state);

            SendTurnStart(state, state.currentTurnPlayerId);
            SendActionRequestToTurnPlayer(state);
        }
        else
        {
            // Notify the opponent that this player has finished selecting
            var opponent = state.GetOpponent(connection.PlayerId);
            if (opponent != null)
            {
                var opponentMsg = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_INITIAL_SELECT_OPPONENT_DONE,
                    gameId = state.gameId,
                    opponentHandCount = state.GetPlayer(connection.PlayerId)?.handCardIds?.Count ?? 5
                };
                SendToGamePlayer(state, opponent.playerId, JsonUtility.ToJson(opponentMsg));
            }
        }

        SendAck(connection, message.seq);
    }

    private void SendInitialSelectConfirm(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return;

        var handCards = new List<CardInfo>();
        foreach (var cardId in player.handCardIds)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card != null)
            {
                handCards.Add(new CardInfo
                {
                    cardId = card.cardId,
                    cardName = card.cardName,
                    cardType = (int)card.cardType,
                    level = card.level,
                    effects = card.effects
                });
            }
        }

        var confirmData = new InitialSelectConfirmData
        {
            gameId = state.gameId,
            handCards = handCards
        };

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_INITIAL_SELECT_CONFIRM,
            gameId = state.gameId,
            data = JsonUtility.ToJson(confirmData)
        };
        SendToGamePlayer(state, playerId, JsonUtility.ToJson(msg));
    }

    private void SendGameStart(GameState state)
    {
        var msgPlayerA = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_START,
            gameId = state.gameId,
            data = SerializeGameState(state, state.playerA.playerId)
        };
        var msgPlayerB = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_START,
            gameId = state.gameId,
            data = SerializeGameState(state, state.playerB.playerId)
        };
        SendToGamePlayer(state, state.playerA.playerId, JsonUtility.ToJson(msgPlayerA));
        SendToGamePlayer(state, state.playerB.playerId, JsonUtility.ToJson(msgPlayerB));
        _server.SendToSpectators(state.roomId, JsonUtility.ToJson(msgPlayerA));
    }

    private void SendTurnStart(GameState state, int playerId)
    {
        var opponent = state.GetOpponent(playerId);

        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? playerId : opponent.playerId;
            var wrapper = new TurnStartData
            {
                turnPlayerId = playerId,
                playCount = 1,
                stateJson = SerializeGameState(state, targetId)
            };
            var msg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_TURN_START,
                gameId = state.gameId,
                turnPlayerId = playerId,
                data = JsonUtility.ToJson(wrapper)
            };
            SendToGamePlayer(state, targetId, JsonUtility.ToJson(msg));
        }

        var spectatorWrapper = new TurnStartData
        {
            turnPlayerId = playerId,
            playCount = 1,
            stateJson = SerializeGameState(state, state.playerA.playerId)
        };
        var spectatorMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_TURN_START,
            gameId = state.gameId,
            turnPlayerId = playerId,
            data = JsonUtility.ToJson(spectatorWrapper)
        };
        _server.SendToSpectators(state.roomId, JsonUtility.ToJson(spectatorMsg));
    }

    private void HandlePlayCard(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        string error;
        var card = GameLogic.RequestPlayCard(state, connection.PlayerId, message.handIndex, out error);
        if (card == null)
        {
            SendGameError(connection, error);
            SendAck(connection, message.seq);
            return;
        }

        SendAck(connection, message.seq);

        var effectiveKW = GameLogic.GetEffectiveKeywords(card, state.GetPlayer(connection.PlayerId));
        if (effectiveKW.HasFlag(CardKeyword.Choice))
        {
            if (message.choiceIndex < 0)
            {
                SendGameError(connection, "抉择卡牌必须在出牌时选择选项");
                SendAck(connection, message.seq);
                return;
            }
            state.preResolvedChoiceIndex = message.choiceIndex;
        }

        var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
        if (pendingPlayer != null && pendingPlayer.startlingDanceNextCardUnresponsive)
        {
            state.startlingDancePendingUnresponsive = true;
            pendingPlayer.startlingDanceNextCardUnresponsive = false;
        }

        {
            var opponent = state.GetOpponent(connection.PlayerId);
            var cardData = new CardInfo
            {
                cardId = card.cardId,
                cardName = card.cardName,
                cardType = (int)card.cardType,
                level = card.level,
                effects = card.effects
            };

            var respondableIndices = GameLogic.GetRespondableHandIndices(opponent, state);

            var confirmData = new ConfirmRequestDTO
            {
                playedByPlayerId = connection.PlayerId,
                playedByPlayerName = state.GetPlayer(connection.PlayerId)?.playerName,
                card = cardData,
                canRespond = respondableIndices.Count > 0,
                respondableHandIndices = respondableIndices
            };

            var confirmMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_CONFIRM_REQUEST,
                gameId = state.gameId,
                data = JsonUtility.ToJson(confirmData)
            };

            SendToGamePlayer(state, opponent.playerId, JsonUtility.ToJson(confirmMsg));
        }

        Debug.Log($"[GameManager] Player {connection.PlayerId} plays {card.cardName}");
    }

    private void HandleConfirmPlay(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        string error;
        bool allConfirmed = GameLogic.ConfirmPlay(state, connection.PlayerId, out error);
        if (!string.IsNullOrEmpty(error))
        {
            SendGameError(connection, error);
            SendAck(connection, message.seq);
            return;
        }

        if (allConfirmed)
        {
            var noResponseMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_NO_RESPONSE,
                gameId = state.gameId
            };
            SendToGamePlayer(state, state.pendingPlayedByPlayerId, JsonUtility.ToJson(noResponseMsg));

            SendAck(connection, message.seq);
            return;
        }

        SendAck(connection, message.seq);
    }

    private void SendResolveResult(GameState state, GameStats stats, int resolvedCardId, bool isResponseResolve = false)
    {
        state.startlingDancePendingUnresponsive = false;
        state.resolveCompleteFromPlayerA = false;
        state.resolveCompleteFromPlayerB = false;
        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? state.playerA.playerId : state.playerB.playerId;
            var resultData = new ResolveDTO
            {
                cardId = resolvedCardId,
                physicalDamage = stats.physicalDamage,
                magicDamage = stats.magicDamage,
                trueDamage = stats.trueDamage,
                poison = stats.poison,
                shield = stats.shield,
                heal = stats.heal,
                hpLoss = stats.hpLoss,
                playerAHp = state.playerA.hp,
                playerBHp = state.playerB.hp,
                stateJson = SerializeGameState(state, targetId),
                pendingDiscardCount = state.phase == GamePhase.DiscardSelect ? 1 : 0,
                pendingProjectionSelect = state.pendingProjectionSelect,
                pendingDivination = state.pendingDivination,
                divinationPlayerId = state.pendingDivinationPlayerId,
                divinationCardIds = state.pendingDivinationCardIds,
                divinationX = state.pendingDivinationX,
                pendingOpponentHandSelect = state.pendingOpponentHandSelect,
                pendingOpponentHandSelectCardIds = state.pendingOpponentHandSelectCardIds,
                revealedCardId = state.lastRevealedCardId,
                projectionDisplayCardId = state.pendingProjectionDisplayCardId,
                repeatCount = stats.repeatCount,
                repeatDamage = stats.repeatDamage,
                repeatStartHp = stats.repeatStartHp,
                repeatHitDamages = stats.repeatHitDamages,
                pendingDeckSelect = state.pendingDeckSelect,
                deckSelectCardIds = state.pendingDeckSelectCardIds,
                shieldBlocked = stats.shieldBlocked,
                autoDiscardedCardIds = stats.autoDiscardedCardIds,
                isResponseResolve = isResponseResolve
            };

            var resolveMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_RESOLVE,
                gameId = state.gameId,
                data = JsonUtility.ToJson(resultData)
            };
            SendToGamePlayer(state, targetId, JsonUtility.ToJson(resolveMsg));
        }

        {
            var spectatorResultData = new ResolveDTO
            {
                cardId = resolvedCardId,
                physicalDamage = stats.physicalDamage,
                magicDamage = stats.magicDamage,
                trueDamage = stats.trueDamage,
                poison = stats.poison,
                shield = stats.shield,
                heal = stats.heal,
                hpLoss = stats.hpLoss,
                playerAHp = state.playerA.hp,
                playerBHp = state.playerB.hp,
                stateJson = SerializeGameState(state, state.playerA.playerId),
                pendingDiscardCount = state.phase == GamePhase.DiscardSelect ? 1 : 0,
                pendingProjectionSelect = state.pendingProjectionSelect,
                pendingDivination = state.pendingDivination,
                divinationCardIds = state.pendingDivinationCardIds,
                divinationX = state.pendingDivinationX,
                pendingOpponentHandSelect = state.pendingOpponentHandSelect,
                pendingOpponentHandSelectCardIds = state.pendingOpponentHandSelectCardIds,
                revealedCardId = state.lastRevealedCardId,
                projectionDisplayCardId = state.pendingProjectionDisplayCardId,
                repeatCount = stats.repeatCount,
                repeatDamage = stats.repeatDamage,
                repeatStartHp = stats.repeatStartHp,
                repeatHitDamages = stats.repeatHitDamages,
                pendingDeckSelect = state.pendingDeckSelect,
                deckSelectCardIds = state.pendingDeckSelectCardIds,
                shieldBlocked = stats.shieldBlocked,
                autoDiscardedCardIds = stats.autoDiscardedCardIds
            };
            var resolveMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_RESOLVE,
                gameId = state.gameId,
                data = JsonUtility.ToJson(spectatorResultData)
            };
            _server.SendToSpectators(state.roomId, JsonUtility.ToJson(resolveMsg));
        }

        Debug.Log($"[GameManager] Resolved: P={stats.physicalDamage} M={stats.magicDamage} T={stats.trueDamage} Poison={stats.poison} Shield={stats.shield} Heal={stats.heal} HPLoss={stats.hpLoss} | HP A={state.playerA.hp} B={state.playerB.hp}");
    }

    private IEnumerator PostEndTurnCoroutine(GameState state, int roomId)
    {
        Debug.Log($"[GameManager] PostEndTurnCoroutine: phase={state.phase}, currentTurn={state.currentTurnPlayerId}");

        if (state.phase == GamePhase.Ended)
        {
            SendGameEnd(state);
            yield break;
        }

        SendTurnStart(state, state.currentTurnPlayerId);
        if (state.pendingDivination)
        {
            Debug.Log("[GameManager] PostEndTurnCoroutine: pending divination, sending divination request");
            SendDivinationRequest(state, state.pendingDivinationPlayerId);
        }
        else
        {
            Debug.Log("[GameManager] PostEndTurnCoroutine: calling SendActionRequestToTurnPlayer");
            SendActionRequestToTurnPlayer(state);
        }

        state.startlingDanceNotification = null;
        state.stanceDiscardCardId = 0;
        state.stanceDiscardPlayerId = 0;
    }

    private void HandleEndTurn(Server.ClientConnection connection, NetworkMessage message)
    {
        SendAck(connection, message.seq);

        if (!RequireLoggedInAndInRoom(connection, out int roomId))
            return;
        if (!TryGetGame(roomId, out GameState state))
            return;

        _server.StartCoroutine(EndTurnCoroutine(state, roomId, connection.PlayerId, connection.Id));
    }

    private IEnumerator EndTurnCoroutine(GameState state, int roomId, int playerId, int connectionId)
    {
        if (!GameLogic.CanEndTurn(state, playerId))
        {
            var conn = _server.AccountManager.GetConnectionById(playerId);
            if (conn != null) SendGameError(conn, "无法结束回合");
            yield break;
        }

        Exception error = null;
        yield return SafeRun(EndTurnSequence(state, roomId, playerId, connectionId), ex => error = ex);

        if (error != null)
        {
            Debug.LogError($"[GameManager] EndTurnCoroutine CRASHED: {error}");
            if (TryGetGame(roomId, out state))
                SendStateUpdate(state);
        }
    }

    private IEnumerator EndTurnSequence(GameState state, int roomId, int playerId, int connectionId)
    {
        foreach (var step in GameLogic.ExecuteEndTurnSequence(state, playerId))
        {
            if (step.isDivination)
            {
                SendDivinationRequest(state, state.pendingDivinationPlayerId);
                yield return WaitUntilWithTimeout(() => !state.pendingDivination, 30f, "endturn-divination");

                if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                    break;
                continue;
            }

            SendEffectStep(state, step);
            yield return WaitUntilWithTimeout(() => state.effectStepCompleteFromPlayerA && state.effectStepCompleteFromPlayerB, 15f, $"endturn-effect-{step.effectType}");

            if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                break;
        }

        if (state.phase == GamePhase.Ended)
        {
            SendStateUpdate(state);
            SendGameEnd(state);
            yield break;
        }

        GameLogic.SwitchTurnBasic(state, playerId);
        TrimProcessedSeqs(connectionId);

        int newTurnPlayerId = state.currentTurnPlayerId;

        int newSituation = state.lastSituationChange;
        state.lastSituationChange = -1;
        if (newSituation >= 0)
        {
            Debug.Log("[GameManager] EndTurnSequence: entering SituationDraw (between turns)");
            SendSituationChange(state, newSituation);
            state.phase = GamePhase.SituationDraw;
            GameLogic.ClearSituationDrawState(state);
            SendSituationDrawToPlayer(state, state.playerA.playerId);
            SendSituationDrawToPlayer(state, state.playerB.playerId);
            yield return WaitUntilWithTimeout(() => GameLogic.BothSituationSelected(state), 30f, "situation-draw");

            if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
            {
                if (state.phase == GamePhase.Ended)
                {
                    SendStateUpdate(state);
                    SendGameEnd(state);
                }
                yield break;
            }

            GameLogic.ClearSituationDrawState(state);
            state.phase = GamePhase.Playing;
        }

        SendTurnBanner(state, newTurnPlayerId);
        yield return WaitUntilWithTimeout(() => state.bannerCompleteFromPlayerA && state.bannerCompleteFromPlayerB, 15f, "turn-banner");
        Debug.Log("[GameManager] EndTurnSequence: banner done");

        if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
        {
            if (state.phase == GamePhase.Ended)
            {
                SendStateUpdate(state);
                SendGameEnd(state);
            }
            yield break;
        }

        Debug.Log("[GameManager] EndTurnSequence: starting turn-start effects");
        int stepIndex = 0;
        foreach (var step in GameLogic.ExecuteTurnStartSequence(state, newTurnPlayerId))
        {
            if (step.isDivination)
            {
                SendDivinationRequest(state, state.pendingDivinationPlayerId);
                yield return WaitUntilWithTimeout(() => !state.pendingDivination, 30f, "turnstart-divination");

                if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                    break;
                continue;
            }

            Debug.Log($"[GameManager] TurnStart step[{stepIndex}]: type={step.effectType} target={step.targetPlayerId}");
            SendEffectStep(state, step);
            yield return WaitUntilWithTimeout(() => state.effectStepCompleteFromPlayerA && state.effectStepCompleteFromPlayerB, 15f, $"turnstart-step[{stepIndex}]-{step.effectType}");
            Debug.Log($"[GameManager] TurnStart step[{stepIndex}] complete: A={state.effectStepCompleteFromPlayerA} B={state.effectStepCompleteFromPlayerB}");

            stepIndex++;
            if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                break;
        }

        if (state.phase == GamePhase.Ended)
        {
            Debug.Log("[GameManager] EndTurnSequence: phase=Ended after turn-start, sending game end");
            SendStateUpdate(state);
            SendGameEnd(state);
            yield break;
        }

        Debug.Log("[GameManager] EndTurnSequence: all turn-start steps done, entering PostEndTurnCoroutine");
        yield return PostEndTurnCoroutine(state, roomId);
    }

    private void SendDivinationRequest(GameState state, int playerId)
    {
        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? state.playerA.playerId : state.playerB.playerId;
            var divinationInfo = new ResolveDTO
            {
                pendingDivination = state.pendingDivination,
                divinationPlayerId = state.pendingDivinationPlayerId,
                divinationCardIds = state.pendingDivinationCardIds,
                divinationX = state.pendingDivinationX,
                stateJson = SerializeGameState(state, targetId)
            };

            var msg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_RESOLVE,
                gameId = state.gameId,
                data = JsonUtility.ToJson(divinationInfo)
            };
            SendToGamePlayer(state, targetId, JsonUtility.ToJson(msg));
        }
    }

    private void SendActionRequestToTurnPlayer(GameState state)
    {
        var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
        bool hasCards = currentPlayer != null && currentPlayer.handCardIds != null && currentPlayer.handCardIds.Count > 0;
        int playCount = currentPlayer?.playCount ?? 0;
        Debug.Log($"[GameManager] SendActionRequest: player={state.currentTurnPlayerId}, playCount={playCount}, hasCards={hasCards}, handCount={currentPlayer?.handCardIds?.Count ?? 0}");
        if (currentPlayer != null && currentPlayer.playCount <= 0 && hasCards
            && (CancelSystem.HasCancelInHand(currentPlayer, state) || GameLogic.HasInstantCard(state, currentPlayer)))
        {
            Debug.Log("[GameManager] SendActionRequest → PLAY_CARD_REQUEST (cancel/instant available)");
            var playCardReqMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST,
                gameId = state.gameId
            };
            SendToGamePlayer(state, state.currentTurnPlayerId, JsonUtility.ToJson(playCardReqMsg));
        }
        else if (currentPlayer != null && (currentPlayer.playCount <= 0 || !hasCards))
        {
            Debug.Log("[GameManager] SendActionRequest → END_TURN_REQUEST (no play count or no cards)");
            var endTurnReqMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_END_TURN_REQUEST,
                gameId = state.gameId
            };
            SendToGamePlayer(state, state.currentTurnPlayerId, JsonUtility.ToJson(endTurnReqMsg));
        }
        else if (currentPlayer != null && currentPlayer.playCount > 0 && hasCards)
        {
            if (GameLogic.HasAnyPlayableCard(state, currentPlayer))
            {
                Debug.Log("[GameManager] SendActionRequest → PLAY_CARD_REQUEST (playable cards available)");
                var playCardReqMsg = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST,
                    gameId = state.gameId
                };
                SendToGamePlayer(state, state.currentTurnPlayerId, JsonUtility.ToJson(playCardReqMsg));
            }
            else
            {
                Debug.Log("[GameManager] SendActionRequest → END_TURN_REQUEST (no playable cards)");
                var endTurnReqMsg = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_GAME_END_TURN_REQUEST,
                    gameId = state.gameId
                };
                SendToGamePlayer(state, state.currentTurnPlayerId, JsonUtility.ToJson(endTurnReqMsg));
            }
        }
        else
        {
            Debug.LogWarning($"[GameManager] SendActionRequest: NO MESSAGE SENT! currentPlayer={currentPlayer != null}, playCount={playCount}, hasCards={hasCards}");
        }
    }

    private void SendGameEnd(GameState state)
    {
        int winnerId = GameLogic.GetWinnerId(state);
        string winnerName = "";
        if (winnerId > 0)
        {
            winnerName = _server.AccountManager.GetAccountById(winnerId)?.playerName ?? "";
        }

        var endData = new GameEndData
        {
            winnerPlayerId = winnerId,
            winnerPlayerName = winnerName,
            playerAScore = state.playerA.hp,
            playerBScore = state.playerB.hp
        };

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_END,
            gameId = state.gameId,
            data = JsonUtility.ToJson(endData)
        };

        BroadcastToPlayers(state, msg);

        _server.SendToSpectators(state.roomId, JsonUtility.ToJson(msg));

        Debug.Log($"[GameManager] Game {state.gameId} ended. Winner: {winnerName} | A={state.playerA.hp} B={state.playerB.hp}");

        lock (_lock)
        {
            _games.Remove(state.roomId);
        }

        lock (_processedSeqs)
        {
            _processedSeqs.Remove(state.playerA.playerId);
            _processedSeqs.Remove(state.playerB.playerId);
        }

        if (_aiRoomIds.Contains(state.roomId))
        {
            int humanId = state.playerA.playerId > 0 ? state.playerA.playerId : state.playerB.playerId;
            var humanConn = _server.AccountManager.GetConnectionById(humanId);
            if (humanConn != null) humanConn.ClearRoomId();
            lock (_lock)
            {
                _aiPlayersByPlayerId.Remove(state.playerA.playerId);
                _aiPlayersByPlayerId.Remove(state.playerB.playerId);
                _aiRoomIds.Remove(state.roomId);
                _tutorialGameIds.Remove(state.roomId);
            }
        }
    }

    private void SendSituationChange(GameState state, int newSituation)
    {
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_SITUATION_CHANGE,
            gameId = state.gameId,
            situation = newSituation
        };

        BroadcastToPlayers(state, msg);
        _server.SendToSpectators(state.roomId, JsonUtility.ToJson(msg));

        Debug.Log($"[GameManager] Game {state.gameId} situation changed to {(GameSituation)newSituation}");
    }

    private void SendSituationDrawToPlayer(GameState state, int playerId)
    {
        var drawnCards = GameLogic.DrawSituationCards(state, playerId);
        var player = state.GetPlayer(playerId);
        int availableSlots = player != null ? GameLogic.GetAvailableHandSlots(player) : 8;
        int rawRequired = drawnCards.Count >= 5 ? 5 : drawnCards.Count;
        int maxSelect = 5 < availableSlots ? 5 : availableSlots;
        int requiredCount = rawRequired < maxSelect ? rawRequired : maxSelect;

        if (drawnCards.Count < 5 && availableSlots > 0)
        {
            var allIndices = new List<int>();
            for (int i = 0; i < drawnCards.Count; i++) allIndices.Add(i);
            GameLogic.SelectSituationHand(state, playerId, allIndices);
            return;
        }

        var cardDataList = new List<CardInfo>();

        foreach (var cardId in drawnCards)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card != null)
            {
                cardDataList.Add(new CardInfo
                {
                    cardId = card.cardId,
                    cardName = card.cardName,
                    cardType = (int)card.cardType,
                    level = card.level,
                    effects = card.effects
                });
            }
        }

        var wrapper = new SituationDrawData
        {
            gameId = state.gameId,
            cards = cardDataList,
            situation = state.currentSituation,
            requiredCount = requiredCount
        };

        var reply = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_SITUATION_DRAW,
            gameId = state.gameId,
            data = JsonUtility.ToJson(wrapper)
        };
        SendToGamePlayer(state, playerId, JsonUtility.ToJson(reply));
    }

    private void HandleSituationSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (state.phase != GamePhase.SituationDraw)
        {
            SendGameError(connection, "当前不是局势抽牌阶段");
            SendAck(connection, message.seq);
            return;
        }

        List<int> keptIndices;
        try
        {
            var selectData = JsonUtility.FromJson<InitialSelectData>(message.data);
            keptIndices = selectData?.keptIndices ?? new List<int>();
        }
        catch
        {
            SendGameError(connection, "选择的卡牌数据格式错误");
            SendAck(connection, message.seq);
            return;
        }

        if (!GameLogic.SelectSituationHand(state, connection.PlayerId, keptIndices))
        {
            SendGameError(connection, "局势手牌选择失败");
            SendAck(connection, message.seq);
            return;
        }

        var confirmMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_SITUATION_SELECT,
            gameId = state.gameId
        };
        SendToGamePlayer(state, connection.PlayerId, JsonUtility.ToJson(confirmMsg));

        SendAck(connection, message.seq);
    }

    private void HandleDivinationSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            connection.Disconnect();
            return;
        }
        int playerId = connection.PlayerId;
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!state.pendingDivination || state.pendingDivinationPlayerId != playerId)
        {
            SendAck(connection, message.seq);
            return;
        }

        List<int> keptIndices;
        try
        {
            var data = JsonUtility.FromJson<DivinationSelectData>(message.data);
            keptIndices = data?.keptIndices ?? new List<int>();
        }
        catch
        {
            keptIndices = new List<int>();
        }

        var player = state.GetPlayer(playerId);
        if (player == null || state.pendingDivinationCardIds == null)
        {
            SendAck(connection, message.seq);
            return;
        }

        var kept = new HashSet<int>(keptIndices);
        var topCards = new List<int>(state.pendingDivinationCardIds);
        var toBottom = new List<int>();
        var toTop = new List<int>();

        for (int i = 0; i < topCards.Count; i++)
        {
            if (kept.Contains(i))
                toBottom.Add(topCards[i]);
            else
                toTop.Add(topCards[i]);
        }

        for (int i = toTop.Count - 1; i >= 0; i--)
            state.sharedDrawPileCardIds.Insert(0, toTop[i]);

        for (int i = 0; i < toBottom.Count; i++)
            state.sharedDrawPileCardIds.Add(toBottom[i]);

        GameLogic.LogDrawPile("DivinationSelect-占卜选择完成", state, $"toTop=[{string.Join(",", toTop)}] toBottom=[{string.Join(",", toBottom)}]");

        int capturedDivX = state.pendingDivinationX;

        state.pendingDivination = false;
        state.pendingDivinationPlayerId = 0;
        state.pendingDivinationX = 0;

        if (player != null)
        {
            player.totalDivinationsThisGame += capturedDivX;

            if (player.activePassiveIds != null)
            {
                if (player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_1B) && capturedDivX > 0)
                {
                    var kzOpponent = state.GetOpponent(playerId);
                    if (kzOpponent != null)
                    {
                        var kzStats = new GameStats();
                        kzStats.SetMagicDamage(capturedDivX);
                        BuffSystem.ApplyBuffEffects(kzStats, player, kzOpponent);
                        BuffSystem.ApplyShieldBlock(kzStats, kzOpponent);
                        int kzDmg = kzStats.TotalOffensiveValue();
                        if (kzDmg > 0)
                            kzOpponent.hp -= kzDmg;
                    }
                }

                if (player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_2B))
                {
                    BuffSystem.AddShieldToPlayer(player, 1);
                }
            }
        }

        bool hasCard150InBottom = false;
        foreach (int cid in toBottom)
        {
            if (cid == 150) { hasCard150InBottom = true; break; }
        }
        if (hasCard150InBottom)
        {
            var kz150Opponent = state.GetOpponent(playerId);
            if (kz150Opponent != null && player != null)
            {
                var kz150Stats = new GameStats();
                kz150Stats.SetMagicDamage(4);
                BuffSystem.ApplyBuffEffects(kz150Stats, player, kz150Opponent);
                BuffSystem.ApplyShieldBlock(kz150Stats, kz150Opponent);
                int kz150Dmg = kz150Stats.TotalOffensiveValue();
                if (kz150Dmg > 0)
                    kz150Opponent.hp -= kz150Dmg;
            }
        }

        state.pendingDivinationCardIds = null;

        if (state.foreseeFuturePending && state.foreseeFuturePlayerId == playerId)
        {
            var foreseePlayer = state.GetPlayer(playerId);
            if (foreseePlayer != null)
            {
                int drawn = GameLogic.DrawCardsToHand(state, foreseePlayer, 1);
                if (drawn > 0 && state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    var topCard = CardLibrary.GetCardById(topCardId);
                    if (topCard != null && (int)topCard.cardType == state.foreseeFutureDiscardType)
                    {
                        GameLogic.DrawCardsToHand(state, foreseePlayer, 1);
                    }
                }
            }
            state.foreseeFuturePending = false;
            state.foreseeFuturePlayerId = 0;
            state.foreseeFutureDiscardType = -1;
        }

        state.resolveCompleteFromPlayerA = false;
        state.resolveCompleteFromPlayerB = false;

        SendStateUpdate(state);

        if (state.phase == GamePhase.Ended)
        {
            SendGameEnd(state);
        }
        else
        {
            SendActionRequestToTurnPlayer(state);
        }

        SendAck(connection, message.seq);
    }

    private void HandleDeckSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            connection.Disconnect();
            return;
        }
        int playerId = connection.PlayerId;
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!state.pendingDeckSelect || state.pendingDeckSelectPlayerId != playerId)
        {
            SendAck(connection, message.seq);
            return;
        }

        int selectedIndex;
        try
        {
            var data = JsonUtility.FromJson<DeckSelectData>(message.data);
            selectedIndex = data != null ? data.selectedIndex : -1;
        }
        catch
        {
            selectedIndex = -1;
        }

        var player = state.GetPlayer(playerId);
        if (player == null || state.pendingDeckSelectCardIds == null)
        {
            SendAck(connection, message.seq);
            return;
        }

        if (selectedIndex >= 0 && selectedIndex < state.pendingDeckSelectCardIds.Count)
        {
            int chosenCardId = state.pendingDeckSelectCardIds[selectedIndex];
            GameLogic.AddCardToHandIfRoom(state, player, chosenCardId);
        }

        if (state.pendingDeckSelectOriginalIndices != null && state.pendingDeckSelectOriginalIndices.Count == state.pendingDeckSelectCardIds.Count)
        {
            var unchosenPairs = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int, int>>();
            for (int i = 0; i < state.pendingDeckSelectCardIds.Count; i++)
            {
                if (i == selectedIndex) continue;
                unchosenPairs.Add(new System.Collections.Generic.KeyValuePair<int, int>(
                    state.pendingDeckSelectOriginalIndices[i], state.pendingDeckSelectCardIds[i]));
            }
            unchosenPairs.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var pair in unchosenPairs)
            {
                int insertPos = pair.Key;
                if (insertPos > state.sharedDrawPileCardIds.Count)
                    insertPos = state.sharedDrawPileCardIds.Count;
                state.sharedDrawPileCardIds.Insert(insertPos, pair.Value);
            }
            GameLogic.LogDrawPile("DeckSelect-牌堆选择放回", state, $"unchosen={unchosenPairs.Count}");
        }

        state.pendingDeckSelect = false;
        state.pendingDeckSelectPlayerId = 0;
        state.pendingDeckSelectCardIds = null;
        state.pendingDeckSelectOriginalIndices = null;

        state.resolveCompleteFromPlayerA = false;
        state.resolveCompleteFromPlayerB = false;

        SendStateUpdate(state);

        if (state.phase == GamePhase.Ended)
        {
            SendGameEnd(state);
        }
        else
        {
            SendActionRequestToTurnPlayer(state);
        }

        SendAck(connection, message.seq);
    }

    private void HandleOpponentHandSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            connection.Disconnect();
            return;
        }
        int playerId = connection.PlayerId;
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!state.pendingOpponentHandSelect || state.pendingOpponentHandSelectCasterId != playerId)
        {
            SendAck(connection, message.seq);
            return;
        }

        int selectedIndex;
        try
        {
            var data = JsonUtility.FromJson<OpponentHandSelectData>(message.data);
            selectedIndex = data?.selectedIndex ?? -1;
        }
        catch
        {
            selectedIndex = -1;
        }

        if (selectedIndex < 0 || state.pendingOpponentHandSelectCardIds == null || selectedIndex >= state.pendingOpponentHandSelectCardIds.Count)
        {
            SendAck(connection, message.seq);
            return;
        }

        int discardCardId = state.pendingOpponentHandSelectCardIds[selectedIndex];
        var opponent = state.GetOpponent(playerId);
        if (opponent != null && opponent.handCardIds != null)
        {
            int idx = opponent.handCardIds.IndexOf(discardCardId);
            if (idx >= 0)
            {
                opponent.handCardIds.RemoveAt(idx);
                opponent.discardPileCardIds.Add(discardCardId);
                GameLogic.ShiftRevealedIndicesAfterRemove(opponent, idx);
            }
        }

        state.pendingOpponentHandSelect = false;
        state.pendingOpponentHandSelectCasterId = 0;
        state.pendingOpponentHandSelectCardIds = null;

        SendStateUpdate(state);

        if (state.phase == GamePhase.Ended)
        {
            SendGameEnd(state);
        }
        else
        {
            SendActionRequestToTurnPlayer(state);
        }

        SendAck(connection, message.seq);
    }

    private void SendStateUpdate(GameState state)
    {
        var msgPlayerA = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_STATE_UPDATE,
            gameId = state.gameId,
            data = SerializeGameState(state, state.playerA.playerId)
        };
        var msgPlayerB = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_STATE_UPDATE,
            gameId = state.gameId,
            data = SerializeGameState(state, state.playerB.playerId)
        };
        SendToGamePlayer(state, state.playerA.playerId, JsonUtility.ToJson(msgPlayerA));
        SendToGamePlayer(state, state.playerB.playerId, JsonUtility.ToJson(msgPlayerB));
        _server.SendToSpectators(state.roomId, JsonUtility.ToJson(msgPlayerA));
    }

    private string SerializeGameState(GameState state, int targetPlayerId)
    {
        var data = new GameStateData
        {
            gameId = state.gameId,
            phase = (int)state.phase,
            currentTurnPlayerId = state.currentTurnPlayerId,
            firstPlayerId = state.firstPlayerId,
            sharedDrawPileCount = state.sharedDrawPileCardIds?.Count ?? 0,
            playerA = PlayerStateToData(state.playerA, targetPlayerId, state),
            playerB = PlayerStateToData(state.playerB, targetPlayerId, state),
            fieldCardId = state.fieldCardId,
            startlingDanceNotification = state.startlingDanceNotification,
            currentSituation = state.currentSituation,
            turnNumber = state.turnNumber,
            stanceDiscardCardId = state.stanceDiscardCardId,
            stanceDiscardPlayerId = state.stanceDiscardPlayerId
        };
        return JsonUtility.ToJson(data);
    }

    private static readonly List<int> _emptyCardIds = new List<int>();

    private static List<int> DeriveRevealedCardIdsFromPositions(GamePlayerState player)
    {
        var result = new List<int>();
        if (player.revealedCardIds == null || player.handCardIds == null) return result;
        foreach (int idx in player.revealedCardIds)
            if (idx >= 0 && idx < player.handCardIds.Count)
                result.Add(player.handCardIds[idx]);
        return result;
    }

    private PlayerStateData PlayerStateToData(GamePlayerState player, int targetPlayerId, GameState state)
    {
        if (player == null) return null;
        var isSelf = player.playerId == targetPlayerId;
        var enhanceActive = new List<int>();
        var instantActive = new List<int>();
        if (isSelf && player.handCardIds != null)
        {
            foreach (int cid in player.handCardIds)
            {
                var card = CardLibrary.GetCardById(cid);
                if (card != null && card.keyword.HasFlag(CardKeyword.Enhance)
                    && EnhanceSystem.EvaluateEnhanceCondition(state, player, card))
                    enhanceActive.Add(cid);
                var effectiveKw = GameLogic.GetEffectiveKeywords(card, player);
                if (effectiveKw.HasFlag(CardKeyword.Instant))
                    instantActive.Add(cid);
            }
        }
        List<int> handIdsForTarget;
        if (isSelf)
        {
            handIdsForTarget = player.handCardIds;
        }
        else
        {
            var src = player.handCardIds;
            if (src == null || src.Count == 0)
            {
                handIdsForTarget = _emptyCardIds;
            }
            else
            {
                handIdsForTarget = new List<int>(src.Count);
                var revealedPositions = player.revealedCardIds ?? new List<int>();
                for (int i = 0; i < src.Count; i++)
                    handIdsForTarget.Add(revealedPositions.Contains(i) ? src[i] : 0);
            }
        }

        return new PlayerStateData
        {
            playerId = player.playerId,
            playerName = player.playerName,
            characterId = player.characterId,
            hp = player.hp,
            maxHp = player.maxHp,
            handCardCount = player.handCardIds?.Count ?? 0,
            handCardLimit = GameLogic.MAX_HAND_SIZE,
            handCardIds = handIdsForTarget,
            discardPileCount = player.discardPileCardIds?.Count ?? 0,
            discardPileCardIds = isSelf ? player.discardPileCardIds : null,
            playCount = player.playCount,
            damageTakenLastTurn = player.damageTakenLastTurn,
            buffs = player.buffs,
            nullifySpecialThisTurn = player.nullifySpecialThisTurn,
            damageDealtThisTurn = player.damageDealtThisTurn,
            cardsPlayedThisTurn = player.cardsPlayedThisTurn,
            actionCardsPlayedThisTurn = player.actionCardsPlayedThisTurn,
            playedOraThisTurn = player.playedOraThisTurn,
            permanentPhysicalDamageBonus = player.permanentPhysicalDamageBonus,
            lastPlayedWasResponded = player.lastPlayedWasResponded,
            revealedCardIds = DeriveRevealedCardIdsFromPositions(player),
            enhanceActiveCardIds = enhanceActive,
            instantActiveCardIds = instantActive,
            stanceCardId = player.stanceCardId,
            stanceDamageReceived = player.stanceDamageReceived,
            stanceTurnsRemaining = player.stanceTurnsRemaining,
            successfulResponseCount = player.successfulResponseCount,
            totalDamageInstances = player.totalDamageInstances,
            ownTurnsCompleted = player.ownTurnsCompleted,
            lastPlayedWasSpell = player.lastPlayedWasSpell
        };
    }



    private void HandleRespond(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        string error;
        var card = GameLogic.RequestRespondPlay(state, connection.PlayerId, message.handIndex, out error);
        if (card == null)
        {
            SendGameError(connection, error);
            SendAck(connection, message.seq);
            return;
        }

        state.responseAckFromPlayerA = false;
        state.responseAckFromPlayerB = false;
        state.respondCardId = card.cardId;
        state.respondPlayerId = connection.PlayerId;
        state.pendingCardNullified = card.responseNullifies;

        var opponent = state.GetOpponent(connection.PlayerId);

        var responseInfoMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_RESPONSE_INFO,
            gameId = state.gameId,
            cardId = state.pendingCardId,
            handIndex = card.cardId
        };
        SendToGamePlayer(state, state.pendingPlayedByPlayerId, JsonUtility.ToJson(responseInfoMsg));

        SendAck(connection, message.seq);
        Debug.Log($"[GameManager] Respond received: {card.cardName} by {connection.PlayerId}, waiting for acks");
    }

    private void HandleDiscardSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            connection.Disconnect();
            return;
        }
        int playerId = connection.PlayerId;
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (state.phase != GamePhase.DiscardSelect)
        {
            Debug.Log($"Player {playerId} sent discard select but phase is {state.phase}");
            return;
        }
        if (state.pendingDiscardByPlayerId != playerId)
        {
            return;
        }

        int[] handIndices = message.handIndices;
        if (handIndices == null || handIndices.Length == 0)
        {
            if (message.handIndex >= 0)
                handIndices = new int[] { message.handIndex };
            else
                return;
        }

        var player = state.GetPlayer(playerId);
        if (player == null) return;

        System.Array.Sort(handIndices);
        for (int i = handIndices.Length - 1; i >= 0; i--)
        {
            int idx = handIndices[i];
            if (idx < 0 || idx >= player.handCardIds.Count) continue;
            int removedCardId = player.handCardIds[idx];
            player.handCardIds.RemoveAt(idx);
            GameLogic.ShiftRevealedIndicesAfterRemove(player, idx);
            player.discardPileCardIds.Add(removedCardId);

            if (removedCardId == 113)
            {
                player.discardPileCardIds.RemoveAt(player.discardPileCardIds.Count - 1);
                GameLogic.AddCardToHandIfRoom(state, player, 113);
            }

            var card = CardLibrary.GetCardById(state.pendingDiscardCardId);
            if (card != null && card.HasEffect("discard_and_check_instant"))
            {
                var discardedCard = CardLibrary.GetCardById(removedCardId);
                if (discardedCard != null)
                {
                    var effectiveKW = GameLogic.GetEffectiveKeywords(discardedCard, player);
                    if (effectiveKW.HasFlag(CardKeyword.Instant))
                    {
                        BuffSystem.ClearPlayerBuffs(state.GetOpponent(playerId));
                    }
                }
            }
        }

        var pendingCard = CardLibrary.GetCardById(state.pendingDiscardCardId);
        bool isDiscardAndCheckInstant = pendingCard != null && pendingCard.HasEffect("discard_and_check_instant");
        bool isForeseeFuture = pendingCard != null && pendingCard.cardId == 109;
        var opponent = state.GetOpponent(playerId);

        int resolvedCardId = state.pendingDiscardCardId;

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;
        state.pendingDiscardCardId = 0;
        state.pendingDiscardByPlayerId = 0;
        state.pendingCardWasRevealed = false;
        state.phase = GamePhase.Playing;

        if (isForeseeFuture)
        {
            int discardedCardId = player.discardPileCardIds[player.discardPileCardIds.Count - 1];
            var discardedCard = CardLibrary.GetCardById(discardedCardId);
            state.foreseeFutureDiscardType = discardedCard != null ? (int)discardedCard.cardType : -1;
            state.foreseeFuturePlayerId = playerId;

            int scryCount = System.Math.Min(5, state.sharedDrawPileCardIds.Count);
            if (scryCount > 0)
            {
                state.pendingDivinationCardIds = new System.Collections.Generic.List<int>();
                for (int i = 0; i < scryCount; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, scryCount);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = playerId;
                state.pendingDivinationX = scryCount;
                state.foreseeFuturePending = true;
                GameLogic.LogDrawPile("ForeseeFuture-预见未来", state, $"scryCount={scryCount}");
            }
            else
            {
                GameLogic.DrawCardsToHand(state, player, 1);
                if (state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    var topCard = CardLibrary.GetCardById(topCardId);
                    if (topCard != null && (int)topCard.cardType == state.foreseeFutureDiscardType)
                    {
                        GameLogic.DrawCardsToHand(state, player, 1);
                    }
                }
            }
            player.playCount--;

            SendResolveResult(state, new GameStats(), resolvedCardId);
            SendAck(connection, message.seq);
            return;
        }

        if (isDiscardAndCheckInstant)
        {
            bool isInstant = GameLogic.GetEffectiveKeywords(pendingCard, player).HasFlag(CardKeyword.Instant);
            if (!isInstant)
                player.playCount--;

            opponent.hp -= 3;
            if (opponent.hp < 0) opponent.hp = 0;
            opponent.damageTakenThisTurn += 3;

            if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
                state.phase = GamePhase.Ended;

            var finalStats = new GameStats();
            finalStats.SetPhysicalDamage(3);
            SendResolveResult(state, finalStats, resolvedCardId);
        }
        else
        {
            int oraCount = 0;
            if (pendingCard != null && pendingCard.effects != null)
            {
                foreach (var e in pendingCard.effects)
                    if (e.key == "discard_and_add_ora")
                        oraCount = e.value;
            }
            for (int i = 0; i < oraCount; i++)
            {
                if (player.handCardIds != null && player.handCardIds.Count < GameLogic.MAX_HAND_SIZE)
                    player.handCardIds.Add(1);
            }
            player.playCount--;

            var stats = new GameStats();
            SendResolveResult(state, stats, resolvedCardId);
        }

        SendAck(connection, message.seq);
    }

    private void HandleProjectionSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            connection.Disconnect();
            return;
        }
        int playerId = connection.PlayerId;
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!state.pendingProjectionSelect)
        {
            SendAck(connection, message.seq);
            return;
        }
        if (state.pendingProjectionPlayerId != playerId)
        {
            SendAck(connection, message.seq);
            return;
        }

        int discardIndex = message.handIndex;
        var player = state.GetPlayer(playerId);
        if (player == null || player.discardPileCardIds == null)
        {
            SendAck(connection, message.seq);
            return;
        }
        if (discardIndex < 0 || discardIndex >= player.discardPileCardIds.Count)
        {
            SendAck(connection, message.seq);
            return;
        }

        int selectedCardId = player.discardPileCardIds[discardIndex];
        var selectedCard = CardLibrary.GetCardById(selectedCardId);
        if (selectedCard == null || selectedCard.cardType == CardType.Special
            || selectedCard.HasEffect("projection_magic")
            || !GameLogic.IsCardLevelPlayable(state, selectedCard)
            || selectedCardId == 139 || selectedCardId == 143)
        {
            SendAck(connection, message.seq);
            return;
        }

        player.discardPileCardIds.RemoveAt(discardIndex);
        state.pendingProjectionSelect = false;
        state.pendingProjectionPlayerId = 0;

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;
        state.pendingDiscardCardId = 0;
        state.pendingDiscardByPlayerId = 0;
        state.pendingCardWasRevealed = false;

        state.pendingCardId = selectedCardId;
        state.pendingPlayedByPlayerId = playerId;
        state.isProjectionAutoPlay = true;
        state.preResolvedChoiceIndex = -1;

        state.playerA.confirmedCurrentPlay = true;
        state.playerB.confirmedCurrentPlay = true;

        var selectedGameCard = CardLibrary.GetCardById(selectedCardId);
        var effectiveKw = selectedGameCard != null ? GameLogic.GetEffectiveKeywords(selectedGameCard, player) : CardKeyword.None;
        if (effectiveKw.HasFlag(CardKeyword.Choice) && selectedGameCard.choiceOptions != null && selectedGameCard.choiceOptions.Count > 0)
        {
            state.pendingChoiceCardActive = true;
            state.pendingChoiceCardPlayerId = playerId;
            SendChoiceCardRequest(state, selectedGameCard, playerId);
            SendAck(connection, message.seq);
            return;
        }

        var stats = GameLogic.ResolveCard(state);
        state.isProjectionAutoPlay = false;
        if (state.foreseeFuturePending)
        {
            SendResolveResult(state, new GameStats(), selectedCardId);
            SendAck(connection, message.seq);
            return;
        }
        if (state.phase != GamePhase.Ended && state.phase != GamePhase.DiscardSelect)
            state.phase = GamePhase.Playing;

        if (state.pendingRevealChoiceActive)
        {
            SendRevealChoiceRequest(state);
            state.pendingProjectionDisplayCardId = 0;
            SendAck(connection, message.seq);
            return;
        }

        state.pendingProjectionDisplayCardId = selectedCardId;
        SendResolveResult(state, stats, selectedCardId);
        state.pendingProjectionDisplayCardId = 0;
        SendAck(connection, message.seq);
    }

    private void HandleResponseAck(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        if (state.respondPlayerId > 0)
        {
            int respondPid = state.respondPlayerId;
            int respondCardId = state.respondCardId;
            state.respondPlayerId = 0;

            var respondPlayer = state.GetPlayer(respondPid);
            int handIndex = -1;
            if (respondPlayer != null && respondPlayer.handCardIds != null)
            {
                for (int i = 0; i < respondPlayer.handCardIds.Count; i++)
                {
                    if (respondPlayer.handCardIds[i] == respondCardId)
                    {
                        handIndex = i;
                        break;
                    }
                }
            }
            if (handIndex < 0)
            {
                Debug.LogWarning($"[GameManager] HandleResponseAck: respondCardId={respondCardId} not found in pid={respondPid} hand, skipping (likely duplicate ack)");
                SendAck(connection, message.seq);
                return;
            }
            var respondStats = GameLogic.ResolveRespondCard(state, respondPid, handIndex);
            SendResolveResult(state, respondStats, respondCardId, isResponseResolve: true);
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);
            SendResolveResult(state, stats, resolvedCardId);
        }
        else
        {
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);

            if (state.pendingRevealChoiceActive)
            {
                SendRevealChoiceRequest(state);
                SendAck(connection, message.seq);
                return;
            }

            SendResolveResult(state, stats, resolvedCardId);
        }

        SendAck(connection, message.seq);
    }

    private void HandleResolveComplete(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        if (state.pendingDivination)
        {
            SendAck(connection, message.seq);
            return;
        }

        if (state.pendingOpponentHandSelect)
        {
            SendAck(connection, message.seq);
            return;
        }

        if (connection.PlayerId == state.playerA.playerId)
            state.resolveCompleteFromPlayerA = true;
        else if (connection.PlayerId == state.playerB.playerId)
            state.resolveCompleteFromPlayerB = true;

        if (state.resolveCompleteFromPlayerA && state.resolveCompleteFromPlayerB)
        {
            SendStateUpdate(state);

            state.resolveCompleteFromPlayerA = false;
            state.resolveCompleteFromPlayerB = false;

            if (state.pendingProjectionOnSkillTriggerPlayerId > 0)
            {
                int pid = state.pendingProjectionOnSkillTriggerPlayerId;
                state.pendingProjectionOnSkillTriggerPlayerId = 0;

                state.pendingCardId = 71;
                state.pendingPlayedByPlayerId = pid;
                state.isProjectionAutoPlay = true;

                state.playerA.confirmedCurrentPlay = true;
                state.playerB.confirmedCurrentPlay = true;
                state.pendingCardNullified = false;

                var projStats = GameLogic.ResolveCard(state);
                SendResolveResult(state, projStats, 71);
                SendAck(connection, message.seq);
                return;
            }

            if (state.phase == GamePhase.DiscardSelect)
            {
                SendAck(connection, message.seq);
                return;
            }

            if (state.pendingProjectionSelect)
            {
                SendAck(connection, message.seq);
                return;
            }

            if (state.pendingDivination)
            {
                SendAck(connection, message.seq);
                return;
            }

            if (state.phase == GamePhase.Ended)
            {
                SendGameEnd(state);
                SendAck(connection, message.seq);
                return;
            }

            if (state.phase != GamePhase.Playing)
            {
                SendAck(connection, message.seq);
                return;
            }

            SendActionRequestToTurnPlayer(state);
        }

        SendAck(connection, message.seq);
    }

    private void BroadcastToPlayers(GameState state, NetworkMessage message)
    {
        var json = JsonUtility.ToJson(message);
        BroadcastToGamePlayers(state, json);
    }

    private void SendGameError(Server.ClientConnection connection, string error)
    {
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_ERROR,
            msg = error
        };
        connection.Send(JsonUtility.ToJson(msg));
    }

    public void TrimProcessedSeqs(int clientId, int keepCount = 100)
    {
        lock (_processedSeqs)
        {
            if (!_processedSeqs.TryGetValue(clientId, out var set) || set.Count <= keepCount) return;
            var sorted = new List<int>(set);
            sorted.Sort();
            var toRemove = new List<int>();
            int removeCount = sorted.Count - keepCount;
            for (int i = 0; i < removeCount; i++)
                toRemove.Add(sorted[i]);
            foreach (int s in toRemove)
                set.Remove(s);
        }
    }

    public void RemoveGameByRoom(int roomId)
    {
        lock (_lock)
        {
            _games.Remove(roomId);
        }
    }

    private void HandleForfeit(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId)) return;
        if (!TryGetGame(roomId, out GameState state)) return;

        Debug.Log($"[GameManager] Player {connection.AccountName} forfeited game in room {roomId}");
        lock (_lock)
        {
            _games.Remove(roomId);
        }
    }

    public bool HasGame(int roomId)
    {
        lock (_lock)
        {
            return _games.ContainsKey(roomId);
        }
    }

    public bool IsPlayerInGame(int roomId, int playerId)
    {
        if (!TryGetGame(roomId, out GameState state)) return false;
        return state.playerA.playerId == playerId || state.playerB.playerId == playerId;
    }

    public void ResumeGameForPlayer(int roomId, Server.ClientConnection connection)
    {
        if (!TryGetGame(roomId, out GameState state)) return;

        int playerId = connection.PlayerId;
        if (state.playerA.playerId != playerId && state.playerB.playerId != playerId)
        {
            Debug.Log($"[GameManager] Player {playerId} is not in game {state.gameId}, cannot resume");
            return;
        }

        Debug.Log($"[GameManager] Resuming game {state.gameId} for player {connection.AccountName}({playerId})");

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_START,
            gameId = state.gameId,
            data = SerializeGameState(state, playerId)
        };
        connection.Send(JsonUtility.ToJson(msg));

        if (state.phase == GamePhase.Playing && state.currentTurnPlayerId > 0)
        {
            SendTurnStart(state, state.currentTurnPlayerId);
        }
    }

    private void SendRevealChoiceRequest(GameState state)
    {
        var opponent = state.GetOpponent(state.pendingRevealChoiceByPlayerId);
        int count = opponent?.handCardIds?.Count ?? 0;
        var options = new List<ClientChoiceOption>();
        var revealedPositions = opponent.revealedCardIds ?? new List<int>();
        for (int i = 0; i < count; i++)
            options.Add(new ClientChoiceOption { description = "", revealedCardId = revealedPositions.Contains(i) ? opponent.handCardIds[i] : 0 });

        var card = CardLibrary.GetCardById(state.pendingRevealChoiceCardId);
        var choiceInfo = new ChoiceRequestInfo
        {
            cardId = state.pendingRevealChoiceCardId,
            cardName = card != null ? card.cardName : "选择手牌",
            cardType = card != null ? (int)card.cardType : 0,
            options = options,
            revealMode = true,
            revealedCardIds = DeriveRevealedCardIdsFromPositions(opponent)
        };

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_CHOICE_REQUEST,
            gameId = state.gameId,
            data = JsonUtility.ToJson(choiceInfo)
        };
        SendToGamePlayer(state, state.pendingRevealChoiceByPlayerId, JsonUtility.ToJson(msg));
    }

    private void SendChoiceCardRequest(GameState state, GameCard card, int playerId)
    {
        var options = new List<ClientChoiceOption>();
        if (card.choiceOptions != null)
        {
            for (int i = 0; i < card.choiceOptions.Count; i++)
            {
                var opt = card.choiceOptions[i];
                options.Add(new ClientChoiceOption { description = opt.description, effects = opt.effects });
            }
        }
        var choiceInfo = new ChoiceRequestInfo
        {
            cardId = card.cardId,
            cardName = card.cardName,
            cardType = (int)card.cardType,
            options = options,
            revealMode = false
        };
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_CHOICE_REQUEST,
            gameId = state.gameId,
            data = JsonUtility.ToJson(choiceInfo)
        };
        SendToGamePlayer(state, playerId, JsonUtility.ToJson(msg));
    }

    private void HandleChoiceSelect(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        if (state.pendingRevealChoiceActive)
        {
            if (connection.PlayerId != state.pendingRevealChoiceByPlayerId)
            {
                SendAck(connection, message.seq);
                return;
            }
            state.revealChoiceIndex = message.choiceIndex;
            state.pendingRevealChoiceActive = false;
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);
            SendResolveResult(state, stats, resolvedCardId);
            SendAck(connection, message.seq);
            return;
        }

        if (state.pendingChoiceCardActive)
        {
            if (connection.PlayerId != state.pendingChoiceCardPlayerId)
            {
                SendAck(connection, message.seq);
                return;
            }
            state.preResolvedChoiceIndex = message.choiceIndex;
            state.pendingChoiceCardActive = false;
            state.pendingChoiceCardPlayerId = 0;
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);
            state.isProjectionAutoPlay = false;
            if (state.phase != GamePhase.Ended && state.phase != GamePhase.DiscardSelect)
                state.phase = GamePhase.Playing;
            state.pendingProjectionDisplayCardId = resolvedCardId;
            SendResolveResult(state, stats, resolvedCardId);
            state.pendingProjectionDisplayCardId = 0;
            SendAck(connection, message.seq);
            return;
        }

        SendAck(connection, message.seq);
    }


    [Serializable]
    private class InitialDrawData
    {
        public int gameId;
        public List<CardInfo> cards;
        public int firstPlayerId;
        public string myPlayerName;
        public string opponentPlayerName;
        public int initialHp;
        public string myCharacterId;
        public string opponentCharacterId;
    }

    [Serializable]
    private class InitialSelectConfirmData
    {
        public int gameId;
        public List<CardInfo> handCards;
    }

    [Serializable]
    private class SituationDrawData
    {
        public int gameId;
        public List<CardInfo> cards;
        public int situation;
        public int requiredCount;
    }

    [Serializable]
    private class InitialSelectData
    {
        public List<int> keptIndices;
    }

    [Serializable]
    private class GameEndData
    {
        public int winnerPlayerId;
        public string winnerPlayerName;
        public int playerAScore;
        public int playerBScore;
    }

    [Serializable]
    private class TurnStartData
    {
        public int turnPlayerId;
        public int playCount;
        public string stateJson;
    }

    [Serializable]
    private class GameStateData
    {
        public int gameId;
        public int phase;
        public int currentTurnPlayerId;
        public int firstPlayerId;
        public int sharedDrawPileCount;
        public PlayerStateData playerA;
        public PlayerStateData playerB;
        public int fieldCardId;
        public string startlingDanceNotification;
        public int currentSituation;
        public int turnNumber;
        public int stanceDiscardCardId;
        public int stanceDiscardPlayerId;
    }

    [Serializable]
    private class PlayerStateData
    {
        public int playerId;
        public string playerName;
        public string characterId;
        public int hp;
        public int maxHp;
        public int handCardCount;
        public int handCardLimit;
        public List<int> handCardIds;
        public int discardPileCount;
        public List<int> discardPileCardIds;
        public int playCount;
        public int damageTakenLastTurn;
        public List<PlayerBuff> buffs;
        public bool nullifySpecialThisTurn;
        public bool damageDealtThisTurn;
        public int cardsPlayedThisTurn;
        public int actionCardsPlayedThisTurn;
        public bool playedOraThisTurn;
        public int permanentPhysicalDamageBonus;
        public bool lastPlayedWasResponded;
        public List<int> revealedCardIds;
        public List<int> enhanceActiveCardIds;
        public List<int> instantActiveCardIds;
        public int stanceCardId;
        public int stanceDamageReceived;
        public int stanceTurnsRemaining;
        public int successfulResponseCount;
        public int totalDamageInstances;
        public int ownTurnsCompleted;
        public bool lastPlayedWasSpell;
    }

    public void AISelectInitialHand(GameState state, int playerId, List<int> keptIndices)
    {
        if (!GameLogic.SelectInitialHand(state, playerId, keptIndices)) return;
        SendInitialSelectConfirm(state, playerId);
        if (state.BothInitialSelected())
        {
            GameLogic.StartPlayingPhase(state);
            SendGameStart(state);
            SendTurnStart(state, state.currentTurnPlayerId);
            SendActionRequestToTurnPlayer(state);
        }
    }

    public void AIPlayCard(GameState state, int roomId, int playerId, int handIndex, int choiceIndex = -1)
    {
        string error;
        var card = GameLogic.RequestPlayCard(state, playerId, handIndex, out error);
        if (card == null)
        {
            AIEndTurn(state, roomId, playerId);
            return;
        }
        var effectiveKW = GameLogic.GetEffectiveKeywords(card, state.GetPlayer(playerId));
        if (effectiveKW.HasFlag(CardKeyword.Choice))
        {
            state.preResolvedChoiceIndex = choiceIndex >= 0 ? choiceIndex : 0;
        }
        var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
        if (pendingPlayer != null && pendingPlayer.startlingDanceNextCardUnresponsive)
        {
            state.startlingDancePendingUnresponsive = true;
            pendingPlayer.startlingDanceNextCardUnresponsive = false;
        }
        var opponent = state.GetOpponent(playerId);
        var cardData = new CardInfo
        {
            cardId = card.cardId,
            cardName = card.cardName,
            cardType = (int)card.cardType,
            level = card.level,
            effects = card.effects
        };
        var respondableIndices = GameLogic.GetRespondableHandIndices(opponent, state);
        var confirmData = new ConfirmRequestDTO
        {
            playedByPlayerId = playerId,
            playedByPlayerName = state.GetPlayer(playerId)?.playerName,
            card = cardData,
            canRespond = respondableIndices.Count > 0,
            respondableHandIndices = respondableIndices
        };
        var confirmMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_CONFIRM_REQUEST,
            gameId = state.gameId,
            data = JsonUtility.ToJson(confirmData)
        };
        SendToGamePlayer(state, opponent.playerId, JsonUtility.ToJson(confirmMsg));
    }

    public void AIConfirmPlay(GameState state, int roomId, int playerId)
    {
        string error;
        bool allConfirmed = GameLogic.ConfirmPlay(state, playerId, out error);
        if (!string.IsNullOrEmpty(error)) return;
        if (allConfirmed)
        {
            var noResponseMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_NO_RESPONSE,
                gameId = state.gameId
            };
            SendToGamePlayer(state, state.pendingPlayedByPlayerId, JsonUtility.ToJson(noResponseMsg));
        }
    }

    public void AIEndTurn(GameState state, int roomId, int playerId)
    {
        _server.StartCoroutine(AIEndTurnCoroutine(state, roomId, playerId));
    }

    private IEnumerator AIEndTurnCoroutine(GameState state, int roomId, int playerId)
    {
        if (!GameLogic.CanEndTurn(state, playerId))
            yield break;

        Exception error = null;
        yield return SafeRun(AIEndTurnSequence(state, roomId, playerId), ex => error = ex);

        if (error != null)
        {
            Debug.LogError($"[GameManager] AIEndTurnCoroutine CRASHED: {error}");
            if (TryGetGame(roomId, out state))
                SendStateUpdate(state);
        }
    }

    private IEnumerator AIEndTurnSequence(GameState state, int roomId, int playerId)
    {
        foreach (var step in GameLogic.ExecuteEndTurnSequence(state, playerId))
        {
            if (step.isDivination)
            {
                SendDivinationRequest(state, state.pendingDivinationPlayerId);
                yield return WaitUntilWithTimeout(() => !state.pendingDivination, 30f, "ai-endturn-divination");

                if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                    break;
                continue;
            }

            SendEffectStep(state, step);
            yield return WaitUntilWithTimeout(() => state.effectStepCompleteFromPlayerA && state.effectStepCompleteFromPlayerB, 15f, $"ai-endturn-effect-{step.effectType}");

            if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                break;
        }

        if (state.phase == GamePhase.Ended)
        {
            SendStateUpdate(state);
            SendGameEnd(state);
            yield break;
        }

        GameLogic.SwitchTurnBasic(state, playerId);

        int newTurnPlayerId = state.currentTurnPlayerId;

        int newSituation = state.lastSituationChange;
        state.lastSituationChange = -1;
        if (newSituation >= 0)
        {
            Debug.Log("[GameManager] AIEndTurnSequence: entering SituationDraw (between turns)");
            SendSituationChange(state, newSituation);
            state.phase = GamePhase.SituationDraw;
            GameLogic.ClearSituationDrawState(state);
            SendSituationDrawToPlayer(state, state.playerA.playerId);
            SendSituationDrawToPlayer(state, state.playerB.playerId);
            yield return WaitUntilWithTimeout(() => GameLogic.BothSituationSelected(state), 30f, "ai-situation-draw");

            if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
            {
                if (state.phase == GamePhase.Ended)
                {
                    SendStateUpdate(state);
                    SendGameEnd(state);
                }
                yield break;
            }

            GameLogic.ClearSituationDrawState(state);
            state.phase = GamePhase.Playing;
        }

        SendTurnBanner(state, newTurnPlayerId);
        yield return WaitUntilWithTimeout(() => state.bannerCompleteFromPlayerA && state.bannerCompleteFromPlayerB, 15f, "ai-turn-banner");

        if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
        {
            if (state.phase == GamePhase.Ended)
            {
                SendStateUpdate(state);
                SendGameEnd(state);
            }
            yield break;
        }

        foreach (var step in GameLogic.ExecuteTurnStartSequence(state, newTurnPlayerId))
        {
            if (step.isDivination)
            {
                SendDivinationRequest(state, state.pendingDivinationPlayerId);
                yield return WaitUntilWithTimeout(() => !state.pendingDivination, 30f, "ai-turnstart-divination");

                if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                    break;
                continue;
            }

            SendEffectStep(state, step);
            yield return WaitUntilWithTimeout(() => state.effectStepCompleteFromPlayerA && state.effectStepCompleteFromPlayerB, 15f, $"ai-turnstart-effect-{step.effectType}");

            if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended)
                break;
        }

        if (state.phase == GamePhase.Ended)
        {
            SendStateUpdate(state);
            SendGameEnd(state);
            yield break;
        }

        yield return PostEndTurnCoroutine(state, roomId);
    }

    public void AIRespond(GameState state, int roomId, int playerId, int handIndex)
    {
        string error;
        var card = GameLogic.RequestRespondPlay(state, playerId, handIndex, out error);
        if (card == null)
        {
            Debug.LogWarning($"[AI] AIRespond FAILED: pid={playerId} handIdx={handIndex} error={error}");
            return;
        }
        Debug.Log($"[AI] AIRespond pid={playerId} cardId={card.cardId} cardName={card.cardName} handIdx={handIndex} pendingCardNullified=TRUE");
        state.responseAckFromPlayerA = false;
        state.responseAckFromPlayerB = false;
        state.respondCardId = card.cardId;
        state.respondPlayerId = playerId;
        state.pendingCardNullified = card.responseNullifies;
        var responseInfoMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_RESPONSE_INFO,
            gameId = state.gameId,
            cardId = state.pendingCardId,
            handIndex = card.cardId
        };
        SendToGamePlayer(state, state.pendingPlayedByPlayerId, JsonUtility.ToJson(responseInfoMsg));

        if (playerId == state.playerA.playerId)
            state.responseAckFromPlayerA = true;
        else
            state.responseAckFromPlayerB = true;
    }

    public void AIResponseAck(GameState state, int roomId, int playerId)
    {
        if (state.respondPlayerId > 0)
        {
            int respondPid = state.respondPlayerId;
            int respondCardId = state.respondCardId;
            state.respondPlayerId = 0;

            Debug.Log($"[AI] AIResponseAck branch=RESPOND callerPid={playerId} respondPid={respondPid} respondCardId={respondCardId} pendingCardNullified={state.pendingCardNullified}");
            var respondPlayer = state.GetPlayer(respondPid);
            int handIndex = -1;
            if (respondPlayer != null && respondPlayer.handCardIds != null)
            {
                for (int i = 0; i < respondPlayer.handCardIds.Count; i++)
                {
                    if (respondPlayer.handCardIds[i] == respondCardId)
                    {
                        handIndex = i;
                        break;
                    }
                }
            }
            string respondHand = respondPlayer?.handCardIds != null ? string.Join(",", respondPlayer.handCardIds) : "null";
            Debug.Log($"[AI] AIResponseAck respondHandIdx={handIndex} respondHand={respondHand}");
            if (handIndex < 0)
            {
                Debug.LogError($"[AI] AIResponseAck: respondCardId={respondCardId} NOT FOUND in respondPid={respondPid} hand!");
                return;
            }
            var respondStats = GameLogic.ResolveRespondCard(state, respondPid, handIndex);
            SendResolveResult(state, respondStats, respondCardId, isResponseResolve: true);
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);
            SendResolveResult(state, stats, resolvedCardId);
        }
        else
        {
            Debug.Log($"[AI] AIResponseAck branch=NORMAL callerPid={playerId} pendingCardNullified={state.pendingCardNullified} respondPid={state.respondPlayerId}");
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);

            if (state.pendingRevealChoiceActive)
            {
                SendRevealChoiceRequest(state);
                return;
            }

            SendResolveResult(state, stats, resolvedCardId);
        }
    }

    public void AIReselectChoice(GameState state, int roomId, int playerId, int choiceIndex)
    {
        if (state.pendingRevealChoiceActive)
        {
            if (playerId != state.pendingRevealChoiceByPlayerId) return;
            state.revealChoiceIndex = choiceIndex;
            state.pendingRevealChoiceActive = false;
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);
            SendResolveResult(state, stats, resolvedCardId);
            return;
        }
        if (state.pendingChoiceCardActive)
        {
            if (playerId != state.pendingChoiceCardPlayerId) return;
            state.preResolvedChoiceIndex = choiceIndex;
            state.pendingChoiceCardActive = false;
            state.pendingChoiceCardPlayerId = 0;
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);
            state.isProjectionAutoPlay = false;
            if (state.phase != GamePhase.Ended && state.phase != GamePhase.DiscardSelect)
                state.phase = GamePhase.Playing;
            state.pendingProjectionDisplayCardId = resolvedCardId;
            SendResolveResult(state, stats, resolvedCardId);
            state.pendingProjectionDisplayCardId = 0;
            return;
        }
    }

    public void AIDiscardSelect(GameState state, int roomId, int playerId, int[] handIndices)
    {
        if (state.phase != GamePhase.DiscardSelect) return;
        if (state.pendingDiscardByPlayerId != playerId) return;

        var player = state.GetPlayer(playerId);
        if (player == null) return;

        if (handIndices == null || handIndices.Length == 0) return;

        Array.Sort(handIndices);
        for (int i = handIndices.Length - 1; i >= 0; i--)
        {
            int idx = handIndices[i];
            if (idx < 0 || idx >= player.handCardIds.Count) continue;
            int removedCardId = player.handCardIds[idx];
            player.handCardIds.RemoveAt(idx);
            GameLogic.ShiftRevealedIndicesAfterRemove(player, idx);
            player.discardPileCardIds.Add(removedCardId);

            if (removedCardId == 113)
            {
                player.discardPileCardIds.RemoveAt(player.discardPileCardIds.Count - 1);
                GameLogic.AddCardToHandIfRoom(state, player, 113);
            }

            var card = CardLibrary.GetCardById(state.pendingDiscardCardId);
            if (card != null && card.HasEffect("discard_and_check_instant"))
            {
                var discardedCard = CardLibrary.GetCardById(removedCardId);
                if (discardedCard != null)
                {
                    var effectiveKW = GameLogic.GetEffectiveKeywords(discardedCard, player);
                    if (effectiveKW.HasFlag(CardKeyword.Instant))
                    {
                        BuffSystem.ClearPlayerBuffs(state.GetOpponent(playerId));
                    }
                }
            }
        }

        var pendingCard = CardLibrary.GetCardById(state.pendingDiscardCardId);
        bool isDiscardAndCheckInstant = pendingCard != null && pendingCard.HasEffect("discard_and_check_instant");
        bool isForeseeFuture = pendingCard != null && pendingCard.cardId == 109;
        var opponent = state.GetOpponent(playerId);

        int resolvedCardId = state.pendingDiscardCardId;

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;
        state.pendingDiscardCardId = 0;
        state.pendingDiscardByPlayerId = 0;
        state.pendingCardWasRevealed = false;
        state.phase = GamePhase.Playing;

        if (isForeseeFuture)
        {
            int discardedCardId = player.discardPileCardIds[player.discardPileCardIds.Count - 1];
            var discardedCard = CardLibrary.GetCardById(discardedCardId);
            state.foreseeFutureDiscardType = discardedCard != null ? (int)discardedCard.cardType : -1;
            state.foreseeFuturePlayerId = playerId;

            int scryCount = System.Math.Min(5, state.sharedDrawPileCardIds.Count);
            if (scryCount > 0)
            {
                state.pendingDivinationCardIds = new System.Collections.Generic.List<int>();
                for (int j = 0; j < scryCount; j++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[j]);
                state.sharedDrawPileCardIds.RemoveRange(0, scryCount);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = playerId;
                state.pendingDivinationX = scryCount;
                state.foreseeFuturePending = true;
            }
            else
            {
                GameLogic.DrawCardsToHand(state, player, 1);
                if (state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    var topCard = CardLibrary.GetCardById(topCardId);
                    if (topCard != null && (int)topCard.cardType == state.foreseeFutureDiscardType)
                    {
                        GameLogic.DrawCardsToHand(state, player, 1);
                    }
                }
            }
            player.playCount--;

            SendResolveResult(state, new GameStats(), resolvedCardId);
            return;
        }

        if (isDiscardAndCheckInstant)
        {
            bool isInstant = GameLogic.GetEffectiveKeywords(pendingCard, player).HasFlag(CardKeyword.Instant);
            if (!isInstant)
                player.playCount--;

            if (opponent != null)
            {
                opponent.hp -= 3;
                if (opponent.hp < 0) opponent.hp = 0;
                opponent.damageTakenThisTurn += 3;

                if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
                    state.phase = GamePhase.Ended;
            }

            var finalStats = new GameStats();
            finalStats.SetPhysicalDamage(3);
            SendResolveResult(state, finalStats, resolvedCardId);
        }
        else
        {
            int oraCount = 0;
            if (pendingCard != null && pendingCard.effects != null)
            {
                foreach (var e in pendingCard.effects)
                    if (e.key == "discard_and_add_ora")
                        oraCount = e.value;
            }
            for (int j = 0; j < oraCount; j++)
            {
                if (player.handCardIds != null && player.handCardIds.Count < GameLogic.MAX_HAND_SIZE)
                    player.handCardIds.Add(1);
            }
            player.playCount--;

            var stats = new GameStats();
            SendResolveResult(state, stats, resolvedCardId);
        }
    }

    public void AIResolveComplete(GameState state, int roomId, int playerId)
    {
        if (state.pendingDivination) return;
        if (state.pendingOpponentHandSelect) return;

        if (playerId == state.playerA.playerId)
            state.resolveCompleteFromPlayerA = true;
        else
            state.resolveCompleteFromPlayerB = true;
        if (state.resolveCompleteFromPlayerA && state.resolveCompleteFromPlayerB)
        {
            SendStateUpdate(state);

            state.resolveCompleteFromPlayerA = false;
            state.resolveCompleteFromPlayerB = false;

            if (state.pendingProjectionOnSkillTriggerPlayerId > 0)
            {
                int pid = state.pendingProjectionOnSkillTriggerPlayerId;
                state.pendingProjectionOnSkillTriggerPlayerId = 0;

                state.pendingCardId = 71;
                state.pendingPlayedByPlayerId = pid;
                state.isProjectionAutoPlay = true;

                state.playerA.confirmedCurrentPlay = true;
                state.playerB.confirmedCurrentPlay = true;
                state.pendingCardNullified = false;

                var projStats = GameLogic.ResolveCard(state);
                SendResolveResult(state, projStats, 71);
                return;
            }

            state.pendingProjectionDisplayCardId = 0;
            if (state.phase == GamePhase.DiscardSelect) return;
            if (state.pendingProjectionSelect) return;
            if (state.pendingDivination) return;
            if (state.phase == GamePhase.Ended) { SendGameEnd(state); return; }
            if (state.phase != GamePhase.Playing) return;
            SendActionRequestToTurnPlayer(state);
        }
    }

    public void AIEffectComplete(GameState state, int playerId)
    {
        if (playerId == state.playerA.playerId)
            state.effectStepCompleteFromPlayerA = true;
        else if (playerId == state.playerB.playerId)
            state.effectStepCompleteFromPlayerB = true;
    }

    public void AIBannerComplete(GameState state, int playerId)
    {
        if (playerId == state.playerA.playerId)
            state.bannerCompleteFromPlayerA = true;
        else if (playerId == state.playerB.playerId)
            state.bannerCompleteFromPlayerB = true;
    }

    public void AISituationSelect(GameState state, int roomId, int playerId, List<int> keptIndices)
    {
        GameLogic.SelectSituationHand(state, playerId, keptIndices);
    }

    public void AIDivinationSelect(GameState state, int roomId, int playerId, List<int> keptIndices)
    {
        if (!state.pendingDivination || state.pendingDivinationPlayerId != playerId) return;
        var player = state.GetPlayer(playerId);
        if (player == null || state.pendingDivinationCardIds == null) return;
        var kept = new HashSet<int>(keptIndices);
        var topCards = new List<int>(state.pendingDivinationCardIds);
        var toBottom = new List<int>();
        var toTop = new List<int>();
        for (int i = 0; i < topCards.Count; i++)
        {
            if (kept.Contains(i))
                toBottom.Add(topCards[i]);
            else
                toTop.Add(topCards[i]);
        }
        for (int i = toTop.Count - 1; i >= 0; i--)
            state.sharedDrawPileCardIds.Insert(0, toTop[i]);
        for (int i = 0; i < toBottom.Count; i++)
            state.sharedDrawPileCardIds.Add(toBottom[i]);

        int capturedDivX = state.pendingDivinationX;

        state.pendingDivination = false;
        state.pendingDivinationPlayerId = 0;
        state.pendingDivinationX = 0;

        player.totalDivinationsThisGame += capturedDivX;

        if (player.activePassiveIds != null)
        {
            if (player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_1B) && capturedDivX > 0)
            {
                var kzOpponent = state.GetOpponent(playerId);
                if (kzOpponent != null)
                {
                    var kzStats = new GameStats();
                    kzStats.SetMagicDamage(capturedDivX);
                    BuffSystem.ApplyBuffEffects(kzStats, player, kzOpponent);
                    BuffSystem.ApplyShieldBlock(kzStats, kzOpponent);
                    int kzDmg = kzStats.TotalOffensiveValue();
                    if (kzDmg > 0)
                        kzOpponent.hp -= kzDmg;
                }
            }

            if (player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_2B))
            {
                BuffSystem.AddShieldToPlayer(player, 1);
            }
        }

        bool hasCard150InBottom = false;
        foreach (int cid in toBottom)
        {
            if (cid == 150) { hasCard150InBottom = true; break; }
        }
        if (hasCard150InBottom)
        {
            var kz150Opponent = state.GetOpponent(playerId);
            if (kz150Opponent != null)
            {
                var kz150Stats = new GameStats();
                kz150Stats.SetMagicDamage(4);
                BuffSystem.ApplyBuffEffects(kz150Stats, player, kz150Opponent);
                BuffSystem.ApplyShieldBlock(kz150Stats, kz150Opponent);
                int kz150Dmg = kz150Stats.TotalOffensiveValue();
                if (kz150Dmg > 0)
                    kz150Opponent.hp -= kz150Dmg;
            }
        }

        state.pendingDivinationCardIds = null;

        if (state.foreseeFuturePending && state.foreseeFuturePlayerId == playerId)
        {
            var foreseePlayer = state.GetPlayer(playerId);
            if (foreseePlayer != null)
            {
                int drawn = GameLogic.DrawCardsToHand(state, foreseePlayer, 1);
                if (drawn > 0 && state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    var topCard = CardLibrary.GetCardById(topCardId);
                    if (topCard != null && (int)topCard.cardType == state.foreseeFutureDiscardType)
                    {
                        GameLogic.DrawCardsToHand(state, foreseePlayer, 1);
                    }
                }
            }
            state.foreseeFuturePending = false;
            state.foreseeFuturePlayerId = 0;
            state.foreseeFutureDiscardType = -1;
        }

        state.resolveCompleteFromPlayerA = false;
        state.resolveCompleteFromPlayerB = false;

        SendStateUpdate(state);

        if (state.phase == GamePhase.Ended)
            SendGameEnd(state);
        else
            SendActionRequestToTurnPlayer(state);
    }

    public void AIOpponentHandSelect(GameState state, int roomId, int playerId, int selectedIndex)
    {
        if (selectedIndex < 0 || state.pendingOpponentHandSelectCardIds == null || selectedIndex >= state.pendingOpponentHandSelectCardIds.Count) return;
        if (!state.pendingOpponentHandSelect || state.pendingOpponentHandSelectCasterId != playerId) return;
        int discardCardId = state.pendingOpponentHandSelectCardIds[selectedIndex];
        var opponent = state.GetOpponent(playerId);
        if (opponent != null && opponent.handCardIds != null)
        {
            int idx = opponent.handCardIds.IndexOf(discardCardId);
            if (idx >= 0)
            {
                opponent.handCardIds.RemoveAt(idx);
                opponent.discardPileCardIds.Add(discardCardId);
                GameLogic.ShiftRevealedIndicesAfterRemove(opponent, idx);
            }
        }
        state.pendingOpponentHandSelect = false;
        state.pendingOpponentHandSelectCasterId = 0;
        state.pendingOpponentHandSelectCardIds = null;

        SendStateUpdate(state);

        if (state.phase == GamePhase.Ended)
            SendGameEnd(state);
        else
            SendActionRequestToTurnPlayer(state);
    }

    public void AIDeckSelect(GameState state, int roomId, int playerId, int selectedIndex)
    {
        if (!state.pendingDeckSelect || state.pendingDeckSelectPlayerId != playerId) return;
        var player = state.GetPlayer(playerId);
        if (player == null || state.pendingDeckSelectCardIds == null) return;
        if (selectedIndex < 0 || selectedIndex >= state.pendingDeckSelectCardIds.Count) return;

        int chosenCardId = state.pendingDeckSelectCardIds[selectedIndex];
        GameLogic.AddCardToHandIfRoom(state, player, chosenCardId);

        if (state.pendingDeckSelectOriginalIndices != null && state.pendingDeckSelectOriginalIndices.Count == state.pendingDeckSelectCardIds.Count)
        {
            var unchosenPairs = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int, int>>();
            for (int i = 0; i < state.pendingDeckSelectCardIds.Count; i++)
            {
                if (i == selectedIndex) continue;
                unchosenPairs.Add(new System.Collections.Generic.KeyValuePair<int, int>(
                    state.pendingDeckSelectOriginalIndices[i], state.pendingDeckSelectCardIds[i]));
            }
            unchosenPairs.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var pair in unchosenPairs)
            {
                int insertPos = pair.Key;
                if (insertPos > state.sharedDrawPileCardIds.Count)
                    insertPos = state.sharedDrawPileCardIds.Count;
                state.sharedDrawPileCardIds.Insert(insertPos, pair.Value);
            }
        }

        state.pendingDeckSelect = false;
        state.pendingDeckSelectPlayerId = 0;
        state.pendingDeckSelectCardIds = null;
        state.pendingDeckSelectOriginalIndices = null;

        state.resolveCompleteFromPlayerA = false;
        state.resolveCompleteFromPlayerB = false;

        SendStateUpdate(state);

        if (state.phase == GamePhase.Ended)
            SendGameEnd(state);
        else
            SendActionRequestToTurnPlayer(state);
    }

    public void SendEffectStep(GameState state, EffectStepInfo step)
    {
        state.effectStepCompleteFromPlayerA = false;
        state.effectStepCompleteFromPlayerB = false;

        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? state.playerA.playerId : state.playerB.playerId;
            step.stateJson = SerializeGameState(state, targetId);
            var msg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_EFFECT_STEP,
                gameId = state.gameId,
                data = JsonUtility.ToJson(step)
            };
            SendToGamePlayer(state, targetId, JsonUtility.ToJson(msg));
            var conn = _server.AccountManager.GetConnectionById(targetId);
            if (conn != null) conn.UpdateLastActivityTime();
        }
    }

    private void HandleEffectComplete(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        if (connection.PlayerId == state.playerA.playerId)
        {
            state.effectStepCompleteFromPlayerA = true;
            Debug.Log($"[GameManager] EffectComplete: PlayerA({connection.PlayerId}) done. A=true B={state.effectStepCompleteFromPlayerB}");
        }
        else if (connection.PlayerId == state.playerB.playerId)
        {
            state.effectStepCompleteFromPlayerB = true;
            Debug.Log($"[GameManager] EffectComplete: PlayerB({connection.PlayerId}) done. A={state.effectStepCompleteFromPlayerA} B=true");
        }
        else
        {
            Debug.LogWarning($"[GameManager] EffectComplete: player {connection.PlayerId} not in game! A={state.playerA.playerId} B={state.playerB.playerId}");
        }

        SendAck(connection, message.seq);
    }

    private void HandleBannerComplete(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!RequireLoggedInAndInRoom(connection, out int roomId))
        {
            SendAck(connection, message.seq);
            return;
        }
        if (!TryGetGame(roomId, out GameState state))
        {
            SendAck(connection, message.seq);
            return;
        }

        if (connection.PlayerId == state.playerA.playerId)
            state.bannerCompleteFromPlayerA = true;
        else if (connection.PlayerId == state.playerB.playerId)
            state.bannerCompleteFromPlayerB = true;

        SendAck(connection, message.seq);
    }

    private void SendTurnBanner(GameState state, int playerId)
    {
        state.bannerCompleteFromPlayerA = false;
        state.bannerCompleteFromPlayerB = false;

        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? state.playerA.playerId : state.playerB.playerId;
            var msg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_TURN_BANNER,
                gameId = state.gameId,
                turnPlayerId = playerId
            };
            SendToGamePlayer(state, targetId, JsonUtility.ToJson(msg));
        }
    }
}
