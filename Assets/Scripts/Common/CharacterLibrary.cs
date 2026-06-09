using System;
using System.Collections.Generic;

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

    public const string PASSIVE_1A = "wa_passive_1a";
    public const string PASSIVE_1B = "wa_passive_1b";
    public const string PASSIVE_1C = "wa_passive_1c";
    public const string PASSIVE_2A = "wa_passive_2a";
    public const string PASSIVE_2B = "wa_passive_2b";
    public const string PASSIVE_2C = "wa_passive_2c";
    public const string PASSIVE_3A = "wa_passive_3a";
    public const string PASSIVE_3B = "wa_passive_3b";
    public const string PASSIVE_3C = "wa_passive_3c";

    private static Dictionary<string, CharacterDef> _characters;
    private static Dictionary<int, GameCard> _characterCards;

    private static void EnsureInitialized()
    {
        if (_characters != null) return;

        _characterCards = new Dictionary<int, GameCard>();
        _characters = new Dictionary<string, CharacterDef>();

        RegisterCharacterCards();

        var windAlleyGuard = new CharacterDef
        {
            characterId = CHARACTER_WIND_ALLEY_GUARD,
            characterName = "听风巷护卫",
            cardPoolCardIds = new List<int> { 200, 201, 202, 203, 204, 205, 206, 207 },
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
    }

    private static void RegisterCharacterCards()
    {
        _characterCards[200] = new GameCard
        {
            cardId = 200,
            cardName = "警戒线",
            cardType = CardType.Skill,
            effects = new List<CardEffect>(),
            keyword = CardKeyword.Field,
            keywordParam = "skill",
            deckCount = 0,
            level = 1,
            tags = new List<string> { "field", "character" }
        };

        _characterCards[201] = new GameCard
        {
            cardId = 201,
            cardName = "听风之盾",
            cardType = CardType.Spell,
            effects = new List<CardEffect>
            {
                new CardEffect { key = CardLibrary.KEY_SHIELD, value = 1 },
                new CardEffect { key = "draw", value = 1 }
            },
            keyword = CardKeyword.Instant,
            deckCount = 0,
            level = 1,
            tags = new List<string> { "character" }
        };

        _characterCards[202] = new GameCard
        {
            cardId = 202,
            cardName = "暴动镇压",
            cardType = CardType.Action,
            effects = new List<CardEffect>
            {
                new CardEffect { key = "clear_opponent_shield", value = 1 },
                new CardEffect { key = "grant_shattered", value = 1 }
            },
            deckCount = 0,
            level = 1,
            tags = new List<string> { "character" }
        };

        _characterCards[203] = new GameCard
        {
            cardId = 203,
            cardName = "强制进攻",
            cardType = CardType.Action,
            effects = new List<CardEffect>
            {
                new CardEffect { key = CardLibrary.KEY_PHYSICAL_DAMAGE, value = 2 }
            },
            mustPlayFirst = true,
            deckCount = 0,
            level = 1,
            tags = new List<string> { "character" }
        };

        _characterCards[204] = new GameCard
        {
            cardId = 204,
            cardName = "个人武装",
            cardType = CardType.Skill,
            effects = new List<CardEffect>
            {
                new CardEffect { key = "double_physical_damage", value = 1 }
            },
            deckCount = 0,
            level = 2,
            tags = new List<string> { "character" }
        };

        _characterCards[205] = new GameCard
        {
            cardId = 205,
            cardName = "群殴",
            cardType = CardType.Action,
            effects = new List<CardEffect>
            {
                new CardEffect { key = "add_card_to_hand", value = 1 }
            },
            keyword = CardKeyword.Stance,
            keywordParam = "3",
            deckCount = 0,
            level = 1,
            tags = new List<string> { "character" }
        };

        _characterCards[206] = new GameCard
        {
            cardId = 206,
            cardName = "通缉",
            cardType = CardType.Skill,
            effects = new List<CardEffect>(),
            grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWanted() },
            deckCount = 0,
            level = 1,
            tags = new List<string> { "character" }
        };

        _characterCards[207] = new GameCard
        {
            cardId = 207,
            cardName = "允许交火",
            cardType = CardType.Skill,
            effects = new List<CardEffect>(),
            grantBuffs = new List<PlayerBuff> { BuffDefs.CreateRiotSuppression() },
            deckCount = 0,
            level = 3,
            tags = new List<string> { "character" }
        };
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

    public static GameCard GetCharacterCardById(int cardId)
    {
        EnsureInitialized();
        _characterCards.TryGetValue(cardId, out var card);
        return card;
    }

    public static bool IsCharacterCard(int cardId)
    {
        EnsureInitialized();
        return _characterCards.ContainsKey(cardId);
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
