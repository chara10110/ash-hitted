using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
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

    [Header("中央展示区")]
    [SerializeField] private Transform _centerCardArea;
    [SerializeField] private GameObject _centerCardPrefab;

    [Header("确认按钮")]
    [SerializeField] private Button _confirmButton;

    [Header("卡牌图片")]
    [SerializeField] private Sprite[] _cardSprites;

    [Header("切换回大厅")]
    [SerializeField] private GameObject _lobbyPage;

    [Header("回合横幅")]
    [SerializeField] private GameObject _turnStartBanner;
    [SerializeField] private GameObject _turnEndBanner;

    [Header("动画组件")]
    [SerializeField] private HandCardArranger _handCardArranger;

    [Header("对手手牌区")]
    [SerializeField] private RectTransform _opponentHandContainer;
    [SerializeField] private GameObject _opponentCardBackPrefab;
    [SerializeField] private float _opponentHandSpacing = 3f;

    [Header("反制特效")]
    [SerializeField] private AudioClip _respondFlameSound;

    private Client _client;
    private int _myPlayerId;
    private Coroutine _pageFadeCoroutine;

    private ClientGameState _currentState;
    private List<CardInfo> _initialDrawCards;
    private readonly HashSet<int> _selectedIndices = new HashSet<int>();

    private bool _canRespond;
    private bool _playRequestPending;

    private GameObject _centerCardCache;
    private Coroutine _centerFadeCoroutine;
    private Canvas _rootCanvas;

    private void Awake()
    {
        _rootCanvas = GetComponentInParent<Canvas>();
        BindButtons();
        DraggableCard.CenterDropZone = _centerCardArea;
        DraggableCard.OnCardDroppedOnCenter += OnCardDroppedToCenter;
        DraggableCard.CanDragCard = CardCanBeDragged;
    }

    private void Start()
    {
        if (_loginController == null)
            _loginController = FindObjectOfType<LoginController>();
    }

    private void OnEnable()
    {
        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 0f;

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
        ApplyGameStyles();
        _pageFadeCoroutine = StartCoroutine(UIAnimationHelper.FadePageIn(gameObject));
    }

    private void EnsureRootVisible()
    {
        if (_pageFadeCoroutine != null)
        {
            StopCoroutine(_pageFadeCoroutine);
            _pageFadeCoroutine = null;
        }
        var cg = GetComponent<CanvasGroup>();
        if (cg != null) cg.alpha = 1f;
    }

    private void OnDisable()
    {
        if (_pageFadeCoroutine != null)
        {
            StopCoroutine(_pageFadeCoroutine);
            _pageFadeCoroutine = null;
        }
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
        DraggableCard.OnCardDroppedOnCenter -= OnCardDroppedToCenter;
        DraggableCard.CanDragCard = null;
        DraggableCard.DropAllowed = false;
        _playRequestPending = false;
    }

    private void HideAllPanels()
    {
        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null) _gamePanel.SetActive(false);
        if (_endPanel != null) _endPanel.SetActive(false);
        if (_choicePanel != null) _choicePanel.SetActive(false);
        if (_resolvePanel != null) _resolvePanel.SetActive(false);
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
    }

    private void SetupContainers()
    {
        SetupContainerLayout(_drawCardContainer);
        SetupChoiceContainerLayout(_choiceOptionsContainer);

        if (_handCardContainer != null && _handCardArranger == null)
        {
            _handCardArranger = _handCardContainer.GetComponent<HandCardArranger>();
            if (_handCardArranger == null)
                _handCardArranger = _handCardContainer.gameObject.AddComponent<HandCardArranger>();
        }
        if (_handCardContainer != null)
        {
            var handLayout = _handCardContainer.GetComponent<HorizontalLayoutGroup>();
            if (handLayout != null)
                DestroyImmediate(handLayout);
        }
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

    private void SetupChoiceContainerLayout(Transform container)
    {
        if (container == null) return;
        var layout = container.GetComponent<VerticalLayoutGroup>();
        if (layout == null)
            layout = container.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.spacing = 12;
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

        if (_endReturnButton != null)
            _endReturnButton.onClick.AddListener(OnEndReturnClicked);

        if (_confirmButton != null)
            _confirmButton.onClick.AddListener(OnConfirmClicked);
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
        _canRespond = false;

        ShowDrawPanel(info);
    }

    private void ShowDrawPanel(InitialDrawInfo info)
    {
        HideAllPanels();
        if (_drawPanel == null) return;
        EnsureRootVisible();
        StartCoroutine(UIAnimationHelper.FadeInPanel(_drawPanel));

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
                    go.transform.localScale = Vector3.one * 1.1f;
                    ApplyCardSprite(go, card.cardId);
                    EnsureDrawCardClickable(go, i);

                    var floating = go.GetComponent<FloatingCard>();
                    if (floating != null)
                        Destroy(floating);

                    var hoverable = go.GetComponent<HoverableCard>();
                    if (hoverable != null)
                        Destroy(hoverable);

                    var draggable = go.GetComponent<DraggableCard>();
                    if (draggable != null)
                        Destroy(draggable);

                    var shadow = go.transform.Find("Shadow");
                    if (shadow != null)
                        Destroy(shadow.gameObject);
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
        btn.transition = Selectable.Transition.None;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnDrawCardClicked(index));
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
                var img = child.GetComponent<Image>();
                if (img != null)
                    img.color = _selectedIndices.Contains(i) ? new Color(0.6f, 1f, 0.6f, 1f) : Color.white;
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
        _handCardIds.Clear();
        _playRequestPending = false;
        ShowGamePanel();
        StartCoroutine(DelayedInitHand());
    }

    private IEnumerator DelayedInitHand()
    {
        yield return null;
        ReconcileHandWithServer();
    }

    private void HandleChoiceRequest(ChoiceRequestInfo info)
    {
        if (_choicePanel == null) return;
        HideAllPanels();
        EnsureRootVisible();
        StartCoroutine(UIAnimationHelper.FadeInPanel(_choicePanel));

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
        catch (System.Exception ex)
        {
            Debug.LogError($"[GameController] HandleResolve JSON parse failed: {ex.Message}");
        }

        _playRequestPending = false;
        ShowGamePanel();
        RefreshTurnIndicator();

        if (_currentState != null && _currentState.IsMyTurn(_myPlayerId))
        {
            if (_turnStartBanner != null)
                StartCoroutine(ShowTurnBanner(_turnStartBanner));
        }
    }

    private void HandleStateUpdate(ClientGameState state)
    {
        _currentState = state;
        _playRequestPending = false;
        ShowGamePanel();
        RefreshTurnIndicator();
    }

    private void ShowGamePanel()
    {
        if (_currentState == null) return;

        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null)
        {
            EnsureRootVisible();
            StartCoroutine(UIAnimationHelper.FadeInPanel(_gamePanel));
        }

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

        UpdateDropAllowed();

        RefreshTurnIndicator();

        RefreshOpponentHand();
    }

    private void RefreshOpponentHand()
    {
        if (_opponentHandContainer == null || _opponentCardBackPrefab == null || _currentState == null) return;
        var opponent = _currentState.GetOpponent(_myPlayerId);
        if (opponent == null) return;

        int targetCount = opponent.handCardCount;
        int currentCount = _opponentHandContainer.childCount;

        for (int i = currentCount - 1; i >= targetCount; i--)
        {
            Destroy(_opponentHandContainer.GetChild(i).gameObject);
        }

        for (int i = currentCount; i < targetCount; i++)
        {
            Instantiate(_opponentCardBackPrefab, _opponentHandContainer);
        }

        ArrangeOpponentHand();
    }

    private void ArrangeOpponentHand()
    {
        if (_opponentHandContainer == null) return;
        List<RectTransform> cardBacks = new List<RectTransform>();
        for (int i = 0; i < _opponentHandContainer.childCount; i++)
        {
            var child = _opponentHandContainer.GetChild(i);
            if (!child.gameObject.activeSelf) continue;
            var rt = child.GetComponent<RectTransform>();
            if (rt != null) cardBacks.Add(rt);
        }

        if (cardBacks.Count == 0) return;

        float spacing = _opponentHandSpacing;
        float totalWidth = 0f;
        for (int i = 0; i < cardBacks.Count; i++)
        {
            totalWidth += cardBacks[i].rect.width * cardBacks[i].localScale.x;
        }
        totalWidth += (cardBacks.Count - 1) * spacing;

        float startX = -totalWidth / 2f + cardBacks[0].rect.width * cardBacks[0].localScale.x / 2f;

        for (int i = 0; i < cardBacks.Count; i++)
        {
            float xPos = startX + i * (cardBacks[i].rect.width * cardBacks[i].localScale.x + spacing);
            cardBacks[i].anchoredPosition = new Vector2(xPos, 0f);
        }
    }

    private void UpdateDropAllowed()
    {
        if (_currentState == null)
        {
            DraggableCard.DropAllowed = false;
            RefreshHandCardDragStates();
            return;
        }

        bool isMyTurn = _currentState.IsMyTurn(_myPlayerId);
        var phase = (GamePhase)_currentState.phase;
        var me = _currentState.GetMe(_myPlayerId);
        int playCount = me != null ? me.playCount : 0;
        int handCount = me != null && me.handCardIds != null ? me.handCardIds.Count : 0;

        DraggableCard.DropAllowed = !_playRequestPending && (
            (phase == GamePhase.Playing && isMyTurn && playCount > 0 && handCount > 0)
            || (phase == GamePhase.WaitingConfirm && _canRespond)
        );

        RefreshHandCardDragStates();
    }

    private void RefreshHandCardDragStates()
    {
        if (_handCardContainer == null) return;
        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var child = _handCardContainer.GetChild(i);
            var drag = child.GetComponent<DraggableCard>();
            if (drag == null) continue;
            int idx = drag.HandIndex;
            bool canDrag = DraggableCard.DropAllowed;
            if (canDrag && DraggableCard.CanDragCard != null)
                canDrag = DraggableCard.CanDragCard(idx);
            drag.SetDraggable(canDrag);

            bool showFlame = canDrag && _currentState != null
                && (GamePhase)_currentState.phase == GamePhase.WaitingConfirm;
            drag.SetRespondFlame(showFlame);
        }
    }

    private List<int> _handCardIds = new List<int>();

    private void ReconcileHandWithServer()
    {
        if (_handCardContainer == null || _currentState == null) return;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null) return;

        var serverIds = me.handCardIds ?? new List<int>();
        int childCount = _handCardContainer.childCount;
        int serverCount = serverIds.Count;

        for (int i = childCount - 1; i >= serverCount; i--)
        {
            Destroy(_handCardContainer.GetChild(i).gameObject);
        }

        int existingCount = Mathf.Min(childCount, serverCount);
        for (int i = 0; i < existingCount; i++)
        {
            var child = _handCardContainer.GetChild(i);
            ApplyCardSprite(child.gameObject, serverIds[i]);
            var drag = child.GetComponent<DraggableCard>();
            if (drag != null) drag.HandIndex = i;
        }

        _handCardIds.Clear();
        for (int i = 0; i < existingCount; i++)
        {
            _handCardIds.Add(serverIds[i]);
        }

        for (int i = existingCount; i < serverCount; i++)
        {
            AddCardToHand(serverIds[i]);
        }

        ReindexHandCards();

        if (_handCardArranger != null)
            _handCardArranger.ArrangeCards();
        RefreshHandCardDragStates();
    }

    private void DeleteCardFromHand(int cardId)
    {
        if (_handCardContainer == null) return;
        for (int i = _handCardContainer.childCount - 1; i >= 0; i--)
        {
            var child = _handCardContainer.GetChild(i);
            var drag = child.GetComponent<DraggableCard>();
            if (drag != null)
            {
                int idx = drag.HandIndex;
                var me = _currentState?.GetMe(_myPlayerId);
                var ids = me?.handCardIds;
                if (ids != null && idx >= 0 && idx < ids.Count && ids[idx] == cardId)
                {
                    Destroy(child.gameObject);
                    _handCardIds.RemoveAt(idx);
                    return;
                }
            }
        }
    }

    private void ReindexHandCards()
    {
        if (_handCardContainer == null || _currentState == null) return;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null) return;
        var serverIds = me.handCardIds ?? new List<int>();

        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var child = _handCardContainer.GetChild(i);
            var drag = child.GetComponent<DraggableCard>();
            if (drag == null) continue;

            var btn = child.GetComponent<Button>();

            drag.HandIndex = i;
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                int idx = i;
                btn.onClick.AddListener(() => OnHandCardClicked(idx));
            }
        }
    }

    private void AddCardToHand(int cardId)
    {
        if (_handCardContainer == null || _handCardPrefab == null) return;

        var go = Instantiate(_handCardPrefab, _handCardContainer);
        go.transform.localScale = Vector3.one * 0.65f;
        ApplyCardSprite(go, cardId);

        var btn = go.GetComponent<Button>();
        if (btn == null)
            btn = go.AddComponent<Button>();
        btn.onClick.RemoveAllListeners();
        int childCount = _handCardContainer.childCount;
        btn.onClick.AddListener(() =>
        {
            for (int j = 0; j < _handCardContainer.childCount; j++)
            {
                var c = _handCardContainer.GetChild(j);
                if (c.gameObject == go)
                {
                    OnHandCardClicked(j);
                    return;
                }
            }
        });

        var drag = go.GetComponent<DraggableCard>();
        if (drag == null)
            drag = go.AddComponent<DraggableCard>();
        drag.HandIndex = childCount - 1;

        _handCardIds.Add(cardId);
    }

    private void OnHandCardClicked(int index)
    {
        if (_currentState == null) return;

        var phase = (GamePhase)_currentState.phase;

        if (_currentState.IsMyTurn(_myPlayerId) && phase == GamePhase.Playing)
        {
            _client?.PlayCard(index);
        }
        else if (_currentState.IsMyTurn(_myPlayerId) && phase == GamePhase.DiscardSelect)
        {
            _client?.SendDiscardSelect(index);
        }
    }

    private bool CardCanBeDragged(int handIndex)
    {
        if (_currentState == null) return false;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null || me.handCardIds == null) return false;
        if (handIndex < 0 || handIndex >= me.handCardIds.Count) return false;

        if ((GamePhase)_currentState.phase == GamePhase.Playing)
            return true;

        if ((GamePhase)_currentState.phase == GamePhase.WaitingConfirm && _canRespond)
        {
            int cardId = me.handCardIds[handIndex];
            var c = CardLibrary.GetCardById(cardId);
            return c != null && c.keyword == CardKeyword.Response;
        }

        return false;
    }

    private bool CanEndTurn()
    {
        if (_currentState == null) return false;
        if ((GamePhase)_currentState.phase != GamePhase.Playing) return false;
        if (!_currentState.IsMyTurn(_myPlayerId)) return false;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null) return false;

        int handCount = me.handCardIds != null ? me.handCardIds.Count : 0;
        return me.playCount <= 0 || handCount <= 0;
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
            bool canEnd = CanEndTurn();
            _endTurnButton.interactable = canEnd;
            UIStyleConfig.ApplyButtonStyle(_endTurnButton, isPrimary: canEnd);
        }
    }

    private void HandleConfirmRequest(ConfirmRequestDTO info)
    {
        bool isMyPlay = info.playedByPlayerId == _myPlayerId;
        _canRespond = info.canRespond && !isMyPlay;
        _playRequestPending = false;

        if (_canRespond && _respondFlameSound != null)
            AudioManager.PlaySFX(_respondFlameSound);

        if (_currentState != null)
            _currentState.phase = (int)GamePhase.WaitingConfirm;

        UpdateDropAllowed();

        if (info.card != null)
        {
            if (isMyPlay)
            {
                ShowCardInCenter(info.card.cardId);
            }
            else
            {
                PlayOpponentCardAnimation(info.card.cardId);
            }
        }

        if (isMyPlay)
        {
            if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
            _client?.ConfirmPlay();
            return;
        }

        if (_confirmButton != null)
            _confirmButton.gameObject.SetActive(true);
    }

    private void HandleResolve(ResolveDTO info)
    {
        _canRespond = false;
        _playRequestPending = false;
        ClearCenterCard();
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);

        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[GameController] HandleResolve JSON parse failed: {ex.Message}");
        }

        ReconcileHandWithServer();

        ShowGamePanel();

        ShowResolvePanel(info);
    }

    private void ShowResolvePanel(ResolveDTO info)
    {
        if (_resolvePanel == null || info == null) return;

        var card = CardLibrary.GetCardById(info.cardId);
        if (_resolveCardNameText != null)
            _resolveCardNameText.text = card != null ? card.cardName : $"卡牌#{info.cardId}";

        bool hasEffect = false;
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
            hasEffect = parts.Count > 0;
            _resolveDetailText.text = hasEffect ? string.Join(" / ", parts) : "";
        }

        StartCoroutine(UIAnimationHelper.FadeInPanel(_resolvePanel));

        CanvasGroup cg = _resolvePanel.GetComponent<CanvasGroup>();
        if (!hasEffect && cg != null)
            cg.blocksRaycasts = false;

        float delay = hasEffect ? 2.5f : 0.5f;
        StartCoroutine(HideResolvePanelAfterDelay(delay));
    }

    private System.Collections.IEnumerator HideResolvePanelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_resolvePanel != null)
            yield return UIAnimationHelper.FadeOutPanel(_resolvePanel);
    }

    private System.Collections.IEnumerator ShowTurnBanner(GameObject banner)
    {
        if (banner == null) yield break;
        banner.SetActive(true);
        yield return UIAnimationHelper.FadeInPanel(banner, 0.3f);
        yield return new WaitForSeconds(1f);
        yield return UIAnimationHelper.FadeOutPanel(banner, 0.3f);
        banner.SetActive(false);
    }

    private void OnEndTurnClicked()
    {
        if (!CanEndTurn()) return;
        _client?.EndTurn();
        if (_turnEndBanner != null)
            StartCoroutine(ShowTurnBanner(_turnEndBanner));
    }

    private void HandleGameEnd(GameEndInfo info)
    {
        HideAllPanels();
        if (_endPanel == null) return;
        EnsureRootVisible();
        StartCoroutine(UIAnimationHelper.FadeInPanel(_endPanel));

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
        AudioManager.PlayLobbyMusic(AudioManager.SwitchDelay);
        _currentState = null;
        _initialDrawCards = null;
        _selectedIndices.Clear();
        _canRespond = false;
        _playRequestPending = false;
        _handCardIds.Clear();
        HideAllPanels();

        if (_lobbyPage != null)
        {
            LobbyController.SetSharedClient(_client);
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

    private string FormatCardName(CardInfo card)
    {
        if (card == null) return "";
        return $"[{FormatCardType(card.cardType)}]{card.cardName}";
    }

    private string FormatCardName(GameCard card)
    {
        if (card == null) return "";
        return $"[{FormatCardType((int)card.cardType)}]{card.cardName}";
    }

    private string FormatCardType(int cardType)
    {
        return cardType switch
        {
            0 => "行动",
            1 => "法术",
            2 => "技能",
            3 => "特殊",
            _ => ""
        };
    }

    private string FormatCardEffects(CardInfo card)
    {
        if (card == null || card.effects == null) return "";
        return FormatEffectDescriptions(card.effects);
    }

    private string FormatCardEffects(GameCard card)
    {
        if (card == null || card.effects == null) return "";
        return FormatEffectDescriptions(card.effects);
    }

    private string FormatEffectDescriptions(List<CardEffect> effects)
    {
        var parts = new List<string>();
        foreach (var e in effects)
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

    private void ShowErrorTip(string msg)
    {
        if (_errorTipText == null) return;

        if (_errorTipCoroutine != null)
            StopCoroutine(_errorTipCoroutine);

        _errorTipCoroutine = StartCoroutine(UIAnimationHelper.ShowTempText(_errorTipText, msg, 3f));
    }

    private void PlayOpponentCardAnimation(int cardId)
    {
        bool canAnimate = _opponentHandContainer != null && _centerCardArea != null
            && _opponentHandContainer.childCount > 0 && _rootCanvas != null;

        if (!canAnimate)
        {
            ShowCardInCenter(cardId);
            return;
        }

        RectTransform lastCardBack = _opponentHandContainer.GetChild(_opponentHandContainer.childCount - 1) as RectTransform;
        if (lastCardBack == null)
        {
            ShowCardInCenter(cardId);
            return;
        }

        GameObject animGo = Instantiate(_centerCardPrefab, _rootCanvas.transform, true);
        animGo.transform.SetAsLastSibling();
        animGo.transform.localScale = Vector3.one * 0.75f;

        StripInteractiveComponents(animGo);
        ApplyCardSprite(animGo, cardId);

        RectTransform animRt = animGo.GetComponent<RectTransform>();
        if (animRt == null)
        {
            Destroy(animGo);
            ShowCardInCenter(cardId);
            return;
        }

        Camera cam = _rootCanvas.worldCamera;
        RectTransform canvasRect = _rootCanvas.transform as RectTransform;

        Vector2 backLocalPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(cam, lastCardBack.position),
            cam,
            out backLocalPos);

        RectTransform centerRt = _centerCardArea as RectTransform;
        Vector2 centerLocalPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(cam, centerRt != null ? centerRt.position : Vector3.zero),
            cam,
            out centerLocalPos);

        animRt.anchoredPosition = backLocalPos;
        StartCoroutine(OpponentCardFlyCoroutine(animGo, animRt, backLocalPos, centerLocalPos, cardId));
    }

    private IEnumerator OpponentCardFlyCoroutine(GameObject animGo, RectTransform animRt, Vector2 fromPos, Vector2 toPos, int cardId)
    {
        float duration = 0.3f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInQuad(Mathf.Clamp01(elapsed / duration));
            animRt.anchoredPosition = Vector2.Lerp(fromPos, toPos, t);
            yield return null;
        }
        animRt.anchoredPosition = toPos;

        Destroy(animGo);

        if (_centerCardCache != null)
        {
            _centerCardCache.SetActive(false);
            ClearCenterCard();
        }
        ShowCardInCenter(cardId);
    }

    private void ShowCardInCenter(int cardId)
    {
        if (_centerCardArea == null || _centerCardPrefab == null) return;

        if (_centerCardCache == null)
        {
            _centerCardCache = Instantiate(_centerCardPrefab, _centerCardArea);
            _centerCardCache.transform.localScale = Vector3.one * 0.75f;
            StripInteractiveComponents(_centerCardCache);
        }
        else
        {
            _centerCardCache.transform.SetParent(_centerCardArea, false);
            _centerCardCache.SetActive(true);
        }

        ApplyCardSprite(_centerCardCache, cardId);

        var cg = _centerCardCache.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = _centerCardCache.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        if (_centerFadeCoroutine != null)
            StopCoroutine(_centerFadeCoroutine);
        _centerFadeCoroutine = StartCoroutine(UIAnimationHelper.FadePageIn(_centerCardCache, 0.15f));
    }

    private void StripInteractiveComponents(GameObject go)
    {
        var hoverable = go.GetComponent<HoverableCard>();
        if (hoverable != null) Destroy(hoverable);
        var floating = go.GetComponent<FloatingCard>();
        if (floating != null) Destroy(floating);
        var draggable = go.GetComponent<DraggableCard>();
        if (draggable != null) Destroy(draggable);
        var btn = go.GetComponent<Button>();
        if (btn != null) Destroy(btn);
    }

    private void ClearCenterCard()
    {
        if (_centerCardCache != null)
        {
            Destroy(_centerCardCache);
            _centerCardCache = null;
        }
    }

    private IEnumerator DrawCardSequence(int cardId)
    {
        AudioManager.PlaySFX(AudioManager.Instance?.DrawCardSound);

        RectTransform drawPileRect = null;
        if (_drawPileCountText != null)
            drawPileRect = _drawPileCountText.rectTransform;

        Canvas rootCanvas = _handCardContainer?.GetComponentInParent<Canvas>()?.rootCanvas;

        GameObject tempCard = null;
        if (_handCardPrefab != null)
        {
            tempCard = Instantiate(_handCardPrefab, rootCanvas?.transform ?? _handCardContainer);
            tempCard.transform.localScale = Vector3.one * 0.5f;
            ApplyCardSprite(tempCard, cardId);
        }

        if (tempCard == null) yield break;

        RectTransform tempRect = tempCard.GetComponent<RectTransform>();
        RectTransform canvasRect = rootCanvas?.transform as RectTransform;

        Vector2 startPos = Vector2.zero;
        if (drawPileRect != null && canvasRect != null)
        {
            Vector2 screenP = RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, drawPileRect.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenP, rootCanvas.worldCamera, out startPos);
        }

        Vector2 endPos = Vector2.zero;
        if (_handCardContainer != null && canvasRect != null)
        {
            Vector2 screenP = RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, _handCardContainer.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenP, rootCanvas.worldCamera, out endPos);
            endPos += new Vector2(0f, 0f);
        }

        float duration = 0.4f;
        float elapsed = 0f;
        float arcHeight = 80f;
        Vector3 startScale = Vector3.one * 0.5f;
        Vector3 endScale = Vector3.one * 0.65f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            Vector2 lerped = Vector2.Lerp(startPos, endPos, t);
            float arc = Mathf.Sin(t * Mathf.PI) * arcHeight;
            tempRect.anchoredPosition = new Vector2(lerped.x, lerped.y + arc);
            tempRect.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        Destroy(tempCard);

        AddCardToHand(cardId);
        _handCardArranger?.ArrangeCards();
    }

    private void OnConfirmClicked()
    {
        ClearAllRespondFlames();
        _client?.ConfirmPlay();
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
    }

    private void ClearAllRespondFlames()
    {
        if (_handCardContainer == null) return;
        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var drag = _handCardContainer.GetChild(i).GetComponent<DraggableCard>();
            if (drag != null) drag.SetRespondFlame(false);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Preview: Flame ON")]
    private void PreviewFlameOn()
    {
        if (!Application.isPlaying) return;
        if (_handCardContainer == null) return;

        if (_handCardContainer.childCount == 0 && _handCardPrefab != null)
        {
            int count = 5;
            for (int i = 0; i < count; i++)
            {
                var go = Instantiate(_handCardPrefab, _handCardContainer);
                var drag = go.GetComponent<DraggableCard>();
                if (drag != null) drag.HandIndex = i;
            }
            _handCardArranger?.ArrangeCards();
            FloatingCard.Enabled = true;
        }

        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var drag = _handCardContainer.GetChild(i).GetComponent<DraggableCard>();
            if (drag != null) drag.SetRespondFlame(true);
        }
    }

    [ContextMenu("Preview: Flame OFF")]
    private void PreviewFlameOff()
    {
        if (!Application.isPlaying) return;
        ClearAllRespondFlames();
    }
