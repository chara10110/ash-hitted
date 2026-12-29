using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GamePlayerState
{
    public int playerId;
    public string playerName;
    public int hp;
    public int maxHp;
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
    public int nextTurnPlayCountBonus;
    public int nextTurnPhysicalDamageBonus;
    public int skillCardsPlayedThisGame;
    public List<int> revealedCardIds;
    public bool startlingDanceNextCardUnresponsive;
    public int startlingDanceDamageBonus;
    public int startlingDanceDamageReduction;
    public bool startlingDanceBuffsImmune;
    public int ownTurnsCompleted;
    public int stanceCardId;
    public int stanceTurnsRemaining;
    public int permanentPhysicalDamageBonus;
    public int actionCardsPlayedThisTurn;
    public bool playedOraThisTurn;
    public int spellCardsPlayedThisGame;
    public bool nextSkillPlayGrantsResponse;
    public int stanceDamageReceived;
    public int successfulResponseCount;
    public int totalDamageInstances;
    public string characterId;
    public List<int> selectedCardIds;
    public List<string> activePassiveIds;
    public bool passivePhase1FirstOwnTurn;
    public bool passivePhase3FirstOwnTurn;
    public bool passivePhase1FirstTurnUsed;
    public bool passiveSituationFirstTurn;
    public int doublePhysicalDamageThisPhase = -1;
    public int hpAtLastTurnEnd;
    public int totalDivinationsThisGame;
    public int kezhiCard149DamageMultiplier = 1;
    public bool canPlayLevel3ThisTurn;
    public bool enhanceNoDamageUsedThisTurn;
    public bool stanceGrantsOraThisTurn;
    public bool stanceCopyFirstCardUsedThisTurn;
    public bool lastPlayedWasSpell;

    public GamePlayerState()
    {
        handCardIds = new List<int>();
        discardPileCardIds = new List<int>();
        initialDrawCardIds = new List<int>();
        spentKeywordCardIds = new List<int>();
        buffs = new List<PlayerBuff>();
        cardPlayCounts = new Dictionary<int, int>();
        revealedCardIds = new List<int>();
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
    public int repeatCount;
    public int repeatDamage;
    public int repeatStartHp;
    public List<int> repeatHitDamages = new List<int>();
    public int shieldBlocked;
    public List<int> autoDiscardedCardIds = new List<int>();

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
        repeatCount = 0;
        repeatDamage = 0;
        repeatStartHp = 0;
        repeatHitDamages.Clear();
        shieldBlocked = 0;
        autoDiscardedCardIds.Clear();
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
    SituationDraw,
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
    public bool pendingCardWasRevealed;
    public bool anyPlayerHpEverLow;
    public int lastRevealedCardId;
    public bool pendingRevealChoiceActive;
    public int pendingRevealChoiceCardId;
    public int pendingRevealChoiceByPlayerId;
    public int revealChoiceIndex;
    public bool pendingChoiceCardActive;
    public int pendingChoiceCardPlayerId;
    public int pendingRevealCompareChoice = -1;
    public int pendingReplaceCardId;
    public string startlingDanceNotification;
    public bool startlingDancePendingUnresponsive;
    public int currentSituation;
    public int firstPlayerTurnsCompleted;
    public List<int> situationDrawCardsPlayerA;
    public List<int> situationDrawCardsPlayerB;
    public bool situationDrawSelectedPlayerA;
    public bool situationDrawSelectedPlayerB;
    public bool pendingProjectionSelect;
    public int pendingProjectionPlayerId;
    public bool isProjectionAutoPlay;
    public int pendingProjectionOnSkillTriggerPlayerId;
    public int pendingProjectionDisplayCardId;
    public bool pendingDivination;
    public int pendingDivinationPlayerId;
    public int pendingDivinationX;
    public List<int> pendingDivinationCardIds;
    public bool pendingOpponentHandSelect;
    public int pendingOpponentHandSelectCasterId;
    public List<int> pendingOpponentHandSelectCardIds;
    public bool pendingDeckSelect;
    public int pendingDeckSelectPlayerId;
    public List<int> pendingDeckSelectCardIds;
    public List<int> pendingDeckSelectOriginalIndices;
    public int lastSituationChange = -1;
    public bool foreseeFuturePending;
    public int foreseeFuturePlayerId;
    public int foreseeFutureDiscardType;
    public int stanceDiscardCardId;
    public int stanceDiscardPlayerId;
    public bool effectStepCompleteFromPlayerA;
    public bool effectStepCompleteFromPlayerB;
    public bool bannerCompleteFromPlayerA;
    public bool bannerCompleteFromPlayerB;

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
    public const int MAX_HAND_SIZE = 10;
    public static bool DEBUG_DRAW_PILE = true;
    public static bool DEBUG_HAND_STATE = true;

    public static void LogDrawPile(string op, GameState state, string detail = "")
    {
        if (!DEBUG_DRAW_PILE || state?.sharedDrawPileCardIds == null) return;
        int count = state.sharedDrawPileCardIds.Count;
        string top3 = "";
        for (int i = 0; i < Mathf.Min(3, count); i++)
        {
            if (i > 0) top3 += ",";
            top3 += state.sharedDrawPileCardIds[i].ToString();
        }
        Debug.Log($"[DrawPile] {op} | 剩余:{count} 顶牌:[{top3}] {detail}");
    }

    public static void LogHandState(GameState state, string label)
    {
        if (!DEBUG_HAND_STATE || state == null) return;
        var pa = state.playerA;
        var pb = state.playerB;
        string ha = pa != null && pa.handCardIds != null ? string.Join(",", pa.handCardIds) : "null";
        string hb = pb != null && pb.handCardIds != null ? string.Join(",", pb.handCardIds) : "null";
        string da = pa != null && pa.discardPileCardIds != null ? string.Join(",", pa.discardPileCardIds) : "null";
        string db = pb != null && pb.discardPileCardIds != null ? string.Join(",", pb.discardPileCardIds) : "null";
        Debug.Log($"[Hand] {label} | A手牌[{ha}] A弃牌[{da}] | B手牌[{hb}] B弃牌[{db}]");
    }

    public static int GetAvailableHandSlots(GamePlayerState player)
    {
        if (player == null || player.handCardIds == null) return 0;
        int available = MAX_HAND_SIZE - player.handCardIds.Count;
        return available > 0 ? available : 0;
    }

    public static int DrawCardsToHand(GameState state, GamePlayerState player, int desiredCount)
    {
        if (player == null || player.handCardIds == null) return 0;
        int actualDraw = desiredCount;
        int available = GetAvailableHandSlots(player);
        if (actualDraw > available) actualDraw = available;
        int drawn = 0;
        for (int i = 0; i < actualDraw; i++)
        {
            if (state.sharedDrawPileCardIds.Count == 0) break;
            int cardId = state.sharedDrawPileCardIds[0];
            state.sharedDrawPileCardIds.RemoveAt(0);
            player.handCardIds.Add(cardId);
            drawn++;
        }
        LogDrawPile("DrawCardsToHand", state, $"player={player.playerId} desired={desiredCount} drawn={drawn}");
        if (drawn > 0) LogHandState(state, $"DrawCardsToHand pid={player.playerId} drawn={drawn}");
        if (drawn > 0 && state.currentTurnPlayerId == player.playerId && player.buffs != null)
        {
            foreach (var b in player.buffs)
            {
                if (b.damageOnDraw)
                {
                    var opponent = state.GetOpponent(player.playerId);
                    if (opponent != null)
                    {
                        int cappedDmg = opponent.stanceCardId == 101 && drawn > 2 ? 2 : drawn;
                        opponent.hp -= cappedDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                    }
                    break;
                }
            }
        }
        if (drawn > 0 && player.buffs != null && state.foreseeFuturePending == false)
        {
            bool hasMingXin = false;
            foreach (var b in player.buffs)
            {
                if (b.mingXinBuff)
                {
                    hasMingXin = true;
                    break;
                }
            }
            if (hasMingXin)
            {
                int scryCount = System.Math.Min(3, state.sharedDrawPileCardIds.Count);
                if (scryCount > 0)
                {
                    var scryCards = new System.Collections.Generic.List<int>();
                    for (int i = 0; i < scryCount; i++)
                    {
                        scryCards.Add(state.sharedDrawPileCardIds[0]);
                        state.sharedDrawPileCardIds.RemoveAt(0);
                    }
                    for (int i = scryCards.Count - 1; i >= 0; i--)
                        state.sharedDrawPileCardIds.Insert(0, scryCards[i]);
                    LogDrawPile("明心Buff-窥视", state, $"scryCards={string.Join(",", scryCards)}");
                }
                if (GetAvailableHandSlots(player) > 0 && state.sharedDrawPileCardIds.Count > 0)
                {
                    int extraId = state.sharedDrawPileCardIds[0];
                    state.sharedDrawPileCardIds.RemoveAt(0);
                    player.handCardIds.Add(extraId);
                    drawn++;
                    LogDrawPile("明心Buff-额外抽牌", state, $"extraCard={extraId}");
                }
            }
        }
        return drawn;
    }

    public static void AddCardToHandIfRoom(GameState state, GamePlayerState player, int cardId)
    {
        if (GetAvailableHandSlots(player) <= 0) return;
        player.handCardIds.Add(cardId);
    }

    private static List<int> SearchDeckForMatchingCards(GameState state, GameCard sourceCard, int count)
    {
        if (state == null || state.sharedDrawPileCardIds == null || state.sharedDrawPileCardIds.Count == 0)
            return null;
        if (sourceCard == null) return null;

        string filter = sourceCard.keywordParam;
        var matchingIndices = new List<int>();
        for (int i = 0; i < state.sharedDrawPileCardIds.Count; i++)
        {
            int cid = state.sharedDrawPileCardIds[i];
            var card = CardLibrary.GetCardById(cid);
            if (card == null) continue;
            bool match = card.HasTag(filter);
            if (match)
                matchingIndices.Add(i);
        }

        if (matchingIndices.Count == 0) return null;

        var rng = new System.Random();
        for (int i = matchingIndices.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int temp = matchingIndices[i];
            matchingIndices[i] = matchingIndices[j];
            matchingIndices[j] = temp;
        }

        int take = count < matchingIndices.Count ? count : matchingIndices.Count;
        var result = new List<int>();
        var takenIndices = new List<int>();
        for (int i = 0; i < take; i++)
        {
            int idx = matchingIndices[i];
            takenIndices.Add(idx);
        }
        takenIndices.Sort();
        state.pendingDeckSelectOriginalIndices = new List<int>(takenIndices);
        for (int i = takenIndices.Count - 1; i >= 0; i--)
        {
            int idx = takenIndices[i];
            result.Add(state.sharedDrawPileCardIds[idx]);
            state.sharedDrawPileCardIds.RemoveAt(idx);
        }
        result.Reverse();
        return result;
    }

    public static void ShiftRevealedIndicesAfterRemove(GamePlayerState player, int removedIdx)
    {
        if (player.revealedCardIds == null) return;
        for (int i = player.revealedCardIds.Count - 1; i >= 0; i--)
        {
            int idx = player.revealedCardIds[i];
            if (idx == removedIdx)
                player.revealedCardIds.RemoveAt(i);
            else if (idx > removedIdx)
                player.revealedCardIds[i] = idx - 1;
        }
    }

    public static void InitializeGame(GameState state, int playerAId, string playerAName, int playerBId, string playerBName,
        IronConfig configA = null, IronConfig configB = null)
    {
        var deck = CardLibrary.CreateShuffledDeck();

        var rng = new System.Random();
        int firstPlayer = rng.Next(2) == 0 ? playerAId : playerBId;
        state.firstPlayerId = firstPlayer;
        state.currentTurnPlayerId = firstPlayer;

        state.sharedDrawPileCardIds = new List<int>();
        foreach (var card in deck)
        {
            state.sharedDrawPileCardIds.Add(card.cardId);
        }
        LogDrawPile("InitializeGame-构建牌堆", state);

        state.phase = GamePhase.InitialDraw;
        state.turnNumber = 1;
        state.revealChoiceIndex = -1;

        state.playerA = new GamePlayerState
        {
            playerId = playerAId,
            playerName = playerAName,
            hp = 40,
            maxHp = 50,
            passivePhase1FirstOwnTurn = true,
            passivePhase3FirstOwnTurn = true,
            passiveSituationFirstTurn = true,
        };

        state.playerB = new GamePlayerState
        {
            playerId = playerBId,
            playerName = playerBName,
            hp = 40,
            maxHp = 50,
            passivePhase1FirstOwnTurn = true,
            passivePhase3FirstOwnTurn = true,
            passiveSituationFirstTurn = true,
        };

        ApplyIronConfig(state.playerA, configA);
        ApplyIronConfig(state.playerB, configB);

        ProcessPreGamePassives(state);
    }

    private static void ApplyIronConfig(GamePlayerState player, IronConfig config)
    {
        if (player == null || config == null || string.IsNullOrEmpty(config.characterId)) return;

        player.characterId = config.characterId;

        if (config.selectedCardIds != null && config.selectedCardIds.Count == 3)
        {
            player.selectedCardIds = new List<int>(config.selectedCardIds);
        }

        if (config.selectedPassiveIndices != null)
        {
            player.activePassiveIds = CharacterLibrary.GetActivePassiveIds(
                config.characterId, config.selectedPassiveIndices);
        }
    }

    private static void ProcessPreGamePassives(GameState state)
    {
        ProcessPlayerPreGamePassives(state, state.playerA, state.playerB);
        ProcessPlayerPreGamePassives(state, state.playerB, state.playerA);
    }

    private static void ProcessPlayerPreGamePassives(GameState state, GamePlayerState player, GamePlayerState opponent)
    {
        if (player == null || player.activePassiveIds == null) return;

        foreach (var passiveId in player.activePassiveIds)
        {
            switch (passiveId)
            {
                case CharacterLibrary.PASSIVE_1A:
                    for (int i = 0; i < 5; i++)
                    {
                        state.sharedDrawPileCardIds.Add(1);
                    }
                    LogDrawPile("PASSIVE_1A-护卫+5张冲击", state);
                    break;
            }
        }

        if (player.selectedCardIds != null && player.selectedCardIds.Count > 0)
        {
            foreach (int cardId in player.selectedCardIds)
            {
                state.sharedDrawPileCardIds.Add(cardId);
            }
            LogDrawPile("玩家选牌加入牌堆", state, $"player={player.playerId} cards={string.Join(",", player.selectedCardIds)}");
        }

        foreach (var passiveId in player.activePassiveIds)
        {
            switch (passiveId)
            {
                case CharacterLibrary.PASSIVE_KZ_1A:
                    if (player.selectedCardIds != null && player.selectedCardIds.Count > 0)
                    {
                        var rngKz1a = new System.Random();
                        int randomIdx = rngKz1a.Next(player.selectedCardIds.Count);
                        int randomCardId = player.selectedCardIds[randomIdx];
                        int deckIdx = state.sharedDrawPileCardIds.LastIndexOf(randomCardId);
                        if (deckIdx >= 0)
                        {
                            state.sharedDrawPileCardIds.RemoveAt(deckIdx);
                            player.handCardIds.Add(randomCardId);
                            LogDrawPile("PASSIVE_KZ_1A-移除选牌", state, $"removed={randomCardId}");
                        }
                    }
                    break;

                case CharacterLibrary.PASSIVE_KZ_3A:
                    var level3Candidates = new System.Collections.Generic.List<int>();
                    foreach (int cid in state.sharedDrawPileCardIds)
                    {
                        var c = CardLibrary.GetCardById(cid);
                        if (c != null && c.level == 3)
                            level3Candidates.Add(cid);
                    }
                    if (level3Candidates.Count > 0)
                    {
                        var rngKz3a = new System.Random();
                        int pick = level3Candidates[rngKz3a.Next(level3Candidates.Count)];
                        int pickIdx = state.sharedDrawPileCardIds.IndexOf(pick);
                        if (pickIdx >= 0)
                        {
                            state.sharedDrawPileCardIds.RemoveAt(pickIdx);
                            player.handCardIds.Add(pick);
                            LogDrawPile("PASSIVE_KZ_3A-移除3级卡", state, $"removed={pick}");
                        }
                    }
                    break;
            }
        }

        var rng = new System.Random();
        for (int i = state.sharedDrawPileCardIds.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int temp = state.sharedDrawPileCardIds[i];
            state.sharedDrawPileCardIds[i] = state.sharedDrawPileCardIds[j];
            state.sharedDrawPileCardIds[j] = temp;
        }
        LogDrawPile("ProcessPlayerPreGamePassives-最终洗牌", state);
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
        LogDrawPile("DrawInitialCards", state, $"player={playerId} drawn={player.initialDrawCardIds.Count}");

        if (player.activePassiveIds != null
            && player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_3A))
        {
            player.initialDrawCardIds.Add(143);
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
        LogHandState(state, $"SelectInitialHand pid={playerId}");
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

        player.playCount = 1 + player.nextTurnPlayCountBonus;
        player.nextTurnPlayCountBonus = 0;
        player.physicalDamageBonusThisTurn += player.nextTurnPhysicalDamageBonus;
        player.nextTurnPhysicalDamageBonus = 0;
        player.physicalDamageBonusThisTurn += player.startlingDanceDamageBonus;
        player.startlingDanceDamageBonus = 0;
        player.physicalDamageBonusThisTurn -= player.startlingDanceDamageReduction;
        player.startlingDanceDamageReduction = 0;
        player.startlingDanceBuffsImmune = false;
        state.phase = GamePhase.Playing;
        player.cardsPlayedThisTurn = 0;
        player.actionCardsPlayedThisTurn = 0;
        player.playedOraThisTurn = false;
        player.lastPlayedWasResponded = false;
        player.enhanceNoDamageUsedThisTurn = false;
        player.stanceGrantsOraThisTurn = false;
        player.stanceCopyFirstCardUsedThisTurn = false;
        player.lastPlayedWasSpell = false;

        ProcessTurnStartPassives(state, player);

        if (player.stanceCardId == 98)
        {
            player.hp -= player.ownTurnsCompleted;
            DrawCardsToHand(state, player, 2);
            player.playCount += 2;
        }

        if (player.stanceCardId == 146)
        {
            BuffSystem.AddPoisonToPlayer(player, 2);
            player.playCount++;
        }

        if (player.stanceCardId == 142)
        {
            AddCardToHandIfRoom(state, player, 71);
        }

        if (player.stanceCardId == 157)
        {
            AddCardToHandIfRoom(state, player, 60);
            player.playCount++;
        }

        if (state.fieldCardId == 156)
        {
            AddCardToHandIfRoom(state, player, 60);
        }

        if (state.fieldCardId == 120)
        {
            player.hp -= player.hp / 2;
            if (player.stanceCardId != 118 && player.hp < 0) player.hp = 0;
        }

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
                        AddCardToHandIfRoom(state, player, topCardId);
                    else
                        player.discardPileCardIds.Add(topCardId);
                    LogDrawPile("SpeedBuff-速度Buff抽牌", state, $"card={topCardId} toHand={topCard?.cardType == CardType.Spell}");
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

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.calcifyStartTurn)
                {
                    BuffSystem.AddPoisonToPlayer(player, 1);
                    HealPlayer(player, 2);
                    break;
                }
            }
            foreach (var buff in player.buffs)
            {
                if (buff.netherLampBuff)
                {
                    HealPlayer(player, 3);
                    AddCardToHandIfRoom(state, player, 60);
                    break;
                }
            }
        }

        var opponentForReveal = state.GetOpponent(playerId);
        if (player.buffs != null && opponentForReveal != null && opponentForReveal.handCardIds != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.omniscientBuff)
                {
                    if (opponentForReveal.revealedCardIds == null)
                        opponentForReveal.revealedCardIds = new List<int>();
                    for (int i = 0; i < opponentForReveal.handCardIds.Count; i++)
                    {
                        if (!opponentForReveal.revealedCardIds.Contains(i))
                            opponentForReveal.revealedCardIds.Add(i);
                    }
                    break;
                }
            }
        }

        if (player.activePassiveIds != null
            && player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_3B)
            && state.currentSituation == 2)
        {
            int kz3bCount = System.Math.Min(3, state.sharedDrawPileCardIds.Count);
            if (kz3bCount > 0)
            {
                state.pendingDivinationCardIds = new List<int>();
                for (int i = 0; i < kz3bCount; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, kz3bCount);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = player.playerId;
                state.pendingDivinationX = kz3bCount;
                LogDrawPile("PASSIVE_KZ_3B-占卜被动", state, $"count={kz3bCount}");
            }
        }

        DrawCardsToHand(state, player, 1);

        LogHandState(state, $"StartTurn pid={playerId}");
    }

    private static void ProcessTurnStartPassives(GameState state, GamePlayerState player)
    {
        if (player == null) return;

        if (player.buffs != null)
        {
            for (int i = player.buffs.Count - 1; i >= 0; i--)
            {
                var buff = player.buffs[i];
                if (buff.shatteredBuff)
                {
                    buff.shatteredTurns--;
                    if (buff.shatteredTurns <= 0)
                        player.buffs.RemoveAt(i);
                    break;
                }
            }
        }

        if (state.fieldCardId == 130)
        {
            BuffSystem.AddShieldToPlayer(player, 1);
        }

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.wantedBuff)
                {
                    var opponent = state.GetOpponent(player.playerId);
                    if (opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
                    {
                        var rng = new System.Random();
                        int idx = rng.Next(opponent.handCardIds.Count);
                        if (!opponent.revealedCardIds.Contains(idx))
                            opponent.revealedCardIds.Add(idx);
                        int revealedCount = opponent.revealedCardIds.Count;
                        opponent.hp -= revealedCount;
                        if (opponent.hp < 0) opponent.hp = 0;
                    }
                    break;
                }
            }
        }

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.riotSuppressionBuff)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        if (player.handCardIds != null && player.handCardIds.Count < MAX_HAND_SIZE)
                            player.handCardIds.Add(1);
                    }
                    break;
                }
            }
        }

        if (player.activePassiveIds != null)
        {
            foreach (var passiveId in player.activePassiveIds)
            {
                switch (passiveId)
                {
                    case CharacterLibrary.PASSIVE_1B:
                        if (player.passiveSituationFirstTurn)
                        {
                            player.passiveSituationFirstTurn = false;
                            AddCardToHandIfRoom(state, player, 1);
                        }
                        break;

                    case CharacterLibrary.PASSIVE_2A:
                        if (state.currentSituation == 1)
                            player.playCount++;
                        break;

                    case CharacterLibrary.PASSIVE_2B:
                        if (state.currentSituation == 2 && player.passivePhase3FirstOwnTurn)
                        {
                            BuffSystem.AddShieldToPlayer(player, 5);
                            player.passivePhase3FirstOwnTurn = false;
                        }
                        break;

                    case CharacterLibrary.PASSIVE_2C:
                        HealPlayer(player, 1);
                        break;

                    case CharacterLibrary.PASSIVE_3A:
                        if (state.currentSituation == 0 && player.passivePhase1FirstOwnTurn && !player.passivePhase1FirstTurnUsed)
                        {
                            if (player.selectedCardIds != null && player.selectedCardIds.Count > 0)
                            {
                                for (int i = state.sharedDrawPileCardIds.Count - 1; i >= 0; i--)
                                {
                                    if (player.selectedCardIds.Contains(state.sharedDrawPileCardIds[i]))
                                    {
                                        player.passivePhase1FirstOwnTurn = false;
                                        player.passivePhase1FirstTurnUsed = true;
                                        int cardId = state.sharedDrawPileCardIds[i];
                                        state.sharedDrawPileCardIds.RemoveAt(i);
                                        AddCardToHandIfRoom(state, player, cardId);
                                        LogDrawPile("PASSIVE_3A-搜索选牌", state, $"found={cardId}");
                                        break;
                                    }
                                }
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_1A:
                        if (player.passiveSituationFirstTurn)
                        {
                            player.passiveSituationFirstTurn = false;
                            AddCardToHandIfRoom(state, player, 71);
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_1C:
                        if (player.passiveSituationFirstTurn)
                        {
                            var revealCards = new List<int>();
                            foreach (int cid in state.sharedDrawPileCardIds)
                            {
                                var c = CardLibrary.GetCardById(cid);
                                if (c != null && c.effects != null)
                                {
                                    foreach (var e in c.effects)
                                    {
                                        if (e.key != null && e.key.Contains("reveal"))
                                        {
                                            revealCards.Add(cid);
                                            break;
                                        }
                                    }
                                }
                            }
                            if (revealCards.Count > 0)
                            {
                                var rng = new System.Random();
                                int picked = revealCards[rng.Next(revealCards.Count)];
                                state.sharedDrawPileCardIds.Remove(picked);
                                AddCardToHandIfRoom(state, player, picked);
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_2C:
                        {
                            var opp = state.GetOpponent(player.playerId);
                            if (opp != null && opp.handCardIds != null && opp.handCardIds.Count > 0)
                            {
                                var rng = new System.Random();
                                int ri = rng.Next(opp.handCardIds.Count);
                                if (!opp.revealedCardIds.Contains(ri))
                                {
                                    opp.revealedCardIds.Add(ri);
                                }
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_3C:
                        {
                            var opp = state.GetOpponent(player.playerId);
                            if (state.currentSituation == 3 && opp != null && opp.handCardIds != null)
                            {
                                for (int i = 0; i < opp.handCardIds.Count; i++)
                                {
                                    if (!opp.revealedCardIds.Contains(i))
                                    {
                                        opp.revealedCardIds.Add(i);
                                    }
                                }
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_KZ_2A:
                        if (player.selectedCardIds != null && player.selectedCardIds.Count > 0 && state.sharedDrawPileCardIds != null)
                        {
                            var foundIds = new List<int>();
                            for (int si = 0; si < player.selectedCardIds.Count; si++)
                            {
                                int targetId = player.selectedCardIds[si];
                                if (state.sharedDrawPileCardIds.Contains(targetId))
                                    foundIds.Add(targetId);
                            }
                            if (foundIds.Count > 0)
                            {
                                var rng = new System.Random();
                                int chosen = foundIds[rng.Next(foundIds.Count)];
                                int idx = state.sharedDrawPileCardIds.IndexOf(chosen);
                                state.sharedDrawPileCardIds.RemoveAt(idx);
                                state.sharedDrawPileCardIds.Insert(0, chosen);
                                LogDrawPile("PASSIVE_KZ_2A-移到牌堆顶", state, $"target={chosen}");
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_KZ_3B:
                        break;
                }
            }
        }
    }

    private static void ApplyPassiveDamageModifiers(GameState state, GamePlayerState attacker, GamePlayerState defender, GameStats stats)
    {
        if (stats.physicalDamage > 0)
        {
            if (attacker != null && attacker.activePassiveIds != null
                && state.currentSituation == 2
                && attacker.activePassiveIds.Contains(CharacterLibrary.PASSIVE_3C))
            {
                stats.AddPhysicalDamage(1);
            }

            if (defender != null && defender.activePassiveIds != null
                && state.currentSituation == 0
                && defender.activePassiveIds.Contains(CharacterLibrary.PASSIVE_1C))
            {
                stats.AddPhysicalDamage(-1);
                if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
            }

            if (defender != null && defender.activePassiveIds != null
                && defender.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_2C))
            {
                stats.AddPhysicalDamage(-2);
                if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
            }

            if (defender != null && defender.buffs != null)
            {
                int shatteredReduction = 0;
                foreach (var buff in defender.buffs)
                {
                    if (buff.shatteredBuff && buff.shatteredTurns > 0)
                        shatteredReduction += 2;
                }
                if (shatteredReduction > 0)
                {
                    stats.AddPhysicalDamage(-shatteredReduction);
                    if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
                }
            }
        }

        if (attacker != null && stats.physicalDamage > 0 && attacker.doublePhysicalDamageThisPhase == state.currentSituation)
        {
            stats.SetPhysicalDamage(stats.physicalDamage * 2);
        }

        if (stats.magicDamage > 0 && attacker != null && attacker.activePassiveIds != null
            && state.currentSituation == 1)
        {
        }
    }

    public static bool CanPlayCard(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return false;
        if (player.playCount <= 0 && !HasInstantCard(state, player)) return false;
        if (player.handCardIds == null || player.handCardIds.Count == 0) return false;
        return state.currentTurnPlayerId == playerId
            && state.phase == GamePhase.Playing
            && HasAnyPlayableCard(state, player);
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

        if (!IsCardLevelPlayable(state, playCard))
        {
            error = "卡牌等级不足，当前局势无法打出";
            return false;
        }

        bool isCancelPlay = player.playCount <= 0;
        if (isCancelPlay)
        {
            var effectiveKw = GetEffectiveKeywords(playCard, player);
            if (!effectiveKw.HasFlag(CardKeyword.Cancel) && !effectiveKw.HasFlag(CardKeyword.Instant))
            {
                error = "无法出牌";
                return false;
            }
            if (playCard.keyword.HasFlag(CardKeyword.Cancel))
            {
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

        if (playCard.mustPlayLast && player.playCount > 0)
        {
            foreach (int cid in player.handCardIds)
            {
                if (cid == cardId) continue;
                var c = CardLibrary.GetCardById(cid);
                if (c != null && IsCardLevelPlayable(state, c) && !IsCardDisabledByField(state, c))
                {
                    if (c.keyword.HasFlag(CardKeyword.Cancel))
                    {
                        if (player.playCount <= 0 && CancelSystem.EvaluateCancelCondition(state, player, c))
                            continue;
                    }
                    if (GetEffectiveKeywords(c, player).HasFlag(CardKeyword.Instant) && player.playCount <= 0)
                    {
                        continue;
                    }
                    error = playCard.cardName + "只能作为最后一张打出";
                    return false;
                }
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

        return true;
    }

    public static bool HasInstantCard(GameState state, GamePlayerState player)
    {
        if (player.handCardIds == null) return false;
        foreach (int cid in player.handCardIds)
        {
            var c = CardLibrary.GetCardById(cid);
            if (c != null && GetEffectiveKeywords(c, player).HasFlag(CardKeyword.Instant) && IsCardLevelPlayable(state, c))
                return true;
        }
        return false;
    }

    public static bool HasAnyPlayableCard(GameState state, GamePlayerState player)
    {
        if (player.handCardIds == null || player.handCardIds.Count == 0) return false;

        bool hasMustPlayFirst = false;
        int mustPlayFirstCardId = 0;
        foreach (int cid in player.handCardIds)
        {
            var c = CardLibrary.GetCardById(cid);
            if (c != null && c.mustPlayFirst)
            {
                hasMustPlayFirst = true;
                mustPlayFirstCardId = cid;
                break;
            }
        }

        foreach (int cid in player.handCardIds)
        {
            var card = CardLibrary.GetCardById(cid);
            if (card == null) continue;
            if (!IsCardLevelPlayable(state, card)) continue;
            if (hasMustPlayFirst && cid != mustPlayFirstCardId) continue;
            return true;
        }

        return false;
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
        var pendingEffectiveKw = GetEffectiveKeywords(card, player);
        state.pendingCardIsCancelPlay = pendingEffectiveKw.HasFlag(CardKeyword.Cancel) && CancelSystem.EvaluateCancelCondition(state, player, card);
        state.pendingCardWasRevealed = player.revealedCardIds != null && player.revealedCardIds.Contains(handIndex);
        state.phase = GamePhase.WaitingConfirm;
        state.GetOpponent(playerId).confirmedCurrentPlay = false;
        player.confirmedCurrentPlay = true;

        player.handCardIds.RemoveAt(handIndex);
        ShiftRevealedIndicesAfterRemove(player, handIndex);

        LogHandState(state, $"RequestPlayCard pid={playerId} idx={handIndex} cardId={cardId}");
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

        if (state.fieldCardId == 124)
        {
            var rng124 = new System.Random();
            if (rng124.Next(2) == 0)
            {
                var temp = attacker;
                attacker = opponent;
                opponent = temp;
            }
        }

        if (card.cardId == 68 && attacker != null && attacker.handCardIds != null)
        {
            for (int i = attacker.handCardIds.Count - 1; i >= 0; i--)
            {
                int cid = attacker.handCardIds[i];
                var spellCheck = CardLibrary.GetCardById(cid);
                if (spellCheck != null && spellCheck.cardType == CardType.Spell)
                {
                    stats.autoDiscardedCardIds.Add(cid);
                    attacker.discardPileCardIds.Add(cid);
                    attacker.handCardIds.RemoveAt(i);
                    ShiftRevealedIndicesAfterRemove(attacker, i);
                }
            }
        }

        if (!nullified)
        {
            effectiveKeyword = GetEffectiveKeywords(card, attacker);

            if (card.keyword.HasFlag(CardKeyword.Enhance))
            {
                IncrementCardPlayCount(attacker, card.cardId);
            }

            if (card.keyword.HasFlag(CardKeyword.Choice))
            {
                if (card.cardId == 127 && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
                {
                    AddCardToHandIfRoom(state, attacker, 128);
                    AddCardToHandIfRoom(state, attacker, 129);
                    goto skipChoice;
                }

                if (state.preResolvedChoiceIndex >= 0)
                {
                    int ci = state.preResolvedChoiceIndex;
                    state.preResolvedChoiceIndex = -1;
                    if (card.cardId == 61)
                        state.pendingRevealCompareChoice = ci;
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
                                    case "add_card_to_hand":
                                        if (attacker != null) attacker.handCardIds.Add(e.value);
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
                                                if (state.fieldCardId == 117 && attacker.handCardIds != null && attacker.handCardIds.Count > 0)
                                                {
                                                    if (attacker.hp < 1) attacker.hp = 1;
                                                }
                                                else if (attacker.stanceCardId != 118 && attacker.hp < 0)
                                                {
                                                    attacker.hp = 0;
                                                }
                                            }
                                            if (attacker.buffs != null)
                                            {
                                                foreach (var b in attacker.buffs)
                                                {
                                                    if (b.selfDamageDrawOne || b.obsessionBuff)
                                                    {
                                                        DrawCardsToHand(state, attacker, 1);
                                                        if (b.obsessionBuff)
                                                            attacker.playCount++;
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

                    if (!nullified && card.cardId == 61 && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
                    {
                        if (state.revealChoiceIndex < 0)
                        {
                            state.pendingRevealChoiceActive = true;
                            state.pendingRevealChoiceCardId = card.cardId;
                            state.pendingRevealChoiceByPlayerId = state.pendingPlayedByPlayerId;
                        }
                        return new GameStats();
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

                if (!nullified && card.cardId == 61 && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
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
                        {
                            state.lastRevealedCardId = opponent.handCardIds[idx];
                            if (!opponent.revealedCardIds.Contains(idx))
                                opponent.revealedCardIds.Add(idx);
                        }
                    }
                }
            }

        skipChoice:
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

            if (!nullified && card.HasEffect("foresee_future"))
            {
                if (attacker != null)
                {
                    if (attacker.handCardIds != null && attacker.handCardIds.Count > 0)
                    {
                        HandleForeseeFutureDiscard(state, attacker, card);
                    }
                    else
                    {
                        HandleForeseeFutureDirectDivination(state, attacker);
                    }
                }
                return stats;
            }

        if (!nullified && card.HasEffect("projection_magic"))
            {
                if (attacker != null && attacker.discardPileCardIds != null)
                {
                    bool hasValidTarget = false;
                    foreach (int cid in attacker.discardPileCardIds)
                    {
                        if (cid == state.pendingCardId) continue;
                        var dc = CardLibrary.GetCardById(cid);
                        if (dc != null && dc.cardType != CardType.Special && !dc.HasEffect("projection_magic") && IsCardLevelPlayable(state, dc) && cid != 139 && cid != 143)
                        {
                            hasValidTarget = true;
                            break;
                        }
                    }
                    if (hasValidTarget)
                    {
                        HandleProjectionMagic(state, attacker);
                        return stats;
                    }
                }
                if (attacker != null && attacker.discardPileCardIds != null)
                    attacker.discardPileCardIds.Add(state.pendingCardId);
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
                    {
                        state.lastRevealedCardId = opponent.handCardIds[idx];
                        if (!opponent.revealedCardIds.Contains(idx))
                            opponent.revealedCardIds.Add(idx);
                    }
                }
            }

            if (!nullified && card.cardId == 59 && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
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
                        state.pendingReplaceCardId = opponent.handCardIds[idx];
                }
            }

            if (!nullified && card.cardId == 62 && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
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
                    {
                        state.lastRevealedCardId = opponent.handCardIds[idx];
                        if (!opponent.revealedCardIds.Contains(idx))
                            opponent.revealedCardIds.Add(idx);
                    }
                }
            }

            if (!nullified && attacker != null && attacker.nextSkillPlayGrantsResponse && card != null && card.cardType == CardType.Skill && card.cardId != 112)
            {
                attacker.nextSkillPlayGrantsResponse = false;
                for (int i = 0; i < state.sharedDrawPileCardIds.Count; i++)
                {
                    int cid = state.sharedDrawPileCardIds[i];
                    var c = CardLibrary.GetCardById(cid);
                    if (c != null && c.level == 1 && c.keyword.HasFlag(CardKeyword.Response))
                    {
                        state.sharedDrawPileCardIds.RemoveAt(i);
                        AddCardToHandIfRoom(state, attacker, cid);
                        LogDrawPile("SkillPlayGrantsResponse-搜寻Response卡", state, $"found={cid}");
                        break;
                    }
                }
            }

            if (!card.responseOnly)
            {
                if (card.cardId == 2 && attacker != null && attacker.buffs != null)
                {
                    foreach (var b in attacker.buffs)
                    {
                        if (b.buffName == "汇流")
                        {
                            b.arcaneMissileStreak++;
                            break;
                        }
                    }
                }
                CalculateCardEffects(state, card, attacker, opponent, stats);
            }
        }

        int capturedRevealedCardId = state.lastRevealedCardId;

        if (!nullified && card.cardId == 149 && attacker != null && attacker.kezhiCard149DamageMultiplier > 1)
        {
            stats.SetMagicDamage(stats.magicDamage * attacker.kezhiCard149DamageMultiplier);
        }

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

    private static void HandleForeseeFutureDiscard(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (attacker == null) return;
        attacker.discardPileCardIds.Add(state.pendingCardId);
        state.phase = GamePhase.DiscardSelect;
        state.pendingDiscardCardId = state.pendingCardId;
        state.pendingDiscardByPlayerId = state.pendingPlayedByPlayerId;
    }

    private static void HandleForeseeFutureDirectDivination(GameState state, GamePlayerState attacker)
    {
        if (attacker == null) return;
        attacker.discardPileCardIds.Add(state.pendingCardId);
        attacker.playCount--;
        state.foreseeFutureDiscardType = -1;
        state.foreseeFuturePlayerId = state.pendingPlayedByPlayerId;

        int scryCount = System.Math.Min(5, state.sharedDrawPileCardIds.Count);
        if (scryCount > 0)
        {
            state.pendingDivinationCardIds = new System.Collections.Generic.List<int>();
            for (int i = 0; i < scryCount; i++)
                state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
            state.sharedDrawPileCardIds.RemoveRange(0, scryCount);
            state.pendingDivination = true;
            state.pendingDivinationPlayerId = state.pendingPlayedByPlayerId;
            state.pendingDivinationX = scryCount;
            state.foreseeFuturePending = true;
            GameLogic.LogDrawPile("ForeseeFuture-预见未来(no discard)", state, $"scryCount={scryCount}");
        }
        else
        {
            DrawCardsToHand(state, attacker, 1);
        }
    }

    private static void HandleProjectionMagic(GameState state, GamePlayerState attacker)
    {
        if (attacker != null && attacker.discardPileCardIds != null)
            attacker.discardPileCardIds.Add(state.pendingCardId);
        state.pendingProjectionSelect = true;
        state.pendingProjectionPlayerId = state.pendingPlayedByPlayerId;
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
                AddCardToHandIfRoom(state, attacker, 1);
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
                    stats.AddMagicDamage(discardCount / 4);
                }
                if (effect.key == "execute_threshold")
                {
                    if (opponent != null && opponent.hp <= 10)
                        stats.AddTrueDamage(effect.value);
                }
                if (effect.key == "opponent_hp_fraction_damage")
                {
                    if (opponent != null)
                        stats.AddPhysicalDamage(opponent.hp / effect.value);
                }
                if (effect.key == "heal_lost_hp_fraction")
                {
                    if (attacker != null)
                        stats.AddHeal((attacker.maxHp - attacker.hp) / effect.value);
                }
                if (effect.key == "kezhi_place_on_deck_top")
                {
                    stats.AddMagicDamage(effect.value);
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

        if (attacker != null && attacker.permanentPhysicalDamageBonus > 0 && stats.physicalDamage > 0)
        {
            stats.AddPhysicalDamage(attacker.permanentPhysicalDamageBonus);
        }

        if (card.cardId == 2 && attacker != null && attacker.buffs != null)
        {
            foreach (var b in attacker.buffs)
                if (b.arcaneMissileStreak > 0)
                    stats.AddMagicDamage(b.arcaneMissileStreak * 2);
        }

        if (attacker != null && attacker.stanceCardId == 104 && GetEffectiveKeywords(card, attacker).HasFlag(CardKeyword.Instant))
        {
            stats.SetPhysicalDamage(stats.physicalDamage * 2);
            stats.SetMagicDamage(stats.magicDamage * 2);
        }

        if (attacker != null && attacker.stanceCardId == 39)
        {
            if (stats.magicDamage > 0)
                stats.AddMagicDamage(3);
            if (stats.physicalDamage > 0)
            {
                stats.AddPhysicalDamage(-1);
                if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
            }
        }

        if (GetEffectiveKeywords(card, attacker).HasFlag(CardKeyword.Instant) && attacker != null && attacker.buffs != null)
        {
            int totalInstantBonus = 0;
            foreach (var b in attacker.buffs)
                totalInstantBonus += b.instantDamageBonus;
            if (totalInstantBonus > 0 && stats.physicalDamage + stats.magicDamage > 0)
            {
                if (stats.physicalDamage > 0) stats.AddPhysicalDamage(totalInstantBonus);
                else if (stats.magicDamage > 0) stats.AddMagicDamage(totalInstantBonus);
            }
        }

        if (card.keyword.HasFlag(CardKeyword.Enhance) && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            int multiplier = EnhanceSystem.GetEnhanceMultiplier(state, attacker, card);
            EnhanceSystem.ApplyEnhanceEffects(stats, card, multiplier);
        }

        if (attacker != null && attacker.stanceCardId == 118 && (stats.physicalDamage > 0 || stats.magicDamage > 0 || stats.trueDamage > 0))
        {
            int mod = -attacker.hp;
            if (stats.physicalDamage > 0) stats.AddPhysicalDamage(mod);
            if (stats.magicDamage > 0) stats.AddMagicDamage(mod);
            if (stats.trueDamage > 0) stats.AddTrueDamage(mod);
        }

        if (attacker != null && attacker.buffs != null)
        {
            foreach (var b in attacker.buffs)
            {
                if (b.zhuangTang)
                {
                    int responseCount = 0;
                    if (attacker.discardPileCardIds != null)
                    {
                        foreach (int cid in attacker.discardPileCardIds)
                        {
                            var dc = CardLibrary.GetCardById(cid);
                            if (dc != null && dc.keyword.HasFlag(CardKeyword.Response))
                                responseCount++;
                        }
                    }
                    if (responseCount > 0)
                    {
                        if (stats.physicalDamage > 0) stats.AddPhysicalDamage(responseCount);
                        if (stats.magicDamage > 0) stats.AddMagicDamage(responseCount);
                        if (stats.trueDamage > 0) stats.AddTrueDamage(responseCount);
                    }
                    break;
                }
            }
        }

        if (card.cardId == 122 && attacker != null)
        {
            int respCount = attacker.successfulResponseCount * 3;
            stats.SetPhysicalDamage(respCount);
            stats.SetMagicDamage(0);
            stats.SetTrueDamage(0);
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

        bool convertedToTrueDamage = false;
        if (attacker != null && attacker.buffs != null && (stats.physicalDamage > 0 || stats.magicDamage > 0))
        {
            foreach (var b in attacker.buffs)
            {
                if (b.convertToTrueDamage || b.fireGod)
                {
                    if (b.fireGod)
                        convertedToTrueDamage = true;
                    int trueDmg = stats.physicalDamage + stats.magicDamage;
                    if (b.convertToTrueDamage)
                        trueDmg += b.bonusDamage;
                    stats.AddTrueDamage(trueDmg);
                    stats.SetPhysicalDamage(0);
                    stats.SetMagicDamage(0);
                    break;
                }
            }
        }

        BuffSystem.ApplyBuffEffects(stats, attacker, opponent);

        BuffSystem.ApplyAndConsumeChargeEnergy(stats, attacker);

        ApplyPassiveDamageModifiers(state, attacker, opponent, stats);

        if (convertedToTrueDamage)
        {
            bool oppHasShield = false;
            if (opponent != null && opponent.buffs != null)
                foreach (var ob in opponent.buffs)
                    if (ob.shieldStacks > 0) { oppHasShield = true; break; }
            if (oppHasShield)
                stats.AddTrueDamage(1);
        }

        if (stats.hpLoss > 0 && opponent != null && opponent.buffs != null)
        {
            foreach (var b in opponent.buffs)
                if (b.hpLossImmune) { stats.SetHpLoss(0); break; }
        }

        BuffSystem.ApplyShieldBlock(stats, opponent);

        if (opponent != null && opponent.stanceCardId == 101)
        {
            int total = stats.TotalOffensiveValue();
            if (total > 2)
            {
                stats.SetPhysicalDamage(0);
                stats.SetMagicDamage(0);
                stats.SetTrueDamage(2);
                stats.SetHpLoss(0);
            }
        }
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

            LogHandState(state, $"ExecuteCardResolution pid={attacker.playerId} cardId={cardId}");

            if (!isNullified && cardId == 150 && state != null && state.sharedDrawPileCardIds != null)
            {
                attacker.discardPileCardIds.Remove(cardId);
                state.sharedDrawPileCardIds.Insert(0, cardId);
                LogDrawPile("卡牌150-避凶放回牌堆顶", state);
            }

            if (!isNullified && cardId == 149 && attacker != null)
            {
                attacker.kezhiCard149DamageMultiplier *= 2;
                attacker.discardPileCardIds.Remove(cardId);
                var rng149 = new System.Random();
                int insertIdx149 = rng149.Next(state.sharedDrawPileCardIds.Count + 1);
                state.sharedDrawPileCardIds.Insert(insertIdx149, cardId);
                LogDrawPile("卡牌149-随机插入牌堆", state, $"insertIdx={insertIdx149}");
            }

            if (state != null && state.isProjectionAutoPlay)
            {
            }
            else if (card != null && card.cardType == CardType.Spell && attacker.stanceCardId == 86)
            {
            }
            else if (attacker.stanceCardId == 118 && state != null && state.currentTurnPlayerId == attacker.playerId
                && !isNullified && !effectiveKeyword.HasFlag(CardKeyword.Return))
            {
            }
            else if (card != null && card.cardId == 1 && attacker.buffs != null)
            {
                bool hasRiotSuppression = false;
                foreach (var b in attacker.buffs)
                    if (b.riotSuppressionBuff) { hasRiotSuppression = true; break; }
                if (!hasRiotSuppression)
                    attacker.playCount--;
            }
            else if (effectiveKeyword.HasFlag(CardKeyword.Instant))
            {
            }
            else
            {
                attacker.playCount--;
            }

            if (state != null && state.pendingCardIsCancelPlay)
            {
                attacker.playCount++;
                state.pendingCardIsCancelPlay = false;
            }

            if (attacker.stanceCardId == 133 && card != null && card.cardType == CardType.Action && !attacker.stanceGrantsOraThisTurn)
            {
                attacker.stanceGrantsOraThisTurn = true;
                AddCardToHandIfRoom(state, attacker, 1);
            }

            if (attacker.stanceCardId == 140 && card != null && !attacker.stanceCopyFirstCardUsedThisTurn && !isNullified)
            {
                attacker.stanceCopyFirstCardUsedThisTurn = true;
                AddCardToHandIfRoom(state, attacker, cardId);
            }

            if (!isNullified)
            {
                attacker.cardsPlayedThisTurn++;
                attacker.lastPlayedWasSpell = card != null && card.cardType == CardType.Spell;
                if (card != null && card.cardType == CardType.Skill)
                    attacker.skillCardsPlayedThisGame++;
                if (card != null && card.cardType == CardType.Action)
                    attacker.actionCardsPlayedThisTurn++;
                if (card != null && card.cardType == CardType.Spell)
                    attacker.spellCardsPlayedThisGame++;
                if (card != null && card.cardId == 1)
                    attacker.playedOraThisTurn = true;
                if (effectiveKeyword.HasFlag(CardKeyword.Instant))
                {
                    ProcessInstantKeyword(state, attacker, opponent);
                }

                if (attacker.stanceCardId == 116 && card != null)
                {
                    for (int i = 0; i < state.sharedDrawPileCardIds.Count; i++)
                    {
                        int cid = state.sharedDrawPileCardIds[i];
                        var c = CardLibrary.GetCardById(cid);
                        if (c != null && c.cardType == card.cardType && c.level == card.level)
                        {
                            state.sharedDrawPileCardIds.RemoveAt(i);
                            AddCardToHandIfRoom(state, attacker, cid);
                            break;
                        }
                    }
                }

                if (card != null && card.effects != null)
                {
                    foreach (var effect in card.effects)
                    {
                        if (effect.key == "draw" && effect.value > 0)
                        {
                            DrawCardsToHand(state, attacker, effect.value);
                        }
                        else if (effect.key == "draw_to_hand_limit" && effect.value > 0)
                        {
                            int toDraw = GetAvailableHandSlots(attacker);
                            if (toDraw > 0)
                                DrawCardsToHand(state, attacker, toDraw);
                        }
                        else if (effect.key == "add_basic_spells_to_hand" && effect.value > 0)
                        {
                            AddCardToHandIfRoom(state, attacker, 2);
                            AddCardToHandIfRoom(state, attacker, 47);
                            AddCardToHandIfRoom(state, attacker, 40);
                        }
                        else if (effect.key == "add_card_to_hand" && effect.value > 0)
                        {
                            AddCardToHandIfRoom(state, attacker, effect.value);
                        }
                        else if (effect.key == "discard_all_draw_equal" && attacker != null && attacker.handCardIds != null)
                        {
                            int discardCount = attacker.handCardIds.Count;
                            if (discardCount > 0)
                            {
                                stats.autoDiscardedCardIds = new List<int>(attacker.handCardIds);
                                for (int di = attacker.handCardIds.Count - 1; di >= 0; di--)
                                    attacker.discardPileCardIds.Add(attacker.handCardIds[di]);
                                attacker.handCardIds.Clear();
                            }
                            if (discardCount > 0)
                                DrawCardsToHand(state, attacker, discardCount);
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
                                    AddCardToHandIfRoom(state, attacker, id);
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
                            LogDrawPile("reveal_and_filter", state, $"take={takeCount} kept=[{string.Join(",", taken)}]");
                        }
                    }
                }

                if (card != null && card.effects != null)
                {
                    foreach (var effect in card.effects)
                    {
                        if (effect.key == "rising_sun")
                        {
                            int turnCount = attacker != null ? attacker.ownTurnsCompleted : 0;

                            if (attacker != null)
                            {
                                attacker.hp -= turnCount;
                                if (attacker.hp < 0) attacker.hp = 0;
                                attacker.playCount += turnCount;
                            }

                            DrawCardsToHand(state, attacker, 3);
                        }
                        else if (effect.key == "random_discard_skills" && effect.value > 0 && attacker != null)
                        {
                            var skillCardEntries = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<int, int>>();
                            for (int i = 0; i < state.sharedDrawPileCardIds.Count; i++)
                            {
                                int cid = state.sharedDrawPileCardIds[i];
                                var c = CardLibrary.GetCardById(cid);
                                if (c != null && c.cardType == CardType.Skill && c.level == 1)
                                    skillCardEntries.Add(new System.Collections.Generic.KeyValuePair<int, int>(i, cid));
                            }
                            if (skillCardEntries.Count > 0)
                            {
                                var rng = new System.Random();
                                for (int j = skillCardEntries.Count - 1; j > 0; j--)
                                {
                                    int k = rng.Next(j + 1);
                                    var temp = skillCardEntries[j];
                                    skillCardEntries[j] = skillCardEntries[k];
                                    skillCardEntries[k] = temp;
                                }
                                int take = effect.value < skillCardEntries.Count ? effect.value : skillCardEntries.Count;
                                var toRemove = new System.Collections.Generic.List<int>();
                                for (int j = 0; j < take; j++)
                                {
                                    int idx = skillCardEntries[j].Key;
                                    int cardIdToDiscard = skillCardEntries[j].Value;
                                    attacker.discardPileCardIds.Add(cardIdToDiscard);
                                    toRemove.Add(idx);
                                }
                                toRemove.Sort();
                                for (int j = toRemove.Count - 1; j >= 0; j--)
                                    state.sharedDrawPileCardIds.RemoveAt(toRemove[j]);
                                LogDrawPile("random_discard_skills-随机弃置技能卡", state, $"removed={toRemove.Count}");
                                for (int j = attacker.discardPileCardIds.Count - 1; j >= 0; j--)
                                {
                                    if (attacker.discardPileCardIds[j] == 113)
                                    {
                                        int sigmaId = attacker.discardPileCardIds[j];
                                        attacker.discardPileCardIds.RemoveAt(j);
                                        AddCardToHandIfRoom(state, attacker, sigmaId);
                                    }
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

                if (cardId == 90)
                {
                    attacker.playCount += 1;
                }

                if (cardId == 60 && attacker != null && attacker.buffs != null)
                {
                    foreach (var b in attacker.buffs)
                    {
                        if (b.livingBuff)
                        {
                            attacker.playCount += 2;
                            break;
                        }
                    }
                }

                if (cardId == 52)
                {
                    attacker.nextTurnPlayCountBonus += 1;
                    attacker.nextTurnPhysicalDamageBonus += 2;
                }

                if (cardId == 59 && opponent != null && state.pendingReplaceCardId > 0)
                {
                    int replaceId = state.pendingReplaceCardId;
                    for (int i = 0; i < opponent.handCardIds.Count; i++)
                    {
                        if (opponent.handCardIds[i] == replaceId)
                        {
                            opponent.handCardIds[i] = 60;
                            opponent.revealedCardIds.Remove(i);
                            break;
                        }
                    }
                    state.pendingReplaceCardId = 0;
                }

                if (cardId == 61 && opponent != null)
                {
                    int compareType = 0;
                    if (state.pendingRevealCompareChoice >= 0)
                        compareType = state.pendingRevealCompareChoice;
                    int revealedCardId = state.lastRevealedCardId;
                    int revealedType = 0;
                    var revealedCard = CardLibrary.GetCardById(revealedCardId);
                    if (revealedCard != null)
                    {
                        if (revealedCard.cardType == CardType.Action) revealedType = 0;
                        else if (revealedCard.cardType == CardType.Spell) revealedType = 1;
                        else if (revealedCard.cardType == CardType.Skill) revealedType = 2;
                        else revealedType = -1;
                    }
                    if (revealedType != compareType)
                    {
                        stats.AddTrueDamage(2);
                    }
                    else
                    {
                        if (opponent.handCardIds != null)
                        {
                            if (opponent.revealedCardIds == null)
                                opponent.revealedCardIds = new List<int>();
                            for (int i = 0; i < opponent.handCardIds.Count; i++)
                            {
                                if (!opponent.revealedCardIds.Contains(i))
                                    opponent.revealedCardIds.Add(i);
                            }
                        }
                        DrawCardsToHand(state, attacker, 2);
                    }
                    state.pendingRevealCompareChoice = -1;
                }

                if (cardId == 69 && opponent != null)
                {
                    AddCardToHandIfRoom(state, opponent, 9);
                    if (opponent.buffs == null)
                        opponent.buffs = new List<PlayerBuff>();
                    if (!opponent.buffs.Exists(b => b.buffName == "删除"))
                        opponent.buffs.Add(BuffDefs.CreateMemoryDelete());
                }

                if (cardId == 132)
                {
                    if (opponent != null && opponent.buffs != null)
                    {
                        opponent.buffs.RemoveAll(b => b.buffName == "盾" && b.shieldStacks > 0);
                    }
                    if (opponent != null)
                    {
                        if (opponent.buffs == null)
                            opponent.buffs = new List<PlayerBuff>();
                        if (!opponent.buffs.Exists(b => b.buffName == "破碎" && b.shatteredTurnsRemaining > 0))
                            opponent.buffs.Add(new PlayerBuff { buffName = "破碎", shatteredTurnsRemaining = 1 });
                    }
                    if (attacker != null)
                    {
                        if (attacker.buffs == null)
                            attacker.buffs = new List<PlayerBuff>();
                        if (!attacker.buffs.Exists(b => b.buffName == "破碎" && b.shatteredBuff))
                            attacker.buffs.Add(new PlayerBuff { buffName = "破碎", shatteredBuff = true, shatteredTurns = 1 });
                    }
                }

                if (cardId == 134)
                {
                    if (attacker != null)
                        attacker.doublePhysicalDamageThisPhase = state.currentSituation;
                }

                if (cardId == 10 && !isNullified && !attacker.enhanceNoDamageUsedThisTurn && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
                {
                    attacker.enhanceNoDamageUsedThisTurn = true;
                    AddCardToHandIfRoom(state, attacker, 10);
                }

                if (cardId == 141 && attacker != null)
                {
                    int targetHp = attacker.hpAtLastTurnEnd > 0 ? attacker.hpAtLastTurnEnd : attacker.maxHp;
                    if (targetHp > attacker.hp)
                        attacker.hp = targetHp;
                }

                if (cardId == 139 && attacker != null && attacker.discardPileCardIds != null && attacker.discardPileCardIds.Count > 0)
                {
                    var rng = new System.Random();
                    int pickIdx = rng.Next(attacker.discardPileCardIds.Count);
                    int pickedId = attacker.discardPileCardIds[pickIdx];
                    var pickedCard = CardLibrary.GetCardById(pickedId);
                    if (pickedCard != null)
                    {
                        for (int di = attacker.discardPileCardIds.Count - 1; di >= 0; di--)
                        {
                            var dc = CardLibrary.GetCardById(attacker.discardPileCardIds[di]);
                            if (dc != null && dc.cardName == pickedCard.cardName)
                            {
                                AddCardToHandIfRoom(state, attacker, attacker.discardPileCardIds[di]);
                                attacker.discardPileCardIds.RemoveAt(di);
                            }
                        }
                    }
                }

                if (cardId == 140 && attacker != null)
                {
                    attacker.stanceCardId = 140;
                    attacker.stanceTurnsRemaining = 3;
                }

                if (card != null && card.HasTag("character") && attacker != null
                    && attacker.activePassiveIds != null
                    && attacker.activePassiveIds.Contains(CharacterLibrary.PASSIVE_3B))
                {
                    DrawCardsToHand(state, attacker, 1);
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
                                if (state.fieldCardId == 117 && attacker.handCardIds != null && attacker.handCardIds.Count > 0)
                                {
                                    if (attacker.hp < 1) attacker.hp = 1;
                                }
                                else if (attacker.stanceCardId != 118 && attacker.hp < 0)
                                {
                                    attacker.hp = 0;
                                }
                                if (attacker.buffs != null)
                                {
                                    foreach (var b in attacker.buffs)
                                    {
                                        if (b.selfDamageDrawOne || b.obsessionBuff)
                                        {
                                            DrawCardsToHand(state, attacker, 1);
                                            if (b.obsessionBuff)
                                                attacker.playCount++;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (cardId == 24)
                                attacker.physicalDamageBonusThisTurn += 2;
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

                        else if (effect.key == "resolve_opponent_poison")
                        {
                            BuffSystem.ResolvePlayerPoison(opponent);
                        }
                        else if (effect.key == "draw_until_match_opponent")
                        {
                            if (opponent != null && attacker != null)
                            {
                                int upToOpponent = opponent.handCardIds != null ? opponent.handCardIds.Count - attacker.handCardIds.Count : 0;
                                if (upToOpponent > 0)
                                    DrawCardsToHand(state, attacker, upToOpponent);
                            }
                        }
                        else if (effect.key == "reveal_all_opponent_cards")
                        {
                            if (opponent != null && opponent.handCardIds != null)
                            {
                                if (opponent.revealedCardIds == null)
                                    opponent.revealedCardIds = new List<int>();
                                var unrevealedIndices = new List<int>();
                                for (int i = 0; i < opponent.handCardIds.Count; i++)
                                {
                                    if (!opponent.revealedCardIds.Contains(i))
                                        unrevealedIndices.Add(i);
                                }
                                int revealCount = System.Math.Min(2, unrevealedIndices.Count);
                                var rng = new System.Random();
                                for (int j = 0; j < revealCount; j++)
                                {
                                    int pick = rng.Next(unrevealedIndices.Count);
                                    opponent.revealedCardIds.Add(unrevealedIndices[pick]);
                                    unrevealedIndices.RemoveAt(pick);
                                }
                            }
                            state.lastRevealedCardId = -1;
                        }
                        else if (effect.key == "revealed_count_true_damage")
                        {
                            if (opponent != null)
                            {
                                int count;
                                if (opponent.revealedCardIds != null)
                                {
                                    var unique = new HashSet<int>();
                                    if (opponent.handCardIds != null)
                                    {
                                        foreach (int idx in opponent.revealedCardIds)
                                            if (idx >= 0 && idx < opponent.handCardIds.Count)
                                                unique.Add(opponent.handCardIds[idx]);
                                    }
                                    count = unique.Count;
                                }
                                else
                                {
                                    count = 0;
                                }
                                stats.AddTrueDamage(count);
                            }
                        }
                        else if (effect.key == "self_magic_damage_if_only_card")
                        {
                            if (attacker != null && attacker.handCardIds != null && attacker.handCardIds.Count == 0)
                                stats.AddMagicDamage(effect.value);
                        }
                        else if (effect.key == "heal_opponent")
                        {
                            if (opponent != null)
                                HealPlayer(opponent, effect.value);
                        }
                        else if (effect.key == "return_arcane_missiles_from_discard")
                        {
                            if (attacker != null && attacker.discardPileCardIds != null)
                            {
                                for (int i = attacker.discardPileCardIds.Count - 1; i >= 0; i--)
                                {
                                    if (attacker.discardPileCardIds[i] == 2)
                                    {
                                        attacker.discardPileCardIds.RemoveAt(i);
                                        AddCardToHandIfRoom(state, attacker, 2);
                                    }
                                }
                            }
                        }
                        else if (effect.key == "retrieve_rewind_from_discard")
                        {
                            if (attacker != null && attacker.discardPileCardIds != null)
                            {
                                for (int i = attacker.discardPileCardIds.Count - 1; i >= 0; i--)
                                {
                                    if (attacker.discardPileCardIds[i] == 71)
                                    {
                                        attacker.discardPileCardIds.RemoveAt(i);
                                        AddCardToHandIfRoom(state, attacker, 71);
                                    }
                                }
                            }
                        }
                        else if (effect.key == "add_arcane_missiles_equal_to_spells")
                        {
                            if (attacker != null && attacker.handCardIds != null)
                            {
                                int spellCount = 0;
                                int checkCount = attacker.handCardIds.Count;
                                for (int i = 0; i < checkCount; i++)
                                {
                                    var hc = CardLibrary.GetCardById(attacker.handCardIds[i]);
                                    if (hc != null && hc.cardType == CardType.Spell)
                                        spellCount++;
                                }
                                for (int i = 0; i < spellCount; i++)
                                    AddCardToHandIfRoom(state, attacker, 2);
                            }
                        }
                        else if (effect.key == "deck_select" && effect.value > 0)
                        {
                            if (attacker != null)
                            {
                                var matchingIds = SearchDeckForMatchingCards(state, card, effect.value);
                                if (matchingIds != null && matchingIds.Count > 0)
                                {
                                    state.pendingDeckSelectCardIds = matchingIds;
                                    state.pendingDeckSelect = true;
                                    state.pendingDeckSelectPlayerId = attacker.playerId;
                                }
                            }
                        }
                        else if (effect.key == "draw_level_3")
                        {
                            if (attacker != null && state.sharedDrawPileCardIds != null)
                            {
                                for (int i = state.sharedDrawPileCardIds.Count - 1; i >= 0; i--)
                                {
                                    var l3Card = CardLibrary.GetCardById(state.sharedDrawPileCardIds[i]);
                                    if (l3Card != null && l3Card.level == 3)
                                    {
                                        int drawnId = state.sharedDrawPileCardIds[i];
                                        state.sharedDrawPileCardIds.RemoveAt(i);
                                        AddCardToHandIfRoom(state, attacker, drawnId);
                                        LogDrawPile("draw_level_3-抽取3级卡", state, $"drawn={drawnId}");
                                        break;
                                    }
                                }
                            }
                        }
                        else if (effect.key == "kezhi_retrieve_divination_card")
                        {
                            if (attacker != null)
                            {
                                bool found = false;
                                if (state.sharedDrawPileCardIds != null)
                                {
                                    for (int i = 0; i < state.sharedDrawPileCardIds.Count; i++)
                                    {
                                        int cid = state.sharedDrawPileCardIds[i];
                                        var c = CardLibrary.GetCardById(cid);
                                        if (c != null && c.keyword.HasFlag(CardKeyword.Divination))
                                        {
                                            state.sharedDrawPileCardIds.RemoveAt(i);
                                            AddCardToHandIfRoom(state, attacker, cid);
                                            LogDrawPile("kezhi_retrieve-检索占卜卡", state, $"found={cid}");
                                            found = true;
                                            break;
                                        }
                                    }
                                }
                                if (!found && attacker.discardPileCardIds != null)
                                {
                                    for (int i = attacker.discardPileCardIds.Count - 1; i >= 0; i--)
                                    {
                                        int cid = attacker.discardPileCardIds[i];
                                        var c = CardLibrary.GetCardById(cid);
                                        if (c != null && c.keyword.HasFlag(CardKeyword.Divination))
                                        {
                                            attacker.discardPileCardIds.RemoveAt(i);
                                            AddCardToHandIfRoom(state, attacker, cid);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        else if (effect.key == "kezhi_enable_level3")
                        {
                            if (attacker != null)
                                attacker.canPlayLevel3ThisTurn = true;
                        }
                    }
                }

                if (!isNullified && attacker != null && attacker.stanceCardId == 95 && opponent != null)
                {
                    int totalPoison = 0;
                    if (opponent.buffs != null)
                        foreach (var b in opponent.buffs)
                            totalPoison += b.poisonStacks;
                    if (totalPoison > 0)
                    {
                        if (stats.physicalDamage > 0) stats.physicalDamage += totalPoison;
                        if (stats.magicDamage > 0) stats.magicDamage += totalPoison;
                    }
                }

                int scoreGain = stats.TotalOffensiveValue();

                if (!isNullified && cardId == 1 && attacker != null && attacker.stanceCardId == 135)
                {
                    scoreGain *= 2;
                }

                if (opponent != null && opponent.stanceCardId == 101 && scoreGain > 2)
                    scoreGain = 2;

                if (!isNullified && scoreGain > 0 && attacker != null && attacker.stanceCardId == 119
                    && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count >= 1)
                {
                    int idx = opponent.handCardIds.Count - 1;
                    int removedId = opponent.handCardIds[idx];
                    opponent.handCardIds.RemoveAt(idx);
                    ShiftRevealedIndicesAfterRemove(opponent, idx);
                    opponent.discardPileCardIds.Add(removedId);
                    scoreGain = 0;
                }

                if (opponent != null)
                {
                    opponent.hp -= scoreGain;
                    if (state.fieldCardId == 117 && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
                    {
                        if (opponent.hp < 1) opponent.hp = 1;
                    }
                    else if (opponent.stanceCardId != 118 && opponent.hp < 0)
                    {
                        opponent.hp = 0;
                    }
                }
                if (scoreGain > 0)
                    attacker.damageDealtThisTurn = true;

                if (!isNullified && scoreGain > 0 && attacker != null)
                    attacker.totalDamageInstances++;

                if (opponent != null && opponent.stanceCardId == 114 && scoreGain > 0)
                    opponent.stanceDamageReceived++;

                if (!isNullified && scoreGain > 0 && attacker != null && attacker.stanceCardId == 103 && effectiveKeyword.HasFlag(CardKeyword.Instant))
                {
                    DrawCardsToHand(state, attacker, 1);
                }

                if (!isNullified && scoreGain > 0 && opponent != null && opponent.stanceCardId == 94 && stats.physicalDamage > 0)
                {
                    HealPlayer(opponent, 2);
                }

                if (attacker != null)
                {
                    HealPlayer(attacker, stats.heal);
                }

                if (!isNullified && attacker != null && stats.shield > 0)
                {
                    BuffSystem.AddShieldToPlayer(attacker, stats.shield);
                }

                if (cardId == 81 && !isNullified && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
                {
                    AddCardToHandIfRoom(state, attacker, 81);
                }

                if (cardId == 97 && !isNullified && opponent != null && stats.physicalDamage > 0)
                {
                    BuffSystem.AddPoisonToPlayer(opponent, stats.physicalDamage);
                }

                if (cardId == 99 && attacker != null && !isNullified)
                {
                    attacker.permanentPhysicalDamageBonus++;
                }

                if (cardId == 112 && attacker != null && !isNullified)
                {
                    attacker.nextSkillPlayGrantsResponse = true;
                }

                if (cardId == 121 && attacker != null && opponent != null && !isNullified)
                {
                    while (attacker.hp > 0 && opponent.hp > 0)
                    {
                        attacker.hp -= 2;
                        if (attacker.stanceCardId == 118)
                        {
                            if (attacker.hp <= 0) break;
                        }
                        else
                        {
                            if (attacker.hp < 0) attacker.hp = 0;
                            if (attacker.hp <= 0) break;
                        }
                        opponent.hp -= 1;
                        if (opponent.stanceCardId == 118)
                        {
                        }
                        else
                        {
                            if (opponent.hp < 0) opponent.hp = 0;
                        }
                        opponent.damageTakenThisTurn += 1;
                        attacker.damageDealtThisTurn = true;
                        attacker.totalDamageInstances++;
                    }
                }

                if (cardId == 123 && attacker != null && opponent != null && !isNullified)
                {
                    bool enhanced = EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card);
                    int repeatCount = enhanced ? EnhanceSystem.GetEnhanceMultiplier(state, attacker, card) : 0;
                    stats.repeatCount = repeatCount + 1;
                    stats.repeatStartHp = opponent.hp;
                    for (int r = 0; r < repeatCount; r++)
                    {
                        var hitStats = new GameStats();
                        hitStats.AddPhysicalDamage(1);
                        hitStats.AddMagicDamage(1);

                        if (state.fieldDamageBonus != 0)
                        {
                            if (hitStats.physicalDamage > 0)
                                hitStats.AddPhysicalDamage(state.fieldDamageBonus);
                            if (hitStats.magicDamage > 0)
                                hitStats.AddMagicDamage(state.fieldDamageBonus);
                            if (hitStats.physicalDamage < 0) hitStats.SetPhysicalDamage(0);
                            if (hitStats.magicDamage < 0) hitStats.SetMagicDamage(0);
                        }

                        bool convertedToTrueDamageYY = false;
                        if (attacker.buffs != null && (hitStats.physicalDamage > 0 || hitStats.magicDamage > 0))
                        {
                            foreach (var b in attacker.buffs)
                            {
                                if (b.convertToTrueDamage || b.fireGod)
                                {
                                    if (b.fireGod)
                                        convertedToTrueDamageYY = true;
                                    int trueDmg = hitStats.physicalDamage + hitStats.magicDamage;
                                    if (b.convertToTrueDamage)
                                        trueDmg += b.bonusDamage;
                                    hitStats.AddTrueDamage(trueDmg);
                                    hitStats.SetPhysicalDamage(0);
                                    hitStats.SetMagicDamage(0);
                                    break;
                                }
                            }
                        }

                        BuffSystem.ApplyBuffEffects(hitStats, attacker, opponent);
                        BuffSystem.ApplyAndConsumeChargeEnergy(hitStats, attacker);

                        if (convertedToTrueDamageYY)
                        {
                            bool oppHasShield = false;
                            if (opponent.buffs != null)
                                foreach (var ob in opponent.buffs)
                                    if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                            if (oppHasShield)
                                hitStats.AddTrueDamage(1);
                        }

                        BuffSystem.ApplyShieldBlock(hitStats, opponent);
                        if (opponent.stanceCardId == 101)
                        {
                            int total = hitStats.TotalOffensiveValue();
                            if (total > 2)
                            {
                                hitStats.SetPhysicalDamage(0);
                                hitStats.SetMagicDamage(0);
                                hitStats.SetTrueDamage(2);
                                hitStats.SetHpLoss(0);
                            }
                        }
                        int hitDmg = hitStats.TotalOffensiveValue();
                        if (opponent != null && hitDmg > 0)
                        {
                            opponent.hp -= hitDmg;
                            if (state.fieldCardId == 117 && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
                            {
                                if (opponent.hp < 1) opponent.hp = 1;
                            }
                            else if (opponent.stanceCardId != 118 && opponent.hp < 0)
                            {
                                opponent.hp = 0;
                            }
                            opponent.damageTakenThisTurn += hitDmg;
                            if (attacker != null) attacker.damageDealtThisTurn = true;
                            attacker.totalDamageInstances++;
                        }
                        stats.repeatDamage += hitDmg > 0 ? hitDmg : 1;
                        stats.repeatHitDamages.Add(hitDmg > 0 ? hitDmg : 1);
                    }
                }

                if (cardId == 105 && attacker != null && !isNullified && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
                {
                    var level1Actions = new System.Collections.Generic.List<int>();
                    foreach (var drawId in state.sharedDrawPileCardIds)
                    {
                        var drawCard = CardLibrary.GetCardById(drawId);
                        if (drawCard != null && drawCard.cardType == CardType.Action && drawCard.level == 1)
                            level1Actions.Add(drawId);
                    }
                    if (level1Actions.Count > 0)
                    {
                        var rng = new System.Random();
                        int pickedId = level1Actions[rng.Next(level1Actions.Count)];
                        state.sharedDrawPileCardIds.Remove(pickedId);
                        AddCardToHandIfRoom(state, attacker, pickedId);
                        LogDrawPile("卡牌105增强-随机移除1级行动卡", state, $"removed={pickedId}");
                    }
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
                            BuffSystem.AddPoisonToPlayer(opponent, 1);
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
                            BuffSystem.AddPoisonToPlayer(opponent, 1);
                            break;
                        }
                    }
                }

                if (card != null && card.cardType == CardType.Spell && attacker != null && attacker.stanceCardId == 39)
                {
                    BuffSystem.AddPoisonToPlayer(attacker, 1);
                }

                if (card != null && CardLibrary.IsBasicSpell(card) && attacker != null && attacker.buffs != null)
                {
                    foreach (var b in attacker.buffs)
                    {
                        if (b.drawOnArcaneMissile)
                        {
                            DrawCardsToHand(state, attacker, 1);
                            break;
                        }
                    }
                    foreach (var b in attacker.buffs)
                    {
                        if (b.engraveBuff)
                        {
                            int scryCount = System.Math.Min(3, state.sharedDrawPileCardIds.Count);
                            if (scryCount > 0)
                            {
                                var scryCards = new System.Collections.Generic.List<int>();
                                for (int i = 0; i < scryCount; i++)
                                {
                                    scryCards.Add(state.sharedDrawPileCardIds[0]);
                                    state.sharedDrawPileCardIds.RemoveAt(0);
                                }
                                for (int i = scryCards.Count - 1; i >= 0; i--)
                                    state.sharedDrawPileCardIds.Insert(0, scryCards[i]);
                                LogDrawPile("engrave-奥术飞弹窥视", state, $"scryCards={string.Join(",", scryCards)}");
                            }
                            if (state.sharedDrawPileCardIds.Count > 0)
                            {
                                int topCardId = state.sharedDrawPileCardIds[0];
                                state.sharedDrawPileCardIds.RemoveAt(0);
                                attacker.discardPileCardIds.Add(topCardId);
                                LogDrawPile("engrave-奥术飞弹弃顶牌", state, $"discarded={topCardId}");
                            }
                            break;
                        }
                    }
                }

                if (card != null && card.cardId == 92 && opponent != null)
                {
                    int totalPoison = 0;
                    if (opponent.buffs != null)
                        foreach (var b in opponent.buffs)
                            totalPoison += b.poisonStacks;
                    if (totalPoison > 0)
                        HealPlayer(attacker, totalPoison);
                }

                if (card != null && card.cardId == 93 && opponent != null && opponent.buffs != null)
                {
                    foreach (var b in opponent.buffs)
                        if (b.poisonStacks > 0)
                            b.poisonStacks *= 2;
                }
            }

            if (!isNullified && card != null && card.cardId != 2 && attacker != null && attacker.buffs != null)
            {
                foreach (var b in attacker.buffs)
                {
                    if (b.arcaneMissileStreak > 0)
                    {
                        b.arcaneMissileStreak = 0;
                        break;
                    }
                }
            }
        }

        if (card != null && card.cardType == CardType.Skill && attacker != null && attacker.buffs != null
            && state != null && !state.isProjectionAutoPlay)
        {
            foreach (var b in attacker.buffs)
            {
                if (b.projectionOnSkill)
                {
                    state.pendingProjectionOnSkillTriggerPlayerId = attacker.playerId;
                    break;
                }
            }
        }

        if (!isNullified && card != null && card.keyword.HasFlag(CardKeyword.Divination))
        {
            int x = CardLibrary.ParseKeywordParamInt(card, CardKeyword.Divination);
            if (x > 0 && state.sharedDrawPileCardIds != null && attacker != null)
            {
                int actualX = System.Math.Min(x, state.sharedDrawPileCardIds.Count);
                if (actualX > 0)
                {
                    state.pendingDivinationCardIds = new List<int>();
                    for (int i = 0; i < actualX; i++)
                        state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                    state.sharedDrawPileCardIds.RemoveRange(0, actualX);
                    state.pendingDivination = true;
                    state.pendingDivinationPlayerId = attacker.playerId;
                    state.pendingDivinationX = actualX;
                    LogDrawPile("Divination关键字占卜", state, $"count={actualX}");
                }
            }
        }

        if (!isNullified && card != null && card.keyword.HasFlag(CardKeyword.Stance) && attacker != null)
        {
            if (attacker.stanceCardId > 0)
            {
                if (attacker.stanceCardId == 114 && opponent != null)
                {
                    int jhfDmg = attacker.stanceDamageReceived;
                    if (jhfDmg > 0)
                    {
                        opponent.hp -= jhfDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                        opponent.damageTakenThisTurn += jhfDmg;
                    }
                }
                attacker.discardPileCardIds.Add(attacker.stanceCardId);
            }
            int x = CardLibrary.ParseKeywordParamInt(card, CardKeyword.Stance);
            if (card.cardId == 110)
            {
                x = attacker.spellCardsPlayedThisGame;
                if (x < 1) x = 1;
            }
            else if (card.cardId == 111)
            {
                x = 12 - attacker.spellCardsPlayedThisGame;
                if (x < 1) x = 1;
            }
            else if (card.cardId == 118)
            {
                x = 1;
            }
            attacker.stanceCardId = card.cardId;
            attacker.stanceTurnsRemaining = x;
            attacker.stanceDamageReceived = 0;
        }

        if (!isNullified && card != null && card.cardId == 89 && opponent != null && EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card))
        {
            BuffSystem.AddPoisonToPlayer(opponent, 2);
        }

        if (!isNullified && card != null && card.HasEffect("discard_opponent_hand_select") && opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
        {
            state.pendingOpponentHandSelect = true;
            state.pendingOpponentHandSelectCasterId = attacker.playerId;
            state.pendingOpponentHandSelectCardIds = new List<int>(opponent.handCardIds);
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
        state.pendingCardWasRevealed = false;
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
    }

    public static void ProcessGrantBuffs(GamePlayerState player, GamePlayerState opponent, GameCard card)
    {
        if (card == null || card.grantBuffs == null || card.grantBuffs.Count == 0) return;
        var target = card.grantBuffsToOpponent ? opponent : player;
        if (target == null) return;
        if (target.buffs == null)
            target.buffs = new List<PlayerBuff>();
        if (target.startlingDanceBuffsImmune) return;
        foreach (var buff in card.grantBuffs)
        {
            if (buff.shieldStacks > 0)
            {
                BuffSystem.AddShieldToPlayer(target, buff.shieldStacks);
            }
            else if (buff.poisonStacks > 0)
            {
                BuffSystem.AddPoisonToPlayer(target, buff.poisonStacks);
            }
            else if (buff.chargeStacks > 0)
            {
                BuffSystem.AddChargeToPlayer(target, buff.chargeStacks);
            }
            else if (buff.energyStacks > 0)
            {
                BuffSystem.AddEnergyToPlayer(target, buff.energyStacks);
            }
            else
            {
                if (target.buffs.Exists(b => b.buffName == buff.buffName))
                    continue;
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
                    poisonImmune = buff.poisonImmune,
                    preventCounter = buff.preventCounter,
                    endIgnoreResponseCondition = buff.endIgnoreResponseCondition,
                    fireGod = buff.fireGod,
                    calcifyStartTurn = buff.calcifyStartTurn,
                    netherLampBuff = buff.netherLampBuff,
                    enhanceDisabled = buff.enhanceDisabled,
                    startlingDance = buff.startlingDance,
                    projectionOnSkill = buff.projectionOnSkill,
                    arcaneMissileStreak = buff.arcaneMissileStreak,
                    drawOnArcaneMissile = buff.drawOnArcaneMissile,
                    instantUnresponsive = buff.instantUnresponsive,
                    instantDamageBonus = buff.instantDamageBonus,
                    damageOnDraw = buff.damageOnDraw,
                    shatteredTurnsRemaining = buff.shatteredTurnsRemaining,
                    chargeStacks = buff.chargeStacks,
                    energyStacks = buff.energyStacks,
                    mingXinBuff = buff.mingXinBuff,
                    superTang = buff.superTang,
                    zhuangTang = buff.zhuangTang,
                    wantedBuff = buff.wantedBuff,
                    riotSuppressionBuff = buff.riotSuppressionBuff,
                    shatteredBuff = buff.shatteredBuff,
                    shatteredTurns = buff.shatteredTurns,
                    engraveBuff = buff.engraveBuff,
                    obsessionBuff = buff.obsessionBuff,
                    livingBuff = buff.livingBuff,
                    mappingBuff = buff.mappingBuff
                });
            }
        }
    }

    public static CardKeyword GetEffectiveKeywords(GameCard card, GamePlayerState player)
    {
        if (card == null) return CardKeyword.None;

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

        if (card.cardId == 71 && player != null && player.activePassiveIds != null
            && player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_2A))
        {
            result |= CardKeyword.Instant;
        }

        return result;
    }

    private static bool CardTriggersDraw(GameCard card)
    {
        if (card == null) return false;
        return card.GetEffectValue("draw") > 0;
    }

    private static bool IsResponseMatch(string keywordParam, GameCard pendingCard, GameState state, int playerId)
    {
        if (pendingCard == null) return false;
        if (playerId > 0 && state != null)
        {
            var responder = state.GetPlayer(playerId);
            if (responder != null && responder.buffs != null)
            {
                foreach (var b in responder.buffs)
                {
                    if (b.endIgnoreResponseCondition)
                    {
                        if (state.pendingCardWasRevealed)
                            return true;
                    }
                }
            }
        }
        if (keywordParam == "card_draw")
            return CardTriggersDraw(pendingCard);
        if (keywordParam == "cancel_damage_5")
        {
            if (!pendingCard.keyword.HasFlag(CardKeyword.Cancel)) return false;
            var previewStats = new GameStats();
            CalculateCardEffects(state, pendingCard, state.GetPlayer(state.pendingPlayedByPlayerId), state.GetOpponent(state.pendingPlayedByPlayerId), previewStats);
            return previewStats.physicalDamage + previewStats.magicDamage >= 5;
        }
        if (keywordParam == "phys_damage_gte_3")
        {
            var previewStats = new GameStats();
            CalculateCardEffects(state, pendingCard, state.GetPlayer(state.pendingPlayedByPlayerId), state.GetOpponent(state.pendingPlayedByPlayerId), previewStats);
            return previewStats.physicalDamage >= 3;
        }
        if (keywordParam == "opponent_deals_damage")
        {
            var previewStats = new GameStats();
            CalculateCardEffects(state, pendingCard, state.GetPlayer(state.pendingPlayedByPlayerId), state.GetOpponent(state.pendingPlayedByPlayerId), previewStats);
            return previewStats.TotalOffensiveValue() > 0;
        }
        if (keywordParam == "card_grants_buff")
        {
            return pendingCard.grantBuffs != null && pendingCard.grantBuffs.Count > 0;
        }
        if (keywordParam == "would_die")
        {
            var responder = state.GetPlayer(playerId);
            if (responder == null) return false;
            var previewStats = new GameStats();
            CalculateCardEffects(state, pendingCard, state.GetPlayer(state.pendingPlayedByPlayerId), responder, previewStats);
            return responder.hp - previewStats.TotalOffensiveValue() <= 0;
        }
        if (keywordParam == "premeditation")
        {
            return state.pendingCardWasRevealed;
        }
        return pendingCard.cardType == CardLibrary.ParseCardTypeFromKeyword(keywordParam);
    }

    private static bool HasPreventCounterBuff(GamePlayerState player)
    {
        if (player == null || player.buffs == null) return false;
        foreach (var b in player.buffs)
            if (b.preventCounter) return true;
        return false;
    }

    public static bool HasResponseInHand(GamePlayerState player, GameState state)
    {
        if (player == null || player.handCardIds == null) return false;
        if (state != null && state.currentTurnUnresponsive) return false;
        if (HasPreventCounterBuff(player)) return false;
        if (player.buffs != null)
        {
            foreach (var b in player.buffs)
                if (b.superTang) return false;
        }
        var pendingCard = CardLibrary.GetCardById(state?.pendingCardId ?? 0);
        if (pendingCard != null && pendingCard.effects != null)
        {
            foreach (var e in pendingCard.effects)
                if (e.key == "unresponsive") return false;
        }
        if (state != null && state.startlingDancePendingUnresponsive) return false;

        if (state != null && pendingCard != null)
        {
            var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
            if (pendingPlayer != null && GetEffectiveKeywords(pendingCard, pendingPlayer).HasFlag(CardKeyword.Instant))
            {
                if (pendingPlayer.buffs != null)
                {
                    foreach (var b in pendingPlayer.buffs)
                        if (b.instantUnresponsive) return false;
                }
            }
        }

        if (state != null && pendingCard != null && pendingCard.cardId == 91)
        {
            var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
            if (pendingPlayer != null && pendingPlayer.lastPlayedWasResponded) return false;
        }

        foreach (int cardId in player.handCardIds)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || !GetEffectiveKeywords(card, player).HasFlag(CardKeyword.Response)) continue;
            if (!IsCardLevelPlayable(state, card)) continue;
            if (IsCardDisabledByField(state, card)) continue;
            if (string.IsNullOrEmpty(card.keywordParam)) return true;
            if (IsResponseMatch(card.keywordParam, pendingCard, state, player.playerId)) return true;
        }
        return false;
    }

    public static List<int> GetRespondableHandIndices(GamePlayerState player, GameState state)
    {
        var result = new List<int>();
        if (player == null || player.handCardIds == null) return result;
        if (state != null && state.currentTurnUnresponsive) return result;
        if (HasPreventCounterBuff(player)) return result;
        var pendingCard = CardLibrary.GetCardById(state?.pendingCardId ?? 0);
        if (pendingCard != null && pendingCard.effects != null)
        {
            foreach (var e in pendingCard.effects)
                if (e.key == "unresponsive") return result;
        }
        if (state != null && state.startlingDancePendingUnresponsive) return result;

        if (state != null && pendingCard != null)
        {
            var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
            if (pendingPlayer != null && GetEffectiveKeywords(pendingCard, pendingPlayer).HasFlag(CardKeyword.Instant))
            {
                if (pendingPlayer.buffs != null)
                {
                    foreach (var b in pendingPlayer.buffs)
                        if (b.instantUnresponsive) return result;
                }
            }
        }

        if (state != null && pendingCard != null && pendingCard.cardId == 91)
        {
            var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
            if (pendingPlayer != null && pendingPlayer.lastPlayedWasResponded) return result;
        }

        for (int i = 0; i < player.handCardIds.Count; i++)
        {
            int cardId = player.handCardIds[i];
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || !GetEffectiveKeywords(card, player).HasFlag(CardKeyword.Response)) continue;
            if (!IsCardLevelPlayable(state, card)) continue;
            if (IsCardDisabledByField(state, card)) continue;
            if (string.IsNullOrEmpty(card.keywordParam))
            {
                result.Add(i);
                continue;
            }
            if (IsResponseMatch(card.keywordParam, pendingCard, state, player.playerId))
                result.Add(i);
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

        if (!IsCardLevelPlayable(state, card))
        {
            error = "卡牌等级不足，当前局势无法用于反制";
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
            if (!IsResponseMatch(card.keywordParam, pendingCard, state, playerId))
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

        if (player != null && player.activePassiveIds != null)
        {
        }

        if (player != null)
        {
            player.handCardIds.RemoveAt(handIndex);
            ShiftRevealedIndicesAfterRemove(player, handIndex);
            player.discardPileCardIds.Add(cardId);

            LogHandState(state, $"ResolveRespondCard pid={playerId} idx={handIndex} cardId={cardId}");

            if (!(card != null && card.cardType == CardType.Spell && player.stanceCardId == 86))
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
            if (state.fieldCardId == 117 && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
            {
                if (opponent.hp < 1) opponent.hp = 1;
            }
            else if (opponent.stanceCardId != 118 && opponent.hp < 0)
            {
                opponent.hp = 0;
            }
            opponent.damageTakenThisTurn += scoreLoss;
        }

        if (player != null && !nullifiedByField)
        {
            int scoreGain = stats.TotalOffensiveValue();
            if (scoreGain > 0)
                player.damageDealtThisTurn = true;

            if (player != null)
            {
                HealPlayer(player, stats.heal);
            }
        }

        if (card != null && card.effects != null && !nullifiedByField)
        {
            foreach (var effect in card.effects)
            {
                if (effect.key == "self_hp_loss" && effect.value > 0)
                {
                    player.hp -= effect.value;
                    if (state.fieldCardId == 117 && player.handCardIds != null && player.handCardIds.Count > 0)
                    {
                        if (player.hp < 1) player.hp = 1;
                    }
                    else if (player.stanceCardId != 118 && player.hp < 0)
                    {
                        player.hp = 0;
                    }
                }
            }
        }

        if (card != null && cardId == 84 && !nullifiedByField && opponent != null)
        {
            var pending = CardLibrary.GetCardById(state.pendingCardId);
            if (pending != null)
            {
                var mirrorStats = new GameStats();
                CalculateCardEffects(state, pending, opponent, player, mirrorStats);
                int mirrorDmg = mirrorStats.physicalDamage + mirrorStats.magicDamage;
                if (mirrorDmg > 0)
                {
                    opponent.hp -= mirrorDmg;
                    if (state.fieldCardId == 117 && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
                    {
                        if (opponent.hp < 1) opponent.hp = 1;
                    }
                    else if (opponent.stanceCardId != 118 && opponent.hp < 0)
                    {
                        opponent.hp = 0;
                    }
                }
            }
        }

        if (cardId == 155 && !nullifiedByField && opponent != null && opponent.handCardIds != null)
        {
            var pendingCard = CardLibrary.GetCardById(state.pendingCardId);
            if (pendingCard != null)
            {
                for (int i = 0; i < opponent.handCardIds.Count; i++)
                {
                    var handCard = CardLibrary.GetCardById(opponent.handCardIds[i]);
                    if (handCard != null && handCard.cardName == pendingCard.cardName)
                    {
                        opponent.handCardIds[i] = 60;
                        opponent.revealedCardIds.Remove(i);
                    }
                }
            }
        }

        state.pendingCardNullified = card != null && card.responseNullifies;

        var pendingPlayer = state.GetPlayer(state.pendingPlayedByPlayerId);
        if (pendingPlayer != null) pendingPlayer.lastPlayedWasResponded = true;

        if (player != null && player.buffs != null)
        {
            foreach (var b in player.buffs)
                if (b.luckyBuff) { DrawCardsToHand(state, player, 1); break; }
        }
        if (pendingPlayer != null && pendingPlayer.buffs != null)
        {
            foreach (var b in pendingPlayer.buffs)
                if (b.luckyBuff) { DrawCardsToHand(state, pendingPlayer, 1); break; }
        }

        if (player != null) player.successfulResponseCount++;

        if (player != null && player.activePassiveIds != null
            && player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_3B))
        {
            BuffSystem.AddShieldToPlayer(player, 1);
        }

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

    public static bool IsCardLevelPlayable(GameState state, GameCard card)
    {
        if (card == null || state == null) return false;
        int requiredSituation = card.level - 1;
        if (state.currentSituation >= requiredSituation) return true;
        if (card.level == 3)
        {
            var turnPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (turnPlayer != null && turnPlayer.canPlayLevel3ThisTurn) return true;
        }
        return false;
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

    public static bool ExecuteEndTurnEffects(GameState state, int playerId, out string error)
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
        if (endingPlayer != null)
        {
            endingPlayer.ownTurnsCompleted++;

            if (endingPlayer.stanceCardId == 87 && endingPlayer.handCardIds != null && endingPlayer.handCardIds.Count > 0)
            {
                int removedCardId = endingPlayer.handCardIds[0];
                endingPlayer.handCardIds.RemoveAt(0);
                ShiftRevealedIndicesAfterRemove(endingPlayer, 0);
                endingPlayer.discardPileCardIds.Add(removedCardId);
                state.stanceDiscardCardId = removedCardId;
                state.stanceDiscardPlayerId = endingPlayer.playerId;

                var katStats = new GameStats();
                katStats.AddPhysicalDamage(2);

                bool fireGodConvKat = false;
                if (endingPlayer != null && endingPlayer.buffs != null && (katStats.physicalDamage > 0 || katStats.magicDamage > 0))
                {
                    foreach (var b in endingPlayer.buffs)
                    {
                        if (b.convertToTrueDamage || b.fireGod)
                        {
                            if (b.fireGod)
                                fireGodConvKat = true;
                            int trueDmg = katStats.physicalDamage + katStats.magicDamage;
                            if (b.convertToTrueDamage)
                                trueDmg += b.bonusDamage;
                            katStats.AddTrueDamage(trueDmg);
                            katStats.SetPhysicalDamage(0);
                            katStats.SetMagicDamage(0);
                            break;
                        }
                    }
                }

                BuffSystem.ApplyBuffEffects(katStats, endingPlayer, opponent);

                if (fireGodConvKat)
                {
                    bool oppHasShield = false;
                    if (opponent != null && opponent.buffs != null)
                        foreach (var ob in opponent.buffs)
                            if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                    if (oppHasShield)
                        katStats.AddTrueDamage(1);
                }

                BuffSystem.ApplyShieldBlock(katStats, opponent);
                if (opponent != null && opponent.stanceCardId == 101)
                {
                    int total = katStats.TotalOffensiveValue();
                    if (total > 2)
                    {
                        katStats.SetPhysicalDamage(0);
                        katStats.SetMagicDamage(0);
                        katStats.SetTrueDamage(2);
                        katStats.SetHpLoss(0);
                    }
                }
                int katDmg = katStats.TotalOffensiveValue();
                if (katDmg > 0)
                {
                    opponent.hp -= katDmg;
                    if (opponent.hp < 0) opponent.hp = 0;
                    opponent.damageTakenThisTurn += katDmg;
                }

                if (opponent.buffs == null)
                    opponent.buffs = new List<PlayerBuff>();
                opponent.buffs.Add(new PlayerBuff { buffName = "破碎", shatteredTurnsRemaining = 1 });
            }

            if (endingPlayer.stanceCardId == 96 && opponent != null)
            {
                int totalPoison = 0;
                if (opponent.buffs != null)
                    foreach (var b in opponent.buffs)
                        totalPoison += b.poisonStacks;
                if (totalPoison > 0)
                {
                    var fenStats = new GameStats();
                    fenStats.SetMagicDamage(totalPoison);

                    bool fireGodConvFen = false;
                    if (endingPlayer != null && endingPlayer.buffs != null && fenStats.magicDamage > 0)
                    {
                        foreach (var b in endingPlayer.buffs)
                        {
                            if (b.convertToTrueDamage || b.fireGod)
                            {
                                if (b.fireGod)
                                    fireGodConvFen = true;
                                int trueDmg = fenStats.magicDamage;
                                if (b.convertToTrueDamage)
                                    trueDmg += b.bonusDamage;
                                fenStats.AddTrueDamage(trueDmg);
                                fenStats.SetMagicDamage(0);
                                break;
                            }
                        }
                    }

                    BuffSystem.ApplyBuffEffects(fenStats, endingPlayer, opponent);

                    if (fireGodConvFen)
                    {
                        bool oppHasShield = false;
                        if (opponent != null && opponent.buffs != null)
                            foreach (var ob in opponent.buffs)
                                if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                        if (oppHasShield)
                            fenStats.AddTrueDamage(1);
                    }

                    BuffSystem.ApplyShieldBlock(fenStats, opponent);
                    if (opponent != null && opponent.stanceCardId == 101)
                    {
                        int total = fenStats.TotalOffensiveValue();
                        if (total > 2)
                        {
                            fenStats.SetPhysicalDamage(0);
                            fenStats.SetMagicDamage(0);
                            fenStats.SetTrueDamage(2);
                            fenStats.SetHpLoss(0);
                        }
                    }
                    int fenDmg = fenStats.TotalOffensiveValue();
                    if (fenDmg > 0)
                    {
                        opponent.hp -= fenDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                        opponent.damageTakenThisTurn += fenDmg;
                    }
                }
            }

            if (endingPlayer.stanceCardId == 110 && opponent != null)
            {
                var starStats = new GameStats();
                starStats.SetMagicDamage(2);

                bool fireGodConvStar = false;
                if (endingPlayer != null && endingPlayer.buffs != null && starStats.magicDamage > 0)
                {
                    foreach (var b in endingPlayer.buffs)
                    {
                        if (b.convertToTrueDamage || b.fireGod)
                        {
                            if (b.fireGod)
                                fireGodConvStar = true;
                            int trueDmg = starStats.magicDamage;
                            if (b.convertToTrueDamage)
                                trueDmg += b.bonusDamage;
                            starStats.AddTrueDamage(trueDmg);
                            starStats.SetMagicDamage(0);
                            break;
                        }
                    }
                }

                BuffSystem.ApplyBuffEffects(starStats, endingPlayer, opponent);

                if (fireGodConvStar)
                {
                    bool oppHasShield = false;
                    if (opponent != null && opponent.buffs != null)
                        foreach (var ob in opponent.buffs)
                            if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                    if (oppHasShield)
                        starStats.AddTrueDamage(1);
                }

                BuffSystem.ApplyShieldBlock(starStats, opponent);
                if (opponent != null && opponent.stanceCardId == 101)
                {
                    int total = starStats.TotalOffensiveValue();
                    if (total > 2)
                    {
                        starStats.SetMagicDamage(0);
                        starStats.SetTrueDamage(2);
                    }
                }
                int starDmg = starStats.TotalOffensiveValue();
                if (starDmg > 0)
                {
                    opponent.hp -= starDmg;
                    if (opponent.hp < 0) opponent.hp = 0;
                    opponent.damageTakenThisTurn += starDmg;
                }
            }

            if (endingPlayer.stanceCardId == 125 && opponent != null)
            {
                AddCardToHandIfRoom(state, opponent, 60);
            }

            if (endingPlayer.stanceCardId > 0 && endingPlayer.stanceTurnsRemaining > 0)
            {
                endingPlayer.stanceTurnsRemaining--;
                if (endingPlayer.stanceTurnsRemaining <= 0)
                {
                    int expiredStance = endingPlayer.stanceCardId;
                    endingPlayer.stanceCardId = 0;
                    endingPlayer.stanceTurnsRemaining = 0;

                    if (expiredStance == 111 && opponent != null)
                    {
                        var moonStats = new GameStats();
                        moonStats.SetMagicDamage(10);

                        bool fireGodConvMoon = false;
                        if (endingPlayer != null && endingPlayer.buffs != null && moonStats.magicDamage > 0)
                        {
                            foreach (var b in endingPlayer.buffs)
                            {
                                if (b.convertToTrueDamage || b.fireGod)
                                {
                                    if (b.fireGod)
                                        fireGodConvMoon = true;
                                    int trueDmg = moonStats.magicDamage;
                                    if (b.convertToTrueDamage)
                                        trueDmg += b.bonusDamage;
                                    moonStats.AddTrueDamage(trueDmg);
                                    moonStats.SetMagicDamage(0);
                                    break;
                                }
                            }
                        }

                        BuffSystem.ApplyBuffEffects(moonStats, endingPlayer, opponent);

                        if (fireGodConvMoon)
                        {
                            bool oppHasShield = false;
                            if (opponent != null && opponent.buffs != null)
                                foreach (var ob in opponent.buffs)
                                    if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                            if (oppHasShield)
                                moonStats.AddTrueDamage(1);
                        }

                        BuffSystem.ApplyShieldBlock(moonStats, opponent);
                        if (opponent != null && opponent.stanceCardId == 101)
                        {
                            int total = moonStats.TotalOffensiveValue();
                            if (total > 2)
                            {
                                moonStats.SetMagicDamage(0);
                                moonStats.SetTrueDamage(2);
                            }
                        }
                        int moonDmg = moonStats.TotalOffensiveValue();
                        if (moonDmg > 0)
                        {
                            opponent.hp -= moonDmg;
                            if (opponent.hp < 0) opponent.hp = 0;
                            opponent.damageTakenThisTurn += moonDmg;
                        }
                    }

                    if (expiredStance == 114 && opponent != null)
                    {
                        int jhfDmg = endingPlayer.stanceDamageReceived;
                        if (jhfDmg > 0)
                        {
                            opponent.hp -= jhfDmg;
                            if (opponent.hp < 0) opponent.hp = 0;
                            opponent.damageTakenThisTurn += jhfDmg;
                        }
                    }
                    endingPlayer.stanceDamageReceived = 0;

                    if (expiredStance == 118 && endingPlayer.hp <= 0 && opponent != null)
                    {
                        endingPlayer.hp = 0;
                    }
                }
            }

            if (endingPlayer.buffs != null)
            {
                for (int i = endingPlayer.buffs.Count - 1; i >= 0; i--)
                {
                    var b = endingPlayer.buffs[i];
                    if (b.shatteredTurnsRemaining > 0)
                    {
                        b.shatteredTurnsRemaining--;
                        if (b.shatteredTurnsRemaining <= 0)
                            endingPlayer.buffs.RemoveAt(i);
                    }
                }
            }

            if (endingPlayer.buffs != null)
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
                            if (b.convertToTrueDamage || b.fireGod)
                            {
                                int trueDmg = concludeStats.magicDamage;
                                if (b.convertToTrueDamage)
                                    trueDmg += b.bonusDamage;
                                concludeStats.AddTrueDamage(trueDmg);
                                concludeStats.SetMagicDamage(0);
                                break;
                            }
                        }
                    }

                    BuffSystem.ApplyBuffEffects(concludeStats, endingPlayer, opponent);
                    BuffSystem.ApplyShieldBlock(concludeStats, opponent);
                    if (opponent != null && opponent.stanceCardId == 101)
                    {
                        int total = concludeStats.TotalOffensiveValue();
                        if (total > 2)
                        {
                            concludeStats.SetPhysicalDamage(0);
                            concludeStats.SetMagicDamage(0);
                            concludeStats.SetTrueDamage(2);
                            concludeStats.SetHpLoss(0);
                        }
                    }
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

            if (endingPlayer.buffs != null)
            {
            foreach (var buff in endingPlayer.buffs)
            {
                if (buff.startlingDance)
                {
                    RollStartlingDanceEffect(state, endingPlayer, opponent);
                    break;
                }
            }
        }
        }

        if (endingPlayer.stanceCardId == 146)
        {
            int totalPoison = 0;
            if (endingPlayer.buffs != null)
                foreach (var b in endingPlayer.buffs)
                    totalPoison += b.poisonStacks;
            if (totalPoison >= 4)
                DrawCardsToHand(state, endingPlayer, 2);
        }

        if (endingPlayer.stanceCardId == 152)
        {
            int kz152Count = System.Math.Min(2, state.sharedDrawPileCardIds.Count);
            if (kz152Count > 0)
            {
                state.pendingDivinationCardIds = new List<int>();
                for (int i = 0; i < kz152Count; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, kz152Count);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = endingPlayer.playerId;
                state.pendingDivinationX = kz152Count;
                LogDrawPile("stance152-回合结束占卜", state, $"count={kz152Count}");
                return true;
            }
        }

        if (endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_1C))
        {
            int kz1cCount = System.Math.Min(2, state.sharedDrawPileCardIds.Count);
            if (kz1cCount > 0)
            {
                state.pendingDivinationCardIds = new List<int>();
                for (int i = 0; i < kz1cCount; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, kz1cCount);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = endingPlayer.playerId;
                state.pendingDivinationX = kz1cCount;
                LogDrawPile("PASSIVE_KZ_1C-回合结束占卜", state, $"count={kz1cCount}");
                LogHandState(state, $"EndTurn divination pid={playerId}");
                return true;
            }
        }

        LogHandState(state, $"EndTurn effects pid={playerId}");
        return true;
    }

    public static void ApplyEndTurnCleanup(GameState state, int playerId)
    {
        var endingPlayer = state.GetPlayer(playerId);
        var opponent = state.GetOpponent(playerId);

        if (endingPlayer != null && endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_3C))
        {
            HealPlayer(endingPlayer, 1);
        }

        if (endingPlayer != null)
            BuffSystem.ResolvePoisonPerTurnForPlayer(state, endingPlayer);

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return;
        }

        if (state.playerA.hp <= 10 || state.playerB.hp <= 10)
        {
            state.anyPlayerHpEverLow = true;
        }

        if (endingPlayer != null && endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_1B))
        {
            var responseCards = new List<int>();
            foreach (int cid in state.sharedDrawPileCardIds)
            {
                var c = CardLibrary.GetCardById(cid);
                if (c != null && c.keyword.HasFlag(CardKeyword.Response)) responseCards.Add(cid);
            }
            if (responseCards.Count > 0)
            {
                var rng = new System.Random();
                int picked = responseCards[rng.Next(responseCards.Count)];
                state.sharedDrawPileCardIds.Remove(picked);
                AddCardToHandIfRoom(state, endingPlayer, picked);
            }
        }

        if (endingPlayer != null && endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_2B)
            && state.currentSituation >= 2 && endingPlayer.discardPileCardIds != null && endingPlayer.discardPileCardIds.Count > 0)
        {
            var rng = new System.Random();
            int picked = endingPlayer.discardPileCardIds[rng.Next(endingPlayer.discardPileCardIds.Count)];
            endingPlayer.discardPileCardIds.Remove(picked);
            AddCardToHandIfRoom(state, endingPlayer, picked);
        }
    }

    public static void SwitchTurnAndStart(GameState state, int playerId)
    {
        var endingPlayer = state.GetPlayer(playerId);
        var opponent = state.GetOpponent(playerId);

        if (opponent == null) return;

        state.currentTurnPlayerId = opponent.playerId;
        if (endingPlayer != null)
        {
            endingPlayer.hpAtLastTurnEnd = endingPlayer.hp;
            endingPlayer.physicalDamageBonusThisTurn = 0;
            endingPlayer.nullifySpecialThisTurn = false;
            endingPlayer.damageDealtThisTurn = false;
            endingPlayer.cardsPlayedThisTurn = 0;
            endingPlayer.actionCardsPlayedThisTurn = 0;
            endingPlayer.playedOraThisTurn = false;
            endingPlayer.lastPlayedWasResponded = false;
            endingPlayer.canPlayLevel3ThisTurn = false;
            endingPlayer.enhanceNoDamageUsedThisTurn = false;
            endingPlayer.stanceGrantsOraThisTurn = false;
            endingPlayer.stanceCopyFirstCardUsedThisTurn = false;
        }
        state.lastSituationChange = CheckAndAdvanceSituation(state, playerId);
        StartTurn(state, opponent.playerId);

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return;
        }

        state.currentTurnUnresponsive = false;

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 1)
        {
            var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (currentPlayer != null)
            {
                HealPlayer(currentPlayer, 1);
            }
        }

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        state.turnNumber++;

        LogHandState(state, $"SwitchTurnAndStart pid={playerId} turn={state.turnNumber}");
    }

    public static IEnumerable<EffectStepInfo> ExecuteEndTurnSequence(GameState state, int playerId)
    {
        if (!CanEndTurn(state, playerId))
            yield break;

        var opponent = state.GetOpponent(playerId);
        if (opponent == null)
            yield break;

        var endingPlayer = state.GetPlayer(playerId);
        if (endingPlayer == null)
            yield break;

        endingPlayer.ownTurnsCompleted++;

        if (endingPlayer.stanceCardId == 87 && endingPlayer.handCardIds != null && endingPlayer.handCardIds.Count > 0)
        {
            int removedCardId = endingPlayer.handCardIds[0];
            int oldHc87 = endingPlayer.handCardIds.Count;
            endingPlayer.handCardIds.RemoveAt(0);
            ShiftRevealedIndicesAfterRemove(endingPlayer, 0);
            endingPlayer.discardPileCardIds.Add(removedCardId);
            state.stanceDiscardCardId = removedCardId;
            state.stanceDiscardPlayerId = endingPlayer.playerId;

            var katStats = new GameStats();
            katStats.AddPhysicalDamage(2);

            bool fireGodConvKat = false;
            if (endingPlayer != null && endingPlayer.buffs != null && (katStats.physicalDamage > 0 || katStats.magicDamage > 0))
            {
                foreach (var b in endingPlayer.buffs)
                {
                    if (b.convertToTrueDamage || b.fireGod)
                    {
                        if (b.fireGod)
                            fireGodConvKat = true;
                        int trueDmg = katStats.physicalDamage + katStats.magicDamage;
                        if (b.convertToTrueDamage)
                            trueDmg += b.bonusDamage;
                        katStats.AddTrueDamage(trueDmg);
                        katStats.SetPhysicalDamage(0);
                        katStats.SetMagicDamage(0);
                        break;
                    }
                }
            }

            BuffSystem.ApplyBuffEffects(katStats, endingPlayer, opponent);

            if (fireGodConvKat)
            {
                bool oppHasShield = false;
                if (opponent != null && opponent.buffs != null)
                    foreach (var ob in opponent.buffs)
                        if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                if (oppHasShield)
                    katStats.AddTrueDamage(1);
            }

            BuffSystem.ApplyShieldBlock(katStats, opponent);
            if (opponent != null && opponent.stanceCardId == 101)
            {
                int total = katStats.TotalOffensiveValue();
                if (total > 2)
                {
                    katStats.SetPhysicalDamage(0);
                    katStats.SetMagicDamage(0);
                    katStats.SetTrueDamage(2);
                    katStats.SetHpLoss(0);
                }
            }
            int katDmg = katStats.TotalOffensiveValue();
            int katOldHp = opponent.hp;
            if (katDmg > 0)
            {
                opponent.hp -= katDmg;
                if (opponent.hp < 0) opponent.hp = 0;
                opponent.damageTakenThisTurn += katDmg;
            }

            if (opponent.buffs == null)
                opponent.buffs = new List<PlayerBuff>();
            opponent.buffs.Add(new PlayerBuff { buffName = "破碎", shatteredTurnsRemaining = 1 });

            yield return new EffectStepInfo
            {
                effectType = "stance_87",
                sourcePlayerId = endingPlayer.playerId,
                targetPlayerId = opponent.playerId,
                oldHp = katOldHp,
                newHp = opponent.hp,
                damage = katDmg,
                oldHandCount = oldHc87,
                newHandCount = endingPlayer.handCardIds.Count,
                cardId = removedCardId
            };

            if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
        }

        if (endingPlayer.stanceCardId == 96 && opponent != null)
        {
            int totalPoison = 0;
            if (opponent.buffs != null)
                foreach (var b in opponent.buffs)
                    totalPoison += b.poisonStacks;
            if (totalPoison > 0)
            {
                var fenStats = new GameStats();
                fenStats.SetMagicDamage(totalPoison);

                bool fireGodConvFen = false;
                if (endingPlayer != null && endingPlayer.buffs != null && fenStats.magicDamage > 0)
                {
                    foreach (var b in endingPlayer.buffs)
                    {
                        if (b.convertToTrueDamage || b.fireGod)
                        {
                            if (b.fireGod)
                                fireGodConvFen = true;
                            int trueDmg = fenStats.magicDamage;
                            if (b.convertToTrueDamage)
                                trueDmg += b.bonusDamage;
                            fenStats.AddTrueDamage(trueDmg);
                            fenStats.SetMagicDamage(0);
                            break;
                        }
                    }
                }

                BuffSystem.ApplyBuffEffects(fenStats, endingPlayer, opponent);

                if (fireGodConvFen)
                {
                    bool oppHasShield = false;
                    if (opponent != null && opponent.buffs != null)
                        foreach (var ob in opponent.buffs)
                            if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                    if (oppHasShield)
                        fenStats.AddTrueDamage(1);
                }

                BuffSystem.ApplyShieldBlock(fenStats, opponent);
                if (opponent != null && opponent.stanceCardId == 101)
                {
                    int total = fenStats.TotalOffensiveValue();
                    if (total > 2)
                    {
                        fenStats.SetPhysicalDamage(0);
                        fenStats.SetMagicDamage(0);
                        fenStats.SetTrueDamage(2);
                        fenStats.SetHpLoss(0);
                    }
                }
                int fenDmg = fenStats.TotalOffensiveValue();
                int fenOldHp = opponent.hp;
                if (fenDmg > 0)
                {
                    opponent.hp -= fenDmg;
                    if (opponent.hp < 0) opponent.hp = 0;
                    opponent.damageTakenThisTurn += fenDmg;
                }

                yield return new EffectStepInfo
                {
                    effectType = "stance_96",
                    sourcePlayerId = endingPlayer.playerId,
                    targetPlayerId = opponent.playerId,
                    oldHp = fenOldHp,
                    newHp = opponent.hp,
                    damage = fenDmg
                };

                if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
            }
        }

        if (endingPlayer.stanceCardId == 110 && opponent != null)
        {
            var starStats = new GameStats();
            starStats.SetMagicDamage(2);

            bool fireGodConvStar = false;
            if (endingPlayer != null && endingPlayer.buffs != null && starStats.magicDamage > 0)
            {
                foreach (var b in endingPlayer.buffs)
                {
                    if (b.convertToTrueDamage || b.fireGod)
                    {
                        if (b.fireGod)
                            fireGodConvStar = true;
                        int trueDmg = starStats.magicDamage;
                        if (b.convertToTrueDamage)
                            trueDmg += b.bonusDamage;
                        starStats.AddTrueDamage(trueDmg);
                        starStats.SetMagicDamage(0);
                        break;
                    }
                }
            }

            BuffSystem.ApplyBuffEffects(starStats, endingPlayer, opponent);

            if (fireGodConvStar)
            {
                bool oppHasShield = false;
                if (opponent != null && opponent.buffs != null)
                    foreach (var ob in opponent.buffs)
                        if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                if (oppHasShield)
                    starStats.AddTrueDamage(1);
            }

            BuffSystem.ApplyShieldBlock(starStats, opponent);
            if (opponent != null && opponent.stanceCardId == 101)
            {
                int total = starStats.TotalOffensiveValue();
                if (total > 2)
                {
                    starStats.SetMagicDamage(0);
                    starStats.SetTrueDamage(2);
                }
            }
            int starDmg = starStats.TotalOffensiveValue();
            int starOldHp = opponent.hp;
            if (starDmg > 0)
            {
                opponent.hp -= starDmg;
                if (opponent.hp < 0) opponent.hp = 0;
                opponent.damageTakenThisTurn += starDmg;
            }

            yield return new EffectStepInfo
            {
                effectType = "stance_110",
                sourcePlayerId = endingPlayer.playerId,
                targetPlayerId = opponent.playerId,
                oldHp = starOldHp,
                newHp = opponent.hp,
                damage = starDmg
            };

            if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
        }

        if (endingPlayer.stanceCardId == 125 && opponent != null)
        {
            int oldHc125 = opponent.handCardIds?.Count ?? 0;
            AddCardToHandIfRoom(state, opponent, 60);

            yield return new EffectStepInfo
            {
                effectType = "stance_125",
                sourcePlayerId = endingPlayer.playerId,
                targetPlayerId = opponent.playerId,
                oldHandCount = oldHc125,
                newHandCount = opponent.handCardIds?.Count ?? 0,
                cardId = 60
            };
        }

        if (endingPlayer.stanceCardId > 0 && endingPlayer.stanceTurnsRemaining > 0)
        {
            endingPlayer.stanceTurnsRemaining--;
            if (endingPlayer.stanceTurnsRemaining <= 0)
            {
                int expiredStance = endingPlayer.stanceCardId;
                endingPlayer.stanceCardId = 0;
                endingPlayer.stanceTurnsRemaining = 0;

                if (expiredStance == 111 && opponent != null)
                {
                    var moonStats = new GameStats();
                    moonStats.SetMagicDamage(10);

                    bool fireGodConvMoon = false;
                    if (endingPlayer != null && endingPlayer.buffs != null && moonStats.magicDamage > 0)
                    {
                        foreach (var b in endingPlayer.buffs)
                        {
                            if (b.convertToTrueDamage || b.fireGod)
                            {
                                if (b.fireGod)
                                    fireGodConvMoon = true;
                                int trueDmg = moonStats.magicDamage;
                                if (b.convertToTrueDamage)
                                    trueDmg += b.bonusDamage;
                                moonStats.AddTrueDamage(trueDmg);
                                moonStats.SetMagicDamage(0);
                                break;
                            }
                        }
                    }

                    BuffSystem.ApplyBuffEffects(moonStats, endingPlayer, opponent);

                    if (fireGodConvMoon)
                    {
                        bool oppHasShield = false;
                        if (opponent != null && opponent.buffs != null)
                            foreach (var ob in opponent.buffs)
                                if (ob.shieldStacks > 0) { oppHasShield = true; break; }
                        if (oppHasShield)
                            moonStats.AddTrueDamage(1);
                    }

                    BuffSystem.ApplyShieldBlock(moonStats, opponent);
                    if (opponent != null && opponent.stanceCardId == 101)
                    {
                        int total = moonStats.TotalOffensiveValue();
                        if (total > 2)
                        {
                            moonStats.SetMagicDamage(0);
                            moonStats.SetTrueDamage(2);
                        }
                    }
                    int moonDmg = moonStats.TotalOffensiveValue();
                    int moonOldHp = opponent.hp;
                    if (moonDmg > 0)
                    {
                        opponent.hp -= moonDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                        opponent.damageTakenThisTurn += moonDmg;
                    }

                    yield return new EffectStepInfo
                    {
                        effectType = "stance_111_expire",
                        sourcePlayerId = endingPlayer.playerId,
                        targetPlayerId = opponent.playerId,
                        oldHp = moonOldHp,
                        newHp = opponent.hp,
                        damage = moonDmg
                    };

                    if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
                }

                if (expiredStance == 114 && opponent != null)
                {
                    int jhfDmg = endingPlayer.stanceDamageReceived;
                    if (jhfDmg > 0)
                    {
                        int jhfOldHp = opponent.hp;
                        opponent.hp -= jhfDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                        opponent.damageTakenThisTurn += jhfDmg;

                        yield return new EffectStepInfo
                        {
                            effectType = "stance_114_expire",
                            sourcePlayerId = endingPlayer.playerId,
                            targetPlayerId = opponent.playerId,
                            oldHp = jhfOldHp,
                            newHp = opponent.hp,
                            damage = jhfDmg
                        };

                        if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
                    }
                }
                endingPlayer.stanceDamageReceived = 0;

                if (expiredStance == 118 && endingPlayer.hp <= 0 && opponent != null)
                {
                    endingPlayer.hp = 0;
                }
            }
        }

        if (endingPlayer.stanceCardId == 146)
        {
            int totalPoison = 0;
            if (endingPlayer.buffs != null)
                foreach (var b in endingPlayer.buffs)
                    totalPoison += b.poisonStacks;
            if (totalPoison >= 4)
            {
                int oldHc146 = endingPlayer.handCardIds?.Count ?? 0;
                DrawCardsToHand(state, endingPlayer, 2);

                yield return new EffectStepInfo
                {
                    effectType = "stance_146_draw",
                    sourcePlayerId = endingPlayer.playerId,
                    targetPlayerId = endingPlayer.playerId,
                    oldHandCount = oldHc146,
                    newHandCount = endingPlayer.handCardIds?.Count ?? 0,
                    drawCount = 2
                };
            }
        }

        if (endingPlayer.stanceCardId == 152)
        {
            int kz152Count = System.Math.Min(2, state.sharedDrawPileCardIds.Count);
            if (kz152Count > 0)
            {
                state.pendingDivinationCardIds = new List<int>();
                for (int i = 0; i < kz152Count; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, kz152Count);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = endingPlayer.playerId;
                state.pendingDivinationX = kz152Count;
                LogDrawPile("stance152-回合结束占卜", state, $"count={kz152Count}");

                yield return new EffectStepInfo
                {
                    effectType = "divination",
                    sourcePlayerId = endingPlayer.playerId,
                    targetPlayerId = endingPlayer.playerId,
                    isDivination = true
                };
            }
        }

        if (endingPlayer.buffs != null)
        {
            for (int i = endingPlayer.buffs.Count - 1; i >= 0; i--)
            {
                var b = endingPlayer.buffs[i];
                if (b.shatteredTurnsRemaining > 0)
                {
                    b.shatteredTurnsRemaining--;
                    if (b.shatteredTurnsRemaining <= 0)
                        endingPlayer.buffs.RemoveAt(i);
                }
            }
        }

        yield return new EffectStepInfo
        {
            effectType = "buff_shattered",
            sourcePlayerId = endingPlayer.playerId,
            targetPlayerId = endingPlayer.playerId
        };

        int oldHcPoison = endingPlayer.handCardIds?.Count ?? 0;
        BuffSystem.ResolvePoisonPerTurnForPlayer(state, endingPlayer);

        yield return new EffectStepInfo
        {
            effectType = "buff_poison_tick",
            sourcePlayerId = endingPlayer.playerId,
            targetPlayerId = endingPlayer.playerId,
            oldHandCount = oldHcPoison,
            newHandCount = endingPlayer.handCardIds?.Count ?? 0
        };

        if (endingPlayer.buffs != null)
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
                            if (b.convertToTrueDamage || b.fireGod)
                            {
                                int trueDmg = concludeStats.magicDamage;
                                if (b.convertToTrueDamage)
                                    trueDmg += b.bonusDamage;
                                concludeStats.AddTrueDamage(trueDmg);
                                concludeStats.SetMagicDamage(0);
                                break;
                            }
                        }
                    }

                    BuffSystem.ApplyBuffEffects(concludeStats, endingPlayer, opponent);
                    BuffSystem.ApplyShieldBlock(concludeStats, opponent);
                    if (opponent != null && opponent.stanceCardId == 101)
                    {
                        int total = concludeStats.TotalOffensiveValue();
                        if (total > 2)
                        {
                            concludeStats.SetPhysicalDamage(0);
                            concludeStats.SetMagicDamage(0);
                            concludeStats.SetTrueDamage(2);
                            concludeStats.SetHpLoss(0);
                        }
                    }
                    int totalDmg = concludeStats.magicDamage + concludeStats.trueDamage;
                    int concludeOldHp = opponent.hp;
                    if (totalDmg > 0)
                    {
                        opponent.hp -= totalDmg;
                        if (opponent.hp < 0) opponent.hp = 0;
                        opponent.damageTakenThisTurn += totalDmg;
                    }

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_conclude",
                        sourcePlayerId = endingPlayer.playerId,
                        targetPlayerId = opponent.playerId,
                        oldHp = concludeOldHp,
                        newHp = opponent.hp,
                        damage = totalDmg
                    };

                    if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
                }
            }
        }

        if (endingPlayer.buffs != null)
        {
            foreach (var buff in endingPlayer.buffs)
            {
                if (buff.startlingDance)
                {
                    int selfOldHp4SD = endingPlayer.hp;
                    int oppOldHp4SD = opponent.hp;
                    RollStartlingDanceEffect(state, endingPlayer, opponent);

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_startling_dance",
                        sourcePlayerId = endingPlayer.playerId,
                        targetPlayerId = opponent.playerId,
                        oldHp = oppOldHp4SD,
                        newHp = opponent.hp,
                        damage = oppOldHp4SD - opponent.hp,
                        heal = endingPlayer.hp - selfOldHp4SD
                    };

                    if (opponent.hp <= 0 || endingPlayer.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
                    break;
                }
            }
        }

        if (endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_1C))
        {
            int kz1cCount = System.Math.Min(2, state.sharedDrawPileCardIds.Count);
            if (kz1cCount > 0)
            {
                state.pendingDivinationCardIds = new List<int>();
                for (int i = 0; i < kz1cCount; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, kz1cCount);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = endingPlayer.playerId;
                state.pendingDivinationX = kz1cCount;
                LogDrawPile("PASSIVE_KZ_1C-回合结束占卜", state, $"count={kz1cCount}");
                LogHandState(state, $"EndTurn divination pid={playerId}");

                yield return new EffectStepInfo
                {
                    effectType = "divination",
                    sourcePlayerId = endingPlayer.playerId,
                    targetPlayerId = endingPlayer.playerId,
                    isDivination = true
                };
            }
        }

        if (endingPlayer != null && endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_3C))
        {
            int kz3cOldHp = endingPlayer.hp;
            HealPlayer(endingPlayer, 1);

            yield return new EffectStepInfo
            {
                effectType = "passive_kz_3c_heal",
                sourcePlayerId = endingPlayer.playerId,
                targetPlayerId = endingPlayer.playerId,
                oldHp = kz3cOldHp,
                newHp = endingPlayer.hp,
                heal = 1
            };
        }

        if (state.playerA.hp <= 10 || state.playerB.hp <= 10)
            state.anyPlayerHpEverLow = true;

        if (endingPlayer != null && endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_1B))
        {
            var responseCards = new List<int>();
            foreach (int cid in state.sharedDrawPileCardIds)
            {
                var c = CardLibrary.GetCardById(cid);
                if (c != null && c.keyword.HasFlag(CardKeyword.Response)) responseCards.Add(cid);
            }
            if (responseCards.Count > 0)
            {
                var rng = new System.Random();
                int picked = responseCards[rng.Next(responseCards.Count)];
                state.sharedDrawPileCardIds.Remove(picked);
                int oldHcSu1b = endingPlayer.handCardIds?.Count ?? 0;
                AddCardToHandIfRoom(state, endingPlayer, picked);

                yield return new EffectStepInfo
                {
                    effectType = "passive_su_1b_draw",
                    sourcePlayerId = endingPlayer.playerId,
                    targetPlayerId = endingPlayer.playerId,
                    oldHandCount = oldHcSu1b,
                    newHandCount = endingPlayer.handCardIds?.Count ?? 0,
                    drawCount = 1,
                    cardId = picked
                };
            }
        }

        if (endingPlayer != null && endingPlayer.activePassiveIds != null
            && endingPlayer.activePassiveIds.Contains(CharacterLibrary.PASSIVE_SU_2B)
            && state.currentSituation >= 2 && endingPlayer.discardPileCardIds != null && endingPlayer.discardPileCardIds.Count > 0)
        {
            var rng = new System.Random();
            int picked = endingPlayer.discardPileCardIds[rng.Next(endingPlayer.discardPileCardIds.Count)];
            endingPlayer.discardPileCardIds.Remove(picked);
            int oldHcSu2b = endingPlayer.handCardIds?.Count ?? 0;
            AddCardToHandIfRoom(state, endingPlayer, picked);

            yield return new EffectStepInfo
            {
                effectType = "passive_su_2b_recover",
                sourcePlayerId = endingPlayer.playerId,
                targetPlayerId = endingPlayer.playerId,
                oldHandCount = oldHcSu2b,
                newHandCount = endingPlayer.handCardIds?.Count ?? 0,
                cardId = picked
            };
        }

        LogHandState(state, $"EndTurn effects pid={playerId}");
    }

    public static IEnumerable<EffectStepInfo> ExecuteTurnStartSequence(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) yield break;

        player.playCount = 1 + player.nextTurnPlayCountBonus;
        player.nextTurnPlayCountBonus = 0;
        player.physicalDamageBonusThisTurn += player.nextTurnPhysicalDamageBonus;
        player.nextTurnPhysicalDamageBonus = 0;
        player.physicalDamageBonusThisTurn += player.startlingDanceDamageBonus;
        player.startlingDanceDamageBonus = 0;
        player.physicalDamageBonusThisTurn -= player.startlingDanceDamageReduction;
        player.startlingDanceDamageReduction = 0;
        player.startlingDanceBuffsImmune = false;
        state.phase = GamePhase.Playing;
        player.cardsPlayedThisTurn = 0;
        player.actionCardsPlayedThisTurn = 0;
        player.playedOraThisTurn = false;
        player.lastPlayedWasResponded = false;
        player.enhanceNoDamageUsedThisTurn = false;
        player.stanceGrantsOraThisTurn = false;
        player.stanceCopyFirstCardUsedThisTurn = false;
        player.lastPlayedWasSpell = false;

        if (state.fieldCardId == 130)
        {
            BuffSystem.AddShieldToPlayer(player, 1);

            yield return new EffectStepInfo
            {
                effectType = "field_130_shield",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId
            };
        }

        if (state.fieldCardId == 120)
        {
            int field120OldHp = player.hp;
            player.hp -= player.hp / 2;
            if (player.stanceCardId != 118 && player.hp < 0) player.hp = 0;

            yield return new EffectStepInfo
            {
                effectType = "field_120_hp_halve",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId,
                oldHp = field120OldHp,
                newHp = player.hp
            };

            if (player.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
        }

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 0)
        {
            var opponent = state.GetOpponent(playerId);
            if (opponent != null)
            {
                int f18OldHp = opponent.hp;
                opponent.hp -= 1;
                if (opponent.hp < 0) opponent.hp = 0;

                yield return new EffectStepInfo
                {
                    effectType = "field_18_damage",
                    sourcePlayerId = player.playerId,
                    targetPlayerId = opponent.playerId,
                    oldHp = f18OldHp,
                    newHp = opponent.hp,
                    damage = 1
                };

                if (opponent.hp <= 0 || player.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
            }
        }

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 1)
        {
            int f18HealOldHp = player.hp;
            HealPlayer(player, 1);

            yield return new EffectStepInfo
            {
                effectType = "field_18_heal",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId,
                oldHp = f18HealOldHp,
                newHp = player.hp,
                heal = 1
            };
        }

        if (state.fieldCardId == 156)
        {
            int oldHc156 = player.handCardIds?.Count ?? 0;
            AddCardToHandIfRoom(state, player, 60);

            yield return new EffectStepInfo
            {
                effectType = "field_156_add_card",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId,
                oldHandCount = oldHc156,
                newHandCount = player.handCardIds?.Count ?? 0,
                cardId = 60
            };
        }

        if (player.stanceCardId == 98)
        {
            int s98OldHp = player.hp;
            player.hp -= player.ownTurnsCompleted;
            int oldHc98 = player.handCardIds?.Count ?? 0;
            DrawCardsToHand(state, player, 2);
            player.playCount += 2;

            yield return new EffectStepInfo
            {
                effectType = "stance_98_start",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId,
                oldHp = s98OldHp,
                newHp = player.hp,
                damage = player.ownTurnsCompleted,
                oldHandCount = oldHc98,
                newHandCount = player.handCardIds?.Count ?? 0,
                drawCount = 2
            };

            if (player.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
        }

        if (player.stanceCardId == 146)
        {
            BuffSystem.AddPoisonToPlayer(player, 2);
            player.playCount++;

            yield return new EffectStepInfo
            {
                effectType = "stance_146_start",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId
            };
        }

        if (player.stanceCardId == 142)
        {
            int oldHc142 = player.handCardIds?.Count ?? 0;
            AddCardToHandIfRoom(state, player, 71);

            yield return new EffectStepInfo
            {
                effectType = "stance_142_start",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId,
                oldHandCount = oldHc142,
                newHandCount = player.handCardIds?.Count ?? 0,
                cardId = 71
            };
        }

        if (player.stanceCardId == 157)
        {
            int oldHc157 = player.handCardIds?.Count ?? 0;
            AddCardToHandIfRoom(state, player, 60);
            player.playCount++;

            yield return new EffectStepInfo
            {
                effectType = "stance_157_start",
                sourcePlayerId = player.playerId,
                targetPlayerId = player.playerId,
                oldHandCount = oldHc157,
                newHandCount = player.handCardIds?.Count ?? 0,
                cardId = 60
            };
        }

        if (player.buffs != null)
        {
            for (int i = player.buffs.Count - 1; i >= 0; i--)
            {
                var buff = player.buffs[i];
                if (buff.shatteredBuff)
                {
                    buff.shatteredTurns--;
                    if (buff.shatteredTurns <= 0)
                        player.buffs.RemoveAt(i);
                    break;
                }
            }
        }

        yield return new EffectStepInfo
        {
            effectType = "buff_shattered",
            sourcePlayerId = player.playerId,
            targetPlayerId = player.playerId
        };

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.wantedBuff)
                {
                    var opponent = state.GetOpponent(player.playerId);
                    if (opponent != null && opponent.handCardIds != null && opponent.handCardIds.Count > 0)
                    {
                        var rng = new System.Random();
                        int idx = rng.Next(opponent.handCardIds.Count);
                        if (!opponent.revealedCardIds.Contains(idx))
                            opponent.revealedCardIds.Add(idx);
                        int revealedCount = opponent.revealedCardIds.Count;
                        int wantedOldHp = opponent.hp;
                        opponent.hp -= revealedCount;
                        if (opponent.hp < 0) opponent.hp = 0;

                        yield return new EffectStepInfo
                        {
                            effectType = "buff_wanted",
                            sourcePlayerId = player.playerId,
                            targetPlayerId = opponent.playerId,
                            oldHp = wantedOldHp,
                            newHp = opponent.hp,
                            damage = revealedCount
                        };

                        if (opponent.hp <= 0 || player.hp <= 0) { state.phase = GamePhase.Ended; yield break; }
                    }
                    break;
                }
            }
        }

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.riotSuppressionBuff)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        if (player.handCardIds != null && player.handCardIds.Count < MAX_HAND_SIZE)
                            player.handCardIds.Add(1);
                    }

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_riot_suppression",
                        sourcePlayerId = player.playerId,
                        targetPlayerId = player.playerId,
                        cardId = 1
                    };
                    break;
                }
            }
        }

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.speedTrigger && state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    state.sharedDrawPileCardIds.RemoveAt(0);
                    var topCard = CardLibrary.GetCardById(topCardId);
                    int oldHcSpeed = player.handCardIds?.Count ?? 0;
                    if (topCard != null && topCard.cardType == CardType.Spell)
                        AddCardToHandIfRoom(state, player, topCardId);
                    else
                        player.discardPileCardIds.Add(topCardId);
                    LogDrawPile("SpeedBuff-速度Buff抽牌", state, $"card={topCardId} toHand={topCard?.cardType == CardType.Spell}");

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_speed",
                        sourcePlayerId = player.playerId,
                        targetPlayerId = player.playerId,
                        oldHandCount = oldHcSpeed,
                        newHandCount = player.handCardIds?.Count ?? 0,
                        cardId = topCardId
                    };
                }
            }
        }

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.calcifyStartTurn)
                {
                    BuffSystem.AddPoisonToPlayer(player, 1);
                    int calcOldHp = player.hp;
                    HealPlayer(player, 2);

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_calcify",
                        sourcePlayerId = player.playerId,
                        targetPlayerId = player.playerId,
                        oldHp = calcOldHp,
                        newHp = player.hp,
                        heal = 2
                    };
                    break;
                }
            }
        }

        if (player.buffs != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.netherLampBuff)
                {
                    int nlOldHp = player.hp;
                    HealPlayer(player, 3);
                    int oldHcNl = player.handCardIds?.Count ?? 0;
                    AddCardToHandIfRoom(state, player, 60);

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_nether_lamp",
                        sourcePlayerId = player.playerId,
                        targetPlayerId = player.playerId,
                        oldHp = nlOldHp,
                        newHp = player.hp,
                        heal = 3,
                        oldHandCount = oldHcNl,
                        newHandCount = player.handCardIds?.Count ?? 0,
                        cardId = 60
                    };
                    break;
                }
            }
        }

        var opponentForReveal = state.GetOpponent(playerId);
        if (player.buffs != null && opponentForReveal != null && opponentForReveal.handCardIds != null)
        {
            foreach (var buff in player.buffs)
            {
                if (buff.omniscientBuff)
                {
                    if (opponentForReveal.revealedCardIds == null)
                        opponentForReveal.revealedCardIds = new List<int>();
                    for (int i = 0; i < opponentForReveal.handCardIds.Count; i++)
                    {
                        if (!opponentForReveal.revealedCardIds.Contains(i))
                            opponentForReveal.revealedCardIds.Add(i);
                    }

                    yield return new EffectStepInfo
                    {
                        effectType = "buff_omniscient",
                        sourcePlayerId = player.playerId,
                        targetPlayerId = opponentForReveal.playerId
                    };
                    break;
                }
            }
        }

        if (player.activePassiveIds != null)
        {
            foreach (var passiveId in player.activePassiveIds)
            {
                switch (passiveId)
                {
                    case CharacterLibrary.PASSIVE_1B:
                        if (player.passiveSituationFirstTurn)
                        {
                            player.passiveSituationFirstTurn = false;
                            int oldHc1b = player.handCardIds?.Count ?? 0;
                            AddCardToHandIfRoom(state, player, 1);

                            yield return new EffectStepInfo
                            {
                                effectType = "passive_1b",
                                sourcePlayerId = player.playerId,
                                targetPlayerId = player.playerId,
                                oldHandCount = oldHc1b,
                                newHandCount = player.handCardIds?.Count ?? 0,
                                cardId = 1
                            };
                        }
                        break;

                    case CharacterLibrary.PASSIVE_2A:
                        if (state.currentSituation == 1)
                        {
                            player.playCount++;

                            yield return new EffectStepInfo
                            {
                                effectType = "passive_2a",
                                sourcePlayerId = player.playerId,
                                targetPlayerId = player.playerId
                            };
                        }
                        break;

                    case CharacterLibrary.PASSIVE_2B:
                        if (state.currentSituation == 2 && player.passivePhase3FirstOwnTurn)
                        {
                            BuffSystem.AddShieldToPlayer(player, 5);
                            player.passivePhase3FirstOwnTurn = false;

                            yield return new EffectStepInfo
                            {
                                effectType = "passive_2b",
                                sourcePlayerId = player.playerId,
                                targetPlayerId = player.playerId
                            };
                        }
                        break;

                    case CharacterLibrary.PASSIVE_2C:
                        {
                            int p2cOldHp = player.hp;
                            HealPlayer(player, 1);

                            yield return new EffectStepInfo
                            {
                                effectType = "passive_2c",
                                sourcePlayerId = player.playerId,
                                targetPlayerId = player.playerId,
                                oldHp = p2cOldHp,
                                newHp = player.hp,
                                heal = 1
                            };
                        }
                        break;

                    case CharacterLibrary.PASSIVE_3A:
                        if (state.currentSituation == 0 && player.passivePhase1FirstOwnTurn && !player.passivePhase1FirstTurnUsed)
                        {
                            if (player.selectedCardIds != null && player.selectedCardIds.Count > 0)
                            {
                                for (int i = state.sharedDrawPileCardIds.Count - 1; i >= 0; i--)
                                {
                                    if (player.selectedCardIds.Contains(state.sharedDrawPileCardIds[i]))
                                    {
                                        player.passivePhase1FirstOwnTurn = false;
                                        player.passivePhase1FirstTurnUsed = true;
                                        int cardId = state.sharedDrawPileCardIds[i];
                                        state.sharedDrawPileCardIds.RemoveAt(i);
                                        int oldHc3a = player.handCardIds?.Count ?? 0;
                                        AddCardToHandIfRoom(state, player, cardId);
                                        LogDrawPile("PASSIVE_3A-搜索选牌", state, $"found={cardId}");

                                        yield return new EffectStepInfo
                                        {
                                            effectType = "passive_3a",
                                            sourcePlayerId = player.playerId,
                                            targetPlayerId = player.playerId,
                                            oldHandCount = oldHc3a,
                                            newHandCount = player.handCardIds?.Count ?? 0,
                                            cardId = cardId
                                        };
                                        break;
                                    }
                                }
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_1A:
                        if (player.passiveSituationFirstTurn)
                        {
                            player.passiveSituationFirstTurn = false;
                            int oldHcSu1a = player.handCardIds?.Count ?? 0;
                            AddCardToHandIfRoom(state, player, 71);

                            yield return new EffectStepInfo
                            {
                                effectType = "passive_su_1a",
                                sourcePlayerId = player.playerId,
                                targetPlayerId = player.playerId,
                                oldHandCount = oldHcSu1a,
                                newHandCount = player.handCardIds?.Count ?? 0,
                                cardId = 71
                            };
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_1C:
                        if (player.passiveSituationFirstTurn)
                        {
                            var revealCards = new List<int>();
                            foreach (int cid in state.sharedDrawPileCardIds)
                            {
                                var c = CardLibrary.GetCardById(cid);
                                if (c != null && c.effects != null)
                                {
                                    foreach (var e in c.effects)
                                    {
                                        if (e.key != null && e.key.Contains("reveal"))
                                        {
                                            revealCards.Add(cid);
                                            break;
                                        }
                                    }
                                }
                            }
                            if (revealCards.Count > 0)
                            {
                                var rng = new System.Random();
                                int picked = revealCards[rng.Next(revealCards.Count)];
                                state.sharedDrawPileCardIds.Remove(picked);
                                int oldHcSu1c = player.handCardIds?.Count ?? 0;
                                AddCardToHandIfRoom(state, player, picked);

                                yield return new EffectStepInfo
                                {
                                    effectType = "passive_su_1c",
                                    sourcePlayerId = player.playerId,
                                    targetPlayerId = player.playerId,
                                    oldHandCount = oldHcSu1c,
                                    newHandCount = player.handCardIds?.Count ?? 0,
                                    cardId = picked
                                };
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_2C:
                        {
                            var opp = state.GetOpponent(player.playerId);
                            if (opp != null && opp.handCardIds != null && opp.handCardIds.Count > 0)
                            {
                                var rng = new System.Random();
                                int ri = rng.Next(opp.handCardIds.Count);
                                if (!opp.revealedCardIds.Contains(ri))
                                    opp.revealedCardIds.Add(ri);

                                yield return new EffectStepInfo
                                {
                                    effectType = "passive_su_2c",
                                    sourcePlayerId = player.playerId,
                                    targetPlayerId = opp.playerId
                                };
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_SU_3C:
                        {
                            var opp = state.GetOpponent(player.playerId);
                            if (state.currentSituation == 3 && opp != null && opp.handCardIds != null)
                            {
                                for (int i = 0; i < opp.handCardIds.Count; i++)
                                {
                                    if (!opp.revealedCardIds.Contains(i))
                                        opp.revealedCardIds.Add(i);
                                }

                                yield return new EffectStepInfo
                                {
                                    effectType = "passive_su_3c",
                                    sourcePlayerId = player.playerId,
                                    targetPlayerId = opp.playerId
                                };
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_KZ_2A:
                        if (player.selectedCardIds != null && player.selectedCardIds.Count > 0 && state.sharedDrawPileCardIds != null)
                        {
                            var foundIds = new List<int>();
                            for (int si = 0; si < player.selectedCardIds.Count; si++)
                            {
                                int targetId = player.selectedCardIds[si];
                                if (state.sharedDrawPileCardIds.Contains(targetId))
                                    foundIds.Add(targetId);
                            }
                            if (foundIds.Count > 0)
                            {
                                var rng = new System.Random();
                                int chosen = foundIds[rng.Next(foundIds.Count)];
                                int idx = state.sharedDrawPileCardIds.IndexOf(chosen);
                                state.sharedDrawPileCardIds.RemoveAt(idx);
                                state.sharedDrawPileCardIds.Insert(0, chosen);
                                LogDrawPile("PASSIVE_KZ_2A-移到牌堆顶", state, $"target={chosen}");

                                yield return new EffectStepInfo
                                {
                                    effectType = "passive_kz_2a",
                                    sourcePlayerId = player.playerId,
                                    targetPlayerId = player.playerId,
                                    cardId = chosen
                                };
                            }
                        }
                        break;

                    case CharacterLibrary.PASSIVE_KZ_3B:
                        break;
                }
            }
        }

        if (player.activePassiveIds != null
            && player.activePassiveIds.Contains(CharacterLibrary.PASSIVE_KZ_3B)
            && state.currentSituation == 2)
        {
            int kz3bCount = System.Math.Min(3, state.sharedDrawPileCardIds.Count);
            if (kz3bCount > 0)
            {
                state.pendingDivinationCardIds = new List<int>();
                for (int i = 0; i < kz3bCount; i++)
                    state.pendingDivinationCardIds.Add(state.sharedDrawPileCardIds[i]);
                state.sharedDrawPileCardIds.RemoveRange(0, kz3bCount);
                state.pendingDivination = true;
                state.pendingDivinationPlayerId = player.playerId;
                state.pendingDivinationX = kz3bCount;
                LogDrawPile("PASSIVE_KZ_3B-占卜被动", state, $"count={kz3bCount}");

                yield return new EffectStepInfo
                {
                    effectType = "divination",
                    sourcePlayerId = player.playerId,
                    targetPlayerId = player.playerId,
                    isDivination = true
                };
            }
        }

        int oldHcDraw = player.handCardIds?.Count ?? 0;
        DrawCardsToHand(state, player, 1);

        yield return new EffectStepInfo
        {
            effectType = "draw_cards",
            sourcePlayerId = player.playerId,
            targetPlayerId = player.playerId,
            oldHandCount = oldHcDraw,
            newHandCount = player.handCardIds?.Count ?? 0,
            drawCount = 1
        };

        LogHandState(state, $"StartTurn pid={playerId}");
    }

    public static void SwitchTurnBasic(GameState state, int playerId)
    {
        var endingPlayer = state.GetPlayer(playerId);
        var opponent = state.GetOpponent(playerId);

        if (opponent == null) return;

        state.currentTurnPlayerId = opponent.playerId;
        if (endingPlayer != null)
        {
            endingPlayer.hpAtLastTurnEnd = endingPlayer.hp;
            endingPlayer.physicalDamageBonusThisTurn = 0;
            endingPlayer.nullifySpecialThisTurn = false;
            endingPlayer.damageDealtThisTurn = false;
            endingPlayer.cardsPlayedThisTurn = 0;
            endingPlayer.actionCardsPlayedThisTurn = 0;
            endingPlayer.playedOraThisTurn = false;
            endingPlayer.lastPlayedWasResponded = false;
            endingPlayer.canPlayLevel3ThisTurn = false;
            endingPlayer.enhanceNoDamageUsedThisTurn = false;
            endingPlayer.stanceGrantsOraThisTurn = false;
            endingPlayer.stanceCopyFirstCardUsedThisTurn = false;
        }
        state.lastSituationChange = CheckAndAdvanceSituation(state, playerId);

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return;
        }

        state.currentTurnUnresponsive = false;

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        state.turnNumber++;
    }

    public static int GetWinnerId(GameState state)
    {
        if (state.phase != GamePhase.Ended) return 0;
        if (state.playerA.hp > state.playerB.hp) return state.playerA.playerId;
        if (state.playerB.hp > state.playerA.hp) return state.playerB.playerId;
        return -1;
    }

    public static int CheckAndAdvanceSituation(GameState state, int endingPlayerId)
    {
        if (state == null) return -1;
        if (endingPlayerId != state.firstPlayerId) return -1;

        state.firstPlayerTurnsCompleted++;

        if (state.firstPlayerTurnsCompleted == 4 && state.currentSituation == (int)GameSituation.EarlyGame)
        {
            state.currentSituation = (int)GameSituation.MidGame;
            state.playerA.passiveSituationFirstTurn = true;
            state.playerB.passiveSituationFirstTurn = true;
            return state.currentSituation;
        }

        if (state.firstPlayerTurnsCompleted == 8 && state.currentSituation == (int)GameSituation.MidGame)
        {
            state.currentSituation = (int)GameSituation.LateGame;
            state.playerA.passiveSituationFirstTurn = true;
            state.playerB.passiveSituationFirstTurn = true;
            state.playerA.passivePhase3FirstOwnTurn = true;
            state.playerB.passivePhase3FirstOwnTurn = true;

            foreach (var p in new GamePlayerState[] { state.playerA, state.playerB })
            {
                if (p != null && p.buffs != null)
                {
                    foreach (var b in p.buffs)
                    {
                        if (b.superTang)
                        {
                            b.superTang = false;
                            b.zhuangTang = true;
                            b.buffName = "装唐";
                        }
                    }
                }
            }

            return state.currentSituation;
        }

        return -1;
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
        state.playerA.actionCardsPlayedThisTurn = 0;
        state.playerB.actionCardsPlayedThisTurn = 0;
        state.playerA.playedOraThisTurn = false;
        state.playerB.playedOraThisTurn = false;
        state.playerA.lastPlayedWasResponded = false;
        state.playerB.lastPlayedWasResponded = false;
        state.playerA.enhanceNoDamageUsedThisTurn = false;
        state.playerB.enhanceNoDamageUsedThisTurn = false;
        state.playerA.stanceGrantsOraThisTurn = false;
        state.playerB.stanceGrantsOraThisTurn = false;
        state.playerA.stanceCopyFirstCardUsedThisTurn = false;
        state.playerB.stanceCopyFirstCardUsedThisTurn = false;

        if (state.fieldCardId == 18 && state.fieldChoiceIndex == 1)
        {
            var currentPlayer = state.GetPlayer(state.currentTurnPlayerId);
            if (currentPlayer != null)
            {
                HealPlayer(currentPlayer, 1);
            }
        }

        state.playerA.damageTakenLastTurn = state.playerA.damageTakenThisTurn;
        state.playerA.damageTakenThisTurn = 0;
        state.playerB.damageTakenLastTurn = state.playerB.damageTakenThisTurn;
        state.playerB.damageTakenThisTurn = 0;

        state.turnNumber++;

        StartTurn(state, state.currentTurnPlayerId);

        var endingPlayerInTransition = state.GetOpponent(state.currentTurnPlayerId);
        BuffSystem.ResolvePoisonPerTurnForPlayer(state, endingPlayerInTransition);

        if (state.playerA.hp <= 0 || state.playerB.hp <= 0)
        {
            state.phase = GamePhase.Ended;
            return true;
        }

        return true;
    }

    private static void RollStartlingDanceEffect(GameState state, GamePlayerState self, GamePlayerState opponent)
    {
        var rng = new System.Random();
        int roll = rng.Next(1, 101);
        string effectText;

        if (roll <= 15)
        {
            var s = new GameStats();
            s.SetPhysicalDamage(1);
            bool fireGodConvertedPhy = false;
            if (self.buffs != null)
            {
                foreach (var b in self.buffs)
                    if (b.convertToTrueDamage || b.fireGod)
                    {
                        if (b.fireGod)
                            fireGodConvertedPhy = true;
                        int trueDmg = s.physicalDamage;
                        if (b.convertToTrueDamage)
                            trueDmg += b.bonusDamage;
                        s.AddTrueDamage(trueDmg);
                        s.SetPhysicalDamage(0);
                        break;
                    }
            }
            BuffSystem.ApplyBuffEffects(s, self, opponent);
            if (fireGodConvertedPhy)
            {
                bool oppHasShield2 = false;
                if (opponent != null && opponent.buffs != null)
                    foreach (var ob in opponent.buffs)
                        if (ob.shieldStacks > 0) { oppHasShield2 = true; break; }
                if (oppHasShield2)
                    s.AddTrueDamage(1);
            }
            BuffSystem.ApplyShieldBlock(s, opponent);
            int dmg = s.physicalDamage + s.magicDamage + s.trueDamage;
            if (opponent != null && opponent.stanceCardId == 101 && dmg > 2) dmg = 2;
            if (dmg > 0) { opponent.hp -= dmg; if (opponent.hp < 0) opponent.hp = 0; opponent.damageTakenThisTurn += dmg; }
            effectText = "造成1点物理伤害";
        }
        else if (roll <= 30)
        {
            var s = new GameStats();
            s.SetMagicDamage(1);
            bool fireGodConvertedMag = false;
            if (self.buffs != null)
            {
                foreach (var b in self.buffs)
                    if (b.convertToTrueDamage || b.fireGod)
                    {
                        if (b.fireGod)
                            fireGodConvertedMag = true;
                        int trueDmg = s.magicDamage;
                        if (b.convertToTrueDamage)
                            trueDmg += b.bonusDamage;
                        s.AddTrueDamage(trueDmg);
                        s.SetMagicDamage(0);
                        break;
                    }
            }
            BuffSystem.ApplyBuffEffects(s, self, opponent);
            if (fireGodConvertedMag)
            {
                bool oppHasShield3 = false;
                if (opponent != null && opponent.buffs != null)
                    foreach (var ob in opponent.buffs)
                        if (ob.shieldStacks > 0) { oppHasShield3 = true; break; }
                if (oppHasShield3)
                    s.AddTrueDamage(1);
            }
            BuffSystem.ApplyShieldBlock(s, opponent);
            int dmg = s.magicDamage + s.trueDamage;
            if (opponent != null && opponent.stanceCardId == 101 && dmg > 2) dmg = 2;
            if (dmg > 0) { opponent.hp -= dmg; if (opponent.hp < 0) opponent.hp = 0; opponent.damageTakenThisTurn += dmg; }
            effectText = "造成1点法术伤害";
        }
        else if (roll <= 45)
        {
            HealPlayer(self, 1);
            effectText = "回复1点血量";
        }
        else if (roll <= 60)
        {
            BuffSystem.AddShieldToPlayer(self, 1);
            effectText = "获得1点护盾";
        }
        else if (roll <= 70)
        {
            DrawCardsToHand(state, self, 1);
            effectText = "抽一张牌";
        }
        else if (roll <= 80)
        {
            self.startlingDanceNextCardUnresponsive = true;
            effectText = "下一张牌不可被响应";
        }
        else if (roll <= 87)
        {
            self.startlingDanceDamageBonus += 1;
            effectText = "下回合造成的伤害+1";
        }
        else if (roll <= 94)
        {
            opponent.startlingDanceDamageReduction += 1;
            effectText = "对方下回合造成的伤害-1";
        }
        else if (roll <= 99)
        {
            self.startlingDanceBuffsImmune = true;
            effectText = "下个对方回合内, 己方不可被结附效果";
        }
        else
        {
            int maxHeal = state.anyPlayerHpEverLow ? 10 : self.maxHp;
            if (self.hp < maxHeal)
            {
                self.hp = maxHeal;
                effectText = "回复至满血";
            }
            else
            {
                effectText = "血量已满";
            }
        }

        state.startlingDanceNotification = "惊鸿之舞: " + effectText;
    }

    public static List<int> DrawSituationCards(GameState state, int playerId)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return new List<int>();

        List<int> cards = new List<int>();
        for (int i = 0; i < 8; i++)
        {
            if (state.sharedDrawPileCardIds.Count == 0) break;
            int cardId = state.sharedDrawPileCardIds[0];
            state.sharedDrawPileCardIds.RemoveAt(0);
            cards.Add(cardId);
        }
        LogDrawPile("DrawSituationCards-情境抽牌", state, $"player={playerId} drawn={cards.Count}");

        if (playerId == state.playerA.playerId)
            state.situationDrawCardsPlayerA = cards;
        else
            state.situationDrawCardsPlayerB = cards;

        return cards;
    }

    public static bool SelectSituationHand(GameState state, int playerId, List<int> keptCardIndices)
    {
        var player = state.GetPlayer(playerId);
        if (player == null) return false;

        bool isPlayerA = playerId == state.playerA.playerId;
        if (isPlayerA && state.situationDrawSelectedPlayerA) return false;
        if (!isPlayerA && state.situationDrawSelectedPlayerB) return false;

        var drawCards = isPlayerA ? state.situationDrawCardsPlayerA : state.situationDrawCardsPlayerB;
        if (drawCards == null) return false;

        int availableSlots = GetAvailableHandSlots(player);
        int rawRequired = drawCards.Count >= 5 ? 5 : drawCards.Count;
        int maxSelect = 5 < availableSlots ? 5 : availableSlots;
        int requiredCount = rawRequired < maxSelect ? rawRequired : maxSelect;
        if (keptCardIndices == null || keptCardIndices.Count != requiredCount) return false;

        var selected = new HashSet<int>(keptCardIndices);
        if (selected.Count != requiredCount) return false;

        int maxIndex = drawCards.Count - 1;
        foreach (int idx in selected)
        {
            if (idx < 0 || idx > maxIndex) return false;
        }

        for (int i = 0; i < drawCards.Count; i++)
        {
            int cardId = drawCards[i];
            if (selected.Contains(i))
                player.handCardIds.Add(cardId);
            else
                player.discardPileCardIds.Add(cardId);
        }

        if (isPlayerA)
        {
            state.situationDrawCardsPlayerA = null;
            state.situationDrawSelectedPlayerA = true;
        }
        else
        {
            state.situationDrawCardsPlayerB = null;
            state.situationDrawSelectedPlayerB = true;
        }

        LogHandState(state, $"SelectSituationHand pid={playerId}");
        return true;
    }

    public static bool BothSituationSelected(GameState state)
    {
        return state.situationDrawSelectedPlayerA && state.situationDrawSelectedPlayerB;
    }

    public static void ClearSituationDrawState(GameState state)
    {
        state.situationDrawCardsPlayerA = null;
        state.situationDrawCardsPlayerB = null;
        state.situationDrawSelectedPlayerA = false;
        state.situationDrawSelectedPlayerB = false;
    }

    private static void HealPlayer(GamePlayerState player, int amount)
    {
        if (player == null || amount <= 0) return;
        player.hp += amount;
        if (player.hp > player.maxHp) player.hp = player.maxHp;
    }
}
