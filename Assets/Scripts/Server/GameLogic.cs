using System;
using System.Collections.Generic;

[Serializable]
public class GamePlayerState
{
    public int playerId;
    public string playerName;
    public int score;
    public List<int> handCardIds;
    public List<int> discardPileCardIds;
    public int playCount;
    public bool confirmedCurrentPlay;
    public bool hasSelectedInitialHand;
    public List<int> initialDrawCardIds;
}

[Serializable]
public class GameStats
{
    public int physicalDamage;
    public int magicDamage;
    public int trueDamage;
    public int poison;
    public int shield;
    public int heal;
    public int hpLoss;

    public void SetPhysicalDamage(int v) { physicalDamage = v; }
    public void SetMagicDamage(int v) { magicDamage = v; }
    public void SetTrueDamage(int v) { trueDamage = v; }
    public void SetPoison(int v) { poison = v; }
    public void SetShield(int v) { shield = v; }
    public void SetHeal(int v) { heal = v; }
    public void SetHpLoss(int v) { hpLoss = v; }

    public void AddPhysicalDamage(int v) { physicalDamage += v; }
    public void AddMagicDamage(int v) { magicDamage += v; }
    public void AddTrueDamage(int v) { trueDamage += v; }
    public void AddPoison(int v) { poison += v; }
    public void AddShield(int v) { shield += v; }
    public void AddHeal(int v) { heal += v; }
    public void AddHpLoss(int v) { hpLoss += v; }

    public int TotalOffensiveValue()
    {
        return physicalDamage + magicDamage + trueDamage + hpLoss;
    }

    public void Reset()
    {
        physicalDamage = 0;
        magicDamage = 0;
        trueDamage = 0;
        poison = 0;
        shield = 0;
        heal = 0;
        hpLoss = 0;
    }

    public void ApplyFromCard(GameCard card)
    {
        if (card == null) return;
        SetPhysicalDamage(card.GetEffectValue(CardLibrary.KEY_PHYSICAL_DAMAGE));
        SetMagicDamage(card.GetEffectValue(CardLibrary.KEY_MAGIC_DAMAGE));
        SetTrueDamage(card.GetEffectValue(CardLibrary.KEY_TRUE_DAMAGE));
        SetPoison(card.GetEffectValue(CardLibrary.KEY_POISON));
        SetShield(card.GetEffectValue(CardLibrary.KEY_SHIELD));
        SetHeal(card.GetEffectValue(CardLibrary.KEY_HEAL));
        SetHpLoss(card.GetEffectValue(CardLibrary.KEY_HP_LOSS));
    }
}

public enum GamePhase
{
    WaitingForPlayers,
    InitialDraw,
    InitialSelect,
    Playing,
    WaitingConfirm,
    Ended
}

[Serializable]
public class GameState
{
    public int gameId;
    public int roomId;
    public GamePhase phase;
    public int currentTurnPlayerId;
    public int firstPlayerId;
    public List<int> sharedDrawPileCardIds;
    public GamePlayerState playerA;
    public GamePlayerState playerB;
    public int pendingCardId;
    public int pendingPlayedByPlayerId;
    public int pendingHandIndex;

    public GamePlayerState GetPlayer(int playerId)
    {
        if (playerA != null && playerA.playerId == playerId) return playerA;
        if (playerB != null && playerB.playerId == playerId) return playerB;
        return null;
    }

    public GamePlayerState GetOpponent(int playerId)
    {
        if (playerA != null && playerA.playerId == playerId) return playerB;
        if (playerB != null && playerB.playerId == playerId) return playerA;
        return null;
    }

    public bool BothPlayersJoined()
    {
        return playerA != null && playerB != null;
    }

    public bool BothHandsEmpty()
    {
        return (playerA == null || playerA.handCardIds == null || playerA.handCardIds.Count == 0)
            && (playerB == null || playerB.handCardIds == null || playerB.handCardIds.Count == 0);
    }

    public bool BothInitialSelected()
    {
        return playerA != null && playerA.hasSelectedInitialHand
            && playerB != null && playerB.hasSelectedInitialHand;
    }
}

public static class GameLogic
{
    public static void InitializeGame(GameState state, int playerAId, string playerAName, int playerBId, string playerBName)
    {
        var deck = CardLibrary.CreateShuffledDeck();

        state.sharedDrawPileCardIds = new List<int>();
        foreach (var card in deck)
        {
            state.sharedDrawPileCardIds.Add(card.cardId);
        }

        var rng = new System.Random();
        int firstPlayer = rng.Next(2) == 0 ? playerAId : playerBId;
        state.firstPlayerId = firstPlayer;
        state.currentTurnPlayerId = firstPlayer;
        state.phase = GamePhase.InitialDraw;

        state.playerA = new GamePlayerState
        {
            playerId = playerAId,
            playerName = playerAName,
            score = 0,
            handCardIds = new List<int>(),
            discardPileCardIds = new List<int>(),
            playCount = 0,
            confirmedCurrentPlay = false,
            hasSelectedInitialHand = false,
            initialDrawCardIds = new List<int>()
        };

        state.playerB = new GamePlayerState
        {
            playerId = playerBId,
            playerName = playerBName,
            score = 0,
            handCardIds = new List<int>(),
            discardPileCardIds = new List<int>(),
            playCount = 0,
            confirmedCurrentPlay = false,
            hasSelectedInitialHand = false,
            initialDrawCardIds = new List<int>()
        };
    }

    public static List<int> DrawInitialCards(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null || player.initialDrawCardIds.Count > 0) return player?.initialDrawCardIds;

