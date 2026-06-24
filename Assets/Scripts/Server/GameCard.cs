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
public enum GameSituation
{
    EarlyGame = 0,
    MidGame = 1,
    LateGame = 2
}

[Serializable]
[Flags]
public enum CardKeyword
{
    None     = 0,
    Response = 1,
    Enhance  = 2,
    Instant  = 4,
    Return   = 8,
    Choice   = 16,
    Field    = 32,
    Cancel   = 64,
    Divination = 128,
    Stance   = 256
}

[Serializable]
public class CardEffect
{
    public string key;
    public int value;
}

[Serializable]
public class ChoiceOption
{
    public string description;
    public List<CardEffect> effects;
}

[Serializable]
public class GameCard
{
    public int cardId;
    public string cardName;
    public CardType cardType;
    public List<CardEffect> effects;
    public CardKeyword keyword;
    public string keywordParam;
    public List<ChoiceOption> choiceOptions;
    public int deckCount = 1;
    public List<PlayerBuff> grantBuffs;
    public bool grantBuffsToOpponent;
    public List<CardEffect> enhanceEffects;
    public string enhanceCondition;
    public string cancelCondition;
    public bool mustPlayFirst;
    public bool mustPlayLast;
    public bool responseNullifies = false;
    public bool responseOnly;
    public int level = 1;
    public List<string> tags;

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

    public bool HasTag(string tag)
    {
        if (tags == null) return false;
        foreach (var t in tags)
        {
            if (t == tag) return true;
        }
        return false;
    }

    public GameCard Clone()
    {
        var clone = new GameCard
        {
            cardId = this.cardId,
            cardName = this.cardName,
            cardType = this.cardType,
            effects = this.effects,
            keyword = this.keyword,
            keywordParam = this.keywordParam,
            choiceOptions = this.choiceOptions,
            deckCount = this.deckCount,
            grantBuffs = this.grantBuffs,
            grantBuffsToOpponent = this.grantBuffsToOpponent,
            enhanceEffects = this.enhanceEffects,
            enhanceCondition = this.enhanceCondition,
            cancelCondition = this.cancelCondition,
            mustPlayFirst = this.mustPlayFirst,
            mustPlayLast = this.mustPlayLast,
            responseNullifies = this.responseNullifies,
            responseOnly = this.responseOnly,
            level = this.level,
            tags = this.tags
        };
        return clone;
    }
}