#endif

    public void OnCardDroppedToCenter(int handIndex, DraggableCard card)
    {
        if (_currentState == null) return;

        if ((GamePhase)_currentState.phase == GamePhase.Playing && _currentState.IsMyTurn(_myPlayerId))
        {
            if (card != null)
            {
                var me = _currentState.GetMe(_myPlayerId);
                int cardId = (me != null && handIndex >= 0 && handIndex < me.handCardIds.Count)
                    ? me.handCardIds[handIndex] : 0;
                _handCardIds.Remove(cardId);
                Destroy(card.gameObject);
                _handCardArranger?.ArrangeCards();
            }
            _client?.PlayCard(handIndex);
            _playRequestPending = true;
            UpdateDropAllowed();
            return;
        }

        if (_canRespond)
        {
            var me = _currentState.GetMe(_myPlayerId);
            if (me != null && handIndex >= 0 && handIndex < me.handCardIds.Count)
            {
                var c = CardLibrary.GetCardById(me.handCardIds[handIndex]);
                if (c != null && c.keyword == CardKeyword.Response)
                {
                    if (card != null)
                    {
                        int cardId = me.handCardIds[handIndex];
                        _handCardIds.Remove(cardId);
                        Destroy(card.gameObject);
                        _handCardArranger?.ArrangeCards();
                        ShowCardInCenter(cardId);
                    }
                    _client?.PlayRespond(handIndex);
                    _playRequestPending = true;
                    UpdateDropAllowed();
                }
            }
        }
    }

    private void ApplyGameStyles()
    {
        UIStyleConfig.ApplyButtonStyle(_drawConfirmButton, isPrimary: true);
        UIStyleConfig.ApplyButtonStyle(_endTurnButton);
        UIStyleConfig.ApplyButtonStyle(_endReturnButton);
        UIStyleConfig.ApplyButtonStyle(_confirmButton, isPrimary: true);

        UIStyleConfig.ApplyTextStyle(_drawHintText, isHeader: true);
        UIStyleConfig.ApplyTextStyle(_myNameText, isHeader: true);
        UIStyleConfig.ApplyTextStyle(_opponentNameText, isHeader: true);
        UIStyleConfig.ApplyTextStyle(_turnIndicatorText, isTitle: true);
        UIStyleConfig.ApplyTextStyle(_endResultText, isTitle: true);
        UIStyleConfig.ApplyTextStyle(_resolveCardNameText, isHeader: true);
        UIStyleConfig.ApplyTextStyle(_choiceCardNameText, isHeader: true);
        UIStyleConfig.ApplyTextStyle(_resolveDetailText);
        UIStyleConfig.ApplyTextStyle(_endScoreText);
        UIStyleConfig.ApplyTextStyle(_errorTipText);
        UIStyleConfig.ApplyTextStyle(_myScoreText);
        UIStyleConfig.ApplyTextStyle(_myPlayCountText);
        UIStyleConfig.ApplyTextStyle(_myDiscardCountText);
        UIStyleConfig.ApplyTextStyle(_myBuffsText);
        UIStyleConfig.ApplyTextStyle(_myDamageTakenText);
        UIStyleConfig.ApplyTextStyle(_opponentScoreText);
        UIStyleConfig.ApplyTextStyle(_opponentCardCountText);
        UIStyleConfig.ApplyTextStyle(_opponentDiscardCountText);
        UIStyleConfig.ApplyTextStyle(_opponentBuffsText);
        UIStyleConfig.ApplyTextStyle(_opponentPlayCountText);
        UIStyleConfig.ApplyTextStyle(_opponentDamageTakenText);
        UIStyleConfig.ApplyTextStyle(_drawPileCountText);
        UIStyleConfig.ApplyTextStyle(_fieldCardText);
        UIStyleConfig.ApplyTextStyle(_pendingCardText);

        StyleGamePanel(_drawPanel);
        StyleGamePanel(_gamePanel);
        StyleGamePanel(_resolvePanel);
        StyleGamePanel(_choicePanel);
        StyleGamePanel(_endPanel);


    }

    private void StyleGamePanel(GameObject panel)
    {
        if (panel == null) return;

        var image = panel.GetComponent<Image>();
        if (image != null)
            UIStyleConfig.ApplyPanelStyle(image);

        UIHelper.GetOrAddCanvasGroup(panel);

        var childButtons = panel.GetComponentsInChildren<Button>(true);
        foreach (var btn in childButtons)
            UIStyleConfig.ApplyButtonStyle(btn);

        var childTexts = panel.GetComponentsInChildren<TMP_Text>(true);
        foreach (var txt in childTexts)
            UIStyleConfig.ApplyTextStyle(txt);
    }
}
