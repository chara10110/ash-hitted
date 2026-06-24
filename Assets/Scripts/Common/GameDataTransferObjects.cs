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
    public int divinationPlayerId;
    public List<int> divinationCardIds;
    public int divinationX;
    public bool pendingOpponentHandSelect;
    public List<int> pendingOpponentHandSelectCardIds;
    public int revealedCardId;
    public int projectionDisplayCardId;
    public int repeatCount;
    public int repeatDamage;
    public int repeatStartHp;
    public List<int> repeatHitDamages;
    public bool pendingDeckSelect;
    public List<int> deckSelectCardIds;
    public int shieldBlocked;
    public List<int> autoDiscardedCardIds;
    public bool isResponseResolve;
}

[Serializable]
public class DivinationSelectData
{
    public List<int> keptIndices;
}

[Serializable]
public class OpponentHandSelectData
{
    public int selectedIndex;
}

[Serializable]
public class DeckSelectData
{
    public int selectedIndex;
}

[Serializable]
public class AIGameStartDTO
{
    public int difficulty;
}

[Serializable]
public class TutorialReadyDTO
{
    public int step;
    public int gameId;
    public string myPlayerName;
    public string opponentPlayerName;
    public string myCharacterId;
    public string opponentCharacterId;
    public int initialHp;
    public int firstPlayerId;
}

[Serializable]
public class EffectStepInfo
{
    public string effectType;
    public string stateJson;
    public int sourcePlayerId;
    public int targetPlayerId;
    public int oldHp;
    public int newHp;
    public int oldHandCount;
    public int newHandCount;
    public int damage;
    public int heal;
    public int drawCount;
    public int cardId;
    public bool isDead;
    public bool isDivination;
}
