using System;
using System.Collections.Generic;

[Serializable]
public class ClientCardInfo
{
    public int cardId;
    public string cardName;
    public int cardType;
    public List<CardEffect> effects;
}

[Serializable]
public class ClientPlayerState
{
    public int playerId;
    public string playerName;
    public int score;
    public int handCardCount;
    public List<int> handCardIds;
    public int discardPileCount;
    public int playCount;
    public int damageTakenLastTurn;
    public List<PlayerBuff> buffs;
}

[Serializable]
public class ClientGameState
{
    public int gameId;
    public int phase;
    public int currentTurnPlayerId;
    public int firstPlayerId;
    public int sharedDrawPileCount;
    public ClientPlayerState playerA;
    public ClientPlayerState playerB;
    public int fieldCardId;

    public ClientPlayerState GetMe(int myPlayerId)
    {
        if (playerA != null && playerA.playerId == myPlayerId) return playerA;
        if (playerB != null && playerB.playerId == myPlayerId) return playerB;
        return null;
    }

    public ClientPlayerState GetOpponent(int myPlayerId)
    {
        if (playerA != null && playerA.playerId == myPlayerId) return playerB;
        if (playerB != null && playerB.playerId == myPlayerId) return playerA;
        return null;
    }

    public bool IsMyTurn(int myPlayerId)
    {
        return currentTurnPlayerId == myPlayerId;
    }
}

[Serializable]
public class InitialDrawInfo
{
    public int gameId;
    public List<ClientCardInfo> cards;
    public int firstPlayerId;
}

[Serializable]
public class TurnStartInfo
{
    public int turnPlayerId;
    public int playCount;
    public string stateJson;
}

[Serializable]
public class ConfirmRequestInfo
{
    public int playedByPlayerId;
    public string playedByPlayerName;
    public ClientCardInfo card;
    public bool canRespond;
}

[Serializable]
public class ResolveInfo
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
}

[Serializable]
public class GameEndInfo
{
    public int winnerPlayerId;
    public string winnerPlayerName;
    public int playerAScore;
    public int playerBScore;
}

[Serializable]
public class ClientChoiceOption
{
    public string description;
    public List<CardEffect> effects;
}

[Serializable]
public class ChoiceRequestInfo
{
    public int cardId;
    public string cardName;
    public int cardType;
    public List<ClientChoiceOption> options;
}
