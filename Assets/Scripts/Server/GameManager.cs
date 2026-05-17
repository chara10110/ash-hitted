using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager
{
    private readonly Dictionary<int, GameState> _games = new Dictionary<int, GameState>();
    private readonly object _lock = new object();
    private int _nextGameId = 1;

    private readonly Server _server;

    public GameManager(Server server)
    {
        _server = server;
    }

    public void HandleGameMessage(Server.ClientConnection connection, NetworkMessage message)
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
            case NetworkMessage.TYPE_GAME_CHOICE_SELECT:
                HandleChoiceSelect(connection, message);
                break;
            case NetworkMessage.TYPE_GAME_RESPOND:
                HandleRespond(connection, message);
                break;
        }
    }

    private void HandleGameStartRequest(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn)
        {
            SendGameError(connection, "请先登录");
            return;
        }
        if (!connection.HasRoomId)
        {
            SendGameError(connection, "请先加入房间");
            return;
        }

        var roomId = connection.RoomId;

        lock (_lock)
        {
            if (_games.ContainsKey(roomId))
            {
                SendGameError(connection, "该房间已有一局游戏进行中");
                return;
            }
        }

        var room = _server.GetRoom(roomId);
        if (room == null)
        {
            SendGameError(connection, "房间不存在");
            return;
        }

        var playerIds = room.GetPlayerIds();
        if (playerIds.Count < 2)
        {
            SendGameError(connection, "需要两名玩家才能开始游戏");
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

        Debug.Log($"[GameManager] Game {state.gameId} started in room {roomId}, first player: {state.firstPlayerId}");
    }

    private void SendInitialDrawToPlayer(GameState state, int playerId)
    {
        var drawnCards = GameLogic.DrawInitialCards(state, playerId);
        var cardDataList = new List<CardData>();

        foreach (var cardId in drawnCards)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card != null)
            {
                cardDataList.Add(new CardData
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
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        var roomId = connection.RoomId;
        GameState state;
        lock (_lock)
        {
            if (!_games.TryGetValue(roomId, out state)) return;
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
            return;
        }

        if (!GameLogic.SelectInitialHand(state, connection.PlayerId, keptIndices))
        {
            SendGameError(connection, "手牌选择失败");
            return;
        }

        if (state.BothInitialSelected())
        {
            GameLogic.StartPlayingPhase(state);
            SendGameStart(state);
            SendTurnStart(state, state.currentTurnPlayerId);
        }
    }

    private void SendGameStart(GameState state)
    {
        var stateJson = SerializeGameState(state);
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_START,
            gameId = state.gameId,
            data = stateJson
        };
        BroadcastToPlayers(state, msg);
    }

    private void SendTurnStart(GameState state, int playerId)
    {
        var opponent = state.GetOpponent(playerId);

        var wrapper = new TurnStartData
        {
            turnPlayerId = playerId,
            playCount = 1,
            stateJson = SerializeGameState(state)
        };

        for (int i = 0; i < 2; i++)
        {
            int targetId = i == 0 ? playerId : opponent.playerId;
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
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        var roomId = connection.RoomId;
        GameState state;
        lock (_lock)
        {
            if (!_games.TryGetValue(roomId, out state)) return;
        }

        string error;
        var card = GameLogic.RequestPlayCard(state, connection.PlayerId, message.handIndex, out error);
        if (card == null)
        {
            SendGameError(connection, error);
            return;
        }

        var opponent = state.GetOpponent(connection.PlayerId);
        var cardData = new CardData
        {
            cardId = card.cardId,
            cardName = card.cardName,
            cardType = (int)card.cardType,
            effects = card.effects
        };

        var confirmData = new ConfirmRequestData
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

        Debug.Log($"[GameManager] Player {connection.PlayerId} plays {card.cardName}, waiting confirm");
    }

    private void HandleConfirmPlay(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        var roomId = connection.RoomId;
        GameState state;
        lock (_lock)
        {
            if (!_games.TryGetValue(roomId, out state)) return;
        }

        string error;
        bool allConfirmed = GameLogic.ConfirmPlay(state, connection.PlayerId, out error);
        if (!string.IsNullOrEmpty(error))
        {
            SendGameError(connection, error);
            return;
        }

        if (allConfirmed)
        {
            int resolvedCardId = state.pendingCardId;
            var stats = GameLogic.ResolveCard(state);

            if (state.phase == GamePhase.ChoicePending)
            {
                SendChoiceRequest(state);
                return;
            }

            SendResolveResult(state, stats, resolvedCardId);

            if (state.phase == GamePhase.Playing)
            {
                var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
                if (currentPlayer != null && currentPlayer.playCount > 0 && currentPlayer.handCardIds.Count > 0)
                {
                    SendStateUpdate(state);
                }
            }
        }
    }

    private void SendResolveResult(GameState state, GameStats stats, int resolvedCardId)
    {
        var resultData = new ResolveData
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
            stateJson = SerializeGameState(state)
        };

        var resolveMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_RESOLVE,
            gameId = state.gameId,
            data = JsonUtility.ToJson(resultData)
        };

        BroadcastToPlayers(state, resolveMsg);

        Debug.Log($"[GameManager] Resolved: P={stats.physicalDamage} M={stats.magicDamage} T={stats.trueDamage} Poison={stats.poison} Shield={stats.shield} Heal={stats.heal} HPLoss={stats.hpLoss} | Score A={state.playerA.score} B={state.playerB.score}");
    }

    private void HandleEndTurn(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        var roomId = connection.RoomId;
        GameState state;
        lock (_lock)
        {
            if (!_games.TryGetValue(roomId, out state)) return;
        }

        string error;
        if (!GameLogic.EndTurn(state, connection.PlayerId, out error))
        {
            SendGameError(connection, error);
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
        var stateJson = SerializeGameState(state);
        var msg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_STATE_UPDATE,
            gameId = state.gameId,
            data = stateJson
        };
        BroadcastToPlayers(state, msg);
    }

    private string SerializeGameState(GameState state)
    {
        var data = new GameStateData
        {
            gameId = state.gameId,
            phase = (int)state.phase,
            currentTurnPlayerId = state.currentTurnPlayerId,
            firstPlayerId = state.firstPlayerId,
            sharedDrawPileCount = state.sharedDrawPileCardIds?.Count ?? 0,
            playerA = PlayerStateToData(state.playerA),
            playerB = PlayerStateToData(state.playerB),
            fieldCardId = state.fieldCardId
        };
        return JsonUtility.ToJson(data);
    }

    private PlayerStateData PlayerStateToData(GamePlayerState player)
    {
        if (player == null) return null;
        return new PlayerStateData
        {
            playerId = player.playerId,
            playerName = player.playerName,
            score = player.score,
            handCardCount = player.handCardIds?.Count ?? 0,
            handCardIds = player.handCardIds,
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
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        var roomId = connection.RoomId;
        GameState state;
        lock (_lock)
        {
            if (!_games.TryGetValue(roomId, out state)) return;
        }

        if (state.phase != GamePhase.ChoicePending) return;
        if (state.pendingChoiceByPlayerId != connection.PlayerId) return;

        string error;
        var stats = GameLogic.ResolveChoice(state, message.choiceIndex, out error);
        if (stats == null)
        {
            SendGameError(connection, error);
            return;
        }

        SendResolveResult(state, stats, state.pendingChoiceCardId);

        if (state.phase == GamePhase.Playing)
        {
            var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (currentPlayer != null && currentPlayer.playCount > 0 && currentPlayer.handCardIds.Count > 0)
            {
                SendStateUpdate(state);
            }
        }
    }

    private void HandleRespond(Server.ClientConnection connection, NetworkMessage message)
    {
        if (!connection.IsLoggedIn || !connection.HasRoomId) return;

        var roomId = connection.RoomId;
        GameState state;
        lock (_lock)
        {
            if (!_games.TryGetValue(roomId, out state)) return;
        }

        string error;
        var card = GameLogic.RequestRespondPlay(state, connection.PlayerId, message.handIndex, out error);
        if (card == null)
        {
            SendGameError(connection, error);
            return;
        }

        var stats = GameLogic.ResolveRespondCard(state, connection.PlayerId, message.handIndex);
        var resultData = new ResolveData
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
            stateJson = SerializeGameState(state)
        };

        var resolveMsg = new NetworkMessage
        {
            type = NetworkMessage.TYPE_GAME_RESOLVE,
            gameId = state.gameId,
            data = JsonUtility.ToJson(resultData)
        };

        BroadcastToPlayers(state, resolveMsg);

        Debug.Log($"[GameManager] Respond resolved: {card.cardName} by {connection.PlayerId}");

        var pendingCard = CardLibrary.GetCardById(state.pendingCardId);
        if (pendingCard != null)
        {
            var replayCardData = new CardData
            {
                cardId = pendingCard.cardId,
                cardName = pendingCard.cardName,
                cardType = (int)pendingCard.cardType,
                effects = pendingCard.effects
            };

            var replayConfirmData = new ConfirmRequestData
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
    private class CardData
    {
        public int cardId;
        public string cardName;
        public int cardType;
        public List<CardEffect> effects;
    }

    [Serializable]
    private class InitialDrawData
    {
        public int gameId;
        public List<CardData> cards;
        public int firstPlayerId;
    }

    [Serializable]
    private class InitialSelectData
    {
        public List<int> keptIndices;
    }

    [Serializable]
    private class ConfirmRequestData
    {
        public int playedByPlayerId;
        public string playedByPlayerName;
        public CardData card;
        public bool canRespond;
    }

    [Serializable]
    private class ResolveData
    {
        public int cardId;
        public int physicalDamage;
        public int magicDamage;
        public int trueDamage;
        public int poison;
        public int shield;
        public int heal;
        public int hpLoss;
        public int playerAScore;
        public int playerBScore;
        public string stateJson;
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
