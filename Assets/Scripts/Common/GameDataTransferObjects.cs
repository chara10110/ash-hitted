using System;
using System.Collections.Generic;

[Serializable]
public class CardInfo
{
    public int cardId;
    public string cardName;
    public int cardType;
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
    public int playerAScore;
    public int playerBScore;
    public string stateJson;
    public int pendingDiscardCount;
}
