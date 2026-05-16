using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using System;

public class GameController : MonoBehaviour
{
    [Header("网络")]
    [SerializeField] private LoginController _loginController;

    [Header("初始选牌面板")]
    [SerializeField] private GameObject _drawPanel;
    [SerializeField] private Transform _drawCardContainer;
    [SerializeField] private GameObject _drawCardPrefab;
    [SerializeField] private Button _drawConfirmButton;
    [SerializeField] private TMP_Text _drawHintText;

    [Header("游戏主面板")]
    [SerializeField] private GameObject _gamePanel;

    [Header("对手信息")]
    [SerializeField] private TMP_Text _opponentNameText;
    [SerializeField] private TMP_Text _opponentScoreText;
    [SerializeField] private TMP_Text _opponentCardCountText;
    [SerializeField] private TMP_Text _opponentDiscardCountText;

    [Header("我方信息")]
    [SerializeField] private TMP_Text _myNameText;
    [SerializeField] private TMP_Text _myScoreText;
    [SerializeField] private TMP_Text _myPlayCountText;
    [SerializeField] private TMP_Text _myDiscardCountText;
    [SerializeField] private Transform _handCardContainer;
    [SerializeField] private GameObject _handCardPrefab;

    [Header("抽牌堆信息")]
    [SerializeField] private TMP_Text _drawPileCountText;
    [SerializeField] private TMP_Text _turnIndicatorText;

    [Header("操作按钮")]
    [SerializeField] private Button _endTurnButton;

    [Header("确认面板")]
    [SerializeField] private GameObject _confirmPanel;
    [SerializeField] private TMP_Text _confirmCardNameText;
    [SerializeField] private TMP_Text _confirmPlayerText;
    [SerializeField] private Button _confirmYesButton;

    [Header("出牌展示区")]
    [SerializeField] private TMP_Text _pendingCardText;

    [Header("结束面板")]
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private TMP_Text _endResultText;
    [SerializeField] private TMP_Text _endScoreText;
    [SerializeField] private Button _endReturnButton;

    [Header("切换回大厅")]
    [SerializeField] private GameObject _lobbyPage;

    private Client _client;
    private int _myPlayerId;

    private ClientGameState _currentState;
    private List<ClientCardInfo> _initialDrawCards;
    private readonly HashSet<int> _selectedIndices = new HashSet<int>();

    private int _selectedHandIndex = -1;

    private void Awake()
    {
        _client = _loginController != null ? _loginController.Client : null;

        var canvas = GetComponentInChildren<Canvas>(true);
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        else if (!canvas.gameObject.activeSelf)
        {
            canvas.gameObject.SetActive(true);
        }
    }

    private void OnEnable()
    {
        if (_client == null && _loginController != null)
            _client = _loginController.Client;

        if (_client != null)
        {
            _client.OnGameStart += HandleGameStart;
            _client.OnGameTurnStart += HandleTurnStart;
            _client.OnGameConfirmRequest += HandleConfirmRequest;
            _client.OnGameResolve += HandleResolve;
            _client.OnGameStateUpdate += HandleStateUpdate;
            _client.OnGameEnd += HandleGameEnd;
        }

        _myPlayerId = _loginController != null ? _loginController.PlayerId : 0;

        HideAllPanels();
        BindButtons();
    }

    private void OnDisable()
    {
        if (_client != null)
        {
            _client.OnGameStart -= HandleGameStart;
            _client.OnGameTurnStart -= HandleTurnStart;
            _client.OnGameConfirmRequest -= HandleConfirmRequest;
            _client.OnGameResolve -= HandleResolve;
            _client.OnGameStateUpdate -= HandleStateUpdate;
            _client.OnGameEnd -= HandleGameEnd;
        }
    }

