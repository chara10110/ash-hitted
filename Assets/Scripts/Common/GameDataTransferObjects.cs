using System;
using System.Collections.Generic;

[Serializable]
public class CardInfo
{
    public int cardId;
    public string cardName;
    public int cardType;
    public int level;
    public List<CardEffect> effects;
}

[Serializable]
public class ConfirmRequestDTO
{
    public int playedByPlayerId;
    public string playedByPlayerName;
    public CardInfo card;
    public bool canRespond;
    public List<int> respondableHandIndices;
}

[Serializable]
public class ResolveDTO
{
    public int cardId;
    public int physicalDamage;
    public int magicDamage;
    public int trueDamage;
    public int poison;
    public int shield;
    public int heal;
    public int hpLoss;
    public int playerAHp;
    public int playerBHp;
    public string stateJson;
    public int pendingDiscardCount;
    public bool pendingProjectionSelect;
    public bool pendingDivination;
    public List<int> divinationCardIds;
    public int divinationX;
    public bool pendingFiftyFifty;
    public List<int> pendingFiftyFiftyCardIds;
    public int pendingFiftyFiftyTargetPlayerId;
    public int revealedCardId;
    public int projectionDisplayCardId;
    public int repeatCount;
    public int repeatDamage;
    public int repeatStartHp;
    public List<int> repeatHitDamages;
    public bool pendingDeckSelect;
    public List<int> deckSelectCardIds;
}

[Serializable]
public class DivinationSelectData
{
    public List<int> keptIndices;
}

[Serializable]
public class FiftyFiftyRevealData
{
    public List<int> keptIndices;
}

[Serializable]
public class FiftyFiftySelectData
{
    public int discardedIndex;
}

[Serializable]
public class DeckSelectData
{
    public int selectedIndex;
}
