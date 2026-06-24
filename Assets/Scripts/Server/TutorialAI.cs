using System.Collections.Generic;
using UnityEngine;

public class TutorialAI : AIPlayer
{
    private int _currentStep;
    private bool _step2Played;
    private bool _step2Done;

    public TutorialAI(GameManager gameManager, Server server, int playerId, int roomId)
        : base(gameManager, server, playerId, roomId) { }

    public void SetStep(int step)
    {
        _currentStep = step;
        _step2Played = false;
        _step2Done = false;
    }

    public override void HandleMessage(NetworkMessage msg)
    {
        if (msg == null || string.IsNullOrEmpty(msg.type)) return;

        switch (msg.type)
        {
            case NetworkMessage.TYPE_GAME_PLAY_CARD_REQUEST:
                HandlePlayCardRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_END_TURN_REQUEST:
                HandleEndTurnRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_CONFIRM_REQUEST:
                HandleConfirmRequest(msg);
                break;
            case NetworkMessage.TYPE_GAME_RESOLVE:
                HandleResolve(msg);
                break;
            case NetworkMessage.TYPE_GAME_NO_RESPONSE:
                HandleNoResponse(msg);
                break;
            case NetworkMessage.TYPE_GAME_RESPONSE_ACK:
                HandleResponseAck(msg);
                break;
            case NetworkMessage.TYPE_GAME_TURN_START:
                HandleTurnStart(msg);
                break;
            case NetworkMessage.TYPE_GAME_INITIAL_DRAW:
            case NetworkMessage.TYPE_GAME_SITUATION_DRAW:
            case NetworkMessage.TYPE_GAME_CHOICE_REQUEST:
            case NetworkMessage.TYPE_GAME_END:
            case NetworkMessage.TYPE_GAME_STATE_UPDATE:
                break;
            case NetworkMessage.TYPE_GAME_RESPONSE_INFO:
                HandleResponseInfo(msg);
                break;
            default:
                base.HandleMessage(msg);
                break;
        }
    }

    private void HandleTurnStart(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        if (state.currentTurnPlayerId != PlayerId) return;
        if (_currentStep == 2 && _step2Done) return;

        Server.StartCoroutine(DelayedAction(() =>
        {
            if (_currentStep == 1)
            {
                GameManager.AIEndTurn(state, RoomId, PlayerId);
            }
            else if (_currentStep == 2 && !_step2Played)
            {
                PlayLuMang(state);
            }
            else
            {
                GameManager.AIEndTurn(state, RoomId, PlayerId);
            }
        }));
    }

    private void HandlePlayCardRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        if (state.currentTurnPlayerId != PlayerId) return;
        if (_currentStep == 2 && _step2Done) return;

        Server.StartCoroutine(DelayedAction(() =>
        {
            if (_currentStep == 1)
            {
                GameManager.AIEndTurn(state, RoomId, PlayerId);
            }
            else if (_currentStep == 2 && !_step2Played)
            {
                PlayLuMang(state);
            }
            else
            {
                GameManager.AIEndTurn(state, RoomId, PlayerId);
            }
        }));
    }

    private void HandleEndTurnRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        if (_currentStep == 2 && _step2Done) return;
        Server.StartCoroutine(DelayedAction(() =>
            GameManager.AIEndTurn(state, RoomId, PlayerId)));
    }

    private void HandleConfirmRequest(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        Server.StartCoroutine(DelayedAction(() =>
            GameManager.AIConfirmPlay(state, RoomId, PlayerId)));
    }

    private void HandleResolve(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        if (_currentStep == 2) _step2Done = true;
        Server.StartCoroutine(DelayedAction(() =>
            GameManager.AIResolveComplete(state, RoomId, PlayerId)));
    }

    private void HandleNoResponse(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        Server.StartCoroutine(DelayedAction(() =>
            GameManager.AIResponseAck(state, RoomId, PlayerId)));
    }

    private void HandleResponseAck(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        Server.StartCoroutine(DelayedAction(() =>
            GameManager.AIResponseAck(state, RoomId, PlayerId)));
    }

    private void HandleResponseInfo(NetworkMessage msg)
    {
        if (!TryGetGame(out GameState state)) return;
        Server.StartCoroutine(DelayedAction(() =>
            GameManager.AIResponseAck(state, RoomId, PlayerId)));
    }

    private void PlayLuMang(GameState state)
    {
        var player = state.GetPlayer(PlayerId);
        if (player == null || player.handCardIds == null || player.handCardIds.Count == 0)
        {
            GameManager.AIEndTurn(state, RoomId, PlayerId);
            return;
        }

        int lmIndex = -1;
        for (int i = 0; i < player.handCardIds.Count; i++)
        {
            if (player.handCardIds[i] == 31)
            {
                lmIndex = i;
                break;
            }
        }

        if (lmIndex >= 0)
        {
            _step2Played = true;
            GameManager.AIPlayCard(state, RoomId, PlayerId, lmIndex, -1);
        }
        else
        {
            GameManager.AIEndTurn(state, RoomId, PlayerId);
        }
    }
}
