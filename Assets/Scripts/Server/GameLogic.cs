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
    public int physicalDamageBonusThisTurn;
    public Dictionary<int, int> cardPlayCounts;

    public GamePlayerState()
    {
        handCardIds = new List<int>();
        discardPileCardIds = new List<int>();
        initialDrawCardIds = new List<int>();
        spentKeywordCardIds = new List<int>();
        buffs = new List<PlayerBuff>();
        cardPlayCounts = new Dictionary<int, int>();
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
    DiscardSelect,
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
    public int fieldDamageBonus;
    public int turnNumber;
    public int fieldChoiceIndex = -1;
    public bool currentTurnUnresponsive;
    public int pendingDiscardCardId;
    public int pendingDiscardByPlayerId;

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
        state.turnNumber = 1;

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

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 0)
        {
            player.score += 1;
        }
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

            if (card.keyword == CardKeyword.Enhance)
            {
                IncrementCardPlayCount(attacker, card.cardId);
            }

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

            if (!nullified && HasDiscardAndAddOraEffect(card))
            {
                if (attacker != null && attacker.handCardIds != null && attacker.handCardIds.Count > 0)
                {
                    HandleDiscardAndAddOra(state, attacker, card);
                }
                else
                {
                    AutoHandleEmptyDiscardAndAddOra(state, attacker, opponent, card, stats, nullified, effectiveKeyword);
                }
                return stats;
            }

            if (!nullified && card.HasEffect("discard_and_check_instant"))
            {
                if (attacker != null && attacker.handCardIds != null && attacker.handCardIds.Count > 0)
                {
                    HandleDiscardAndCheckInstant(state, attacker, card);
                }
                else
                {
                    AutoHandleEmptyDiscardAndCheckInstant(state, attacker, opponent, card, stats, nullified, effectiveKeyword);
                }
                return stats;
            }

            CalculateCardEffects(state, card, attacker, opponent, stats);
        }

        ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);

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
        if (!nullifiedByField && card.keyword == CardKeyword.Enhance)
        {
            IncrementCardPlayCount(attacker, card.cardId);
        }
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
                    case "set_field_effect":
                        state.fieldCardId = state.pendingChoiceCardId;
                        state.fieldChoiceIndex = e.value;
                        break;
                    case "set_field_damage":
                        state.fieldDamageBonus = e.value;
                        break;
                    case "self_hp_loss":
                        if (e.value > 0)
                        {
                            attacker.score -= e.value;
                            if (attacker.score < 0) attacker.score = 0;
                            if (attacker.buffs != null)
                            {
                                foreach (var b in attacker.buffs)
                                {
                                    if (b.selfDamageDrawOne)
                                    {
                                        if (state.sharedDrawPileCardIds.Count > 0)
                                        {
                                            attacker.handCardIds.Add(state.sharedDrawPileCardIds[0]);
                                            state.sharedDrawPileCardIds.RemoveAt(0);
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                }
            }
        }

        if (!nullifiedByField)
            BuffSystem.ApplyBuffEffects(stats, attacker, opponent);

        if (!nullifiedByField && card.keyword == CardKeyword.Enhance && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            int multiplier = 1;
            if (card.enhanceCondition == "each_played" && attacker != null && attacker.cardPlayCounts != null && attacker.cardPlayCounts.TryGetValue(card.cardId, out int count))
                multiplier = count - 1;
            EnhanceSystem.ApplyEnhanceEffects(stats, card, multiplier);
        }

        if (!nullifiedByField)
            BuffSystem.ApplyShieldBlock(stats, opponent);

        ExecuteCardResolution(state, attacker, opponent, stats, nullifiedByField, state.pendingChoiceCardId, -1, CardKeyword.None, card);
        return stats;
    }

    private static bool HasDiscardAndAddOraEffect(GameCard card)
    {
        if (card == null || card.effects == null) return false;
        foreach (var e in card.effects)
        {
            if (e.key == "discard_and_add_ora") return true;
        }
        return false;
    }

    private static void HandleDiscardAndAddOra(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (attacker == null) return;
        state.phase = GamePhase.DiscardSelect;
        state.pendingDiscardCardId = state.pendingCardId;
        state.pendingDiscardByPlayerId = state.pendingPlayedByPlayerId;
    }

    private static void HandleDiscardAndCheckInstant(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (attacker == null) return;
        state.phase = GamePhase.DiscardSelect;
        state.pendingDiscardCardId = state.pendingCardId;
        state.pendingDiscardByPlayerId = state.pendingPlayedByPlayerId;
    }

    private static void AutoHandleEmptyDiscardAndAddOra(GameState state, GamePlayerState attacker, GamePlayerState opponent, GameCard card, GameStats stats, bool nullified, CardKeyword effectiveKeyword)
    {
        int oraCount = 0;
        if (card.effects != null)
            foreach (var e in card.effects)
                if (e.key == "discard_and_add_ora")
                    oraCount = e.value;
        if (attacker != null)
        {
            for (int i = 0; i < oraCount; i++)
                attacker.handCardIds.Add(1);
            attacker.playCount--;
        }
        CalculateCardEffects(state, card, attacker, opponent, stats);
        ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);
        state.phase = GamePhase.Playing;
    }

    private static void AutoHandleEmptyDiscardAndCheckInstant(GameState state, GamePlayerState attacker, GamePlayerState opponent, GameCard card, GameStats stats, bool nullified, CardKeyword effectiveKeyword)
    {
        stats.SetPhysicalDamage(3);
        ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);
        state.phase = GamePhase.Playing;
    }

    private static void CalculateCardEffects(GameState state, GameCard card, GamePlayerState attacker, GamePlayerState opponent, GameStats stats)
    {
        if (card == null) return;
        stats.ApplyFromCard(card);

        if (stats.heal > 0 && attacker != null && attacker.buffs != null)
        {
            int totalHealBonus = 0;
            foreach (var b in attacker.buffs)
                totalHealBonus += b.healBonus;
            if (totalHealBonus > 0)
                stats.AddHeal(totalHealBonus);
        }

        if (attacker != null && attacker.physicalDamageBonusThisTurn > 0 && stats.physicalDamage > 0)
        {
            stats.AddPhysicalDamage(attacker.physicalDamageBonusThisTurn);
        }

        if (card.keyword == CardKeyword.Enhance && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            int multiplier = 1;
            if (card.enhanceCondition == "each_played" && attacker != null && attacker.cardPlayCounts != null && attacker.cardPlayCounts.TryGetValue(card.cardId, out int count))
                multiplier = count - 1;
            EnhanceSystem.ApplyEnhanceEffects(stats, card, multiplier);
        }

        BuffSystem.ApplyBuffEffects(stats, attacker, opponent);
        if (state.fieldDamageBonus != 0)
        {
            stats.AddPhysicalDamage(state.fieldDamageBonus);
            stats.AddMagicDamage(state.fieldDamageBonus);
            if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
            if (stats.magicDamage < 0) stats.SetMagicDamage(0);
        }

        if (attacker != null && attacker.buffs != null)
        {
            foreach (var b in attacker.buffs)
            {
                if (b.convertToTrueDamage)
                {
                    int bonus = 0;
                    foreach (var ab in attacker.buffs)
                        bonus += ab.bonusDamage;
                    stats.AddTrueDamage(stats.physicalDamage + stats.magicDamage + bonus);
                    stats.SetPhysicalDamage(0);
                    stats.SetMagicDamage(0);
                    break;
                }
            }
        }

        if (stats.hpLoss > 0 && opponent != null && opponent.buffs != null)
        {
            foreach (var b in opponent.buffs)
                if (b.hpLossImmune) { stats.SetHpLoss(0); break; }
        }

        BuffSystem.ApplyShieldBlock(stats, opponent);
    }

    private static void IncrementCardPlayCount(GamePlayerState player, int cardId)
    {
        if (player == null) return;
        if (player.cardPlayCounts == null)
            player.cardPlayCounts = new Dictionary<int, int>();
        int current = player.cardPlayCounts.TryGetValue(cardId, out int c) ? c : 0;
        player.cardPlayCounts[cardId] = current + 1;
    }

    public static void ExecuteCardResolution(GameState state, GamePlayerState attacker, GamePlayerState opponent, GameStats stats, bool isNullified, int cardId, int handIndex, CardKeyword effectiveKeyword, GameCard card)
    {
        if (attacker != null)
        {
            if (handIndex >= 0 && handIndex < attacker.handCardIds.Count && attacker.handCardIds[handIndex] == cardId)
            {
                attacker.handCardIds.RemoveAt(handIndex);
            }
            else
            {
                attacker.handCardIds.Remove(cardId);
            }

            if (!isNullified && effectiveKeyword == CardKeyword.Return)
            {
                attacker.handCardIds.Add(cardId);
                if (attacker.spentKeywordCardIds == null)
                    attacker.spentKeywordCardIds = new List<int>();
                attacker.spentKeywordCardIds.Add(cardId);
            }
            else
            {
                attacker.discardPileCardIds.Add(cardId);
            }

            attacker.playCount--;

            if (!isNullified)
            {
                if (effectiveKeyword == CardKeyword.Instant)
                {
                    ProcessInstantKeyword(state, attacker, opponent);
                }

                if (card != null && card.effects != null)
                {
                    foreach (var effect in card.effects)
                    {
                        if (effect.key == "draw" && effect.value > 0)
                        {
                            for (int i = 0; i < effect.value; i++)
                            {
                                if (state.sharedDrawPileCardIds.Count > 0)
                                {
                                    attacker.handCardIds.Add(state.sharedDrawPileCardIds[0]);
                                    state.sharedDrawPileCardIds.RemoveAt(0);
                                }
                            }
                        }
                        else if (effect.key == "reveal_and_filter" && effect.value > 0)
                        {
                            int takeCount = effect.value > state.sharedDrawPileCardIds.Count ? state.sharedDrawPileCardIds.Count : effect.value;
                            var taken = new System.Collections.Generic.List<int>();
                            for (int i = 0; i < takeCount; i++)
                            {
                                int id = state.sharedDrawPileCardIds[0];
                                state.sharedDrawPileCardIds.RemoveAt(0);
                                if (id == 1)
                                {
                                    attacker.handCardIds.Add(id);
                                }
                                else
                                {
                                    taken.Add(id);
                                }
                            }
                            for (int i = taken.Count - 1; i >= 0; i--)
                            {
                                state.sharedDrawPileCardIds.Insert(0, taken[i]);
                            }
                        }
                    }
                }

                if (card != null && card.effects != null)
                {
                    foreach (var effect in card.effects)
                    {
                        if (effect.key == "rising_sun")
                        {
                            int sunDmg = state.turnNumber;
                            if (opponent != null)
                            {
                                attacker.score += sunDmg;
                                opponent.damageTakenThisTurn += sunDmg;
                            }
                            int selfLoss = sunDmg / 2;
                            attacker.score -= selfLoss;
                            if (attacker.score < 0) attacker.score = 0;
                            for (int i = 0; i < sunDmg; i++)
                            {
                                if (state.sharedDrawPileCardIds.Count > 0)
                                {
                                    attacker.handCardIds.Add(state.sharedDrawPileCardIds[0]);
                                    state.sharedDrawPileCardIds.RemoveAt(0);
                                }
                            }
                        }
                    }
                }

                if (card != null && card.effects != null)
                {
                    foreach (var effect in card.effects)
                    {
                        if (effect.key == "self_hp_loss" && effect.value > 0)
                        {
                            attacker.score -= effect.value;
                            if (attacker.score < 0) attacker.score = 0;
                            if (cardId == 24)
                                attacker.physicalDamageBonusThisTurn += 2;
                            if (attacker.buffs != null)
                            {
                                foreach (var b in attacker.buffs)
                                {
                                    if (b.selfDamageDrawOne)
                                    {
                                        if (state.sharedDrawPileCardIds.Count > 0)
                                        {
                                            attacker.handCardIds.Add(state.sharedDrawPileCardIds[0]);
                                            state.sharedDrawPileCardIds.RemoveAt(0);
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

                ProcessGrantBuffs(attacker, opponent, card);

                int scoreGain = stats.TotalOffensiveValue();
                attacker.score += scoreGain;
                attacker.score += stats.heal;

                if (cardId == 1 && attacker.buffs != null)
                {
                    foreach (var buff in attacker.buffs)
                    {
                        if (buff.oraGrantsShield)
                        {
                            attacker.buffs.Add(BuffDefs.CreateShield(1));
                            break;
                        }
                    }
                }
            }
        }

        if (opponent != null && !isNullified)
        {
            int scoreLoss = stats.TotalOffensiveValue();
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
        if (card.cardId == 1 && player != null && player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.oraHasInstant)
                    return CardKeyword.Instant;
            }
        }
        return card.keyword;
    }

    public static bool HasResponseInHand(GamePlayerState player, GameState state)
    {
        if (player == null || player.handCardIds == null) return false;
        if (state != null && state.currentTurnUnresponsive) return false;
        var pendingCard = CardLibrary.GetCardById(state?.pendingCardId ?? 0);
        if (pendingCard != null && pendingCard.effects != null)
        {
            foreach (var e in pendingCard.effects)
                if (e.key == "unresponsive") return false;
        }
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

        if (state.currentTurnUnresponsive)
        {
            error = "本回合不可响应";
            return null;
        }

        var pendingCardUnr = CardLibrary.GetCardById(state?.pendingCardId ?? 0);
        if (pendingCardUnr != null && pendingCardUnr.effects != null)
        {
            foreach (var e in pendingCardUnr.effects)
            {
                if (e.key == "unresponsive")
                {
                    error = "该卡牌不可被响应";
                    return null;
                }
            }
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
        state.fieldChoiceIndex = -1;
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

        state.currentTurnUnresponsive = false;
        state.playerA.physicalDamageBonusThisTurn = 0;
        state.playerB.physicalDamageBonusThisTurn = 0;

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 1)
        {
            var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (currentPlayer != null)
            {
                currentPlayer.score -= 1;
                if (currentPlayer.score < 0) currentPlayer.score = 0;
            }
        }

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        state.turnNumber++;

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
