using System;
using System.Collections.Generic;

[Serializable]
public enum CardType
{
    Action,
    Spell,
    Skill,
    Special
}

[Serializable]
public class CardEffect
{
    public string key;
    public int value;
}

[Serializable]
public class GameCard
{
    public int cardId;
    public string cardName;
    public CardType cardType;
    public List<CardEffect> effects;

    public int GetEffectValue(string key)
    {
        if (effects == null) return 0;
        foreach (var e in effects)
        {
            if (e.key == key) return e.value;
        }
        return 0;
    }

    public bool HasEffect(string key)
    {
        if (effects == null) return false;
        foreach (var e in effects)
        {
            if (e.key == key) return true;
        }
        return false;
    }
}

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
            new GameCard { cardId = 1, cardName = "斩击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 3 } } },
            new GameCard { cardId = 2, cardName = "火球术", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 5 } } },
            new GameCard { cardId = 3, cardName = "暗影步", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = KEY_TRUE_DAMAGE, value = 2 } } },
            new GameCard { cardId = 4, cardName = "淬毒匕首", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 }, new CardEffect { key = KEY_POISON, value = 2 } } },
            new GameCard { cardId = 5, cardName = "圣光术", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_HEAL, value = 3 } } },
            new GameCard { cardId = 6, cardName = "石肤术", cardType = CardType.Skill, effects = new List<CardEffect> { new CardEffect { key = KEY_SHIELD, value = 2 } } },
            new GameCard { cardId = 7, cardName = "生命虹吸", cardType = CardType.Special, effects = new List<CardEffect> { new CardEffect { key = KEY_HP_LOSS, value = 2 }, new CardEffect { key = KEY_HEAL, value = 2 } } },
            new GameCard { cardId = 8, cardName = "多重打击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 2 }, new CardEffect { key = KEY_MAGIC_DAMAGE, value = 2 } } },
            new GameCard { cardId = 9, cardName = "诅咒", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_HP_LOSS, value = 3 } } },
            new GameCard { cardId = 10, cardName = "神圣护盾", cardType = CardType.Special, effects = new List<CardEffect> { new CardEffect { key = KEY_SHIELD, value = 3 }, new CardEffect { key = KEY_HEAL, value = 2 } } },
            new GameCard { cardId = 11, cardName = "暗影箭", cardType = CardType.Spell, effects = new List<CardEffect> { new CardEffect { key = KEY_MAGIC_DAMAGE, value = 4 }, new CardEffect { key = KEY_POISON, value = 1 } } },
            new GameCard { cardId = 12, cardName = "猛击", cardType = CardType.Action, effects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 4 } } },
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

    public static List<GameCard> CreateShuffledDeck()
    {
        var library = GetDefaultCards();
        var deck = new List<GameCard>();
        for (int copy = 0; copy < 3; copy++)
        {
            foreach (var card in library)
            {
                deck.Add(new GameCard { cardId = card.cardId, cardName = card.cardName, cardType = card.cardType, effects = card.effects });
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
}
