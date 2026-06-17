using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager
{
    private readonly Dictionary<int, GameState> _games = new Dictionary<int, GameState>();
    private readonly object _lock = new object();
    private int _nextGameId = 1;
    private readonly Dictionary<int, HashSet<int>> _processedSeqs = new Dictionary<int, HashSet<int>>();

    private readonly Server _server;

    public GameManager(Server server)
    {
        _server = server;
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
        _server.SendToClientById(playerId, JsonUtility.ToJson(reply));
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
                _server.SendToClientById(opponent.playerId, JsonUtility.ToJson(opponentMsg));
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
        _server.SendToClientById(playerId, JsonUtility.ToJson(msg));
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
        _server.SendToClientById(state.playerA.playerId, JsonUtility.ToJson(msgPlayerA));
        _server.SendToClientById(state.playerB.playerId, JsonUtility.ToJson(msgPlayerB));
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
            _server.SendToClientById(targetId, JsonUtility.ToJson(msg));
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

            _server.SendToClientById(opponent.playerId, JsonUtility.ToJson(confirmMsg));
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
            _server.SendToClientById(state.pendingPlayedByPlayerId, JsonUtility.ToJson(noResponseMsg));

            SendAck(connection, message.seq);
            return;
        }

        SendAck(connection, message.seq);
    }

    private void SendResolveResult(GameState state, GameStats stats, int resolvedCardId)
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
                shieldBlocked = stats.shieldBlocked
            };

            var resolveMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_RESOLVE,
                gameId = state.gameId,
                data = JsonUtility.ToJson(resultData)
            };
            _server.SendToClientById(targetId, JsonUtility.ToJson(resolveMsg));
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
                shieldBlocked = stats.shieldBlocked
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

    private void HandleEndTurn(Server.ClientConnection connection, NetworkMessage message)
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
        if (!GameLogic.EndTurn(state, connection.PlayerId, out error))
        {
            SendGameError(connection, error);
            SendAck(connection, message.seq);
            return;
        }

        if (state.pendingDivination)
        {
            SendDivinationRequest(state, state.pendingDivinationPlayerId);
            SendAck(connection, message.seq);
            return;
        }

        TrimProcessedSeqs(connection.Id);

        int newSituation = state.lastSituationChange;
        state.lastSituationChange = -1;

        if (state.phase == GamePhase.Ended)
        {
            if (newSituation >= 0)
            {
                SendSituationChange(state, newSituation);
            }
            SendGameEnd(state);
        }
        else if (newSituation >= 0)
        {
            SendSituationChange(state, newSituation);
            state.phase = GamePhase.SituationDraw;
            GameLogic.ClearSituationDrawState(state);
            SendSituationDrawToPlayer(state, state.playerA.playerId);
            SendSituationDrawToPlayer(state, state.playerB.playerId);
            if (GameLogic.BothSituationSelected(state))
            {
                GameLogic.ClearSituationDrawState(state);
                state.phase = GamePhase.Playing;
                SendTurnStart(state, state.currentTurnPlayerId);
                SendActionRequestToTurnPlayer(state);
            }
        }
        else
        {
            SendTurnStart(state, state.currentTurnPlayerId);
            SendActionRequestToTurnPlayer(state);
        }

        state.startlingDanceNotification = null;
        state.stanceDiscardCardId = 0;
        state.stanceDiscardPlayerId = 0;

        SendAck(connection, message.seq);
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
            _server.SendToClientById(targetId, JsonUtility.ToJson(msg));
        }
    }

    private void SendActionRequestToTurnPlayer(GameState state)
    {
        var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
        bool hasCards = currentPlayer != null && currentPlayer.handCardIds != null && currentPlayer.handCardIds.Count > 0;
        if (currentPlayer != null && currentPlayer.playCount <= 0 && hasCards
            && (CancelSystem.HasCancelInHand(currentPlayer, state) || GameLogic.HasInstantCard(state, currentPlayer)))
        {
            var playCardReqMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST,
                gameId = state.gameId
            };
            _server.SendToClientById(state.currentTurnPlayerId, JsonUtility.ToJson(playCardReqMsg));
        }
        else if (currentPlayer != null && (currentPlayer.playCount <= 0 || !hasCards))
        {
            var endTurnReqMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_END_TURN_REQUEST,
                gameId = state.gameId
            };
            _server.SendToClientById(state.currentTurnPlayerId, JsonUtility.ToJson(endTurnReqMsg));
        }
        else if (currentPlayer != null && currentPlayer.playCount > 0 && hasCards)
        {
            if (GameLogic.HasAnyPlayableCard(state, currentPlayer))
            {
                var playCardReqMsg = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST,
                    gameId = state.gameId
                };
                _server.SendToClientById(state.currentTurnPlayerId, JsonUtility.ToJson(playCardReqMsg));
            }
            else
            {
                var endTurnReqMsg = new NetworkMessage
                {
                    type = NetworkMessage.TYPE_GAME_END_TURN_REQUEST,
                    gameId = state.gameId
                };
                _server.SendToClientById(state.currentTurnPlayerId, JsonUtility.ToJson(endTurnReqMsg));
            }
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

        if (drawnCards.Count < 5 || (player != null && GameLogic.GetAvailableHandSlots(player) == 0))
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
        _server.SendToClientById(playerId, JsonUtility.ToJson(reply));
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
        _server.SendToClientById(connection.PlayerId, JsonUtility.ToJson(confirmMsg));

        if (GameLogic.BothSituationSelected(state))
        {
            GameLogic.ClearSituationDrawState(state);
            state.phase = GamePhase.Playing;
            SendTurnStart(state, state.currentTurnPlayerId);
            SendActionRequestToTurnPlayer(state);
        }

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

        if (state.pendingEndTurnDivination)
        {
            state.pendingEndTurnDivination = false;
            var opponent = state.GetOpponent(playerId);
            var endingPlayer = state.GetPlayer(playerId);
            if (endingPlayer != null && opponent != null)
            {
                GameLogic.EndTurnAfterDivination(state, playerId, endingPlayer, opponent);
            }

            int newSituation = state.lastSituationChange;
            state.lastSituationChange = -1;

            if (state.phase == GamePhase.Ended)
            {
                if (newSituation >= 0)
                    SendSituationChange(state, newSituation);
                SendGameEnd(state);
            }
            else if (newSituation >= 0)
            {
                SendSituationChange(state, newSituation);
                state.phase = GamePhase.SituationDraw;
                GameLogic.ClearSituationDrawState(state);
                SendSituationDrawToPlayer(state, state.playerA.playerId);
                SendSituationDrawToPlayer(state, state.playerB.playerId);
                if (GameLogic.BothSituationSelected(state))
                {
                    GameLogic.ClearSituationDrawState(state);
                    state.phase = GamePhase.Playing;
                    SendTurnStart(state, state.currentTurnPlayerId);
                    SendActionRequestToTurnPlayer(state);
                }
            }
            else
            {
                SendTurnStart(state, state.currentTurnPlayerId);
                SendActionRequestToTurnPlayer(state);
            }

            state.startlingDanceNotification = null;
            state.stanceDiscardCardId = 0;
            state.stanceDiscardPlayerId = 0;

            SendAck(connection, message.seq);
            return;
        }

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
        _server.SendToClientById(state.playerA.playerId, JsonUtility.ToJson(msgPlayerA));
        _server.SendToClientById(state.playerB.playerId, JsonUtility.ToJson(msgPlayerB));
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
            totalDamageInstances = player.totalDamageInstances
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
        state.pendingCardNullified = true;

        var opponent = state.GetOpponent(connection.PlayerId);

        var responseInfoMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_RESPONSE_INFO,
            gameId = state.gameId,
            cardId = state.pendingCardId,
            handIndex = card.cardId
        };
        _server.SendToClientById(state.pendingPlayedByPlayerId, JsonUtility.ToJson(responseInfoMsg));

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
            || !GameLogic.IsCardLevelPlayable(state, selectedCard))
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

        if (state.pendingCardNullified && state.respondPlayerId > 0)
        {
            var respondPlayer = state.GetPlayer(state.respondPlayerId);
            int handIndex = -1;
            if (respondPlayer != null && respondPlayer.handCardIds != null)
            {
                for (int i = 0; i < respondPlayer.handCardIds.Count; i++)
                {
                    if (respondPlayer.handCardIds[i] == state.respondCardId)
                    {
                        handIndex = i;
                        break;
                    }
                }
            }
            var respondStats = GameLogic.ResolveRespondCard(state, state.respondPlayerId, handIndex);
            GameLogic.ResolveCard(state);
            SendResolveResult(state, respondStats, state.respondCardId);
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
        _server.SendToClientById(state.playerA.playerId, json);
        _server.SendToClientById(state.playerB.playerId, json);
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
        _server.SendToClientById(state.pendingRevealChoiceByPlayerId, JsonUtility.ToJson(msg));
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
        _server.SendToClientById(playerId, JsonUtility.ToJson(msg));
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
    }
}
