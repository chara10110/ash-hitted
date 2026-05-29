using System;
using System.Collections.Generic;

[Serializable]
public class GamePlayerState
{
    public int playerId;
    public string playerName;
    public int hp;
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
    public bool nullifySpecialThisTurn;
    public bool damageDealtThisTurn;
    public int cardsPlayedThisTurn;
    public bool lastPlayedWasResponded;
    public Dictionary<int, int> cardPlayCounts;
    public bool pendingSpeedBuff;
    public bool stoneMaskBuff;
    public int nextTurnPlayCountBonus;
    public int nextTurnPhysicalDamageBonus;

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
    Supply,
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
    public bool responseAckFromPlayerA;
    public bool responseAckFromPlayerB;
    public bool resolveCompleteFromPlayerA;
    public bool resolveCompleteFromPlayerB;
    public int respondCardId;
    public int respondPlayerId;
    public int preResolvedChoiceIndex = -1;
    public bool pendingCardIsCancelPlay;
    public int gameStage;
    public int supplyIndex;
    public int supplyPlayerAChoice;
    public int supplyPlayerBChoice;
    public bool supplyResolveCompleteFromPlayerA;
    public bool supplyResolveCompleteFromPlayerB;
    public List<int> pendingSupplyPoints;
    public int supplyPointsUsedMask;
    public bool anyPlayerHpEverLow;
    public int lastRevealedCardId;
    public bool pendingRevealChoiceActive;
    public int pendingRevealChoiceCardId;
    public int pendingRevealChoiceByPlayerId;
    public int revealChoiceIndex;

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
        state.revealChoiceIndex = -1;

        state.playerA = new GamePlayerState
        {
            playerId = playerAId,
            playerName = playerAName,
            hp = 20
        };

        state.playerB = new GamePlayerState
        {
            playerId = playerBId,
            playerName = playerBName,
            hp = 20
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
        state.gameStage = 1;

        // 补给点已停用
        // if (!IsSupplyPointUsed(state, 1))
        // {
        //     state.pendingSupplyPoints = new List<int> { 1 };
        //     state.phase = GamePhase.Supply;
        //     return;
        // }

        StartTurn(state, state.currentTurnPlayerId);
    }

