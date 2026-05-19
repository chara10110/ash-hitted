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
            case NetworkMessage.TYPE_GAME_CHOICE_SELECT:
                HandleChoiceSelect(connection, message);
                break;
            case NetworkMessage.TYPE_GAME_RESPOND:
                HandleRespond(connection, message);
                break;
            case NetworkMessage.TYPE_GAME_DISCARD_SELECT:
                HandleDiscardSelect(connection, message);
                break;
        }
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
        GameLogic.InitializeGame(state, playerAId, playerAName, playerBId, playerBName);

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
                    effects = card.effects
                });
            }
        }

        var wrapper = new InitialDrawData
        {
            gameId = state.gameId,
            cards = cardDataList,
            firstPlayerId = state.firstPlayerId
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

        if (state.BothInitialSelected())
        {
            GameLogic.StartPlayingPhase(state);
            SendGameStart(state);
            SendTurnStart(state, state.currentTurnPlayerId);
        }

        SendAck(connection, message.seq);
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

        var opponent = state.GetOpponent(connection.PlayerId);
        var cardData = new CardInfo
        {
            cardId = card.cardId,
            cardName = card.cardName,
            cardType = (int)card.cardType,
            effects = card.effects
        };

        var confirmData = new ConfirmRequestDTO
        {
            playedByPlayerId = connection.PlayerId,
            playedByPlayerName = state.GetPlayer(connection.PlayerId)?.playerName,
            card = cardData,
            canRespond = GameLogic.HasResponseInHand(opponent, state)
        };

        var confirmMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_CONFIRM_REQUEST,
            gameId = state.gameId,
            data = JsonUtility.ToJson(confirmData)
        };

        _server.SendToClientById(connection.PlayerId, JsonUtility.ToJson(confirmMsg));
        _server.SendToClientById(opponent.playerId, JsonUtility.ToJson(confirmMsg));

        SendAck(connection, message.seq);

        Debug.Log($"[GameManager] Player {connection.PlayerId} plays {card.cardName}, waiting confirm");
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
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);

            if (state.phase == GamePhase.ChoicePending)
            {
                SendChoiceRequest(state);
                SendAck(connection, message.seq);
                return;
            }

            SendResolveResult(state, stats, resolvedCardId);

            if (state.phase == GamePhase.Playing)
            {
                SendStateUpdate(state);
            }
        }

        SendAck(connection, message.seq);
    }

    private void SendResolveResult(GameState state, GameStats stats, int resolvedCardId)
    {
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
                playerAScore = state.playerA.score,
                playerBScore = state.playerB.score,
                stateJson = SerializeGameState(state, targetId)
            };

            var resolveMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_RESOLVE,
                gameId = state.gameId,
                data = JsonUtility.ToJson(resultData)
            };
            _server.SendToClientById(targetId, JsonUtility.ToJson(resolveMsg));
        }

        Debug.Log($"[GameManager] Resolved: P={stats.physicalDamage} M={stats.magicDamage} T={stats.trueDamage} Poison={stats.poison} Shield={stats.shield} Heal={stats.heal} HPLoss={stats.hpLoss} | Score A={state.playerA.score} B={state.playerB.score}");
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

        if (state.phase == GamePhase.Ended)
        {
            SendGameEnd(state);
        }
        else
        {
            SendTurnStart(state, state.currentTurnPlayerId);
        }

        SendAck(connection, message.seq);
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
            playerAScore = state.playerA.score,
            playerBScore = state.playerB.score
        };

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_END,
            gameId = state.gameId,
            data = JsonUtility.ToJson(endData)
        };

        BroadcastToPlayers(state, msg);

        Debug.Log($"[GameManager] Game {state.gameId} ended. Winner: {winnerName} | A={state.playerA.score} B={state.playerB.score}");

        lock (_lock)
        {
            _games.Remove(state.roomId);
        }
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
            playerA = PlayerStateToData(state.playerA, targetPlayerId),
            playerB = PlayerStateToData(state.playerB, targetPlayerId),
            fieldCardId = state.fieldCardId
        };
        return JsonUtility.ToJson(data);
    }

    private PlayerStateData PlayerStateToData(GamePlayerState player, int targetPlayerId)
    {
        if (player == null) return null;
        return new PlayerStateData
        {
            playerId = player.playerId,
            playerName = player.playerName,
            score = player.score,
            handCardCount = player.handCardIds?.Count ?? 0,
            handCardIds = (player.playerId == targetPlayerId) ? player.handCardIds : new List<int>(),
            discardPileCount = player.discardPileCardIds?.Count ?? 0,
            playCount = player.playCount,
            damageTakenLastTurn = player.damageTakenLastTurn,
            buffs = player.buffs
        };
    }

    private void SendChoiceRequest(GameState state)
    {
        var card = CardLibrary.GetCardById(state.pendingChoiceCardId);
        if (card == null) return;

        var choiceData = new ChoiceRequestData
        {
            cardId = card.cardId,
            cardName = card.cardName,
            cardType = (int)card.cardType,
            options = card.choiceOptions
        };

        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_CHOICE_REQUEST,
            gameId = state.gameId,
            data = JsonUtility.ToJson(choiceData)
        };
        _server.SendToClientById(state.pendingChoiceByPlayerId, JsonUtility.ToJson(msg));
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

        if (state.phase != GamePhase.ChoicePending)
        {
            SendAck(connection, message.seq);
            return;
        }
        if (state.pendingChoiceByPlayerId != connection.PlayerId)
        {
            SendAck(connection, message.seq);
            return;
        }

        string error;
        var stats = GameLogic.ResolveChoice(state, message.choiceIndex, out error);
        if (stats == null)
        {
            SendGameError(connection, error);
            SendAck(connection, message.seq);
            return;
        }

        SendResolveResult(state, stats, state.pendingChoiceCardId);

        if (state.phase == GamePhase.Playing)
        {
            SendStateUpdate(state);
        }

        SendAck(connection, message.seq);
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

        var stats = GameLogic.ResolveRespondCard(state, connection.PlayerId, message.handIndex);
        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? state.playerA.playerId : state.playerB.playerId;
            var resultData = new ResolveDTO
            {
                cardId = card.cardId,
                physicalDamage = stats.physicalDamage,
                magicDamage = stats.magicDamage,
                trueDamage = stats.trueDamage,
                poison = stats.poison,
                shield = stats.shield,
                heal = stats.heal,
                hpLoss = stats.hpLoss,
                playerAScore = state.playerA.score,
                playerBScore = state.playerB.score,
                stateJson = SerializeGameState(state, targetId)
            };
            var resolveMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_RESOLVE,
                gameId = state.gameId,
                data = JsonUtility.ToJson(resultData)
            };
            _server.SendToClientById(targetId, JsonUtility.ToJson(resolveMsg));
        }

        Debug.Log($"[GameManager] Respond resolved: {card.cardName} by {connection.PlayerId}");

        var pendingCard = CardLibrary.GetCardById(state.pendingCardId);
        if (pendingCard != null)
        {
            var replayCardData = new CardInfo
            {
                cardId = pendingCard.cardId,
                cardName = pendingCard.cardName,
                cardType = (int)pendingCard.cardType,
                effects = pendingCard.effects
            };

            var replayConfirmData = new ConfirmRequestDTO
            {
                playedByPlayerId = state.pendingPlayedByPlayerId,
                playedByPlayerName = state.GetPlayer(state.pendingPlayedByPlayerId)?.playerName,
                card = replayCardData,
                canRespond = false
            };

            var replayConfirmMsg = new NetworkMessage
            {
                type = NetworkMessage.TYPE_GAME_CONFIRM_REQUEST,
                gameId = state.gameId,
                data = JsonUtility.ToJson(replayConfirmData)
            };

            BroadcastToPlayers(state, replayConfirmMsg);
        }

        SendAck(connection, message.seq);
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
        int handIndex = message.handIndex;
        var player = state.GetPlayer(playerId);
        if (handIndex < 0 || handIndex >= player.handCardIds.Count)
        {
            return;
        }
        int removedCardId = player.handCardIds[handIndex];
        player.handCardIds.RemoveAt(handIndex);
        player.discardPileCardIds.Add(removedCardId);
        int oraCount = 0;
        bool isDiscardAndCheckInstant = false;
        var card = CardLibrary.GetCardById(state.pendingDiscardCardId);
        if (card != null && card.effects != null)
        {
            foreach (var e in card.effects)
            {
                if (e.key == "discard_and_add_ora")
                {
                    oraCount = e.value;
                }
                if (e.key == "discard_and_check_instant")
                {
                    isDiscardAndCheckInstant = true;
                }
            }
        }

        if (isDiscardAndCheckInstant)
        {
            var discardedCard = CardLibrary.GetCardById(removedCardId);
            if (discardedCard != null)
            {
                var effectiveKW = GameLogic.GetEffectiveKeyword(discardedCard, player);
                if (effectiveKW == CardKeyword.Instant)
                {
                    BuffSystem.ClearPlayerBuffs(state.GetOpponent(playerId));
                }
            }
            var opponent = state.GetOpponent(playerId);
            var stats = new GameStats();
            stats.SetPhysicalDamage(3);
            GameLogic.ExecuteCardResolution(state, player, opponent, stats, false, state.pendingDiscardCardId, 0, CardKeyword.Instant, card);
            SendStateUpdate(state);
            return;
        }

        for (int i = 0; i < oraCount; i++)
        {
            player.handCardIds.Add(1);
        }
        player.playCount--;
        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;
        state.pendingDiscardCardId = 0;
        state.pendingDiscardByPlayerId = 0;
        state.phase = GamePhase.Playing;
        SendStateUpdate(state);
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

    public void RemoveGameByRoom(int roomId)
    {
        lock (_lock)
        {
            _games.Remove(roomId);
        }
    }

    [Serializable]
    private class InitialDrawData
    {
        public int gameId;
        public List<CardInfo> cards;
        public int firstPlayerId;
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
    private class ChoiceRequestData
    {
        public int cardId;
        public string cardName;
        public int cardType;
        public List<ChoiceOption> options;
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
    }

    [Serializable]
    private class PlayerStateData
    {
        public int playerId;
        public string playerName;
        public int score;
        public int handCardCount;
        public List<int> handCardIds;
        public int discardPileCount;
        public int playCount;
        public int damageTakenLastTurn;
        public List<PlayerBuff> buffs;
    }
}