    private void HideAllPanels()
    {
        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null) _gamePanel.SetActive(false);
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        if (_endPanel != null) _endPanel.SetActive(false);
    }

    private void BindButtons()
    {
        if (_drawConfirmButton != null)
            _drawConfirmButton.onClick.AddListener(OnDrawConfirmClicked);

        if (_endTurnButton != null)
            _endTurnButton.onClick.AddListener(OnEndTurnClicked);

        if (_confirmYesButton != null)
            _confirmYesButton.onClick.AddListener(OnConfirmYesClicked);

        if (_endReturnButton != null)
            _endReturnButton.onClick.AddListener(OnEndReturnClicked);
    }

    public void JoinGame()
    {
        _client?.RequestGameStart();
    }

    public void ReceiveInitialDraw(InitialDrawInfo info)
    {
        HandleInitialDraw(info);
    }

    private void HandleInitialDraw(InitialDrawInfo info)
    {
        _initialDrawCards = info.cards;
        _selectedIndices.Clear();
        _selectedHandIndex = -1;

        ShowDrawPanel(info);
    }

    private void ShowDrawPanel(InitialDrawInfo info)
    {
        HideAllPanels();
        if (_drawPanel == null) return;
        _drawPanel.SetActive(true);

        if (_drawHintText != null)
            _drawHintText.text = info.firstPlayerId == _myPlayerId ? "你是先手！请选择5张手牌" : "请选择5张手牌";

        if (_drawCardContainer != null)
        {
            foreach (Transform child in _drawCardContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < info.cards.Count; i++)
            {
                var card = info.cards[i];
                if (_drawCardPrefab != null && _drawCardContainer != null)
                {
                    var go = Instantiate(_drawCardPrefab, _drawCardContainer);
                    var cardText = go.GetComponentInChildren<TMP_Text>();
                    if (cardText != null)
                    {
                        cardText.text = FormatCardName(card) + "\n" + FormatCardEffects(card);
                    }

                    var toggle = go.GetComponent<Toggle>();
                    if (toggle != null)
                    {
                        int idx = i;
                        toggle.onValueChanged.AddListener(isOn =>
                        {
                            if (isOn) _selectedIndices.Add(idx);
                            else _selectedIndices.Remove(idx);
                            UpdateDrawConfirmButton();
                        });
                    }
                }
            }
        }

        UpdateDrawConfirmButton();
    }

    private void UpdateDrawConfirmButton()
    {
        if (_drawConfirmButton != null)
            _drawConfirmButton.interactable = _selectedIndices.Count == 5;
    }

    private void OnDrawConfirmClicked()
    {
        var keptList = new List<int>(_selectedIndices);
        if (keptList.Count == 5)
        {
            _client?.SelectInitialHand(keptList);
        }
    }

    private void HandleGameStart(ClientGameState state)
    {
        _currentState = state;
        ShowGamePanel();
    }

    private void HandleTurnStart(TurnStartInfo info)
    {
        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch { }

        ShowGamePanel();
        RefreshTurnIndicator();
    }

    private void HandleStateUpdate(ClientGameState state)
    {
        _currentState = state;
        ShowGamePanel();
        RefreshTurnIndicator();
    }

    private void ShowGamePanel()
    {
        if (_currentState == null) return;

        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null) _gamePanel.SetActive(true);

        var me = _currentState.GetMe(_myPlayerId);
        var opponent = _currentState.GetOpponent(_myPlayerId);

        if (_opponentNameText != null && opponent != null)
            _opponentNameText.text = opponent.playerName;
        if (_opponentScoreText != null && opponent != null)
            _opponentScoreText.text = opponent.score.ToString();
        if (_opponentCardCountText != null && opponent != null)
            _opponentCardCountText.text = opponent.handCardCount.ToString();
        if (_opponentDiscardCountText != null && opponent != null)
            _opponentDiscardCountText.text = opponent.discardPileCount.ToString();

        if (_myNameText != null && me != null)
            _myNameText.text = me.playerName;
        if (_myScoreText != null && me != null)
            _myScoreText.text = me.score.ToString();
        if (_myPlayCountText != null && me != null)
            _myPlayCountText.text = me.playCount.ToString();
        if (_myDiscardCountText != null && me != null)
            _myDiscardCountText.text = me.discardPileCount.ToString();

        if (_drawPileCountText != null)
            _drawPileCountText.text = _currentState.sharedDrawPileCount.ToString();

        BuildHandCards(me);

        RefreshTurnIndicator();
    }

    private void BuildHandCards(ClientPlayerState me)
    {
        if (_handCardContainer == null || me == null) return;

        foreach (Transform child in _handCardContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < me.handCardIds.Count; i++)
        {
            int cardId = me.handCardIds[i];
            var card = CardLibrary.GetCardById(cardId);
            if (_handCardPrefab != null)
            {
                var go = Instantiate(_handCardPrefab, _handCardContainer);
                var cardText = go.GetComponentInChildren<TMP_Text>();
                if (cardText != null && card != null)
                {
                    cardText.text = FormatCardName(card) + "\n" + FormatCardEffects(card);
                }

                var btn = go.GetComponent<Button>();
                if (btn != null)
                {
                    int idx = i;
                    btn.onClick.AddListener(() => OnHandCardClicked(idx));
                }
            }
        }
    }

    private void OnHandCardClicked(int index)
    {
        if (_currentState == null) return;
        if (!_currentState.IsMyTurn(_myPlayerId)) return;

        _selectedHandIndex = index;
        _client?.PlayCard(index);
    }

    private void RefreshTurnIndicator()
    {
        if (_currentState == null || _turnIndicatorText == null) return;

        if (_currentState.IsMyTurn(_myPlayerId))
        {
            _turnIndicatorText.text = "你的回合";
            _turnIndicatorText.color = Color.green;
        }
        else
        {
            _turnIndicatorText.text = "对手回合";
            _turnIndicatorText.color = Color.red;
        }

        if (_endTurnButton != null)
        {
            _endTurnButton.interactable = _currentState.IsMyTurn(_myPlayerId);
        }
    }

    private void HandleConfirmRequest(ConfirmRequestInfo info)
    {
        if (_pendingCardText != null && info.card != null)
        {
            _pendingCardText.text = FormatCardName(info.card) + "\n" + FormatCardEffects(info.card);
        }

        bool isMyPlay = info.playedByPlayerId == _myPlayerId;

        if (isMyPlay)
        {
            _client?.ConfirmPlay();
            return;
        }

        if (_confirmPanel != null)
        {
            _confirmPanel.SetActive(true);

            if (_confirmCardNameText != null && info.card != null)
            {
                _confirmCardNameText.text = FormatCardName(info.card) + "\n" + FormatCardEffects(info.card);
            }

            if (_confirmPlayerText != null)
            {
                _confirmPlayerText.text = info.playedByPlayerName + " 打出了这张牌，请确认";
            }
        }
    }

    private void OnConfirmYesClicked()
    {
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        _client?.ConfirmPlay();
    }

    private void HandleResolve(ResolveInfo info)
    {
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        if (_pendingCardText != null) _pendingCardText.text = "";

        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch { }

        ShowGamePanel();
    }

    private void OnEndTurnClicked()
    {
        _client?.EndTurn();
    }

    private void HandleGameEnd(GameEndInfo info)
    {
        HideAllPanels();
        if (_endPanel == null) return;
        _endPanel.SetActive(true);

        if (_endResultText != null)
        {
            if (info.winnerPlayerId == _myPlayerId)
            {
                _endResultText.text = "你赢了！";
                _endResultText.color = Color.green;
            }
            else if (info.winnerPlayerId == -1)
            {
                _endResultText.text = "平局！";
                _endResultText.color = Color.yellow;
            }
            else
            {
                _endResultText.text = "你输了";
                _endResultText.color = Color.red;
            }
        }

        if (_endScoreText != null)
        {
            _endScoreText.text = $"我方: {info.playerAScore}  对手: {info.playerBScore}";
        }
    }

    private void OnEndReturnClicked()
    {
        if (_endPanel != null) _endPanel.SetActive(false);
        ReturnToLobby();
    }

    public void ReturnToLobby()
    {
        _currentState = null;
        _initialDrawCards = null;
        _selectedIndices.Clear();
        _selectedHandIndex = -1;
        HideAllPanels();

        if (_lobbyPage != null)
        {
            _lobbyPage.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    private string FormatCardName(ClientCardInfo card)
    {
        if (card == null) return "";
        string typeStr = card.cardType switch
        {
            0 => "行动",
            1 => "法术",
            2 => "技能",
            3 => "特殊",
            _ => ""
        };
        return $"[{typeStr}]{card.cardName}";
    }

    private string FormatCardName(GameCard card)
    {
        if (card == null) return "";
        string typeStr = card.cardType switch
        {
            CardType.Action => "行动",
            CardType.Spell => "法术",
            CardType.Skill => "技能",
            CardType.Special => "特殊",
            _ => ""
        };
        return $"[{typeStr}]{card.cardName}";
    }

    private string FormatCardEffects(ClientCardInfo card)
    {
        if (card == null || card.effects == null) return "";
        var parts = new List<string>();
        foreach (var e in card.effects)
        {
            string keyStr = e.key switch
            {
                "physical_damage" => "物理",
                "magic_damage" => "法术",
                "true_damage" => "真实",
                "poison" => "淬毒",
                "shield" => "护盾",
                "heal" => "回复",
                "hp_loss" => "生命损失",
                _ => e.key
            };
            parts.Add($"{keyStr}{e.value}");
        }
        return string.Join(" ", parts);
    }

    private string FormatCardEffects(GameCard card)
    {
        if (card == null || card.effects == null) return "";
        var parts = new List<string>();
        foreach (var e in card.effects)
        {
            string keyStr = e.key switch
            {
                "physical_damage" => "物理",
                "magic_damage" => "法术",
                "true_damage" => "真实",
                "poison" => "淬毒",
                "shield" => "护盾",
                "heal" => "回复",
                "hp_loss" => "生命损失",
                _ => e.key
            };
            parts.Add($"{keyStr}{e.value}");
        }
        return string.Join(" ", parts);
    }
}
