using System;
using System.Collections.Generic;

[Serializable]
public class PlayerBuff
{
    public string buffName;
    public int physicalDamageDealtBonus;
    public int physicalDamageTakenReduction;
    public int poisonStacks;
    public int shieldStacks;
    public bool oraHasInstant;
    public bool oraGrantsShield;
    public int healBonus;
    public bool hpLossImmune;
    public bool convertToTrueDamage;
    public int bonusDamage;
    public bool selfDamageDrawOne;
    public int physicalDamageDealtReduction;
    public int magicDamageDealtReduction;
    public bool concludeTrigger;
    public bool chaosBuff;
    public int magicDamageTakenReduction;
    public bool speedTrigger;
    public int magicDamageDealtBonus;
    public bool poisonOnDamage;
    public bool poisonOnSpell;
    public bool poisonImmune;
}

public static class BuffDefs
{
    public static PlayerBuff CreateWarDrum()
    {
        return new PlayerBuff
        {
            buffName = "战鼓",
            physicalDamageDealtBonus = 1,
            physicalDamageTakenReduction = 1
        };
    }

    public static PlayerBuff CreatePoison(int stacks)
    {
        return new PlayerBuff
        {
            buffName = "淬毒",
            poisonStacks = stacks
        };
    }

    public static PlayerBuff CreateShield(int stacks)
    {
        return new PlayerBuff
        {
            buffName = "盾",
            shieldStacks = stacks
        };
    }

    public static PlayerBuff CreatePlatinum()
    {
        return new PlayerBuff
        {
            buffName = "白金",
            oraHasInstant = true
        };
    }

    public static PlayerBuff CreateSilencer()
    {
        return new PlayerBuff
        {
            buffName = "消音",
            oraGrantsShield = true
        };
    }

    public static PlayerBuff CreateNature()
    {
        return new PlayerBuff
        {
            buffName = "自然",
            healBonus = 1,
            hpLossImmune = true
        };
    }

    public static PlayerBuff CreateScorchedEarth()
    {
        return new PlayerBuff
        {
            buffName = "焦土",
            convertToTrueDamage = true,
            bonusDamage = 1
        };
    }

    public static PlayerBuff CreateSteadfast()
    {
        return new PlayerBuff
        {
            buffName = "坚毅",
            selfDamageDrawOne = true
        };
    }

    public static PlayerBuff CreateWeakness()
    {
        return new PlayerBuff
        {
            buffName = "虚弱",
            physicalDamageDealtReduction = 1,
            magicDamageDealtReduction = 1
        };
    }

    public static PlayerBuff CreateConclude()
    {
        return new PlayerBuff
        {
            buffName = "闭幕曲",
            concludeTrigger = true
        };
    }

    public static PlayerBuff CreateChaos()
    {
        return new PlayerBuff
        {
            buffName = "混乱",
            chaosBuff = true
        };
    }

    public static PlayerBuff CreateWaveOff()
    {
        return new PlayerBuff
        {
            buffName = "摆",
            physicalDamageTakenReduction = 1,
            magicDamageTakenReduction = 1
        };
    }

    public static PlayerBuff CreateSpeed()
    {
        return new PlayerBuff
        {
            buffName = "极速",
            speedTrigger = true
        };
    }

    public static PlayerBuff CreateFocus()
    {
        return new PlayerBuff
        {
            buffName = "集中",
            magicDamageDealtBonus = 1,
            physicalDamageDealtReduction = 1
        };
    }

    public static PlayerBuff CreatePoisonCoat()
    {
        return new PlayerBuff
        {
            buffName = "涂毒",
            poisonOnDamage = true
        };
    }

    public static PlayerBuff CreateInsectBreath()
    {
        return new PlayerBuff
        {
            buffName = "虫呼",
            poisonOnSpell = true,
            poisonImmune = true
        };
    }
}

