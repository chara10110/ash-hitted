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
    public static readonly string KEY_FORESEE_FUTURE = "foresee_future";

    private static List<GameCard> _defaultCards;
    private static Dictionary<int, GameCard> _cardById;

    public static List<GameCard> GetDefaultCards()
    {
        if (_defaultCards != null) return _defaultCards;

        _defaultCards = new List<GameCard>
        {
            // level = 1: 开局即可使用  |  level = 2: 第二局势(MidGame)后可用  |  level = 3: 第三局势(LateGame)后可用
            new GameCard { cardId = 1, cardName = "冲击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Enhance, enhanceCondition = "each_played", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 8, level = 1 },
            new GameCard { cardId = 2, cardName = "础-飞砂", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 2 } }, deckCount = 6, level = 1, tags = new List<string> { "basic" } },
            new GameCard { cardId = 3, cardName = "击溃", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "action", responseNullifies = true, deckCount = 3, level = 2 },
            new GameCard { cardId = 4, cardName = "无光之途", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "unresponsive", value = 1 }, new CardEffect { key = KEY_TRUE_DAMAGE, value = 1 }, new CardEffect { key = "draw", value = 1 } }, keyword = CardKeyword.Instant, deckCount = 3, level = 1 },
            new GameCard { cardId = 5, cardName = "烈阳血脉", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateBloodline() }, keyword = CardKeyword.Cancel, cancelCondition = "phase2_first_own_turn", deckCount = 1, level = 2 },
            new GameCard { cardId = 6, cardName = "础-浸染", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(3) }, grantBuffsToOpponent = true, keyword = CardKeyword.Cancel, cancelCondition = "prev_was_spell", deckCount = 2, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 7, cardName = "不动如山", cardType = CardType.Action, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(2) }, deckCount = 2, level = 1, tags = new List<string> { "shield" } },
            new GameCard { cardId = 8, cardName = "唯物之光", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "spell", deckCount = 1, level = 2, tags = new List<string> { "field" } },
            new GameCard { cardId = 9, cardName = "净化", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "消除自身所有效果", effects = new List<CardEffect> { new CardEffect { key = "clear_self_buffs", value = 1 } } }, new ChoiceOption { description = "消除对方所有效果", effects = new List<CardEffect> { new CardEffect { key = "clear_opponent_buffs", value = 1 } } }, new ChoiceOption { description = "消除场地", effects = new List<CardEffect> { new CardEffect { key = "clear_field", value = 1 } } } }, deckCount = 3, level = 1 },
            new GameCard { cardId = 10, cardName = "瞬息之间", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Instant | CardKeyword.Enhance, enhanceCondition = "no_damage_last_turn", enhanceEffects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 10 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 11, cardName = "放倒", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "spell", responseNullifies = true, deckCount = 3, level = 2 },
            new GameCard { cardId = 12, cardName = "UT", cardType = CardType.Skill, keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "双方造成的物理和法术伤害加一", effects = new List<CardEffect> { new CardEffect { key = "set_field_damage", value = 1 } } }, new ChoiceOption { description = "双方造成的物理和法术伤害减一", effects = new List<CardEffect> { new CardEffect { key = "set_field_damage", value = -1 } } } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 13, cardName = "白金之星", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePlatinum() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 14, cardName = "集结令", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "discard_and_add_ora", value = 2 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 15, cardName = "流醉拳", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "reveal_and_filter", value = 5 } }, keyword = CardKeyword.Instant, deckCount = 1, level = 1 },
            new GameCard { cardId = 16, cardName = "枪口消音器", cardType = CardType.Skill, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateSilencer() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 17, cardName = "九日凌空", cardType = CardType.Skill, keyword = CardKeyword.Choice, effects = new List<CardEffect> { new CardEffect { key = "unresponsive", value = 1 } }, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "对对手造成2点真伤", effects = new List<CardEffect> { new CardEffect { key = KEY_TRUE_DAMAGE, value = 2 } } }, new ChoiceOption { description = "自身回复2点生命", effects = new List<CardEffect> { new CardEffect { key = KEY_HEAL, value = 2 } } } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 18, cardName = "烈阳之子", cardType = CardType.Skill, keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "回合开始时, 对手损失1点生命", effects = new List<CardEffect> { new CardEffect { key = "set_field_effect", value = 0 } } }, new ChoiceOption { description = "回合结束时, 自身回复1点生命", effects = new List<CardEffect> { new CardEffect { key = "set_field_effect", value = 1 } } } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 19, cardName = "肃穆", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_HEAL, value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, deckCount = 1, level = 1, tags = new List<string> { "shield" } },

            new GameCard { cardId = 21, cardName = "日升之屋", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "rising_sun", value = 1 } }, deckCount = 1, level = 3 },
            new GameCard { cardId = 22, cardName = "焦土郑策", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 2 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateScorchedEarth() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 23, cardName = "燃烧契约", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 3 }, new CardEffect { key = "draw", value = 2 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 24, cardName = "舍吾皮肉", cardType = CardType.Action, keyword = CardKeyword.Instant, effects = new List<CardEffect> { new CardEffect { key = "unresponsive", value = 1 }, new CardEffect { key = "self_hp_loss", value = 2 } }, deckCount = 2, level = 1 },
            new GameCard { cardId = 25, cardName = "断汝筋骨", cardType = CardType.Action, keyword = CardKeyword.Instant, effects = new List<CardEffect> { new CardEffect { key = "discard_and_check_instant", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 26, cardName = "枪火击溃", cardType = CardType.Action, keyword = CardKeyword.Return, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 0, level = 2 },
            new GameCard { cardId = 27, cardName = "抵近射击", cardType = CardType.Action, keyword = CardKeyword.Instant, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 1 }, new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 3 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 28, cardName = "叩响地狱之门", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 3 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateObsession() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 29, cardName = "今晚的康桥", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "skill", deckCount = 1, level = 2, tags = new List<string> { "field" } },
            new GameCard { cardId = 30, cardName = "哲学六边形", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "action", deckCount = 1, level = 2, tags = new List<string> { "field" } },
            new GameCard { cardId = 31, cardName = "鲁莽", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 4 } }, mustPlayFirst = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 32, cardName = "我这把刀可是涂了毒的", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(4) }, grantBuffsToOpponent = true, deckCount = 1, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 33, cardName = "让我看看", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWeakness() }, grantBuffsToOpponent = true, deckCount = 1, level = 2 },
            new GameCard { cardId = 34, cardName = "终天的闭幕曲", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateConclude() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 35, cardName = "排热引导", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 5 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(2) }, deckCount = 1, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 36, cardName = "The World!", cardType = CardType.Special, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 }, new CardEffect { key = "extra_play", value = 2 }, new CardEffect { key = "unresponsive", value = 1 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 37, cardName = "开摆", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateChaos(), BuffDefs.CreateWaveOff() }, deckCount = 0, level = 1 },
            new GameCard { cardId = 38, cardName = "高速神言", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateChaos(), BuffDefs.CreateSpeed() }, deckCount = 0, level = 1 },
            new GameCard { cardId = 39, cardName = "过载", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "draw_to_hand_limit", value = 1 } }, keyword = CardKeyword.Instant | CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 3 },
            new GameCard { cardId = 40, cardName = "础-坚冰", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Return, deckCount = 2, level = 1, tags = new List<string> { "basic", "shield" } },
            new GameCard { cardId = 41, cardName = "回环连击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Return | CardKeyword.Cancel, cancelCondition = "damage_dealt", deckCount = 2, level = 1 },
            new GameCard { cardId = 42, cardName = "燃烧指节", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "cards_played_damage", value = 2 } }, keyword = CardKeyword.Cancel, cancelCondition = "played_two_cards", deckCount = 1, level = 3 },
            new GameCard { cardId = 43, cardName = "“跨越边界”", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "self_hp_loss", value = 1 }, new CardEffect { key = "draw", value = 1 } }, keyword = CardKeyword.Cancel, cancelCondition = "last_responded", deckCount = 2, level = 1 },
            new GameCard { cardId = 44, cardName = "蜃景", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "shield_equal_opponent_poison", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 1, level = 1, tags = new List<string> { "poison", "shield" } },
            new GameCard { cardId = 45, cardName = "涂毒", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoisonCoat() }, deckCount = 1, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 46, cardName = "虫之呼吸", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateInsectBreath() }, deckCount = 1, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 47, cardName = "础-阵风", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "discard_opponent_hand_select", value = 1 } }, keyword = CardKeyword.Instant, deckCount = 1, level = 1, tags = new List<string> { "basic" } },
            new GameCard { cardId = 48, cardName = "布阵", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Return, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, deckCount = 1, level = 1, tags = new List<string> { "shield" } },
            new GameCard { cardId = 49, cardName = "“切勿回首”", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "discard_count_damage", value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "discard_count_gte_8", enhanceEffects = new List<CardEffect> { new CardEffect { key = "reveal_opponent_card", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 50, cardName = "大沉默术", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "skill", responseNullifies = true, deckCount = 2, level = 2 },
            new GameCard { cardId = 51, cardName = "哈", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "opponent_damaged_you_last_turn", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 52, cardName = "寸劲", cardType = CardType.Action, effects = new List<CardEffect>(), deckCount = 1, level = 1 },
            new GameCard { cardId = 53, cardName = "路边的压路机", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "hp_difference", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 54, cardName = "乌鸦坐飞机", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "skill_cards_played_this_game", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 55, cardName = "蛊爆", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "resolve_opponent_poison", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 2, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 56, cardName = "闪电袭击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 3 } }, keyword = CardKeyword.Response, keywordParam = "card_draw", responseNullifies = false, responseOnly = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 57, cardName = "恩李格码", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "draw_until_match_opponent", value = 1 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 58, cardName = "尽在掌握", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "reveal_all_opponent_cards", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateForbiddenCounter() }, grantBuffsToOpponent = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 59, cardName = "祛除", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "replace_opponent_card", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 60, cardName = "残烛", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "self_magic_damage_if_only_card", value = 1 } }, deckCount = 0, level = 1 },
            new GameCard { cardId = 61, cardName = "睿见墟谋", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "行动", effects = new List<CardEffect>() }, new ChoiceOption { description = "法术", effects = new List<CardEffect>() }, new ChoiceOption { description = "技能", effects = new List<CardEffect>() } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 62, cardName = "计划妥当", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "revealed_count_true_damage", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 63, cardName = "万事俱备", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateEndBuff() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 64, cardName = "位面延拓", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "discard_all_draw_equal", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateMapping() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 65, cardName = "保护费", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "heal_opponent", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(4) }, deckCount = 1, level = 1, tags = new List<string> { "shield" } },
            new GameCard { cardId = 66, cardName = "冥河信标", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateNetherLamp() }, deckCount = 1, level = 2 },
            new GameCard { cardId = 68, cardName = "极限火花", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 5 } }, deckCount = 1, level = 2 },
            new GameCard { cardId = 69, cardName = "A级记忆删除", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 70, cardName = "惊鸿之舞", cardType = CardType.Special, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateStartlingDance() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 71, cardName = "回溯", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "projection_magic", value = 1 } }, deckCount = 2, level = 2 },
            new GameCard { cardId = 72, cardName = "无限剑制", cardType = CardType.Special, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateUnlimitedBladeWorks() }, deckCount = 1, level = 3 },
            new GameCard { cardId = 73, cardName = "吟唱", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "add_basic_spells_to_hand", value = 1 } }, keyword = CardKeyword.Instant, deckCount = 1, level = 2 },
            new GameCard { cardId = 74, cardName = "篆刻", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateEngrave() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 75, cardName = "构筑", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "add_arcane_missiles_equal_to_spells", value = 1 } }, deckCount = 2, level = 2 },
            new GameCard { cardId = 76, cardName = "回流", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateBackflow() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 77, cardName = "六根清净斩", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 3 } }, keyword = CardKeyword.Response, keywordParam = "cancel_damage_5", responseNullifies = true, deckCount = 1, level = 1 },
            new GameCard { cardId = 78, cardName = "斩杀", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "execute_threshold", value = 10 } }, deckCount = 1, level = 3 },
            new GameCard { cardId = 79, cardName = "看破", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, keyword = CardKeyword.Response, keywordParam = "phys_damage_gte_3", responseNullifies = false, deckCount = 2, level = 1, tags = new List<string> { "shield" } },

            new GameCard { cardId = 81, cardName = "灼痕", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Instant | CardKeyword.Enhance, enhanceCondition = "scorch_in_discard_less_than_half", enhanceEffects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 81 } }, deckCount = 2, level = 3 },
            new GameCard { cardId = 82, cardName = "墨染", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance | CardKeyword.Cancel, enhanceCondition = "other_hand_cards", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, cancelCondition = "hand_count_gte_5", deckCount = 1, level = 1 },
            new GameCard { cardId = 83, cardName = "闻世", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWorldHear() }, deckCount = 1, level = 2 },
            new GameCard { cardId = 84, cardName = "听桥", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Response, keywordParam = "opponent_deals_damage", responseNullifies = false, deckCount = 2, level = 1 },
            new GameCard { cardId = 85, cardName = "斩断", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Response, keywordParam = "card_grants_buff", responseNullifies = true, deckCount = 2, level = 1 },
            new GameCard { cardId = 86, cardName = "霍格沃兹毕业证", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 2 },
            new GameCard { cardId = 87, cardName = "喀秋莎", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Stance, keywordParam = "5", deckCount = 2, level = 1 },
            new GameCard { cardId = 88, cardName = "紫烟", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 2, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 89, cardName = "宁海食堂", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, keyword = CardKeyword.Enhance, enhanceCondition = "field_exists", deckCount = 1, level = 1, tags = new List<string> { "poison" } },

            new GameCard { cardId = 91, cardName = "恼羞成怒", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Instant | CardKeyword.Enhance, enhanceCondition = "last_responded", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 1, level = 1 },
            new GameCard { cardId = 92, cardName = "嗜血", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 2, level = 2, tags = new List<string> { "poison" } },
            new GameCard { cardId = 93, cardName = "催化剂", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Return, deckCount = 1, level = 2, tags = new List<string> { "poison" } },
            new GameCard { cardId = 94, cardName = "日蚀", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 1 },
            new GameCard { cardId = 95, cardName = "落进下石", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Instant | CardKeyword.Choice | CardKeyword.Stance, keywordParam = "4", choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "将一张涂毒置入手牌", effects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 45 } } }, new ChoiceOption { description = "将一张虫呼置入手牌", effects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 46 } } } }, deckCount = 1, level = 3, tags = new List<string> { "poison" } },
            new GameCard { cardId = 96, cardName = "附骨缠身", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 1, level = 3, tags = new List<string> { "poison" } },
            new GameCard { cardId = 97, cardName = "索命", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Return | CardKeyword.Instant | CardKeyword.Enhance, enhanceCondition = "opponent_poison_count", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, deckCount = 1, level = 3, tags = new List<string> { "poison" } },
            new GameCard { cardId = 98, cardName = "无畏", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "8", deckCount = 1, level = 1 },
            new GameCard { cardId = 99, cardName = "怪力", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Instant, deckCount = 2, level = 1 },
            new GameCard { cardId = 100, cardName = "恶即斩", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 4 } }, keyword = CardKeyword.Cancel, cancelCondition = "action_played_this_turn", deckCount = 2, level = 2 },
            new GameCard { cardId = 101, cardName = "山神守护", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 1, level = 3 },
            new GameCard { cardId = 102, cardName = "见切", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Cancel | CardKeyword.Enhance, cancelCondition = "damage_dealt", enhanceCondition = "damage_dealt", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 2, level = 1 },
            new GameCard { cardId = 103, cardName = "连闪", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 1, level = 1 },
            new GameCard { cardId = 104, cardName = "心剑乱舞", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 3 },
            new GameCard { cardId = 105, cardName = "连续拳", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Cancel | CardKeyword.Enhance, cancelCondition = "played_ora_this_turn", enhanceCondition = "discard_has_two_ora", enhanceEffects = new List<CardEffect>(), deckCount = 1, level = 2 },
            new GameCard { cardId = 106, cardName = "弥漫之毒", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "deck_select", value = 3 } }, keyword = CardKeyword.Instant, keywordParam = "poison", grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(1) }, grantBuffsToOpponent = true, deckCount = 1, level = 1, tags = new List<string> { "poison" } },
            new GameCard { cardId = 107, cardName = "开疆拓土", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "deck_select", value = 3 } }, keywordParam = "field", deckCount = 1, level = 1 },
            new GameCard { cardId = 108, cardName = "明心", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateMingXin() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 109, cardName = "预见未来", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_FORESEE_FUTURE, value = 1 } }, deckCount = 2, level = 2 },
            new GameCard { cardId = 110, cardName = "星流", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "0", deckCount = 1, level = 2 },
            new GameCard { cardId = 111, cardName = "月崩", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "12", deckCount = 1, level = 3 },
            new GameCard { cardId = 112, cardName = "斩机 圆武", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "random_discard_skills", value = 3 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, deckCount = 1, level = 1, tags = new List<string> { "shield" } },
            new GameCard { cardId = 113, cardName = "斩机 西格玛", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Cancel, cancelCondition = "has_shield", deckCount = 1, level = 1 },
            new GameCard { cardId = 114, cardName = "接化发", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 1 },
            new GameCard { cardId = 115, cardName = "看我装唐阴你一手", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateSuperTang() }, deckCount = 1, level = 1 },
            new GameCard { cardId = 116, cardName = "生生不息", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 1 },
            new GameCard { cardId = 117, cardName = "赖着不死", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Field, deckCount = 0, level = 3, tags = new List<string> { "field" } },
            new GameCard { cardId = 118, cardName = "向死而生", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Response | CardKeyword.Stance, keywordParam = "would_die", responseOnly = true, responseNullifies = false, deckCount = 0, level = 3 },
            new GameCard { cardId = 119, cardName = "寒冰剑", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 1, level = 1 },
            new GameCard { cardId = 120, cardName = "凋零之森", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Field, deckCount = 1, level = 3, tags = new List<string> { "field" } },
            new GameCard { cardId = 121, cardName = "破渊", cardType = CardType.Action, effects = new List<CardEffect>(), mustPlayLast = true, deckCount = 0, level = 3 },
            new GameCard { cardId = 122, cardName = "超级爆爆回", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Response, keywordParam = "spell", responseNullifies = true, deckCount = 1, level = 3 },
            new GameCard { cardId = 123, cardName = "超级炎炎舞", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 }, new CardEffect { key = KEY_MAGIC_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "damage_instances_per_two", enhanceEffects = new List<CardEffect>(), deckCount = 1, level = 3 },
            new GameCard { cardId = 124, cardName = "D4C 爱之列车", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Field, deckCount = 0, level = 1, tags = new List<string> { "field" } },
            new GameCard { cardId = 125, cardName = "无量空处", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 1, level = 2 },
            new GameCard { cardId = 126, cardName = "注视未来", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "draw_level_3", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, deckCount = 2, level = 1, tags = new List<string> { "shield" } },
            new GameCard { cardId = 127, cardName = "赤血操术", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Choice | CardKeyword.Enhance, enhanceCondition = "hp_less_than_10", choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "将一张赤鳞跃动置入手牌", effects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 128 } } }, new ChoiceOption { description = "将一张穿血置入手牌", effects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 129 } } } }, deckCount = 1, level = 3 },
            new GameCard { cardId = 128, cardName = "赤鳞跃动", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "heal_lost_hp_fraction", value = 5 } }, deckCount = 0, level = 3 },
            new GameCard { cardId = 129, cardName = "穿血", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "opponent_hp_fraction_damage", value = 4 } }, deckCount = 0, level = 3 },
            new GameCard { cardId = 130, cardName = "警戒线", cardType = CardType.Skill, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "skill", deckCount = 0, level = 1, tags = new List<string> { "field", "character", "shield" } },
            new GameCard { cardId = 131, cardName = "听风之盾", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(1) }, keyword = CardKeyword.Instant, deckCount = 0, level = 1, tags = new List<string> { "shield", "character" } },
            new GameCard { cardId = 132, cardName = "暴动镇压", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "clear_opponent_shield", value = 1 }, new CardEffect { key = "grant_shattered", value = 1 } }, deckCount = 0, level = 1, tags = new List<string> { "shield", "character" } },
            new GameCard { cardId = 133, cardName = "强制进攻", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 134, cardName = "个人武装", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "double_physical_damage", value = 1 } }, deckCount = 0, level = 2, tags = new List<string> { "character" } },
            new GameCard { cardId = 135, cardName = "群殴", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "add_card_to_hand", value = 1 } }, keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 0, level = 2, tags = new List<string> { "character" } },
            new GameCard { cardId = 136, cardName = "通缉", cardType = CardType.Action, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWanted() }, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 137, cardName = "允许交火", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateRiotSuppression() }, deckCount = 0, level = 3, tags = new List<string> { "character" } },
            new GameCard { cardId = 138, cardName = "永不偏航", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateLucky() }, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 139, cardName = "时之暗侧", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "retrieve_same_name_from_discard", value = 1 } }, deckCount = 0, level = 2, tags = new List<string> { "character" } },
            new GameCard { cardId = 140, cardName = "属于我的时间！", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 141, cardName = "生死界限", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = "restore_to_turn_end_hp", value = 1 } }, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 142, cardName = "逆时空", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "3", deckCount = 0, level = 1 },
            new GameCard { cardId = 143, cardName = "轮回不止", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "retrieve_rewind_from_discard", value = 1 } }, keyword = CardKeyword.Return, deckCount = 0, level = 3 },
            new GameCard { cardId = 144, cardName = "无所遁形", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateOmniscient() }, deckCount = 0, level = 1, tags = new List<string> { "mentions_reveal" } },
            new GameCard { cardId = 145, cardName = "预谋", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "reveal_all_opponent_cards", value = 1 } }, keyword = CardKeyword.Response, keywordParam = "premeditation", responseNullifies = true, deckCount = 0, level = 1, tags = new List<string> { "mentions_reveal" } },
            new GameCard { cardId = 146, cardName = "内循环", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "4", deckCount = 1, level = 2 },
            new GameCard { cardId = 147, cardName = "观测未来", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 } }, keyword = CardKeyword.Instant | CardKeyword.Divination, keywordParam = "3", deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 148, cardName = "不存在的时空", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "kezhi_retrieve_divination_card", value = 1 } }, keyword = CardKeyword.Instant | CardKeyword.Return, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 149, cardName = "多重时空之刺", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 4 } }, keyword = CardKeyword.None, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 150, cardName = "避凶", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = "kezhi_place_on_deck_top", value = 1 } }, keyword = CardKeyword.Instant, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 151, cardName = "时之彼岸", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 1 }, new CardEffect { key = "kezhi_enable_level3", value = 1 } }, keyword = CardKeyword.Instant, deckCount = 0, level = 1, tags = new List<string> { "character" } },
            new GameCard { cardId = 152, cardName = "漫游时空", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "5", deckCount = 0, level = 2, tags = new List<string> { "character" } },
            new GameCard { cardId = 153, cardName = "斜阳余晖", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_TRUE_DAMAGE, value = 1 }, new CardEffect { key = KEY_HEAL, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "total_divination_count", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_TRUE_DAMAGE, value = 1 } }, deckCount = 0, level = 3, tags = new List<string> { "character" } },
            new GameCard { cardId = 154, cardName = "纵横时之交错", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = "draw", value = 5 } }, keyword = CardKeyword.Divination, keywordParam = "8", deckCount = 0, level = 3, tags = new List<string> { "character" } },
            new GameCard { cardId = 155, cardName = "徘徊", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Response, responseNullifies = false, deckCount = 1, level = 2 },
            new GameCard { cardId = 156, cardName = "冥河横渡", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateLiving() }, keyword = CardKeyword.Field, deckCount = 1, level = 2, tags = new List<string> { "field" } },
            new GameCard { cardId = 157, cardName = "命数贷款", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Stance, keywordParam = "8", deckCount = 1, level = 1 },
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

    public static int ParseKeywordParamInt(GameCard card, CardKeyword kw)
    {
        if (card == null || string.IsNullOrEmpty(card.keywordParam)) return 0;
        if (!card.keyword.HasFlag(kw)) return 0;
        if (int.TryParse(card.keywordParam, out int val)) return val;
        return 0;
    }

    public static bool IsPoisonCard(GameCard card)
    {
        return card != null && card.HasTag("poison");
    }

    public static bool IsShieldCard(GameCard card)
    {
        return card != null && card.HasTag("shield");
    }

    public static bool IsBasicSpell(GameCard card)
    {
        return card != null && card.HasTag("basic");
    }
}
