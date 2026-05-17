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

    public static List<GameCard> GetDefaultCards()
    {
        if (_defaultCards != null) return _defaultCards;

        _defaultCards = new List<GameCard>
        {
            new GameCard { cardId = 1, cardName = "欧拉", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 6 },
            new GameCard { cardId = 2, cardName = "奥术飞弹", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 2 } }, deckCount = 6 },
            new GameCard { cardId = 3, cardName = "木大", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Response, keywordParam = "action", deckCount = 4 },
            new GameCard { cardId = 4, cardName = "一闪", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, keyword = CardKeyword.Instant, deckCount = 4 },
            new GameCard { cardId = 5, cardName = "擂响战鼓", cardType = CardType.Skill, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateWarDrum() }, deckCount = 2 },
            new GameCard { cardId = 6, cardName = "悬壶", cardType = CardType.Spell, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreatePoison(2) }, grantBuffsToOpponent = true, deckCount = 2 },
            new GameCard { cardId = 7, cardName = "不动如山", cardType = CardType.Action, effects = new List<CardEffect>(), grantBuffs = new List<PlayerBuff> { BuffDefs.CreateShield(2) }, deckCount = 2 },
            new GameCard { cardId = 8, cardName = "唯物之光", cardType = CardType.Spell, effects = new List<CardEffect>(), keyword = CardKeyword.Field, keywordParam = "spell", deckCount = 1 },
            new GameCard { cardId = 9, cardName = "净化", cardType = CardType.Action, effects = new List<CardEffect>(), keyword = CardKeyword.Choice, choiceOptions = new List<ChoiceOption> { new ChoiceOption { description = "消除自身所有效果", effects = new List<CardEffect> { new CardEffect { key = "clear_self_buffs", value = 1 } } }, new ChoiceOption { description = "消除对方所有效果", effects = new List<CardEffect> { new CardEffect { key = "clear_opponent_buffs", value = 1 } } }, new ChoiceOption { description = "消除场地", effects = new List<CardEffect> { new CardEffect { key = "clear_field", value = 1 } } } }, deckCount = 2 },
            new GameCard { cardId = 10, cardName = "偷袭", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }, keyword = CardKeyword.Enhance, enhanceCondition = "no_damage_last_turn", enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 } }, deckCount = 2 },
        };

        return _defaultCards;
    }

    public static GameCard GetCardById(int cardId)
    {
        foreach (var card in GetDefaultCards())
        {
            if (card.cardId == cardId) return card;
        }
        return null;
    }

    public static bool HasKeyword(GameCard card, CardKeyword kw)
    {
        return card != null && card.keyword == kw;
    }

    public static List<GameCard> CreateShuffledDeck()
    {
        var library = GetDefaultCards();
        var deck = new List<GameCard>();
        foreach (var card in library)
        {
            int count = card.deckCount > 0 ? card.deckCount : 1;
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
