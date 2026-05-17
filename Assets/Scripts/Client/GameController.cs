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

    [Header("我方信息")]
    [SerializeField] private TMP_Text _myNameText;
    [SerializeField] private TMP_Text _myScoreText;
    [SerializeField] private TMP_Text _myPlayCountText;
    [SerializeField] private TMP_Text _myDiscardCountText;
    [SerializeField] private TMP_Text _myBuffsText;
    [SerializeField] private Transform _handCardContainer;
    [SerializeField] private GameObject _handCardPrefab;

    [Header("对手信息")]
    [SerializeField] private TMP_Text _opponentNameText;
    [SerializeField] private TMP_Text _opponentScoreText;
    [SerializeField] private TMP_Text _opponentCardCountText;
    [SerializeField] private TMP_Text _opponentDiscardCountText;
    [SerializeField] private TMP_Text _opponentBuffsText;

    [Header("抽牌堆信息")]
    [SerializeField] private TMP_Text _drawPileCountText;
    [SerializeField] private TMP_Text _turnIndicatorText;

    [Header("场地信息")]
    [SerializeField] private TMP_Text _fieldCardText;

    [Header("对手出牌次数")]
    [SerializeField] private TMP_Text _opponentPlayCountText;

    [Header("受伤统计")]
    [SerializeField] private TMP_Text _myDamageTakenText;
    [SerializeField] private TMP_Text _opponentDamageTakenText;

    [Header("结算面板")]
    [SerializeField] private GameObject _resolvePanel;
    [SerializeField] private TMP_Text _resolveCardNameText;
    [SerializeField] private TMP_Text _resolveDetailText;

    [Header("错误提示")]
    [SerializeField] private TMP_Text _errorTipText;

    [Header("操作按钮")]
    [SerializeField] private Button _endTurnButton;

    [Header("确认面板")]
    [SerializeField] private GameObject _confirmPanel;
    [SerializeField] private TMP_Text _confirmCardNameText;
    [SerializeField] private TMP_Text _confirmPlayerText;
    [SerializeField] private Button _confirmYesButton;
    [SerializeField] private Button _respondButton;

    [Header("出牌展示区")]
    [SerializeField] private TMP_Text _pendingCardText;

    [Header("结束面板")]
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private TMP_Text _endResultText;
    [SerializeField] private TMP_Text _endScoreText;
    [SerializeField] private Button _endReturnButton;

    [Header("抉择面板")]
    [SerializeField] private GameObject _choicePanel;
    [SerializeField] private TMP_Text _choiceCardNameText;
    [SerializeField] private Transform _choiceOptionsContainer;
    [SerializeField] private GameObject _choiceOptionPrefab;

    [Header("卡牌图片")]
    [SerializeField] private Sprite[] _cardSprites;

    [Header("回合计时")]
    [SerializeField] private TMP_Text _turnTimerText;
    [SerializeField] private float _turnDuration = 30f;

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
        BindButtons();
    }

    private void Start()
    {
        if (_loginController == null)
            _loginController = FindObjectOfType<LoginController>();
    }

    private void OnEnable()
    {
        _client = _loginController != null ? _loginController.Client : FindObjectOfType<Client>();
        _myPlayerId = _client != null ? _client.PlayerId : 0;

        if (_client != null)
        {
            _client.OnGameStart += HandleGameStart;
            _client.OnGameTurnStart += HandleTurnStart;
            _client.OnGameConfirmRequest += HandleConfirmRequest;
            _client.OnGameResolve += HandleResolve;
            _client.OnGameStateUpdate += HandleStateUpdate;
            _client.OnGameEnd += HandleGameEnd;
            _client.OnChoiceRequest += HandleChoiceRequest;
            _client.OnGameError += ShowErrorTip;
        }

        SetupContainers();
        HideAllPanels();
        EnsureCanvasScaler();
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
            _client.OnChoiceRequest -= HandleChoiceRequest;
            _client.OnGameError -= ShowErrorTip;
        }
    }

    private void HideAllPanels()
    {
        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null) _gamePanel.SetActive(false);
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        if (_endPanel != null) _endPanel.SetActive(false);
        if (_choicePanel != null) _choicePanel.SetActive(false);
        if (_resolvePanel != null) _resolvePanel.SetActive(false);
    }

    private void SetupContainers()
    {
        SetupContainerLayout(_drawCardContainer);
        SetupContainerLayout(_handCardContainer);
    }

    private void SetupContainerLayout(Transform container)
    {
        if (container == null) return;
        var layout = container.GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
            layout = container.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.spacing = 8;
    }

    private void EnsureCanvasScaler()
    {
        var canvases = GetComponentsInChildren<Canvas>(true);
        foreach (var canvas in canvases)
        {
            canvas.gameObject.SetActive(true);
            UIHelper.EnsureCanvasScaler(canvas);
            UIHelper.EnsureGraphicRaycaster(canvas);
        }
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

        if (_respondButton != null)
            _respondButton.onClick.AddListener(OnRespondClicked);
    }

    public void JoinGame()
    {
        _client?.RequestGameStart();
    }

    public void ReceiveInitialDraw(InitialDrawInfo info)
    {
        if (_client != null)
            _myPlayerId = _client.PlayerId;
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

        if (_drawCardContainer != null)
        {
            foreach (Transform child in _drawCardContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < info.cards.Count; i++)
            {
                var card = info.cards[i];
                if (_drawCardPrefab != null)
                {
                    var go = Instantiate(_drawCardPrefab, _drawCardContainer);
                    ApplyCardSprite(go, card.cardId);
                    EnsureDrawCardClickable(go, i);
                }
            }
        }

        if (_drawHintText != null)
            _drawHintText.text = info.firstPlayerId == _myPlayerId ? "你是先手！请选择5张手牌" : "请选择5张手牌";

        UpdateDrawConfirmButton();
    }

    private void EnsureDrawCardClickable(GameObject go, int index)
    {
        var btn = go.GetComponent<Button>();
        if (btn == null)
            btn = go.AddComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnDrawCardClicked(index));

        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.9f, 0.9f, 0.9f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        colors.selectedColor = new Color(0.6f, 1f, 0.6f);
        btn.colors = colors;
    }

    private void OnDrawCardClicked(int index)
    {
        if (_selectedIndices.Contains(index))
            _selectedIndices.Remove(index);
        else if (_selectedIndices.Count < 5)
            _selectedIndices.Add(index);

        if (_drawCardContainer != null)
        {
            for (int i = 0; i < _drawCardContainer.childCount; i++)
            {
                var child = _drawCardContainer.GetChild(i);
                var btn = child.GetComponent<Button>();
                if (btn != null)
                {
                    var colors = btn.colors;
                    colors.normalColor = _selectedIndices.Contains(i) ? new Color(0.6f, 1f, 0.6f) : Color.white;
                    btn.colors = colors;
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
            if (_drawPanel != null) _drawPanel.SetActive(false);
        }
    }

    private void HandleGameStart(ClientGameState state)
    {
        _currentState = state;
        ShowGamePanel();
    }

    private void OnRespondClicked()
    {
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        if (_respondButton != null) _respondButton.gameObject.SetActive(false);
        if (_selectedHandIndex >= 0)
        {
            _client?.PlayRespond(_selectedHandIndex);
        }
        _selectedHandIndex = -1;
    }

    private void HandleChoiceRequest(ChoiceRequestInfo info)
    {
        if (_choicePanel == null) return;
        HideAllPanels();
        _choicePanel.SetActive(true);

        if (_choiceCardNameText != null && info != null)
        {
            _choiceCardNameText.text = info.cardName;
        }

        if (_choiceOptionsContainer != null)
        {
            foreach (Transform child in _choiceOptionsContainer)
            {
                Destroy(child.gameObject);
            }

            if (info?.options != null)
            {
                for (int i = 0; i < info.options.Count; i++)
                {
                    var option = info.options[i];
                    if (_choiceOptionPrefab != null)
                    {
                        var go = Instantiate(_choiceOptionPrefab, _choiceOptionsContainer);
                        var text = go.GetComponentInChildren<TMP_Text>();
                        if (text != null)
                        {
                            var parts = new List<string> { option.description };
                            if (option.effects != null)
                            {
                                foreach (var e in option.effects)
                                {
                                    string keyStr = CardEffectHelper.GetEffectDisplayName(e.key);
                                    if (e.key == "clear_self_buffs" || e.key == "clear_opponent_buffs" || e.key == "clear_field")
                                        keyStr = null;
                                    if (keyStr != null)
                                        parts.Add($"{keyStr}{e.value}");
                                }
                            }
                            text.text = string.Join(" ", parts);
                        }

                        var btn = go.GetComponent<Button>();
                        if (btn != null)
                        {
                            int idx = i;
                            btn.onClick.AddListener(() => OnChoiceOptionClicked(idx));
                        }
                    }
                }
            }
        }
    }

    private void OnChoiceOptionClicked(int index)
    {
        if (_choicePanel != null) _choicePanel.SetActive(false);
        _client?.SelectChoice(index);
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
        StartTurnTimer();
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
        if (_opponentPlayCountText != null && opponent != null)
            _opponentPlayCountText.text = opponent.playCount.ToString();
        if (_myDamageTakenText != null && me != null)
            _myDamageTakenText.text = me.damageTakenLastTurn > 0 ? me.damageTakenLastTurn.ToString() : "-";
        if (_opponentDamageTakenText != null && opponent != null)
            _opponentDamageTakenText.text = opponent.damageTakenLastTurn > 0 ? opponent.damageTakenLastTurn.ToString() : "-";

        if (_myNameText != null && me != null)
            _myNameText.text = me.playerName;
        if (_myScoreText != null && me != null)
            _myScoreText.text = me.score.ToString();
        if (_myPlayCountText != null && me != null)
            _myPlayCountText.text = me.playCount.ToString();
        if (_myDiscardCountText != null && me != null)
            _myDiscardCountText.text = me.discardPileCount.ToString();
        if (_myBuffsText != null && me != null)
            _myBuffsText.text = FormatBuffs(me.buffs);

        if (_opponentBuffsText != null && opponent != null)
            _opponentBuffsText.text = FormatBuffs(opponent.buffs);

        if (_drawPileCountText != null)
            _drawPileCountText.text = _currentState.sharedDrawPileCount.ToString();

        if (_fieldCardText != null)
            _fieldCardText.text = FormatFieldCard(_currentState.fieldCardId);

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
            if (_handCardPrefab != null)
            {
                var go = Instantiate(_handCardPrefab, _handCardContainer);
                ApplyCardSprite(go, cardId);

                var btn = go.GetComponent<Button>();
                if (btn == null)
                    btn = go.AddComponent<Button>();
                btn.onClick.RemoveAllListeners();
                int idx = i;
                btn.onClick.AddListener(() => OnHandCardClicked(idx));
            }
        }
    }

    private void OnHandCardClicked(int index)
    {
        if (_currentState == null) return;

        if (_confirmPanel != null && _confirmPanel.activeSelf && _respondButton != null && _respondButton.gameObject.activeSelf)
        {
            _selectedHandIndex = index;
            return;
        }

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
            StopTurnTimer();
            if (_respondButton != null) _respondButton.gameObject.SetActive(false);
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

        if (_respondButton != null)
        {
            _respondButton.gameObject.SetActive(info.canRespond);
        }
    }

    private void OnConfirmYesClicked()
    {
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        _client?.ConfirmPlay();
    }

    private void HandleResolve(ResolveInfo info)
    {
        StopTurnTimer();
        if (_confirmPanel != null) _confirmPanel.SetActive(false);
        if (_pendingCardText != null) _pendingCardText.text = "";

        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch { }

        ShowGamePanel();

        ShowResolvePanel(info);
    }

    private void ShowResolvePanel(ResolveInfo info)
    {
        if (_resolvePanel == null || info == null) return;

        var card = CardLibrary.GetCardById(info.cardId);
        if (_resolveCardNameText != null)
            _resolveCardNameText.text = card != null ? card.cardName : $"卡牌#{info.cardId}";

        if (_resolveDetailText != null)
        {
            var parts = new List<string>();
            if (info.physicalDamage != 0)
                parts.Add($"物理伤害 {info.physicalDamage}");
            if (info.magicDamage != 0)
                parts.Add($"法术伤害 {info.magicDamage}");
            if (info.trueDamage != 0)
                parts.Add($"真实伤害 {info.trueDamage}");
            if (info.poison != 0)
                parts.Add($"淬毒 {info.poison}");
            if (info.shield != 0)
                parts.Add($"护盾 {info.shield}");
            if (info.heal != 0)
                parts.Add($"回复 {info.heal}");
            if (info.hpLoss != 0)
                parts.Add($"HP损失 {info.hpLoss}");

            _resolveDetailText.text = parts.Count > 0 ? string.Join(" / ", parts) : "无效果";
        }

        _resolvePanel.SetActive(true);
        StartCoroutine(HideResolvePanelAfterDelay(2.5f));
    }

    private System.Collections.IEnumerator HideResolvePanelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_resolvePanel != null)
            _resolvePanel.SetActive(false);
    }

    private void OnEndTurnClicked()
    {
        _client?.EndTurn();
    }

    private void HandleGameEnd(GameEndInfo info)
    {
        StopTurnTimer();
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

    private Sprite GetCardSprite(int cardId)
    {
        if (_cardSprites != null && cardId > 0 && cardId <= _cardSprites.Length)
        {
            var sprite = _cardSprites[cardId - 1];
            if (sprite != null) return sprite;
        }

        var loaded = Resources.Load<Sprite>($"CardImages/{cardId}");
        if (loaded != null) return loaded;

        return null;
    }

    private void ApplyCardSprite(GameObject cardGo, int cardId)
    {
        if (cardGo == null) return;
        var image = cardGo.GetComponent<Image>();
        var sprite = GetCardSprite(cardId);

        if (image != null && sprite != null)
        {
            image.sprite = sprite;
            image.preserveAspect = true;
            image.color = Color.white;
            var text = cardGo.GetComponentInChildren<TMP_Text>();
            if (text != null) text.gameObject.SetActive(false);
        }
        else
        {
            var card = CardLibrary.GetCardById(cardId);
            var text = cardGo.GetComponentInChildren<TMP_Text>();
            if (text != null)
            {
                text.gameObject.SetActive(true);
                text.text = card != null ? card.cardName : $"#{cardId}";
            }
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
            string keyStr = CardEffectHelper.GetEffectDisplayName(e.key);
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
            string keyStr = CardEffectHelper.GetEffectDisplayName(e.key);
            parts.Add($"{keyStr}{e.value}");
        }
        return string.Join(" ", parts);
    }

    private string FormatBuffs(List<PlayerBuff> buffs)
    {
        if (buffs == null || buffs.Count == 0) return "";
        var parts = new List<string>();
        foreach (var buff in buffs)
        {
            if (buff.shieldStacks > 0)
                parts.Add($"盾{buff.shieldStacks}");
            else if (buff.poisonStacks > 0)
                parts.Add($"{buff.buffName}{buff.poisonStacks}");
            else if (!string.IsNullOrEmpty(buff.buffName))
                parts.Add(buff.buffName);
        }
        return string.Join(" ", parts);
    }

    private string FormatFieldCard(int fieldCardId)
    {
        if (fieldCardId == 0) return "";
        var card = CardLibrary.GetCardById(fieldCardId);
        if (card == null) return "";
        return $"场地：{card.cardName}";
    }

    private Coroutine _errorTipCoroutine;
    private Coroutine _turnTimerCoroutine;
    private float _turnTimeRemaining;

    private void ShowErrorTip(string msg)
    {
        if (_errorTipText == null) return;

        if (_errorTipCoroutine != null)
            StopCoroutine(_errorTipCoroutine);

        _errorTipText.text = msg;
        _errorTipText.gameObject.SetActive(true);

        _errorTipCoroutine = StartCoroutine(HideErrorTipAfterDelay(3f));
    }

    private System.Collections.IEnumerator HideErrorTipAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_errorTipText != null)
            _errorTipText.gameObject.SetActive(false);
    }

    private void StartTurnTimer()
    {
        StopTurnTimer();
        _turnTimeRemaining = _turnDuration;
        _turnTimerCoroutine = StartCoroutine(TurnTimerCountdown());
    }

    private void StopTurnTimer()
    {
        if (_turnTimerCoroutine != null)
        {
            StopCoroutine(_turnTimerCoroutine);
            _turnTimerCoroutine = null;
        }
        if (_turnTimerText != null)
            _turnTimerText.gameObject.SetActive(false);
    }

    private System.Collections.IEnumerator TurnTimerCountdown()
    {
        if (_turnTimerText != null)
            _turnTimerText.gameObject.SetActive(true);

        while (_turnTimeRemaining > 0f)
        {
            if (_turnTimerText != null)
            {
                int seconds = Mathf.CeilToInt(_turnTimeRemaining);
                _turnTimerText.text = $"剩余 {seconds}s";
                _turnTimerText.color = _turnTimeRemaining <= 10f ? Color.red : Color.white;
            }
            yield return new WaitForSeconds(1f);
            _turnTimeRemaining -= 1f;
        }

        if (_turnTimerText != null)
        {
            _turnTimerText.text = "时间到";
            _turnTimerText.color = Color.red;
        }
    }
}
