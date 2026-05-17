using System.Collections.Generic;

public static class CardEffectHelper
{
    private static readonly Dictionary<string, string> EffectDisplayNames = new Dictionary<string, string>
    {
        { "physical_damage", "物理" },
        { "magic_damage", "法术" },
        { "true_damage", "真实" },
        { "poison", "淬毒" },
        { "shield", "护盾" },
        { "heal", "回复" },
        { "hp_loss", "生命损失" },
    };

    public static string GetEffectDisplayName(string key)
    {
        if (EffectDisplayNames.TryGetValue(key, out var name))
            return name;
        return key;
    }

    public static void ApplyEffect(string key, int value, GameStats stats)
    {
        if (stats == null) return;
        switch (key)
        {
            case "physical_damage": stats.AddPhysicalDamage(value); break;
            case "magic_damage": stats.AddMagicDamage(value); break;
            case "true_damage": stats.AddTrueDamage(value); break;
            case "poison": stats.AddPoison(value); break;
            case "shield": stats.AddShield(value); break;
            case "heal": stats.AddHeal(value); break;
            case "hp_loss": stats.AddHpLoss(value); break;
        }
    }
}
