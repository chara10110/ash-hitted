using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIPlayer
{
    private readonly GameManager _gameManager;
    private readonly Server _server;
    private readonly int _playerId;
    private readonly int _roomId;

    protected GameManager GameManager => _gameManager;
    protected Server Server => _server;
    protected int PlayerId => _playerId;
    protected int RoomId => _roomId;

    private float MinDelay => 0.5f;
    private float MaxDelay => 1.5f;
    private string LogTag => $"[AI] room={_roomId} pid={_playerId}";

    public AIPlayer(GameManager gameManager, Server server, int playerId, int roomId)
    {
        _gameManager = gameManager;
        _server = server;
        _playerId = playerId;
        _roomId = roomId;
    }

    public virtual void HandleMessage(NetworkMessage msg)
    {
        if (msg == null || string.IsNullOrEmpty(msg.type)) return;

        switch (msg.type)
        {
            case NetworkMessage.TYPE_GAME_INITIAL_DRAW:
                OnInitialDraw(msg);
                break;
            case NetworkMessage.TYPE_GAME_SITUATION_DRAW:
                OnSituationDraw(msg);
                break;
            case NetworkMessage.TYPE_GAME_TURN_START:
                OnTurnStart(msg);
                break;
            case NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST:
                OnPlayCardRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_END_TURN_REQUEST:
                OnEndTurnRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_CONFIRM_REQUEST:
                OnConfirmRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_CHOICE_REQUEST:
                OnChoiceRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_RESOLVE:
                OnResolve(msg);
                break;
            case NetworkMessage.TYPE_GAME_NO_RESPONSE:
                OnNoResponse(msg);
                break;
            case NetworkMessage.TYPE_GAME_RESPONSE_INFO:
                OnResponseInfo(msg);
                break;
            case NetworkMessage.TYPE_GAME_RESPONSE_ACK:
                OnResponseAck(msg);
                break;
            case NetworkMessage.TYPE_GAME_END:
                OnGameEnd(msg);
                break;
            case NetworkMessage.TYPE_GAME_STATE_UPDATE:
                OnStateUpdate(msg);
                break;
            case NetworkMessage.TYPE_GAME_EFFECT_STEP:
                OnEffectStep(msg);
                break;
            case NetworkMessage.TYPE_GAME_TURN_BANNER:
                OnBannerAck();
                break;
        }
    }

    private void OnInitialDraw(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        var player = state.GetPlayer(_playerId);
        if (player == null) return;

        List<int> drawnCards = player.initialDrawCardIds;
        if (drawnCards == null || drawnCards.Count == 0) return;

        var scored = new List<CardScore>();
        for (int i = 0; i < drawnCards.Count; i++)
        {
            var card = CardLibrary.GetCardById(drawnCards[i]);
            float score = card != null ? EvaluateCard(card, player, state) : 0f;
            scored.Add(new CardScore { index = i, score = score });
        }

        scored.Sort((a, b) => b.score.CompareTo(a.score));

        var keptIndices = new List<int>();
        int keepCount = Mathf.Min(5, scored.Count);
        for (int i = 0; i < keepCount; i++)
            keptIndices.Add(scored[i].index);

        _server.StartCoroutine(DelayedAction(() =>
            _gameManager.AISelectInitialHand(state, _playerId, keptIndices)));
    }

    private void OnSituationDraw(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        var player = state.GetPlayer(_playerId);
        if (player == null) return;

        bool isPlayerA = _playerId == state.playerA.playerId;
        List<int> drawnCards = isPlayerA ? state.situationDrawCardsPlayerA : state.situationDrawCardsPlayerB;
        if (drawnCards == null || drawnCards.Count == 0) return;

        var scored = new List<CardScore>();
        for (int i = 0; i < drawnCards.Count; i++)
        {
            var card = CardLibrary.GetCardById(drawnCards[i]);
            float score = card != null ? EvaluateCard(card, player, state) : 0f;
            scored.Add(new CardScore { index = i, score = score });
        }

        scored.Sort((a, b) => b.score.CompareTo(a.score));

        int availableSlots = GameLogic.GetAvailableHandSlots(player);
        int maxKeep = Mathf.Min(5, Mathf.Min(scored.Count, availableSlots));
        var keptIndices = new List<int>();
        for (int i = 0; i < maxKeep; i++)
            keptIndices.Add(scored[i].index);

        _server.StartCoroutine(DelayedAction(() =>
            _gameManager.AISituationSelect(state, _roomId, _playerId, keptIndices)));
    }

    private void OnTurnStart(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        Debug.Log($"{LogTag} OnTurnStart: phase={state.phase}, currentTurn={state.currentTurnPlayerId}");
        _server.StartCoroutine(DelayedAction(() => DecidePlayCard(state)));
    }

    private void OnPlayCardRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        Debug.Log($"{LogTag} OnPlayCardRequest: phase={state.phase}");
        _server.StartCoroutine(DelayedAction(() => DecidePlayCard(state)));
    }

    private void OnEndTurnRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _server.StartCoroutine(DelayedAction(() =>
            _gameManager.AIEndTurn(state, _roomId, _playerId)));
    }

    private void OnConfirmRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _server.StartCoroutine(DelayedAction(() => DecideRespond(msg, state)));
    }

    private void OnChoiceRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _server.StartCoroutine(DelayedAction(() => SelectChoice(state)));
    }

    private void OnResolve(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;

        ResolveDTO resolveData = null;
        if (!string.IsNullOrEmpty(msg.data))
        {
            try { resolveData = JsonUtility.FromJson<ResolveDTO>(msg.data); }
            catch { }
        }

        if (resolveData != null && resolveData.pendingDivination)
        {
            if (resolveData.divinationPlayerId == _playerId)
            {
                var divCards = resolveData.divinationCardIds;
                if (divCards != null && divCards.Count > 0)
                {
                    _server.StartCoroutine(DelayedAction(() =>
                        SelectDivination(state, divCards)));
                    return;
                }
                Debug.LogWarning($"{LogTag} OnResolve: divination for AI but no cards, fallback");
                _server.StartCoroutine(DelayedAction(() =>
                    _gameManager.AIDivinationSelect(state, _roomId, _playerId, new List<int>())));
            }
            return;
        }

        if (resolveData != null && resolveData.pendingOpponentHandSelect)
        {
            var selCards = resolveData.pendingOpponentHandSelectCardIds;
            if (selCards != null && selCards.Count > 0)
            {
                _server.StartCoroutine(DelayedAction(() =>
                    SelectOpponentHandSelect(state)));
            }
            else
            {
                Debug.LogWarning($"{LogTag} OnResolve: opponentHandSelect but no cards, fallback");
                _server.StartCoroutine(DelayedAction(() =>
                    _gameManager.AIOpponentHandSelect(state, _roomId, _playerId, 0)));
            }
            return;
        }

        if (resolveData != null && resolveData.pendingDeckSelect)
        {
            _server.StartCoroutine(DelayedAction(() =>
                SelectDeckSelect(state)));
            return;
        }

        if (resolveData != null && resolveData.pendingProjectionSelect)
        {
            _server.StartCoroutine(DelayedAction(() =>
                SelectProjection(state)));
            return;
        }

        if (resolveData != null && resolveData.pendingDiscardCount > 0
            && state.pendingDiscardByPlayerId == _playerId)
        {
            _server.StartCoroutine(DelayedAction(() =>
                SelectDiscard(state, resolveData.pendingDiscardCount)));
            return;
        }

        var player = state.GetPlayer(_playerId);
        if (player != null && state.phase == GamePhase.DiscardSelect
            && state.pendingDiscardByPlayerId == _playerId)
        {
            _server.StartCoroutine(DelayedAction(() =>
                SelectDiscard(state, 1)));
            return;
        }

        _server.StartCoroutine(DelayedAction(() =>
        {
            HandlePendingStatesBeforeResolve(state);
            _gameManager.AIResolveComplete(state, _roomId, _playerId);
        }));
    }

    private void HandlePendingStatesBeforeResolve(GameState state)
    {
        if (state.foreseeFuturePending && state.foreseeFuturePlayerId == _playerId)
        {
            var foreseePlayer = state.GetPlayer(_playerId);
            if (foreseePlayer != null)
            {
                int drawn = GameLogic.DrawCardsToHand(state, foreseePlayer, 1);
                if (drawn > 0 && state.sharedDrawPileCardIds.Count > 0)
                {
                    int topCardId = state.sharedDrawPileCardIds[0];
                    var topCard = CardLibrary.GetCardById(topCardId);
                    if (topCard != null && (int)topCard.cardType == state.foreseeFutureDiscardType)
                    {
                        GameLogic.DrawCardsToHand(state, foreseePlayer, 1);
                    }
                }
            }
            state.foreseeFuturePending = false;
            state.foreseeFuturePlayerId = 0;
            state.foreseeFutureDiscardType = -1;
        }

        if (state.stanceDiscardPlayerId == _playerId && state.stanceDiscardCardId > 0)
        {
            state.stanceDiscardCardId = 0;
            state.stanceDiscardPlayerId = 0;
        }
    }

    private void OnNoResponse(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _server.StartCoroutine(DelayedAction(() =>
            _gameManager.AIResponseAck(state, _roomId, _playerId)));
    }

    private void OnResponseInfo(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _server.StartCoroutine(DelayedAction(() =>
            _gameManager.AIResponseAck(state, _roomId, _playerId)));
    }

    private void OnResponseAck(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _server.StartCoroutine(DelayedAction(() =>
            _gameManager.AIResponseAck(state, _roomId, _playerId)));
    }

    private void OnGameEnd(NetworkMessage msg)
    {
    }

    private void OnStateUpdate(NetworkMessage msg)
    {
    }

    private void OnEffectStep(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        _gameManager.AIEffectComplete(state, _playerId);
    }

    private void OnBannerAck()
    {
        if (!TryGetGame(out GameState state)) return;
        _gameManager.AIBannerComplete(state, _playerId);
    }

    private void DecidePlayCard(GameState state)
    {
        if (state.currentTurnPlayerId != _playerId) return;
        if (state.phase != GamePhase.Playing) return;

        var player = state.GetPlayer(_playerId);
        if (player == null)
        {
            Debug.LogError($"{LogTag} DecidePlayCard: player is null!");
            return;
        }
        if (player.handCardIds == null || player.handCardIds.Count == 0)
        {
            _gameManager.AIEndTurn(state, _roomId, _playerId);
            return;
        }

        var playable = new List<PlayableCard>();
        bool hasMustPlayFirst = false;
        int mustPlayFirstId = 0;
        foreach (int cid in player.handCardIds)
        {
            var c = CardLibrary.GetCardById(cid);
            if (c != null && c.mustPlayFirst)
            {
                hasMustPlayFirst = true;
                mustPlayFirstId = cid;
                break;
            }
        }

        for (int i = 0; i < player.handCardIds.Count; i++)
        {
            int cardId = player.handCardIds[i];
            var card = CardLibrary.GetCardById(cardId);
            if (card == null) continue;
            if (!GameLogic.IsCardLevelPlayable(state, card)) continue;
            if (hasMustPlayFirst && cardId != mustPlayFirstId) continue;
            if (player.playCount <= 0)
            {
                var kw = GameLogic.GetEffectiveKeywords(card, player);
                if (!kw.HasFlag(CardKeyword.Instant) && !kw.HasFlag(CardKeyword.Cancel)) continue;
            }

            float value = EvaluateCard(card, player, state);
            playable.Add(new PlayableCard { handIndex = i, card = card, value = value });
        }

        if (playable.Count == 0)
        {
            _gameManager.AIEndTurn(state, _roomId, _playerId);
            return;
        }

        playable.Sort((a, b) => b.value.CompareTo(a.value));
        var best = playable[0];

        if (best.value > 0f)
        {
            var effectiveKw = GameLogic.GetEffectiveKeywords(best.card, player);
            int choiceIndex = effectiveKw.HasFlag(CardKeyword.Choice) ? 0 : -1;
            _gameManager.AIPlayCard(state, _roomId, _playerId, best.handIndex, choiceIndex);
        }
        else
        {
            _gameManager.AIEndTurn(state, _roomId, _playerId);
        }
    }

    private void DecideRespond(NetworkMessage msg, GameState state)
    {
        ConfirmRequestDTO confirmData = null;
        if (!string.IsNullOrEmpty(msg.data))
        {
            try { confirmData = JsonUtility.FromJson<ConfirmRequestDTO>(msg.data); }
            catch { }
        }

        if (confirmData == null)
        {
            _gameManager.AIConfirmPlay(state, _roomId, _playerId);
            return;
        }

        var respondableIndices = confirmData.respondableHandIndices;
        if (respondableIndices == null || respondableIndices.Count == 0)
        {
            _gameManager.AIConfirmPlay(state, _roomId, _playerId);
            return;
        }

        var player = state.GetPlayer(_playerId);
        if (player == null || player.handCardIds == null)
        {
            _gameManager.AIConfirmPlay(state, _roomId, _playerId);
            return;
        }

        int bestIndex = -1;
        float bestValue = float.MinValue;
        foreach (int idx in respondableIndices)
        {
            if (idx < 0 || idx >= player.handCardIds.Count) continue;
            var card = CardLibrary.GetCardById(player.handCardIds[idx]);
            if (card == null) continue;
            float value = EvaluateCard(card, player, state);
            if (value > bestValue)
            {
                bestValue = value;
                bestIndex = idx;
            }
        }

        if (bestIndex >= 0 && bestValue > 3f)
        {
            int respondCardId = bestIndex >= 0 && bestIndex < player.handCardIds.Count ? player.handCardIds[bestIndex] : -1;
            Debug.Log($"{LogTag} DecideRespond: RESPOND bestIdx={bestIndex} cardId={respondCardId} value={bestValue:F1}");
            _gameManager.AIRespond(state, _roomId, _playerId, bestIndex);
        }
        else
        {
            int respondCardId = bestIndex >= 0 && bestIndex < player.handCardIds.Count ? player.handCardIds[bestIndex] : -1;
            Debug.Log($"{LogTag} DecideRespond: NO_RESPOND bestIdx={bestIndex} cardId={respondCardId} bestValue={bestValue:F1} (need >3f)");
            _gameManager.AIConfirmPlay(state, _roomId, _playerId);
        }
    }

    private void SelectChoice(GameState state)
    {
        _gameManager.AIReselectChoice(state, _roomId, _playerId, 0);
    }

    private void SelectDiscard(GameState state, int discardCount)
    {
        var player = state.GetPlayer(_playerId);
        if (player == null || player.handCardIds == null || player.handCardIds.Count == 0)
        {
            _gameManager.AIDiscardSelect(state, _roomId, _playerId, new int[0]);
            return;
        }

        var scored = new List<CardScore>();
        for (int i = 0; i < player.handCardIds.Count; i++)
        {
            var card = CardLibrary.GetCardById(player.handCardIds[i]);
            float score = card != null ? EvaluateCard(card, player, state) : 0f;
            scored.Add(new CardScore { index = i, score = score });
        }

        scored.Sort((a, b) => a.score.CompareTo(b.score));

        int count = Mathf.Min(discardCount, scored.Count);
        var discardIndices = new int[count];
        for (int i = 0; i < count; i++)
            discardIndices[i] = scored[i].index;

        Array.Sort(discardIndices);

        _gameManager.AIDiscardSelect(state, _roomId, _playerId, discardIndices);
    }

    private void SelectSituationDraw(GameState state, List<int> drawnCards)
    {
        var player = state.GetPlayer(_playerId);
        if (player == null)
        {
            Debug.LogError($"{LogTag} SelectSituationDraw: player is null!");
            return;
        }

        var scored = new List<CardScore>();
        for (int i = 0; i < drawnCards.Count; i++)
        {
            var card = CardLibrary.GetCardById(drawnCards[i]);
            float score = card != null ? EvaluateCard(card, player, state) : 0f;
            scored.Add(new CardScore { index = i, score = score });
        }

        scored.Sort((a, b) => b.score.CompareTo(a.score));

        int availableSlots = GameLogic.GetAvailableHandSlots(player);
        int maxKeep = Mathf.Min(5, Mathf.Min(scored.Count, availableSlots));
        var keptIndices = new List<int>();
        for (int i = 0; i < maxKeep; i++)
            keptIndices.Add(scored[i].index);

        _gameManager.AISituationSelect(state, _roomId, _playerId, keptIndices);
    }

    private void SelectDivination(GameState state, List<int> divCards)
    {
        var player = state.GetPlayer(_playerId);
        if (player == null || divCards == null || divCards.Count == 0)
        {
            Debug.LogWarning($"{LogTag} SelectDivination: player={player != null}, cards={divCards?.Count ?? 0}, fallback");
            _gameManager.AIDivinationSelect(state, _roomId, _playerId, new List<int>());
            _gameManager.AIResolveComplete(state, _roomId, _playerId);
            return;
        }

        var scored = new List<CardScore>();
        for (int i = 0; i < divCards.Count; i++)
        {
            var card = CardLibrary.GetCardById(divCards[i]);
            float score = card != null ? EvaluateCard(card, player, state) : 0f;
            scored.Add(new CardScore { index = i, score = score });
        }

        scored.Sort((a, b) => b.score.CompareTo(a.score));

        int keepCount = Mathf.Min(2, scored.Count);
        var keptIndices = new List<int>();
        for (int i = 0; i < keepCount; i++)
            keptIndices.Add(scored[i].index);

        _gameManager.AIDivinationSelect(state, _roomId, _playerId, keptIndices);
        _gameManager.AIResolveComplete(state, _roomId, _playerId);
    }

    private void SelectOpponentHandSelect(GameState state)
    {
        _gameManager.AIOpponentHandSelect(state, _roomId, _playerId, 0);
        _gameManager.AIResolveComplete(state, _roomId, _playerId);
    }

    private void SelectDeckSelect(GameState state)
    {
        _gameManager.AIDeckSelect(state, _roomId, _playerId, 0);
        _gameManager.AIResolveComplete(state, _roomId, _playerId);
    }

    private void SelectProjection(GameState state)
    {
        var player = state.GetPlayer(_playerId);
        if (player == null || player.discardPileCardIds == null
            || player.discardPileCardIds.Count == 0)
        {
            Debug.LogWarning($"{LogTag} SelectProjection: no discard pile, fallback to resolveComplete");
            _gameManager.AIResolveComplete(state, _roomId, _playerId);
            return;
        }

        int bestIndex = 0;
        float bestValue = float.MinValue;
        for (int i = 0; i < player.discardPileCardIds.Count; i++)
        {
            var card = CardLibrary.GetCardById(player.discardPileCardIds[i]);
            if (card == null || card.cardType == CardType.Special) continue;
            if (!GameLogic.IsCardLevelPlayable(state, card)) continue;
            float value = EvaluateCard(card, player, state);
            if (value > bestValue)
            {
                bestValue = value;
                bestIndex = i;
            }
        }

        if (bestValue > float.MinValue)
            _gameManager.AIPlayCard(state, _roomId, _playerId, bestIndex, -1);
        else
        {
            Debug.LogWarning($"{LogTag} SelectProjection: no playable card, fallback to resolveComplete");
            _gameManager.AIResolveComplete(state, _roomId, _playerId);
        }
    }

    public float EvaluateCard(GameCard card, GamePlayerState player, GameState state)
    {
        if (card == null) return 0f;
        float value = 0f;

        if (card.effects != null)
        {
            foreach (var effect in card.effects)
            {
                if (effect == null || string.IsNullOrEmpty(effect.key)) continue;
                string k = effect.key;
                if (k == CardLibrary.KEY_PHYSICAL_DAMAGE)
                    value += effect.value * 2f;
                else if (k == CardLibrary.KEY_MAGIC_DAMAGE)
                    value += effect.value * 2f;
                else if (k == CardLibrary.KEY_TRUE_DAMAGE)
                    value += effect.value * 2f;
                else if (k == "heal")
                    value += effect.value * 2f;
                else if (k == "shield")
                    value += effect.value * 1.5f;
                else if (k == "poison")
                    value += effect.value * 1.5f;
                else if (k == "draw")
                    value += effect.value * 3f;
                else if (k == "hp_loss" || k == "self_hp_loss")
                    value -= effect.value * 2f;
            }
        }

        if (card.grantBuffs != null)
        {
            foreach (var buff in card.grantBuffs)
            {
                if (buff == null) continue;
                if (buff.poisonStacks > 0 && card.grantBuffsToOpponent)
                    value += buff.poisonStacks * 1.5f;
                if (buff.shieldStacks > 0 && !card.grantBuffsToOpponent)
                    value += buff.shieldStacks * 1.5f;
            }
        }

        var kw = card.keyword;
        if (kw.HasFlag(CardKeyword.Response))
            value += 3f;
        if (kw.HasFlag(CardKeyword.Instant))
            value += 4f;
        if (kw.HasFlag(CardKeyword.Enhance))
            value += 2f;
        if (kw.HasFlag(CardKeyword.Cancel))
            value += 3f;
        if (kw.HasFlag(CardKeyword.Choice))
            value += 1f;
        if (kw.HasFlag(CardKeyword.Field))
            value += 2f;
        if (kw.HasFlag(CardKeyword.Return))
            value += 2f;
        if (kw.HasFlag(CardKeyword.Stance))
            value += 2f;

        if (card.mustPlayFirst)
            value -= 1f;
        if (card.mustPlayLast)
            value -= 1f;

        if (card.level == 2)
            value += 1f;
        else if (card.level == 3)
            value += 2f;

        return value;
    }

    protected bool TryGetGame(out GameState state)
    {
        state = null;
        try
        {
            state = _gameManager.GetGameState(_roomId);
        }
        catch { }
        return state != null;
    }

    protected IEnumerator DelayedAction(Action action)
    {
        float delay = UnityEngine.Random.Range(MinDelay, MaxDelay);
        yield return new WaitForSeconds(delay);
        if (TryGetGame(out var current) && current.phase != GamePhase.Ended) action?.Invoke();
    }

    private struct CardScore
    {
        public int index;
        public float score;
    }

    private struct PlayableCard
    {
        public int handIndex;
        public GameCard card;
        public float value;
    }
}