    public static void StartTurn(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return;

        if (player.pendingSpeedBuff)
        {
            state.currentTurnUnresponsive = true;
            player.pendingSpeedBuff = false;
        }

        player.playCount = 1 + player.nextTurnPlayCountBonus;
        player.nextTurnPlayCountBonus = 0;
        player.physicalDamageBonusThisTurn += player.nextTurnPhysicalDamageBonus;
        player.nextTurnPhysicalDamageBonus = 0;
        state.phase = GamePhase.Playing;
        player.cardsPlayedThisTurn = 0;
        player.lastPlayedWasResponded = false;

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.speedTrigger && state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    state.sharedDrawPileCardIds.RemoveAt(0);
                    var topCard = CardLibrary.GetCardById(topCardId);
                    if (topCard != null && topCard.cardType == CardType.Spell)
                        player.handCardIds.Add(topCardId);
                    else
                        player.discardPileCardIds.Add(topCardId);
                }
            }
        }

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 0)
        {
            var opponent = state.GetOpponent(playerId);
            if (opponent != null)
            {
                opponent.hp -= 1;
                if (opponent.hp < 0) opponent.hp = 0;
            }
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

    public static bool CanPlayCard(GameState state, int playerId, int cardId, out string error)
    {
        error = null;
        var player = state.GetPlayer(playerId);
        if (player == null)
        {
            error = "无法出牌";
            return false;
        }
        if (player.handCardIds == null || player.handCardIds.Count == 0)
        {
            error = "手牌为空";
            return false;
        }
        if (state.currentTurnPlayerId != playerId || state.phase != GamePhase.Playing)
        {
            error = "当前不是出牌阶段";
            return false;
        }

        var playCard = CardLibrary.GetCardById(cardId);
        if (playCard == null)
        {
            error = "卡牌不存在";
            return false;
        }

        bool isCancelPlay = player.playCount <= 0;
        if (isCancelPlay)
        {
            if (!playCard.keyword.HasFlag(CardKeyword.Cancel))
            {
                error = "无法出牌";
                return false;
            }
            if (IsCardDisabledByField(state, playCard))
            {
                error = "该类型卡牌被当前场地无效化";
                return false;
            }
            if (!CancelSystem.EvaluateCancelCondition(state, player, playCard))
            {
                error = "不满足取消条件";
                return false;
            }
        }

        foreach (int cid in player.handCardIds)
        {
            var c = CardLibrary.GetCardById(cid);
            if (c != null && c.mustPlayFirst && cid != cardId)
            {
                error = "必须优先打出" + c.cardName;
                return false;
            }
        }
        return true;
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

        if (handIndex < 0 || handIndex >= player.handCardIds.Count)
        {
            error = "无效的手牌索引";
            return null;
        }

        int cardId = player.handCardIds[handIndex];

        if (!CanPlayCard(state, playerId, cardId, out error))
        {
            return null;
        }

        var card = CardLibrary.GetCardById(cardId);
        if (card == null)
        {
            error = "卡牌不存在";
            return null;
        }

        state.pendingCardId = cardId;
        state.pendingPlayedByPlayerId = playerId;
        state.pendingHandIndex = handIndex;
        state.pendingCardIsCancelPlay = player.playCount <= 0;
        state.phase = GamePhase.WaitingConfirm;
        state.GetOpponent(playerId).confirmedCurrentPlay = false;
        player.confirmedCurrentPlay = true;

        player.handCardIds.RemoveAt(handIndex);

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

        if (!nullified && card.cardType == CardType.Special && attacker != null && attacker.nullifySpecialThisTurn)
            nullified = true;

        var opponent = state.GetOpponent(state.pendingPlayedByPlayerId);
        CardKeyword effectiveKeyword = CardKeyword.None;

        if (!nullified)
        {
            effectiveKeyword = GetEffectiveKeywords(card, attacker);

            if (card.keyword.HasFlag(CardKeyword.Enhance))
            {
                IncrementCardPlayCount(attacker, card.cardId);
            }

            if (card.keyword.HasFlag(CardKeyword.Choice))
            {
                if (state.preResolvedChoiceIndex >= 0)
                {
                    int ci = state.preResolvedChoiceIndex;
                    state.preResolvedChoiceIndex = -1;
                    if (ci >= 0 && ci < card.choiceOptions.Count)
                    {
                        var chosen = card.choiceOptions[ci];
                        if (chosen.effects != null)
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
                                        break;
                                    case "clear_opponent_buffs":
                                        BuffSystem.ClearPlayerBuffs(opponent);
                                        break;
                                    case "clear_field":
                                        ClearField(state);
                                        break;
                                    case "set_field_effect":
                                        ClearField(state);
                                        state.fieldCardId = card.cardId;
                                        state.fieldChoiceIndex = e.value;
                                        break;
                                    case "set_field_damage":
                                        state.fieldDamageBonus = e.value;
                                        break;
                                    case "self_hp_loss":
                                        if (e.value > 0)
                                        {
                                            bool hlImmune = false;
                                            if (attacker.buffs != null)
                                            {
                                                foreach (var b in attacker.buffs)
                                                    if (b.hpLossImmune) { hlImmune = true; break; }
                                            }
                                            if (!hlImmune)
                                            {
                                                attacker.hp -= e.value;
                                                if (attacker.hp < 0) attacker.hp = 0;
                                            }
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
                    }

                    if (!nullified)
                    {
                        BuffSystem.ApplyBuffEffects(stats, attacker, opponent);
                        if (card.keyword.HasFlag(CardKeyword.Enhance) && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
                        {
                            int multiplier = EnhanceSystem.GetEnhanceMultiplier(state, attacker, card);
                            EnhanceSystem.ApplyEnhanceEffects(stats, card, multiplier);
                        }
                        BuffSystem.ApplyShieldBlock(stats, opponent);
                    }
                    if (card.keyword.HasFlag(CardKeyword.Field))
                    {
                        SetField(state, state.pendingCardId);
                    }
                    ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);
                    return stats;
                }
            }

            if (card.keyword.HasFlag(CardKeyword.Field))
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

            if (!nullified && card.cardId == 49 && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card) && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
            {
                if (state.revealChoiceIndex < 0)
                {
                    state.pendingRevealChoiceActive = true;
                    state.pendingRevealChoiceCardId = card.cardId;
                    state.pendingRevealChoiceByPlayerId = state.pendingPlayedByPlayerId;
                    return new GameStats();
                }
                else
                {
                    int idx = state.revealChoiceIndex;
                    if (idx >= 0 && idx < opponent.handCardIds.Count)
                        state.lastRevealedCardId = opponent.handCardIds[idx];
                }
            }

            CalculateCardEffects(state, card, attacker, opponent, stats);
        }

        int capturedRevealedCardId = state.lastRevealedCardId;
        ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);
        state.lastRevealedCardId = capturedRevealedCardId;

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
        attacker.discardPileCardIds.Add(state.pendingCardId);
        state.phase = GamePhase.DiscardSelect;
        state.pendingDiscardCardId = state.pendingCardId;
        state.pendingDiscardByPlayerId = state.pendingPlayedByPlayerId;
    }

    private static void HandleDiscardAndCheckInstant(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (attacker == null) return;
        attacker.discardPileCardIds.Add(state.pendingCardId);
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
        }
        CalculateCardEffects(state, card, attacker, opponent, stats);
        ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);
        if (state.phase != GamePhase.Ended)
            state.phase = GamePhase.Playing;
    }

    private static void AutoHandleEmptyDiscardAndCheckInstant(GameState state, GamePlayerState attacker, GamePlayerState opponent, GameCard card, GameStats stats, bool nullified, CardKeyword effectiveKeyword)
    {
        stats.SetPhysicalDamage(3);
        ExecuteCardResolution(state, attacker, opponent, stats, nullified, state.pendingCardId, state.pendingHandIndex, effectiveKeyword, card);
        if (state.phase != GamePhase.Ended)
            state.phase = GamePhase.Playing;
    }

    private static void CalculateCardEffects(GameState state, GameCard card, GamePlayerState attacker, GamePlayerState opponent, GameStats stats)
    {
        if (card == null) return;
        stats.ApplyFromCard(card);

        if (card.effects != null)
        {
            foreach (var effect in card.effects)
            {
                if (effect.key == "cards_played_damage")
                {
                    int baseCount = (attacker != null ? attacker.cardsPlayedThisTurn : 0) + 1;
                    stats.AddMagicDamage(baseCount * effect.value);
                }
                else if (effect.key == "discard_count_damage")
                {
                    int discardCount = attacker != null && attacker.discardPileCardIds != null ? attacker.discardPileCardIds.Count : 0;
                    stats.AddMagicDamage(discardCount / 2);
                }
            }
        }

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

        if (card.keyword.HasFlag(CardKeyword.Enhance) && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            int multiplier = EnhanceSystem.GetEnhanceMultiplier(state, attacker, card);
            EnhanceSystem.ApplyEnhanceEffects(stats, card, multiplier);
        }

        if (state.fieldDamageBonus != 0)
        {
            if (stats.physicalDamage > 0)
                stats.AddPhysicalDamage(state.fieldDamageBonus);
            if (stats.magicDamage > 0)
                stats.AddMagicDamage(state.fieldDamageBonus);
            if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
            if (stats.magicDamage < 0) stats.SetMagicDamage(0);
        }

        if (attacker != null && attacker.buffs != null && (stats.physicalDamage > 0 || stats.magicDamage > 0))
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

        BuffSystem.ApplyBuffEffects(stats, attacker, opponent);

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
            if (!isNullified && effectiveKeyword.HasFlag(CardKeyword.Return))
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

            if (state != null && state.pendingCardIsCancelPlay)
            {
                attacker.playCount++;
                state.pendingCardIsCancelPlay = false;
            }

            if (!isNullified)
            {
                attacker.cardsPlayedThisTurn++;
                if (effectiveKeyword.HasFlag(CardKeyword.Instant))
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
                            int selfLoss = sunDmg / 2;

                            stats.SetPhysicalDamage(sunDmg);

                            if (attacker != null)
                            {
                                attacker.hp -= selfLoss;
                                if (attacker.hp < 0) attacker.hp = 0;
                            }

                            int drawCount = selfLoss < 2 ? selfLoss : 2;
                            for (int i = 0; i < drawCount; i++)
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

                ProcessGrantBuffs(attacker, opponent, card);

                if (cardId == 36)
                {
                    attacker.playCount += 2;
                    state.currentTurnUnresponsive = true;
                    attacker.nullifySpecialThisTurn = true;
                }

                if (cardId == 43)
                {
                    attacker.playCount += 1;
                }

                if (cardId == 52)
                {
                    attacker.nextTurnPlayCountBonus += 1;
                    attacker.nextTurnPhysicalDamageBonus += 2;
                }

                if (card != null && card.effects != null)
                {
                    foreach (var effect in card.effects)
                    {
                        if (effect.key == "self_hp_loss" && effect.value > 0)
                        {
                            bool hpLossImmune = false;
                            if (attacker.buffs != null)
                            {
                                foreach (var b in attacker.buffs)
                                    if (b.hpLossImmune) { hpLossImmune = true; break; }
                            }
                            if (!hpLossImmune)
                            {
                                attacker.hp -= effect.value;
                                if (attacker.hp < 0) attacker.hp = 0;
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
                        else if (effect.key == "shield_equal_opponent_poison")
                        {
                            int oppPoison = 0;
                            if (opponent != null && opponent.buffs != null)
                                foreach (var b in opponent.buffs)
                                    oppPoison += b.poisonStacks;
                            if (oppPoison > 0)
                                BuffSystem.AddShieldToPlayer(attacker, oppPoison);
                        }
                        else if (effect.key == "poison_equal_opponent_shield")
                        {
                            int oppShield = 0;
                            if (opponent != null && opponent.buffs != null)
                                foreach (var b in opponent.buffs)
                                    oppShield += b.shieldStacks;
                            if (oppShield > 0)
                            {
                                if (opponent.buffs == null)
                                    opponent.buffs = new System.Collections.Generic.List<PlayerBuff>();
                                opponent.buffs.Add(BuffDefs.CreatePoison(oppShield));
                            }
                        }
                    }
                }

                int scoreGain = stats.TotalOffensiveValue();
                if (opponent != null)
                {
                    opponent.hp -= scoreGain;
                    if (opponent.hp < 0) opponent.hp = 0;
                }
                if (scoreGain > 0 && attacker != null && attacker.stoneMaskBuff)
                {
                    attacker.hp += scoreGain;
                }
                if (scoreGain > 0)
                    attacker.damageDealtThisTurn = true;
                if (attacker != null)
                {
                    attacker.hp += stats.heal;
                }

                if (cardId == 1 && attacker.buffs != null)
                {
                    foreach (var buff in attacker.buffs)
                    {
                        if (buff.oraGrantsShield)
                        {
                            BuffSystem.AddShieldToPlayer(attacker, 1);
                            break;
                        }
                    }
                }

                if (cardId == 40 && stats.magicDamage > 0)
                {
                    BuffSystem.AddShieldToPlayer(attacker, stats.magicDamage);
                }

                if (attacker != null && attacker.buffs != null && (stats.physicalDamage > 0 || stats.magicDamage > 0))
                {
                    foreach (var b in attacker.buffs)
                    {
                        if (b.poisonOnDamage)
                        {
                            if (opponent.buffs == null)
                                opponent.buffs = new System.Collections.Generic.List<PlayerBuff>();
                            opponent.buffs.Add(BuffDefs.CreatePoison(1));
                            break;
                        }
                    }
                }

                if (card != null && card.cardType == CardType.Spell && attacker != null && attacker.buffs != null)
                {
                    foreach (var b in attacker.buffs)
                    {
                        if (b.poisonOnSpell)
                        {
                            if (opponent.buffs == null)
                                opponent.buffs = new System.Collections.Generic.List<PlayerBuff>();
                            opponent.buffs.Add(BuffDefs.CreatePoison(1));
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
        state.lastRevealedCardId = 0;
        state.pendingRevealChoiceActive = false;
        state.pendingRevealChoiceCardId = 0;
        state.pendingRevealChoiceByPlayerId = 0;
        state.revealChoiceIndex = -1;
        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
            state.phase = GamePhase.Ended;
        else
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
            if (buff.shieldStacks > 0)
            {
                BuffSystem.AddShieldToPlayer(target, buff.shieldStacks);
            }
            else
            {
                target.buffs.Add(new PlayerBuff
                {
                    buffName = buff.buffName,
                    physicalDamageDealtBonus = buff.physicalDamageDealtBonus,
                    physicalDamageTakenReduction = buff.physicalDamageTakenReduction,
                    poisonStacks = buff.poisonStacks,
                    shieldStacks = buff.shieldStacks,
                    oraHasInstant = buff.oraHasInstant,
                    oraGrantsShield = buff.oraGrantsShield,
                    healBonus = buff.healBonus,
                    hpLossImmune = buff.hpLossImmune,
                    convertToTrueDamage = buff.convertToTrueDamage,
                    bonusDamage = buff.bonusDamage,
                    selfDamageDrawOne = buff.selfDamageDrawOne,
                    physicalDamageDealtReduction = buff.physicalDamageDealtReduction,
                    magicDamageDealtReduction = buff.magicDamageDealtReduction,
                    concludeTrigger = buff.concludeTrigger,
                    chaosBuff = buff.chaosBuff,
                    magicDamageTakenReduction = buff.magicDamageTakenReduction,
                    speedTrigger = buff.speedTrigger,
                    magicDamageDealtBonus = buff.magicDamageDealtBonus,
                    poisonOnDamage = buff.poisonOnDamage,
                    poisonOnSpell = buff.poisonOnSpell,
                    poisonImmune = buff.poisonImmune
                });
            }
        }
    }

    public static CardKeyword GetEffectiveKeywords(GameCard card, GamePlayerState player)
    {
        if (card == null || card.keyword == CardKeyword.None) return CardKeyword.None;

        CardKeyword result = card.keyword;

        if (player != null && player.spentKeywordCardIds != null && player.spentKeywordCardIds.Contains(card.cardId))
            result &= ~CardKeyword.Return;

        if (card.cardId == 1 && player != null && player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.oraHasInstant)
                    result |= CardKeyword.Instant;
            }
        }
        return result;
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
            if (card == null || !GetEffectiveKeywords(card, player).HasFlag(CardKeyword.Response)) continue;
            if (IsCardDisabledByField(state, card)) continue;
            if (string.IsNullOrEmpty(card.keywordParam)) return true;
            if (pendingCard != null)
            {
                bool match = pendingCard.cardType == CardLibrary.ParseCardTypeFromKeyword(card.keywordParam);
                if (match) return true;
            }
        }
        return false;
    }

    public static List<int> GetRespondableHandIndices(GamePlayerState player, GameState state)
    {
        var result = new List<int>();
        if (player == null || player.handCardIds == null) return result;
        if (state != null && state.currentTurnUnresponsive) return result;
        var pendingCard = CardLibrary.GetCardById(state?.pendingCardId ?? 0);
        if (pendingCard != null && pendingCard.effects != null)
        {
            foreach (var e in pendingCard.effects)
                if (e.key == "unresponsive") return result;
        }
        for (int i = 0; i < player.handCardIds.Count; i++)
        {
            int cardId = player.handCardIds[i];
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || !GetEffectiveKeywords(card, player).HasFlag(CardKeyword.Response)) continue;
            if (IsCardDisabledByField(state, card)) continue;
            if (string.IsNullOrEmpty(card.keywordParam))
            {
                result.Add(i);
                continue;
            }
            if (pendingCard != null)
            {
                bool match = pendingCard.cardType == CardLibrary.ParseCardTypeFromKeyword(card.keywordParam);
                if (match) result.Add(i);
            }
        }
        return result;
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

        if (!GetEffectiveKeywords(card, player).HasFlag(CardKeyword.Response))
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

        CardKeyword effectiveKeyword = GetEffectiveKeywords(card, player);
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
                ProcessGrantBuffs(player, opponent, card);
            }
        }

        if (opponent != null && !nullifiedByField)
        {
            int scoreLoss = stats.TotalOffensiveValue();
            opponent.hp -= scoreLoss;
            if (opponent.hp < 0) opponent.hp = 0;
            opponent.damageTakenThisTurn += scoreLoss;
        }

        if (player != null && !nullifiedByField)
        {
            int scoreGain = stats.TotalOffensiveValue();
            if (scoreGain > 0)
                player.damageDealtThisTurn = true;

            if (player != null)
            {
                player.hp += stats.heal;
            }
        }

        if (card != null && card.effects != null && !nullifiedByField)
        {
            foreach (var effect in card.effects)
            {
                if (effect.key == "self_hp_loss" && effect.value > 0)
                {
                    player.hp -= effect.value;
                    if (player.hp < 0) player.hp = 0;
                }
            }
        }

        state.pendingCardNullified = true;

        var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
        if (pendingPlayer != null) pendingPlayer.lastPlayedWasResponded = true;

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
            state.phase = GamePhase.Ended;

        return stats;
    }

    public static void SetField(GameState state, int cardId)
    {
        state.fieldCardId = cardId;
        state.fieldDamageBonus = 0;
        state.fieldChoiceIndex = -1;
    }

    public static void ClearField(GameState state)
    {
        state.fieldCardId = 0;
        state.fieldDamageBonus = 0;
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

        var endingPlayer = state.GetPlayer(playerId);
        if (endingPlayer != null && endingPlayer.buffs != null)
        {
            foreach (var buff in endingPlayer.buffs)
            {
                if (buff.concludeTrigger && !endingPlayer.damageDealtThisTurn)
                {
                    var concludeStats = new GameStats();
                    concludeStats.SetMagicDamage(1);

                    if (endingPlayer.buffs != null)
                    {
                        foreach (var b in endingPlayer.buffs)
                        {
                            if (b.convertToTrueDamage)
                            {
                                int bonus = 0;
                                foreach (var ab in endingPlayer.buffs)
                                    bonus += ab.bonusDamage;
                                concludeStats.AddTrueDamage(concludeStats.magicDamage + bonus);
                                concludeStats.SetMagicDamage(0);
                                break;
                            }
                        }
                    }

                    BuffSystem.ApplyBuffEffects(concludeStats, endingPlayer, opponent);
                    BuffSystem.ApplyShieldBlock(concludeStats, opponent);
                    int totalDmg = concludeStats.magicDamage + concludeStats.trueDamage;
                    if (totalDmg > 0)
                    {
                        opponent.hp -= totalDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                        opponent.damageTakenThisTurn += totalDmg;
                    }
                }
            }
        }

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return true;
        }

        if (state.playerA.hp <= 10 || state.playerB.hp <= 10)
        {
            state.anyPlayerHpEverLow = true;
        }

        if (state.gameStage < 2 && state.turnNumber == 4 && playerId != state.firstPlayerId)
        {
            state.gameStage = 2;
        }

        if (state.gameStage < 3 && endingPlayer != null && endingPlayer.handCardIds.Count == 0)
        {
            state.gameStage = 3;
        }

        var supplyTriggers = GetPendingSupplyTriggers(state, playerId, endingPlayer);
        if (supplyTriggers.Count > 0)
        {
            state.pendingSupplyPoints = supplyTriggers;
            state.phase = GamePhase.Supply;
            return true;
        }

        state.currentTurnPlayerId = opponent.playerId;
        StartTurn(state, opponent.playerId);

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return true;
        }

        state.currentTurnUnresponsive = false;
        state.playerA.physicalDamageBonusThisTurn = 0;
        state.playerB.physicalDamageBonusThisTurn = 0;
        state.playerA.nullifySpecialThisTurn = false;
        state.playerB.nullifySpecialThisTurn = false;
        state.playerA.damageDealtThisTurn = false;
        state.playerB.damageDealtThisTurn = false;
        state.playerA.cardsPlayedThisTurn = 0;
        state.playerB.cardsPlayedThisTurn = 0;
        state.playerA.lastPlayedWasResponded = false;
        state.playerB.lastPlayedWasResponded = false;

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 1)
        {
            var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (currentPlayer != null)
            {
                currentPlayer.hp++;
            }
        }

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        state.turnNumber++;

        if (state.gameStage >= 3 && state.BothHandsEmpty())
        {
            state.phase = GamePhase.Ended;
            BuffSystem.ResolvePoisonDamage(state);
        }

        return true;
    }

    public static int GetWinnerId(GameState state)
    {
        if (state.phase != GamePhase.Ended) return 0;
        if (state.playerA.hp > state.playerB.hp) return state.playerA.playerId;
        if (state.playerB.hp > state.playerA.hp) return state.playerB.playerId;
        return -1;
    }

    private static List<int> GetPendingSupplyTriggers(GameState state, int endingPlayerId, GamePlayerState endingPlayer)
    {
        // 补给点已停用
        return new List<int>();
    }

    public static bool IsSupplyPointUsed(GameState state, int supplyIndex)
    {
        return (state.supplyPointsUsedMask & (1 << (supplyIndex - 1))) != 0;
    }

    public static void MarkSupplyPointUsed(GameState state, int supplyIndex)
    {
        state.supplyPointsUsedMask |= (1 << (supplyIndex - 1));
    }

    public static int PopNextSupplyPoint(GameState state)
    {
        if (state.pendingSupplyPoints == null || state.pendingSupplyPoints.Count == 0) return 0;
        int idx = state.pendingSupplyPoints[0];
        state.pendingSupplyPoints.RemoveAt(0);
        return idx;
    }

    public static int PeekSupplyPoint(GameState state)
    {
        if (state.pendingSupplyPoints == null || state.pendingSupplyPoints.Count == 0) return 0;
        return state.pendingSupplyPoints[0];
    }

    public static void ApplySupplyDrawEffect(GameState state, int supplyIndex)
    {
        if (supplyIndex == 1 || supplyIndex == 4)
            DrawCardsForPlayer(state, state.playerA, 2);
        else
            DrawCardsForPlayer(state, state.playerA, 1);

        if (supplyIndex == 1 || supplyIndex == 4)
            DrawCardsForPlayer(state, state.playerB, 2);
        else
            DrawCardsForPlayer(state, state.playerB, 1);
    }

    private static void DrawCardsForPlayer(GameState state, GamePlayerState player, int count)
    {
        if (player == null) return;
        int drawn = 0;
        while (drawn < count && state.sharedDrawPileCardIds.Count > 0)
        {
            int cardId = state.sharedDrawPileCardIds[0];
            state.sharedDrawPileCardIds.RemoveAt(0);
            player.handCardIds.Add(cardId);
            drawn++;
        }
    }

    public static void ApplySupplyChoiceEffect(GameState state, int supplyIndex, int playerId, int choiceIndex)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return;

        switch (supplyIndex)
        {
            case 1:
                ApplySupply1Choice(state, player, choiceIndex);
                break;
            case 2:
                ApplySupply2Choice(state, player, choiceIndex);
                break;
            case 3:
                ApplySupply2Choice(state, player, choiceIndex);
                break;
            case 4:
                ApplySupply4Choice(state, player, choiceIndex);
                break;
        }
    }

    private static void ApplySupply1Choice(GameState state, GamePlayerState player, int choiceIndex)
    {
        switch (choiceIndex)
        {
            case 0:
            {
                if (player.handCardIds.Count > 0)
                {
                    var rng = new System.Random();
                    int idx = rng.Next(player.handCardIds.Count);
                    int discardedId = player.handCardIds[idx];
                    player.handCardIds.RemoveAt(idx);
                    player.discardPileCardIds.Add(discardedId);
                }
                DrawCardsForPlayer(state, player, 2);
                break;
            }
            case 1:
                player.hp += 4;
                break;
            case 2:
                player.pendingSpeedBuff = true;
                break;
        }
    }

    private static void ApplySupply2Choice(GameState state, GamePlayerState player, int choiceIndex)
    {
        switch (choiceIndex)
        {
            case 0:
                DrawCardsForPlayer(state, player, 1);
                break;
            case 1:
                player.hp += 3;
                break;
        }
    }

    private static void ApplySupply4Choice(GameState state, GamePlayerState player, int choiceIndex)
    {
        switch (choiceIndex)
        {
            case 0:
                player.stoneMaskBuff = true;
                break;
            case 1:
                DrawCardsForPlayer(state, player, 2);
                break;
        }
    }

    public static bool CompleteTurnTransition(GameState state, out string error)
    {
        error = null;

        var opponent = state.GetOpponent(state.currentTurnPlayerId);
        if (opponent != null)
            state.currentTurnPlayerId = opponent.playerId;

        state.currentTurnUnresponsive = false;
        state.playerA.physicalDamageBonusThisTurn = 0;
        state.playerB.physicalDamageBonusThisTurn = 0;
        state.playerA.nullifySpecialThisTurn = false;
        state.playerB.nullifySpecialThisTurn = false;
        state.playerA.damageDealtThisTurn = false;
        state.playerB.damageDealtThisTurn = false;
        state.playerA.cardsPlayedThisTurn = 0;
        state.playerB.cardsPlayedThisTurn = 0;
        state.playerA.lastPlayedWasResponded = false;
        state.playerB.lastPlayedWasResponded = false;

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 1)
        {
            var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (currentPlayer != null)
            {
                currentPlayer.hp++;
            }
        }

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        state.turnNumber++;

        if (state.gameStage >= 3 && state.BothHandsEmpty())
        {
            state.phase = GamePhase.Ended;
            BuffSystem.ResolvePoisonDamage(state);
            return true;
        }

        StartTurn(state, state.currentTurnPlayerId);

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return true;
        }

        return true;
    }

    public static void InitializeSupplyPhase(GameState state, int supplyIndex)
    {
        state.supplyIndex = supplyIndex;
        state.supplyPlayerAChoice = -1;
        state.supplyPlayerBChoice = -1;
        state.supplyResolveCompleteFromPlayerA = false;
        state.supplyResolveCompleteFromPlayerB = false;

        ApplySupplyDrawEffect(state, supplyIndex);
    }
}
