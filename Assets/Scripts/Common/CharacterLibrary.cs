using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PassiveOption
{
    public string passiveId;
    public string description;
}

[Serializable]
public class PassiveSlot
{
    public string slotName;
    public List<PassiveOption> options;
}

[Serializable]
public class CharacterDef
{
    public string characterId;
    public string characterName;
    public string portraitPath;
    public List<int> cardPoolCardIds;
    public List<PassiveSlot> passiveSlots;
}

[Serializable]
public class IronConfig
{
    public string characterId;
    public List<int> selectedCardIds;
    public List<int> selectedPassiveIndices;
}

[Serializable]
public class IronConfigSaveData
{
    public int slotIndex;
    public IronConfig config;
}

[Serializable]
public class IronConfigsData
{
    public List<IronConfig> configs;
}

public static class CharacterLibrary
{
    public const string CHARACTER_WIND_ALLEY_GUARD = "wind_alley_guard";
    public const string CHARACTER_SU = "su";

    public const string PASSIVE_1A = "wa_passive_1a";
    public const string PASSIVE_1B = "wa_passive_1b";
    public const string PASSIVE_1C = "wa_passive_1c";
    public const string PASSIVE_2A = "wa_passive_2a";
    public const string PASSIVE_2B = "wa_passive_2b";
    public const string PASSIVE_2C = "wa_passive_2c";
    public const string PASSIVE_3A = "wa_passive_3a";
    public const string PASSIVE_3B = "wa_passive_3b";
    public const string PASSIVE_3C = "wa_passive_3c";

    public const string PASSIVE_SU_1A = "su_passive_1a";
    public const string PASSIVE_SU_1B = "su_passive_1b";
    public const string PASSIVE_SU_1C = "su_passive_1c";
    public const string PASSIVE_SU_2A = "su_passive_2a";
    public const string PASSIVE_SU_2B = "su_passive_2b";
    public const string PASSIVE_SU_2C = "su_passive_2c";
    public const string PASSIVE_SU_3A = "su_passive_3a";
    public const string PASSIVE_SU_3B = "su_passive_3b";
    public const string PASSIVE_SU_3C = "su_passive_3c";

    public const string CHARACTER_KEZHI = "kezhi";

    public const string PASSIVE_KZ_1A = "kz_passive_1a";
    public const string PASSIVE_KZ_1B = "kz_passive_1b";
    public const string PASSIVE_KZ_1C = "kz_passive_1c";
    public const string PASSIVE_KZ_2A = "kz_passive_2a";
    public const string PASSIVE_KZ_2B = "kz_passive_2b";
    public const string PASSIVE_KZ_2C = "kz_passive_2c";
    public const string PASSIVE_KZ_3A = "kz_passive_3a";
    public const string PASSIVE_KZ_3B = "kz_passive_3b";
    public const string PASSIVE_KZ_3C = "kz_passive_3c";

    private static Dictionary<string, CharacterDef> _characters;

