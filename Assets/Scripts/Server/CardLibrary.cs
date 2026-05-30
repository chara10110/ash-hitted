using System;
using System.Collections.Generic;

public static class CardLibrary
{
    public static readonly string KEY_PHYSICAL_DAMAGE = "physical_damage";
    public static readonly string KEY_MAGIC_DAMAGE = "magic_damage";
    public static readonly string KEY_TRUE_DAMAGE = "true_damage";
    public static readonly string KEY_POISON = "poison";
    public static readonly string KEY_SHIELD = "shield";
    public static readonly string KEY_HEAL = "heal";
    public static readonly string KEY_HP_LOSS = "hp_loss";

    private static List<GameCard> _defaultCards;
    private static Dictionary<int, GameCard> _cardById;

    public static List<GameCard> GetDefaultCards()
    {
        if (_defaultCards != null) return _defaultCards;

        _defaultCards = new List<GameCard>
        {
            // level = 1: 开局即可使用  |  level = 2: 第二局势(MidGame)后可用  |  level = 3: 第三局势(LateGame)后可用
            new GameCard { cardId = 1, cardName = "欧拉", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Enhance, enhanceCondition = "each_played", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, deckCount = 8, level = 1 },
            new GameCard { cardId = 2, cardName = "奥术飞弹", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 2 } }, deckCount = 6, level = 1 },
            new GameCard { cardId = 3, cardName = "木大", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "action", deckCount = 3, level = 2 },
            new GameCard { cardId = 4, cardName = "一闪", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Instant, deckCount = 3, level = 1 },
            new GameCard { cardId = 5, cardName = "擂响战鼓", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWarDrum() }, deckCount = 1, level = 2 },
            new GameCard { cardId = 6, cardName = "悬壶", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(2) }, grantBuffsToOpponent = true, deckCount = 2, level = 1 },
            new GameCard { cardId = 7, cardName = "不动如山", cardType = CardType.Action, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(2) }, deckCount = 2, level = 1 },
            new GameCard { cardId = 8, cardName = "唯物之光", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "spell", deckCount = 1, level = 2 },
            new GameCard { cardId = 9, cardName = "净化", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "消除自身所有效果", effects = new List<CardEffect> { new CardEffect { key = "clear_self_buffs", value = 1 } } }, new ChoiceOption { description = "消除对方所有效果", effects = new List<CardEffect> { new CardEffect { key = "clear_opponent_buffs", value = 1 } } }, new ChoiceOption { description = "消除场地", effects = new List<CardEffect> { new CardEffect { key = "clear_field", value = 1 } } } }, deckCount = 3, level = 1 },
            new GameCard { cardId = 10, cardName = "偷袭", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "no_damage_last_turn", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 11, cardName = "打断施法", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "spell", deckCount = 3, level = 2 },
            new GameCard { cardId = 12, cardName = "UT", cardType = CardType.Skill, keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "双方造成的物理和法术伤害加一", effects = new List<CardEffect> { new CardEffect { key = "set_field_damage", value = 1 } } }, new ChoiceOption { description = "双方造成的物理和法术伤害减一", effects = new List<CardEffect> { new CardEffect { key = "set_field_damage", value = -1 } } } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 13, cardName = "白金之星", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePlatinum() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 14, cardName = "轻装上阵", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "discard_and_add_ora", value = 2 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 15, cardName = "流醉拳", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "reveal_and_filter", value = 3 } }, keyword = CardKeyword.Instant, deckCount = 1, level = 1 },
            new GameCard { cardId = 16, cardName = "枪口消音器", cardType = CardType.Skill, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateSilencer() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 17, cardName = "九日凌空", cardType = CardType.Skill, keyword = CardKeyword.Choice, effects = new List<CardEffect> { new CardEffect { key = "unresponsive", value = 1 } }, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "对对手造成2点真伤", effects = new List<CardEffect> { new CardEffect { key = KEY_TRUE_DAMAGE, value = 2 } } }, new ChoiceOption { description = "自身回复2点生命", effects = new List<CardEffect> { new CardEffect { key = KEY_HEAL, value = 2 } } } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 18, cardName = "烈阳之子", cardType = CardType.Skill, keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "回合开始时, 对手损失1点生命", effects = new List<CardEffect> { new CardEffect { key = "set_field_effect", value = 0 } } }, new ChoiceOption { description = "回合结束时, 自身回复1点生命", effects = new List<CardEffect> { new CardEffect { key = "set_field_effect", value = 1 } } } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 19, cardName = "肃穆", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_HEAL, value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, deckCount = 1, level = 1 },
            new GameCard { cardId = 20, cardName = "挥舞自然", cardType = CardType.Spell, keyword = CardKeyword.Instant, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateNature() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 21, cardName = "日升之屋", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "rising_sun", value = 1 } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 22, cardName = "焦土郑策", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 2 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateScorchedEarth() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 23, cardName = "燃烧契约", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 3 }, new CardEffect { key = "draw", value = 2 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 24, cardName = "舍吾皮肉", cardType = CardType.Action, keyword = CardKeyword.Instant, effects = new List<CardEffect> { new CardEffect { key = "unresponsive", value = 1 }, new CardEffect { key = "self_hp_loss", value = 2 } }, deckCount = 2, level = 1 },
            new GameCard { cardId = 25, cardName = "断汝筋骨", cardType = CardType.Action, keyword = CardKeyword.Instant, effects = new List<CardEffect> { new CardEffect { key = "discard_and_check_instant", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 26, cardName = "枪火击溃", cardType = CardType.Action, keyword = CardKeyword.Return, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 0, level = 2 },
            new GameCard { cardId = 27, cardName = "抵近射击", cardType = CardType.Action, keyword = CardKeyword.Instant, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 1 }, new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 3 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 28, cardName = "坚毅不倒", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 3 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateSteadfast() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 29, cardName = "今晚的康桥", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "skill", deckCount = 1, level = 2 },
            new GameCard { cardId = 30, cardName = "哲学六边形", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "action", deckCount = 1, level = 2 },
            new GameCard { cardId = 31, cardName = "鲁莽", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 4 } }, mustPlayFirst = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 32, cardName = "我这把刀可是涂了毒的", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(4) }, grantBuffsToOpponent = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 33, cardName = "让我看看", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWeakness() }, grantBuffsToOpponent = true, deckCount = 1, level = 2 },
            new GameCard { cardId = 34, cardName = "终天的闭幕曲", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateConclude() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 35, cardName = "源石病", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 5 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(2) }, deckCount = 1, level = 1 },
            new GameCard { cardId = 36, cardName = "The World!", cardType = CardType.Special, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 }, new CardEffect { key = "extra_play", value = 2 }, new CardEffect { key = "unresponsive", value = 1 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 37, cardName = "开摆", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateChaos(), BuffDefs.CreateWaveOff() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 38, cardName = "高速神言", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateChaos(), BuffDefs.CreateSpeed() }, deckCount = 0, level = 1 },
            new GameCard { cardId = 39, cardName = "偏差认知", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateFocus() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 40, cardName = "冰汽凝棘", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Return, deckCount = 2, level = 1 },
            new GameCard { cardId = 41, cardName = "回环连击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Return | CardKeyword.Cancel, cancelCondition = "damage_dealt", deckCount = 2, level = 1 },
            new GameCard { cardId = 42, cardName = "燃烧指节", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "cards_played_damage", value = 2 } }, keyword = CardKeyword.Cancel, cancelCondition = "played_two_cards", deckCount = 1, level = 3 },
            new GameCard { cardId = 43, cardName = "PUSH!", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 1 }, new CardEffect { key = "draw", value = 1 } }, keyword = CardKeyword.Cancel, cancelCondition = "last_responded", deckCount = 2, level = 1 },
            new GameCard { cardId = 44, cardName = "蜃景", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "shield_equal_opponent_poison", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 45, cardName = "涂毒", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoisonCoat() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 46, cardName = "虫之呼吸", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateInsectBreath() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 47, cardName = "磨蚀", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "poison_equal_opponent_shield", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 48, cardName = "布阵", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Return, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, deckCount = 1, level = 1 },
            new GameCard { cardId = 49, cardName = "最后的绿宝石水花", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "discard_count_damage", value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "discard_count_gte_4", enhanceEffects = new List<CardEffect> { new CardEffect { key = "reveal_opponent_card", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 50, cardName = "大沉默术", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "skill", deckCount = 2, level = 2 },
            new GameCard { cardId = 51, cardName = "哈", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "opponent_damaged_you_last_turn", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 52, cardName = "寸劲", cardType = CardType.Action, effects = new List<CardEffect>(), deckCount = 1, level = 1 },
            new GameCard { cardId = 53, cardName = "路边的压路机", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "hp_difference", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 54, cardName = "乌鸦坐飞机", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "skill_cards_played_this_game", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 55, cardName = "蛊爆", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "resolve_opponent_poison", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 56, cardName = "闪电袭击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 3 } }, keyword = CardKeyword.Response, keywordParam = "card_draw", responseNullifies = false, responseOnly = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 57, cardName = "恩李格码", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "draw_until_match_opponent", value = 1 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 58, cardName = "紫色隐者", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "reveal_all_opponent_cards", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateForbiddenCounter() }, grantBuffsToOpponent = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 59, cardName = "吔屎啦你", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "replace_opponent_card", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 60, cardName = "李志银的祝福", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "self_magic_damage_if_only_card", value = 1 } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 61, cardName = "睿见墟谋", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "行动", effects = new List<CardEffect>() }, new ChoiceOption { description = "法术", effects = new List<CardEffect>() }, new ChoiceOption { description = "技能", effects = new List<CardEffect>() } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 62, cardName = "计划妥当", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "revealed_count_true_damage", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 63, cardName = "万事俱备", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateEndBuff() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 64, cardName = "火之神神乐", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateFireGod() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 65, cardName = "保护费", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "heal_opponent", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(4) }, deckCount = 1, level = 1 },
            new GameCard { cardId = 66, cardName = "钙质化", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1), BuffDefs.CreateCalcify() }, deckCount = 1, level = 2 },
            new GameCard { cardId = 67, cardName = "狮子之子", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "unresponsive", value = 1 }, new CardEffect { key = KEY_TRUE_DAMAGE, value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 68, cardName = "极限火花", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 5 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 69, cardName = "A级记忆删除", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 70, cardName = "惊鸿之舞", cardType = CardType.Special, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateStartlingDance() }, deckCount = 1, level = 1 },
        };

        _cardById = new Dictionary<int, GameCard>();
        foreach (var card in _defaultCards)
        {
            _cardById[card.cardId] = card;
        }

        return _defaultCards;
    }

    public static GameCard GetCardById(int cardId)
    {
        GetDefaultCards();
        _cardById.TryGetValue(cardId, out var card);
        return card;
    }

    public static bool HasKeyword(GameCard card, CardKeyword kw)
    {
        return card != null && card.keyword.HasFlag(kw);
    }

    public static List<GameCard> CreateShuffledDeck()
    {
        var library = GetDefaultCards();
        var deck = new List<GameCard>();
        foreach (var card in library)
        {
            int count = card.deckCount >= 0 ? card.deckCount : 1;
            for (int i = 0; i < count; i++)
            {
                deck.Add(card.Clone());
            }
        }

        var rng = new System.Random();
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            var temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }
        return deck;
    }

    public static CardType ParseCardTypeFromKeyword(string keyword)
    {
        if (string.IsNullOrEmpty(keyword)) return CardType.Action;
        return keyword.ToLower() switch
        {
            "action" => CardType.Action,
            "spell" => CardType.Spell,
            "skill" => CardType.Skill,
            "special" => CardType.Special,
            _ => CardType.Action
        };
    }
}
