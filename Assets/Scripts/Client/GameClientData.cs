using System;
using System.Collections.Generic;

[Serializable]
public class ClientPlayerState
{
    public int playerId;
    public string playerName;
    public string characterId;
    public int hp;
    public int maxHp;
    public int handCardCount;
    public int handCardLimit;
    public List<int> handCardIds;
    public int discardPileCount;
    public List<int> discardPileCardIds;
    public int playCount;
    public int damageTakenLastTurn;
    public bool nullifySpecialThisTurn;
    public bool damageDealtThisTurn;
    public int cardsPlayedThisTurn;
    public int actionCardsPlayedThisTurn;
    public bool playedOraThisTurn;
    public int permanentPhysicalDamageBonus;
    public bool lastPlayedWasResponded;
    public List<PlayerBuff> buffs;
    public List<int> revealedCardIds;
    public List<int> enhanceActiveCardIds;
    public List<int> instantActiveCardIds;
    public int stanceCardId;
    public int stanceTurnsRemaining;
    public int ownTurnsCompleted;
    public bool lastPlayedWasSpell;
}

[Serializable]
public class ClientGameState
{
    public int gameId;
    public int phase;
    public bool pendingDivination;
    public int currentTurnPlayerId;
    public int firstPlayerId;
    public int sharedDrawPileCount;
    public ClientPlayerState playerA;
    public ClientPlayerState playerB;
    public int fieldCardId;
    public string startlingDanceNotification;
    public int currentSituation;
    public int turnNumber;
    public int stanceDiscardCardId;
    public int stanceDiscardPlayerId;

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
    public List<CardInfo> cards;
    public int firstPlayerId;
    public string myPlayerName;
    public string opponentPlayerName;
    public int initialHp;
    public string myCharacterId;
    public string opponentCharacterId;
}

[Serializable]
public class InitialSelectConfirmInfo
{
    public int gameId;
    public List<CardInfo> handCards;
}

[Serializable]
public class SituationDrawInfo
{
    public int gameId;
    public List<CardInfo> cards;
    public int situation;
    public int requiredCount;
}

[Serializable]
public class TurnStartInfo
{
    public int turnPlayerId;
    public int playCount;
    public string stateJson;
}

[Serializable]
public class GameEndInfo
{
    public int playerAId;
    public string reason;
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
    public int revealedCardId;
}

[Serializable]
public class ChoiceRequestInfo
{
    public int cardId;
    public string cardName;
    public int cardType;
    public List<ClientChoiceOption> options;
    public bool revealMode;
    public List<int> revealedCardIds;
}

public class GameHistoryEntry
{
    public int round;
    public string type;
    public string playerName;
    public string description;

    public GameHistoryEntry(int round, string type, string playerName, string description)
    {
        this.round = round;
        this.type = type;
        this.playerName = playerName;
        this.description = description;
    }
}

public class CodexCardData
{
    public int cardId;
    public string cardName;
    public CardType cardType;
    public int deckCount;
    public string spritePath;

    public CodexCardData(int id, string name, CardType type, int count, string sprite)
    {
        cardId = id;
        cardName = name;
        cardType = type;
        deckCount = count;
        spritePath = sprite;
    }
}

public class CodexBuffData
{
    public string buffName;
    public string description;

    public CodexBuffData(string name, string desc)
    {
        buffName = name;
        description = desc;
    }
}

public class CodexKeywordData
{
    public string keywordName;
    public string description;

    public CodexKeywordData(string name, string desc)
    {
        keywordName = name;
        description = desc;
    }
}