    private static void EnsureInitialized()
    {
        if (_characters != null) return;

        _characters = new Dictionary<string, CharacterDef>();

        var windAlleyGuard = new CharacterDef
        {
            characterId = CHARACTER_WIND_ALLEY_GUARD,
            characterName = "听风巷护卫",
            portraitPath = "CharacterPortraits/wind_alley_guard",
            cardPoolCardIds = new List<int> { 130, 131, 132, 133, 134, 135, 136, 137 },
            passiveSlots = new List<PassiveSlot>
            {
                new PassiveSlot
                {
                    slotName = "被动槽1",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_1A, description = "游戏开始时，将5张冲击洗入抽牌堆" },
                        new PassiveOption { passiveId = PASSIVE_1B, description = "每个阶段你的第一个回合开始时，将一张冲击置入你的手牌" },
                        new PassiveOption { passiveId = PASSIVE_1C, description = "你在第一阶段受到的物理伤害-1" },
                    }
                },
                new PassiveSlot
                {
                    slotName = "被动槽2",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_2A, description = "你在第二阶段时每回合出牌次数+1" },
                        new PassiveOption { passiveId = PASSIVE_2B, description = "你在第三阶段开始后的自身第一个回合开始时为自身结附5层护盾" },
                        new PassiveOption { passiveId = PASSIVE_2C, description = "你每个自身回合开始时，为自身回复1点生命值" },
                    }
                },
                new PassiveSlot
                {
                    slotName = "被动槽3",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_3A, description = "第一阶段你的第一个回合开始时，从抽牌堆中将一张自身角色牌置入自身手牌" },
                        new PassiveOption { passiveId = PASSIVE_3B, description = "你使用自身角色牌时抽一张牌" },
                        new PassiveOption { passiveId = PASSIVE_3C, description = "你在第三阶段造成的物理伤害+1" },
                    }
                },
            }
        };

        _characters[windAlleyGuard.characterId] = windAlleyGuard;

        var su = new CharacterDef
        {
            characterId = CHARACTER_SU,
            characterName = "溯",
            portraitPath = "CharacterPortraits/su",
            cardPoolCardIds = new List<int> { 142, 143, 144, 145, 138, 139, 140, 141 },
            passiveSlots = new List<PassiveSlot>
            {
                new PassiveSlot
                {
                    slotName = "被动槽1",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_SU_1A, description = "每阶段你的第一个回合开始时，将一张回溯加入你的手牌" },
                        new PassiveOption { passiveId = PASSIVE_SU_1B, description = "你的回合结束时随机将一张带响应字样的牌加入手牌" },
                        new PassiveOption { passiveId = PASSIVE_SU_1C, description = "每阶段你的第一个回合开始时，将一张带公示字样的牌加入你的手牌" },
                    }
                },
                new PassiveSlot
                {
                    slotName = "被动槽2",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_SU_2A, description = "你的回溯具有瞬发" },
                        new PassiveOption { passiveId = PASSIVE_SU_2B, description = "从第二阶段开始，自身的每个回合结束时从弃牌堆选择一张牌置入手牌" },
                        new PassiveOption { passiveId = PASSIVE_SU_2C, description = "你的回合开始时，公示对方一张牌" },
                    }
                },
                new PassiveSlot
                {
                    slotName = "被动槽3",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_SU_3A, description = "游戏开始时将一张轮回不止加入你的手牌" },
                        new PassiveOption { passiveId = PASSIVE_SU_3B, description = "当你成功响应时，为自身结附1层护盾" },
                        new PassiveOption { passiveId = PASSIVE_SU_3C, description = "第三阶段始终公示对方所有牌" },
                    }
                },
            }
        };

        _characters[su.characterId] = su;

        var kezhi = new CharacterDef
        {
            characterId = CHARACTER_KEZHI,
            characterName = "可知",
            portraitPath = "CharacterPortraits/kezhi",
            cardPoolCardIds = new List<int> { 147, 148, 149, 150, 151, 152, 153, 154 },
            passiveSlots = new List<PassiveSlot>
            {
                new PassiveSlot
                {
                    slotName = "被动槽1",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_KZ_1A, description = "游戏开始时，随机将一张你选择的牌置入手牌" },
                        new PassiveOption { passiveId = PASSIVE_KZ_1B, description = "每当你占卜X后，对对方造成X点法术伤害" },
                        new PassiveOption { passiveId = PASSIVE_KZ_1C, description = "你的回合结束时，占卜2" },
                    }
                },
                new PassiveSlot
                {
                    slotName = "被动槽2",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_KZ_2A, description = "你的回合开始时，将牌堆中你选择的牌置于牌堆顶" },
                        new PassiveOption { passiveId = PASSIVE_KZ_2B, description = "每当你占卜时，为自身结附1层护盾" },
                        new PassiveOption { passiveId = PASSIVE_KZ_2C, description = "你受到的物理伤害-2" },
                    }
                },
                new PassiveSlot
                {
                    slotName = "被动槽3",
                    options = new List<PassiveOption>
                    {
                        new PassiveOption { passiveId = PASSIVE_KZ_3A, description = "游戏开始时随机将一张三级牌置入你的手牌" },
                        new PassiveOption { passiveId = PASSIVE_KZ_3B, description = "在第三阶段，你的回合开始后，你占卜3" },
                        new PassiveOption { passiveId = PASSIVE_KZ_3C, description = "每回合结束时你回复1点血量" },
                    }
                },
            }
        };

        _characters[kezhi.characterId] = kezhi;
    }

    public static List<CharacterDef> GetAllCharacters()
    {
        EnsureInitialized();
        return new List<CharacterDef>(_characters.Values);
    }

    public static CharacterDef GetCharacter(string characterId)
    {
        EnsureInitialized();
        _characters.TryGetValue(characterId, out var def);
        return def;
    }

    public static bool IsCardInCharacterPool(string characterId, int cardId)
    {
        var def = GetCharacter(characterId);
        if (def == null) return false;
        return def.cardPoolCardIds.Contains(cardId);
    }

    public static List<PassiveSlot> GetPassiveSlots(string characterId)
    {
        var def = GetCharacter(characterId);
        if (def == null) return new List<PassiveSlot>();
        return def.passiveSlots;
    }

    public static Sprite LoadPortraitSprite(string characterId)
    {
        var def = GetCharacter(characterId);
        if (def == null || string.IsNullOrEmpty(def.portraitPath)) return null;
        return Resources.Load<Sprite>(def.portraitPath);
    }

    public static List<string> GetActivePassiveIds(string characterId, List<int> selectedPassiveIndices)
    {
        var result = new List<string>();
        var def = GetCharacter(characterId);
        if (def == null || selectedPassiveIndices == null) return result;

        if (def.passiveSlots != null)
        {
            for (int i = 0; i < def.passiveSlots.Count && i < selectedPassiveIndices.Count; i++)
            {
                int idx = selectedPassiveIndices[i];
                if (idx >= 0 && idx < def.passiveSlots[i].options.Count)
                {
                    result.Add(def.passiveSlots[i].options[idx].passiveId);
                }
            }
        }
        return result;
    }
}
