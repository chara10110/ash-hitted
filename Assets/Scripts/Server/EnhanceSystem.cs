public static class EnhanceSystem
{
    public static bool EvaluateEnhanceCondition(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (card == null || string.IsNullOrEmpty(card.enhanceCondition)) return false;
        return card.enhanceCondition switch
        {
            "no_damage_last_turn" => CheckNoDamageLastTurn(attacker),
            "each_played" => CheckEachPlayed(attacker, card),
            "discard_count_gte_4" => CheckDiscardCountGte4(attacker),
            _ => false
        };
    }

    public static void ApplyEnhanceEffects(GameStats stats, GameCard card, int multiplier = 1)
    {
        if (card == null || card.enhanceEffects == null) return;
        foreach (var e in card.enhanceEffects)
        {
            CardEffectHelper.ApplyEffect(e.key, e.value * multiplier, stats);
        }
    }

    private static bool CheckNoDamageLastTurn(GamePlayerState player)
    {
        return player != null && player.damageTakenLastTurn == 0;
    }

    private static bool CheckEachPlayed(GamePlayerState player, GameCard card)
    {
        if (player == null || card == null) return false;
        if (player.cardPlayCounts == null) return false;
        return player.cardPlayCounts.TryGetValue(card.cardId, out int count) && count >= 2;
    }

    private static bool CheckDiscardCountGte4(GamePlayerState player)
    {
        return player != null && player.discardPileCardIds != null && player.discardPileCardIds.Count >= 4;
    }
}
