using System.Collections.Generic;

public static class CancelSystem
{
    public static bool EvaluateCancelCondition(GameState state, GamePlayerState player, GameCard card)
    {
        if (card == null || string.IsNullOrEmpty(card.cancelCondition)) return false;
        return card.cancelCondition switch
        {
            "damage_dealt" => CheckDamageDealt(player),
            "played_two_cards" => CheckPlayedTwoCards(player),
            "last_responded" => CheckLastResponded(player),
            "hand_count_gte_5" => CheckHandCountGte5(player),
            "action_played_this_turn" => CheckActionPlayedThisTurn(player),
            "played_ora_this_turn" => CheckPlayedOraThisTurn(player),
            "has_shield" => CheckHasShield(player),
            "phase2_first_own_turn" => CheckPhase2FirstOwnTurn(state, player),
            "prev_was_spell" => player != null && player.lastPlayedWasSpell,
            _ => false
        };
    }

    private static bool CheckDamageDealt(GamePlayerState player)
    {
        return player != null && player.damageDealtThisTurn;
    }

    private static bool CheckPlayedTwoCards(GamePlayerState player)
    {
        return player != null && player.cardsPlayedThisTurn >= 2;
    }

    private static bool CheckLastResponded(GamePlayerState player)
    {
        return player != null && player.lastPlayedWasResponded;
    }

    private static bool CheckHandCountGte5(GamePlayerState player)
    {
        return player != null && player.handCardIds != null && player.handCardIds.Count >= 5;
    }

    private static bool CheckActionPlayedThisTurn(GamePlayerState player)
    {
        return player != null && player.actionCardsPlayedThisTurn > 0;
    }

    private static bool CheckPlayedOraThisTurn(GamePlayerState player)
    {
        return player != null && player.playedOraThisTurn;
    }

    private static bool CheckHasShield(GamePlayerState player)
    {
        if (player == null || player.buffs == null) return false;
        foreach (var b in player.buffs)
            if (b.shieldStacks > 0) return true;
        return false;
    }

    private static bool CheckPhase2FirstOwnTurn(GameState state, GamePlayerState player)
    {
        return state != null && player != null && state.currentSituation == 1 && player.ownTurnsCompleted == 0;
    }

    public static bool HasCancelInHand(GamePlayerState player, GameState state)
    {
        if (player == null || player.handCardIds == null) return false;
        foreach (int cardId in player.handCardIds)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || !card.keyword.HasFlag(CardKeyword.Cancel)) continue;
            if (IsCardDisabledByField(state, card)) continue;
            if (EvaluateCancelCondition(state, player, card)) return true;
        }
        return false;
    }

    public static List<int> GetCancelableHandIndices(GamePlayerState player, GameState state)
    {
        var result = new List<int>();
        if (player == null || player.handCardIds == null) return result;
        for (int i = 0; i < player.handCardIds.Count; i++)
        {
            int cardId = player.handCardIds[i];
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || !card.keyword.HasFlag(CardKeyword.Cancel)) continue;
            if (IsCardDisabledByField(state, card)) continue;
            if (EvaluateCancelCondition(state, player, card)) result.Add(i);
        }
        return result;
    }

    private static bool IsCardDisabledByField(GameState state, GameCard card)
    {
        if (state == null || card == null || state.fieldCardId == 0) return false;
        var fieldCard = CardLibrary.GetCardById(state.fieldCardId);
        if (fieldCard == null) return false;
        if (string.IsNullOrEmpty(fieldCard.keywordParam)) return false;
        return card.cardType == CardLibrary.ParseCardTypeFromKeyword(fieldCard.keywordParam);
    }
}
