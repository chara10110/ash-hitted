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
    [SerializeField] private Image _myPortraitImage;
    [SerializeField] private TMP_Text _myScoreText;
    [SerializeField] private TMP_Text _myPlayCountText;
    [SerializeField] private TMP_Text _myDiscardCountText;
    [SerializeField] private TMP_Text _myBuffsText;
    [SerializeField] private BuffPanel _myBuffPanel;
    [SerializeField] private Transform _handCardContainer;
    [SerializeField] private GameObject _handCardPrefab;

    [Header("对手信息")]
    [SerializeField] private TMP_Text _opponentNameText;
    [SerializeField] private Image _opponentPortraitImage;
    [SerializeField] private TMP_Text _opponentScoreText;
    [SerializeField] private TMP_Text _opponentCardCountText;
    [SerializeField] private TMP_Text _opponentDiscardCountText;
    [SerializeField] private TMP_Text _opponentBuffsText;
    [SerializeField] private BuffPanel _opponentBuffPanel;

    [Header("Buff弹窗面板")]
    [SerializeField] private GameObject _buffPopupPanel;
    [SerializeField] private Transform _buffPopupContainer;
    [SerializeField] private Button _buffPopupCloseButton;
    [SerializeField] private GameObject _buffPopupPrefab;

    [Header("抽牌堆信息")]
    [SerializeField] private TMP_Text _drawPileCountText;
    [SerializeField] private Transform _drawPileArea;
    [SerializeField] private TMP_Text _turnIndicatorText;
    [SerializeField] private TMP_Text _turnCountText;

    [Header("弃牌堆")]
    [SerializeField] private Transform _discardPileArea;

    [Header("场地信息")]
    [SerializeField] private Image _fieldCardImage;

    [Header("架势信息")]
    [SerializeField] private Image _myStanceImage;
    [SerializeField] private Image _opponentStanceImage;
    [SerializeField] private TMP_Text _myStanceText;
    [SerializeField] private TMP_Text _opponentStanceText;
    [SerializeField] private TMP_Text _myStanceTurnsText;
    [SerializeField] private TMP_Text _opponentStanceTurnsText;

    [Header("手牌数与可出牌状态")]
    [SerializeField] private TMP_Text _myCardCountText;
    [SerializeField] private TMP_Text _opCardCountText;

    [Header("行动点数")]
    [SerializeField] private Transform _enPanel;
    [SerializeField] private GameObject _enPointPrefab;

    [Header("对手出牌次数")]
    [SerializeField] private TMP_Text _opponentPlayCountText;

    [Header("受伤统计")]
    [SerializeField] private TMP_Text _myDamageTakenText;
    [SerializeField] private TMP_Text _opponentDamageTakenText;

    [Header("伤害数字")]
    [SerializeField] private TMP_Text _myDamageNumberText;
    [SerializeField] private TMP_Text _opponentDamageNumberText;

    [Header("结算面板")]
    [SerializeField] private GameObject _resolvePanel;
    [SerializeField] private TMP_Text _resolveCardNameText;
    [SerializeField] private TMP_Text _resolveDetailText;

    [Header("错误提示")]
    [SerializeField] private TMP_Text _errorTipText;
    [SerializeField] private TMP_Text _centerAnnounceText;

    [Header("等待提示")]
    [SerializeField] private TMP_Text _waitingOpponentText;

    [Header("操作按钮")]
    [SerializeField] private Button _endTurnButton;
    [SerializeField] private Button _historyButton;
    [SerializeField] private Button _revealedCardsButton;

    [Header("历史记录")]
    [SerializeField] private GameObject _historyPanel;
    [SerializeField] private Transform _historyContent;
    [SerializeField] private Button _closeHistoryButton;
    [SerializeField] private TMP_Text _historyTitleText;
    [SerializeField] private TMP_FontAsset _historyFont;

    [Header("出牌展示区")]
    [SerializeField] private TMP_Text _pendingCardText;

    [Header("结束面板")]
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private TMP_Text _endResultText;
    [SerializeField] private TMP_Text _endScoreText;
    [SerializeField] private Button _endReturnButton;
    [SerializeField] private Button _endPlayAgainButton;
    [SerializeField] private Image _endResultImage;
    [SerializeField] private Sprite _winSprite;
    [SerializeField] private Sprite _loseSprite;

    [Header("抉择面板")]
    [SerializeField] private GameObject _choicePanel;
    [SerializeField] private TMP_Text _choiceCardNameText;
    [SerializeField] private Transform _choiceOptionsContainer;
    [SerializeField] private GameObject _choiceOptionPrefab;
    [SerializeField] private GameObject _cardSelectionPanelPrefab;

    [Header("中央展示区")]
    [SerializeField] private Transform _centerCardArea;
    [SerializeField] private GameObject _centerCardPrefab;
    [SerializeField] private RectTransform _resolveCardTarget;

    [Header("双方展示区")]
    [SerializeField] private Transform _myDisplayArea;
    [SerializeField] private Transform _opponentDisplayArea;

    [Header("确认按钮")]
    [SerializeField] private Button _confirmButton;

    [Header("卡牌图片")]
    [SerializeField] private Sprite[] _cardSprites;

    [Header("伤害投射物")]
    [SerializeField] private Sprite _actionSkillProjectileSprite;
    [SerializeField] private Sprite _spellProjectileSprite;

    private static Sprite _softCircleSprite;

    [Header("弃牌堆")]
    [SerializeField] private Button _thButton;
    [SerializeField] private Button _opthButton;
    [SerializeField] private GameObject _thCardPanelPrefab;

    [Header("退出与连接状态")]
    [SerializeField] private Button _exitButton;
    [SerializeField] private TMP_Text _myConnectionText;
    [SerializeField] private TMP_Text _opConnectionText;
    [SerializeField] private GameObject _exitConfirmPrefab;
    [SerializeField] private GameObject _exitConfirmPanel;
    [SerializeField] private Button _exitConfirmYesButton;
    [SerializeField] private Button _exitConfirmNoButton;

    [Header("卡牌预览")]
    [SerializeField] private Image _cardPreviewImage;

    [Header("词条预制体")]
    [SerializeField] private Transform _keywordContainer;
    [SerializeField] private GameObject _instantPrefab;
    [SerializeField] private GameObject _cancelPrefab;
    [SerializeField] private GameObject _enhancePrefab;
    [SerializeField] private GameObject _responsePrefab;
    [SerializeField] private GameObject _fieldPrefab;
    [SerializeField] private GameObject _stancePrefab;
    [SerializeField] private GameObject _poisonPrefab;
    [SerializeField] private GameObject _shieldPrefab;

    [Header("切换回大厅")]
    [SerializeField] private GameObject _lobbyPage;

    [Header("过渡页面")]
    [SerializeField] private TransitionOverlay _transitionOverlay;

    [Header("回合横幅")]
    [SerializeField] private GameObject _turnStartBanner;
    [SerializeField] private GameObject _turnEndBanner;
    [SerializeField] private GameObject _turnChangeBanner;

    [Header("选牌阶段横幅")]
    [SerializeField] private GameObject _drawPanelPhaseBanner;

    [Header("横幅动画参数")]
    [SerializeField] private float _bannerSlideInDuration = 0.4f;
    [SerializeField] private float _bannerStayDuration = 1.2f;
    [SerializeField] private float _bannerSlideOutDuration = 0.25f;
    [SerializeField] private float _infoBoxSlideDuration = 0.45f;

    [Header("双方信息框(游戏开场划入)")]
    [SerializeField] private RectTransform _selfInfoBox;
    [SerializeField] private RectTransform _opponentInfoBox;

    [Header("动画组件")]
    [SerializeField] private HandCardArranger _handCardArranger;

    [Header("对手手牌区")]
    [SerializeField] private RectTransform _opponentHandContainer;
    [SerializeField] private GameObject _opponentCardBackPrefab;
    private HandCardArranger _opponentHandArranger;

    [Header("反制特效")]
    [SerializeField] private AudioClip _respondFlameSound;
    [SerializeField] private AudioClip[] _respondSounds;
    [SerializeField] private AudioClip _theWorldSound;
    [SerializeField] private float _theWorldExpandDuration = 0.45f;
    [SerializeField] private float _theWorldRestoreDuration = 1.0f;
    [SerializeField] private Shader _theWorldShader;

    [Header("溶解效果")]
    [SerializeField] private Shader _dissolveShader;
    [SerializeField] private Texture2D _dissolveNoiseTex;
    [SerializeField] private Texture2D _dissolveBurnRampTex;
    [SerializeField] private Color _dissolveEdgeColor = new Color(1f, 0.3f, 0.02f, 1f);
    [SerializeField] private float _dissolveEdgeWidth = 0.08f;
    [SerializeField] private float _dissolveEdgeGlow = 0.6f;
    [SerializeField] private float _dissolveDuration = 0.6f;

    [Header("架势触发特效")]
    [SerializeField] private AudioClip _stanceTriggerSound;

    private Client _client;
    private int _myPlayerId;
    private Coroutine _pageFadeCoroutine;

    private ClientGameState _currentState;
    private List<CardInfo> _initialDrawCards;
    private readonly HashSet<int> _selectedIndices = new HashSet<int>();

    private bool _canRespond;
    private List<int> _respondableHandIndices;
    private bool _playRequestPending;
    private bool _turnStartAnimating;
    private bool _pendingPlayCardRequest;
    private bool _pendingEndTurnRequest;
    private bool _lastResolveAttackerIsMe;
    private bool _opponentCardPlayed;
    private int _pendingPlayHandIndex = -1;

    private bool _theWorldActive;
    private GameObject _theWorldOverlayGo;
    private Material _theWorldOverlayMat;
    private Material _dissolveMaterialBase;
    private Canvas _theWorldOverlayCanvas;
    private Coroutine _theWorldOverlayCoroutine;

    private GameObject _centerCardCache;
    private GameObject _myDisplayCache;
    private GameObject _opponentDisplayCache;
    private Coroutine _centerFadeCoroutine;
    private Coroutine _flipCoroutine;
    private Canvas _rootCanvas;
    private Transform _previewOriginalParent;
    private readonly List<GameObject> _keywordInstances = new List<GameObject>();
    private int _pendingChoiceIndex = -1;
    private List<GameObject> _drawPileStack = new List<GameObject>();
    private readonly List<GameObject> _enPointObjects = new List<GameObject>();
    private int _lastDrawPileCount = -1;
    private int _lastOpponentHandCount = -1;
    private Coroutine _gamePanelFadeCoroutine;
    private Coroutine _drawAnimCoroutine;
    private bool _handCardsInitialized;
    private bool _initialDrawAnimating;
    private Coroutine _initialDrawCoroutine;
    private Coroutine _drawAutoFitCoroutine;
    private List<int> _discardSelectedIndices = new List<int>();
    private int _pendingDiscardCount;
    private Coroutine _discardUIUpdateCoroutine;
    private bool _isChaosPlaying;
    private bool _isResolving;
    private bool _responseScenarioActive;
    private Queue<ResolveSnapshot> _pendingResolveQueue = new Queue<ResolveSnapshot>();
    private ClientGameState _deferredStateUpdate;
    private Coroutine _showTurnBannerCoroutine;
    private Coroutine _showPhaseBannerCoroutine;
    private Coroutine _shakeScreenCoroutine;
    private Coroutine _opponentDrawAnimCoroutine;
    private Coroutine _opponentDiscardAnimCoroutine;
    private Coroutine _flyOpponentCardCoroutine;
    private Coroutine _playDiscardAnimCoroutine;
    private Coroutine _myScoreAnimCoroutine;
    private Coroutine _opponentScoreAnimCoroutine;
    private Coroutine _hideChoiceModalCoroutine;
    private Vector3 _myScoreOriginalScale = Vector3.one;
    private Vector3 _opponentScoreOriginalScale = Vector3.one;

    private int _centerCardSortBase = 100;

    private bool _isAnimationLocked;

    private bool _projectionSelectActive;
    private List<GameObject> _projectionSelectCards = new List<GameObject>();
    private CardSelectionPanel _activeCardSelectPanel;

    private readonly List<GameHistoryEntry> _historyEntries = new List<GameHistoryEntry>();
    private int _roundCounter;
    private int _lastConfirmCardId;
    private string _lastConfirmPlayerName;

    private GameObject _revealedCardsPreview;
    private Coroutine _revealedCardsPreviewCoroutine;

    private CardSelectionPanel _activeDiscardPanel;
    private GameObject _activeDiscardPanelGo;
    private bool _discardPanelOpen;

    private GameObject _exitConfirmGo;
    private bool _exitConfirmOpen;
    private bool _gameStartReceived;

    [Header("状态图标")]
    [SerializeField] private StatusIconDisplay _myStatusDisplay;
    [SerializeField] private StatusIconDisplay _opponentStatusDisplay;

    private void Awake()
    {
        _rootCanvas = GetComponentInParent<Canvas>();
        BindButtons();
        SetupRevealedCardsButton();

        if (_resolvePanel != null)
        {
            var resolveCanvas = _resolvePanel.GetComponent<Canvas>();
            if (resolveCanvas == null)
                resolveCanvas = _resolvePanel.AddComponent<Canvas>();
            resolveCanvas.overrideSorting = true;
            resolveCanvas.sortingOrder = 150;
            UIHelper.EnsureRenderTextureRaycaster(resolveCanvas);
        }

        if (_historyButton != null)
            _historyButton.onClick.AddListener(ToggleHistoryPanel);

        if (_closeHistoryButton != null)
            _closeHistoryButton.onClick.AddListener(HideHistoryPanel);

        if (_thButton != null)
            _thButton.onClick.AddListener(() => { if (_discardPanelOpen) CloseDiscardPanel(); else ShowDiscardPanel(isOpponent: false); });
        if (_opthButton != null)
            _opthButton.onClick.AddListener(() => { if (_discardPanelOpen) CloseDiscardPanel(); else ShowDiscardPanel(isOpponent: true); });
        if (_exitButton != null)
            _exitButton.onClick.AddListener(() => { Debug.Log("[GameController] ExitButton clicked"); ShowExitConfirm(); });

        Debug.Log($"[GameController] Awake: thButton={_thButton != null}, opthButton={_opthButton != null}, exitButton={_exitButton != null}, cardSelectPrefab={_cardSelectionPanelPrefab != null}, handCardPrefab={_handCardPrefab != null}");
    }

    private void Start()
    {
        if (_loginController == null)
            _loginController = FindObjectOfType<LoginController>();

        InitializeBuffPopup();
    }

    private void Update()
    {
        if (_clickPlay != null && (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1) ||
            !DraggableCard.DropAllowed || _clickCard == null || _clickCard.transform.parent != _handCardContainer))
            ClearClickPlay();
        else if (_exitConfirmOpen && Input.GetKeyDown(KeyCode.Escape))
            CloseExitConfirm();
        else if (_discardPanelOpen && Input.GetKeyDown(KeyCode.Escape))
            CloseDiscardPanel();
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
            _client.OnGameResponseInfo += HandleResponseInfo;
            _client.OnGameNoResponse += HandleNoResponse;
            _client.OnGameEndTurnRequest += HandleEndTurnRequest;
            _client.OnGamePlayCardRequest += HandlePlayCardRequest;
            _client.OnGameInitialDraw += HandleGameInitialDraw;
            _client.OnGameSituationChange += HandleSituationChange;
            _client.OnGameSituationDraw += HandleSituationDraw;
            _client.OnGameSituationSelectConfirm += HandleSituationSelectConfirm;
            _client.OnGameEffectStep += HandleEffectStep;
            _client.OnGameTurnBanner += HandleTurnBanner;
            _client.OnPlayerLeft += HandlePlayerLeft;
            _client.OnReconnecting += ShowReconnect;
            _client.OnPlayerJoined += HandlePlayerJoinedInGame;
            _client.OnInitialSelectConfirm += HandleInitialSelectConfirm;
            _client.OnInitialSelectOpponentDone += HandleInitialSelectOpponentDone;
        }

        RegisterStaticDelegates();
        SetupRevealedCardsButton();

        SetupContainers();
        HideAllPanels();
        EnsureCanvasScaler();
        ApplyGameStyles();

        _historyEntries.Clear();
        _roundCounter = 0;
        _lastConfirmCardId = 0;
        _lastConfirmPlayerName = null;
        if (_historyPanel != null) _historyPanel.SetActive(false);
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
        if (_centerFadeCoroutine != null) { StopCoroutine(_centerFadeCoroutine); _centerFadeCoroutine = null; }
        if (_flipCoroutine != null) { StopCoroutine(_flipCoroutine); _flipCoroutine = null; }
        if (_gamePanelFadeCoroutine != null) { StopCoroutine(_gamePanelFadeCoroutine); _gamePanelFadeCoroutine = null; }
        if (_drawAnimCoroutine != null) { StopCoroutine(_drawAnimCoroutine); _drawAnimCoroutine = null; }
        if (_initialDrawCoroutine != null) { StopCoroutine(_initialDrawCoroutine); _initialDrawCoroutine = null; }
        if (_drawAutoFitCoroutine != null) { StopCoroutine(_drawAutoFitCoroutine); _drawAutoFitCoroutine = null; }
        if (_opponentDiscardAnimCoroutine != null) { StopCoroutine(_opponentDiscardAnimCoroutine); _opponentDiscardAnimCoroutine = null; }
        if (_discardUIUpdateCoroutine != null) { StopCoroutine(_discardUIUpdateCoroutine); _discardUIUpdateCoroutine = null; }
        if (_theWorldOverlayCoroutine != null) { StopCoroutine(_theWorldOverlayCoroutine); _theWorldOverlayCoroutine = null; }
        if (_showTurnBannerCoroutine != null) { StopCoroutine(_showTurnBannerCoroutine); _showTurnBannerCoroutine = null; }
        if (_showPhaseBannerCoroutine != null) { StopCoroutine(_showPhaseBannerCoroutine); _showPhaseBannerCoroutine = null; }
        if (_shakeScreenCoroutine != null) { StopCoroutine(_shakeScreenCoroutine); _shakeScreenCoroutine = null; }
        if (_opponentDrawAnimCoroutine != null) { StopCoroutine(_opponentDrawAnimCoroutine); _opponentDrawAnimCoroutine = null; }
        if (_flyOpponentCardCoroutine != null) { StopCoroutine(_flyOpponentCardCoroutine); _flyOpponentCardCoroutine = null; }
        if (_playDiscardAnimCoroutine != null) { StopCoroutine(_playDiscardAnimCoroutine); _playDiscardAnimCoroutine = null; }
        if (_myScoreAnimCoroutine != null) { StopCoroutine(_myScoreAnimCoroutine); _myScoreAnimCoroutine = null; }
        if (_opponentScoreAnimCoroutine != null) { StopCoroutine(_opponentScoreAnimCoroutine); _opponentScoreAnimCoroutine = null; }
        if (_revealedCardsPreviewCoroutine != null) { StopCoroutine(_revealedCardsPreviewCoroutine); _revealedCardsPreviewCoroutine = null; }
        if (_errorTipCoroutine != null) { StopCoroutine(_errorTipCoroutine); _errorTipCoroutine = null; }
        if (_centerAnnounceCoroutine != null) { StopCoroutine(_centerAnnounceCoroutine); _centerAnnounceCoroutine = null; }
        if (_theWorldOverlayGo != null) { Destroy(_theWorldOverlayGo); _theWorldOverlayGo = null; _theWorldOverlayCanvas = null; _theWorldOverlayMat = null; }
        _theWorldActive = false;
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
            _client.OnGameResponseInfo -= HandleResponseInfo;
            _client.OnGameNoResponse -= HandleNoResponse;
            _client.OnGameEndTurnRequest -= HandleEndTurnRequest;
            _client.OnGamePlayCardRequest -= HandlePlayCardRequest;
            _client.OnGameInitialDraw -= HandleGameInitialDraw;
            _client.OnGameSituationChange -= HandleSituationChange;
            _client.OnGameSituationDraw -= HandleSituationDraw;
            _client.OnGameSituationSelectConfirm -= HandleSituationSelectConfirm;
            _client.OnGameEffectStep -= HandleEffectStep;
            _client.OnGameTurnBanner -= HandleTurnBanner;
            _client.OnPlayerLeft -= HandlePlayerLeft;
            _client.OnReconnecting -= ShowReconnect;
            _client.OnPlayerJoined -= HandlePlayerJoinedInGame;
            _client.OnInitialSelectConfirm -= HandleInitialSelectConfirm;
            _client.OnInitialSelectOpponentDone -= HandleInitialSelectOpponentDone;
        }
        DraggableCard.OnCardDroppedOnCenter -= OnCardDroppedToCenter;
        DraggableCard.CanDragCard = null;
        DraggableCard.DropAllowed = false;
        HoverableCard.OnPreviewShow -= OnCardPreviewShow;
        HoverableCard.OnPreviewHide -= OnCardPreviewHide;
        _playRequestPending = false;
        _isResolving = false;
        _responseScenarioActive = false;
        _pendingResolveQueue?.Clear();
        _isAnimationLocked = false;
        _myDisplayCache = null;
        _opponentDisplayCache = null;
    }

    private void RegisterStaticDelegates()
    {
        DraggableCard.CenterDropZone = _myDisplayArea;
        DraggableCard.OnCardDroppedOnCenter += OnCardDroppedToCenter;
        DraggableCard.CanDragCard = CardCanBeDragged;
        HoverableCard.OnPreviewShow += OnCardPreviewShow;
        HoverableCard.OnPreviewHide += OnCardPreviewHide;
    }

    private void HideAllPanels(bool keepChoicePanel = false)
    {
        if (_drawPanel != null) _drawPanel.SetActive(false);
        if (_gamePanel != null) _gamePanel.SetActive(false);
        if (_endPanel != null) _endPanel.SetActive(false);
        if (!keepChoicePanel && _choicePanel != null) _choicePanel.SetActive(false);
        if (_resolvePanel != null) _resolvePanel.SetActive(false);
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
        HideWaitingOpponentText();
    }

    private void ShowWaitingOpponentText(string message = "等待对手选择中……")
    {
        if (_waitingOpponentText != null)
        {
            _waitingOpponentText.text = message;
            _waitingOpponentText.gameObject.SetActive(true);
        }
    }

    private void HideWaitingOpponentText()
    {
        if (_waitingOpponentText != null)
            _waitingOpponentText.gameObject.SetActive(false);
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
        if (_opponentHandContainer != null && _opponentHandArranger == null)
        {
            _opponentHandArranger = _opponentHandContainer.GetComponent<HandCardArranger>();
            if (_opponentHandArranger == null)
                _opponentHandArranger = _opponentHandContainer.gameObject.AddComponent<HandCardArranger>();
        }
        if (_opponentHandArranger != null && _handCardArranger != null)
            _opponentHandArranger.CopySettingsFrom(_handCardArranger);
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
        layout.spacing = 14;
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
        layout.spacing = 25;
        layout.padding = new RectOffset(36, 36, 14, 14);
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
        rt.anchoredPosition = new Vector2(0, -43);
        rt.sizeDelta = new Vector2(828, 65);

        _choiceCardNameText = nameGo.GetComponent<TMP_Text>();
        _choiceCardNameText.alignment = TextAlignmentOptions.Center;
        _choiceCardNameText.color = new Color(0.3f, 0.6f, 1f, 1f);
        _choiceCardNameText.fontStyle = FontStyles.Bold;
        _choiceCardNameText.raycastTarget = false;
        UIStyleConfig.ApplyTextStyle(_choiceCardNameText, isHeader: true);

        foreach (var otherText in _choicePanel.GetComponentsInChildren<TMP_Text>())
        {
            if (otherText != _choiceCardNameText)
                otherText.raycastTarget = false;
        }
    }

    private void CreateStyledChoiceOption(int index, ClientChoiceOption option)
    {
        if (_choiceOptionPrefab == null) return;

        var go = Instantiate(_choiceOptionPrefab, _choiceOptionsContainer);

        var btn = go.GetComponent<Button>();
        if (btn == null) btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;

        var img = go.GetComponent<Image>();
        if (img != null)
        {
            img.raycastTarget = true;
            btn.targetGraphic = img;
        }

        int idx = index;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnChoiceOptionClicked(idx));

        var text = go.GetComponentInChildren<TMP_Text>();
        if (text != null)
        {
            if (img != null)
            {
                text.raycastTarget = false;
            }
            else
            {
                text.raycastTarget = true;
                btn.targetGraphic = text;
            }
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.margin = new Vector4(36, 0, 36, 0);
            text.color = Color.white;
            text.fontSize = 32;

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
            if (canvas.isRootCanvas)
                UIHelper.EnsureRenderTextureAdapter(canvas);
            else
                UIHelper.EnsureRenderTextureRaycaster(canvas);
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

        // Show player info during deck selection
        ShowPlayerInfoDuringDeckSelection(info);

        HandleInitialDraw(info);
    }

    public Coroutine PrepareTutorialGamePanel(TutorialReadyDTO info)
    {
        if (_client != null)
            _myPlayerId = _client.PlayerId;

        if (_myNameText != null) _myNameText.text = info.myPlayerName ?? "我";
        if (_myScoreText != null)
        {
            _myScoreText.text = (info.initialHp > 0 ? info.initialHp : 40).ToString();
            var rt = _myScoreText.GetComponent<RectTransform>();
            if (rt != null) _myScoreOriginalScale = rt.localScale;
        }
        if (_opponentNameText != null) _opponentNameText.text = info.opponentPlayerName ?? "对手";
        if (_opponentScoreText != null)
        {
            _opponentScoreText.text = (info.initialHp > 0 ? info.initialHp : 40).ToString();
            var rt = _opponentScoreText.GetComponent<RectTransform>();
            if (rt != null) _opponentScoreOriginalScale = rt.localScale;
        }
        if (_opponentCardCountText != null) _opponentCardCountText.text = "0";

        if (_myPortraitImage != null && !string.IsNullOrEmpty(info.myCharacterId))
            ApplyPortraitImage(_myPortraitImage, info.myCharacterId);
        if (_opponentPortraitImage != null && !string.IsNullOrEmpty(info.opponentCharacterId))
            ApplyPortraitImage(_opponentPortraitImage, info.opponentCharacterId);

        return StartCoroutine(PrepareTutorialGamePanelRoutine());
    }

    private IEnumerator PrepareTutorialGamePanelRoutine()
    {
        if (_gamePanel != null)
        {
            EnsureRootVisible();
            _gamePanel.SetActive(true);
            if (_gamePanelFadeCoroutine != null) StopCoroutine(_gamePanelFadeCoroutine);
            yield return UIAnimationHelper.FadeInPanel(_gamePanel);
        }

        yield return StartCoroutine(SlideInfoBoxesIn());
    }

    private void ShowPlayerInfoDuringDeckSelection(InitialDrawInfo info)
    {
        if (_myNameText != null)
            _myNameText.text = info.myPlayerName ?? "我";
        if (_myScoreText != null)
        {
            _myScoreText.text = (info.initialHp > 0 ? info.initialHp : 40).ToString();
            var rt = _myScoreText.GetComponent<RectTransform>();
            if (rt != null) _myScoreOriginalScale = rt.localScale;
        }
        if (_opponentNameText != null)
            _opponentNameText.text = info.opponentPlayerName ?? "对手";
        if (_opponentScoreText != null)
        {
            _opponentScoreText.text = (info.initialHp > 0 ? info.initialHp : 40).ToString();
            var rt = _opponentScoreText.GetComponent<RectTransform>();
            if (rt != null) _opponentScoreOriginalScale = rt.localScale;
        }
        if (_opponentCardCountText != null)
            _opponentCardCountText.text = "0";

        if (_myPortraitImage != null)
        {
            string myCid = info.myCharacterId;
            if (string.IsNullOrEmpty(myCid) && _client != null)
            {
                var configs = _client.IronConfigs;
                int configIdx = _client.LastSelectedConfigIndex;
                if (configs != null && configIdx >= 0 && configIdx < configs.Count)
                    myCid = configs[configIdx]?.characterId;
            }
            if (!string.IsNullOrEmpty(myCid))
                ApplyPortraitImage(_myPortraitImage, myCid);
        }
        if (_opponentPortraitImage != null && !string.IsNullOrEmpty(info.opponentCharacterId))
            ApplyPortraitImage(_opponentPortraitImage, info.opponentCharacterId);
    }

    private void HandleGameInitialDraw(InitialDrawInfo info)
    {
        AudioManager.PlayGameMusic(AudioManager.SwitchDelay);
        if (_endPanel != null) _endPanel.SetActive(false);
        ResetAllGameState();
        ReceiveInitialDraw(info);
    }

    private void HandleInitialSelectConfirm(InitialSelectConfirmInfo info)
    {
        // Store hand cards for later use when both players have selected
        if (info.handCards != null && info.handCards.Count > 0)
        {
            _handCardIds = new List<int>();
            foreach (var card in info.handCards)
                _handCardIds.Add(card.cardId);
        }
    }

    private void HandleInitialSelectOpponentDone(int opponentHandCount)
    {
        if (_opponentCardCountText != null)
            _opponentCardCountText.text = opponentHandCount.ToString();

        if (_drawHintText != null)
            _drawHintText.text = "对手已选完";
    }

    private void HandleInitialDraw(InitialDrawInfo info)
    {
        _initialDrawCards = info.cards;
        _selectedIndices.Clear();
        _canRespond = false;
        _isSituationDraw = false;
        _requiredSelectionCount = 5;
        _respondableHandIndices = null;

        StartCoroutine(InitialDrawSequence(info));
    }

    private IEnumerator InitialDrawSequence(InitialDrawInfo info)
    {
        if (_gamePanel != null)
        {
            _gamePanel.SetActive(true);
            if (_currentState != null)
            {
                UpdateFieldCardImage(_currentState.fieldCardId);
                UpdateStanceImages();
            }
            yield return UIAnimationHelper.FadeInPanel(_gamePanel);
        }

        yield return StartCoroutine(SlideInfoBoxesIn());

        yield return ShowPhaseBanner();

        ShowDrawPanel(info);
    }

    private IEnumerator SlideInfoBoxesIn()
    {
        float offset = _infoBoxSlideDuration * 0.3f;

        Coroutine selfCoroutine = null;
        Coroutine opponentCoroutine = null;

        if (_selfInfoBox != null)
        {
            float selfOriginalX = _selfInfoBox.anchoredPosition.x;
            float selfWidth = _selfInfoBox.rect.width > 0f ? _selfInfoBox.rect.width : 400f;
            float selfOffX = -selfWidth - 300f;
            _selfInfoBox.anchoredPosition = new Vector2(selfOffX, _selfInfoBox.anchoredPosition.y);
            _selfInfoBox.gameObject.SetActive(true);
            selfCoroutine = StartCoroutine(UIAnimationHelper.SlideBannerIn(_selfInfoBox, selfOriginalX, _infoBoxSlideDuration));
        }

        if (_opponentInfoBox != null)
        {
            float opponentOriginalX = _opponentInfoBox.anchoredPosition.x;
            float opponentWidth = _opponentInfoBox.rect.width > 0f ? _opponentInfoBox.rect.width : 400f;
            float opponentOffX = -opponentWidth - 300f;
            _opponentInfoBox.anchoredPosition = new Vector2(opponentOffX, _opponentInfoBox.anchoredPosition.y);
            _opponentInfoBox.gameObject.SetActive(true);
            yield return new WaitForSeconds(offset);
            opponentCoroutine = StartCoroutine(UIAnimationHelper.SlideBannerIn(_opponentInfoBox, opponentOriginalX, _infoBoxSlideDuration));
        }

        if (selfCoroutine != null)
            yield return selfCoroutine;
        if (opponentCoroutine != null)
            yield return opponentCoroutine;
    }

    private void ShowDrawPanel(InitialDrawInfo info)
    {
        ShowDrawPanelCore(info.cards, "请选择5张手牌");
    }

    private void ShowDrawPanelCore(List<CardInfo> cards, string hintText)
    {
        HideAllPanels();
        if (_drawPanel == null) return;
        EnsureRootVisible();
        _drawPanel.SetActive(true);
        var drawCg = _drawPanel.GetComponent<CanvasGroup>();
        if (drawCg == null) drawCg = _drawPanel.AddComponent<CanvasGroup>();
        drawCg.alpha = 0f;
        StartCoroutine(UIAnimationHelper.FadeInPanel(_drawPanel));

        if (_drawCardContainer != null)
        {
            foreach (Transform child in _drawCardContainer)
            {
                Destroy(child.gameObject);
            }

            const float cardScale = 1.35f;

            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                if (_drawCardPrefab != null)
                {
                    var go = Instantiate(_drawCardPrefab, _drawCardContainer);
                    go.transform.localScale = Vector3.one;
                    ApplyCardSprite(go, card.cardId);
                    EnsureDrawCardClickable(go, i);

                    var cardRt = go.transform as RectTransform;
                    if (cardRt != null)
                    {
                        cardRt.sizeDelta = new Vector2(
                            cardRt.sizeDelta.x * cardScale,
                            cardRt.sizeDelta.y * cardScale);
                    }

                    var floating = go.GetComponent<FloatingCard>();
                    if (floating != null)
                        Destroy(floating);

                    var hoverable = go.GetComponent<HoverableCard>();
                    if (hoverable != null)
                        hoverable.previewOnly = true;

                    var draggable = go.GetComponent<DraggableCard>();
                    if (draggable != null)
                        Destroy(draggable);

                    var shadow = go.transform.Find("Shadow");
                    if (shadow != null)
                        Destroy(shadow.gameObject);
                }
            }

            Canvas.ForceUpdateCanvases();

            if (_drawAutoFitCoroutine != null) StopCoroutine(_drawAutoFitCoroutine);
            _drawAutoFitCoroutine = StartCoroutine(AutoFitDrawCards());
        }

        if (_drawHintText != null)
            _drawHintText.text = hintText;

        if (_drawConfirmButton != null)
        {
            _drawConfirmButton.gameObject.SetActive(true);
            _drawConfirmButton.transform.SetAsLastSibling();
        }

        UpdateDrawConfirmButton();
    }

    private IEnumerator AutoFitDrawCards()
    {
        yield return null;

        if (_drawCardContainer == null || _drawCardContainer.childCount == 0)
        {
            _drawAutoFitCoroutine = null;
            yield break;
        }

        var drawLayout = _drawCardContainer.GetComponent<HorizontalLayoutGroup>();
        if (drawLayout == null)
        {
            _drawAutoFitCoroutine = null;
            yield break;
        }

        float totalWidth = 0f;
        for (int i = 0; i < _drawCardContainer.childCount; i++)
        {
            var rt = _drawCardContainer.GetChild(i) as RectTransform;
            if (rt != null) totalWidth += rt.rect.width;
        }
        totalWidth += (_drawCardContainer.childCount - 1) * drawLayout.spacing;

        var containerRt = _drawCardContainer as RectTransform;
        var containerParent = containerRt.parent as RectTransform;
        float availableWidth = containerParent != null ? containerParent.rect.width : 0f;

        if (availableWidth <= 0f)
        {
            var rootCanvas = _rootCanvas != null ? _rootCanvas : GetComponentInParent<Canvas>();
            availableWidth = rootCanvas != null ? (rootCanvas.transform as RectTransform).rect.width : Screen.width;
        }

        if (totalWidth > availableWidth && _drawCardContainer.childCount > 0)
        {
            float safeScale = Mathf.Max(0.55f, availableWidth / Mathf.Max(totalWidth, 1f));
            for (int i = 0; i < _drawCardContainer.childCount; i++)
            {
                var rt = _drawCardContainer.GetChild(i) as RectTransform;
                if (rt != null) rt.localScale = Vector3.one * safeScale;
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_drawCardContainer as RectTransform);
        _drawAutoFitCoroutine = null;
    }

    private void EnsureDrawCardClickable(GameObject go, int index)
    {
        var img = go.GetComponent<Image>();
        if (img != null) img.raycastTarget = true;

        var btn = go.GetComponent<Button>();
        if (btn == null)
            btn = go.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = img;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnDrawCardClicked(index));
    }

    private void OnDrawCardClicked(int index)
    {
        if (_selectedIndices.Contains(index))
            _selectedIndices.Remove(index);
        else if (_selectedIndices.Count < _requiredSelectionCount)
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
            _drawConfirmButton.interactable = _selectedIndices.Count == _requiredSelectionCount;
    }

    private void OnDrawConfirmClicked()
    {
        var keptList = new List<int>(_selectedIndices);
        if (keptList.Count == _requiredSelectionCount)
        {
            if (_isSituationDraw)
            {
                _client?.SelectSituationHand(keptList);
                _isSituationDraw = false;
            }
            else
            {
                _client?.SelectInitialHand(keptList);
            }

            // Don't close the draw panel - keep it visible
            // Hide confirm button
            if (_drawConfirmButton != null)
                _drawConfirmButton.gameObject.SetActive(false);

            // Hide unselected cards, keep only selected ones
            if (_drawCardContainer != null)
            {
                for (int i = 0; i < _drawCardContainer.childCount; i++)
                {
                    if (!_selectedIndices.Contains(i))
                        _drawCardContainer.GetChild(i).gameObject.SetActive(false);
                }
            }

            // Show waiting hint
            if (_drawHintText != null)
                _drawHintText.text = "已选择,等待对手...";
        }
    }

    public void HandleGameStart(ClientGameState state)
    {
        if (_gameStartReceived) return;
        _gameStartReceived = true;
        StartCoroutine(HandleGameStartSequence(state));
    }

    private IEnumerator HandleGameStartSequence(ClientGameState state)
    {
        if (_client != null)
            _myPlayerId = _client.PlayerId;

        ResetAllGameState();
        _currentState = state;

        if (_drawPanel != null && _drawPanel.activeSelf)
        {
            yield return UIAnimationHelper.FadeOutPanel(_drawPanel);
            _drawPanel.SetActive(false);
        }

        ShowGamePanel();

        var me = _currentState.GetMe(_myPlayerId);
        var opp = _currentState.GetOpponent(_myPlayerId);
        string firstName = _currentState.firstPlayerId == _myPlayerId ? (me?.playerName ?? "你") : (opp?.playerName ?? "对手");
        _roundCounter = 1;
        AddHistoryEntry("info", "", $"游戏开始  先手: {firstName}");

        if (_currentState.GetMe(_myPlayerId) != null)
        {
            StartCoroutine(DelayedInitHand());
            StartCoroutine(TryAutoPlayChaos());
        }
    }

    private IEnumerator DelayedInitHand()
    {
        yield return null;
        if (_handCardsInitialized)
            yield break;
        ReconcileHandWithServer();
    }

    private void HandleChoiceRequest(ChoiceRequestInfo info)
    {
        if (_choicePanel == null) return;
        EnsureRootVisible();

        if (info != null && info.revealMode)
        {
            CleanupRevealScrollView();
            ShowRevealChoiceUI(info);
            return;
        }

        _choicePanel.SetActive(true);
        EnsurePanelCanvasTop(_choicePanel, 200);

        CleanupRevealScrollView();

        EnsureChoiceCardNameText();
        if (_choiceCardNameText != null && info != null)
        {
            _choiceCardNameText.text = info.cardName;
            _choiceCardNameText.gameObject.SetActive(true);
        }

        if (_choiceOptionsContainer != null)
        {
            var hLayout = _choiceOptionsContainer.GetComponent<HorizontalLayoutGroup>();
            if (hLayout != null) DestroyImmediate(hLayout);
            SetupChoiceContainerLayout(_choiceOptionsContainer);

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

        RefreshChoicePanelChildSorting();
        _choicePanel.transform.localScale = Vector3.one * 0.1f;
        StartCoroutine(UIAnimationHelper.ScalePopIn((RectTransform)_choicePanel.transform, 0.35f));
    }

    private void CleanupRevealScrollView()
    {
        if (_activeCardSelectPanel != null)
        {
            _activeCardSelectPanel.ClearCards();
            Destroy(_activeCardSelectPanel.gameObject);
            _activeCardSelectPanel = null;
        }
    }

    private void ShowRevealChoiceUI(ChoiceRequestInfo info)
    {
        if (_opponentCardBackPrefab == null)
        {
            Debug.LogError("[GameController] ShowRevealChoiceUI: _opponentCardBackPrefab 未赋值");
            return;
        }

        if (_cardSelectionPanelPrefab == null)
        {
            Debug.LogError("[GameController] ShowRevealChoiceUI: _cardSelectionPanelPrefab 未赋值");
            return;
        }

        CleanupRevealScrollView();

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;

        var panelGo = Instantiate(_cardSelectionPanelPrefab, rootCanvas != null ? (Transform)rootCanvas.transform : _choicePanel.transform);
        EnsurePanelCanvasTop(panelGo, 350);
        _activeCardSelectPanel = panelGo.GetComponent<CardSelectionPanel>();

        for (int i = 0; i < info.options.Count; i++)
        {
            var go = _activeCardSelectPanel.AddCard(_opponentCardBackPrefab);
            EnsureCardPreview(go);
            var rt = go.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(180, 252);
                rt.localScale = Vector3.one;
            }

            var layoutElement = go.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = go.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;
            layoutElement.flexibleWidth = 0;
            layoutElement.flexibleHeight = 0;

            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();
            var img = go.GetComponent<Image>();
            if (img != null) img.color = Color.white;
            if (info.options[i].revealedCardId > 0)
            {
                Sprite faceSprite = GetCardSprite(info.options[i].revealedCardId);
                if (faceSprite != null && img != null)
                    img.sprite = faceSprite;
            }
            int idx = i;
            btn.onClick.AddListener(() => OnRevealChoiceClicked(idx));

            var labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(go.transform, false);
            var labelRt = (RectTransform)labelGo.transform;
            labelRt.anchorMin = new Vector2(0.5f, 1f);
            labelRt.anchorMax = new Vector2(0.5f, 1f);
            labelRt.pivot = new Vector2(0.5f, 1f);
            labelRt.anchoredPosition = new Vector2(0, -11);
            labelRt.sizeDelta = new Vector2(180, 54);
            var label = labelGo.AddComponent<TextMeshProUGUI>();
            label.text = $"#{i + 1}";
            label.alignment = TMPro.TextAlignmentOptions.Center;
            label.color = Color.white;
            label.fontSize = 29;
            label.outlineWidth = 0.3f;
            label.outlineColor = Color.black;
        }
    }

    private void OnRevealChoiceClicked(int index)
    {
        _client?.SelectChoice(index);
        if (_choicePanel != null)
            _choicePanel.SetActive(false);
        CleanupRevealScrollView();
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
            if (_hideChoiceModalCoroutine != null) StopCoroutine(_hideChoiceModalCoroutine);
            _hideChoiceModalCoroutine = StartCoroutine(HideChoiceModal());
        }
        else
        {
            _client?.SelectChoice(index);
            _pendingChoiceIndex = -1;
        }
    }

    private IEnumerator HideChoiceModal()
    {
        if (_choicePanel == null) { _hideChoiceModalCoroutine = null; yield break; }
        yield return UIAnimationHelper.ScalePopOut((RectTransform)_choicePanel.transform, 0.2f);
        _choicePanel.SetActive(false);
        _hideChoiceModalCoroutine = null;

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
        EnsurePanelCanvasTop(_choicePanel, 200);

        CleanupRevealScrollView();

        if (_choiceCardNameText != null)
            _choiceCardNameText.text = gameCard.cardName;

        if (_choiceOptionsContainer != null)
        {
            var hLayout = _choiceOptionsContainer.GetComponent<HorizontalLayoutGroup>();
            if (hLayout != null) DestroyImmediate(hLayout);
            SetupChoiceContainerLayout(_choiceOptionsContainer);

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

    private void HandleTurnBanner(int turnPlayerId)
    {
        StartCoroutine(HandleTurnBannerRoutine(turnPlayerId));
    }

    private IEnumerator HandleTurnBannerRoutine(int turnPlayerId)
    {
        ShowGamePanel();
        RefreshTurnIndicator();
        AudioManager.PlayTurnStart();

        bool isMyTurn = turnPlayerId == _myPlayerId;
        var banner = isMyTurn ? _turnStartBanner : _turnChangeBanner;

        try
        {
            if (banner != null)
            {
                if (_showTurnBannerCoroutine != null) StopCoroutine(_showTurnBannerCoroutine);
                _showTurnBannerCoroutine = StartCoroutine(ShowTurnBanner(banner));
                yield return _showTurnBannerCoroutine;
            }
        }
        finally
        {
            _client.SendBannerAck();
        }
    }

    private void HandleTurnStart(TurnStartInfo info)
    {
        HideWaitingOpponentText();
        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[GameController] HandleTurnStart JSON parse failed: {ex.Message}");
        }

        _deferredStateUpdate = null;
        _opponentCardPlayed = false;
        StartCoroutine(HandleTurnStartRoutine(info));
    }

    private IEnumerator HandleTurnStartRoutine(TurnStartInfo info)
    {
        _playRequestPending = true;
        _turnStartAnimating = true;

        try
        {
            if (_drawPanel != null) _drawPanel.SetActive(false);

            ShowGamePanel();
            RefreshTurnIndicator();

            if (_theWorldActive)
                StartTheWorldRestore();

            if (_currentState != null && _currentState.GetMe(_myPlayerId) != null)
            {
                StartCoroutine(TryAutoPlayChaos());
            }

            string turnPlayerName = "?";
            if (_currentState != null)
            {
                if (_currentState.playerA != null && _currentState.playerA.playerId == info.turnPlayerId)
                    turnPlayerName = _currentState.playerA.playerName;
                else if (_currentState.playerB != null && _currentState.playerB.playerId == info.turnPlayerId)
                    turnPlayerName = _currentState.playerB.playerName;
            }
            if (_roundCounter == 0 && _currentState != null)
                _roundCounter = _currentState.turnNumber > 0 ? _currentState.turnNumber : 1;
            AddHistoryEntry("turn", turnPlayerName, $"轮到 {turnPlayerName} 的回合");

            UpdateRevealedCardsButton();
            ReconcileHandWithServer();
            if (_initialDrawCoroutine != null)
                yield return _initialDrawCoroutine;
            if (_drawAnimCoroutine != null)
                yield return _drawAnimCoroutine;
            if (_handCardArranger != null)
            {
                _handCardArranger.ArrangeCards();
                var ac = _handCardArranger.ArrangeCoroutine;
                if (ac != null) yield return ac;
            }
            var me2 = _currentState?.GetMe(_myPlayerId);
            if (me2 != null)
                yield return StartCoroutine(UpdateEnPanelRoutine(me2));
        }
        finally
        {
            _turnStartAnimating = false;
            if (_pendingPlayCardRequest)
            {
                _pendingPlayCardRequest = false;
                HandlePlayCardRequest();
            }
            else if (_pendingEndTurnRequest)
            {
                _pendingEndTurnRequest = false;
                HandleEndTurnRequest();
            }
        }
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

        if (_isChaosPlaying) yield break;
        _isChaosPlaying = true;

        if (!HasChaosBuff()) { _isChaosPlaying = false; yield break; }
        if (_currentState == null) { _isChaosPlaying = false; yield break; }
        if (_playRequestPending) { _isChaosPlaying = false; yield break; }
        if (!_currentState.IsMyTurn(_myPlayerId)) { _isChaosPlaying = false; yield break; }
        if ((GamePhase)_currentState.phase != GamePhase.Playing) { _isChaosPlaying = false; yield break; }

        var me = _currentState.GetMe(_myPlayerId);
        if (me == null || me.playCount <= 0 || me.handCardIds == null || me.handCardIds.Count == 0) { _isChaosPlaying = false; yield break; }

        int selectedIndex = SelectChaosCard(me);
        if (selectedIndex < 0) { _isChaosPlaying = false; yield break; }

        if (_handCardContainer == null) { _isChaosPlaying = false; yield break; }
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
        _isChaosPlaying = false;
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

    private void HandleEffectStep(EffectStepInfo step)
    {
        if (!string.IsNullOrEmpty(step.stateJson))
        {
            try
            {
                _currentState = JsonUtility.FromJson<ClientGameState>(step.stateJson);
            }
            catch { }
        }
        _playRequestPending = true;
        if (_recoveryPanel != null) Destroy(_recoveryPanel);
        var discard = _currentState?.GetMe(_myPlayerId)?.discardPileCardIds;
        if (step.effectType == "passive_su_2b_choose" && step.targetPlayerId == _myPlayerId && discard?.Count > 1
            && _cardSelectionPanelPrefab != null && _handCardPrefab != null)
        {
            ShowRecoveryChoices(discard);
            return;
        }
        StartCoroutine(PlayEffectStepAnimation(step));
    }

    private GameObject _recoveryPanel;

    private void ShowRecoveryChoices(List<int> cards)
    {
        var canvas = _rootCanvas?.rootCanvas ?? _handCardContainer.GetComponentInParent<Canvas>().rootCanvas;
        _recoveryPanel = Instantiate(_cardSelectionPanelPrefab, canvas.transform);
        EnsurePanelCanvasTop(_recoveryPanel, 350);
        var panel = _recoveryPanel.GetComponent<CardSelectionPanel>();
        panel.SetConfirmActive(true);
        panel.SetConfirmText("选择一张弃牌回收");
        panel.SetConfirmInteractable(false);
        for (int i = 0; i < cards.Count; i++)
        {
            int index = i;
            var go = panel.AddCard(_handCardPrefab);
            EnsureCardPreview(go, cards[i]);
            go.GetComponent<Image>().sprite = GetCardSprite(cards[i]);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(180, 252);
            var layout = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            layout.preferredWidth = 180;
            layout.preferredHeight = 252;
            var button = go.GetComponent<Button>() ?? go.AddComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                if (_recoveryPanel != panel.gameObject) return;
                Destroy(_recoveryPanel);
                _recoveryPanel = null;
                _client.SendEffectComplete(index);
            });
        }
    }

    private IEnumerator PlayEffectStepAnimation(EffectStepInfo step)
    {
        try
        {
            if (_currentState != null)
            {
                var me = _currentState.GetMe(_myPlayerId);
                var opp = _currentState.GetOpponent(_myPlayerId);
                ReconcileHandWithServer();
                if (_initialDrawCoroutine != null)
                    yield return _initialDrawCoroutine;
                if (_drawAnimCoroutine != null)
                    yield return _drawAnimCoroutine;
                UpdatePlayerHP(me, opp);
                if (_opponentCardCountText != null && opp != null)
                    _opponentCardCountText.text = opp.handCardCount.ToString();
            }

            bool isStanceEffect = step.effectType != null && step.effectType.StartsWith("stance_");
            if (isStanceEffect && _currentState != null)
            {
                bool isMe = step.sourcePlayerId == _myPlayerId;
                var stanceImage = isMe ? _myStanceImage : _opponentStanceImage;
                if (stanceImage != null) PlayStanceTriggerEffect(stanceImage);
            }

            if (step.effectType == "stance_87" && step.cardId > 0)
            {
                yield return StartCoroutine(PlayStanceDiscardAnimation(step.cardId, step.sourcePlayerId));
            }

            if (step.effectType == "buff_startling_dance" && _currentState != null)
            {
                string danceText = _currentState.startlingDanceNotification;
                if (!string.IsNullOrEmpty(danceText))
                    yield return StartCoroutine(ShowDanceNotification(danceText));
            }

            if (step.effectType == "buff_poison_tick")
            {
                bool isTargetMe = step.targetPlayerId == _myPlayerId;
                var scoreText = isTargetMe ? _myScoreText : _opponentScoreText;
                if (scoreText != null)
                    yield return StartCoroutine(ShakeHPText(scoreText));
            }

            if (step.damage > 0 && step.effectType != "buff_poison_tick")
            {
                bool isTargetMe = step.targetPlayerId == _myPlayerId;
                var scoreText = isTargetMe ? _myScoreText : _opponentScoreText;
                if (scoreText != null)
                    yield return StartCoroutine(ShakeHPText(scoreText));
            }

            if (step.heal > 0)
            {
                bool isTargetMe = step.targetPlayerId == _myPlayerId;
                var scoreText = isTargetMe ? _myScoreText : _opponentScoreText;
                if (scoreText != null)
                    yield return StartCoroutine(FlashHPGreen(scoreText));
            }

            if (step.drawCount > 0 || step.effectType == "field_156_add_card"
                || step.effectType == "stance_142_start" || step.effectType == "stance_157_start"
                || step.effectType == "passive_1b" || step.effectType == "passive_su_1a"
                || step.effectType == "passive_su_1c" || step.effectType == "buff_riot_suppression"
                || step.effectType == "buff_nether_lamp")
            {
                if (_handCardArranger != null)
                {
                    _handCardArranger.ArrangeCards();
                    var ac = _handCardArranger.ArrangeCoroutine;
                    if (ac != null) yield return ac;
                }
            }
        }
        finally
        {
            _client.SendEffectComplete();
        }
    }

    private IEnumerator ShakeHPText(TMPro.TMP_Text hpText)
    {
        if (hpText == null) yield break;
        var rt = hpText.GetComponent<RectTransform>();
        if (rt == null) yield break;
        Vector2 original = rt.anchoredPosition;
        float elapsed = 0f;
        float duration = 0.3f;
        while (elapsed < duration)
        {
            if (this == null || gameObject == null) yield break;
            elapsed += Time.deltaTime;
            float offsetX = Mathf.Sin(elapsed * 40f) * 4f * (1f - elapsed / duration);
            rt.anchoredPosition = original + new Vector2(offsetX, 0f);
            yield return null;
        }
        rt.anchoredPosition = original;
    }

    private IEnumerator FlashHPGreen(TMPro.TMP_Text hpText)
    {
        if (hpText == null) yield break;
        Color original = hpText.color;
        hpText.color = new Color(0.2f, 1f, 0.2f);
        float elapsed = 0f;
        while (elapsed < 0.4f)
        {
            if (this == null || gameObject == null) yield break;
            elapsed += Time.deltaTime;
            yield return null;
        }
        hpText.color = original;
    }

    private void HandleStateUpdate(ClientGameState state)
    {
        if (_divinationSelectActive && !state.pendingDivination)
        {
            _divinationSelectActive = false;
            _isResolving = false;
            if (_choicePanel != null) _choicePanel.SetActive(false);
            if (_resolvePanel != null) _resolvePanel.SetActive(false);
            CleanupRevealScrollView();
            ClearDivinationSelectCards();
            _deferredStateUpdate = null;
        }
        if (_isResolving)
        {
            _deferredStateUpdate = state;
            return;
        }
        HideWaitingOpponentText();
        _currentState = state;
        StartCoroutine(HandleStateUpdateRoutine());
    }

    private IEnumerator HandleStateUpdateRoutine()
    {
        _playRequestPending = true;
        _turnStartAnimating = true;
        ShowGamePanel();
        RefreshTurnIndicator();

        UpdateRevealedCardsButton();

        ReconcileHandWithServer();
        if (_initialDrawCoroutine != null)
            yield return _initialDrawCoroutine;
        if (_drawAnimCoroutine != null)
            yield return _drawAnimCoroutine;
        if (_handCardArranger != null)
        {
            _handCardArranger.ArrangeCards();
            var ac = _handCardArranger.ArrangeCoroutine;
            if (ac != null) yield return ac;
        }
        var me = _currentState?.GetMe(_myPlayerId);
        if (me != null)
            yield return StartCoroutine(UpdateEnPanelRoutine(me));
        _turnStartAnimating = false;
        if (_pendingPlayCardRequest)
        {
            _pendingPlayCardRequest = false;
            HandlePlayCardRequest();
        }
        else if (_pendingEndTurnRequest)
        {
            _pendingEndTurnRequest = false;
            HandleEndTurnRequest();
        }
        else
        {
            _playRequestPending = false;
            UpdateDropAllowed();
        }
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
                _gamePanel.SetActive(true);
                if (_gamePanelFadeCoroutine != null)
                    StopCoroutine(_gamePanelFadeCoroutine);
                _gamePanelFadeCoroutine = StartCoroutine(UIAnimationHelper.FadeInPanel(_gamePanel));
            }
        }

        var me = _currentState.GetMe(_myPlayerId);
        var opponent = _currentState.GetOpponent(_myPlayerId);

        if (me == null)
        {
            me = _currentState.playerA;
            opponent = _currentState.playerB;
        }

        if (_opponentNameText != null && opponent != null)
            _opponentNameText.text = opponent.playerName;
        if (_opponentPortraitImage != null && opponent != null)
            ApplyPortraitImage(_opponentPortraitImage, opponent.characterId);

        UpdatePlayerHP(me, opponent);

        if (_opponentCardCountText != null && opponent != null)
            _opponentCardCountText.text = opponent.handCardCount.ToString();
        if (_opponentDiscardCountText != null && opponent != null)
            _opponentDiscardCountText.text = opponent.discardPileCount.ToString();
        if (_opponentPlayCountText != null && opponent != null)
            _opponentPlayCountText.text = opponent.playCount.ToString();

        UpdateCardCountTexts(me, opponent);

        if (_myDamageTakenText != null && me != null)
            _myDamageTakenText.text = me.damageTakenLastTurn > 0 ? me.damageTakenLastTurn.ToString() : "-";
        if (_opponentDamageTakenText != null && opponent != null)
            _opponentDamageTakenText.text = opponent.damageTakenLastTurn > 0 ? opponent.damageTakenLastTurn.ToString() : "-";

        if (_myNameText != null && me != null)
            _myNameText.text = me.playerName;
        if (_myPortraitImage != null && me != null)
            ApplyPortraitImage(_myPortraitImage, me.characterId);

        if (_myPlayCountText != null && me != null)
            _myPlayCountText.text = me.playCount.ToString();
        if (_myDiscardCountText != null && me != null)
            _myDiscardCountText.text = me.discardPileCount.ToString();

        if (_myBuffPanel != null && me != null)
            _myBuffPanel.UpdateBuffs(me.buffs);
        else if (_myBuffsText != null && me != null)
            _myBuffsText.text = FormatBuffs(me.buffs);

        if (_opponentBuffPanel != null && opponent != null)
            _opponentBuffPanel.UpdateBuffs(opponent.buffs);
        else if (_opponentBuffsText != null && opponent != null)
            _opponentBuffsText.text = FormatBuffs(opponent.buffs);

        UpdateStatusIcons(me, opponent);

        if (_drawPileCountText != null)
            _drawPileCountText.text = _currentState.sharedDrawPileCount.ToString();

        UpdateDrawPileVisual(_currentState.sharedDrawPileCount);

        if (_fieldCardImage != null)
            UpdateFieldCardImage(_currentState.fieldCardId);

        UpdateStanceImages();

        UpdateDropAllowed();

        RefreshTurnIndicator();

        UpdateOpponentHandAnimation(opponent);

        UpdateRevealedCardsButton();
    }

    private void UpdatePlayerHP(ClientPlayerState me, ClientPlayerState opponent)
    {
        if (_opponentScoreText != null && opponent != null)
        {
            int oldOppHp;
            if (int.TryParse(_opponentScoreText.text, out oldOppHp) && oldOppHp != opponent.hp)
            {
                if (_opponentScoreAnimCoroutine != null) StopCoroutine(_opponentScoreAnimCoroutine);
                var oppRt = _opponentScoreText.GetComponent<RectTransform>();
                if (oppRt != null) oppRt.localScale = _opponentScoreOriginalScale;
                _opponentScoreAnimCoroutine = StartCoroutine(AnimateScoreChange(_opponentScoreText, oldOppHp, opponent.hp, false));
            }
            else
                _opponentScoreText.text = opponent.hp.ToString();
        }

        if (_myScoreText != null && me != null)
        {
            int oldMyHp;
            if (int.TryParse(_myScoreText.text, out oldMyHp) && oldMyHp != me.hp)
            {
                if (_myScoreAnimCoroutine != null) StopCoroutine(_myScoreAnimCoroutine);
                var myRt = _myScoreText.GetComponent<RectTransform>();
                if (myRt != null) myRt.localScale = _myScoreOriginalScale;
                _myScoreAnimCoroutine = StartCoroutine(AnimateScoreChange(_myScoreText, oldMyHp, me.hp, true));
            }
            else
                _myScoreText.text = me.hp.ToString();
        }
    }

    private void UpdateOpponentHandAnimation(ClientPlayerState opponent)
    {
        if (opponent != null && _lastOpponentHandCount >= 0 && opponent.handCardCount > _lastOpponentHandCount)
        {
            int drawCount = opponent.handCardCount - _lastOpponentHandCount;
            if (_opponentDrawAnimCoroutine != null) StopCoroutine(_opponentDrawAnimCoroutine);
            _opponentDrawAnimCoroutine = StartCoroutine(AnimateOpponentDrawBatch(drawCount));
        }
        else if (opponent != null && _lastOpponentHandCount >= 0 && opponent.handCardCount < _lastOpponentHandCount)
        {
            if (_opponentCardPlayed)
            {
                _opponentCardPlayed = false;
                RefreshOpponentHand();
            }
            else
            {
                int discardCount = _lastOpponentHandCount - opponent.handCardCount;
                if (_opponentDiscardAnimCoroutine != null) StopCoroutine(_opponentDiscardAnimCoroutine);
                _opponentDiscardAnimCoroutine = StartCoroutine(AnimateOpponentDiscardBatch(discardCount));
            }
        }
        else
        {
            _opponentCardPlayed = false;
            if (_opponentDrawAnimCoroutine == null)
                RefreshOpponentHand();
        }

        if (opponent != null)
            _lastOpponentHandCount = opponent.handCardCount;
    }

    private void RefreshOpponentHand()
    {
        if (_opponentHandContainer == null || _opponentCardBackPrefab == null || _currentState == null) return;
        var opponent = _currentState.GetOpponent(_myPlayerId);
        if (opponent == null)
            opponent = _currentState.playerB;
        if (opponent == null) return;

        int targetCount = opponent.handCardCount;

        for (int i = _opponentHandContainer.childCount - 1; i >= targetCount; i--)
            Destroy(_opponentHandContainer.GetChild(i).gameObject);

        for (int i = _opponentHandContainer.childCount; i < targetCount; i++)
        {
            var back = Instantiate(_opponentCardBackPrefab, _opponentHandContainer);
            back.transform.localScale = Vector3.one * 1.5f;
            if (back.GetComponent<HoverableCard>() == null)
                back.AddComponent<HoverableCard>();
            if (back.GetComponent<FloatingCard>() == null)
                back.AddComponent<FloatingCard>();
        }

        var backSprite = _opponentCardBackPrefab.GetComponent<Image>()?.sprite;
        if (opponent.handCardIds != null)
        {
            for (int i = 0; i < targetCount; i++)
            {
                if (i >= opponent.handCardIds.Count) break;
                if (i >= _opponentHandContainer.childCount) break;
                var child = _opponentHandContainer.GetChild(i).gameObject;
                int cid = opponent.handCardIds[i];
                if (cid > 0)
                {
                    ApplyCardSprite(child, cid);
                }
                else if (backSprite != null)
                {
                    var img = child.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = backSprite;
                        img.color = Color.white;
                    }
                }
            }
        }

        ArrangeOpponentHand();
    }

    private void ArrangeOpponentHand()
    {
        if (_opponentHandArranger != null)
            _opponentHandArranger.ArrangeCards();
    }

    private void EnterAnimationLock()
    {
        if (_isAnimationLocked) return;
        _isAnimationLocked = true;
        if (_handCardArranger != null)
        {
            _handCardArranger.PauseAllFloating(true);
            _handCardArranger.PauseAllHover(true);
        }
        DraggableCard.DropAllowed = false;
        RefreshHandCardDragStates();
        RefreshTurnIndicator();
    }

    private void ExitAnimationLock()
    {
        if (!_isAnimationLocked) return;
        _isAnimationLocked = false;
        RefreshTurnIndicator();
        if (_handCardArranger != null)
        {
            _handCardArranger.PauseAllFloating(false);
            _handCardArranger.PauseAllHover(false);
        }
        UpdateDropAllowed();
    }

    private void UpdateDropAllowed()
    {
        ClearClickPlay();
        if (_isAnimationLocked || (_client != null && _client.IsReconnecting))
        {
            DraggableCard.DropAllowed = false;
            RefreshHandCardDragStates();
            return;
        }

        if (_currentState == null)
        {
            DraggableCard.DropAllowed = false;
            RefreshHandCardDragStates();
            DisableAllFloatingCardGlows();
            return;
        }

        bool isMyTurn = _currentState.IsMyTurn(_myPlayerId);
        var phase = (GamePhase)_currentState.phase;
        var me = _currentState.GetMe(_myPlayerId);
        int playCount = me != null ? me.playCount : 0;
        int handCount = me != null && me.handCardIds != null ? me.handCardIds.Count : 0;
        bool canCancel = isMyTurn && playCount <= 0 && handCount > 0 && HasCancelableCardInHand(me);
        bool canInstant = isMyTurn && playCount <= 0 && handCount > 0 && HasInstantCardInHand(me);

        DraggableCard.DropAllowed = !_playRequestPending && (
            (phase == GamePhase.Playing && isMyTurn && ((playCount > 0 && handCount > 0) || canCancel || canInstant))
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

        bool isPlayingMyTurn = _currentState != null
            && (GamePhase)_currentState.phase == GamePhase.Playing
            && _currentState.IsMyTurn(_myPlayerId);

        var me = _currentState?.GetMe(_myPlayerId);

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

            bool showPlayableGlow = false;
            Color? glowColor = null;
            if (isPlayingMyTurn && me != null && me.handCardIds != null
                && idx >= 0 && idx < me.handCardIds.Count)
            {
                var gameCard = CardLibrary.GetCardById(me.handCardIds[idx]);
                if (gameCard != null && !IsCardDisabledByCurrentField(gameCard))
                {
                    bool isPlayable = !_playRequestPending && CardCanBeDragged(idx);
                    if (isPlayable)
                    {
                        bool isInstant = gameCard.keyword.HasFlag(CardKeyword.Instant)
                            || (me.instantActiveCardIds != null
                                && me.instantActiveCardIds.Contains(me.handCardIds[idx]));
                        bool isEnhance = me.enhanceActiveCardIds != null
                            && me.enhanceActiveCardIds.Contains(me.handCardIds[idx]);
                        bool isCancel = gameCard.keyword.HasFlag(CardKeyword.Cancel)
                            && EvaluateCancelConditionClient(me, gameCard);
                        if (isInstant)
                        {
                            showPlayableGlow = true;
                            glowColor = DraggableCard.InstantPlayableGlowColor;
                        }
                        else if (isEnhance)
                        {
                            showPlayableGlow = true;
                            glowColor = new Color(1f, 0.5f, 0.1f, 1f);
                        }
                        else if (isCancel)
                        {
                            showPlayableGlow = true;
                            glowColor = new Color(0.2f, 0.9f, 0.35f, 1f);
                        }
                        else
                        {
                            showPlayableGlow = true;
                        }
                    }
                }
            }
            if (showPlayableGlow)
                drag.SetPlayableGlow(showPlayableGlow, glowColor);
            else if (!showFlame)
                drag.SetPlayableGlow(false);
        }
    }

    private void DisableAllFloatingCardGlows()
    {
        if (_handCardContainer == null) return;
        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            var floating = _handCardContainer.GetChild(i).GetComponent<FloatingCard>();
            if (floating != null) floating.SetPlayableGlow(false);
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

        if (!_handCardsInitialized)
        {
            _handCardsInitialized = true;
            _initialDrawAnimating = true;
            var newCardIds = new List<int>();
            for (int i = existingCount; i < serverCount; i++)
            {
                newCardIds.Add(serverIds[i]);
            }
            _initialDrawCoroutine = StartCoroutine(AnimateInitialHandDraw(newCardIds));
            return;
        }

        if (_initialDrawAnimating)
            return;

        var drawCardIds = new List<int>();
        for (int i = existingCount; i < serverCount; i++)
        {
            drawCardIds.Add(serverIds[i]);
        }

        if (drawCardIds.Count > 0)
        {
            if (_drawAnimCoroutine != null)
                StopCoroutine(_drawAnimCoroutine);
            _drawAnimCoroutine = StartCoroutine(AnimateDrawBatch(drawCardIds));
            return;
        }

        ReindexHandCards();
        Canvas.ForceUpdateCanvases();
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

    private IEnumerator AnimateInitialHandDraw(List<int> cardIds)
    {
        for (int i = 0; i < cardIds.Count; i++)
        {
            int cardId = cardIds[i];
            yield return StartCoroutine(AnimateSelfDraw(cardId));
            yield return new WaitForSeconds(0.1f);
        }
        _handCardsInitialized = true;
        _initialDrawAnimating = false;
        _initialDrawCoroutine = null;
        UpdateDropAllowed();
        ReconcileHandWithServer();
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
        go.transform.localScale = Vector3.one * 1.5f;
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

    private GameObject _clickPlay;
    private DraggableCard _clickCard;

    private void ClearClickPlay()
    {
        if (_clickPlay != null)
        {
            _clickPlay.SetActive(false);
            Destroy(_clickPlay);
        }
        _clickPlay = null;
        _clickCard = null;
    }

    private void SelectClickPlay(int index)
    {
        var cards = _currentState?.GetMe(_myPlayerId)?.handCardIds;
        if (!DraggableCard.DropAllowed || !CardCanBeDragged(index) || cards == null ||
            index < 0 || index >= cards.Count || _myDisplayArea == null ||
            _handCardContainer == null || index >= _handCardContainer.childCount) return;
        var drag = _handCardContainer.GetChild(index).GetComponent<DraggableCard>();
        bool cancel = drag == _clickCard;
        ClearClickPlay();
        if (cancel || drag == null) return;
        int cardId = cards[index];
        _clickCard = drag;
        _clickPlay = new GameObject("PlaySelected", typeof(RectTransform), typeof(Image), typeof(Button));
        _clickPlay.transform.SetParent(_myDisplayArea, false);
        _clickPlay.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 88);
        _clickPlay.GetComponent<Image>().color = new Color(0.09f, 0.17f, 0.24f, 0.96f);
        var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(_clickPlay.transform, false);
        var text = label.GetComponent<TMP_Text>();
        text.font = _drawHintText != null ? _drawHintText.font : TMP_Settings.defaultFontAsset;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 18;
        text.fontSizeMax = 32;
        text.rectTransform.sizeDelta = new Vector2(284, 80);
        text.text = (_canRespond ? "响应 · " : "打出 · ") + CardLibrary.GetCardById(cardId)?.cardName;
        _clickPlay.GetComponent<Button>().onClick.AddListener(() =>
        {
            ClearClickPlay();
            if (!DraggableCard.DropAllowed || drag == null || drag.HandIndex != index ||
                !CardCanBeDragged(index) || _currentState.GetMe(_myPlayerId).handCardIds[index] != cardId) return;
            var canvas = _handCardContainer.GetComponentInParent<Canvas>();
            if (canvas == null) return;
            drag.transform.SetParent(canvas.rootCanvas.transform, true);
            OnCardDroppedToCenter(index, drag);
        });
    }

    private void OnHandCardClicked(int index)
    {
        if (_projectionSelectActive) return;
        if (_divinationSelectActive) return;
        if (_deckSelectActive) return;
        if (_opponentHandSelectActive) return;
        if (_currentState == null) return;

        if (_pendingDiscardCount > 0)
        {
            OnDiscardCardClicked(index);
            return;
        }

        if (_currentState.IsMyTurn(_myPlayerId) && (GamePhase)_currentState.phase == GamePhase.DiscardSelect
            && !_playRequestPending)
        {
            _client?.SendDiscardSelect(new int[] { index });
            return;
        }
        SelectClickPlay(index);
    }

    private bool IsCardLevelPlayableClient(GameCard card)
    {
        if (card == null || _currentState == null) return false;
        int requiredSituation = card.level - 1;
        return _currentState.currentSituation >= requiredSituation;
    }

    private bool HasPlayableCardInHand(ClientPlayerState me)
    {
        if (me == null || me.handCardIds == null || me.handCardIds.Count == 0) return false;

        bool hasMustPlayFirst = false;
        int mustPlayFirstCardId = 0;
        foreach (int cid in me.handCardIds)
        {
            var c = CardLibrary.GetCardById(cid);
            if (c != null && c.mustPlayFirst)
            {
                hasMustPlayFirst = true;
                mustPlayFirstCardId = cid;
                break;
            }
        }

        foreach (int cid in me.handCardIds)
        {
            var card = CardLibrary.GetCardById(cid);
            if (card == null) continue;
            if (!IsCardLevelPlayableClient(card)) continue;
            if (hasMustPlayFirst && cid != mustPlayFirstCardId) continue;
            return true;
        }

        return false;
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

            int cardId = me.handCardIds[handIndex];
            var card = CardLibrary.GetCardById(cardId);

            if (card != null && card.mustPlayLast && me.playCount > 0)
            {
                for (int i = 0; i < me.handCardIds.Count; i++)
                {
                    if (i == handIndex) continue;
                    var otherCard = CardLibrary.GetCardById(me.handCardIds[i]);
                    if (otherCard == null) continue;
                    if (!IsCardLevelPlayableClient(otherCard)) continue;
                    if (IsCardDisabledByCurrentField(otherCard)) continue;
                    return false;
                }
            }

            if (!IsCardLevelPlayableClient(card)) return false;

            if (me.playCount <= 0)
            {
                if (card != null && card.keyword.HasFlag(CardKeyword.Cancel))
                    return EvaluateCancelConditionClient(me, card);
                bool isInstant = card != null && (card.keyword.HasFlag(CardKeyword.Instant)
                    || (me.instantActiveCardIds != null && me.instantActiveCardIds.Contains(cardId)));
                if (isInstant)
                    return true;
                return false;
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
        if (_playRequestPending) return false;
        if (_isAnimationLocked) return false;
        var me = _currentState.GetMe(_myPlayerId);
        if (me == null) return false;

        return true;
    }

    private bool HasCancelableCardInHand(ClientPlayerState me)
    {
        if (me == null || me.handCardIds == null) return false;
        foreach (int cardId in me.handCardIds)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card == null || !card.keyword.HasFlag(CardKeyword.Cancel)) continue;
            if (IsCardDisabledByCurrentField(card)) continue;
            if (!IsCardLevelPlayableClient(card)) continue;
            if (EvaluateCancelConditionClient(me, card)) return true;
        }
        return false;
    }

    private bool HasInstantCardInHand(ClientPlayerState me)
    {
        if (me == null || me.handCardIds == null) return false;
        foreach (int cardId in me.handCardIds)
        {
            var card = CardLibrary.GetCardById(cardId);
            if (card == null) continue;
            bool isInstant = card.keyword.HasFlag(CardKeyword.Instant)
                || (me.instantActiveCardIds != null && me.instantActiveCardIds.Contains(cardId));
            if (!isInstant) continue;
            if (IsCardDisabledByCurrentField(card)) continue;
            if (!IsCardLevelPlayableClient(card)) continue;
            return true;
        }
        return false;
    }

    private bool IsCardDisabledByCurrentField(GameCard card)
    {
        if (card == null || _currentState == null || _currentState.fieldCardId == 0) return false;
        var fieldCard = CardLibrary.GetCardById(_currentState.fieldCardId);
        if (fieldCard == null || string.IsNullOrEmpty(fieldCard.keywordParam)) return false;
        return card.cardType == CardLibrary.ParseCardTypeFromKeyword(fieldCard.keywordParam);
    }

    private bool EvaluateCancelConditionClient(ClientPlayerState me, GameCard card)
    {
        if (card == null || string.IsNullOrEmpty(card.cancelCondition)) return false;
        return card.cancelCondition switch
        {
            "damage_dealt" => me.damageDealtThisTurn,
            "played_two_cards" => me.cardsPlayedThisTurn >= 2,
            "last_responded" => me.lastPlayedWasResponded,
            "hand_count_gte_5" => me.handCardIds != null && me.handCardIds.Count >= 5,
            "action_played_this_turn" => me.actionCardsPlayedThisTurn > 0,
            "played_ora_this_turn" => me.playedOraThisTurn,
            "prev_was_spell" => me.lastPlayedWasSpell,
            "has_shield" => me.buffs != null && me.buffs.Exists(b => b.shieldStacks > 0),
            "phase2_first_own_turn" => _currentState != null && _currentState.currentSituation == 1 && me.ownTurnsCompleted == 0,
            _ => false
        };
    }

    private void RefreshTurnIndicator()
    {
        if (_currentState == null) return;

        if (_turnIndicatorText != null)
        {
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
        }

        if (_turnCountText != null && _currentState.turnNumber > 0)
        {
            _turnCountText.gameObject.SetActive(true);
            _turnCountText.text = $"第 {_currentState.turnNumber} 回合";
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
        _lastResolveAttackerIsMe = isMyPlay;
        _playRequestPending = false;

        if (_currentState != null)
            _currentState.phase = (int)GamePhase.WaitingConfirm;

        if (info.card != null)
        {
            var gc = CardLibrary.GetCardById(info.card.cardId);
            _lastConfirmCardId = info.card.cardId;
            _lastConfirmPlayerName = info.playedByPlayerName;
            string cardName = gc != null ? gc.cardName : $"卡牌#{info.card.cardId}";
            AddHistoryEntry("play", info.playedByPlayerName, $"打出 {cardName}");
            if (isMyPlay)
            {
                _canRespond = false;
                _respondableHandIndices = null;
                UpdateDropAllowed();
                ShowCardInMyDisplay(info.card.cardId);
            }
            else
            {
                _opponentCardPlayed = true;
                PlayOpponentCardAnimation(info.card.cardId);
            }
        }

        if (isMyPlay)
        {
            if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
            ShowWaitingOpponentText("等待对手响应中……");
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
            _confirmButton.interactable = true;
            var confirmLabel = _confirmButton.GetComponentInChildren<TMP_Text>();
            if (confirmLabel != null)
                confirmLabel.text = _canRespond ? "放弃响应" : "继续结算";
        }
    }

    private struct ResolveSnapshot
    {
        public ResolveDTO info;
        public List<GameObject> centerCards;
        public int myOldStanceId;
        public int oppOldStanceId;
        public int oldFieldCardId;
        public int attackerOldHandCount;
        public int defenderOldPoison;
        public int myOldHp;
        public int oppOldHp;
    }

    private void HandleResolve(ResolveDTO info)
    {
        _canRespond = false;
        _respondableHandIndices = null;
        _playRequestPending = true;
        RefreshTurnIndicator();

        int myOldHp = -1;
        int oppOldHp = -1;
        int myOldStanceId = 0;
        int oppOldStanceId = 0;
        int attackerOldHandCount = 0;
        int defenderOldPoison = 0;
        int oldFieldCardId = _currentState?.fieldCardId ?? 0;
        if (_currentState != null)
        {
            var me = _currentState.GetMe(_myPlayerId);
            var opp = _currentState.GetOpponent(_myPlayerId);
            if (me != null) { myOldHp = me.hp; myOldStanceId = me.stanceCardId; }
            if (opp != null) { oppOldHp = opp.hp; oppOldStanceId = opp.stanceCardId; }
            var attacker = _lastResolveAttackerIsMe ? me : opp;
            var defender = _lastResolveAttackerIsMe ? opp : me;
            if (attacker != null) attackerOldHandCount = attacker.handCardIds?.Count ?? 0;
            if (defender?.buffs != null)
                foreach (var b in defender.buffs) defenderOldPoison += b.poisonStacks;
        }

        List<GameObject> centerCards;
        if (info.isResponseResolve)
        {
            _responseScenarioActive = true;
            Transform responseArea = _lastResolveAttackerIsMe ? _opponentDisplayArea : _myDisplayArea;
            centerCards = GrabDisplayCardsFromArea(responseArea);
        }
        else if (_responseScenarioActive)
        {
            Transform originalArea = _lastResolveAttackerIsMe ? _myDisplayArea : _opponentDisplayArea;
            centerCards = GrabDisplayCardsFromArea(originalArea);
        }
        else
        {
            centerCards = GrabAllDisplayCards();
        }

        if (info.projectionDisplayCardId > 0)
        {
            bool isMyProjection = _currentState != null && _currentState.currentTurnPlayerId == _myPlayerId;
            var projectedCard = SpawnProjectionDisplayCard(info.projectionDisplayCardId, isMyProjection);
            if (projectedCard != null)
                centerCards.Add(projectedCard);
        }

        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);

        if (_isResolving)
        {
            _pendingResolveQueue.Enqueue(new ResolveSnapshot
            {
                info = info,
                centerCards = centerCards,
                myOldStanceId = myOldStanceId,
                oppOldStanceId = oppOldStanceId,
                oldFieldCardId = oldFieldCardId,
                attackerOldHandCount = attackerOldHandCount,
                defenderOldPoison = defenderOldPoison,
                myOldHp = myOldHp,
                oppOldHp = oppOldHp
            });
        }
        else
        {
            try
            {
                _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[GameController] HandleResolve JSON parse failed: {ex.Message}");
            }
            _isResolving = true;
            StartCoroutine(HandleResolveSequence(info, centerCards, myOldStanceId, oppOldStanceId, oldFieldCardId, attackerOldHandCount, defenderOldPoison, myOldHp, oppOldHp));
        }
    }

    private IEnumerator AnimateResolveGlow(System.Collections.Generic.List<GameObject> cards)
    {
        if (cards == null || cards.Count == 0) yield break;

        var glowObjects = new List<GameObject>();
        var glowImages = new List<Image>();
        var glowCgs = new List<CanvasGroup>();

        float extend = 40f;
        foreach (var card in cards)
        {
            if (card == null) continue;
            RectTransform cardRt = card.GetComponent<RectTransform>();
            Vector2 cardSize = cardRt != null ? cardRt.sizeDelta : new Vector2(180f, 180f);

            var glowGo = new GameObject("ResolveGlow", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            var glowRt = glowGo.GetComponent<RectTransform>();
            var glowImg = glowGo.GetComponent<Image>();
            var glowCg = glowGo.GetComponent<CanvasGroup>();
            glowImg.sprite = BuildResolveGlowSprite(cardSize.x, cardSize.y, extend);
            glowImg.color = new Color(0f, 1f, 1f, 0f);
            glowImg.raycastTarget = false;
            glowCg.alpha = 0f;
            glowRt.SetParent(card.transform, false);
            glowRt.SetAsFirstSibling();
            glowRt.sizeDelta = new Vector2(cardSize.x + extend * 2f, cardSize.y + extend * 2f);
            glowRt.anchoredPosition = Vector2.zero;
            glowObjects.Add(glowGo);
            glowImages.Add(glowImg);
            glowCgs.Add(glowCg);
        }

        if (glowObjects.Count == 0) yield break;

        float fadeInDuration = 0.3f;
        float holdDuration = 0.2f;
        float fadeOutDuration = 0.25f;

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeInDuration);
            float a = UIAnimationHelper.EaseOutCubic(t);
            for (int i = 0; i < glowObjects.Count; i++)
            {
                if (glowImages[i] != null)
                {
                    var c = glowImages[i].color;
                    c.a = a * 0.7f;
                    glowImages[i].color = c;
                }
                if (glowCgs[i] != null) glowCgs[i].alpha = a;
            }
            yield return null;
        }

        for (int i = 0; i < glowObjects.Count; i++)
        {
            if (glowImages[i] != null)
            {
                var c = glowImages[i].color;
                c.a = 0.7f;
                glowImages[i].color = c;
            }
            if (glowCgs[i] != null) glowCgs[i].alpha = 1f;
        }

        yield return new WaitForSeconds(holdDuration);

        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);
            float a = 1f - UIAnimationHelper.EaseInCubic(t);
            for (int i = 0; i < glowObjects.Count; i++)
            {
                if (glowImages[i] != null)
                {
                    var c = glowImages[i].color;
                    c.a = a * 0.7f;
                    glowImages[i].color = c;
                }
                if (glowCgs[i] != null) glowCgs[i].alpha = a;
            }
            yield return null;
        }

        foreach (var go in glowObjects)
            Destroy(go);
    }

    private static Sprite BuildResolveGlowSprite(float cardW, float cardH, float extend)
    {
        float glowW = cardW + extend * 2f;
        float glowH = cardH + extend * 2f;
        float ratioW = cardW / glowW * 0.5f;
        float ratioH = cardH / glowH * 0.5f;

        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float inFadeTex = 18f;
        float outGlowTex = 25f;

        Color[] pixels = new Color[size * size];
        float hs = (size - 1) * 0.5f;
        float hW = size * ratioW;
        float hH = size * ratioH;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                float fx = px - hs;
                float fy = py - hs;
                float ax = fx < 0f ? -fx : fx;
                float ay = fy < 0f ? -fy : fy;
                float dx = ax - hW;
                float dy = ay - hH;
                float edgeDist = dx > dy ? dx : dy;

                if (edgeDist < -inFadeTex || edgeDist > outGlowTex) { pixels[py * size + px] = Color.clear; continue; }

                float a;
                if (edgeDist <= 0f)
                {
                    float distIn = -edgeDist;
                    float t = Mathf.Clamp01(distIn / inFadeTex);
                    a = Mathf.Pow(1f - t, 2.2f);
                }
                else
                {
                    float t = Mathf.Clamp01(edgeDist / outGlowTex);
                    a = Mathf.Pow(1f - t, 3f) * 0.9f;
                }

                pixels[py * size + px] = new Color(0f, 1f, 1f, a);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private void OnResolveFinished()
    {
        _client?.SendResolveComplete();

        if (_pendingResolveQueue.Count > 0)
        {
            var next = _pendingResolveQueue.Dequeue();
            if (next.info != null && !next.info.isResponseResolve)
                _responseScenarioActive = false;
            StartCoroutine(HandleResolveSequence(next.info, next.centerCards, next.myOldStanceId, next.oppOldStanceId, next.oldFieldCardId, next.attackerOldHandCount, next.defenderOldPoison, next.myOldHp, next.oppOldHp));
        }
        else
        {
            _isResolving = false;
            _responseScenarioActive = false;

            if (_deferredStateUpdate != null)
            {
                var deferred = _deferredStateUpdate;
                _deferredStateUpdate = null;
                HandleStateUpdate(deferred);
            }
        }
    }

    private IEnumerator HandleResolveSequence(ResolveDTO info, System.Collections.Generic.List<GameObject> centerCards, int myOldStanceId = 0, int oppOldStanceId = 0, int oldFieldCardId = 0, int attackerOldHandCount = 0, int defenderOldPoison = 0, int myOldHp = -1, int oppOldHp = -1)
    {
        try
        {
            _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[GameController] HandleResolveSequence JSON parse failed: {ex.Message}");
        }

        _pendingDiscardCount = info.pendingDiscardCount > 0 ? info.pendingDiscardCount : 0;
        UpdateRevealedCardsButton();

        var card = CardLibrary.GetCardById(info.cardId);
        string cardName = card != null ? card.cardName : $"卡牌#{info.cardId}";

        if (info.cardId == 36 && _theWorldSound != null)
            AudioManager.PlaySFX(_theWorldSound);
        if (info.cardId == 36)
            StartTheWorldEffect();
        if (info.cardId == 72)
            AudioManager.PlayUBWMusic();
        if (info.shieldBlocked > 0)
            AudioManager.PlayShieldBlockSFX();

        var resolveEffects = new List<string>();
        if (info.physicalDamage != 0) resolveEffects.Add($"物伤{info.physicalDamage}");
        if (info.magicDamage != 0) resolveEffects.Add($"法伤{info.magicDamage}");
        if (info.trueDamage != 0) resolveEffects.Add($"真伤{info.trueDamage}");
        if (info.poison != 0) resolveEffects.Add($"淬毒{info.poison}");
        if (info.shield != 0) resolveEffects.Add($"护盾{info.shield}");
        if (info.heal != 0) resolveEffects.Add($"回复{info.heal}");
        if (info.hpLoss != 0) resolveEffects.Add($"HP损失{info.hpLoss}");
        string resolveEffectStr = resolveEffects.Count > 0 ? $" | {string.Join(" ", resolveEffects)}" : "";
        string sourceName = _lastConfirmPlayerName ?? "?";
        AddHistoryEntry("resolve", sourceName, $"{cardName}{resolveEffectStr}");

        if (info.revealedCardId > 0)
        {
            var revealedCard = CardLibrary.GetCardById(info.revealedCardId);
            string revealedName = revealedCard != null ? revealedCard.cardName : $"卡牌#{info.revealedCardId}";
            AddHistoryEntry("reveal", "", $"公开对手手牌: {revealedName}");
        }
        else if (info.revealedCardId == -1)
        {
            var meState = _currentState?.GetMe(_myPlayerId);
            var oppState = _currentState?.GetOpponent(_myPlayerId);
            if (oppState != null && oppState.revealedCardIds != null)
            {
                var names = new List<string>();
                foreach (int cid in oppState.revealedCardIds)
                {
                    if (oppState.handCardIds != null && oppState.handCardIds.Contains(cid))
                    {
                        var rc = CardLibrary.GetCardById(cid);
                        names.Add(rc != null ? rc.cardName : $"#{cid}");
                    }
                }
                if (names.Count > 0)
                    AddHistoryEntry("reveal", "", $"公开全部手牌({names.Count}张): {string.Join(", ", names)}");
            }
        }

        if (centerCards != null && centerCards.Count > 0)
            yield return StartCoroutine(AnimateResolveGlow(centerCards));

        if (_currentState != null)
        {
            var resolvedCard = CardLibrary.GetCardById(info.cardId);
            int attackerOldStance = _lastResolveAttackerIsMe ? myOldStanceId : oppOldStanceId;

            bool stanceTriggered = false;
            if (attackerOldStance == 133 && resolvedCard != null && resolvedCard.cardType == CardType.Action)
                stanceTriggered = true;
            if (attackerOldStance == 95 && defenderOldPoison > 0)
                stanceTriggered = true;
            if (attackerOldStance == 116 && attackerOldHandCount == 1)
                stanceTriggered = true;

            if (stanceTriggered)
            {
                Image attackerImage = _lastResolveAttackerIsMe ? _myStanceImage : _opponentStanceImage;
                var cr = PlayStanceTriggerEffect(attackerImage);
                if (cr != null) yield return cr;
            }
        }

        if (info.autoDiscardedCardIds != null && info.autoDiscardedCardIds.Count > 0)
        {
            int discardN = info.autoDiscardedCardIds.Count;
            if (_lastResolveAttackerIsMe)
            {
                int handCount = _handCardContainer?.childCount ?? 0;
                if (discardN >= handCount && handCount > 0)
                    yield return StartCoroutine(AnimateAutoDiscardAll(discardN));
                else
                    yield return StartCoroutine(AnimateAutoDiscardN(discardN));
            }
            else
            {
                int oppHandCount = _opponentHandContainer?.childCount ?? 0;
                if (discardN >= oppHandCount && oppHandCount > 0)
                    yield return StartCoroutine(AnimateOpponentAutoDiscardAll(discardN));
                else
                    yield return StartCoroutine(AnimateOpponentAutoDiscardN(discardN));
            }
        }

        yield return StartCoroutine(ReconcileHandCoroutine());

        if (_choicePanel != null)
            _choicePanel.SetActive(false);

        if (_fieldCardImage != null)
            UpdateFieldCardImage(_currentState.fieldCardId);
        UpdateStanceImages();

        bool hasCenterCards = centerCards != null && centerCards.Count > 0;

        if (hasCenterCards)
        {
            var resolvedCard = CardLibrary.GetCardById(info.cardId);
            if (resolvedCard != null && resolvedCard.keyword.HasFlag(CardKeyword.Stance))
            {
                var newMe = _currentState?.GetMe(_myPlayerId);
                var newOpp = _currentState?.GetOpponent(_myPlayerId);
                int newMyStanceId = newMe?.stanceCardId ?? 0;
                int newOppStanceId = newOpp?.stanceCardId ?? 0;

                Image targetStanceImage = null;
                if (newMyStanceId != myOldStanceId && newMyStanceId > 0)
                    targetStanceImage = _myStanceImage;
                else if (newOppStanceId != oppOldStanceId && newOppStanceId > 0)
                    targetStanceImage = _opponentStanceImage;

                if (targetStanceImage != null && targetStanceImage.gameObject.activeSelf)
                {
                    Vector3 targetWorldPos = targetStanceImage.transform.position;
                    Vector2 targetSize = (targetStanceImage.transform as RectTransform)?.sizeDelta ?? new Vector2(120, 120);
                    targetStanceImage.gameObject.SetActive(false);

                    GameObject stanceCardGo = null;
                    for (int i = centerCards.Count - 1; i >= 0; i--)
                    {
                        if (centerCards[i] != null)
                        {
                            stanceCardGo = centerCards[i];
                            centerCards.RemoveAt(i);
                            break;
                        }
                    }

                    if (stanceCardGo != null)
                        yield return StartCoroutine(AnimateCardToStanceArea(stanceCardGo, targetWorldPos, info.cardId, targetSize, targetStanceImage));
                    else
                        targetStanceImage.gameObject.SetActive(true);

                    hasCenterCards = centerCards.Count > 0;
                }
            }
        }

        if (hasCenterCards && _fieldCardImage != null)
        {
            var resolvedCard2 = CardLibrary.GetCardById(info.cardId);
            if (resolvedCard2 != null && resolvedCard2.keyword.HasFlag(CardKeyword.Field))
            {
                int newFieldCardId = _currentState?.fieldCardId ?? 0;
                if (newFieldCardId != oldFieldCardId && newFieldCardId > 0 && _fieldCardImage.gameObject.activeSelf)
                {
                    Vector3 targetWorldPos = _fieldCardImage.transform.position;
                    Vector2 targetSize = (_fieldCardImage.transform as RectTransform)?.sizeDelta ?? new Vector2(180, 180);
                    _fieldCardImage.gameObject.SetActive(false);

                    GameObject fieldCardGo = null;
                    for (int i = centerCards.Count - 1; i >= 0; i--)
                    {
                        if (centerCards[i] != null)
                        {
                            fieldCardGo = centerCards[i];
                            centerCards.RemoveAt(i);
                            break;
                        }
                    }

                    if (fieldCardGo != null)
                        yield return StartCoroutine(AnimateCardToStanceArea(fieldCardGo, targetWorldPos, info.cardId, targetSize, _fieldCardImage));
                    else
                        _fieldCardImage.gameObject.SetActive(true);

                    hasCenterCards = centerCards.Count > 0;
                }
            }
        }

        if (info.projectionDisplayCardId > 0)
        {
            if (hasCenterCards)
            {
                var projectedCard = centerCards[centerCards.Count - 1];
                yield return StartCoroutine(AnimateProjectionCardToCenter(projectedCard));
                yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            }
            else
            {
                yield return new WaitForSeconds(0.3f);
            }
            hasCenterCards = false;
            centerCards.Clear();
            bool hasPendingInteraction = info.pendingDeckSelect
                || info.pendingDivination
                || info.pendingDiscardCount > 0
                || info.pendingProjectionSelect
                || info.pendingOpponentHandSelect;
            if (!hasPendingInteraction)
            {
                HideWaitingOpponentText();
                OnResolveFinished();
                yield break;
            }
        }

        if (info.repeatCount > 0 && hasCenterCards)
        {
            ClientPlayerState me = _currentState != null ? _currentState.GetMe(_myPlayerId) : null;
            ClientPlayerState opp = _currentState != null ? _currentState.GetOpponent(_myPlayerId) : null;
            ClientPlayerState victim = null;
            TMP_Text victimScoreText = null;

            if (me != null && me.hp + info.repeatDamage == info.repeatStartHp)
            {
                victim = me;
                victimScoreText = _myScoreText;
            }
            else if (opp != null && opp.hp + info.repeatDamage == info.repeatStartHp)
            {
                victim = opp;
                victimScoreText = _opponentScoreText;
            }

            if (victim != null && info.repeatStartHp >= 0)
                victim.hp = info.repeatStartHp;

            ShowResolvePanelForRepeat(info);

            for (int bounceIdx = 0; bounceIdx < info.repeatCount; bounceIdx++)
            {
                for (int i = 0; i < centerCards.Count; i++)
                {
                    if (centerCards[i] != null)
                        yield return StartCoroutine(AnimateSingleBounce(centerCards[i]));
                }

                int hitDamage = (info.repeatHitDamages != null && bounceIdx < info.repeatHitDamages.Count)
                    ? info.repeatHitDamages[bounceIdx] : 1;

                if (victim != null)
                {
                    int oldHp = victim.hp;
                    victim.hp = Mathf.Max(0, victim.hp - hitDamage);
                    if (victimScoreText != null)
                    {
                        bool isMy = victimScoreText == _myScoreText;
                        if (isMy) { if (_myScoreAnimCoroutine != null) StopCoroutine(_myScoreAnimCoroutine); }
                        else { if (_opponentScoreAnimCoroutine != null) StopCoroutine(_opponentScoreAnimCoroutine); }
                        var vRt = victimScoreText.GetComponent<RectTransform>();
                        if (vRt != null) vRt.localScale = isMy ? _myScoreOriginalScale : _opponentScoreOriginalScale;
                        StartCoroutine(AnimateScoreChange(victimScoreText, oldHp, victim.hp, isMy));
                    }
                }

                UpdateResolvePanelForRepeat(info, bounceIdx + 1, hitDamage);
                yield return new WaitForSeconds(0.25f);
            }
            yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            OnResolveFinished();
            yield break;
        }

        if (info.pendingDivination)
        {
            if (hasCenterCards)
                yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            bool isMyDivination = info.divinationPlayerId == _myPlayerId;
            if (isMyDivination && info.divinationCardIds != null)
            {
                HideWaitingOpponentText();
                ShowDivinationSelectMode(info.divinationCardIds, info.divinationX);
            }
            else
            {
                ShowWaitingOpponentText("等待对手占卜中……");
                yield return new WaitForSeconds(0.3f);
                OnResolveFinished();
            }
            yield break;
        }

        if (info.pendingDeckSelect)
        {
            if (hasCenterCards)
                yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            if (_currentState != null && _currentState.IsMyTurn(_myPlayerId) && info.deckSelectCardIds != null)
            {
                HideWaitingOpponentText();
                ShowDeckSelectMode(info.deckSelectCardIds);
            }
            else
            {
                ShowWaitingOpponentText("等待对手检索中……");
                yield return new WaitForSeconds(0.3f);
                OnResolveFinished();
            }
            yield break;
        }

        if (info.pendingOpponentHandSelect && info.pendingOpponentHandSelectCardIds != null)
        {
            if (hasCenterCards)
                yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            if (_currentState != null && _currentState.IsMyTurn(_myPlayerId))
            {
                HideWaitingOpponentText();
                ShowOpponentHandSelectMode(info.pendingOpponentHandSelectCardIds);
            }
            else
            {
                ShowWaitingOpponentText("等待对手选择中……");
                yield return new WaitForSeconds(0.3f);
                OnResolveFinished();
            }
            yield break;
        }

        if (info.pendingProjectionSelect)
        {
            if (hasCenterCards)
                yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            if (_currentState != null && _currentState.IsMyTurn(_myPlayerId))
            {
                HideWaitingOpponentText();
                ShowProjectionSelectMode();
                yield break;
            }
            ShowWaitingOpponentText("等待对手选择中……");
                yield return new WaitForSeconds(0.3f);
                OnResolveFinished();
                yield break;
        }

        if (info.pendingDiscardCount > 0)
        {
            if (hasCenterCards)
                yield return StartCoroutine(AnimateAllCenterCards(centerCards));
            if (_currentState != null && _currentState.IsMyTurn(_myPlayerId))
            {
                HideWaitingOpponentText();
                ShowDiscardMode(info.pendingDiscardCount);
                yield break;
            }
            ShowWaitingOpponentText("等待对手弃牌中……");
            yield return new WaitForSeconds(0.3f);
            OnResolveFinished();
            yield break;
        }

        if (myOldHp >= 0 && _currentState != null)
        {
            var me = _currentState.GetMe(_myPlayerId);
            var opp = _currentState.GetOpponent(_myPlayerId);
            int myDamage = (me != null) ? myOldHp - me.hp : 0;
            int oppDamage = (opp != null) ? oppOldHp - opp.hp : 0;
            int maxDamage = Mathf.Max(myDamage, oppDamage);
            Vector2 hitDir = myDamage >= oppDamage ? Vector2.down : Vector2.up;

            if (myDamage > 0 || oppDamage > 0)
            {
                Image targetPortrait = myDamage >= oppDamage ? _myPortraitImage : _opponentPortraitImage;
                Transform sourceArea;
                if (info.isResponseResolve)
                    sourceArea = _lastResolveAttackerIsMe ? _opponentDisplayArea : _myDisplayArea;
                else if (_responseScenarioActive)
                    sourceArea = _lastResolveAttackerIsMe ? _myDisplayArea : _opponentDisplayArea;
                else
                    sourceArea = _lastResolveAttackerIsMe ? _myDisplayArea : _opponentDisplayArea;
                yield return StartCoroutine(AnimateDamageProjectile(info.cardId, targetPortrait, sourceArea, centerCards));
            }

            var effects = new List<Coroutine>();

            if (myDamage > 0)
                effects.Add(StartCoroutine(AnimateDamageNumber(myDamage, _myDamageNumberText, _myScoreText)));
            if (oppDamage > 0)
                effects.Add(StartCoroutine(AnimateDamageNumber(oppDamage, _opponentDamageNumberText, _opponentScoreText)));

            if (maxDamage >= 5)
            {
                if (_shakeScreenCoroutine != null) StopCoroutine(_shakeScreenCoroutine);
                _shakeScreenCoroutine = StartCoroutine(ShakeScreen(0.6f, 28f, hitDir));
                effects.Add(_shakeScreenCoroutine);
                effects.Add(StartCoroutine(FlashScreenRed()));
                AudioManager.PlayHitSFX(1.0f);
            }
            else if (maxDamage >= 2)
            {
                if (_shakeScreenCoroutine != null) StopCoroutine(_shakeScreenCoroutine);
                _shakeScreenCoroutine = StartCoroutine(ShakeScreen(0.35f, 15f, hitDir));
                effects.Add(_shakeScreenCoroutine);
                AudioManager.PlayHitSFX(0.5f);
            }

            foreach (var cr in effects)
                yield return cr;
        }

        ShowGamePanel();

        if (hasCenterCards)
        {
            yield return StartCoroutine(AnimateAllCenterCards(centerCards));
        }
        else
        {
            yield return new WaitForSeconds(0.3f);
        }

        HideWaitingOpponentText();
        StartCoroutine(TryAutoPlayChaos());

        OnResolveFinished();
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

        if (newCardIds.Count > 0)
        {
            if (_drawAnimCoroutine != null)
                StopCoroutine(_drawAnimCoroutine);
            ReindexHandCards();
            _drawAnimCoroutine = StartCoroutine(AnimateDrawBatch(newCardIds));
            yield return _drawAnimCoroutine;
        }
        else
        {
            ReindexHandCards();
            Canvas.ForceUpdateCanvases();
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
        var rt = banner.transform as RectTransform;
        if (rt == null) yield break;

        float originalX = rt.anchoredPosition.x;
        float bannerWidth = rt.rect.width > 0f ? rt.rect.width : 800f;
        float offScreenLeft = -bannerWidth - 200f;
        float offScreenRight = Screen.width + bannerWidth + 200f;

        rt.anchoredPosition = new Vector2(offScreenLeft, rt.anchoredPosition.y);
        banner.SetActive(true);

        yield return UIAnimationHelper.SlideBannerIn(rt, originalX, _bannerSlideInDuration);
        yield return new WaitForSeconds(_bannerStayDuration);
        yield return UIAnimationHelper.SlideBannerOut(rt, offScreenRight, _bannerSlideOutDuration);

        rt.anchoredPosition = new Vector2(originalX, rt.anchoredPosition.y);
        banner.SetActive(false);
    }

    private System.Collections.IEnumerator ShowPhaseBanner()
    {
        if (_drawPanelPhaseBanner == null) yield break;
        if (_showPhaseBannerCoroutine != null)
            StopCoroutine(_showPhaseBannerCoroutine);
        _showPhaseBannerCoroutine = StartCoroutine(ShowTurnBanner(_drawPanelPhaseBanner));
        yield return _showPhaseBannerCoroutine;
        _showPhaseBannerCoroutine = null;
    }

    private System.Collections.IEnumerator ShowDanceNotification(string text)
    {
        Canvas rootCanvas = _rootCanvas;
        if (rootCanvas == null)
            rootCanvas = FindObjectOfType<Canvas>();

        Transform canvasTr;
        if (rootCanvas != null)
            canvasTr = rootCanvas.transform;
        else
            canvasTr = transform;

        var go = new GameObject("DanceNotification", typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(canvasTr, false);
        rt.SetAsLastSibling();

        var overlayCanvas = go.AddComponent<Canvas>();
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 900;

        var scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1.0f;

        go.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        UIHelper.EnsureRenderTextureRaycaster(overlayCanvas);

        rt.anchorMin = new Vector2(0.5f, 0.85f);
        rt.anchorMax = new Vector2(0.5f, 0.85f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(600, 80);

        var label = go.AddComponent<TMPro.TextMeshProUGUI>();
        label.text = text;
        label.alignment = TMPro.TextAlignmentOptions.Center;
        label.fontSize = 32;
        label.font = ResolveHistoryFont();
        label.color = new Color(1f, 0.7f, 0.1f, 1f);
        label.outlineWidth = 0.3f;
        label.outlineColor = new Color(0.5f, 0.2f, 0f, 1f);
        label.raycastTarget = false;

        var canvasGroup = go.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        yield return UIAnimationHelper.FadeIn(canvasGroup, 0.3f);
        yield return new WaitForSeconds(1.5f);
        yield return UIAnimationHelper.FadeOut(canvasGroup, 0.3f);

        Destroy(go);
    }

    private void OnEndTurnClicked()
    {
        if (!CanEndTurn())
        {
            if (_endTurnButton != null)
            {
                _endTurnButton.interactable = false;
                _endTurnButton.interactable = true;
            }
            return;
        }
        if (_endTurnButton != null)
        {
            _endTurnButton.interactable = false;
        }
        _playRequestPending = true;
        DraggableCard.DropAllowed = false;
        RefreshHandCardDragStates();
        if (_turnEndBanner != null)
            StartCoroutine(ShowTurnBannerAndSendEndTurn());
        else
            _client?.EndTurn();
    }

    private IEnumerator ShowTurnBannerAndSendEndTurn()
    {
        if (_turnEndBanner != null)
        {
            if (_showTurnBannerCoroutine != null) StopCoroutine(_showTurnBannerCoroutine);
            _showTurnBannerCoroutine = StartCoroutine(ShowTurnBanner(_turnEndBanner));
            yield return _showTurnBannerCoroutine;
        }
        _client?.EndTurn();
    }

    private void HandleGameEnd(GameEndInfo info)
    {
        CleanupTheWorldEffect();
        AudioManager.StopAllMusic();
        if (_endPanel == null) return;
        EnsureRootVisible();

        bool isWin = info.winnerPlayerId == _myPlayerId;
        _playRequestPending = true;
        DraggableCard.DropAllowed = false;
        CloseExitConfirm();
        ClearClickPlay();
        if (!string.IsNullOrEmpty(info.reason))
        {
            StopAllCoroutines();
            HideAllPanels();
        }
        if (_endPlayAgainButton != null)
        {
            _endPlayAgainButton.gameObject.SetActive(string.IsNullOrEmpty(info.reason));
            _endPlayAgainButton.interactable = true;
            var replay = _endPlayAgainButton.GetComponentInChildren<TMP_Text>(true);
            if (replay != null) replay.text = "再来一局";
        }
        bool isDraw = info.winnerPlayerId == -1;
        bool isSpectator = _currentState != null && _currentState.GetMe(_myPlayerId) == null;

        if (_endResultImage != null)
        {
            if (isWin && _winSprite != null)
                _endResultImage.sprite = _winSprite;
            else if (!isWin && !isDraw && _loseSprite != null)
                _endResultImage.sprite = _loseSprite;
            _endResultImage.gameObject.SetActive(!isDraw);
        }

        if (_endResultText != null)
        {
            if (isWin)
            {
                _endResultText.text = "你赢了!";
                _endResultText.color = Color.green;
            }
            else if (isDraw)
            {
                _endResultText.text = "平局!";
                _endResultText.color = Color.yellow;
            }
            else
            {
                if (isSpectator && !string.IsNullOrEmpty(info.winnerPlayerName))
                {
                    _endResultText.text = $"{info.winnerPlayerName} 赢了!";
                    _endResultText.color = Color.green;
                }
                else
                {
                    _endResultText.text = "你输了";
                    _endResultText.color = Color.red;
                }
            }
        }

        if (_endScoreText == null)
        {
            var label = new GameObject("ResultSummary", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(_endPanel.transform, false);
            _endScoreText = label.GetComponent<TMP_Text>();
            _endScoreText.font = _endReturnButton?.GetComponentInChildren<TMP_Text>(true)?.font ?? TMP_Settings.defaultFontAsset;
            _endScoreText.fontSize = 32;
            _endScoreText.alignment = TextAlignmentOptions.Center;
            _endScoreText.raycastTarget = false;
            var rt = _endScoreText.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.87f);
            rt.sizeDelta = new Vector2(720, 80);
        }
        bool isA = info.playerAId == _myPlayerId;
        _endScoreText.text = !string.IsNullOrEmpty(info.reason)
            ? (isWin ? "对手" : "") + info.reason + (isWin ? "，你获胜了" : "")
            : $"我方 HP {(isA ? info.playerAScore : info.playerBScore)}    对手 HP {(isA ? info.playerBScore : info.playerAScore)}";

        string winnerStr = isWin ? "你赢了!" :
                           isDraw ? "平局!" :
                           !string.IsNullOrEmpty(info.winnerPlayerName) ? $"{info.winnerPlayerName} 赢了!" : "你输了";
        AddHistoryEntry("end", "", $"游戏结束  {winnerStr}");

        StartCoroutine(GameEndSequence());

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
                var text = textGo.AddComponent<TextMeshProUGUI>();
                text.text = "再来一局";
                text.fontSize = 50;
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
                btnRt.sizeDelta = new Vector2(324, 90);
                btnRt.anchoredPosition = new Vector2(0, 0);

                btn.onClick.AddListener(OnPlayAgainClicked);
            }
        }
    }

    private IEnumerator GameEndSequence()
    {
        if (_gamePanel != null && _gamePanel.activeSelf)
            yield return UIAnimationHelper.FadeOutPanel(_gamePanel, 0.5f);

        HideAllPanels();

        yield return UIAnimationHelper.FadeInPanel(_endPanel, 0.5f);
    }

    private void OnEndReturnClicked()
    {
        if (_endPanel != null) _endPanel.SetActive(false);
        ReturnToLobby();
    }

    private void OnPlayAgainClicked()
    {
        if (_client == null || !_client.IsLoggedIn) return;
        if (_currentState?.GetOpponent(_myPlayerId)?.playerId < 0)
        {
            _client.SendAIGameStart();
            return;
        }
        _client.SendReady();
        if (_endPlayAgainButton != null)
        {
            _endPlayAgainButton.interactable = false;
            var text = _endPlayAgainButton.GetComponentInChildren<TMP_Text>(true);
            if (text != null) text.text = "等待对手";
        }
    }

    public void ReturnToLobby()
    {
        AudioManager.PlayLobbyMusic(AudioManager.SwitchDelay);
        ResetAllGameState();
        _client?.LeaveRoom();

        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(
                onComplete: () =>
                {
                },
                setupAction: DoReturnToLobby);
        }
        else
        {
            DoReturnToLobby();
        }
    }

    public void ResetForTutorial()
    {
        ResetAllGameState();
    }

    private void ResetAllGameState()
    {
        ClearClickPlay();
        if (_centerFadeCoroutine != null) { StopCoroutine(_centerFadeCoroutine); _centerFadeCoroutine = null; }
        if (_flipCoroutine != null) { StopCoroutine(_flipCoroutine); _flipCoroutine = null; }
        if (_gamePanelFadeCoroutine != null) { StopCoroutine(_gamePanelFadeCoroutine); _gamePanelFadeCoroutine = null; }
        if (_drawAnimCoroutine != null) { StopCoroutine(_drawAnimCoroutine); _drawAnimCoroutine = null; }
        if (_discardUIUpdateCoroutine != null) { StopCoroutine(_discardUIUpdateCoroutine); _discardUIUpdateCoroutine = null; }
        if (_myScoreAnimCoroutine != null) { StopCoroutine(_myScoreAnimCoroutine); _myScoreAnimCoroutine = null; }
        if (_opponentScoreAnimCoroutine != null) { StopCoroutine(_opponentScoreAnimCoroutine); _opponentScoreAnimCoroutine = null; }
        if (_revealedCardsPreviewCoroutine != null) { StopCoroutine(_revealedCardsPreviewCoroutine); _revealedCardsPreviewCoroutine = null; }
        if (_errorTipCoroutine != null) { StopCoroutine(_errorTipCoroutine); _errorTipCoroutine = null; }
        if (_hideChoiceModalCoroutine != null) { StopCoroutine(_hideChoiceModalCoroutine); _hideChoiceModalCoroutine = null; }
        CloseDiscardPanel();
        CloseExitConfirm();
        if (_myConnectionText != null) _myConnectionText.gameObject.SetActive(false);
        if (_opConnectionText != null) _opConnectionText.gameObject.SetActive(false);
        if (_centerAnnounceCoroutine != null) { StopCoroutine(_centerAnnounceCoroutine); _centerAnnounceCoroutine = null; }
        if (_centerAnnounceText != null) _centerAnnounceText.gameObject.SetActive(false);

        CleanupTheWorldEffect();

        _currentState = null;
        _initialDrawCards = null;

        _selectedIndices.Clear();
        _canRespond = false;
        _respondableHandIndices = null;
        _playRequestPending = false;
        _isResolving = false;
        _responseScenarioActive = false;
        _pendingResolveQueue.Clear();
        _pendingPlayHandIndex = -1;
        _pendingChoiceIndex = -1;
        _isSituationDraw = false;
        _requiredSelectionCount = 5;
        _gameStartReceived = false;

        _handCardIds.Clear();
        _handCardsInitialized = false;
        _initialDrawAnimating = false;

        _discardSelectedIndices.Clear();
        _pendingDiscardCount = 0;

        ClearProjectionSelectCards();
        _projectionSelectActive = false;

        ClearDivinationSelectCards();
        _divinationSelectActive = false;

        ClearDeckSelectCards();
        _deckSelectActive = false;

        if (_recoveryPanel != null) Destroy(_recoveryPanel);
        ClearOpponentHandSelectCards();
        _opponentHandSelectActive = false;

        CleanupRevealScrollView();

        if (_handCardArranger != null) _handCardArranger.CancelArrange();
        if (_opponentHandArranger != null) _opponentHandArranger.CancelArrange();

        foreach (var c in _drawPileStack) Destroy(c);
        _drawPileStack.Clear();
        _lastDrawPileCount = -1;
        _lastOpponentHandCount = -1;

        _historyEntries.Clear();
        _roundCounter = 0;
        _lastConfirmCardId = 0;
        _lastConfirmPlayerName = null;

        if (_centerCardCache != null) { Destroy(_centerCardCache); _centerCardCache = null; }
        if (_revealedCardsPreview != null) { Destroy(_revealedCardsPreview); _revealedCardsPreview = null; }

        if (_turnStartBanner != null) _turnStartBanner.SetActive(false);
        if (_turnEndBanner != null) _turnEndBanner.SetActive(false);
        if (_drawPanelPhaseBanner != null) _drawPanelPhaseBanner.SetActive(false);
        if (_showPhaseBannerCoroutine != null) { StopCoroutine(_showPhaseBannerCoroutine); _showPhaseBannerCoroutine = null; }
        if (_fieldCardImage != null) _fieldCardImage.gameObject.SetActive(false);
        if (_myStanceImage != null) _myStanceImage.gameObject.SetActive(false);
        if (_opponentStanceImage != null) _opponentStanceImage.gameObject.SetActive(false);
        if (_myStanceText != null) _myStanceText.text = "";
        if (_opponentStanceText != null) _opponentStanceText.text = "";
        if (_myStanceTurnsText != null) _myStanceTurnsText.text = "";
        if (_opponentStanceTurnsText != null) _opponentStanceTurnsText.text = "";
        if (_pendingCardText != null) _pendingCardText.gameObject.SetActive(false);
        if (_errorTipText != null) _errorTipText.gameObject.SetActive(false);
        if (_centerAnnounceText != null) _centerAnnounceText.gameObject.SetActive(false);
        if (_endTurnButton != null) _endTurnButton.interactable = false;
        if (_revealedCardsButton != null) _revealedCardsButton.gameObject.SetActive(false);
        if (_historyPanel != null) _historyPanel.SetActive(false);

        if (_myNameText != null) _myNameText.text = "";
        if (_myScoreText != null) _myScoreText.text = "";
        if (_myPlayCountText != null) _myPlayCountText.text = "";
        if (_myDiscardCountText != null) _myDiscardCountText.text = "";
        if (_myBuffsText != null) _myBuffsText.text = "";
        if (_myBuffPanel != null) _myBuffPanel.UpdateBuffs(null);
        if (_myDamageTakenText != null) _myDamageTakenText.text = "";
        if (_opponentNameText != null) _opponentNameText.text = "";
        if (_opponentScoreText != null) _opponentScoreText.text = "";
        if (_opponentCardCountText != null) _opponentCardCountText.text = "";
        if (_opponentDiscardCountText != null) _opponentDiscardCountText.text = "";
        if (_opponentPlayCountText != null) _opponentPlayCountText.text = "";
        if (_opponentBuffsText != null) _opponentBuffsText.text = "";
        if (_opponentBuffPanel != null) _opponentBuffPanel.UpdateBuffs(null);
        if (_myStatusDisplay != null) _myStatusDisplay.ResetAll();
        if (_opponentStatusDisplay != null) _opponentStatusDisplay.ResetAll();
        CloseBuffPopup();
        if (_opponentDamageTakenText != null) _opponentDamageTakenText.text = "";
        if (_myCardCountText != null) _myCardCountText.text = "";
        if (_opCardCountText != null) _opCardCountText.gameObject.SetActive(false);
        ClearEnPanel();
        if (_drawPileCountText != null) _drawPileCountText.text = "";
        if (_turnIndicatorText != null) _turnIndicatorText.text = "";
        if (_turnCountText != null) _turnCountText.text = "";

        HideAllPanels();

        if (_handCardContainer != null)
        {
            foreach (Transform child in _handCardContainer)
                Destroy(child.gameObject);
        }

        if (_opponentHandContainer != null)
        {
            foreach (Transform child in _opponentHandContainer)
                Destroy(child.gameObject);
        }
    }

    private void DoReturnToLobby()
    {
        if (_cardPreviewImage != null)
            _cardPreviewImage.gameObject.SetActive(false);

        if (_lobbyPage != null)
        {
            LobbyController.SetSharedClient(_client);
            _lobbyPage.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    private Sprite GetCardSprite(int cardId, bool isEnhanced = false)
    {
        if (isEnhanced)
        {
            var enhancedLoaded = Resources.Load<Sprite>($"CardImages/{cardId}_e");
            if (enhancedLoaded != null) return enhancedLoaded;
        }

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
        var hover = cardGo.GetComponent<HoverableCard>();
        if (hover != null) hover.CardId = cardId;
        var image = cardGo.GetComponent<Image>();
        var me = _currentState?.GetMe(_myPlayerId);
        bool isEnhanced = me != null && me.enhanceActiveCardIds != null
            && me.enhanceActiveCardIds.Contains(cardId);
        var sprite = GetCardSprite(cardId, isEnhanced);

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

    private void ApplyPortraitImage(Image image, string characterId)
    {
        if (image == null || string.IsNullOrEmpty(characterId)) return;
        var sprite = CharacterLibrary.LoadPortraitSprite(characterId);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.preserveAspect = true;
            image.enabled = true;
        }
        else
        {
            image.enabled = false;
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
            if (buff.shieldStacks > 0 || buff.poisonStacks > 0) continue;
            if (!string.IsNullOrEmpty(buff.buffName))
                parts.Add($"<link=\"{buff.buffName}\">{buff.buffName}</link>");
        }
        return string.Join(" ", parts);
    }

    private void UpdateCardCountTexts(ClientPlayerState me, ClientPlayerState opponent)
    {
        bool isSpectator = me == null;

        if (_myCardCountText != null)
        {
            if (me != null)
            {
                int handCount = me.handCardIds != null ? me.handCardIds.Count : 0;
                int limit = me.handCardLimit > 0 ? me.handCardLimit : GameLogic.MAX_HAND_SIZE;
                _myCardCountText.text = $"手牌 {handCount}/{limit}";
            }
            else
            {
                _myCardCountText.text = "";
            }
        }

        if (_opCardCountText != null)
        {
            if (isSpectator && opponent != null)
            {
                int handCount = opponent.handCardCount;
                int limit = opponent.handCardLimit > 0 ? opponent.handCardLimit : GameLogic.MAX_HAND_SIZE;
                _opCardCountText.text = $"手牌 {handCount}/{limit}";
                _opCardCountText.gameObject.SetActive(true);
            }
            else
            {
                _opCardCountText.gameObject.SetActive(false);
            }
        }
    }

    private void UpdateEnPanel(ClientPlayerState me)
    {
        if (_enPanel == null || _enPointPrefab == null) return;

        int count = me != null ? me.playCount : 0;
        if (count < 0) count = 0;

        while (_enPointObjects.Count > count)
        {
            int last = _enPointObjects.Count - 1;
            var go = _enPointObjects[last];
            _enPointObjects.RemoveAt(last);
            if (go != null)
            {
                bool isLastPoint = _enPointObjects.Count == 0;
                StartCoroutine(AnimateEnPointConsume(go, isLastPoint));
            }
        }

        int gainCount = count - _enPointObjects.Count;
        for (int i = 0; i < gainCount; i++)
        {
            var go = Instantiate(_enPointPrefab, _enPanel);
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            var cg = go.GetComponent<CanvasGroup>();
            if (cg == null) cg = go.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            rt.localRotation = Quaternion.Euler(0f, 0f, -20f);
            _enPointObjects.Add(go);
            StartCoroutine(AnimateEnPointGain(rt, cg, i * 0.15f));
        }

        if (count > 0)
            _enPanel.gameObject.SetActive(true);
    }

    private IEnumerator UpdateEnPanelRoutine(ClientPlayerState me)
    {
        if (_enPanel == null || _enPointPrefab == null) yield break;

        int count = me != null ? me.playCount : 0;
        if (count < 0) count = 0;

        var runningCoroutines = new System.Collections.Generic.List<Coroutine>();

        while (_enPointObjects.Count > count)
        {
            int last = _enPointObjects.Count - 1;
            var go = _enPointObjects[last];
            _enPointObjects.RemoveAt(last);
            if (go != null)
            {
                bool isLastPoint = _enPointObjects.Count == 0;
                runningCoroutines.Add(StartCoroutine(AnimateEnPointConsume(go, isLastPoint)));
            }
        }

        int gainCount = count - _enPointObjects.Count;
        for (int i = 0; i < gainCount; i++)
        {
            var go = Instantiate(_enPointPrefab, _enPanel);
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            var cg = go.GetComponent<CanvasGroup>();
            if (cg == null) cg = go.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            rt.localRotation = Quaternion.Euler(0f, 0f, -20f);
            _enPointObjects.Add(go);
            runningCoroutines.Add(StartCoroutine(AnimateEnPointGain(rt, cg, i * 0.15f)));
        }

        if (count > 0)
            _enPanel.gameObject.SetActive(true);

        foreach (var cr in runningCoroutines)
            yield return cr;
    }

    private IEnumerator AnimateEnPointGain(RectTransform rt, CanvasGroup cg, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        float duration = 0.5f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (rt == null || cg == null) yield break;
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = UIAnimationHelper.EaseOutCubic(t);
            cg.alpha = Mathf.Lerp(0f, 1f, easedT);
            float angle = Mathf.Lerp(-20f, 0f, easedT);
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }
        if (cg != null) cg.alpha = 1f;
        if (rt != null) rt.localRotation = Quaternion.identity;
    }

    private IEnumerator AnimateEnPointConsume(GameObject go, bool isLastPoint)
    {
        if (go == null) yield break;
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();

        float duration = 0.25f;
        float startAlpha = cg.alpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (go == null) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInQuad(Mathf.Clamp01(elapsed / duration));
            cg.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }
        Destroy(go);

        if (isLastPoint && _enPanel != null)
            _enPanel.gameObject.SetActive(false);
    }

    private void ClearEnPanel()
    {
        foreach (var go in _enPointObjects)
        {
            if (go != null) Destroy(go);
        }
        _enPointObjects.Clear();
        if (_enPanel != null) _enPanel.gameObject.SetActive(false);
    }

    private void UpdateFieldCardImage(int fieldCardId)
    {
        EnsureFieldCardImage();

        if (_fieldCardImage == null) return;

        if (fieldCardId == 0)
        {
            _fieldCardImage.gameObject.SetActive(false);
            return;
        }

        var sprite = GetCardSprite(fieldCardId);
        if (sprite != null)
        {
            _fieldCardImage.sprite = sprite;
            _fieldCardImage.preserveAspect = true;
            _fieldCardImage.color = Color.white;
            _fieldCardImage.gameObject.SetActive(true);
            var hover = _fieldCardImage.GetComponent<HoverableCard>();
            if (hover != null) hover.CardId = fieldCardId;
        }
        else
        {
            _fieldCardImage.gameObject.SetActive(false);
        }
    }

    private void EnsureFieldCardImage()
    {
        if (_fieldCardImage != null) return;

        Transform parent = _gamePanel != null ? _gamePanel.transform : transform;
        if (parent == null) return;

        var go = new GameObject("FieldCardImage", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, -18);
        rt.sizeDelta = new Vector2(180, 180);

        var image = go.GetComponent<Image>();
        image.raycastTarget = false;
        go.SetActive(false);

        _fieldCardImage = image;
        EnsureCardPreview(go);
    }

    private void UpdateStanceImages()
    {
        var me = _currentState?.GetMe(_myPlayerId);
        var opponent = _currentState?.GetOpponent(_myPlayerId);

        EnsureStanceImage(ref _myStanceImage, "MyStanceImage",
            new Vector2(0.1f, 0.2f), new Vector2(0.3f, 0.3f),
            new Vector2(10, 0), new Vector2(120, 120));
        EnsureStanceImage(ref _opponentStanceImage, "OpponentStanceImage",
            new Vector2(0.7f, 0.2f), new Vector2(0.9f, 0.3f),
            new Vector2(-10, 0), new Vector2(120, 120));

        ApplyStanceImage(_myStanceImage, _myStanceText, _myStanceTurnsText, me?.stanceCardId ?? 0, me?.stanceTurnsRemaining ?? 0);
        ApplyStanceImage(_opponentStanceImage, _opponentStanceText, _opponentStanceTurnsText, opponent?.stanceCardId ?? 0, opponent?.stanceTurnsRemaining ?? 0);
    }

    private void EnsureStanceImage(ref Image image, string name,
        Vector2 aMin, Vector2 aMax, Vector2 anchoredPos, Vector2 size)
    {
        if (image != null) return;

        Transform parent = _gamePanel != null ? _gamePanel.transform : transform;
        if (parent == null) return;

        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.raycastTarget = false;
        go.SetActive(false);

        image = img;
        EnsureCardPreview(go);
    }

    private void ApplyStanceImage(Image image, TMP_Text labelText, TMP_Text turnsText, int stanceCardId, int stanceTurnsRemaining)
    {
        if (image == null) return;

        if (stanceCardId == 0)
        {
            image.gameObject.SetActive(false);
            if (labelText != null) labelText.text = "";
            if (turnsText != null) turnsText.text = "";
            return;
        }

        var card = CardLibrary.GetCardById(stanceCardId);
        if (card == null) { image.gameObject.SetActive(false); if (labelText != null) labelText.text = ""; if (turnsText != null) turnsText.text = ""; return; }

        if (labelText != null) labelText.text = card.cardName;
        if (turnsText != null) turnsText.text = stanceTurnsRemaining > 0 ? $"剩余{stanceTurnsRemaining}回合" : "";

        var sprite = GetCardSprite(stanceCardId);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.preserveAspect = true;
            image.color = Color.white;
            image.gameObject.SetActive(true);
            var hover = image.GetComponent<HoverableCard>();
            if (hover != null) hover.CardId = stanceCardId;
        }
        else
        {
            image.gameObject.SetActive(false);
        }
    }

    private Coroutine PlayStanceTriggerEffect(Image stanceImage)
    {
        if (stanceImage == null || !stanceImage.gameObject.activeSelf) return null;

        if (_stanceTriggerSound != null)
            AudioManager.PlaySFX(_stanceTriggerSound);

        return StartCoroutine(PlayStanceTriggerAnimCoroutine(stanceImage));
    }

    private IEnumerator PlayStanceTriggerAnimCoroutine(Image stanceImage)
    {
        var rt = stanceImage.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector2 origPos = rt.anchoredPosition;
        Vector2 origSize = rt.sizeDelta;

        float bounceUp = 38f;
        float growRatio = 0.094f;
        float riseEnd = 0.2f;
        float holdEnd = 0.5f;
        float returnEnd = 0.8f;

        float elapsed = 0f;
        while (elapsed < returnEnd)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / returnEnd);

            float yOffset;
            float scaleFactor;
            if (t < riseEnd / returnEnd)
            {
                float lt = t / (riseEnd / returnEnd);
                float ease = Mathf.Sin(lt * Mathf.PI * 0.5f);
                yOffset = ease * bounceUp;
                scaleFactor = ease * growRatio;
            }
            else if (t < holdEnd / returnEnd)
            {
                yOffset = bounceUp;
                scaleFactor = growRatio;
            }
            else
            {
                float lt = (t - holdEnd / returnEnd) / ((returnEnd - holdEnd) / returnEnd);
                float ease = Mathf.Cos(lt * Mathf.PI * 0.5f);
                yOffset = ease * bounceUp;
                scaleFactor = ease * growRatio;
            }

            rt.anchoredPosition = new Vector2(origPos.x, origPos.y + yOffset);
            rt.sizeDelta = origSize * (1f + scaleFactor);

            yield return null;
        }

        rt.anchoredPosition = origPos;
        rt.sizeDelta = origSize;
    }

    private Coroutine _errorTipCoroutine;
    private Coroutine _centerAnnounceCoroutine;
    private bool _isSituationDraw;
    private int _requiredSelectionCount = 5;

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

        if (_opponentDisplayArea == null)
        {
            ShowCardInOpponentDisplay(cardId);
            return;
        }

        Canvas rootCanvasForAnim = _rootCanvas?.rootCanvas ?? _opponentHandContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvasForAnim != null ? rootCanvasForAnim.transform : _opponentHandContainer.parent;
        Camera cam = rootCanvasForAnim != null ? rootCanvasForAnim.worldCamera : null;
        RectTransform rootRT = canvasTr as RectTransform;

        if (_opponentHandContainer != null && _centerCardPrefab != null
            && _opponentHandContainer.childCount > 0)
        {
            Transform lastChild = _opponentHandContainer.GetChild(_opponentHandContainer.childCount - 1);
            lastChild.gameObject.SetActive(false);

            Vector2 fromLocal = Vector2.zero;
            Vector2 toLocal = Vector2.zero;
            if (cam != null && rootRT != null)
            {
                Vector2 fromScreen = RectTransformUtility.WorldToScreenPoint(cam, lastChild.position);
                Vector2 toScreen = RectTransformUtility.WorldToScreenPoint(cam, _opponentDisplayArea.position);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRT, fromScreen, cam, out fromLocal);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRT, toScreen, cam, out toLocal);
            }

            GameObject flyingCard = Instantiate(_centerCardPrefab, canvasTr);
            flyingCard.transform.localScale = Vector3.one * 1.35f;
            var backSprite = _opponentCardBackPrefab?.GetComponent<Image>()?.sprite;
            var flyingImage = flyingCard.GetComponent<Image>();
            if (flyingImage != null && backSprite != null)
            {
                flyingImage.sprite = backSprite;
                flyingImage.preserveAspect = true;
            }
            var cg = flyingCard.GetComponent<CanvasGroup>();
            if (cg == null) cg = flyingCard.AddComponent<CanvasGroup>();
            cg.alpha = 1f;

            StripAnimCardComponents(flyingCard);
            foreach (var txt in flyingCard.GetComponentsInChildren<TMP_Text>())
                txt.gameObject.SetActive(false);

            var flyingCardRT = flyingCard.GetComponent<RectTransform>();
            if (flyingCardRT != null)
            {
                flyingCardRT.anchoredPosition = fromLocal;
            }

            if (_flyOpponentCardCoroutine != null) StopCoroutine(_flyOpponentCardCoroutine);
            _flyOpponentCardCoroutine = StartCoroutine(FlyOpponentCardAndReveal(flyingCard, fromLocal, toLocal, lastChild.gameObject, cardId));
        }
        else
        {
            ShowCardInOpponentDisplay(cardId);
        }
    }

    private IEnumerator FlyOpponentCardAndReveal(GameObject flyingCard, Vector2 fromLocal, Vector2 toLocal,
        GameObject sourceBack, int cardId)
    {
        var flyingCardRT = flyingCard.GetComponent<RectTransform>();
        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            Vector2 newPos = Vector2.Lerp(fromLocal, toLocal, t);
            float arc = Mathf.Sin(t * Mathf.PI) * 162f;
            newPos.y += arc;
            if (flyingCardRT != null)
            {
                flyingCardRT.anchoredPosition = newPos;
            }
            yield return null;
        }

        if (flyingCardRT != null)
        {
            flyingCardRT.anchoredPosition = toLocal;
        }
        else
        {
            flyingCard.transform.localPosition = toLocal;
        }

        yield return new WaitForSeconds(0.15f);

        flyingCard.transform.SetParent(_opponentDisplayArea, true);
        flyingCard.transform.localScale = Vector3.one * 1.35f;
        StripInteractiveComponents(flyingCard);
        EnsureCardPreview(flyingCard, cardId);
        EnsureDisplayCardOnTop(flyingCard, _opponentDisplayArea);
        Sprite frontSprite = GetCardSprite(cardId);
        _flipCoroutine = StartCoroutine(FlipCardReveal(flyingCard, frontSprite));

        if (sourceBack != null)
            Destroy(sourceBack);

        ArrangeOpponentHand();
    }

    private IEnumerator FlipCardReveal(GameObject card, Sprite frontSprite)
    {
        if (card == null) yield break;
        RectTransform rt = card.GetComponent<RectTransform>();
        if (rt == null) yield break;
        Image img = card.GetComponent<Image>();
        if (img == null) yield break;
        img.sprite = frontSprite;

        float halfDuration = 0.125f;
        Vector3 startScale = rt.localScale;
        float originalX = Mathf.Abs(startScale.x);

        float elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / halfDuration;
            float sx = Mathf.Lerp(originalX, 0f, t);
            rt.localScale = new Vector3(sx, startScale.y, startScale.z);
            yield return null;
        }
        rt.localScale = new Vector3(0f, startScale.y, startScale.z);

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / halfDuration;
            float sx = Mathf.Lerp(0f, originalX, t);
            rt.localScale = new Vector3(sx, startScale.y, startScale.z);
            yield return null;
        }
        rt.localScale = startScale;
        _flipCoroutine = null;
    }

    private void ShowCardInCenter(int cardId)
    {
        if (_centerCardArea == null || _centerCardPrefab == null) return;

        if (_centerCardCache == null)
        {
            _centerCardCache = Instantiate(_centerCardPrefab, _centerCardArea);
            _centerCardCache.transform.localScale = Vector3.one * 1.35f;
            StripInteractiveComponents(_centerCardCache);
        }
        else
        {
            _centerCardCache.transform.SetParent(_centerCardArea, false);
            _centerCardCache.SetActive(true);
        }

        ApplyCardSprite(_centerCardCache, cardId);
        EnsureCenterCardOnTop(_centerCardCache);

        var cg = _centerCardCache.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = _centerCardCache.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        if (_centerFadeCoroutine != null)
            StopCoroutine(_centerFadeCoroutine);
        _centerFadeCoroutine = StartCoroutine(UIAnimationHelper.FadePageIn(_centerCardCache, 0.15f));
    }

    private void ShowCardInMyDisplay(int cardId)
    {
        ShowCardInDisplayArea(cardId, _myDisplayArea, ref _myDisplayCache);
    }

    private void ShowCardInOpponentDisplay(int cardId)
    {
        ShowCardInDisplayArea(cardId, _opponentDisplayArea, ref _opponentDisplayCache);
    }

    private void ShowCardInDisplayArea(int cardId, Transform displayArea, ref GameObject cache)
    {
        if (displayArea == null || _centerCardPrefab == null) return;

        if (cache == null)
        {
            cache = Instantiate(_centerCardPrefab, displayArea);
            cache.transform.localScale = Vector3.one * 1.35f;
            StripInteractiveComponents(cache);
            EnsureCardPreview(cache);
        }
        else
        {
            cache.transform.SetParent(displayArea, false);
            cache.SetActive(true);
        }

        ApplyCardSprite(cache, cardId);
        EnsureDisplayCardOnTop(cache, displayArea);

        var cg = cache.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = cache.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        if (_centerFadeCoroutine != null)
            StopCoroutine(_centerFadeCoroutine);
        _centerFadeCoroutine = StartCoroutine(UIAnimationHelper.FadePageIn(cache, 0.15f));
    }

    private GameObject SpawnProjectionDisplayCard(int cardId, bool isMyCard)
    {
        if (_centerCardPrefab == null) return null;

        Transform discardArea = null;
        if (isMyCard)
            discardArea = _discardPileArea;
        else if (_opponentDiscardCountText != null)
            discardArea = _opponentDiscardCountText.transform;
        else
            discardArea = _discardPileArea;

        var cardGo = Instantiate(_centerCardPrefab, _gamePanel != null ? _gamePanel.transform : null);
        var rt = cardGo.GetComponent<RectTransform>();
        if (rt != null && discardArea != null)
        {
            rt.position = discardArea.position;
            rt.localScale = Vector3.one * 0.55f;
        }
        else if (rt != null)
        {
            rt.localScale = Vector3.one * 0.55f;
        }

        ApplyCardSprite(cardGo, cardId);
        StripInteractiveComponents(cardGo);

        var cg = cardGo.GetComponent<CanvasGroup>();
        if (cg == null) cg = cardGo.AddComponent<CanvasGroup>();
        cg.alpha = 1f;

        return cardGo;
    }

    private IEnumerator AnimateProjectionCardToCenter(GameObject card, Transform targetArea = null)
    {
        if (targetArea == null) targetArea = _myDisplayArea;
        var rt = card.GetComponent<RectTransform>();
        if (rt == null || targetArea == null) yield break;

        Vector3 startWorldPos = rt.position;
        Vector3 targetWorldPos = targetArea.position;

        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            rt.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
            rt.localScale = Vector3.Lerp(Vector3.one * 0.55f, Vector3.one * 1.35f, t);
            yield return null;
        }

        rt.position = targetWorldPos;
        rt.localScale = Vector3.one * 1.35f;
        card.transform.SetParent(targetArea, true);
        EnsureDisplayCardOnTop(card, targetArea);
    }

    private IEnumerator AnimateCardToDisplayArea(RectTransform cardRt)
    {
        if (cardRt == null || _myDisplayArea == null) yield break;

        Vector3 startWorldPos = cardRt.position;
        Vector3 targetWorldPos = _myDisplayArea.position;
        Vector3 startScale = cardRt.localScale;
        Vector3 targetScale = Vector3.one * 1.35f;
        Quaternion startRot = cardRt.localRotation;

        CanvasGroup cg = cardRt.GetComponent<CanvasGroup>();
        if (cg == null) cg = cardRt.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        float duration = 0.35f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (cardRt == null) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            cardRt.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
            cardRt.localScale = Vector3.Lerp(startScale, targetScale, t);
            cardRt.localRotation = Quaternion.Slerp(startRot, Quaternion.identity, t);
            cg.alpha = Mathf.Lerp(0f, 1f, Mathf.Clamp01(elapsed / (duration * 0.5f)));
            yield return null;
        }

        if (cardRt == null) yield break;
        cardRt.SetParent(_myDisplayArea, true);
        cardRt.localScale = targetScale;
        cardRt.localRotation = Quaternion.identity;
        cg.alpha = 1f;
        EnsureDisplayCardOnTop(cardRt.gameObject, _myDisplayArea);
    }

    private void StripInteractiveComponents(GameObject go)
    {
        var hoverable = go.GetComponent<HoverableCard>();
        if (hoverable != null) hoverable.previewOnly = true;
        var floating = go.GetComponent<FloatingCard>();
        if (floating != null) Destroy(floating);
        var draggable = go.GetComponent<DraggableCard>();
        if (draggable != null) Destroy(draggable);
        var btn = go.GetComponent<Button>();
        if (btn != null) Destroy(btn);
        var shadow = go.transform.Find("Shadow");
        if (shadow != null) Destroy(shadow.gameObject);
    }

    private static void StripAnimCardComponents(GameObject go)
    {
        var floating = go.GetComponent<FloatingCard>();
        if (floating != null) Destroy(floating);
        var hover = go.GetComponent<HoverableCard>();
        if (hover != null) Destroy(hover);
        var draggable = go.GetComponent<DraggableCard>();
        if (draggable != null) Destroy(draggable);
        var btn = go.GetComponent<Button>();
        if (btn != null) Destroy(btn);
        var shadow = go.transform.Find("Shadow");
        if (shadow != null) Destroy(shadow.gameObject);
        var canvas = go.GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.overrideSorting = false;
            canvas.sortingOrder = 0;
        }
        var raycaster = go.GetComponent<GraphicRaycaster>();
        if (raycaster != null)
        {
            raycaster.enabled = false;
        }
    }

    private void EnsureCenterCardOnTop(GameObject go)
    {
        if (go == null || _centerCardArea == null) return;
        var cardCanvas = go.GetComponent<Canvas>();
        if (cardCanvas == null)
            cardCanvas = go.AddComponent<Canvas>();
        cardCanvas.overrideSorting = true;
        int count = _centerCardArea.childCount;
        cardCanvas.sortingOrder = _centerCardSortBase + count;
        UIHelper.EnsureRenderTextureRaycaster(cardCanvas);
    }

    private void EnsureDisplayCardOnTop(GameObject go, Transform displayArea)
    {
        if (go == null || displayArea == null) return;
        var cardCanvas = go.GetComponent<Canvas>();
        if (cardCanvas == null)
            cardCanvas = go.AddComponent<Canvas>();
        cardCanvas.overrideSorting = true;
        int count = displayArea.childCount;
        cardCanvas.sortingOrder = _centerCardSortBase + count;
        UIHelper.EnsureRenderTextureRaycaster(cardCanvas);
    }

    private void EnsurePanelCanvasTop(GameObject panel, int sortOrder)
    {
        if (panel == null) return;
        var panelCanvas = panel.GetComponent<Canvas>();
        if (panelCanvas == null)
            panelCanvas = panel.AddComponent<Canvas>();
        panelCanvas.overrideSorting = true;
        panelCanvas.sortingOrder = sortOrder;
        UIHelper.EnsureRenderTextureRaycaster(panelCanvas);
    }

    private static void RemovePanelCanvas(GameObject panel)
    {
        if (panel == null) return;
        var canvas = panel.GetComponent<Canvas>();
        if (canvas != null && canvas.overrideSorting)
            Destroy(canvas);
    }

    private static void EnsureCardPreview(GameObject go, int cardId = -1)
    {
        if (go == null) return;
        var hover = go.GetComponent<HoverableCard>();
        if (hover == null)
            hover = go.AddComponent<HoverableCard>();
        hover.previewOnly = true;
        hover.HoverPaused = false;
        if (cardId >= 0) hover.CardId = cardId;
    }

    private void RefreshChoicePanelChildSorting()
    {
        if (_choicePanel == null) return;
        var panelCanvas = _choicePanel.GetComponent<Canvas>();
        int baseSort = panelCanvas != null ? panelCanvas.sortingOrder : 200;
        BumpChildCanvasSorting(_choicePanel.transform, baseSort + 1);
    }

    private static void BumpChildCanvasSorting(Transform root, int sortOrder)
    {
        for (int i = 0; i < root.childCount; i++)
        {
            var child = root.GetChild(i);
            var canvas = child.GetComponent<Canvas>();
            if (canvas != null)
            {
                canvas.overrideSorting = true;
                canvas.sortingOrder = sortOrder;
            }
            BumpChildCanvasSorting(child, sortOrder);
        }
    }

    private void ClearCenterCard()
    {
        if (_flipCoroutine != null)
        {
            StopCoroutine(_flipCoroutine);
            _flipCoroutine = null;
        }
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

    private GameObject GrabCenterCard()
    {
        _centerCardCache = null;
        if (_centerCardArea == null || _centerCardArea.childCount == 0)
            return null;

        var child = _centerCardArea.GetChild(0);
        child.SetParent(_gamePanel.transform, true);
        return child.gameObject;
    }

    private System.Collections.Generic.List<GameObject> GrabAllCenterCards()
    {
        var result = new System.Collections.Generic.List<GameObject>();
        if (_centerCardArea == null) return result;

        _centerCardCache = null;
        int count = _centerCardArea.childCount;
        for (int i = 0; i < count; i++)
        {
            var child = _centerCardArea.GetChild(0);
            child.SetParent(_gamePanel.transform, true);
            result.Add(child.gameObject);
        }
        return result;
    }

    private void ClearAllDisplayCards()
    {
        if (_flipCoroutine != null)
        {
            StopCoroutine(_flipCoroutine);
            _flipCoroutine = null;
        }
        if (_centerFadeCoroutine != null)
        {
            StopCoroutine(_centerFadeCoroutine);
            _centerFadeCoroutine = null;
        }
        ClearDisplayArea(_myDisplayArea);
        ClearDisplayArea(_opponentDisplayArea);
        ClearDisplayArea(_centerCardArea);
        _myDisplayCache = null;
        _opponentDisplayCache = null;
        _centerCardCache = null;
    }

    private void ClearDisplayArea(Transform displayArea)
    {
        if (displayArea == null) return;
        for (int i = displayArea.childCount - 1; i >= 0; i--)
        {
            Destroy(displayArea.GetChild(i).gameObject);
        }
    }

    private System.Collections.Generic.List<GameObject> GrabAllDisplayCards()
    {
        var result = new System.Collections.Generic.List<GameObject>();
        _myDisplayCache = null;
        _opponentDisplayCache = null;
        _centerCardCache = null;

        GrabCardsFromArea(_myDisplayArea, result);
        GrabCardsFromArea(_opponentDisplayArea, result);
        GrabCardsFromArea(_centerCardArea, result);

        return result;
    }

    private List<GameObject> GrabDisplayCardsFromArea(Transform area)
    {
        var result = new List<GameObject>();
        if (area == null) return result;
        _myDisplayCache = null;
        _opponentDisplayCache = null;
        _centerCardCache = null;
        GrabCardsFromArea(area, result);
        return result;
    }

    private void GrabCardsFromArea(Transform displayArea, System.Collections.Generic.List<GameObject> result)
    {
        if (displayArea == null || _gamePanel == null) return;
        int count = displayArea.childCount;
        for (int i = 0; i < count; i++)
        {
            var child = displayArea.GetChild(0);
            child.SetParent(_gamePanel.transform, true);
            result.Add(child.gameObject);
        }
    }

    private IEnumerator AnimateAllCenterCards(System.Collections.Generic.List<GameObject> cards)
    {
        for (int i = cards.Count - 1; i >= 0; i--)
        {
            if (cards[i] != null)
                yield return StartCoroutine(AnimateResolveCard(cards[i]));
        }
    }

    private IEnumerator AnimateResolveCard(GameObject card)
    {
        var cg = card.GetComponent<CanvasGroup>();
        if (cg == null) cg = card.AddComponent<CanvasGroup>();
        cg.alpha = 1f;

        RectTransform rt = card.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector3 startScale = rt.localScale;
        if (startScale.x < 0.01f) startScale = Vector3.one;
        Vector3 targetScale = startScale * 2.2f;

        Vector2 targetPos;
        if (_resolveCardTarget != null)
        {
            Canvas cardCanvas = card.GetComponentInParent<Canvas>();
            if (cardCanvas != null)
            {
                Vector3 targetWorld = _resolveCardTarget.position;
                targetPos = rt.parent.InverseTransformPoint(targetWorld);
            }
            else
            {
                targetPos = _resolveCardTarget.anchoredPosition;
            }
        }
        else
        {
            Canvas canvas = card.GetComponentInParent<Canvas>();
            float canvasWidth = canvas != null ? ((RectTransform)canvas.transform).rect.width : 1920f;
            targetPos = new Vector2(rt.anchoredPosition.x - canvasWidth * 0.15f, rt.anchoredPosition.y - 216f);
        }

        Vector2 startPos = rt.anchoredPosition;

        float scaleDuration = 0.25f;
        float elapsed = 0f;
        while (elapsed < scaleDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(elapsed / scaleDuration));
            rt.localScale = Vector3.Lerp(startScale, targetScale, t);
            rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }
        rt.localScale = targetScale;
        rt.anchoredPosition = targetPos;

        yield return new WaitForSeconds(0.8f);

        EnsureDissolveMaterial();
        var cardImage = card.GetComponent<Image>();
        Material dissolveMat = null;
        if (cardImage != null && _dissolveMaterialBase != null)
        {
            dissolveMat = new Material(_dissolveMaterialBase);
            dissolveMat.SetFloat("_BurnAmount", 0f);
            cardImage.material = dissolveMat;
        }
        cg.alpha = 1f;

        float dissolveDuration = _dissolveDuration;
        elapsed = 0f;
        while (elapsed < dissolveDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInCubic(Mathf.Clamp01(elapsed / dissolveDuration));
            if (dissolveMat != null)
                dissolveMat.SetFloat("_BurnAmount", t);
            yield return null;
        }

        if (dissolveMat != null)
            dissolveMat.SetFloat("_BurnAmount", 1f);

        Destroy(card);
    }

    private IEnumerator AnimateCardToStanceArea(GameObject card, Vector3 targetWorldPos, int cardId, Vector2 targetSize, Image revealTarget = null)
    {
        var rt = card.GetComponent<RectTransform>();
        if (rt == null) { Destroy(card); yield break; }

        var cg = card.GetComponent<CanvasGroup>();
        if (cg == null) cg = card.AddComponent<CanvasGroup>();
        cg.alpha = 1f;

        var sprite = GetCardSprite(cardId);
        var cardImage = card.GetComponent<Image>();
        if (sprite != null && cardImage != null)
            cardImage.sprite = sprite;

        Vector3 startPos = rt.position;
        Vector3 startScale = rt.localScale;
        if (startScale.x < 0.01f) startScale = Vector3.one * 1.35f;
        float targetScaleValue = Mathf.Min(targetSize.x, targetSize.y);
        if (targetScaleValue < 1f) targetScaleValue = 120f;
        Vector3 targetScale = Vector3.one * (targetScaleValue / 120f);

        float duration = 0.4f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            rt.position = Vector3.Lerp(startPos, targetWorldPos, t);
            rt.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        rt.position = targetWorldPos;
        rt.localScale = targetScale;

        AudioManager.PlayStanceCardSFX();

        if (revealTarget != null)
            revealTarget.gameObject.SetActive(true);

        cg.alpha = 0f;
        Destroy(card);
    }

    private IEnumerator AnimateSingleBounce(GameObject card)
    {
        var rt = card.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector3 baseScale = rt.localScale;
        if (baseScale.x < 0.01f) baseScale = Vector3.one * 1.35f;
        Vector2 basePos = rt.anchoredPosition;
        float bounceHeight = 60f;

        float upDuration = 0.15f;
        float elapsed = 0f;
        Vector3 peakScale = baseScale * 1.15f;
        Vector2 peakPos = basePos + new Vector2(0f, bounceHeight);

        while (elapsed < upDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / upDuration));
            rt.localScale = Vector3.Lerp(baseScale, peakScale, t);
            rt.anchoredPosition = Vector2.Lerp(basePos, peakPos, t);
            yield return null;
        }

        float downDuration = 0.12f;
        elapsed = 0f;
        while (elapsed < downDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInCubic(Mathf.Clamp01(elapsed / downDuration));
            rt.localScale = Vector3.Lerp(peakScale, baseScale, t);
            rt.anchoredPosition = Vector2.Lerp(peakPos, basePos, t);
            yield return null;
        }

        rt.localScale = baseScale;
        rt.anchoredPosition = basePos;
    }

    private void ShowResolvePanelForRepeat(ResolveDTO info)
    {
        if (_resolvePanel == null) return;

        var card = CardLibrary.GetCardById(info.cardId);
        if (_resolveCardNameText != null)
            _resolveCardNameText.text = card != null ? card.cardName : $"卡牌#{info.cardId}";

        if (_resolveDetailText != null)
            _resolveDetailText.text = "";

        _resolvePanel.SetActive(true);
        StartCoroutine(UIAnimationHelper.FadeInPanel(_resolvePanel));
    }

    private void UpdateResolvePanelForRepeat(ResolveDTO info, int currentBounce, int hitDamage)
    {
        if (_resolvePanel == null || !_resolvePanel.activeSelf) return;

        if (_resolveDetailText != null)
        {
            string detail = $"弹跳 {currentBounce}/{info.repeatCount} | 造成 {hitDamage} 点伤害";
            _resolveDetailText.text = detail;
        }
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
            cardGo.transform.localScale = Vector3.one * 1.0f;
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
                cardRt.anchoredPosition = new Vector2(i * 4, -i * 4);
                cardRt.sizeDelta = new Vector2(216, 288);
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

        EnterAnimationLock();
        AudioManager.PlaySFX(AudioManager.Instance?.DrawCardSound);

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : _handCardContainer.parent;

        GameObject tempCard = Instantiate(_handCardPrefab, canvasTr);
        tempCard.transform.localScale = Vector3.one * 1.0f;
        ApplyCardSprite(tempCard, cardId);
        StripAnimCardComponents(tempCard);

        var tempCardRT = tempCard.GetComponent<RectTransform>();
        Camera cam = rootCanvas != null ? rootCanvas.worldCamera : null;
        RectTransform rootRT = canvasTr as RectTransform;

        Vector2 fromLocal = Vector2.zero;
        Vector2 toLocal = Vector2.zero;
        if (cam != null && rootRT != null)
        {
            Vector2 fromScreen = RectTransformUtility.WorldToScreenPoint(cam, _drawPileArea.position);
            Vector2 toScreen = RectTransformUtility.WorldToScreenPoint(cam, _handCardContainer.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRT, fromScreen, cam, out fromLocal);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRT, toScreen, cam, out toLocal);
        }

        if (tempCardRT != null)
        {
            tempCardRT.anchoredPosition = fromLocal;
        }

        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            Vector2 newPos = Vector2.Lerp(fromLocal, toLocal, t);
            float arc = Mathf.Sin(t * Mathf.PI) * 162f;
            newPos.y += arc;
            if (tempCardRT != null)
            {
                tempCardRT.anchoredPosition = newPos;
            }
            float scale = Mathf.Lerp(1.0f, 1.5f, t);
            tempCard.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        Destroy(tempCard);
        AddCardToHand(cardId);
        Canvas.ForceUpdateCanvases();
        _handCardArranger?.ArrangeCards();

        ExitAnimationLock();
    }

    private IEnumerator AnimateOpponentDraw()
    {
        if (_drawPileArea == null || _opponentHandContainer == null || _opponentCardBackPrefab == null) yield break;

        AudioManager.PlaySFX(AudioManager.Instance?.DrawCardSound);

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _opponentHandContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : _opponentHandContainer.parent;

        GameObject tempCard = Instantiate(_opponentCardBackPrefab, canvasTr);
        tempCard.transform.localScale = Vector3.one * 1.0f;
        StripAnimCardComponents(tempCard);
        foreach (var txt in tempCard.GetComponentsInChildren<TMP_Text>())
            txt.gameObject.SetActive(false);

        var tempCardRT = tempCard.GetComponent<RectTransform>();
        Camera cam = rootCanvas != null ? rootCanvas.worldCamera : null;
        RectTransform rootRT = canvasTr as RectTransform;

        Vector2 fromLocal = Vector2.zero;
        Vector2 toLocal = Vector2.zero;
        if (cam != null && rootRT != null)
        {
            Vector2 fromScreen = RectTransformUtility.WorldToScreenPoint(cam, _drawPileArea.position);
            Vector2 toScreen = RectTransformUtility.WorldToScreenPoint(cam, _opponentHandContainer.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRT, fromScreen, cam, out fromLocal);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRT, toScreen, cam, out toLocal);
        }

        if (tempCardRT != null)
        {
            tempCardRT.anchoredPosition = fromLocal;
        }

        float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            Vector2 newPos = Vector2.Lerp(fromLocal, toLocal, t);
            float arc = Mathf.Sin(t * Mathf.PI) * 162f;
            newPos.y += arc;
            if (tempCardRT != null)
            {
                tempCardRT.anchoredPosition = newPos;
            }
            float scale = Mathf.Lerp(1.0f, 1.5f, t);
            tempCard.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        Destroy(tempCard);

        var newBack = Instantiate(_opponentCardBackPrefab, _opponentHandContainer);
        newBack.transform.localScale = Vector3.one * 1.5f;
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
        RefreshTurnIndicator();
        _client?.ConfirmPlay();
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);
        if (_drawPanel != null) _drawPanel.SetActive(false);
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
            _lastResolveAttackerIsMe = true;
            UpdateDropAllowed();
            RefreshTurnIndicator();

            if (card != null)
            {
                _handCardIds.Remove(cardId);
                RectTransform cardRt = card.GetComponent<RectTransform>();
                StripInteractiveComponents(card.gameObject);
                AudioManager.PlaySFX(AudioManager.Instance?.PlayCardSound);
                StartCoroutine(AnimateCardToDisplayArea(cardRt));
                Canvas.ForceUpdateCanvases();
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
                        if (_centerCardPrefab != null && _myDisplayArea != null)
                        {
                            GameObject respondGo = Instantiate(_centerCardPrefab, _myDisplayArea);
                            respondGo.transform.localScale = Vector3.one * 1.35f;
                            StripInteractiveComponents(respondGo);
                            EnsureCardPreview(respondGo);
                            ApplyCardSprite(respondGo, cardId);
                            respondGo.transform.SetAsLastSibling();
                            EnsureDisplayCardOnTop(respondGo, _myDisplayArea);
                            var cg = respondGo.GetComponent<CanvasGroup>();
                            if (cg == null) cg = respondGo.AddComponent<CanvasGroup>();
                            cg.alpha = 0f;
                            StartCoroutine(UIAnimationHelper.FadePageIn(respondGo, 0.15f));
                        }
                    }
                    _client?.PlayRespond(handIndex);
                    _playRequestPending = true;
                    UpdateDropAllowed();
                    RefreshTurnIndicator();
                }
            }
        }
    }

    private void ApplyGameStyles()
    {
        StyleGamePanel(_drawPanel);
        StyleGamePanel(_resolvePanel);
        StyleGamePanel(_endPanel);

        EnsureBuffTooltip();
    }

    private void EnsureBuffTooltip()
    {
        bool hasText = _myBuffsText != null || _opponentBuffsText != null;
        bool hasPanel = _myBuffPanel != null || _opponentBuffPanel != null;
        if (!hasText && !hasPanel) return;

        TMP_FontAsset lxgwFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LXGWWENKAI-REGULAR SDF");
        if (lxgwFont != null)
        {
            if (_myBuffsText != null) _myBuffsText.font = lxgwFont;
            if (_opponentBuffsText != null) _opponentBuffsText.font = lxgwFont;
            if (_myCardCountText != null) _myCardCountText.font = lxgwFont;
            if (_opCardCountText != null) _opCardCountText.font = lxgwFont;
        }
        else
        {
            Debug.LogWarning("[GameController] LXGWWENKAI-REGULAR SDF 字体未找到，路径: Fonts & Materials/LXGWWENKAI-REGULAR SDF");
        }

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        if (rootCanvas == null)
        {
            return;
        }
        Transform root = rootCanvas.transform;

        GameObject tooltipPanel = new GameObject("BuffTooltip");
        tooltipPanel.transform.SetParent(root, false);
        tooltipPanel.layer = 5;

        RectTransform panelRect = tooltipPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(260, 0);

        Image bgImage = tooltipPanel.AddComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.15f, 0.92f);

        ContentSizeFitter fitter = tooltipPanel.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        VerticalLayoutGroup layout = tooltipPanel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 8, 8);
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        GameObject textGo = new GameObject("TooltipText");
        textGo.transform.SetParent(tooltipPanel.transform, false);
        textGo.layer = 5;

        RectTransform textRect = textGo.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TMP_Text tooltipText = textGo.AddComponent<TextMeshProUGUI>();
        tooltipText.fontSize = 22;
        tooltipText.color = Color.white;
        tooltipText.enableWordWrapping = true;
        tooltipText.overflowMode = TextOverflowModes.Overflow;
        tooltipText.richText = false;
        if (lxgwFont != null) tooltipText.font = lxgwFont;
        UIStyleConfig.ApplyTextStyle(tooltipText);

        LayoutElement textLE = textGo.AddComponent<LayoutElement>();
        textLE.flexibleWidth = 1;

        tooltipPanel.SetActive(false);

        if (_myBuffsText != null)
            SetupBuffTooltipOnText(_myBuffsText, tooltipPanel, tooltipText, panelRect);
        if (_opponentBuffsText != null)
            SetupBuffTooltipOnText(_opponentBuffsText, tooltipPanel, tooltipText, panelRect);

        if (_myBuffPanel != null)
            _myBuffPanel.InitTooltip(tooltipPanel, tooltipText, panelRect);
        if (_opponentBuffPanel != null)
            _opponentBuffPanel.InitTooltip(tooltipPanel, tooltipText, panelRect);
    }

    private void UpdateStatusIcons(ClientPlayerState me, ClientPlayerState opponent)
    {
        if (_myStatusDisplay != null && me != null)
        {
            int myPoison = 0, myShield = 0;
            if (me.buffs != null)
            {
                foreach (var b in me.buffs)
                {
                    if (b.poisonStacks > 0) myPoison += b.poisonStacks;
                    if (b.shieldStacks > 0) myShield += b.shieldStacks;
                }
            }
            _myStatusDisplay.UpdatePoison(myPoison);
            _myStatusDisplay.UpdateShield(myShield);
        }

        if (_opponentStatusDisplay != null && opponent != null)
        {
            int opPoison = 0, opShield = 0;
            if (opponent.buffs != null)
            {
                foreach (var b in opponent.buffs)
                {
                    if (b.poisonStacks > 0) opPoison += b.poisonStacks;
                    if (b.shieldStacks > 0) opShield += b.shieldStacks;
                }
            }
            _opponentStatusDisplay.UpdatePoison(opPoison);
            _opponentStatusDisplay.UpdateShield(opShield);
        }
    }

    private void SetupBuffTooltipOnText(TMP_Text buffText, GameObject tooltipPanel, TMP_Text tooltipText, RectTransform tooltipRect)
    {
        GameObject go = buffText.gameObject;
        var existing = go.GetComponent<BuffTooltip>();
        if (existing != null)
        {
            existing.Init(tooltipPanel, tooltipText, tooltipRect);
            return;
        }

        var tip = go.AddComponent<BuffTooltip>();
        tip.Init(tooltipPanel, tooltipText, tooltipRect);
    }

    private void InitializeBuffPopup()
    {
        if (_buffPopupPanel != null)
            _buffPopupPanel.SetActive(false);

        if (_buffPopupCloseButton != null)
            _buffPopupCloseButton.onClick.AddListener(CloseBuffPopup);

        if (_myBuffPanel != null)
            _myBuffPanel.OnViewMoreClicked += ShowBuffPopup;

        if (_opponentBuffPanel != null)
            _opponentBuffPanel.OnViewMoreClicked += ShowBuffPopup;
    }


    private void ShowBuffPopup(List<PlayerBuff> buffs)
    {
        if (_buffPopupPanel == null || _buffPopupContainer == null) return;

        ClearBuffPopupContent();

        foreach (var buff in buffs)
        {
            CreateBuffPopupEntry(buff);
        }

        _buffPopupPanel.SetActive(true);
    }

    private void CloseBuffPopup()
    {
        if (_buffPopupPanel != null)
            _buffPopupPanel.SetActive(false);
    }

    private void ClearBuffPopupContent()
    {
        if (_buffPopupContainer == null) return;

        for (int i = _buffPopupContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_buffPopupContainer.GetChild(i).gameObject);
        }
    }

    private void CreateBuffPopupEntry(PlayerBuff buff)
    {
        if (_buffPopupPrefab == null || _buffPopupContainer == null) return;

        var go = Instantiate(_buffPopupPrefab, _buffPopupContainer);
        go.SetActive(true);

        string buffName = buff.buffName ?? "";
        string desc = "";
        if (BuffDefs.Descriptions.TryGetValue(buffName, out string d))
            desc = d;

        string displayName;
        if (buff.chargeStacks > 0)
            displayName = $"{buffName}{buff.chargeStacks}";
        else if (buff.energyStacks > 0)
            displayName = $"{buffName}{buff.energyStacks}";
        else
            displayName = buffName;

        var texts = go.GetComponentsInChildren<TMP_Text>(true);
        if (texts.Length >= 2)
        {
            texts[0].text = displayName;
            texts[1].text = desc;
        }
        else if (texts.Length == 1)
        {
            texts[0].text = string.IsNullOrEmpty(desc) ? displayName : $"{displayName}：{desc}";
        }
    }

    private void StyleGamePanel(GameObject panel)
    {
        if (panel == null) return;

        UIHelper.GetOrAddCanvasGroup(panel);
    }

    private void HandleResponseInfo(int pendingCardId, int respondCardId)
    {
        HideWaitingOpponentText();
        _canRespond = false;
        _respondableHandIndices = null;
        if (_confirmButton != null) _confirmButton.gameObject.SetActive(false);

        if (respondCardId > 0)
        {
            var rc = CardLibrary.GetCardById(respondCardId);
            string rcName = rc != null ? rc.cardName : $"卡牌#{respondCardId}";
            AddHistoryEntry("respond", "对手", $"响应打出 {rcName}");
            AudioManager.PlayRandomSFX(_respondSounds);
            PlayOpponentCardAnimation(respondCardId);
        }

        StartCoroutine(SendResponseAckAfterDelay(0.85f));
    }

    private IEnumerator SendResponseAckAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        _client?.SendResponseAck();
    }

    private void HandleNoResponse()
    {
        HideWaitingOpponentText();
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
        _isResolving = false;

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

        if (_playDiscardAnimCoroutine != null) StopCoroutine(_playDiscardAnimCoroutine);
        _playDiscardAnimCoroutine = StartCoroutine(PlayDiscardAnimationAndSend(_discardSelectedIndices, count));
    }

    private IEnumerator PlayDiscardAnimationAndSend(List<int> indices, int originalCount)
    {
        EnterAnimationLock();

        indices.Sort();

        for (int i = indices.Count - 1; i >= 0; i--)
        {
            int idx = indices[i];
            if (idx < 0 || idx >= _handCardContainer.childCount) continue;
            var child = _handCardContainer.GetChild(idx);
            var img = child.GetComponent<Image>();
            if (img != null) img.color = Color.white;

            yield return StartCoroutine(AnimateCardToDiscardPile(child.gameObject));
        }

        _handCardArranger?.ArrangeCards();
        ReindexHandCards();

        int[] arr = indices.ToArray();
        _client?.SendDiscardSelect(arr);
        _discardSelectedIndices.Clear();

        ExitAnimationLock();
    }

    private IEnumerator AnimateCardToDiscardPile(GameObject cardGo)
    {
        Transform targetArea = _discardPileArea != null ? _discardPileArea : _drawPileArea;
        if (targetArea == null) { Destroy(cardGo); yield break; }

        RectTransform rt = cardGo.GetComponent<RectTransform>();
        if (rt == null) { Destroy(cardGo); yield break; }

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : _handCardContainer.parent;
        rt.SetParent(canvasTr, true);

        Vector3 fromPos = rt.position;
        Vector3 toPos = targetArea.position;

        float duration = 0.25f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            rt.position = Vector3.Lerp(fromPos, toPos, t);
            yield return null;
        }

        Destroy(cardGo);
    }

    private IEnumerator AnimateAutoDiscardAll(int totalCount)
    {
        if (_handCardContainer == null || _handCardContainer.childCount == 0) yield break;

        EnterAnimationLock();

        var handCards = new List<GameObject>();
        for (int i = 0; i < _handCardContainer.childCount; i++)
        {
            handCards.Add(_handCardContainer.GetChild(i).gameObject);
        }

        for (int i = handCards.Count - 1; i >= 0; i--)
        {
            if (handCards[i] != null)
            {
                yield return StartCoroutine(AnimateAutoDiscardCard(handCards[i]));
                if (i > 0) yield return new WaitForSeconds(0.1f);
            }
        }

        ExitAnimationLock();
    }

    private IEnumerator AnimateOpponentAutoDiscardAll(int totalCount)
    {
        if (_opponentHandContainer == null || _opponentHandContainer.childCount == 0) yield break;

        Transform oppTarget = _opponentDiscardCountText != null ? _opponentDiscardCountText.transform : _discardPileArea;
        EnterAnimationLock();

        var cardBacks = new List<GameObject>();
        for (int i = 0; i < _opponentHandContainer.childCount; i++)
        {
            cardBacks.Add(_opponentHandContainer.GetChild(i).gameObject);
        }

        for (int i = cardBacks.Count - 1; i >= 0; i--)
        {
            if (cardBacks[i] != null)
            {
                yield return StartCoroutine(AnimateAutoDiscardCard(cardBacks[i], oppTarget));
                if (i > 0) yield return new WaitForSeconds(0.1f);
            }
        }

        ExitAnimationLock();
    }

    private IEnumerator AnimateAutoDiscardN(int discardCount)
    {
        if (_handCardContainer == null || _handCardContainer.childCount == 0) yield break;
        if (discardCount <= 0) yield break;

        int childCount = _handCardContainer.childCount;
        int startIdx = Mathf.Max(0, childCount - discardCount);

        EnterAnimationLock();

        var cards = new List<GameObject>();
        for (int i = startIdx; i < childCount; i++)
            cards.Add(_handCardContainer.GetChild(i).gameObject);

        for (int i = cards.Count - 1; i >= 0; i--)
        {
            if (cards[i] != null)
            {
                yield return StartCoroutine(AnimateAutoDiscardCard(cards[i]));
                if (i > 0) yield return new WaitForSeconds(0.1f);
            }
        }

        ExitAnimationLock();
    }

    private IEnumerator AnimateOpponentAutoDiscardN(int discardCount)
    {
        if (_opponentHandContainer == null || _opponentHandContainer.childCount == 0) yield break;
        if (discardCount <= 0) yield break;

        int childCount = _opponentHandContainer.childCount;
        int startIdx = Mathf.Max(0, childCount - discardCount);

        Transform oppTarget = _opponentDiscardCountText != null ? _opponentDiscardCountText.transform : _discardPileArea;
        EnterAnimationLock();

        var cards = new List<GameObject>();
        for (int i = startIdx; i < childCount; i++)
            cards.Add(_opponentHandContainer.GetChild(i).gameObject);

        for (int i = cards.Count - 1; i >= 0; i--)
        {
            if (cards[i] != null)
            {
                yield return StartCoroutine(AnimateAutoDiscardCard(cards[i], oppTarget));
                if (i > 0) yield return new WaitForSeconds(0.1f);
            }
        }

        ExitAnimationLock();
    }

    private IEnumerator AnimateOpponentDiscardBatch(int discardCount)
    {
        if (_opponentHandContainer == null || _opponentHandContainer.childCount == 0)
        {
            RefreshOpponentHand();
            _opponentDiscardAnimCoroutine = null;
            yield break;
        }

        EnterAnimationLock();

        for (int i = 0; i < discardCount; i++)
        {
            if (_opponentHandContainer.childCount == 0) break;

            var cardGo = _opponentHandContainer.GetChild(_opponentHandContainer.childCount - 1).gameObject;
            yield return StartCoroutine(AnimateOpponentDiscard(cardGo));

            if (i < discardCount - 1)
                yield return new WaitForSeconds(0.1f);
        }

        RefreshOpponentHand();
        ExitAnimationLock();
        _opponentDiscardAnimCoroutine = null;
    }

    private IEnumerator AnimateOpponentDiscard(GameObject cardGo)
    {
        if (cardGo == null) yield break;

        Transform targetArea = _opponentDiscardCountText != null ? _opponentDiscardCountText.transform : (_discardPileArea != null ? _discardPileArea : _drawPileArea);
        if (targetArea == null) { Destroy(cardGo); yield break; }

        RectTransform rt = cardGo.GetComponent<RectTransform>();
        if (rt == null) { Destroy(cardGo); yield break; }

        var floating = cardGo.GetComponent<FloatingCard>();
        if (floating != null) floating.Paused = true;
        var hoverable = cardGo.GetComponent<HoverableCard>();
        if (hoverable != null) hoverable.HoverPaused = true;

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _opponentHandContainer?.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : (_opponentHandContainer != null ? _opponentHandContainer.parent : cardGo.transform.parent);
        rt.SetParent(canvasTr, true);

        Vector3 fromPos = rt.position;
        Vector3 toPos = targetArea.position;

        float moveDuration = 0.3f;
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / moveDuration));
            rt.position = Vector3.Lerp(fromPos, toPos, t);
            yield return null;
        }

        var cg = cardGo.GetComponent<CanvasGroup>();
        if (cg == null) cg = cardGo.AddComponent<CanvasGroup>();
        float fadeDuration = 0.15f;
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            cg.alpha = 1f - t;
            yield return null;
        }

        Destroy(cardGo);
    }

    private IEnumerator AnimateAutoDiscardCard(GameObject cardGo, Transform overrideTarget = null)
    {
        Transform targetArea = overrideTarget != null ? overrideTarget : (_discardPileArea != null ? _discardPileArea : _drawPileArea);
        if (targetArea == null) { Destroy(cardGo); yield break; }

        RectTransform rt = cardGo.GetComponent<RectTransform>();
        if (rt == null) { Destroy(cardGo); yield break; }

        Canvas rootCanvas = _rootCanvas?.rootCanvas ?? _handCardContainer?.GetComponentInParent<Canvas>()?.rootCanvas;
        Transform canvasTr = rootCanvas != null ? rootCanvas.transform : (_handCardContainer != null ? _handCardContainer.parent : cardGo.transform.parent);
        rt.SetParent(canvasTr, true);

        Vector3 fromPos = rt.position;
        Vector3 toPos = targetArea.position;

        float moveDuration = 0.25f;
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / moveDuration));
            rt.position = Vector3.Lerp(fromPos, toPos, t);
            yield return null;
        }

        var cg = cardGo.GetComponent<CanvasGroup>();
        if (cg == null) cg = cardGo.AddComponent<CanvasGroup>();
        float fadeDuration = 0.2f;
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            cg.alpha = 1f - t;
            yield return null;
        }

        Destroy(cardGo);
    }

    private IEnumerator PlayStanceDiscardAnimation(int cardId, int playerId)
    {
        if (_centerCardPrefab == null || _gamePanel == null) yield break;

        bool isSelf = playerId == _myPlayerId;
        Vector3 startPos;
        if (isSelf)
        {
            startPos = _handCardContainer != null
                ? _handCardContainer.position
                : (_discardPileArea != null ? _discardPileArea.position : Vector3.zero);
        }
        else
        {
            startPos = _opponentHandContainer != null
                ? _opponentHandContainer.position
                : (_opponentDiscardCountText != null ? _opponentDiscardCountText.transform.position : Vector3.zero);
        }

        Transform targetArea = isSelf
            ? (_discardPileArea != null ? _discardPileArea : null)
            : (_opponentDiscardCountText != null ? _opponentDiscardCountText.transform : _discardPileArea);
        if (targetArea == null) yield break;

        var cardGo = Instantiate(_centerCardPrefab, _gamePanel.transform);
        ApplyCardSprite(cardGo, cardId);
        StripInteractiveComponents(cardGo);

        var rt = cardGo.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.position = startPos;
        }

        Vector3 targetPos = targetArea.position;
        float duration = 0.4f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            if (rt != null)
            {
                rt.position = Vector3.Lerp(startPos, targetPos, t);
            }
            yield return null;
        }

        var cg = cardGo.GetComponent<CanvasGroup>();
        if (cg == null) cg = cardGo.AddComponent<CanvasGroup>();
        float fadeDuration = 0.2f;
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            cg.alpha = 1f - t;
            yield return null;
        }

        Destroy(cardGo);
    }

    private void ShowProjectionSelectMode()
    {
        ClearProjectionSelectCards();
        _projectionSelectActive = true;

        var me = _currentState.GetMe(_myPlayerId);
        if (me == null || me.discardPileCardIds == null) return;

        if (_choicePanel == null || _handCardPrefab == null) return;

        if (_cardSelectionPanelPrefab == null) return;

        if (_resolvePanel != null && !_resolvePanel.activeSelf)
            _resolvePanel.SetActive(true);

        if (_resolveCardNameText != null)
            _resolveCardNameText.text = "投影魔术 — 从弃牌堆选择";
        if (_resolveDetailText != null)
            _resolveDetailText.text = "点击选择复制";

        CleanupRevealScrollView();
        if (_choiceOptionsContainer != null)
        {
            foreach (Transform child in _choiceOptionsContainer)
                Destroy(child.gameObject);
        }

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;

        var panelGo = Instantiate(_cardSelectionPanelPrefab, rootCanvas != null ? (Transform)rootCanvas.transform : _choicePanel.transform);
        EnsurePanelCanvasTop(panelGo, 350);
        _activeCardSelectPanel = panelGo.GetComponent<CardSelectionPanel>();

        var contentRt = _activeCardSelectPanel.ContentRect;

        for (int i = 0; i < me.discardPileCardIds.Count; i++)
        {
            int cid = me.discardPileCardIds[i];
            var gc = CardLibrary.GetCardById(cid);
            if (gc != null && gc.cardType == CardType.Special) continue;
            if (gc != null && gc.HasEffect("projection_magic")) continue;
            if (cid == 139 || cid == 143) continue;
            if (gc != null && gc.level - 1 > _currentState.currentSituation) continue;

            var cardGo = _activeCardSelectPanel.AddCard(_handCardPrefab);
            EnsureCardPreview(cardGo, cid);
            _projectionSelectCards.Add(cardGo);

            var rt = cardGo.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(180, 252);
                rt.localScale = Vector3.one;
            }

            var layoutElement = cardGo.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = cardGo.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;
            layoutElement.flexibleWidth = 0;
            layoutElement.flexibleHeight = 0;

            var img = cardGo.GetComponent<Image>();
            if (img != null)
            {
                var sprite = GetCardSprite(cid);
                if (sprite != null) img.sprite = sprite;
                img.color = Color.white;
            }

            int capturedIndex = i;
            var btn = cardGo.GetComponent<Button>();
            if (btn == null) btn = cardGo.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnProjectionCardClicked(capturedIndex));

            var nameText = cardGo.GetComponentInChildren<TMP_Text>();
            if (nameText != null && gc != null) nameText.text = gc.cardName;
        }
    }

    private void OnProjectionCardClicked(int discardIndex)
    {
        if (!_projectionSelectActive) return;
        _projectionSelectActive = false;
        _isResolving = false;
        _playRequestPending = true;
        _lastResolveAttackerIsMe = true;
        RefreshTurnIndicator();

        if (_choicePanel != null)
            _choicePanel.SetActive(false);
        if (_resolvePanel != null)
            _resolvePanel.SetActive(false);

        _client?.SendProjectionSelect(discardIndex);
        CleanupRevealScrollView();
        ClearProjectionSelectCards();
    }

    private void ClearProjectionSelectCards()
    {
        foreach (var go in _projectionSelectCards)
            if (go != null) Destroy(go);
        _projectionSelectCards.Clear();
        if (_activeCardSelectPanel != null)
            _activeCardSelectPanel.ResetTrackedCards();
    }

    private bool _divinationSelectActive;
    private List<GameObject> _divinationSelectCards = new List<GameObject>();
    private List<int> _divinationCardIds;
    private HashSet<int> _divinationBottomIndices = new HashSet<int>();

    private bool _deckSelectActive;
    private List<GameObject> _deckSelectCardObjects = new List<GameObject>();
    private List<int> _deckSelectCardIds;
    private int _deckSelectSelectedIndex = -1;

    private void ShowDivinationSelectMode(List<int> cardIds, int x)
    {
        ClearDivinationSelectCards();
        _divinationSelectActive = true;
        _divinationCardIds = cardIds;
        _divinationBottomIndices.Clear();

        if (_choicePanel == null || _handCardPrefab == null) return;
        if (_cardSelectionPanelPrefab == null) return;

        if (_resolvePanel != null && !_resolvePanel.activeSelf)
            _resolvePanel.SetActive(true);

        if (_resolveCardNameText != null)
            _resolveCardNameText.text = "占卜";
        if (_resolveDetailText != null)
            _resolveDetailText.text = $"查看牌堆顶的 {x} 张牌，点击选择要置底的牌。";

        CleanupRevealScrollView();
        if (_choiceOptionsContainer != null)
        {
            foreach (Transform child in _choiceOptionsContainer)
                Destroy(child.gameObject);
        }

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;

        var panelGo = Instantiate(_cardSelectionPanelPrefab, rootCanvas != null ? (Transform)rootCanvas.transform : _choicePanel.transform);
        EnsurePanelCanvasTop(panelGo, 350);
        _activeCardSelectPanel = panelGo.GetComponent<CardSelectionPanel>();

        for (int i = 0; i < cardIds.Count; i++)
        {
            int cid = cardIds[i];
            var gc = CardLibrary.GetCardById(cid);

            int capturedIndex = i;
            var cardGo = _activeCardSelectPanel.AddCard(_handCardPrefab);
            EnsureCardPreview(cardGo, cid);
            _divinationSelectCards.Add(cardGo);

            var rt = cardGo.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(180, 252);
                rt.localScale = Vector3.one;
            }

            var layoutElement = cardGo.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = cardGo.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;
            layoutElement.flexibleWidth = 0;
            layoutElement.flexibleHeight = 0;

            var img = cardGo.GetComponent<Image>();
            if (img != null)
            {
                var sprite = GetCardSprite(cid);
                if (sprite != null) img.sprite = sprite;
            }

            var btn = cardGo.GetComponent<Button>();
            if (btn == null) btn = cardGo.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnDivinationCardClicked(capturedIndex));

            var nameText = cardGo.GetComponentInChildren<TMP_Text>();
            if (nameText != null && gc != null) nameText.text = gc.cardName;
        }

        _activeCardSelectPanel.SetInstruction("选中的牌放到牌堆底部，未选中的牌留在顶部。");
        _activeCardSelectPanel.SetupConfirm("全部留在顶部", OnDivinationConfirm);
    }

    private void OnDivinationCardClicked(int index)
    {
        if (!_divinationSelectActive) return;
        if (index < 0 || index >= _divinationSelectCards.Count) return;

        if (_divinationBottomIndices.Contains(index))
            _divinationBottomIndices.Remove(index);
        else
            _divinationBottomIndices.Add(index);

        int count = _divinationBottomIndices.Count;
        _activeCardSelectPanel.SetConfirmText(count == 0 ? "全部留在顶部" : $"置底 {count} 张");

        for (int i = 0; i < _divinationSelectCards.Count; i++)
        {
            var cardGo = _divinationSelectCards[i];
            if (cardGo == null) continue;
            var img = cardGo.GetComponent<Image>();
            if (img != null)
                img.color = _divinationBottomIndices.Contains(i)
                    ? new Color(0.6f, 1f, 0.6f, 1f) : Color.white;
        }
    }

    private void OnDivinationConfirm()
    {
        if (!_divinationSelectActive) return;
        _divinationSelectActive = false;
        _isResolving = false;

        if (_choicePanel != null)
            _choicePanel.SetActive(false);
        if (_resolvePanel != null)
            _resolvePanel.SetActive(false);

        CleanupRevealScrollView();

        var keptList = new List<int>(_divinationBottomIndices);
        keptList.Sort();
        _client?.SendDivinationSelect(keptList);
        ClearDivinationSelectCards();
    }

    private void ClearDivinationSelectCards()
    {
        foreach (var go in _divinationSelectCards)
            if (go != null) Destroy(go);
        _divinationSelectCards.Clear();
        _divinationBottomIndices.Clear();
        if (_activeCardSelectPanel != null)
            _activeCardSelectPanel.ResetTrackedCards();
    }

    private void ShowDeckSelectMode(List<int> cardIds)
    {
        ClearDeckSelectCards();
        _deckSelectActive = true;
        _deckSelectCardIds = cardIds;
        _deckSelectSelectedIndex = -1;

        if (_choicePanel == null || _handCardPrefab == null) return;
        if (_cardSelectionPanelPrefab == null) return;

        if (_resolvePanel != null && !_resolvePanel.activeSelf)
            _resolvePanel.SetActive(true);

        if (_resolveCardNameText != null)
            _resolveCardNameText.text = "选择一张牌加入手牌";
        if (_resolveDetailText != null)
            _resolveDetailText.text = "点击选择一张牌加入手牌，其余牌将放回牌库";

        CleanupRevealScrollView();
        if (_choiceOptionsContainer != null)
        {
            foreach (Transform child in _choiceOptionsContainer)
                Destroy(child.gameObject);
        }

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;

        var panelGo = Instantiate(_cardSelectionPanelPrefab, rootCanvas != null ? (Transform)rootCanvas.transform : _choicePanel.transform);
        EnsurePanelCanvasTop(panelGo, 350);
        _activeCardSelectPanel = panelGo.GetComponent<CardSelectionPanel>();

        for (int i = 0; i < cardIds.Count; i++)
        {
            int cid = cardIds[i];
            var gc = CardLibrary.GetCardById(cid);
            int capturedIndex = i;

            var cardGo = _activeCardSelectPanel.AddCard(_handCardPrefab);
            EnsureCardPreview(cardGo, cid);
            _deckSelectCardObjects.Add(cardGo);

            var rt = cardGo.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(180, 252);
                rt.localScale = Vector3.one;
            }

            var layoutElement = cardGo.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = cardGo.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;
            layoutElement.flexibleWidth = 0;
            layoutElement.flexibleHeight = 0;

            var img = cardGo.GetComponent<Image>();
            if (img != null)
            {
                var sprite = GetCardSprite(cid);
                if (sprite != null) img.sprite = sprite;
            }

            var btn = cardGo.GetComponent<Button>();
            if (btn == null) btn = cardGo.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnDeckSelectCardClicked(capturedIndex));

            var nameText = cardGo.GetComponentInChildren<TMP_Text>();
            if (nameText != null && gc != null) nameText.text = gc.cardName;
        }

        _activeCardSelectPanel.SetupConfirm("确定", OnDeckSelectConfirm, false);
    }

    private void OnDeckSelectCardClicked(int index)
    {
        if (!_deckSelectActive) return;
        if (index < 0 || index >= _deckSelectCardObjects.Count) return;

        for (int i = 0; i < _deckSelectCardObjects.Count; i++)
        {
            var cardGo = _deckSelectCardObjects[i];
            if (cardGo == null) continue;
            var img = cardGo.GetComponent<Image>();
            if (img != null)
                img.color = (i == index)
                    ? new Color(0.6f, 1f, 0.6f, 1f) : Color.white;
        }

        _deckSelectSelectedIndex = index;

        if (_activeCardSelectPanel != null)
            _activeCardSelectPanel.SetConfirmInteractable(true);
    }

    private void OnDeckSelectConfirm()
    {
        if (!_deckSelectActive) return;
        if (_deckSelectSelectedIndex < 0) return;
        _deckSelectActive = false;
        _isResolving = false;

        if (_choicePanel != null)
            _choicePanel.SetActive(false);
        if (_resolvePanel != null)
            _resolvePanel.SetActive(false);

        CleanupRevealScrollView();

        _client?.SendDeckSelect(_deckSelectSelectedIndex);
        ClearDeckSelectCards();
    }

    private void ClearDeckSelectCards()
    {
        foreach (var go in _deckSelectCardObjects)
            if (go != null) Destroy(go);
        _deckSelectCardObjects.Clear();
        _deckSelectCardIds = null;
        _deckSelectSelectedIndex = -1;
        if (_activeCardSelectPanel != null)
            _activeCardSelectPanel.ResetTrackedCards();
    }

    private bool _opponentHandSelectActive;
    private List<GameObject> _opponentHandSelectCards = new List<GameObject>();
    private int _opponentHandSelectChosen = -1;

    private void ShowOpponentHandSelectMode(List<int> cardIds)
    {
        ClearOpponentHandSelectCards();
        _opponentHandSelectActive = true;
        _opponentHandSelectChosen = -1;

        if (_choicePanel == null || _handCardPrefab == null) return;
        if (_cardSelectionPanelPrefab == null) return;

        CleanupRevealScrollView();
        if (_choiceOptionsContainer != null)
        {
            foreach (Transform child in _choiceOptionsContainer)
                Destroy(child.gameObject);
        }

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;

        var panelGo = Instantiate(_cardSelectionPanelPrefab, rootCanvas != null ? (Transform)rootCanvas.transform : _choicePanel.transform);
        EnsurePanelCanvasTop(panelGo, 350);
        _activeCardSelectPanel = panelGo.GetComponent<CardSelectionPanel>();

        var opp = _currentState?.GetOpponent(_myPlayerId);
        var revealedSet = new HashSet<int>();
        if (opp != null && opp.revealedCardIds != null)
        {
            foreach (int rid in opp.revealedCardIds)
                revealedSet.Add(rid);
        }

        bool useCardBack = _opponentCardBackPrefab != null;
        for (int i = 0; i < cardIds.Count; i++)
        {
            int cid = cardIds[i];
            int capturedIndex = i;
            bool isRevealed = revealedSet.Contains(cid);
            GameObject cardGo;
            if (isRevealed || !useCardBack)
            {
                cardGo = _activeCardSelectPanel.AddCard(_handCardPrefab);
                EnsureCardPreview(cardGo, cid);
                var faceImg = cardGo.GetComponent<Image>();
                if (faceImg != null)
                {
                    var sprite = GetCardSprite(cid);
                    if (sprite != null) faceImg.sprite = sprite;
                }
            }
            else
            {
                cardGo = _activeCardSelectPanel.AddCard(_opponentCardBackPrefab);
            }
            _opponentHandSelectCards.Add(cardGo);

            var rt = cardGo.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(180, 252);
                rt.localScale = Vector3.one;
            }

            var layoutElement = cardGo.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = cardGo.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;

            var btn = cardGo.GetComponent<Button>();
            if (btn == null) btn = cardGo.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnOpponentHandSelectCardClicked(capturedIndex));
        }
    }

    private void OnOpponentHandSelectCardClicked(int index)
    {
        if (!_opponentHandSelectActive) return;
        _opponentHandSelectChosen = index;
        OnOpponentHandSelectConfirm();
    }

    private void OnOpponentHandSelectConfirm()
    {
        if (!_opponentHandSelectActive) return;
        if (_opponentHandSelectChosen < 0) return;
        _opponentHandSelectActive = false;
        _isResolving = false;

        if (_choicePanel != null)
            _choicePanel.SetActive(false);
        if (_resolvePanel != null)
            _resolvePanel.SetActive(false);
        if (_confirmButton != null)
            _confirmButton.gameObject.SetActive(false);

        _client?.SendOpponentHandSelect(_opponentHandSelectChosen);
        CleanupRevealScrollView();
        ClearOpponentHandSelectCards();
    }

    private void ClearOpponentHandSelectCards()
    {
        foreach (var go in _opponentHandSelectCards)
            if (go != null) Destroy(go);
        _opponentHandSelectCards.Clear();
        _opponentHandSelectChosen = -1;
        if (_activeCardSelectPanel != null)
            _activeCardSelectPanel.ResetTrackedCards();
    }

    private void HandleEndTurnRequest()
        {
            if (_turnStartAnimating)
            {
                _pendingEndTurnRequest = true;
                return;
            }
            _playRequestPending = false;
            if (_endTurnButton != null)
            {
                _endTurnButton.interactable = true;
                var text = _endTurnButton.GetComponentInChildren<TMP_Text>();
                if (text != null)
                    text.color = Color.white;
            }
            DraggableCard.DropAllowed = false;
            RefreshHandCardDragStates();
        }

    private void HandlePlayCardRequest()
    {
        if (_turnStartAnimating)
        {
            _pendingPlayCardRequest = true;
            return;
        }
        _playRequestPending = false;
        _canRespond = false;
        _respondableHandIndices = null;
        UpdateDropAllowed();
        RefreshTurnIndicator();

        if (_currentState != null)
        {
            var me = _currentState.GetMe(_myPlayerId);
            if (me != null && _endTurnButton != null)
            {
                _endTurnButton.interactable = true;
                var text = _endTurnButton.GetComponentInChildren<TMP_Text>();
                if (text != null)
                    text.color = Color.white;
            }
        }
    }

    private void HandleSituationChange(int newSituation)
    {
        AudioManager.PlaySituationMusic(newSituation);

        if (_centerAnnounceText == null) return;

        if (_centerAnnounceCoroutine != null)
            StopCoroutine(_centerAnnounceCoroutine);

        string situationName = newSituation switch
        {
            (int)GameSituation.MidGame => "中盘",
            (int)GameSituation.LateGame => "终盘",
            _ => ""
        };

        if (string.IsNullOrEmpty(situationName)) return;

        _centerAnnounceCoroutine = StartCoroutine(UIAnimationHelper.ShowTempText(
            _centerAnnounceText, "进入「" + situationName + "」阶段", 3f));
    }

    private void HandleSituationDraw(SituationDrawInfo info)
    {
        if (info == null) return;
        _initialDrawCards = info.cards ?? new List<CardInfo>();
        _selectedIndices.Clear();
        _isSituationDraw = true;
        _requiredSelectionCount = info.requiredCount;
        _canRespond = false;
        _respondableHandIndices = null;
        DraggableCard.DropAllowed = false;
        RefreshHandCardDragStates();
        StartCoroutine(SituationDrawSequence(info));
    }

    private IEnumerator SituationDrawSequence(SituationDrawInfo info)
    {
        yield return ShowPhaseBanner();
        ShowDrawPanelForSituation(info);
    }

    private void ShowDrawPanelForSituation(SituationDrawInfo info)
    {
        string stageName = info.situation == (int)GameSituation.MidGame ? "中盘" : "终盘";
        string hintText = _requiredSelectionCount > 0
            ? $"进入{stageName}! 请选择{_requiredSelectionCount}张手牌"
            : $"进入{stageName}! 手牌已满，无需选牌";
        var cards = info.cards ?? new List<CardInfo>();
        ShowDrawPanelCore(cards, hintText);
    }

    private void HandleSituationSelectConfirm()
    {
        _isSituationDraw = false;
        if (_drawPanel != null) _drawPanel.SetActive(false);
    }

    private void OnCardPreviewShow(Sprite sprite, int cardId)
    {
        if (_cardPreviewImage == null)
        {
            Debug.LogWarning("[GameController] OnCardPreviewShow: _cardPreviewImage is null, preview suppressed");
            return;
        }
        if (_rootCanvas != null && _cardPreviewImage.transform.parent != _rootCanvas.transform)
        {
            _previewOriginalParent = _cardPreviewImage.transform.parent;
            _cardPreviewImage.transform.SetParent(_rootCanvas.transform, false);
        }
        _cardPreviewImage.transform.SetAsLastSibling();
        _cardPreviewImage.sprite = sprite;
        _cardPreviewImage.preserveAspect = true;
        _cardPreviewImage.color = Color.white;

        var rt = _cardPreviewImage.rectTransform;

        var previewCanvas = _cardPreviewImage.GetComponent<Canvas>();
        if (previewCanvas == null)
            previewCanvas = _cardPreviewImage.gameObject.AddComponent<Canvas>();
        previewCanvas.overrideSorting = true;
        previewCanvas.sortingOrder = 400;
        if (_cardPreviewImage.GetComponent<UnityEngine.UI.GraphicRaycaster>() != null)
            _cardPreviewImage.GetComponent<UnityEngine.UI.GraphicRaycaster>().enabled = false;

        UIHelper.EnsureRenderTextureRaycaster(previewCanvas);

        _cardPreviewImage.gameObject.SetActive(true);

        ClearKeywordInstances();
        if (cardId >= 0)
            SpawnKeywordPrefabs(cardId);
        if (_keywordContainer != null)
            _keywordContainer.gameObject.SetActive(_keywordInstances.Count > 0);
    }

    private void OnCardPreviewHide()
    {
        if (_cardPreviewImage == null) return;
        _cardPreviewImage.gameObject.SetActive(false);
        if (_previewOriginalParent != null)
        {
            _cardPreviewImage.transform.SetParent(_previewOriginalParent, false);
            _previewOriginalParent = null;
        }
        ClearKeywordInstances();
        if (_keywordContainer != null)
            _keywordContainer.gameObject.SetActive(false);
    }

    private void ClearKeywordInstances()
    {
        foreach (var go in _keywordInstances)
        {
            if (go != null) Destroy(go);
        }
        _keywordInstances.Clear();
    }

    private void SpawnKeywordPrefabs(int cardId)
    {
        var card = CardLibrary.GetCardById(cardId);
        if (card == null || _keywordContainer == null) return;

        var keywords = new List<(GameObject prefab, int order)>();

        if ((card.keyword & CardKeyword.Instant) != 0 && _instantPrefab != null)
            keywords.Add((_instantPrefab, 0));
        if ((card.keyword & CardKeyword.Cancel) != 0 && _cancelPrefab != null)
            keywords.Add((_cancelPrefab, 1));
        if ((card.keyword & CardKeyword.Enhance) != 0 && _enhancePrefab != null)
            keywords.Add((_enhancePrefab, 2));
        if ((card.keyword & CardKeyword.Response) != 0 && _responsePrefab != null)
            keywords.Add((_responsePrefab, 3));
        if ((card.keyword & CardKeyword.Field) != 0 && _fieldPrefab != null)
            keywords.Add((_fieldPrefab, 4));
        if ((card.keyword & CardKeyword.Stance) != 0 && _stancePrefab != null)
            keywords.Add((_stancePrefab, 5));
        if (CardLibrary.IsPoisonCard(card) && _poisonPrefab != null)
            keywords.Add((_poisonPrefab, 6));
        if (CardLibrary.IsShieldCard(card) && _shieldPrefab != null)
            keywords.Add((_shieldPrefab, 7));

        if (keywords.Count == 0) return;

        keywords.Sort((a, b) => a.order.CompareTo(b.order));

        foreach (var kw in keywords)
        {
            var go = Instantiate(kw.prefab, _keywordContainer);
            go.SetActive(true);
            _keywordInstances.Add(go);
        }
    }

    private TMP_FontAsset ResolveHistoryFont()
    {
        if (_historyFont != null) return _historyFont;

        TMP_FontAsset preferred = null;

        if (_resolveDetailText != null && _resolveDetailText.font != null)
            preferred = _resolveDetailText.font;
        else if (_turnIndicatorText != null && _turnIndicatorText.font != null)
            preferred = _turnIndicatorText.font;
        else if (_myScoreText != null && _myScoreText.font != null)
            preferred = _myScoreText.font;
        else if (_opponentScoreText != null && _opponentScoreText.font != null)
            preferred = _opponentScoreText.font;
        else if (_drawHintText != null && _drawHintText.font != null)
            preferred = _drawHintText.font;

        if (preferred != null && preferred != TMP_Settings.defaultFontAsset
            && preferred.name.ToLower().Contains("lxgwwenkai-regular"))
            return preferred;

        var lxgw = Resources.Load<TMP_FontAsset>("Fonts & Materials/LXGWWENKAI-REGULAR SDF");
        if (lxgw != null) return lxgw;
        lxgw = Resources.Load<TMP_FontAsset>("Fonts & Materials/LXGWWENKAI-REGULAR SDF");
        if (lxgw != null) return lxgw;

        if (preferred != null && preferred != TMP_Settings.defaultFontAsset)
            return preferred;

        var all = Resources.FindObjectsOfTypeAll(typeof(TMP_Text));
        foreach (var obj in all)
        {
            var tmp = obj as TMP_Text;
            if (tmp == null || tmp.font == null) continue;
            if (tmp.font != TMP_Settings.defaultFontAsset)
                return tmp.font;
        }
        foreach (var obj in all)
        {
            var tmp = obj as TMP_Text;
            if (tmp != null && tmp.font != null)
                return tmp.font;
        }

        var fallback = TMP_Settings.defaultFontAsset;
        if (fallback != null) return fallback;

        return null;
    }

    private void AddHistoryEntry(string type, string playerName, string description)
    {
        _historyEntries.Add(new GameHistoryEntry(_roundCounter, type, playerName, description));
        if (_historyContent != null && _historyPanel != null && _historyPanel.activeSelf)
            RefreshHistoryPanel();
    }

    private void ToggleHistoryPanel()
    {
        if (_historyPanel == null) return;
        bool show = !_historyPanel.activeSelf;
        _historyPanel.SetActive(show);
        if (show)
            RefreshHistoryPanel();
    }

    private void HideHistoryPanel()
    {
        if (_historyPanel != null)
            _historyPanel.SetActive(false);
    }

    private void ShowDiscardPanel(bool isOpponent)
    {
        if (_currentState == null) return;
        var prefab = _thCardPanelPrefab != null ? _thCardPanelPrefab : _cardSelectionPanelPrefab;
        if (prefab == null) return;
        if (_handCardPrefab == null) return;

        CloseDiscardPanel();

        var player = isOpponent
            ? _currentState.GetOpponent(_myPlayerId)
            : _currentState.GetMe(_myPlayerId);
        if (player == null) return;

        List<int> cardIds = player.discardPileCardIds;
        if (cardIds == null) cardIds = new List<int>();

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        if (rootCanvas == null) return;

        var panelGo = Instantiate(prefab, rootCanvas.transform);
        EnsurePanelCanvasTop(panelGo, 350);
        var panel = panelGo.GetComponent<CardSelectionPanel>();
        if (panel == null) { Destroy(panelGo); return; }

        _activeDiscardPanel = panel;
        _activeDiscardPanelGo = panelGo;
        _discardPanelOpen = true;

        panel.ClearCards();
        foreach (int cid in cardIds)
        {
            var go = panel.AddCard(_handCardPrefab);
            if (go == null) continue;

            var rt = go.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.sizeDelta = new Vector2(180, 252);
                rt.localScale = Vector3.one;
            }
            var layoutElement = go.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = go.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;
            layoutElement.flexibleWidth = 0;
            layoutElement.flexibleHeight = 0;

            var img = go.GetComponent<Image>();
            if (img != null)
            {
                var sprite = GetCardSprite(cid);
                if (sprite != null)
                {
                    img.sprite = sprite;
                    img.preserveAspect = true;
                    img.color = Color.white;
                }
            }

            var drag = go.GetComponent<DraggableCard>();
            if (drag != null) drag.enabled = false;
            var hover = go.GetComponent<HoverableCard>();
            if (hover != null) hover.previewOnly = true;
            var btn = go.GetComponent<Button>();
            if (btn != null)
            {
                btn.transition = Selectable.Transition.None;
                btn.interactable = false;
            }
        }

        panel.SetupConfirm("关闭", CloseDiscardPanel);

        var bgImage = panelGo.GetComponent<Image>();
        if (bgImage != null)
        {
            var closeBtn = panelGo.AddComponent<Button>();
            closeBtn.targetGraphic = bgImage;
            closeBtn.transition = Selectable.Transition.None;
            closeBtn.onClick.AddListener(CloseDiscardPanel);
        }
    }

    private void CloseDiscardPanel()
    {
        _discardPanelOpen = false;
        if (_activeDiscardPanelGo != null)
            Destroy(_activeDiscardPanelGo);
        _activeDiscardPanel = null;
        _activeDiscardPanelGo = null;
    }

    private void ShowExitConfirm()
    {
        Debug.Log("[GameController] ShowExitConfirm called");

        if (_exitConfirmPanel != null)
        {
            _exitConfirmPanel.SetActive(true);
            if (_exitConfirmYesButton != null)
            {
                _exitConfirmYesButton.onClick.RemoveAllListeners();
                _exitConfirmYesButton.onClick.AddListener(() => { _exitConfirmPanel.SetActive(false); ConfirmExit(); });
            }
            if (_exitConfirmNoButton != null)
            {
                _exitConfirmNoButton.onClick.RemoveAllListeners();
                _exitConfirmNoButton.onClick.AddListener(() => _exitConfirmPanel.SetActive(false));
            }
            return;
        }

        if (_exitConfirmOpen) return;

        GameObject prefab = _exitConfirmPrefab;
        if (prefab == null)
        {
            Debug.Log("[GameController] _exitConfirmPrefab is null, cannot show exit confirm");
            return;
        }

        Canvas rootCanvas = _rootCanvas?.rootCanvas;
        if (rootCanvas == null && _handCardContainer != null)
            rootCanvas = _handCardContainer.GetComponentInParent<Canvas>()?.rootCanvas;
        if (rootCanvas == null)
        {
            Debug.Log($"[GameController] ShowExitConfirm: rootCanvas is null (_rootCanvas={_rootCanvas != null}, handCardContainer={_handCardContainer != null})");
            return;
        }

        _exitConfirmOpen = true;
        var go = Instantiate(prefab, rootCanvas.transform);
        var goRt = go.GetComponent<RectTransform>();
        Debug.Log($"[GameController] ExitConfirm instantiated: parent='{go.transform.parent?.name}', siblingIndex={go.transform.GetSiblingIndex()}, pos={goRt?.anchoredPosition}, size={goRt?.sizeDelta}, canvasSortOrder={rootCanvas.sortingOrder}, activeSelf={go.activeSelf}");

        var bgBtn = go.GetComponent<Button>();
        if (bgBtn != null) bgBtn.onClick.AddListener(CloseExitConfirm);

        var dialog = go.transform.Find("Dialog");
        if (dialog != null)
        {
            var prompt = dialog.Find("Text (TMP)")?.GetComponent<TMP_Text>();
            if (prompt != null)
            {
                prompt.enableAutoSizing = true;
                prompt.fontSizeMin = 20;
                prompt.fontSizeMax = 36;
                prompt.text = _currentState != null && _currentState.GetMe(_myPlayerId) == null
                    ? "退出观战？" : "退出对局将判负，确定退出？";
            }
            var confirmBtn = dialog.Find("ConfirmButton")?.GetComponent<Button>();
            if (confirmBtn != null) confirmBtn.onClick.AddListener(() => { CloseExitConfirm(); ConfirmExit(); });

            var cancelBtn = dialog.Find("CancelButton")?.GetComponent<Button>();
            if (cancelBtn != null) cancelBtn.onClick.AddListener(CloseExitConfirm);
        }

        _exitConfirmGo = go;
    }

    private void CloseExitConfirm()
    {
        _exitConfirmOpen = false;
        if (_exitConfirmGo != null) Destroy(_exitConfirmGo);
        _exitConfirmGo = null;
    }

    private void ConfirmExit()
    {
        ReturnToLobby();
    }

    private void ShowReconnect(bool waiting)
    {
        if (_myConnectionText != null)
        {
            _myConnectionText.text = "正在重连…";
            _myConnectionText.gameObject.SetActive(waiting);
        }
        UpdateDropAllowed();
    }

    private void HandlePlayerLeft(int playerId, string playerName)
    {
        if (_currentState?.GetOpponent(_myPlayerId)?.playerId != playerId) return;
        if (_opConnectionText != null)
        {
            _opConnectionText.text = "对手掉线，等待重连";
            _opConnectionText.gameObject.SetActive(true);
        }
        if (_endPanel != null && _endPanel.activeSelf && _endPlayAgainButton != null)
            _endPlayAgainButton.gameObject.SetActive(false);
        AddHistoryEntry("info", playerName, "连接中断，保留座位 60 秒");
    }

    private void HandlePlayerJoinedInGame(int playerId, string playerName)
    {
        if (_currentState?.GetOpponent(_myPlayerId)?.playerId != playerId) return;
        if (_opConnectionText != null) _opConnectionText.gameObject.SetActive(false);
        if (_endPanel != null && _endPanel.activeSelf && _endPlayAgainButton != null)
            _endPlayAgainButton.gameObject.SetActive(true);
        AddHistoryEntry("info", playerName, "已重新连接");
    }

    private void RefreshHistoryPanel()
    {
        if (_historyContent == null) return;
        foreach (Transform child in _historyContent)
            Destroy(child.gameObject);

        EnsureHistoryContentLayout();

        TMP_FontAsset historyFont = ResolveHistoryFont();

        var contentRt = _historyContent as RectTransform;

        foreach (var entry in _historyEntries)
        {
            var entryGo = new GameObject("Entry", typeof(RectTransform));
            entryGo.transform.SetParent(_historyContent, false);

            var rt = entryGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, 43f);

            var txt = entryGo.AddComponent<TextMeshProUGUI>();
            if (txt == null) continue;
            if (historyFont != null)
            {
                txt.font = historyFont;
                txt.fontSharedMaterial = historyFont.material;
            }
            txt.fontSize = 25;
            txt.alignment = TextAlignmentOptions.Left;
            txt.fontStyle = FontStyles.Normal;
            txt.raycastTarget = false;
            txt.enableWordWrapping = false;
            txt.overflowMode = TextOverflowModes.Overflow;
            txt.extraPadding = true;

            var txtRt = txt.rectTransform;
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.sizeDelta = Vector2.zero;

            Color color;
            switch (entry.type)
            {
                case "info": color = new Color(0.7f, 0.85f, 1f, 1f); break;
                case "turn": color = new Color(1f, 0.85f, 0.3f, 1f); break;
                case "play": color = new Color(0.6f, 1f, 0.6f, 1f); break;
                case "resolve": color = Color.white; break;
                case "respond": color = new Color(1f, 0.6f, 0.4f, 1f); break;
                case "end": color = new Color(1f, 0.5f, 0.5f, 1f); break;
                default: color = Color.white; break;
            }

            txt.text = $"[{entry.round}] {entry.description}";
            txt.color = color;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(contentRt);
        if (contentRt != null && _historyEntries.Count > 0)
        {
            float totalHeight = 14f + _historyEntries.Count * 43f + (_historyEntries.Count - 1) * 7f;
            contentRt.sizeDelta = new Vector2(contentRt.sizeDelta.x, totalHeight);
        }
    }

    private ScrollRect _historyScrollRect;
    private Scrollbar _historyScrollbar;

    private void EnsureHistoryContentLayout()
    {
        if (_historyContent == null || _historyPanel == null) return;

        var contentRt = _historyContent as RectTransform;
        if (contentRt != null)
        {
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0f, 180f);
        }

        var layout = _historyContent.GetComponent<VerticalLayoutGroup>();
        if (layout == null) layout = _historyContent.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.childControlHeight = true;
        layout.spacing = 7f;
        layout.padding = new RectOffset(14, 36, 7, 7);

        var fitter = _historyContent.GetComponent<ContentSizeFitter>();
        if (fitter != null) Destroy(fitter);

        if (_historyScrollRect != null) return;

        var panelRt = _historyPanel.GetComponent<RectTransform>();
        if (panelRt == null) panelRt = _historyPanel.AddComponent<RectTransform>();

        var panelImage = _historyPanel.GetComponent<Image>();
        if (panelImage == null)
        {
            panelImage = _historyPanel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.005f);
        }
        else
        {
            panelImage.raycastTarget = true;
        }

        var mask = _historyPanel.GetComponent<Mask>();
        if (mask == null) mask = _historyPanel.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        _historyScrollRect = _historyPanel.AddComponent<ScrollRect>();
        _historyScrollRect.content = contentRt;
        _historyScrollRect.viewport = panelRt;
        _historyScrollRect.horizontal = false;
        _historyScrollRect.vertical = true;
        _historyScrollRect.movementType = ScrollRect.MovementType.Clamped;
        _historyScrollRect.elasticity = 0.1f;
        _historyScrollRect.inertia = true;
        _historyScrollRect.decelerationRate = 0.135f;
        _historyScrollRect.scrollSensitivity = 20f;

        _historyScrollbar = CreateHistoryScrollbar(_historyPanel.transform);
        if (_historyScrollbar != null)
        {
            _historyScrollRect.verticalScrollbar = _historyScrollbar;
            _historyScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }
    }

    private Scrollbar CreateHistoryScrollbar(Transform panelTr)
    {
        var barGo = new GameObject("Scrollbar", typeof(RectTransform), typeof(Scrollbar), typeof(Image));
        barGo.transform.SetParent(panelTr, false);

        var barRt = barGo.GetComponent<RectTransform>();
        barRt.anchorMin = new Vector2(1f, 0f);
        barRt.anchorMax = new Vector2(1f, 1f);
        barRt.pivot = new Vector2(1f, 0.5f);
        barRt.sizeDelta = new Vector2(18f, 0f);
        barRt.anchoredPosition = Vector2.zero;

        var barImage = barGo.GetComponent<Image>();
        barImage.color = new Color(1f, 1f, 1f, 0.05f);
        barImage.raycastTarget = true;

        var slidingAreaGo = new GameObject("Sliding Area", typeof(RectTransform));
        slidingAreaGo.transform.SetParent(barGo.transform, false);
        var slidingRt = slidingAreaGo.GetComponent<RectTransform>();
        slidingRt.anchorMin = Vector2.zero;
        slidingRt.anchorMax = Vector2.one;
        slidingRt.sizeDelta = new Vector2(-7f, -14f);

        var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handleGo.transform.SetParent(slidingAreaGo.transform, false);
        var handleRt = handleGo.GetComponent<RectTransform>();
        handleRt.anchorMin = new Vector2(0.5f, 0f);
        handleRt.anchorMax = new Vector2(0.5f, 0f);
        handleRt.pivot = new Vector2(0.5f, 0f);
        handleRt.sizeDelta = new Vector2(14f, 72f);
        handleRt.anchoredPosition = Vector2.zero;

        var handleImage = handleGo.GetComponent<Image>();
        handleImage.color = new Color(0.35f, 0.45f, 0.6f, 0.7f);
        handleImage.raycastTarget = true;

        var scrollbar = barGo.GetComponent<Scrollbar>();
        scrollbar.handleRect = handleRt;
        scrollbar.targetGraphic = handleImage;
        scrollbar.direction = Scrollbar.Direction.TopToBottom;
        scrollbar.numberOfSteps = 0;
        scrollbar.size = 0.2f;

        return scrollbar;
    }

    private void StartTheWorldEffect()
    {
        _theWorldActive = true;
        AudioManager.MuteMusicImmediate();
        if (_theWorldOverlayCoroutine != null)
            StopCoroutine(_theWorldOverlayCoroutine);
        _theWorldOverlayCoroutine = StartCoroutine(TheWorldOverlayRoutine(true));
    }

    private void StartTheWorldRestore()
    {
        _theWorldActive = false;
        AudioManager.FadeMusicIn(_theWorldRestoreDuration);
        if (_theWorldOverlayCoroutine != null)
            StopCoroutine(_theWorldOverlayCoroutine);
        _theWorldOverlayCoroutine = StartCoroutine(TheWorldOverlayRoutine(false));
    }

    private void CleanupTheWorldEffect()
    {
        _theWorldActive = false;
        if (_theWorldOverlayCoroutine != null)
        {
            StopCoroutine(_theWorldOverlayCoroutine);
            _theWorldOverlayCoroutine = null;
        }
        if (_theWorldOverlayCanvas != null)
        {
            Destroy(_theWorldOverlayCanvas.gameObject);
            _theWorldOverlayCanvas = null;
            _theWorldOverlayGo = null;
            _theWorldOverlayMat = null;
        }
        if (AudioManager.Instance != null)
            AudioManager.FadeMusicIn(0.3f);
    }

    private void EnsureTheWorldOverlay()
    {
        if (_theWorldOverlayCanvas != null) return;

        var shader = _theWorldShader != null ? _theWorldShader : Shader.Find("UI/InvertCircle");
        if (shader == null)
        {
            Debug.LogWarning("[GameController] TheWorld shader not found. Assign UI/InvertCircle in Inspector or ensure it is included in build.");
            return;
        }

        _theWorldOverlayMat = new Material(shader);
        _theWorldOverlayMat.SetFloat("_Radius", 0f);
        _theWorldOverlayMat.SetFloat("_Intensity", 1f);

        var canvasGo = new GameObject("TheWorldCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;

        var raycaster = canvasGo.GetComponent<GraphicRaycaster>();
        raycaster.enabled = false;

        UIHelper.EnsureRenderTextureAdapter(canvas);

        _theWorldOverlayCanvas = canvas;

        _theWorldOverlayGo = new GameObject("OverlayImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        _theWorldOverlayGo.transform.SetParent(canvasGo.transform, false);

        var rt = _theWorldOverlayGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var image = _theWorldOverlayGo.GetComponent<Image>();
        image.material = _theWorldOverlayMat;
        image.raycastTarget = false;
        image.color = Color.white;

        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        image.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }

    private IEnumerator TheWorldOverlayRoutine(bool expanding)
    {
        EnsureTheWorldOverlay();
        if (_theWorldOverlayGo == null || _theWorldOverlayMat == null) yield break;

        var image = _theWorldOverlayGo.GetComponent<Image>();
        if (image == null) yield break;

        float startRadius = expanding ? 0f : 1.5f;
        float endRadius = expanding ? 1.5f : 0f;
        float duration = expanding ? _theWorldExpandDuration : _theWorldRestoreDuration;
        float elapsed = 0f;

        _theWorldOverlayMat.SetFloat("_Radius", startRadius);

        while (elapsed < duration)
        {
            if (_theWorldOverlayGo == null || image == null)
            {
                _theWorldOverlayCoroutine = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float eased = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(t));

            float radius = Mathf.Lerp(startRadius, endRadius, eased);
            _theWorldOverlayMat.SetFloat("_Radius", radius);

            yield return null;
        }

        if (_theWorldOverlayGo == null || image == null)
        {
            _theWorldOverlayCoroutine = null;
            yield break;
        }

        _theWorldOverlayMat.SetFloat("_Radius", endRadius);

        if (!expanding)
        {
            if (_theWorldOverlayCanvas != null)
            {
                Destroy(_theWorldOverlayCanvas.gameObject);
                _theWorldOverlayCanvas = null;
            }
            _theWorldOverlayGo = null;
            _theWorldOverlayMat = null;
        }

        _theWorldOverlayCoroutine = null;
    }

    private void EnsureDissolveMaterial()
    {
        if (_dissolveMaterialBase != null) return;

        var shader = _dissolveShader != null ? _dissolveShader : Shader.Find("UI/Dissolve");
        if (shader == null)
        {
            Debug.LogWarning("[GameController] Dissolve shader UI/Dissolve not found.");
            return;
        }

        _dissolveMaterialBase = new Material(shader);

        var noiseTex = _dissolveNoiseTex;
        if (noiseTex == null)
            noiseTex = GenerateDissolveNoise(256);
        _dissolveMaterialBase.SetTexture("_NoiseTex", noiseTex);

        if (_dissolveBurnRampTex != null)
            _dissolveMaterialBase.SetTexture("_BurnRampTex", _dissolveBurnRampTex);

        _dissolveMaterialBase.SetColor("_EdgeColor", _dissolveEdgeColor);
        _dissolveMaterialBase.SetFloat("_EdgeWidth", _dissolveEdgeWidth);
        _dissolveMaterialBase.SetFloat("_EdgeGlow", _dissolveEdgeGlow);
        _dissolveMaterialBase.SetFloat("_BurnAmount", 0f);
    }

    private Texture2D GenerateDissolveNoise(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float v = FractalPerlin(x, y, size);
                pixels[y * size + x] = new Color(v, v, v, 1f);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private float FractalPerlin(int x, int y, int size)
    {
        float v = 0f;
        float amp = 1f;
        float freq = 3f / size;
        float totalAmp = 0f;

        for (int octave = 0; octave < 4; octave++)
        {
            v += amp * (Mathf.PerlinNoise(x * freq, y * freq) - 0.5f);
            totalAmp += amp;
            amp *= 0.5f;
            freq *= 2f;
        }

        v = v / totalAmp + 0.5f;
        return Mathf.Clamp01(v);
    }

    private IEnumerator FlashScreenRed()
    {
        if (_gamePanel == null) yield break;
        var overlayGo = new GameObject("RedFlashOverlay", typeof(RectTransform), typeof(Image));
        var rt = overlayGo.GetComponent<RectTransform>();
        rt.SetParent(_gamePanel.transform, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var img = overlayGo.GetComponent<Image>();
        img.color = new Color(1f, 0f, 0f, 0f);
        img.raycastTarget = false;

        float elapsed = 0f;
        float duration = 0.2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float alpha = t < 0.5f ? Mathf.Lerp(0f, 0.3f, t * 2f) : Mathf.Lerp(0.3f, 0f, (t - 0.5f) * 2f);
            img.color = new Color(1f, 0f, 0f, alpha);
            yield return null;
        }
        Destroy(overlayGo);
    }

    private IEnumerator ShakeScreen(float duration, float intensity, Vector2 direction)
    {
        if (_gamePanel == null) yield break;
        RectTransform rt = _gamePanel.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector2 originalPos = rt.anchoredPosition;
        float elapsed = 0f;
        float decayRate = 4f / duration;
        float frequency = 22f;
        Vector2 shakeDir = direction.normalized;
        if (shakeDir.sqrMagnitude < 0.001f) shakeDir = Vector2.up;
        Vector2 perpDir = new Vector2(-shakeDir.y, shakeDir.x);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float exponentialDecay = Mathf.Exp(-decayRate * elapsed);
            float envelope = exponentialDecay * (1f - t * 0.3f);
            float mainOscillation = Mathf.Sin(elapsed * frequency) * intensity * envelope;
            float secondaryOscillation = Mathf.Sin(elapsed * frequency * 1.7f + 1.2f) * intensity * 0.25f * envelope;
            float offsetX = shakeDir.x * mainOscillation + perpDir.x * secondaryOscillation;
            float offsetY = shakeDir.y * mainOscillation + perpDir.y * secondaryOscillation;
            rt.anchoredPosition = originalPos + new Vector2(offsetX, offsetY);
            yield return null;
        }

        rt.anchoredPosition = originalPos;
    }

    private IEnumerator AnimateScoreChange(TMP_Text scoreText, int oldValue, int newValue, bool isMyScore)
    {
        if (scoreText == null || oldValue == newValue) yield break;

        var rt = scoreText.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector3 originalScale = isMyScore ? _myScoreOriginalScale : _opponentScoreOriginalScale;
        if (originalScale == Vector3.zero) originalScale = Vector3.one;
        rt.localScale = originalScale;
        Color originalColor = scoreText.color;

        float scaleDuration = 0.15f;
        float elapsed = 0f;
        while (elapsed < scaleDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutQuad(Mathf.Clamp01(elapsed / scaleDuration));
            rt.localScale = Vector3.Lerp(originalScale, originalScale * 1.5f, t);
            scoreText.color = Color.Lerp(originalColor, Color.yellow, t);
            yield return null;
        }

        float rollDuration = 0.4f;
        elapsed = 0f;
        int diff = newValue - oldValue;
        int lastValue = oldValue;
        while (elapsed < rollDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / rollDuration));
            int currentValue = oldValue + Mathf.RoundToInt(diff * t);
            if (currentValue != lastValue)
            {
                scoreText.text = currentValue.ToString();
                AudioManager.PlayScoreTick();
                lastValue = currentValue;
            }
            yield return null;
        }
        if (lastValue != newValue)
        {
            scoreText.text = newValue.ToString();
            AudioManager.PlayScoreTick();
        }

        float shrinkDuration = 0.2f;
        elapsed = 0f;
        while (elapsed < shrinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutQuad(Mathf.Clamp01(elapsed / shrinkDuration));
            rt.localScale = Vector3.Lerp(originalScale * 1.5f, originalScale, t);
            scoreText.color = Color.Lerp(Color.yellow, originalColor, t);
            yield return null;
        }
        rt.localScale = originalScale;
        scoreText.color = originalColor;
    }

    private static Sprite GetSoftCircleSprite()
    {
        if (_softCircleSprite != null) return _softCircleSprite;
        int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        float center = size * 0.5f;
        float radius = center - 1f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy) / radius;
                float alpha = 1f - Mathf.Pow(Mathf.Clamp01(dist), 1.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        _softCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return _softCircleSprite;
    }

    private IEnumerator AnimateDamageProjectile(int cardId, Image targetPortrait, Transform displayArea, System.Collections.Generic.List<GameObject> centerCards)
    {
        var card = CardLibrary.GetCardById(cardId);
        if (card == null) yield break;

        Sprite projSprite = card.cardType == CardType.Spell ? _spellProjectileSprite : _actionSkillProjectileSprite;
        if (projSprite == null) yield break;

        Transform parent = _centerCardArea != null ? _centerCardArea : (_gamePanel != null ? _gamePanel.transform : null);
        if (parent == null) yield break;

        Color projectileColor = card.cardType == CardType.Spell
            ? new Color(0.3f, 0.5f, 1f, 1f)
            : new Color(1f, 0.7f, 0.2f, 1f);

        Vector2 startPos = Vector2.zero;
        if (displayArea != null)
            startPos = parent.InverseTransformPoint(displayArea.position);

        Vector2 targetPos = startPos;
        if (targetPortrait != null)
        {
            var portraitRt = targetPortrait.GetComponent<RectTransform>();
            if (portraitRt != null)
                targetPos = parent.InverseTransformPoint(portraitRt.position);
        }

        Vector2 rawTargetPos = targetPos;
        Vector2 dir = targetPos - startPos;
        float baseAngle = 0f;
        if (dir.sqrMagnitude > 0.001f)
            baseAngle = -Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;

        Vector2 travelDir = dir.normalized;
        float tipOffset = 65f * 2.5f;
        targetPos -= travelDir * tipOffset;
        Vector2 travelPerp = new Vector2(-travelDir.y, travelDir.x);

        var allObjects = new List<GameObject>();

        var go = new GameObject("DamageProjectile", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        var rt = go.GetComponent<RectTransform>();
        var img = go.GetComponent<Image>();
        var cg = go.GetComponent<CanvasGroup>();
        img.sprite = projSprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        cg.alpha = 0f;
        rt.SetParent(parent, false);
        rt.anchoredPosition = startPos;
        rt.sizeDelta = new Vector2(130f, 130f);
        rt.localScale = new Vector3(0.1f, 0.1f, 1f);
        rt.localRotation = Quaternion.Euler(0f, 0f, baseAngle);
        allObjects.Add(go);

        int ghostCount = 5;
        var ghostRts = new List<RectTransform>();
        var ghostCgs = new List<CanvasGroup>();
        var ghostAges = new List<float>();
        for (int i = 0; i < ghostCount; i++)
        {
            var tgo = new GameObject("DamageProjectileTrail", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            var trt = tgo.GetComponent<RectTransform>();
            var timg = tgo.GetComponent<Image>();
            var tcg = tgo.GetComponent<CanvasGroup>();
            timg.sprite = projSprite;
            timg.preserveAspect = true;
            timg.raycastTarget = false;
            tcg.alpha = 0f;
            trt.SetParent(parent, false);
            trt.anchoredPosition = startPos;
            trt.sizeDelta = new Vector2(130f, 130f);
            trt.localScale = new Vector3(0.1f, 0.1f, 1f);
            trt.localRotation = Quaternion.Euler(0f, 0f, baseAngle);
            ghostRts.Add(trt);
            ghostCgs.Add(tcg);
            ghostAges.Add(0f);
            allObjects.Add(tgo);
        }

        int lineDotCount = 30;
        var lineDots = new List<RectTransform>();
        var lineDotImages = new List<Image>();
        var lineDotAges = new List<float>();
        for (int i = 0; i < lineDotCount; i++)
        {
            var dot = new GameObject("TrailLineDot", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            var drt = dot.GetComponent<RectTransform>();
            var dimg = dot.GetComponent<Image>();
            var dcg = dot.GetComponent<CanvasGroup>();
            dimg.color = projectileColor;
            dimg.sprite = GetSoftCircleSprite();
            dimg.raycastTarget = false;
            dcg.alpha = 0f;
            drt.SetParent(parent, false);
            drt.anchoredPosition = Vector2.zero;
            drt.sizeDelta = new Vector2(6f, 6f);
            lineDots.Add(drt);
            lineDotImages.Add(dimg);
            lineDotAges.Add(0f);
            allObjects.Add(dot);
        }

        var particles = new System.Collections.Generic.List<(RectTransform rt, CanvasGroup cg, Vector2 vel, float life, float maxLife)>();
        float particleSpawnTimer = 0f;
        float particleSpawnInterval = 0.02f;

        float duration = 0.25f;
        float scaleBurstEnd = 0.14f;
        float elapsed = 0f;
        Vector3 maxScale = new Vector3(2.5f, 2.5f, 1f);
        Vector3 minScale = new Vector3(0.1f, 0.1f, 1f);

        int historyCapacity = 60;
        var positionHistory = new Vector2[historyCapacity];
        var scaleHistory = new Vector3[historyCapacity];
        int historyWriteIndex = 0;
        int historyCount = 0;
        float recordInterval = 0.008f;
        float nextRecordTime = 0f;

        Vector2 previousPos = startPos;

        while (elapsed < duration)
        {
            if (go == null) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInCubic(Mathf.Clamp01(elapsed / duration));
            rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            float st = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(elapsed / scaleBurstEnd));
            rt.localScale = Vector3.LerpUnclamped(minScale, maxScale, st);

            float fadeDuration = 0.08f;
            cg.alpha = Mathf.Clamp01(elapsed / fadeDuration);

            Vector2 movedDir = rt.anchoredPosition - previousPos;
            if (movedDir.sqrMagnitude > 0.001f)
            {
                float moveAngle = -Mathf.Atan2(movedDir.x, movedDir.y) * Mathf.Rad2Deg;
                rt.localRotation = Quaternion.Euler(0f, 0f, moveAngle);
            }
            previousPos = rt.anchoredPosition;

            if (elapsed >= nextRecordTime)
            {
                positionHistory[historyWriteIndex] = rt.anchoredPosition;
                scaleHistory[historyWriteIndex] = rt.localScale;
                historyWriteIndex = (historyWriteIndex + 1) % historyCapacity;
                if (historyCount < historyCapacity) historyCount++;
                nextRecordTime += recordInterval;
            }

            for (int g = ghostCount - 1; g > 0; g--)
            {
                ghostRts[g].anchoredPosition = ghostRts[g - 1].anchoredPosition;
                ghostRts[g].localScale = ghostRts[g - 1].localScale;
                ghostRts[g].localRotation = ghostRts[g - 1].localRotation;
                ghostAges[g] = ghostAges[g - 1];
            }
            ghostRts[0].anchoredPosition = rt.anchoredPosition;
            ghostRts[0].localScale = rt.localScale;
            ghostRts[0].localRotation = rt.localRotation;
            ghostAges[0] = duration * 0.6f;

            for (int g = 0; g < ghostCount; g++)
            {
                if (ghostAges[g] > 0f)
                {
                    float ratio = Mathf.Clamp01(ghostAges[g] / (duration * 0.6f));
                    ghostCgs[g].alpha = 0.75f - g * 0.13f - ratio * 0.35f;
                }
                ghostAges[g] -= Time.deltaTime;
                if (ghostAges[g] < 0f) ghostAges[g] = 0f;
            }

            int activeLineCount = 0;
            float totalDist = 0f;
            for (int i = 0; i < historyCount - 1 && activeLineCount < lineDotCount; i++)
            {
                int idxA = (historyWriteIndex - 1 - i + historyCapacity) % historyCapacity;
                int idxB = (historyWriteIndex - 2 - i + historyCapacity) % historyCapacity;
                Vector2 seg = positionHistory[idxA] - positionHistory[idxB];
                float segLen = seg.magnitude;
                if (segLen < 0.5f) continue;

                int dotsInSeg = 1;
                for (int d = 0; d < dotsInSeg && activeLineCount < lineDotCount; d++)
                {
                    int dotIdx = lineDotCount - 1 - activeLineCount;
                    float frac = (float)d / dotsInSeg;
                    lineDots[dotIdx].anchoredPosition = Vector2.Lerp(positionHistory[idxB], positionHistory[idxA], frac);
                    lineDotAges[dotIdx] = totalDist + frac * segLen;
                    activeLineCount++;
                }
                totalDist += segLen;
                if (totalDist > 400f) break;
            }

            for (int i = 0; i < lineDotCount; i++)
            {
                if (lineDotAges[i] > 0f)
                {
                    float dotAlpha = Mathf.Clamp01(1f - lineDotAges[i] / 400f) * 0.70f;
                    lineDots[i].GetComponent<CanvasGroup>().alpha = dotAlpha;
                    float dotSize = 6f + dotAlpha * 14f;
                    lineDots[i].sizeDelta = new Vector2(dotSize, dotSize);
                    lineDotImages[i].color = Color.Lerp(projectileColor, Color.white, 1f - dotAlpha * 2.5f);
                    lineDotAges[i] = 0f;
                }
                else
                {
                    lineDots[i].GetComponent<CanvasGroup>().alpha = 0f;
                }
            }

            particleSpawnTimer += Time.deltaTime;
            if (particleSpawnTimer >= particleSpawnInterval)
            {
                particleSpawnTimer -= particleSpawnInterval;
                int spawnBurst = UnityEngine.Random.Range(2, 4);
                for (int s = 0; s < spawnBurst; s++)
                {
                    var pgo = new GameObject("ProjParticle", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
                    var prt = pgo.GetComponent<RectTransform>();
                    var pimg = pgo.GetComponent<Image>();
                    var pcg = pgo.GetComponent<CanvasGroup>();
                    pimg.color = projectileColor;
                    pimg.sprite = GetSoftCircleSprite();
                    pimg.raycastTarget = false;
                    pcg.alpha = 1f;
                    prt.SetParent(parent, false);
                    prt.anchoredPosition = rt.anchoredPosition + UnityEngine.Random.insideUnitCircle * 10f;
                    prt.sizeDelta = new Vector2(8f, 8f);
                    prt.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
                    float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float speed = UnityEngine.Random.Range(60f, 180f);
                    Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed
                        + travelPerp * UnityEngine.Random.Range(-60f, 60f);
                    float life = UnityEngine.Random.Range(0.2f, 0.45f);
                    particles.Add((prt, pcg, vel, life, life));
                    allObjects.Add(pgo);
                }
            }

            for (int p = particles.Count - 1; p >= 0; p--)
            {
                var pdata = particles[p];
                if (pdata.rt == null) { particles.RemoveAt(p); continue; }
                pdata.life -= Time.deltaTime;
                if (pdata.life <= 0f || pdata.maxLife <= 0f)
                {
                    Destroy(pdata.rt.gameObject);
                    particles.RemoveAt(p);
                    continue;
                }
                float pT = 1f - pdata.life / pdata.maxLife;
                pdata.rt.anchoredPosition += pdata.vel * Time.deltaTime;
                pdata.vel *= 0.94f;
                float pScale = Mathf.Lerp(0.2f, 3.5f, 1f - Mathf.Abs(pT - 0.15f) * 4f);
                if (pT > 0.25f) pScale = Mathf.Lerp(3.5f, 0.1f, (pT - 0.25f) / 0.75f);
                pdata.rt.sizeDelta = new Vector2(12f * pScale, 12f * pScale);
                pdata.cg.alpha = Mathf.Lerp(1f, 0f, Mathf.Pow(pT, 1.5f));
                pdata.rt.GetComponent<Image>().color = Color.Lerp(Color.white, projectileColor, Mathf.Pow(pT, 0.6f));
                particles[p] = pdata;
            }

            yield return null;
        }

        StartCoroutine(FadeOutProjectile(go, cg, ghostRts, ghostCgs, lineDots));

        foreach (var pdata in particles)
        {
            if (pdata.rt != null)
                StartCoroutine(FadeOutFlightParticle(pdata.rt, pdata.cg));
        }

        var burstParticles = new List<GameObject>();

        var shockwave = new GameObject("ShockwaveRing", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        var swRt = shockwave.GetComponent<RectTransform>();
        var swImg = shockwave.GetComponent<Image>();
        var swCg = shockwave.GetComponent<CanvasGroup>();
        swImg.color = Color.white;
        swImg.sprite = GetSoftCircleSprite();
        swImg.raycastTarget = false;
        swCg.alpha = 0.8f;
        swRt.SetParent(parent, false);
        swRt.anchoredPosition = rawTargetPos;
        swRt.sizeDelta = new Vector2(20f, 20f);
        burstParticles.Add(shockwave);
        StartCoroutine(AnimateShockwave(shockwave, swRt, swCg, projectileColor));

        int burstCount = 44;
        for (int i = 0; i < burstCount; i++)
        {
            var bp = new GameObject("BurstParticle", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            var brt = bp.GetComponent<RectTransform>();
            var bimg = bp.GetComponent<Image>();
            var bcg = bp.GetComponent<CanvasGroup>();
            bimg.raycastTarget = false;
            bimg.sprite = GetSoftCircleSprite();
            bcg.alpha = 1f;
            brt.SetParent(parent, false);
            brt.anchoredPosition = rawTargetPos;
            float bAngle = (float)i / burstCount * Mathf.PI * 2f + UnityEngine.Random.Range(-0.10f, 0.10f);
            float bSpeed = UnityEngine.Random.Range(400f, 800f);

            bool isInner = i < 8;
            if (isInner)
            {
                bimg.color = Color.white;
                brt.sizeDelta = new Vector2(12f, 12f);
                bSpeed *= 0.55f;
            }
            else
            {
                bimg.color = projectileColor;
                brt.sizeDelta = new Vector2(32f, 32f);
            }

            var bVel = new Vector2(Mathf.Cos(bAngle), Mathf.Sin(bAngle)) * bSpeed;
            burstParticles.Add(bp);
            StartCoroutine(AnimateBurstParticle(bp, brt, bimg, bcg, bVel, projectileColor, isInner));
        }

        for (int i = 0; i < 14; i++)
        {
            var spark = new GameObject("SparkFlash", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            var sr = spark.GetComponent<RectTransform>();
            var si = spark.GetComponent<Image>();
            var sc = spark.GetComponent<CanvasGroup>();
            si.color = Color.white;
            si.sprite = GetSoftCircleSprite();
            si.raycastTarget = false;
            sc.alpha = 1f;
            sr.SetParent(parent, false);
            sr.anchoredPosition = rawTargetPos + UnityEngine.Random.insideUnitCircle * 40f;
            sr.sizeDelta = new Vector2(24f, 24f);
            burstParticles.Add(spark);
            StartCoroutine(AnimateSparkFlash(spark, sr, sc));
        }

        if (targetPortrait != null)
        {
            var portraitRt = targetPortrait.GetComponent<RectTransform>();
            if (portraitRt != null)
                StartCoroutine(AnimatePortraitHit(portraitRt));
        }

    }

    private IEnumerator FadeOutProjectile(GameObject go, CanvasGroup mainCg, List<RectTransform> ghostRts, List<CanvasGroup> ghostCgs, List<RectTransform> lineDots)
    {
        float fadeDuration = 0.15f;
        float elapsed = 0f;
        float startAlpha = mainCg != null ? mainCg.alpha : 1f;
        var ghostStartAlphas = new List<float>();
        foreach (var gc in ghostCgs)
            ghostStartAlphas.Add(gc.alpha);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            if (mainCg != null) mainCg.alpha = Mathf.Lerp(startAlpha, 0f, t);
            for (int i = 0; i < ghostCgs.Count; i++)
                ghostCgs[i].alpha = Mathf.Lerp(ghostStartAlphas[i], 0f, t);
            foreach (var dot in lineDots)
            {
                if (dot == null) continue;
                var dcg = dot.GetComponent<CanvasGroup>();
                if (dcg != null) dcg.alpha = Mathf.Lerp(dcg.alpha, 0f, t);
            }
            yield return null;
        }
        if (go != null) Destroy(go);
        for (int i = 0; i < ghostRts.Count; i++)
            if (ghostRts[i] != null) Destroy(ghostRts[i].gameObject);
        foreach (var dot in lineDots)
            if (dot != null) Destroy(dot.gameObject);
    }

    private IEnumerator FadeOutFlightParticle(RectTransform rt, CanvasGroup cg)
    {
        float fadeDuration = UnityEngine.Random.Range(0.10f, 0.25f);
        float elapsed = 0f;
        float startAlpha = cg != null ? cg.alpha : 0f;
        Vector3 startScale = rt.localScale;
        while (elapsed < fadeDuration)
        {
            if (rt == null) yield break;
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            if (cg != null) cg.alpha = Mathf.Lerp(startAlpha, 0f, t);
            rt.sizeDelta *= 0.98f;
            rt.anchoredPosition += UnityEngine.Random.insideUnitCircle * 2f;
            yield return null;
        }
        if (rt != null) Destroy(rt.gameObject);
    }

    private IEnumerator AnimateShockwave(GameObject sw, RectTransform rt, CanvasGroup cg, Color baseColor)
    {
        float life = 0.35f;
        float elapsed = 0f;
        float baseSize = 20f;
        while (elapsed < life)
        {
            if (sw == null) yield break;
            elapsed += Time.deltaTime;
            float t = elapsed / life;
            float size = Mathf.Lerp(baseSize, 350f, t);
            rt.sizeDelta = new Vector2(size, size);
            cg.alpha = Mathf.Lerp(0.8f, 0f, Mathf.Pow(t, 2.5f));
            var img = sw.GetComponent<Image>();
            if (img != null)
                img.color = Color.Lerp(Color.white, baseColor, Mathf.Pow(t, 0.7f));
            yield return null;
        }
        Destroy(sw);
    }

    private IEnumerator AnimateBurstParticle(GameObject bp, RectTransform rt, Image img, CanvasGroup cg, Vector2 vel, Color baseColor, bool isInner)
    {
        float life = isInner ? UnityEngine.Random.Range(0.10f, 0.18f) : UnityEngine.Random.Range(0.15f, 0.35f);
        float elapsed = 0f;
        float startSize = isInner ? 12f : 32f;
        while (elapsed < life)
        {
            if (bp == null) yield break;
            elapsed += Time.deltaTime;
            float t = elapsed / life;
            rt.anchoredPosition += vel * Time.deltaTime;
            vel *= isInner ? 0.88f : 0.94f;
            float s;
            if (isInner)
                s = Mathf.Lerp(1f, 0.1f, t * t);
            else
                s = Mathf.Lerp(1f, 0.15f, t);
            rt.sizeDelta = new Vector2(startSize * s, startSize * s);
            cg.alpha = isInner
                ? Mathf.Lerp(1f, 0f, Mathf.Pow(t, 2f))
                : Mathf.Lerp(1f, 0f, t);
            if (!isInner)
                img.color = Color.Lerp(Color.white, baseColor, Mathf.Pow(t, 0.4f));
            yield return null;
        }
        Destroy(bp);
    }

    private IEnumerator AnimateSparkFlash(GameObject spark, RectTransform rt, CanvasGroup cg)
    {
        float life = 0.10f;
        float elapsed = 0f;
        while (elapsed < life)
        {
            if (spark == null) yield break;
            elapsed += Time.deltaTime;
            float t = elapsed / life;
            float s = Mathf.Lerp(1f, 0.3f, t * t);
            rt.sizeDelta = new Vector2(24f * s, 24f * s);
            cg.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }
        Destroy(spark);
    }

    private IEnumerator AnimatePortraitHit(RectTransform portraitRt)
    {
        if (portraitRt == null) yield break;
        Vector3 original = portraitRt.localScale;
        float hitDuration = 0.10f;
        float elapsed = 0f;
        while (elapsed < hitDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / hitDuration;
            float s = Mathf.Lerp(1f, 0.85f, Mathf.Sin(t * Mathf.PI));
            portraitRt.localScale = original * s;
            yield return null;
        }
        portraitRt.localScale = original;
    }

    private IEnumerator AnimateDamageNumber(int damage, TMP_Text damageText, TMP_Text hpText)
    {
        if (damageText == null || hpText == null || damage <= 0) yield break;

        damageText.text = $"-{damage}";
        damageText.gameObject.SetActive(true);

        var damageRt = damageText.GetComponent<RectTransform>();
        var damageCg = damageText.GetComponent<CanvasGroup>();
        if (damageCg == null) damageCg = damageText.gameObject.AddComponent<CanvasGroup>();

        Vector3 originalScale = damageRt.localScale;
        damageCg.alpha = 0f;
        damageRt.localScale = originalScale * 2f;

        float popDuration = 0.2f;
        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(elapsed / popDuration));
            damageCg.alpha = Mathf.Lerp(0f, 1f, t);
            damageRt.localScale = Vector3.Lerp(originalScale * 2f, originalScale * 1.5f, t);
            yield return null;
        }
        damageCg.alpha = 1f;
        damageRt.localScale = originalScale * 1.5f;

        yield return new WaitForSeconds(0.3f);

        Vector3 startPos = damageRt.position;
        Vector3 targetPos = hpText.transform.position;

        Vector3 startScale = damageRt.localScale;
        float moveDuration = 0.4f;
        elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInCubic(Mathf.Clamp01(elapsed / moveDuration));
            damageRt.position = Vector3.Lerp(startPos, targetPos, t);
            damageRt.localScale = Vector3.Lerp(startScale, originalScale * 0.3f, t);
            damageCg.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        damageCg.alpha = 0f;
        damageRt.localScale = originalScale;
        damageRt.position = startPos;
        damageText.gameObject.SetActive(false);

        if (hpText != null)
        {
            var hpRt = hpText.GetComponent<RectTransform>();
            if (hpRt != null)
            {
                bool isMy = hpText == _myScoreText;
                Vector3 hpOriginalScale = isMy ? _myScoreOriginalScale : _opponentScoreOriginalScale;
                if (hpOriginalScale == Vector3.zero) hpOriginalScale = Vector3.one;
                hpRt.localScale = hpOriginalScale;
                Color originalColor = hpText.color;

                float flashDuration = 0.2f;
                elapsed = 0f;
                hpText.color = Color.red;
                hpRt.localScale = hpOriginalScale * 1.4f;

                while (elapsed < flashDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = UIAnimationHelper.EaseOutQuad(Mathf.Clamp01(elapsed / flashDuration));
                    hpRt.localScale = Vector3.Lerp(hpOriginalScale * 1.4f, hpOriginalScale, t);
                    hpText.color = Color.Lerp(Color.red, originalColor, t);
                    yield return null;
                }
                hpRt.localScale = hpOriginalScale;
                hpText.color = originalColor;
            }
        }
    }

    private void SetupRevealedCardsButton()
    {
        if (_revealedCardsButton == null) return;
        _revealedCardsButton.gameObject.SetActive(false);
        _revealedCardsButton.onClick.RemoveAllListeners();
        _revealedCardsButton.onClick.AddListener(ToggleRevealedCardsPreview);
    }

    private int GetRevealedCardCountInHand()
    {
        if (_currentState == null) return 0;
        var opp = _currentState.GetOpponent(_myPlayerId);
        if (opp == null || opp.handCardIds == null)
            return 0;
        if (opp.revealedCardIds == null)
            return 0;
        int count = 0;
        foreach (int cid in opp.revealedCardIds)
            if (opp.handCardIds.Contains(cid))
                count++;
        return count;
    }

    private void UpdateRevealedCardsButton()
    {
        int revealedCount = GetRevealedCardCountInHand();
        if (_revealedCardsButton != null)
            _revealedCardsButton.gameObject.SetActive(revealedCount > 0);
    }

    private void ToggleRevealedCardsPreview()
    {
        if (_revealedCardsPreview != null)
            HideRevealedCardsPreview();
        else
            ShowRevealedCardsPreview();
    }

    private void ShowRevealedCardsPreview()
    {
        if (_revealedCardsPreviewCoroutine != null)
            StopCoroutine(_revealedCardsPreviewCoroutine);
        _revealedCardsPreviewCoroutine = StartCoroutine(BuildAndShowRevealedCardsPreview());
    }

    private void HideRevealedCardsPreview()
    {
        if (_revealedCardsPreviewCoroutine != null)
        {
            StopCoroutine(_revealedCardsPreviewCoroutine);
            _revealedCardsPreviewCoroutine = null;
        }
        if (_revealedCardsPreview != null)
        {
            Destroy(_revealedCardsPreview);
            _revealedCardsPreview = null;
        }
    }

    private IEnumerator BuildAndShowRevealedCardsPreview()
    {
        yield return new WaitForSeconds(0.15f);

        if (_opponentCardBackPrefab == null) yield break;

        var canvasTr = (_rootCanvas != null) ? _rootCanvas.transform : transform;

        var panelGo = new GameObject("RevealedCardsPreview", typeof(RectTransform));
        _revealedCardsPreview = panelGo;
        panelGo.transform.SetParent(canvasTr, false);
        panelGo.transform.SetAsLastSibling();

        var overlayCanvas = panelGo.AddComponent<Canvas>();
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 800;

        panelGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        UIHelper.EnsureRenderTextureRaycaster(overlayCanvas);

        var panelRt = (RectTransform)panelGo.transform;
        panelRt.anchorMin = new Vector2(0.5f, 0.55f);
        panelRt.anchorMax = new Vector2(0.5f, 0.55f);
        panelRt.pivot = new Vector2(0.5f, 0f);
        panelRt.sizeDelta = new Vector2(1440, 400);

        var bg = panelGo.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.12f, 0.92f);
        bg.raycastTarget = true;

        var bgBtn = panelGo.AddComponent<Button>();
        bgBtn.targetGraphic = bg;
        bgBtn.onClick.AddListener(HideRevealedCardsPreview);

        var closeBtnGo = new GameObject("CloseBtn", typeof(RectTransform));
        closeBtnGo.transform.SetParent(panelGo.transform, false);
        var closeRt = (RectTransform)closeBtnGo.transform;
        closeRt.anchorMin = new Vector2(1f, 1f);
        closeRt.anchorMax = new Vector2(1f, 1f);
        closeRt.pivot = new Vector2(1f, 1f);
        closeRt.anchoredPosition = new Vector2(-8, -8);
        closeRt.sizeDelta = new Vector2(36, 36);

        var closeBg = closeBtnGo.AddComponent<Image>();
        closeBg.color = new Color(0.3f, 0.3f, 0.35f, 0.85f);

        var closeBtn = closeBtnGo.AddComponent<Button>();
        closeBtn.targetGraphic = closeBg;
        closeBtn.onClick.AddListener(HideRevealedCardsPreview);

        var closeTextGo = new GameObject("X", typeof(RectTransform));
        closeTextGo.transform.SetParent(closeRt, false);
        var closeTextRt = (RectTransform)closeTextGo.transform;
        closeTextRt.anchorMin = Vector2.zero;
        closeTextRt.anchorMax = Vector2.one;
        closeTextRt.sizeDelta = Vector2.zero;

        var closeLabel = closeTextGo.AddComponent<UnityEngine.UI.Text>();
        closeLabel.text = "✕";
        closeLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        closeLabel.fontSize = 20;
        closeLabel.alignment = TextAnchor.MiddleCenter;
        closeLabel.color = Color.white;
        closeLabel.raycastTarget = false;

        var scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
        scrollGo.transform.SetParent(panelGo.transform, false);
        var scrollRt = (RectTransform)scrollGo.transform;
        scrollRt.anchorMin = new Vector2(0f, 0f);
        scrollRt.anchorMax = new Vector2(1f, 1f);
        scrollRt.offsetMin = new Vector2(20, 20);
        scrollRt.offsetMax = new Vector2(-20, -20);

        var scrollImage = scrollGo.GetComponent<Image>();
        scrollImage.color = new Color(0f, 0f, 0f, 0f);
        scrollImage.raycastTarget = true;

        var mask = scrollGo.GetComponent<Mask>();
        mask.showMaskGraphic = false;

        var scrollRect = scrollGo.GetComponent<ScrollRect>();
        scrollRect.horizontal = true;
        scrollRect.vertical = false;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.elasticity = 0.1f;

        var contentGo = new GameObject("Content", typeof(RectTransform));
        contentGo.transform.SetParent(scrollRt, false);
        var contentRt = (RectTransform)contentGo.transform;
        contentRt.anchorMin = new Vector2(0f, 0f);
        contentRt.anchorMax = new Vector2(0f, 1f);
        contentRt.pivot = new Vector2(0f, 0.5f);
        contentRt.sizeDelta = new Vector2(0f, 0f);

        scrollRect.content = contentRt;

        var hLayout = contentGo.AddComponent<HorizontalLayoutGroup>();
        hLayout.childAlignment = TextAnchor.MiddleLeft;
        hLayout.spacing = 18;
        hLayout.padding = new RectOffset(18, 18, 0, 0);

        var sizeFitter = contentGo.AddComponent<ContentSizeFitter>();
        sizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        var opp = _currentState?.GetOpponent(_myPlayerId);
        if (opp == null || opp.handCardIds == null)
        {
            Destroy(panelGo);
            _revealedCardsPreview = null;
            yield break;
        }

        foreach (int cid in opp.handCardIds)
        {
            if (opp.revealedCardIds == null || !opp.revealedCardIds.Contains(cid)) continue;

            var cardGo = Instantiate(_opponentCardBackPrefab, contentRt);
            var cardRt = cardGo.GetComponent<RectTransform>();
            if (cardRt != null)
            {
                cardRt.anchorMin = new Vector2(0.5f, 0.5f);
                cardRt.anchorMax = new Vector2(0.5f, 0.5f);
                cardRt.sizeDelta = new Vector2(180, 252);
            }

            var layoutElement = cardGo.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = cardGo.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 180;
            layoutElement.preferredHeight = 252;

            var img = cardGo.GetComponent<Image>();
            Sprite faceSprite = GetCardSprite(cid);
            if (faceSprite != null && img != null)
            {
                img.sprite = faceSprite;
                img.color = Color.white;
            }

            var hover = cardGo.GetComponent<HoverableCard>();
            if (hover != null) Destroy(hover);

            var draggable = cardGo.GetComponent<DraggableCard>();
            if (draggable != null) Destroy(draggable);
        }

        _revealedCardsPreviewCoroutine = null;
    }
}
