public static class EnhanceSystem
{
    public static bool EvaluateEnhanceCondition(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (card == null || string.IsNullOrEmpty(card.enhanceCondition)) return false;
        return card.enhanceCondition switch
        {
            "no_damage_last_turn" => CheckNoDamageLastTurn(attacker),
            _ => false
        };
    }

    public static void ApplyEnhanceEffects(GameStats stats, GameCard card)
    {
        if (card == null || card.enhanceEffects == null) return;
        foreach (var e in card.enhanceEffects)
        {
            CardEffectHelper.ApplyEffect(e.key, e.value, stats);
        }
    }

    private static bool CheckNoDamageLastTurn(GamePlayerState player)
    {
        return player != null && player.damageTakenLastTurn == 0;
    }
}
