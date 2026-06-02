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
    public bool preventCounter;
    public bool endIgnoreResponseCondition;
    public bool fireGod;
    public bool calcifyStartTurn;
    public bool enhanceDisabled;
    public bool startlingDance;
    public bool projectionOnSkill;
    public int arcaneMissileStreak;
    public bool drawOnArcaneMissile;
    public bool instantUnresponsive;
    public int instantDamageBonus;
    public bool damageOnDraw;
    public int shatteredTurnsRemaining;
    public int chargeStacks;
    public int energyStacks;
    public bool mingXinBuff;
    public bool superTang;
    public bool zhuangTang;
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

    public static PlayerBuff CreateForbiddenCounter()
    {
        return new PlayerBuff
        {
            buffName = "紫隐",
            preventCounter = true
        };
    }

    public static PlayerBuff CreateEndBuff()
    {
        return new PlayerBuff
        {
            buffName = "万事",
            endIgnoreResponseCondition = true
        };
    }

    public static PlayerBuff CreateFireGod()
    {
        return new PlayerBuff
        {
            buffName = "火神",
            fireGod = true
        };
    }

    public static PlayerBuff CreateCalcify()
    {
        return new PlayerBuff
        {
            buffName = "钙质化",
            calcifyStartTurn = true
        };
    }

    public static PlayerBuff CreateMemoryDelete()
    {
        return new PlayerBuff
        {
            buffName = "删除",
            enhanceDisabled = true
        };
    }

    public static PlayerBuff CreateStartlingDance()
    {
        return new PlayerBuff
        {
            buffName = "惊鸿",
            startlingDance = true
        };
    }

    public static PlayerBuff CreateUnlimitedBladeWorks()
    {
        return new PlayerBuff
        {
            buffName = "无限剑制",
            projectionOnSkill = true
        };
    }

    public static PlayerBuff CreateConfluence()
    {
        return new PlayerBuff
        {
            buffName = "汇流",
            arcaneMissileStreak = 0
        };
    }

    public static PlayerBuff CreateBackflow()
    {
        return new PlayerBuff
        {
            buffName = "回流",
            drawOnArcaneMissile = true
        };
    }

    public static PlayerBuff CreateBlitz()
    {
        return new PlayerBuff
        {
            buffName = "闪击",
            instantUnresponsive = true,
            instantDamageBonus = 1
        };
    }

    public static PlayerBuff CreateWorldHear()
    {
        return new PlayerBuff
        {
            buffName = "闻世",
            damageOnDraw = true
        };
    }

    public static PlayerBuff CreateCharge(int stacks)
    {
        return new PlayerBuff
        {
            buffName = "蓄力",
            chargeStacks = stacks
        };
    }

    public static PlayerBuff CreateEnergy(int stacks)
    {
        return new PlayerBuff
        {
            buffName = "蓄能",
            energyStacks = stacks
        };
    }

    public static PlayerBuff CreateMingXin()
    {
        return new PlayerBuff
        {
            buffName = "明心",
            mingXinBuff = true
        };
    }

    public static PlayerBuff CreateSuperTang()
    {
        return new PlayerBuff
        {
            buffName = "超唐",
            superTang = true
        };
    }

    public static PlayerBuff CreateZhuangTang()
    {
        return new PlayerBuff
        {
            buffName = "装唐",
            zhuangTang = true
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

        if (player.buffs != null)
        {
            foreach (var b in player.buffs)
            {
                if (b.shatteredTurnsRemaining > 0)
                {
                    amount--;
                    if (amount <= 0) return;
                    break;
                }
            }
        }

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

    public static void AddPoisonToPlayer(GamePlayerState player, int amount)
    {
        if (player == null || amount <= 0) return;
        if (player.buffs == null)
            player.buffs = new List<PlayerBuff>();

        var existing = player.buffs.Find(b => b.buffName == "淬毒");
        if (existing != null)
        {
            existing.poisonStacks += amount;
        }
        else
        {
            player.buffs.Add(BuffDefs.CreatePoison(amount));
        }
    }

    public static void AddChargeToPlayer(GamePlayerState player, int amount)
    {
        if (player == null || amount <= 0) return;
        if (player.buffs == null)
            player.buffs = new List<PlayerBuff>();

        var existing = player.buffs.Find(b => b.buffName == "蓄力");
        if (existing != null)
        {
            existing.chargeStacks += amount;
        }
        else
        {
            player.buffs.Add(BuffDefs.CreateCharge(amount));
        }
    }

    public static void AddEnergyToPlayer(GamePlayerState player, int amount)
    {
        if (player == null || amount <= 0) return;
        if (player.buffs == null)
            player.buffs = new List<PlayerBuff>();

        var existing = player.buffs.Find(b => b.buffName == "蓄能");
        if (existing != null)
        {
            existing.energyStacks += amount;
        }
        else
        {
            player.buffs.Add(BuffDefs.CreateEnergy(amount));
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

    public static void ApplyAndConsumeChargeEnergy(GameStats stats, GamePlayerState attacker)
    {
        if (attacker == null || attacker.buffs == null) return;

        if (stats.physicalDamage > 0)
        {
            int totalCharge = 0;
            foreach (var b in attacker.buffs)
                totalCharge += b.chargeStacks;
            if (totalCharge > 0)
            {
                stats.AddPhysicalDamage(totalCharge);
                foreach (var b in attacker.buffs)
                    b.chargeStacks = 0;
            }
        }

        if (stats.magicDamage > 0)
        {
            int totalEnergy = 0;
            foreach (var b in attacker.buffs)
                totalEnergy += b.energyStacks;
            if (totalEnergy > 0)
            {
                stats.AddMagicDamage(totalEnergy);
                foreach (var b in attacker.buffs)
                    b.energyStacks = 0;
            }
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
            && !b.poisonImmune
            && !b.preventCounter
            && !b.endIgnoreResponseCondition
            && !b.fireGod
            && !b.calcifyStartTurn
            && !b.enhanceDisabled
            && !b.startlingDance
            && !b.projectionOnSkill
            && !b.drawOnArcaneMissile
            && !b.instantUnresponsive
            && !b.damageOnDraw
            && b.chargeStacks == 0
            && b.energyStacks == 0
            && !b.mingXinBuff
            && !b.superTang
            && !b.zhuangTang);
    }

    public static void ResolvePlayerPoison(GamePlayerState player)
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
            buff.poisonStacks = 0;
        }
        player.hp -= totalPoison;
        if (player.hp < 0) player.hp = 0;
    }

    public static void ClearPlayerBuffs(GamePlayerState player)
    {
        if (player == null) return;
        player.buffs = null;
    }

    private static void ResolvePlayerPoisonInternal(GamePlayerState player)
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

    public static void ResolvePoisonDamage(GameState state)
    {
        ResolvePlayerPoisonInternal(state.playerA);
        ResolvePlayerPoisonInternal(state.playerB);
    }
}