        for (int i = 0; i < 8; i++)
        {
            if (state.sharedDrawPileCardIds.Count == 0) break;
            int cardId = state.sharedDrawPileCardIds[0];
            state.sharedDrawPileCardIds.RemoveAt(0);
            player.initialDrawCardIds.Add(cardId);
        }

        return player.initialDrawCardIds;
    }

    public static bool SelectInitialHand(GameState state, int playerId, List<int> keptCardIndices)
    {
        var player = state.GetPlayer(playerId);
        if (player == null || player.hasSelectedInitialHand) return false;
        if (keptCardIndices == null || keptCardIndices.Count != 5) return false;

        var selected = new HashSet<int>(keptCardIndices);
        if (selected.Count != 5) return false;

        for (int i = 0; i < player.initialDrawCardIds.Count; i++)
        {
            int cardId = player.initialDrawCardIds[i];
            if (selected.Contains(i))
            {
                player.handCardIds.Add(cardId);
            }
            else
            {
                player.discardPileCardIds.Add(cardId);
            }
        }

        player.initialDrawCardIds.Clear();
        player.hasSelectedInitialHand = true;
        return true;
    }

    public static void StartPlayingPhase(GameState state)
    {
        state.phase = GamePhase.Playing;
        StartTurn(state, state.currentTurnPlayerId);
    }

    public static void StartTurn(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return;

        player.playCount = 1;
        state.phase = GamePhase.Playing;
    }

    public static bool CanPlayCard(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null || player.playCount <= 0) return false;
        if (player.handCardIds == null || player.handCardIds.Count == 0) return false;
        return state.currentTurnPlayerId == playerId
            && state.phase == GamePhase.Playing;
    }

    public static bool CanEndTurn(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return false;
        if (state.currentTurnPlayerId != playerId) return false;
        if (state.phase != GamePhase.Playing) return false;

        if (player.playCount > 0 && player.handCardIds != null && player.handCardIds.Count > 0)
        {
            return false;
        }

        return true;
    }

    public static GameCard RequestPlayCard(GameState state, int playerId, int handIndex, out string error)
    {
        error = null;
        var player = state.GetPlayer(playerId);
        if (player == null)
        {
            error = "玩家不存在";
            return null;
        }

        if (!CanPlayCard(state, playerId))
        {
            error = "无法出牌";
            return null;
        }

        if (handIndex < 0 || handIndex >= player.handCardIds.Count)
        {
            error = "无效的手牌索引";
            return null;
        }

        int cardId = player.handCardIds[handIndex];
        var card = CardLibrary.GetCardById(cardId);
        if (card == null)
        {
            error = "卡牌不存在";
            return null;
        }

        state.pendingCardId = cardId;
        state.pendingPlayedByPlayerId = playerId;
        state.pendingHandIndex = handIndex;
        state.phase = GamePhase.WaitingConfirm;
        player.confirmedCurrentPlay = true;
        state.GetOpponent(playerId).confirmedCurrentPlay = false;

        return card;
    }

    public static bool ConfirmPlay(GameState state, int playerId, out string error)
    {
        error = null;
        if (state.phase != GamePhase.WaitingConfirm)
        {
            error = "当前没有待确认的出牌";
            return false;
        }

        var player = state.GetPlayer(playerId);
        if (player == null)
        {
            error = "玩家不存在";
            return false;
        }

        player.confirmedCurrentPlay = true;

        if (state.playerA.confirmedCurrentPlay && state.playerB.confirmedCurrentPlay)
        {
            return true;
        }

        return false;
    }

    public static GameStats ResolveCard(GameState state)
    {
        var card = CardLibrary.GetCardById(state.pendingCardId);
        var stats = new GameStats();
        if (card == null) return stats;

        stats.ApplyFromCard(card);

        var attacker = state.GetPlayer(state.pendingPlayedByPlayerId);
        var defender = state.GetOpponent(state.pendingPlayedByPlayerId);

        if (attacker != null)
        {
            int idx = state.pendingHandIndex;
            if (idx >= 0 && idx < attacker.handCardIds.Count && attacker.handCardIds[idx] == state.pendingCardId)
            {
                attacker.handCardIds.RemoveAt(idx);
            }
            else
            {
                attacker.handCardIds.Remove(state.pendingCardId);
            }
            attacker.discardPileCardIds.Add(state.pendingCardId);
            attacker.playCount--;

            int scoreGain = stats.TotalOffensiveValue();
            attacker.score += scoreGain;
        }

        if (defender != null)
        {
            int scoreLoss = stats.TotalOffensiveValue();
            defender.score -= scoreLoss;
            if (defender.score < 0) defender.score = 0;
        }

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;

        state.phase = GamePhase.Playing;

        return stats;
    }

    public static bool EndTurn(GameState state, int playerId, out string error)
    {
        error = null;
        if (!CanEndTurn(state, playerId))
        {
            error = "无法结束回合";
            return false;
        }

        var opponent = state.GetOpponent(playerId);
        if (opponent == null)
        {
            error = "对手不存在";
            return false;
        }

        state.currentTurnPlayerId = opponent.playerId;
        StartTurn(state, opponent.playerId);

        if (state.BothHandsEmpty())
        {
            state.phase = GamePhase.Ended;
        }

        return true;
    }

    public static int GetWinnerId(GameState state)
    {
        if (state.phase != GamePhase.Ended) return 0;
        if (state.playerA.score > state.playerB.score) return state.playerA.playerId;
        if (state.playerB.score > state.playerA.score) return state.playerB.playerId;
        return -1;
    }
}
