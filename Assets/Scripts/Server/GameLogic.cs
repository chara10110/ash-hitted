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
    public List<int> spentKeywordCardIds;
    public List<PlayerBuff> buffs;
    public int damageTakenLastTurn;
    public int damageTakenThisTurn;

    public GamePlayerState()
    {
        handCardIds = new List<int>();
        discardPileCardIds = new List<int>();
        initialDrawCardIds = new List<int>();
        spentKeywordCardIds = new List<int>();
        buffs = new List<PlayerBuff>();
    }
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
    ChoicePending,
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
    public int pendingChoiceCardId;
    public int pendingChoiceByPlayerId;
    public bool pendingCardNullified;
    public int fieldCardId;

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
            playerName = playerAName
        };

        state.playerB = new GamePlayerState
        {
            playerId = playerBId,
            playerName = playerBName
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

        int maxIndex = player.initialDrawCardIds.Count - 1;
        foreach (int idx in selected)
        {
            if (idx < 0 || idx > maxIndex) return false;
        }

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

        bool nullified = state.pendingCardNullified;
        state.pendingCardNullified = false;

        if (!nullified && IsCardDisabledByField(state, card))
            nullified = true;

        var attacker = state.GetPlayer(state.pendingPlayedByPlayerId);
        var opponent = state.GetOpponent(state.pendingPlayedByPlayerId);
        CardKeyword effectiveKeyword = CardKeyword.None;

        if (!nullified)
        {
            effectiveKeyword = GetEffectiveKeyword(card, attacker);

            if (card.keyword == CardKeyword.Choice)
            {
                state.phase = GamePhase.ChoicePending;
                state.pendingChoiceCardId = state.pendingCardId;
                state.pendingChoiceByPlayerId = state.pendingPlayedByPlayerId;
                return stats;
            }

            if (card.keyword == CardKeyword.Field)
            {
                SetField(state, state.pendingCardId);
            }

            CalculateCardEffects(state, card, attacker, opponent, stats);
        }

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

            if (!nullified && effectiveKeyword == CardKeyword.Return)
            {
                attacker.handCardIds.Add(state.pendingCardId);
                if (attacker.spentKeywordCardIds == null)
                    attacker.spentKeywordCardIds = new List<int>();
                attacker.spentKeywordCardIds.Add(state.pendingCardId);
            }
            else
            {
                attacker.discardPileCardIds.Add(state.pendingCardId);
            }

            attacker.playCount--;

            if (!nullified)
            {
                if (effectiveKeyword == CardKeyword.Instant)
                {
                    ProcessInstantKeyword(state, attacker, opponent);
                }

                ProcessGrantBuffs(attacker, opponent, card);

                int scoreGain = stats.TotalOffensiveValue();
                attacker.score += scoreGain;

                attacker.score += stats.heal;
            }
        }

        if (opponent != null && !nullified)
        {
            int scoreLoss = stats.TotalOffensiveValue();
            opponent.score -= scoreLoss;
            if (opponent.score < 0) opponent.score = 0;
            opponent.damageTakenThisTurn += scoreLoss;
        }

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;

        state.phase = GamePhase.Playing;

        return stats;
    }

    public static GameStats ResolveChoice(GameState state, int choiceIndex, out string error)
    {
        error = null;
        if (state.phase != GamePhase.ChoicePending)
        {
            error = "当前没有待处理的抉择";
            return null;
        }

        var card = CardLibrary.GetCardById(state.pendingChoiceCardId);
        if (card == null || card.choiceOptions == null || choiceIndex < 0 || choiceIndex >= card.choiceOptions.Count)
        {
            error = "无效的抉择选项";
            return null;
        }

        var chosen = card.choiceOptions[choiceIndex];
        var attacker = state.GetPlayer(state.pendingChoiceByPlayerId);
        var opponent = state.GetOpponent(state.pendingChoiceByPlayerId);
        var stats = new GameStats();
        bool nullifiedByField = IsCardDisabledByField(state, card);
        bool hasSpecialAction = false;
        if (chosen.effects != null && !nullifiedByField)
        {
            foreach (var e in chosen.effects)
            {
                switch (e.key)
                {
                    case "physical_damage":
                    case "magic_damage":
                    case "true_damage":
                    case "poison":
                    case "shield":
                    case "heal":
                    case "hp_loss":
                        CardEffectHelper.ApplyEffect(e.key, e.value, stats);
                        break;
                    case "clear_self_buffs":
                        BuffSystem.ClearPlayerBuffs(attacker);
                        hasSpecialAction = true;
                        break;
                    case "clear_opponent_buffs":
                        BuffSystem.ClearPlayerBuffs(opponent);
                        hasSpecialAction = true;
                        break;
                    case "clear_field":
                        ClearField(state);
                        hasSpecialAction = true;
                        break;
                }
            }
        }

        if (!nullifiedByField)
            BuffSystem.ApplyBuffEffects(stats, attacker, opponent);

        if (!nullifiedByField && card.keyword == CardKeyword.Enhance && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            EnhanceSystem.ApplyEnhanceEffects(stats, card);
        }

        if (!nullifiedByField)
            BuffSystem.ApplyShieldBlock(stats, opponent);

        if (attacker != null)
        {
            attacker.handCardIds.Remove(state.pendingChoiceCardId);
            attacker.discardPileCardIds.Add(state.pendingChoiceCardId);
            attacker.playCount--;

            if (!nullifiedByField)
            {
                ProcessGrantBuffs(attacker, opponent, card);

                int scoreGain = stats.TotalOffensiveValue();
                attacker.score += scoreGain;

                attacker.score += stats.heal;
            }
        }

        if (opponent != null && !nullifiedByField)
        {
            int scoreLoss = stats.TotalOffensiveValue();
            opponent.score -= scoreLoss;
            if (opponent.score < 0) opponent.score = 0;
            opponent.damageTakenThisTurn += scoreLoss;
        }

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;
        state.pendingChoiceCardId = 0;
        state.pendingChoiceByPlayerId = 0;

        state.phase = GamePhase.Playing;
        return stats;
    }

    private static void CalculateCardEffects(GameState state, GameCard card, GamePlayerState attacker, GamePlayerState opponent, GameStats stats)
    {
        if (card == null) return;
        stats.ApplyFromCard(card);

        if (card.keyword == CardKeyword.Enhance && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            EnhanceSystem.ApplyEnhanceEffects(stats, card);
        }

        BuffSystem.ApplyBuffEffects(stats, attacker, opponent);
        BuffSystem.ApplyShieldBlock(stats, opponent);
    }

    private static void ApplyScoreAndCleanup(GameState state, GamePlayerState attacker, GamePlayerState opponent, GameStats stats, bool isNullified, int cardId, int handIndex)
    {
        if (attacker != null)
        {
            attacker.handCardIds.Remove(cardId);
            attacker.discardPileCardIds.Add(cardId);
            attacker.playCount--;

            if (!isNullified)
            {
                int scoreGain = stats.TotalOffensiveValue();
                attacker.score += scoreGain;
                attacker.score += stats.heal;
            }
        }

        if (opponent != null && !isNullified)
        {
            int scoreLoss = stats.TotalOffensiveValue();
            opponent.score -= scoreLoss;
            if (opponent.score < 0) opponent.score = 0;
            opponent.damageTakenThisTurn += scoreLoss;
        }

        state.playerA.confirmedCurrentPlay = false;
        state.playerB.confirmedCurrentPlay = false;
        state.pendingCardId = 0;
        state.pendingPlayedByPlayerId = 0;
        state.pendingHandIndex = 0;
        state.pendingChoiceCardId = 0;
        state.pendingChoiceByPlayerId = 0;
        state.phase = GamePhase.Playing;
    }

    public static void ProcessInstantKeyword(GameState state, GamePlayerState player, GamePlayerState opponent)
    {
        if (state.sharedDrawPileCardIds.Count > 0)
        {
            player.handCardIds.Add(state.sharedDrawPileCardIds[0]);
            state.sharedDrawPileCardIds.RemoveAt(0);
        }
        if (state.sharedDrawPileCardIds.Count > 0)
        {
            opponent.handCardIds.Add(state.sharedDrawPileCardIds[0]);
            state.sharedDrawPileCardIds.RemoveAt(0);
        }
        player.playCount++;
    }

    public static void ProcessGrantBuffs(GamePlayerState player, GamePlayerState opponent, GameCard card)
    {
        if (card == null || card.grantBuffs == null || card.grantBuffs.Count == 0) return;
        var target = card.grantBuffsToOpponent ? opponent : player;
        if (target == null) return;
        if (target.buffs == null)
            target.buffs = new List<PlayerBuff>();
        foreach (var buff in card.grantBuffs)
        {
            target.buffs.Add(new PlayerBuff
            {
                buffName = buff.buffName,
                physicalDamageDealtBonus = buff.physicalDamageDealtBonus,
                physicalDamageTakenReduction = buff.physicalDamageTakenReduction,
                poisonStacks = buff.poisonStacks,
                shieldStacks = buff.shieldStacks
            });
        }
    }

    public static CardKeyword GetEffectiveKeyword(GameCard card, GamePlayerState player)
    {
        if (card == null || card.keyword == CardKeyword.None) return CardKeyword.None;
        if (player != null && player.spentKeywordCardIds != null && player.spentKeywordCardIds.Contains(card.cardId))
            return CardKeyword.None;
        return card.keyword;
    }

    public static bool HasResponseInHand(GamePlayerState player, GameState state)
    {
        if (player == null || player.handCardIds == null) return false;
        var pendingCard = CardLibrary.GetCardById(state?.pendingCardId ?? 0);
        foreach (int cardId in player.handCardIds)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || GetEffectiveKeyword(card, player) != CardKeyword.Response) continue;
            if (string.IsNullOrEmpty(card.keywordParam)) return true;
            if (pendingCard != null)
            {
                bool match = pendingCard.cardType == CardLibrary.ParseCardTypeFromKeyword(card.keywordParam);
                if (match) return true;
            }
        }
        return false;
    }

    public static GameCard RequestRespondPlay(GameState state, int playerId, int handIndex, out string error)
    {
        error = null;
        var player = state.GetPlayer(playerId);
        if (player == null)
        {
            error = "玩家不存在";
            return null;
        }

        if (state.phase != GamePhase.WaitingConfirm)
        {
            error = "当前不是确认阶段";
            return null;
        }

        if (state.pendingPlayedByPlayerId == playerId)
        {
            error = "不能响应自己的出牌";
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

        if (GetEffectiveKeyword(card, player) != CardKeyword.Response)
        {
            error = "该卡牌没有响应词条";
            return null;
        }

        if (IsCardDisabledByField(state, card))
        {
            error = "该类型卡牌被当前场地无效化";
            return null;
        }

        if (!string.IsNullOrEmpty(card.keywordParam))
        {
            var pendingCard = CardLibrary.GetCardById(state.pendingCardId);
            if (pendingCard == null) { error = "待响应卡牌不存在"; return null; }
            bool match = pendingCard.cardType == CardLibrary.ParseCardTypeFromKeyword(card.keywordParam);
            if (!match)
            {
                error = "不满足响应条件";
                return null;
            }
        }

        return card;
    }

    public static GameStats ResolveRespondCard(GameState state, int playerId, int handIndex)
    {
        var player = state.GetPlayer(playerId);
        int cardId = player.handCardIds[handIndex];
        var card = CardLibrary.GetCardById(cardId);
        var opponent = state.GetOpponent(playerId);
        var stats = new GameStats();
        if (card == null) return stats;

        CardKeyword effectiveKeyword = GetEffectiveKeyword(card, player);
        bool nullifiedByField = IsCardDisabledByField(state, card);
        if (!nullifiedByField)
        {
            CalculateCardEffects(state, card, player, opponent, stats);
        }

        if (player != null)
        {
            player.handCardIds.RemoveAt(handIndex);
            player.discardPileCardIds.Add(cardId);
            player.playCount--;

            if (!nullifiedByField)
            {
                if (effectiveKeyword == CardKeyword.Instant)
                {
                    ProcessInstantKeyword(state, player, opponent);
                }

                ProcessGrantBuffs(player, opponent, card);
            }
        }

        if (opponent != null && !nullifiedByField)
        {
            int scoreLoss = stats.TotalOffensiveValue();
            opponent.score -= scoreLoss;
            if (opponent.score < 0) opponent.score = 0;
            opponent.damageTakenThisTurn += scoreLoss;
        }

        if (player != null && !nullifiedByField)
        {
            int scoreGain = stats.TotalOffensiveValue();
            player.score += scoreGain;

            player.score += stats.heal;
        }

        state.pendingCardNullified = true;

        return stats;
    }

    public static void SetField(GameState state, int cardId)
    {
        state.fieldCardId = cardId;
    }

    public static void ClearField(GameState state)
    {
        state.fieldCardId = 0;
    }

    public static bool IsCardDisabledByField(GameState state, GameCard card)
    {
        if (card == null || state.fieldCardId == 0) return false;
        var fieldCard = CardLibrary.GetCardById(state.fieldCardId);
        if (fieldCard == null) return false;
        if (string.IsNullOrEmpty(fieldCard.keywordParam)) return false;
        bool match = card.cardType == CardLibrary.ParseCardTypeFromKeyword(fieldCard.keywordParam);
        return match;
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

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        if (state.BothHandsEmpty())
        {
            state.phase = GamePhase.Ended;
            BuffSystem.ResolvePoisonDamage(state);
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
