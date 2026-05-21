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
    [SerializeField] private Transform _drawPileArea;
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
    [SerializeField] private Button _endPlayAgainButton;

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
    [SerializeField] private AudioClip[] _respondSounds;

    private Client _client;
    private int _myPlayerId;
    private Coroutine _pageFadeCoroutine;

    private ClientGameState _currentState;
    private List<CardInfo> _initialDrawCards;
    private readonly HashSet<int> _selectedIndices = new HashSet<int>();

    private bool _canRespond;
    private List<int> _respondableHandIndices;
    private bool _playRequestPending;
    private int _pendingPlayHandIndex = -1;

    private GameObject _centerCardCache;
    private Coroutine _centerFadeCoroutine;
    private Canvas _rootCanvas;
    private int _pendingChoiceIndex = -1;
    private int _pendingHandIndex = -1;
    private bool _isLocalChoice;
    private List<GameObject> _drawPileStack = new List<GameObject>();
    private int _lastDrawPileCount = -1;
    private int _lastOpponentHandCount = -1;
    private Coroutine _gamePanelFadeCoroutine;
    private bool _hasResolved;
    private Coroutine _drawAnimCoroutine;
    private List<int> _discardSelectedIndices = new List<int>();
    private int _pendingDiscardCount;
    private Coroutine _discardUIUpdateCoroutine;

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

            _client.OnGameError += ShowErrorTip;
            _client.OnGameResponseInfo += HandleResponseInfo;
            _client.OnGameNoResponse += HandleNoResponse;
            _client.OnGameEndTurnRequest += HandleEndTurnRequest;
            _client.OnGamePlayCardRequest += HandlePlayCardRequest;
            _client.OnGameInitialDraw += HandleGameInitialDraw;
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

            _client.OnGameError -= ShowErrorTip;
            _client.OnGameResponseInfo -= HandleResponseInfo;
            _client.OnGameNoResponse -= HandleNoResponse;
            _client.OnGameEndTurnRequest -= HandleEndTurnRequest;
            _client.OnGamePlayCardRequest -= HandlePlayCardRequest;
            _client.OnGameInitialDraw -= HandleGameInitialDraw;
        }
        DraggableCard.OnCardDroppedOnCenter -= OnCardDroppedToCenter;
        DraggableCard.CanDragCard = null;
        DraggableCard.DropAllowed = false;
        _playRequestPending = false;
    }

    private void HideAllPanels(bool keepChoicePanel = false)
    {
        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null) _gamePanel.SetActive(false);
        if (_endPanel != null) _endPanel.SetActive(false);
        if (!keepChoicePanel && _choicePanel != null) _choicePanel.SetActive(false);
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
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 14;
        layout.padding = new RectOffset(20, 20, 8, 8);
    }

    private void EnsureChoiceCardNameText()
    {
        if (_choiceCardNameText != null) return;

        var nameGo = new GameObject("CardName", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        nameGo.transform.SetParent(_choicePanel.transform, false);
        nameGo.transform.SetAsFirstSibling();

        var rt = (RectTransform)nameGo.transform;
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, -24);
        rt.sizeDelta = new Vector2(460, 36);

        _choiceCardNameText = nameGo.GetComponent<TMP_Text>();
        _choiceCardNameText.alignment = TextAlignmentOptions.Center;
        _choiceCardNameText.color = new Color(0.3f, 0.6f, 1f, 1f);
        _choiceCardNameText.fontStyle = FontStyles.Bold;
        UIStyleConfig.ApplyTextStyle(_choiceCardNameText, isHeader: true);
    }

    private void CreateStyledChoiceOption(int index, ClientChoiceOption option)
    {
        if (_choiceOptionPrefab == null) return;

        var go = Instantiate(_choiceOptionPrefab, _choiceOptionsContainer);

        var btn = go.GetComponent<Button>();
        if (btn != null)
        {
            int idx = index;
            btn.onClick.AddListener(() => OnChoiceOptionClicked(idx));
        }

        var text = go.GetComponentInChildren<TMP_Text>();
        if (text != null)
        {
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.margin = new Vector4(20, 0, 20, 0);
            text.color = Color.white;
            text.fontSize = 18;

            var parts = new List<string> { option.description };
            if (option.effects != null && option.effects.Count > 0)
            {
                foreach (var e in option.effects)
                {
                    string keyStr = CardEffectHelper.GetEffectDisplayName(e.key);
                    if (e.key == "clear_self_buffs" || e.key == "clear_opponent_buffs" || e.key == "clear_field")
                        keyStr = null;
                    if (keyStr != null)
                        parts.Add($"<color=#FFC040>| {keyStr}{e.value}</color>");
                }
            }
            text.text = string.Join(" ", parts);
        }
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

        if (_endPlayAgainButton != null)
            _endPlayAgainButton.onClick.AddListener(OnPlayAgainClicked);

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

    private void HandleGameInitialDraw(InitialDrawInfo info)
    {
        ReceiveInitialDraw(info);
    }

    private void HandleInitialDraw(InitialDrawInfo info)
    {
        _initialDrawCards = info.cards;
        _selectedIndices.Clear();
        _canRespond = false;
        _respondableHandIndices = null;

        ShowDrawPanel(info);
    }

    private void ShowDrawPanel(InitialDrawInfo info)
    {
        HideAllPanels();
        if (_gamePanel != null)
            _gamePanel.SetActive(true);
        if (_drawPanel == null) return;
        EnsureRootVisible();
        StartCoroutine(UIAnimationHelper.FadeInPanel(_drawPanel));

        var drawImg = _drawPanel.GetComponent<Image>();
        if (drawImg != null) drawImg.color = new Color(0f, 0f, 0f, 0f);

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
            _drawHintText.text = info.firstPlayerId == _myPlayerId ? "你是先手! 请选择5张手牌" : "请选择5张手牌";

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
        StartCoroutine(TryAutoPlayChaos());
    }

    private IEnumerator DelayedInitHand()
    {
        yield return null;
        ReconcileHandWithServer();
    }

    private void HandleChoiceRequest(ChoiceRequestInfo info)
    {
        if (_choicePanel == null) return;
        EnsureRootVisible();

        _choicePanel.SetActive(true);

        var panelRt = (RectTransform)_choicePanel.transform;
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.pivot = new Vector2(0.5f, 0.5f);
        panelRt.anchoredPosition = Vector2.zero;
        panelRt.sizeDelta = new Vector2(520, 420);

        var panelImage = _choicePanel.GetComponent<Image>();
        if (panelImage != null)
            panelImage.color = new Color(0f, 0f, 0f, 0.45f);

        EnsureChoiceCardNameText();
        if (_choiceCardNameText != null && info != null)
        {
            _choiceCardNameText.text = info.cardName;
            _choiceCardNameText.gameObject.SetActive(true);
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
                    CreateStyledChoiceOption(i, info.options[i]);
                }
            }
        }

        _choicePanel.transform.localScale = Vector3.one * 0.1f;
        StartCoroutine(UIAnimationHelper.ScalePopIn(panelRt, 0.35f));
    }

    private void OnChoiceOptionClicked(int index)
    {
        if (_pendingPlayHandIndex >= 0)
        {
            int playIdx = _pendingPlayHandIndex;
            _pendingPlayHandIndex = -1;
            _choicePanel.SetActive(false);
            _client?.PlayCard(playIdx, index);
            return;
        }

        _pendingChoiceIndex = index;
        if (_choicePanel != null)
        {
            StartCoroutine(HideChoiceModal());
        }
        else
        {
            _client?.SelectChoice(index);
            _pendingChoiceIndex = -1;
        }
    }

    private IEnumerator HideChoiceModal()
    {
        yield return UIAnimationHelper.ScalePopOut((RectTransform)_choicePanel.transform, 0.2f);
        _choicePanel.SetActive(false);

        if (_pendingChoiceIndex >= 0)
        {
            int idx = _pendingChoiceIndex;
            _pendingChoiceIndex = -1;
            _client?.SelectChoice(idx);
        }
    }

    private void ShowChoicePanelForCard(GameCard gameCard)
    {
        if (_choicePanel == null || gameCard?.choiceOptions == null) return;
        _choicePanel.SetActive(true);
        if (_choiceCardNameText != null)
            _choiceCardNameText.text = gameCard.cardName;
        if (_choiceOptionsContainer != null)
        {
            foreach (Transform child in _choiceOptionsContainer)
                Destroy(child.gameObject);
            for (int i = 0; i < gameCard.choiceOptions.Count; i++)
            {
                var opt = gameCard.choiceOptions[i];
                var clientOpt = new ClientChoiceOption
                {
                    description = opt.description,
                    effects = opt.effects
                };
                CreateStyledChoiceOption(i, clientOpt);
            }
        }
    }

    private void HandleTurnStart(TurnStartInfo info)
    {
        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[GameController] HandleTurnStart JSON parse failed: {ex.Message}");
        }

        _playRequestPending = false;
        ShowGamePanel();
        RefreshTurnIndicator();
        StartCoroutine(TryAutoPlayChaos());

        if (_currentState != null && _currentState.IsMyTurn(_myPlayerId))
        {
            if (_turnStartBanner != null)
                StartCoroutine(ShowTurnBanner(_turnStartBanner));
        }
        UpdateDropAllowed();
        StartCoroutine(TryAutoPlayChaos());
    }

    private bool HasChaosBuff()
    {
        if (_currentState == null) return false;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null || me.buffs == null) return false;
        foreach (var b in me.buffs)
            if (b.chaosBuff) return true;
        return false;
    }

    private IEnumerator TryAutoPlayChaos()
    {
        yield return null;
        yield return null;

        if (!HasChaosBuff()) yield break;
        if (_currentState == null) yield break;
        if (!_currentState.IsMyTurn(_myPlayerId)) yield break;
        if ((GamePhase)_currentState.phase != GamePhase.Playing) yield break;

        var me = _currentState.GetMe(_myPlayerId);
        if (me == null || me.playCount <= 0 || me.handCardIds == null || me.handCardIds.Count == 0) yield break;

        int selectedIndex = SelectChaosCard(me);
        if (selectedIndex < 0) yield break;

        if (_handCardContainer == null) yield break;
        DraggableCard dragCard = null;
        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var child = _handCardContainer.GetChild(i);
            var dc = child.GetComponent<DraggableCard>();
            if (dc != null && dc.HandIndex == selectedIndex)
            {
                dragCard = dc;
                break;
            }
        }

        if (dragCard != null)
            OnCardDroppedToCenter(selectedIndex, dragCard);
    }

    private int SelectChaosCard(ClientPlayerState me)
    {
        var ids = new List<int>();
        for (int i = 0; i < me.handCardIds.Count; i++)
        {
            var c = CardLibrary.GetCardById(me.handCardIds[i]);
            if (c != null && c.mustPlayFirst)
                ids.Add(i);
        }
        if (ids.Count > 0)
            return ids[UnityEngine.Random.Range(0, ids.Count)];
        return UnityEngine.Random.Range(0, me.handCardIds.Count);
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
            if (!_gamePanel.activeSelf || _gamePanel.GetComponent<CanvasGroup>()?.alpha < 0.9f)
            {
                if (_gamePanelFadeCoroutine != null)
                    StopCoroutine(_gamePanelFadeCoroutine);
                _gamePanelFadeCoroutine = StartCoroutine(UIAnimationHelper.FadeInPanel(_gamePanel));
            }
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

        UpdateDrawPileVisual(_currentState.sharedDrawPileCount);

        if (_fieldCardText != null)
            _fieldCardText.text = FormatFieldCard(_currentState.fieldCardId);

        UpdateDropAllowed();

        RefreshTurnIndicator();

        if (opponent != null && _lastOpponentHandCount >= 0 && opponent.handCardCount > _lastOpponentHandCount)
        {
            int drawCount = opponent.handCardCount - _lastOpponentHandCount;
            StartCoroutine(AnimateOpponentDrawBatch(drawCount));
        }
        else
        {
            RefreshOpponentHand();
        }

        if (opponent != null)
            _lastOpponentHandCount = opponent.handCardCount;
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
        bool isDiscardSelect = _currentState != null
            && (GamePhase)_currentState.phase == GamePhase.DiscardSelect
            && _currentState.IsMyTurn(_myPlayerId);
        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var child = _handCardContainer.GetChild(i);
            var drag = child.GetComponent<DraggableCard>();
            if (drag == null) continue;
            int idx = drag.HandIndex;
            bool canDrag = DraggableCard.DropAllowed;
            if (canDrag && DraggableCard.CanDragCard != null)
                canDrag = DraggableCard.CanDragCard(idx);

            if (isDiscardSelect)
                drag.SetDraggable(true);
            else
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

    private IEnumerator AnimateDrawBatch(List<int> cardIds)
    {
        foreach (var cardId in cardIds)
        {
            yield return AnimateSelfDraw(cardId);
        }
        ReindexHandCards();
        RefreshHandCardDragStates();
        _drawAnimCoroutine = null;
    }

    private IEnumerator AnimateOpponentDrawBatch(int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return AnimateOpponentDraw();
        }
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

        if (_pendingDiscardCount > 0)
        {
            OnDiscardCardClicked(index);
            return;
        }

        if (_currentState.IsMyTurn(_myPlayerId) && (GamePhase)_currentState.phase == GamePhase.DiscardSelect)
        {
            _client?.SendDiscardSelect(new int[] { index });
        }
    }

    private bool CardCanBeDragged(int handIndex)
    {
        if (_currentState == null) return false;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null || me.handCardIds == null) return false;
        if (handIndex < 0 || handIndex >= me.handCardIds.Count) return false;

        if ((GamePhase)_currentState.phase == GamePhase.Playing)
        {
            if (me.buffs != null)
            {
                foreach (var b in me.buffs)
                    if (b.chaosBuff) return false;
            }
            for (int i = 0; i < me.handCardIds.Count; i++)
            {
                var c = CardLibrary.GetCardById(me.handCardIds[i]);
                if (c != null && c.mustPlayFirst)
                    return i == handIndex;
            }
            return true;
        }

        if ((GamePhase)_currentState.phase == GamePhase.WaitingConfirm && _canRespond
            && _respondableHandIndices != null)
        {
            return _respondableHandIndices.Contains(handIndex);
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
        }
    }

    private void HandleConfirmRequest(ConfirmRequestDTO info)
    {
        bool isMyPlay = info.playedByPlayerId == _myPlayerId;
        _playRequestPending = false;
        _hasResolved = false;

        if (_currentState != null)
            _currentState.phase = (int)GamePhase.WaitingConfirm;

        if (info.card != null)
        {
            if (isMyPlay)
            {
                _canRespond = false;
                _respondableHandIndices = null;
                UpdateDropAllowed();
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

        StartCoroutine(HandleOpponentConfirmCoroutine(info));
    }

    private IEnumerator HandleOpponentConfirmCoroutine(ConfirmRequestDTO info)
    {
        if (info.card != null)
            yield return new WaitForSeconds(0.5f);

        _canRespond = info.canRespond;
        _respondableHandIndices = _canRespond ? info.respondableHandIndices : null;

        if (_canRespond && _respondFlameSound != null)
            AudioManager.PlaySFX(_respondFlameSound);

        UpdateDropAllowed();

        if (_confirmButton != null)
        {
            _confirmButton.gameObject.SetActive(true);
            var confirmLabel = _confirmButton.GetComponentInChildren<TMP_Text>();
            if (confirmLabel != null)
                confirmLabel.text = "确认";
        }
    }

    private void HandleResolve(ResolveDTO info)
    {
        _canRespond = false;
        _respondableHandIndices = null;
        _playRequestPending = true;
        _hasResolved = true;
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

        StartCoroutine(HandleResolveSequence(info));
    }

    private IEnumerator HandleResolveSequence(ResolveDTO info)
    {
        yield return StartCoroutine(ReconcileHandCoroutine());
        ShowGamePanel();

        if (info.pendingDiscardCount > 0)
        {
            if (_currentState != null && _currentState.IsMyTurn(_myPlayerId))
                ShowDiscardMode(info.pendingDiscardCount);
            yield break;
        }

        ShowResolvePanel(info);

        bool hasEffect = false;
        if (info.physicalDamage != 0 || info.magicDamage != 0 || info.trueDamage != 0
            || info.poison != 0 || info.shield != 0 || info.heal != 0 || info.hpLoss != 0)
            hasEffect = true;

        float delay = hasEffect ? 2.5f : 0.5f;
        yield return new WaitForSeconds(delay);

        if (_resolvePanel != null)
            yield return UIAnimationHelper.FadeOutPanel(_resolvePanel);

        _client?.SendResolveComplete();
    }

    private IEnumerator ReconcileHandCoroutine()
    {
        if (_handCardContainer == null || _currentState == null) yield break;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null) yield break;

        var serverIds = me.handCardIds ?? new List<int>();
        int childCount = _handCardContainer.childCount;
        int serverCount = serverIds.Count;

        var oldIds = new List<int>(_handCardIds);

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

        var newCardIds = new List<int>();
        for (int i = existingCount; i < serverCount; i++)
        {
            newCardIds.Add(serverIds[i]);
        }

        if (newCardIds.Count > 0 && oldIds.Count > 0)
        {
            if (_drawAnimCoroutine != null)
                StopCoroutine(_drawAnimCoroutine);
            ReindexHandCards();
            RefreshHandCardDragStates();
            _drawAnimCoroutine = StartCoroutine(AnimateDrawBatch(newCardIds));
            yield return _drawAnimCoroutine;
        }
        else
        {
            for (int i = existingCount; i < serverCount; i++)
            {
                AddCardToHand(serverIds[i]);
            }
            ReindexHandCards();
            if (_handCardArranger != null)
                _handCardArranger.ArrangeCards();
            RefreshHandCardDragStates();
        }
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
        if (_endTurnButton != null)
        {
            _endTurnButton.interactable = false;
            var colors = _endTurnButton.colors;
            colors.normalColor = Color.white;
            _endTurnButton.colors = colors;
        }
        if (_turnEndBanner != null)
            StartCoroutine(ShowTurnBannerAndSendEndTurn());
    }

    private IEnumerator ShowTurnBannerAndSendEndTurn()
    {
        if (_turnEndBanner != null)
        {
            yield return StartCoroutine(ShowTurnBanner(_turnEndBanner));
        }
        _client?.EndTurn();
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
                _endResultText.text = "你赢了!";
                _endResultText.color = Color.green;
            }
            else if (info.winnerPlayerId == -1)
            {
                _endResultText.text = "平局!";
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

        if (_endPlayAgainButton == null && _endPanel != null)
        {
            var existing = _endPanel.transform.Find("PlayAgainButton");
            if (existing == null)
            {
                var btnGo = new GameObject("PlayAgainButton", typeof(RectTransform));
                btnGo.transform.SetParent(_endPanel.transform, false);
                var btn = btnGo.AddComponent<Button>();
                var image = btnGo.AddComponent<Image>();
                image.color = new Color(0.2f, 0.5f, 0.2f, 0.8f);

                var textGo = new GameObject("Text", typeof(RectTransform));
                textGo.transform.SetParent(btnGo.transform, false);
                var text = textGo.AddComponent<TMP_Text>();
                text.text = "再来一局";
                text.fontSize = 28;
                text.alignment = TextAlignmentOptions.Center;
                text.color = Color.white;
                text.font = TMP_Settings.defaultFontAsset;

                var textRt = (RectTransform)textGo.transform;
                textRt.anchorMin = Vector2.zero;
                textRt.anchorMax = Vector2.one;
                textRt.sizeDelta = Vector2.zero;

                var btnRt = (RectTransform)btnGo.transform;
                btnRt.anchorMin = new Vector2(0.5f, 0.15f);
                btnRt.anchorMax = new Vector2(0.5f, 0.15f);
                btnRt.sizeDelta = new Vector2(180, 50);
                btnRt.anchoredPosition = new Vector2(0, 0);

                btn.onClick.AddListener(OnPlayAgainClicked);
            }
        }
    }

    private void OnEndReturnClicked()
    {
        if (_endPanel != null) _endPanel.SetActive(false);
        ReturnToLobby();
    }

    private void OnPlayAgainClicked()
    {
        if (_endPanel != null) _endPanel.SetActive(false);
        _client?.RequestGameStart();
    }

    public void ReturnToLobby()
    {
        AudioManager.PlayLobbyMusic(AudioManager.SwitchDelay);
        _currentState = null;
        _initialDrawCards = null;
        _selectedIndices.Clear();
        _canRespond = false;
        _respondableHandIndices = null;
        _playRequestPending = false;
        _handCardIds.Clear();
        HideAllPanels();

        _client?.LeaveRoom();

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
        return $"场地: {card.cardName}";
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
        AudioManager.PlaySFX(AudioManager.Instance?.PlayCardSound);
        Debug.Log($"[Anim] PlayOpponentCardAnimation cardId={cardId} opponentHandContainer={_opponentHandContainer != null} childCount={_opponentHandContainer?.childCount} centerCardArea={_centerCardArea != null}");

        if (_centerCardArea == null)
        {
            ShowCardInCenter(cardId);
            return;
        }

        Vector3 toPos = _centerCardArea.position;

        Canvas rootCanvasForAnim = _rootCanvas?.rootCanvas ?? _opponentHandContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvasForAnim != null ? rootCanvasForAnim.transform : _opponentHandContainer.parent;

        if (_opponentHandContainer != null && _opponentCardBackPrefab != null
            && _opponentHandContainer.childCount > 0)
        {
            Transform lastChild = _opponentHandContainer.GetChild(_opponentHandContainer.childCount - 1);
            Vector3 fromPos = lastChild.position;
            lastChild.gameObject.SetActive(false);

            GameObject flyingCard = Instantiate(_opponentCardBackPrefab, canvasTr);
            flyingCard.transform.localScale = Vector3.one * 0.55f;
            var cg = flyingCard.GetComponent<CanvasGroup>();
            if (cg == null) cg = flyingCard.AddComponent<CanvasGroup>();
            cg.alpha = 1f;

            var hover = flyingCard.GetComponent<HoverableCard>();
            if (hover != null) Destroy(hover);
            var floating = flyingCard.GetComponent<FloatingCard>();
            if (floating != null) Destroy(floating);
            foreach (var txt in flyingCard.GetComponentsInChildren<TMP_Text>())
                txt.gameObject.SetActive(false);

            flyingCard.transform.position = fromPos;

            StartCoroutine(FlyOpponentCardAndReveal(flyingCard, fromPos, toPos, lastChild.gameObject, cardId));
        }
        else
        {
            ShowCardInCenter(cardId);
        }
    }

    private IEnumerator FlyOpponentCardAndReveal(GameObject flyingCard, Vector3 fromPos, Vector3 toPos,
        GameObject sourceBack, int cardId)
    {
        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            flyingCard.transform.position = Vector3.Lerp(fromPos, toPos, t);
            float arc = Mathf.Sin(t * Mathf.PI) * 90f;
            Vector3 pos = flyingCard.transform.position;
            pos.y += arc;
            flyingCard.transform.position = pos;
            float scale = Mathf.Lerp(0.55f, 0.65f, t);
            flyingCard.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        flyingCard.transform.position = toPos;

        yield return new WaitForSeconds(0.15f);

        Destroy(flyingCard);

        if (sourceBack != null)
            Destroy(sourceBack);

        ArrangeOpponentHand();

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
        if (_centerFadeCoroutine != null)
        {
            StopCoroutine(_centerFadeCoroutine);
            _centerFadeCoroutine = null;
        }
        if (_centerCardArea != null)
        {
            for (int i = _centerCardArea.childCount - 1; i >= 0; i--)
            {
                Destroy(_centerCardArea.GetChild(i).gameObject);
            }
        }
        _centerCardCache = null;
    }

    private void UpdateDrawPileVisual(int count)
    {
        if (_drawPileArea == null || _opponentCardBackPrefab == null) return;
        if (count == _lastDrawPileCount) return;
        _lastDrawPileCount = count;

        foreach (var c in _drawPileStack) Destroy(c);
        _drawPileStack.Clear();

        int displayLayers = Mathf.Min(count, 5);
        if (displayLayers <= 0) return;

        for (int i = displayLayers - 1; i >= 0; i--)
        {
            var cardGo = Instantiate(_opponentCardBackPrefab, _drawPileArea);
            cardGo.transform.localScale = Vector3.one * 0.55f;
            var hover = cardGo.GetComponent<HoverableCard>();
            if (hover != null) Destroy(hover);
            var floating = cardGo.GetComponent<FloatingCard>();
            if (floating != null) Destroy(floating);
            var img = cardGo.GetComponent<Image>();
            if (img != null) img.raycastTarget = false;
            foreach (var txt in cardGo.GetComponentsInChildren<TMP_Text>())
                txt.gameObject.SetActive(false);
            var cardRt = cardGo.GetComponent<RectTransform>();
            if (cardRt != null)
            {
                cardRt.anchorMin = new Vector2(0.5f, 0.5f);
                cardRt.anchorMax = new Vector2(0.5f, 0.5f);
                cardRt.pivot = new Vector2(0.5f, 0.5f);
                cardRt.anchoredPosition = new Vector2(i * 2, -i * 2);
                cardRt.sizeDelta = new Vector2(120, 160);
            }
            var cg = cardGo.GetComponent<CanvasGroup>();
            if (cg == null) cg = cardGo.AddComponent<CanvasGroup>();
            cg.alpha = 0.6f + (i == 0 ? 0.4f : 0f);
            _drawPileStack.Add(cardGo);
        }
    }

    private IEnumerator AnimateSelfDraw(int cardId)
    {
        if (_drawPileArea == null || _handCardContainer == null || _handCardPrefab == null) yield break;

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : _handCardContainer.parent;

        GameObject tempCard = Instantiate(_handCardPrefab, canvasTr);
        tempCard.transform.localScale = Vector3.one * 0.55f;
        ApplyCardSprite(tempCard, cardId);
        tempCard.transform.position = _drawPileArea.position;

        Vector3 fromPos = _drawPileArea.position;
        Vector3 toPos = _handCardContainer.position;

        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            tempCard.transform.position = Vector3.Lerp(fromPos, toPos, t);
            float arc = Mathf.Sin(t * Mathf.PI) * 90f;
            Vector3 pos = tempCard.transform.position;
            pos.y += arc;
            tempCard.transform.position = pos;
            float scale = Mathf.Lerp(0.55f, 0.65f, t);
            tempCard.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        Destroy(tempCard);
        AddCardToHand(cardId);
        _handCardArranger?.ArrangeCards();
    }

    private IEnumerator AnimateOpponentDraw()
    {
        if (_drawPileArea == null || _opponentHandContainer == null || _opponentCardBackPrefab == null) yield break;

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _opponentHandContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : _opponentHandContainer.parent;

        GameObject tempCard = Instantiate(_opponentCardBackPrefab, canvasTr);
        tempCard.transform.localScale = Vector3.one * 0.55f;
        var hover = tempCard.GetComponent<HoverableCard>();
        if (hover != null) Destroy(hover);
        var floating = tempCard.GetComponent<FloatingCard>();
        if (floating != null) Destroy(floating);
        foreach (var txt in tempCard.GetComponentsInChildren<TMP_Text>())
            txt.gameObject.SetActive(false);
        tempCard.transform.position = _drawPileArea.position;

        Vector3 fromPos = _drawPileArea.position;
        Vector3 toPos = _opponentHandContainer.position;

        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            tempCard.transform.position = Vector3.Lerp(fromPos, toPos, t);
            float arc = Mathf.Sin(t * Mathf.PI) * 90f;
            Vector3 pos = tempCard.transform.position;
            pos.y += arc;
            tempCard.transform.position = pos;
            float scale = Mathf.Lerp(0.55f, 0.65f, t);
            tempCard.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        Destroy(tempCard);

        Instantiate(_opponentCardBackPrefab, _opponentHandContainer);
        ArrangeOpponentHand();
    }

    private void OnConfirmClicked()
    {
        if (_pendingDiscardCount > 0)
        {
            OnConfirmDiscardClicked();
            return;
        }
        _canRespond = false;
        _respondableHandIndices = null;
        ClearAllRespondFlames();
        _playRequestPending = true;
        UpdateDropAllowed();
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
            var me = _currentState.GetMe(_myPlayerId);
            if (me == null) return;
            int cardId = (handIndex >= 0 && handIndex < me.handCardIds.Count)
                ? me.handCardIds[handIndex] : 0;

            _playRequestPending = true;
            UpdateDropAllowed();

            if (card != null)
            {
                _handCardIds.Remove(cardId);
                card.transform.SetParent(_centerCardArea, true);
                card.transform.localScale = Vector3.one * 0.75f;
                StripInteractiveComponents(card.gameObject);
                StartCoroutine(UIAnimationHelper.FadePageIn(card.gameObject, 0.15f));
                _handCardArranger?.ArrangeCards();
            }

            var gameCard = CardLibrary.GetCardById(cardId);
            if (gameCard != null && gameCard.keyword.HasFlag(CardKeyword.Choice))
            {
                _pendingPlayHandIndex = handIndex;
                ShowChoicePanelForCard(gameCard);
            }
            else
            {
                _client?.PlayCard(handIndex);
            }
            return;
        }

        if (_canRespond)
        {
            var me = _currentState.GetMe(_myPlayerId);
            if (me != null && handIndex >= 0 && handIndex < me.handCardIds.Count)
            {
                var c = CardLibrary.GetCardById(me.handCardIds[handIndex]);
                if (c != null && c.keyword.HasFlag(CardKeyword.Response))
                {
                    AudioManager.PlayRandomSFX(_respondSounds);
                    ClearCenterCard();
                    ClearAllRespondFlames();
                    if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
                    _canRespond = false;
                    _respondableHandIndices = null;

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

        var childTexts = panel.GetComponentsInChildren<TMP_Text>(true);
        foreach (var txt in childTexts)
            UIStyleConfig.ApplyTextStyle(txt);
    }

    private void HandleResponseInfo(int pendingCardId, int respondCardId)
    {
        ClearCenterCard();
        _canRespond = false;
        _respondableHandIndices = null;
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);

        if (respondCardId > 0)
        {
            AudioManager.PlayRandomSFX(_respondSounds);
            PlayOpponentCardAnimation(respondCardId);
        }

        StartCoroutine(SendResponseAckAfterDelay(0.6f));
    }

    private IEnumerator SendResponseAckAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        _client?.SendResponseAck();
    }

    private void HandleNoResponse()
    {
        _client?.SendResponseAck();
    }

    private void ShowDiscardMode(int discardCount)
    {
        _pendingDiscardCount = discardCount;
        _discardSelectedIndices.Clear();

        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var child = _handCardContainer.GetChild(i);
            var img = child.GetComponent<Image>();
            if (img != null) img.color = Color.white;
        }

        if (_confirmButton != null)
        {
            _confirmButton.gameObject.SetActive(true);
            _confirmButton.interactable = false;
            var confirmLabel = _confirmButton.GetComponentInChildren<TMP_Text>();
            if (confirmLabel != null)
                confirmLabel.text = $"弃置 ({_discardSelectedIndices.Count}/{discardCount})";
        }

        if (_resolveCardNameText != null)
            _resolveCardNameText.text = $"请选择 {discardCount} 张手牌弃置";

        if (_resolveDetailText != null)
            _resolveDetailText.text = "点击卡牌选择要弃置的手牌";

        if (_resolvePanel != null && !_resolvePanel.activeSelf)
            _resolvePanel.SetActive(true);

        _discardUIUpdateCoroutine = StartCoroutine(RefreshDiscardButtonState());
    }

    private IEnumerator RefreshDiscardButtonState()
    {
        while (_pendingDiscardCount > 0)
        {
            if (_confirmButton != null)
            {
                _confirmButton.interactable = _discardSelectedIndices.Count == _pendingDiscardCount;
                var confirmLabel = _confirmButton.GetComponentInChildren<TMP_Text>();
                if (confirmLabel != null)
                    confirmLabel.text = $"弃置 ({_discardSelectedIndices.Count}/{_pendingDiscardCount})";
            }
            yield return null;
        }
    }

    private void OnDiscardCardClicked(int handIndex)
    {
        if (_pendingDiscardCount <= 0) return;

        if (_discardSelectedIndices.Contains(handIndex))
        {
            _discardSelectedIndices.Remove(handIndex);
            SetCardDiscardHighlight(handIndex, false);
        }
        else if (_discardSelectedIndices.Count < _pendingDiscardCount)
        {
            _discardSelectedIndices.Add(handIndex);
            SetCardDiscardHighlight(handIndex, true);
        }
    }

    private void SetCardDiscardHighlight(int handIndex, bool selected)
    {
        if (_handCardContainer == null) return;
        if (handIndex < 0 || handIndex >= _handCardContainer.childCount) return;
        var child = _handCardContainer.GetChild(handIndex);
        var img = child.GetComponent<Image>();
        if (img != null)
            img.color = selected ? new Color(0.6f, 0.6f, 0.6f, 1f) : Color.white;
    }

    public void OnConfirmDiscardClicked()
    {
        if (_discardSelectedIndices.Count != _pendingDiscardCount || _pendingDiscardCount <= 0) return;
        if (_handCardContainer == null) return;

        if (_discardUIUpdateCoroutine != null)
        {
            StopCoroutine(_discardUIUpdateCoroutine);
            _discardUIUpdateCoroutine = null;
        }

        if (_confirmButton != null)
            _confirmButton.gameObject.SetActive(false);

        if (_resolvePanel != null)
            _resolvePanel.SetActive(false);

        int count = _pendingDiscardCount;
        _pendingDiscardCount = 0;

        StartCoroutine(PlayDiscardAnimationAndSend(_discardSelectedIndices, count));
    }

    private IEnumerator PlayDiscardAnimationAndSend(List<int> indices, int originalCount)
    {
        indices.Sort();

        for (int i = indices.Count - 1; i >= 0; i--)
        {
            int idx = indices[i];
            if (idx < 0 || idx >= _handCardContainer.childCount) continue;
            var child = _handCardContainer.GetChild(idx);
            var img = child.GetComponent<Image>();
            if (img != null) img.color = Color.white;

            yield return StartCoroutine(AnimateCardToDiscardPile(child.gameObject, idx));
        }

        _handCardArranger?.ArrangeCards();
        ReindexHandCards();

        int[] arr = indices.ToArray();
        _client?.SendDiscardSelect(arr);
        _discardSelectedIndices.Clear();
    }

    private IEnumerator AnimateCardToDiscardPile(GameObject cardGo, int handIndex)
    {
        if (_drawPileArea == null) { Destroy(cardGo); yield break; }

        RectTransform rt = cardGo.GetComponent<RectTransform>();
        if (rt == null) { Destroy(cardGo); yield break; }

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : _handCardContainer.parent;
        rt.SetParent(canvasTr, true);

        Vector3 fromPos = rt.position;
        Vector3 toPos = _drawPileArea.position;

        float duration = 0.25f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rt.position = Vector3.Lerp(fromPos, toPos, t);
            float scale = Mathf.Lerp(0.65f, 0.3f, t);
            rt.localScale = Vector3.one * scale;
            yield return null;
        }

        Destroy(cardGo);
    }

    private void HandleEndTurnRequest()
    {
        if (_endTurnButton != null)
        {
            _endTurnButton.interactable = true;
            var colors = _endTurnButton.colors;
            colors.normalColor = new Color(0.3f, 1f, 0.3f, 1f);
            _endTurnButton.colors = colors;

            var text = _endTurnButton.GetComponentInChildren<TMP_Text>();
            if (text != null)
                text.color = Color.white;
        }
        DraggableCard.DropAllowed = false;
        RefreshHandCardDragStates();
    }

    private void HandlePlayCardRequest()
    {
        ClearCenterCard();
        _playRequestPending = false;
        _canRespond = false;
        _respondableHandIndices = null;
        DraggableCard.DropAllowed = true;
        UpdateDropAllowed();
        RefreshTurnIndicator();
        StartCoroutine(TryAutoPlayChaos());
    }
}
