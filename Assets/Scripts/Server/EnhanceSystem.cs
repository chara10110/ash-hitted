public static class EnhanceSystem
{
    public static bool EvaluateEnhanceCondition(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (card == null || string.IsNullOrEmpty(card.enhanceCondition)) return false;
        if (attacker != null && attacker.buffs != null)
        {
            foreach (var b in attacker.buffs)
                if (b.enhanceDisabled) return false;
        }
        return card.enhanceCondition switch
        {
            "no_damage_last_turn" => CheckNoDamageLastTurn(attacker),
            "each_played" => CheckEachPlayed(attacker, card),
            "discard_count_gte_4" => CheckDiscardCountGte4(attacker),
            "discard_count_gte_8" => CheckDiscardCountGte8(attacker),
            "opponent_damaged_you_last_turn" => CheckOpponentDamagedYouLastTurn(attacker),
            "hp_difference" => CheckHpDifference(state, attacker),
            "skill_cards_played_this_game" => CheckSkillCardsPlayedThisGame(attacker),
            "own_turns_count" => CheckOwnTurnsCount(attacker),
            "other_hand_cards" => CheckOtherHandCards(attacker),
            "field_exists" => state != null && state.fieldCardId != 0,
            "last_responded" => attacker != null && attacker.lastPlayedWasResponded,
            _ => false
        };
    }

    public static int GetEnhanceMultiplier(GameState state, GamePlayerState attacker, GameCard card)
    {
        if (card == null || !card.keyword.HasFlag(CardKeyword.Enhance)) return 0;
        if (!EvaluateEnhanceCondition(state, attacker, card)) return 0;
        return card.enhanceCondition switch
        {
            "each_played" => attacker != null && attacker.cardPlayCounts != null && attacker.cardPlayCounts.TryGetValue(card.cardId, out int count) ? count - 1 : 0,
            "hp_difference" => GetHpDifferenceMultiplier(state, attacker),
            "skill_cards_played_this_game" => attacker != null ? attacker.skillCardsPlayedThisGame : 0,
            "own_turns_count" => attacker != null ? attacker.ownTurnsCompleted / 2 : 0,
            "other_hand_cards" => attacker != null && attacker.handCardIds != null ? attacker.handCardIds.Count / 2 : 0,
            _ => 1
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

    private static bool CheckOpponentDamagedYouLastTurn(GamePlayerState player)
    {
        return player != null && player.damageTakenLastTurn > 0;
    }

    private static bool CheckHpDifference(GameState state, GamePlayerState attacker)
    {
        if (state == null || attacker == null) return false;
        var opponent = state.GetOpponent(attacker.playerId);
        if (opponent == null) return false;
        return System.Math.Abs(attacker.hp - opponent.hp) > 0;
    }

    private static int GetHpDifferenceMultiplier(GameState state, GamePlayerState attacker)
    {
        if (state == null || attacker == null) return 0;
        var opponent = state.GetOpponent(attacker.playerId);
        if (opponent == null) return 0;
        return System.Math.Abs(attacker.hp - opponent.hp) / 2;
    }

    private static bool CheckSkillCardsPlayedThisGame(GamePlayerState player)
    {
        return player != null && player.skillCardsPlayedThisGame > 0;
    }

    private static bool CheckDiscardCountGte8(GamePlayerState player)
    {
        return player != null && player.discardPileCardIds != null && player.discardPileCardIds.Count >= 8;
    }

    private static bool CheckOwnTurnsCount(GamePlayerState player)
    {
        return player != null && player.ownTurnsCompleted >= 2;
    }

    private static bool CheckOtherHandCards(GamePlayerState player)
    {
        return player != null && player.handCardIds != null && player.handCardIds.Count >= 2;
    }
}