public static class BuffSystem
{
    public static void AddShieldToPlayer(GamePlayerState player, int amount)
    {
        if (player == null || amount <= 0) return;
        if (player.buffs == null)
            player.buffs = new List<PlayerBuff>();

        var existing = player.buffs.Find(b => b.buffName == "盾");
        if (existing != null)
        {
            existing.shieldStacks += amount;
        }
        else
        {
            player.buffs.Add(BuffDefs.CreateShield(amount));
        }
    }

    public static void ApplyBuffEffects(GameStats stats, GamePlayerState attacker, GamePlayerState defender)
    {
        int physicalBonus = 0;
        int magicBonus = 0;
        int physicalReduction = 0;
        int magicReduction = 0;

        if (attacker != null && attacker.buffs != null)
        {
            foreach (var buff in attacker.buffs)
            {
                physicalBonus += buff.physicalDamageDealtBonus;
                magicBonus += buff.magicDamageDealtBonus;
                physicalReduction += buff.physicalDamageDealtReduction;
                magicReduction += buff.magicDamageDealtReduction;
            }
        }

        if (defender != null && defender.buffs != null)
        {
            foreach (var buff in defender.buffs)
            {
                physicalReduction += buff.physicalDamageTakenReduction;
                magicReduction += buff.magicDamageTakenReduction;
            }
        }

        if (stats.physicalDamage > 0)
        {
            stats.AddPhysicalDamage(physicalBonus);
            stats.AddPhysicalDamage(-physicalReduction);
            if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
        }
        if (stats.magicDamage > 0)
        {
            stats.AddMagicDamage(magicBonus);
            stats.AddMagicDamage(-magicReduction);
            if (stats.magicDamage < 0) stats.SetMagicDamage(0);
        }
    }

    public static void ApplyShieldBlock(GameStats stats, GamePlayerState defender)
    {
        if (defender == null || defender.buffs == null) return;
        int totalShield = 0;
        foreach (var buff in defender.buffs)
            totalShield += buff.shieldStacks;
        if (totalShield <= 0) return;

        int incomingDamage = stats.physicalDamage + stats.magicDamage;
        if (incomingDamage <= 0) return;

        int toConsume = incomingDamage < totalShield ? incomingDamage : totalShield;

        foreach (var buff in defender.buffs)
        {
            if (toConsume <= 0) break;
            if (buff.shieldStacks <= 0) continue;
            int take = buff.shieldStacks < toConsume ? buff.shieldStacks : toConsume;
            buff.shieldStacks -= take;
            toConsume -= take;
        }

        stats.SetPhysicalDamage(0);
        stats.SetMagicDamage(0);

        defender.buffs.RemoveAll(b => b.shieldStacks <= 0
            && b.physicalDamageDealtBonus == 0
            && b.physicalDamageTakenReduction == 0
            && b.poisonStacks == 0
            && b.physicalDamageDealtReduction == 0
            && b.magicDamageDealtReduction == 0
            && b.magicDamageDealtBonus == 0
            && b.magicDamageTakenReduction == 0
            && !b.oraHasInstant
            && !b.oraGrantsShield
            && b.healBonus == 0
            && !b.hpLossImmune
            && !b.convertToTrueDamage
            && b.bonusDamage == 0
            && !b.selfDamageDrawOne
            && !b.concludeTrigger
            && !b.chaosBuff
            && !b.speedTrigger
            && !b.poisonOnDamage
            && !b.poisonOnSpell
            && !b.poisonImmune);
    }

    public static void ResolvePoisonDamage(GameState state)
    {
        ResolvePlayerPoison(state.playerA);
        ResolvePlayerPoison(state.playerB);
    }

    public static void ClearPlayerBuffs(GamePlayerState player)
    {
        if (player == null) return;
        player.buffs = null;
    }

    private static void ResolvePlayerPoison(GamePlayerState player)
    {
        if (player == null || player.buffs == null) return;
        foreach (var buff in player.buffs)
        {
            if (buff.poisonImmune) return;
        }
        int totalPoison = 0;
        foreach (var buff in player.buffs)
        {
            totalPoison += buff.poisonStacks;
        }
        player.hp -= totalPoison;
        if (player.hp < 0) player.hp = 0;
    }
}
