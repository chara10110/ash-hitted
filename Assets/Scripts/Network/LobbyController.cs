using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using System;

public class LobbyController : MonoBehaviour
{
    [Header("网络")]
    [SerializeField] private LoginController _loginController;

    [Header("左侧4个按钮")]
    [SerializeField] private Button _joinRoomButton;
    [SerializeField] private Button _createRoomButton;
    [SerializeField] private Button _spectateButton;
    [SerializeField] private Button _startGameButton;
    [SerializeField] private Button[] _leaveLobbyButtons;

    [Header("下一页面(游戏)")]
    [SerializeField] private GameObject _gamePage;

    [Header("返回主页面")]
    [SerializeField] private MainPageController _mainPageController;

    [Header("状态提示")]
    [SerializeField] private TMP_Text _lobbyStatusText;

    [Header("房间内玩家列表")]
    [SerializeField] private GameObject _roomPlayerPanel;
    [SerializeField] private TMP_Text _roomPlayerListText;

    [Header("右侧房间面板")]
    [SerializeField] private RectTransform _roomPanel;
    [SerializeField] private GameObject _roomEntryPrefab;

    [Header("设置按钮(右上)")]
    [SerializeField] private Button _settingsButton;
    [SerializeField] private GameObject _codexPage;
    [SerializeField] private RectTransform _settingsPanel;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private Toggle _fullscreenToggle;
    [SerializeField] private Button _settingsCloseButton;
    [SerializeField] private Button _exitButton;

    [Header("退出确认")]
    [SerializeField] private GameObject _exitConfirmPanel;
    [SerializeField] private Button _exitConfirmYesButton;
    [SerializeField] private Button _exitConfirmNoButton;

    private float _lastAppliedValue;
    private float _dragStartMouseX;
    private float _dragStartVolume;
    private Coroutine _statusCoroutine;
    private GameObject _activePopup;

    [Header("过渡页面")]
    [SerializeField] private TransitionOverlay _transitionOverlay;

    [Header("昵称")]
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private Image _playerAvatarImage;
    [SerializeField] private GameObject _changeNameDialogPrefab;

    [Header("配置选择")]
    [SerializeField] private Button _configSelectButton;
    [SerializeField] private TMP_Text _configSelectButtonLabel;
    [SerializeField] private GameObject _configSelectPanel;
    [SerializeField] private Button _configSelectCloseButton;
    [SerializeField] private Button _configSlotButton0;
    [SerializeField] private TMP_Text _configSlotLabel0;
    [SerializeField] private Button _configSlotButton1;
    [SerializeField] private TMP_Text _configSlotLabel1;
    [SerializeField] private Button _configSlotButton2;
    [SerializeField] private TMP_Text _configSlotLabel2;
    [SerializeField] private Button _configSlotButton3;
    [SerializeField] private TMP_Text _configSlotLabel3;

    [Header("大厅面板切换")]
    [SerializeField] private GameObject _panel1;
    [SerializeField] private GameObject _panel2;
    [SerializeField] private GameObject _roomListPanel;
    [SerializeField] private GameObject _inRoomPanel;
    [SerializeField] private float _panelSlideDuration = 0.3f;

    [Header("大厅入口面板")]
    [SerializeField] private GameObject _entryPanel;
    [SerializeField] private Button _entryCreateButton;
    [SerializeField] private Button _entryJoinButton;
    [SerializeField] private Button _entryAIButton;

    [Header("房间内信息")]
    [SerializeField] private TMP_Text _player1IdText;
    [SerializeField] private TMP_Text _player2IdText;
    [SerializeField] private TMP_Text _player1ReadyText;
    [SerializeField] private TMP_Text _player2ReadyText;

    [Header("房间选项按钮")]
    [SerializeField] private Button _leaveRoomButton;
    [SerializeField] private Button _readyButton;
    [SerializeField] private TMP_Text _readyButtonText;

    private Client _client;
    private readonly List<RoomEntry> _roomEntries = new List<RoomEntry>();
    private readonly List<string> _currentRoomPlayers = new List<string>();
    private bool _isHost;
    private int _currentRoomId = -1;
    private bool _isRejoining;
    private GameObject _changeNameDialogGo;
    private int _activeConfigIndex = -1;
    private bool _isReady;
    private Dictionary<string, bool> _playerReadyStatus = new Dictionary<string, bool>();
    private RectTransform _outPanelRt;
    private RectTransform _inPanelRt;
    private RectTransform _panelContainerRt;
    private Coroutine _panelSlideCoroutine;
    private RectTransform _entryPanelRt;

    [Serializable]
    private class RoomEntry
    {
        public GameObject gameObject;
        public TMP_Text nameText;
        public TMP_Text infoText;
        public Button button;
        public int roomId;
        public Color originalColor;
    }

    private static readonly Color SelectedColor = new Color(0.3f, 0.6f, 1f, 1f);

    private static Client s_client;

    public static void SetSharedClient(Client client)
    {
        s_client = client;
    }

    private void Awake()
    {
    }

    private void OnEnable()
    {
        var canvases = GetComponentsInChildren<Canvas>(true);
        if (canvases == null || canvases.Length == 0)
        {
            Debug.LogError("[Lobby] 大厅页面缺少 Canvas 组件! 请在 Inspector 中为大厅页面添加 Canvas");
            return;
        }

        if (_roomPlayerPanel != null)
            _roomPlayerPanel.SetActive(false);

        InitPanelContainer();

        ApplyLobbyStyles();

        foreach (var c in canvases)
        {
            c.gameObject.SetActive(true);
            UIHelper.EnsureCanvasScaler(c);
            UIHelper.EnsureGraphicRaycaster(c);
            if (c.isRootCanvas)
                UIHelper.EnsureRenderTextureAdapter(c);
            else
                UIHelper.EnsureRenderTextureRaycaster(c);
        }

        _client = _loginController != null ? _loginController.Client : s_client;
        if (_client == null)
            _client = FindObjectOfType<Client>();
        if (_client != null)
            s_client = _client;

        if (_client != null)
        {
            _client.OnRoomListReceived += OnRoomListReceived;
            _client.OnRoomUpdate += OnRoomUpdate;
            _client.OnCreateRoomResult += OnCreateRoomResult;
            _client.OnJoinRoomResult += OnJoinRoomResult;
            _client.OnSpectateRoomResult += OnSpectateRoomResult;
            _client.OnGameInitialDraw += OnGameInitialDraw;
            _client.OnGameStart += OnGameStartReceived;
            _client.OnRejoinDetected += OnRejoinDetected;
            _client.OnPlayerJoined += OnPlayerJoined;
            _client.OnPlayerLeft += OnPlayerLeft;
            _client.OnGameError += OnGameError;
            _client.OnReconnecting += ShowReconnect;
            _client.OnNameChangeResult += OnNameChangeResult;
            _client.OnIronConfigsData += OnIronConfigsDataReceived;
            _client.OnReadyStatusUpdate += OnReadyStatusUpdate;

            _client.RequestRoomList();

            UpdateNicknameDisplay();
        }

        UpdateStartButtonState();

        if (_configSelectPanel != null)
            _configSelectPanel.SetActive(false);
        if (_client != null && _client.LastSelectedConfigIndex >= 0)
            _activeConfigIndex = _client.LastSelectedConfigIndex;
        RefreshConfigButton();

        if (_settingsPanel != null)
        {
            _settingsPanel.gameObject.SetActive(false);
        }

        DestroyStaleChildren();
        SetupRoomPanelLayout();

        BindButtons();

        if (_entryPanel != null)
        {
            _entryPanel.SetActive(true);
            var entryCg = UIHelper.GetOrAddCanvasGroup(_entryPanel);
            entryCg.alpha = 1f;
            entryCg.interactable = true;
            entryCg.blocksRaycasts = true;
            if (_panel1 != null) _panel1.SetActive(false);
            if (_panel2 != null) _panel2.SetActive(false);
        }
        else
        {
            SwitchToLobbyView();
        }

        StartCoroutine(RequestRoomListRoutine());
    }

    private void ApplyLobbyStyles()
    {
        UIStyleConfig.ApplyTextStyle(_lobbyStatusText);
        if (_roomPlayerListText != null) UIStyleConfig.ApplyTextStyle(_roomPlayerListText, isHeader: true);


    }



    private void DestroyStaleChildren()
    {
        if (_roomPanel == null) return;
        for (int i = _roomPanel.childCount - 1; i >= 0; i--)
            Destroy(_roomPanel.GetChild(i).gameObject);
    }

    private void SetupRoomPanelLayout()
    {
        if (_roomPanel == null) return;

        var layout = _roomPanel.GetComponent<VerticalLayoutGroup>();
        if (layout == null)
        {
            layout = _roomPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.spacing = 7;
            layout.padding = new RectOffset(14, 14, 14, 14);
        }
    }

    private void CreateTableHeader()
    {
        if (_roomPanel == null || _roomEntryPrefab == null) return;

        var rowGo = Instantiate(_roomEntryPrefab, _roomPanel);
        rowGo.name = "HeaderRow";

        var layout = rowGo.GetComponent<LayoutElement>();
        layout.preferredHeight = 50f;

        var bg = rowGo.GetComponent<Image>();
        bg.color = Color.clear;

        Destroy(rowGo.GetComponent<Button>());

        var texts = rowGo.GetComponentsInChildren<TMP_Text>();
        if (texts.Length >= 2)
        {
            texts[0].text = "房间名称";
            texts[0].alignment = TextAlignmentOptions.Left;
            texts[0].fontSize = 25;
            texts[0].color = new Color(0.8f, 0.8f, 0.8f, 1f);

            texts[1].text = "房主 | 人数";
            texts[1].alignment = TextAlignmentOptions.Right;
            texts[1].fontSize = 25;
            texts[1].color = new Color(0.8f, 0.8f, 0.8f, 1f);

            UIStyleConfig.ApplyTextStyle(texts[0], isHeader: true);
            UIStyleConfig.ApplyTextStyle(texts[1], isHeader: true);
        }
    }

    private RoomEntry CreateRoomTableRow(int index, RoomInfo info)
    {
        if (_roomEntryPrefab == null) return null;

        var rowGo = Instantiate(_roomEntryPrefab, _roomPanel);
        rowGo.name = $"RoomRow_{index}";

        var bg = rowGo.GetComponent<Image>();
        var btn = rowGo.GetComponent<Button>();

        var texts = rowGo.GetComponentsInChildren<TMP_Text>();
        TMP_Text nameText = null, infoText = null;
        if (texts.Length >= 2)
        {
            nameText = texts[0];
            infoText = texts[1];
        }

        if (nameText != null)
            nameText.text = info.roomName;
        if (infoText != null)
            infoText.text = $"{info.hostName} | {info.playerCount}/{info.maxPlayers}人";

        int idx = _roomEntries.Count;
        btn.onClick.AddListener(() => OnRoomEntryClicked(idx));

        var entry = new RoomEntry
        {
            gameObject = rowGo,
            nameText = nameText,
            infoText = infoText,
            button = btn,
            roomId = info.roomId,
            originalColor = bg != null ? bg.color : Color.white
        };

        if (nameText != null) UIStyleConfig.ApplyTextStyle(nameText);
        if (infoText != null) UIStyleConfig.ApplyTextStyle(infoText);

        _roomEntries.Add(entry);
        return entry;
    }

    private void OnDisable()
    {
        if (_statusCoroutine != null) { StopCoroutine(_statusCoroutine); _statusCoroutine = null; }
        StopPanelSlide();
        if (_client != null)
        {
            _client.OnRoomListReceived -= OnRoomListReceived;
            _client.OnRoomUpdate -= OnRoomUpdate;
            _client.OnCreateRoomResult -= OnCreateRoomResult;
            _client.OnJoinRoomResult -= OnJoinRoomResult;
            _client.OnSpectateRoomResult -= OnSpectateRoomResult;
            _client.OnGameInitialDraw -= OnGameInitialDraw;
            _client.OnGameStart -= OnGameStartReceived;
            _client.OnRejoinDetected -= OnRejoinDetected;
            _client.OnPlayerJoined -= OnPlayerJoined;
            _client.OnPlayerLeft -= OnPlayerLeft;
            _client.OnGameError -= OnGameError;
            _client.OnReconnecting -= ShowReconnect;
            _client.OnNameChangeResult -= OnNameChangeResult;
            _client.OnIronConfigsData -= OnIronConfigsDataReceived;
            _client.OnReadyStatusUpdate -= OnReadyStatusUpdate;
        }
        ResetSelection();
        ClearRoomEntries();
    }

    private IEnumerator RequestRoomListRoutine()
    {
        _client?.RequestRoomList();
        yield return new WaitForSeconds(0.1f);
        _client?.RequestRoomList();
        yield return new WaitForSeconds(0.3f);
        _client?.RequestRoomList();
    }

    private void BindButtons()
    {
        if (_entryCreateButton != null)
        {
            _entryCreateButton.onClick.RemoveAllListeners();
            _entryCreateButton.onClick.AddListener(OnEntryCreateClick);
        }
        if (_entryJoinButton != null)
        {
            _entryJoinButton.onClick.RemoveAllListeners();
            _entryJoinButton.onClick.AddListener(OnEntryJoinClick);
        }
        if (_entryAIButton != null)
        {
            _entryAIButton.onClick.RemoveAllListeners();
            _entryAIButton.onClick.AddListener(OnEntryAIClick);
        }
        if (_joinRoomButton != null)
        {
            _joinRoomButton.onClick.RemoveAllListeners();
            _joinRoomButton.onClick.AddListener(OnJoinRoomClick);
        }
        if (_createRoomButton != null)
        {
            _createRoomButton.onClick.RemoveAllListeners();
            _createRoomButton.onClick.AddListener(OnCreateRoomClick);
        }
        if (_spectateButton != null)
        {
            _spectateButton.onClick.RemoveAllListeners();
            _spectateButton.onClick.AddListener(OnSpectateClick);
        }
        if (_startGameButton != null)
        {
            _startGameButton.onClick.RemoveAllListeners();
            _startGameButton.onClick.AddListener(OnStartGameClick);
        }
        foreach (var btn in _leaveLobbyButtons)
        {
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(OnLeaveLobbyClick);
            }
        }
        if (_settingsButton != null)
        {
            _settingsButton.onClick.RemoveAllListeners();
            _settingsButton.onClick.AddListener(AudioManager.PlayButtonClick);
            _settingsButton.onClick.AddListener(ToggleSettings);
        }
        BindSettingsToggles();
        if (_settingsCloseButton != null)
            _settingsCloseButton.onClick.AddListener(CloseSettings);
        if (_configSelectButton != null)
        {
            _configSelectButton.onClick.RemoveAllListeners();
            _configSelectButton.onClick.AddListener(OnConfigSelectClick);
        }
        if (_configSelectCloseButton != null)
        {
            _configSelectCloseButton.onClick.RemoveAllListeners();
            _configSelectCloseButton.onClick.AddListener(CloseConfigSelectPanel);
        }

        BindConfigSlotButton(_configSlotButton0, 0);
        BindConfigSlotButton(_configSlotButton1, 1);
        BindConfigSlotButton(_configSlotButton2, 2);
        BindConfigSlotButton(_configSlotButton3, 3);

        if (_leaveRoomButton != null)
        {
            _leaveRoomButton.onClick.RemoveAllListeners();
            _leaveRoomButton.onClick.AddListener(OnLeaveRoomClick);
        }
        if (_readyButton != null)
        {
            _readyButton.onClick.RemoveAllListeners();
            _readyButton.onClick.AddListener(OnReadyClick);
        }
    }

    private void OnJoinRoomClick()
    {
        if (_selectedRoomId < 0)
        {
            ShowLobbyStatus("请先选择房间");
            return;
        }

        _client?.JoinRoom(_selectedRoomId);
    }

    private int _selectedRoomId = -1;
    private int _selectedEntryIndex = -1;

    private void OnRoomEntryClicked(int idx)
    {
        if (idx < 0 || idx >= _roomEntries.Count) return;

        // 恢复上一个选中项的颜色
        if (_selectedEntryIndex >= 0 && _selectedEntryIndex < _roomEntries.Count)
        {
            var prevBg = _roomEntries[_selectedEntryIndex].gameObject.GetComponent<Image>();
            if (prevBg != null) prevBg.color = _roomEntries[_selectedEntryIndex].originalColor;
        }

        _selectedEntryIndex = idx;
        _selectedRoomId = _roomEntries[idx].roomId;

        // 高亮当前选中项
        var curBg = _roomEntries[idx].gameObject.GetComponent<Image>();
        if (curBg != null) curBg.color = SelectedColor;

        Debug.Log($"[Lobby] 选中房间 {_selectedRoomId}");
    }

    private void ResetSelection()
    {
        if (_selectedEntryIndex >= 0 && _selectedEntryIndex < _roomEntries.Count)
        {
            var bg = _roomEntries[_selectedEntryIndex].gameObject.GetComponent<Image>();
            if (bg != null) bg.color = _roomEntries[_selectedEntryIndex].originalColor;
        }
        _selectedEntryIndex = -1;
        _selectedRoomId = -1;
    }

    private void OnCreateRoomClick()
    {
        _client?.CreateRoom((_loginController != null ? _loginController.PlayerName : "Player") + "的房间");
    }

    private void OnEntryCreateClick()
    {
        _client?.CreateRoom((_loginController != null ? _loginController.PlayerName : "Player") + "的房间");
        if (_entryPanel != null) _entryPanel.SetActive(false);
    }

    private void OnEntryJoinClick()
    {
        StopPanelSlide();
        _panelSlideCoroutine = StartCoroutine(SlideEntryToOutPanel());
    }

    private void OnEntryAIClick()
    {
        if (_client == null) return;
        _client.SendAIGameStart();
        if (_entryPanel != null) _entryPanel.SetActive(false);
    }

    private IEnumerator SlideEntryToInPanel()
    {
        if (_panel2 != null) _panel2.SetActive(true);
        if (_inRoomPanel != null) _inRoomPanel.SetActive(true);

        if (_entryPanel != null)
        {
            var cg = _entryPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = _entryPanel.AddComponent<CanvasGroup>();
            cg.alpha = 1f;

            float elapsed = 0f;
            while (elapsed < _panelSlideDuration)
            {
                elapsed += Time.deltaTime;
                cg.alpha = 1f - Mathf.Clamp01(elapsed / _panelSlideDuration);
                yield return null;
            }
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
            _entryPanel.SetActive(false);
        }

        if (_panel1 != null) _panel1.SetActive(false);
        if (_roomListPanel != null) _roomListPanel.SetActive(false);
        _panelSlideCoroutine = null;
    }

    private IEnumerator SlideEntryToOutPanel()
    {
        float slideDist = _panelContainerRt != null ? _panelContainerRt.rect.width : 1920f;

        if (_panel1 != null) _panel1.SetActive(true);
        if (_roomListPanel != null) _roomListPanel.SetActive(true);
        if (_outPanelRt != null) _outPanelRt.anchoredPosition = new Vector2(slideDist, 0f);

        if (_entryPanel != null)
        {
            var cg = _entryPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = _entryPanel.AddComponent<CanvasGroup>();
            cg.alpha = 1f;

            Vector2 outStart = new Vector2(slideDist, 0f);
            Vector2 outEnd = Vector2.zero;
            float elapsed = 0f;
            while (elapsed < _panelSlideDuration)
            {
                elapsed += Time.deltaTime;
                float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _panelSlideDuration));
                cg.alpha = 1f - t;
                if (_outPanelRt != null) _outPanelRt.anchoredPosition = Vector2.Lerp(outStart, outEnd, t);
                yield return null;
            }
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
            _entryPanel.SetActive(false);
            if (_outPanelRt != null) _outPanelRt.anchoredPosition = outEnd;
        }

        _panelSlideCoroutine = null;
    }

    private void OnSpectateClick()
    {
        if (_selectedRoomId < 0)
        {
            ShowLobbyStatus("请先选择房间");
            return;
        }
        _client?.SpectateRoom(_selectedRoomId);
    }

    private void OnLeaveLobbyClick()
    {
        _client?.LeaveRoom();
        _currentRoomPlayers.Clear();
        _currentRoomId = -1;
        _isHost = false;
        if (_roomPlayerPanel != null) _roomPlayerPanel.SetActive(false);
        UpdateStartButtonState();

        AudioManager.PlayMainMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            var mainPage = _mainPageController;
            if (mainPage == null)
                mainPage = FindObjectOfType<MainPageController>(true);
            var mainPageCg = mainPage != null ? UIHelper.GetOrAddCanvasGroup(mainPage.gameObject) : null;
            _transitionOverlay.ShowTransition(
                onComplete: () =>
                {
                },
                setupAction: DoLeaveLobby,
                targetPage: mainPageCg,
                renderTasks: new System.Collections.Generic.List<TransitionOverlay.RenderTask>
                {
                    new TransitionOverlay.RenderTask { Name = "主页面就绪", IsComplete = () => mainPage != null && mainPage.IsReady }
                });
        }
        else
        {
            DoLeaveLobby();
        }
    }

    private void DoLeaveLobby()
    {
        var mainPage = _mainPageController;
        if (mainPage == null)
            mainPage = FindObjectOfType<MainPageController>(true);

        if (mainPage != null)
        {
            mainPage.gameObject.SetActive(true);
        }
        gameObject.SetActive(false);
    }

    public void OpenCodex()
    {
        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(onComplete: null, setupAction: DoOpenCodex);
        }
        else
        {
            DoOpenCodex();
        }
    }

    private void DoOpenCodex()
    {
        if (_codexPage != null)
        {
            _codexPage.SetActive(true);
        }
    }

    private void ToggleSettings()
    {
        if (_activePopup == _settingsPanel.gameObject)
            HidePopup(_settingsPanel.gameObject);
        else
            ShowPopup(_settingsPanel.gameObject);
    }

    private void CloseSettings()
    {
        if (_activePopup != _settingsPanel.gameObject) return;
        HidePopup(_settingsPanel.gameObject);
    }

    private void ShowPopup(GameObject popup)
    {
        if (popup == null) return;
        if (_activePopup != null && _activePopup != popup)
            HidePopup(_activePopup);
        _activePopup = popup;

        popup.transform.SetAsLastSibling();
        StartCoroutine(ShowPopupAnimated(popup));
    }

    private void HidePopup(GameObject popup)
    {
        if (popup == null) return;
        if (_activePopup == popup) _activePopup = null;
        StartCoroutine(HidePopupAnimated(popup));
    }

    private IEnumerator ShowPopupAnimated(GameObject popup)
    {
        if (popup == null) yield break;
        var rt = popup.GetComponent<RectTransform>();
        if (rt != null)
            yield return UIAnimationHelper.ScalePopIn(rt, 0.25f);
        else
            yield return UIAnimationHelper.FadeInPanel(popup);
    }

    private IEnumerator HidePopupAnimated(GameObject popup)
    {
        if (popup == null) yield break;
        var rt = popup.GetComponent<RectTransform>();
        if (rt != null)
            yield return UIAnimationHelper.ScalePopOut(rt, 0.2f);
        else
            yield return UIAnimationHelper.FadeOutPanel(popup);
    }

    private void BindSettingsToggles()
    {
        if (_settingsPanel == null) return;

        if (_musicVolumeSlider != null)
        {
            _musicVolumeSlider.SetValueWithoutNotify(AudioManager.MusicVolume);
            _lastAppliedValue = _musicVolumeSlider.value;

            var trigger = _musicVolumeSlider.gameObject.AddComponent<EventTrigger>();

            var pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            pointerDown.callback.AddListener(OnSliderPointerDown);
            trigger.triggers.Add(pointerDown);

            var drag = new EventTrigger.Entry { eventID = EventTriggerType.Drag };
            drag.callback.AddListener(OnSliderDrag);
            trigger.triggers.Add(drag);
        }

        if (_fullscreenToggle != null)
        {
            _fullscreenToggle.isOn = AudioManager.IsFullscreen;
            _fullscreenToggle.onValueChanged.AddListener(AudioManager.SetFullscreen);
        }

        if (_exitButton != null)
        {
            _exitButton.onClick.AddListener(ShowExitConfirm);
        }
    }

    private void OnSliderPointerDown(BaseEventData data)
    {
        var pointerData = data as PointerEventData;
        _dragStartMouseX = pointerData.position.x;
        _dragStartVolume = _lastAppliedValue;
        _musicVolumeSlider.SetValueWithoutNotify(_lastAppliedValue);
    }

    private void OnSliderDrag(BaseEventData data)
    {
        var pointerData = data as PointerEventData;
        float mouseDelta = pointerData.position.x - _dragStartMouseX;
        Canvas canvas = _musicVolumeSlider.GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.scaleFactor : 1f;
        float sliderPixelWidth = _musicVolumeSlider.GetComponent<RectTransform>().rect.width * scale;
        if (sliderPixelWidth < 1f) return;
        float valueDelta = mouseDelta / sliderPixelWidth;
        float newValue = Mathf.Clamp01(_dragStartVolume + valueDelta);
        _lastAppliedValue = newValue;
        _musicVolumeSlider.SetValueWithoutNotify(newValue);
        if (newValue > 0f)
            AudioManager.SetBGMEnabled(true);
        AudioManager.SetMusicVolume(newValue);
    }

    private void ShowExitConfirm()
    {
        if (_exitConfirmPanel != null)
        {
            _exitConfirmPanel.SetActive(true);
            if (_exitConfirmYesButton != null)
            {
                _exitConfirmYesButton.onClick.RemoveAllListeners();
                _exitConfirmYesButton.onClick.AddListener(() => { _exitConfirmPanel.SetActive(false); QuitGame(); });
            }
            if (_exitConfirmNoButton != null)
            {
                _exitConfirmNoButton.onClick.RemoveAllListeners();
                _exitConfirmNoButton.onClick.AddListener(() => _exitConfirmPanel.SetActive(false));
            }
            return;
        }
        QuitGame();
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ShowLobbyStatus(string msg)
    {
        if (_lobbyStatusText == null) return;

        if (_statusCoroutine != null)
            StopCoroutine(_statusCoroutine);

        _statusCoroutine = StartCoroutine(UIAnimationHelper.ShowTempText(_lobbyStatusText, msg, 3f));
    }

    private void PopulateRoomPlayers(List<string> playerNames)
    {
        _currentRoomPlayers.Clear();
        if (playerNames != null)
            _currentRoomPlayers.AddRange(playerNames);
        RefreshPlayerListUI();
    }

    private void RefreshPlayerListUI()
    {
        if (_roomPlayerPanel != null)
            _roomPlayerPanel.SetActive(_currentRoomPlayers.Count > 0);

        if (_roomPlayerListText != null)
        {
            if (_currentRoomPlayers.Count > 0)
            {
                var parts = new List<string>();
                for (int i = 0; i < _currentRoomPlayers.Count; i++)
                {
                    parts.Add($"{i + 1}. {_currentRoomPlayers[i]}");
                }
                _roomPlayerListText.text = "房间玩家: \n" + string.Join("\n", parts);
            }
            else
            {
                _roomPlayerListText.text = "";
            }
        }
    }

    private void UpdateStartButtonState()
    {
        if (_startGameButton != null)
            _startGameButton.interactable = _isHost && _currentRoomPlayers.Count >= 2;
    }

    private void OnPlayerJoined(int playerId, string playerName)
    {
        Debug.Log($"[Lobby] OnPlayerJoined: playerId={playerId}, playerName={playerName}, isHost={_isHost}, currentCount={_currentRoomPlayers.Count}, contains={_currentRoomPlayers.Contains(playerName)}");
        if (!_currentRoomPlayers.Contains(playerName))
        {
            _currentRoomPlayers.Add(playerName);
            RefreshPlayerListUI();
            UpdateStartButtonState();
            UpdateInRoomDisplay();
            if (_isHost && _currentRoomPlayers.Count >= 2)
                ShowLobbyStatus("对手已加入");
        }
    }

    private void OnPlayerLeft(int playerId, string playerName)
    {
        if (_currentRoomPlayers.Remove(playerName))
        {
            _playerReadyStatus.Remove(playerName);
            RefreshPlayerListUI();
            UpdateStartButtonState();
            UpdateInRoomDisplay();
            ShowLobbyStatus($"{playerName} 离开了房间");
        }
    }

    private void ClearRoomEntries()
    {
        foreach (var entry in _roomEntries)
        {
            if (entry.gameObject != null)
                Destroy(entry.gameObject);
        }
        _roomEntries.Clear();
    }

    private void OnRoomListReceived(List<RoomInfo> rooms)
    {
        int selected = _selectedRoomId;
        ResetSelection();
        ClearRoomEntries();
        DestroyStaleChildren();

        if (_roomPanel == null) return;

        CreateTableHeader();

        for (int i = 0; i < rooms.Count; i++)
        {
            CreateRoomTableRow(i, rooms[i]);
            if (rooms[i].roomId == selected) OnRoomEntryClicked(i);
        }
    }

    private void OnRoomUpdate(RoomInfo info)
    {
        if (info.roomId == _currentRoomId && info.playerNames != null)
        {
            _isHost = info.hostName == _client?.AccountName;
            PopulateRoomPlayers(info.playerNames);
            UpdateStartButtonState();
            UpdateInRoomDisplay();
        }

        for (int i = 0; i < _roomEntries.Count; i++)
        {
            var entry = _roomEntries[i];
            if (entry.roomId == info.roomId && entry.gameObject.activeSelf)
            {
                if (entry.nameText != null)
                    entry.nameText.text = info.roomName;

                if (entry.infoText != null)
                    entry.infoText.text = $"{info.hostName} | {info.playerCount}/{info.maxPlayers}人";
                break;
            }
        }
    }

    private void OnCreateRoomResult(RoomInfo info)
    {
        if (info != null)
        {
            Debug.Log($"[Lobby] 房间创建成功: {info.roomName}");
            ShowLobbyStatus("房间创建成功");
            ResetSelection();
            _currentRoomId = info.roomId;
            _isHost = true;
            _isHost = info.hostName == _client?.AccountName;
            PopulateRoomPlayers(info.playerNames);
            UpdateStartButtonState();
            UpdateInRoomDisplay();
            SwitchToRoomView();
            _client?.RequestRoomList();
        }
        else
        {
            Debug.Log("[Lobby] 房间创建失败");
            ShowLobbyStatus("房间创建失败");
        }
    }

    private void OnRejoinDetected(int roomId)
    {
        Debug.Log($"[Lobby] Rejoin detected for room {roomId}, skipping room view");
        _isRejoining = true;
    }

    private void OnJoinRoomResult(bool success, string msg, RoomInfo info)
    {
        if (success)
        {
            Debug.Log($"[Lobby] 加入房间成功: {info?.roomName}, isRejoining={_isRejoining}");
            ResetSelection();
            if (info != null)
            {
                _currentRoomId = info.roomId;
                string myName = _client?.AccountName ?? "";
                _isHost = info.hostName == myName;
            }

            if (_isRejoining)
            {
                _isRejoining = false;
                ShowLobbyStatus("正在重新加入对局...");
            }
            else
            {
                ShowLobbyStatus("加入房间成功");
                if (info != null)
                {
                    PopulateRoomPlayers(info.playerNames);
                    UpdateStartButtonState();
                }
                SwitchToRoomView();
                _client?.RequestRoomList();
            }
        }
        else
        {
            Debug.Log($"[Lobby] 加入失败: {msg}");
            ShowLobbyStatus(msg);
            _isRejoining = false;
        }
    }

    private void OnSpectateRoomResult(bool success, string msg, RoomInfo info)
    {
        if (success)
        {
            Debug.Log($"[Lobby] 观战中: {info?.roomName}");
            ShowLobbyStatus("正在观战中");
            _isHost = false;
            UpdateStartButtonState();
        }
        else
        {
            Debug.Log($"[Lobby] 观战失败: {msg}");
            ShowLobbyStatus(msg);
        }
    }

    private void OnStartGameClick()
    {
        _client?.RequestGameStart();
    }

    private void ShowReconnect(bool waiting) => ShowLobbyStatus(waiting ? "连接中断，正在重连…" : "已恢复连接");

    private void OnGameError(string msg)
    {
        ShowLobbyStatus(msg);
    }

    private void OnGameInitialDraw(InitialDrawInfo info)
    {
        AudioManager.PlayGameMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            var gc = _gamePage != null ? _gamePage.GetComponentInChildren<GameController>(true) : null;
            if (gc == null) gc = FindObjectOfType<GameController>(true);
            var gameCg = _gamePage != null ? UIHelper.GetOrAddCanvasGroup(_gamePage) : null;
            _transitionOverlay.ShowTransition(
                onComplete: () =>
                {
                },
                setupAction: () =>
                {
                    if (gc != null) gc.gameObject.SetActive(true);
                    if (gc != null) gc.ReceiveInitialDraw(info);
                    gameObject.SetActive(false);
                },
                targetPage: gameCg);
        }
        else
        {
            DoGameInitialDraw(info);
        }
    }

    private void DoGameInitialDraw(InitialDrawInfo info)
    {
        var gc = _gamePage != null ? _gamePage.GetComponentInChildren<GameController>() : null;
        if (gc == null)
            gc = FindObjectOfType<GameController>();

        if (gc != null)
        {
            gc.gameObject.SetActive(true);
            gameObject.SetActive(false);

            gc.ReceiveInitialDraw(info);
        }
        else
        {
            Debug.LogError("[Lobby] 未找到 GameController, 请在场景中确保游戏页面存在 GameController 组件");
        }
    }

    private void OnGameStartReceived(ClientGameState state)
    {
        AudioManager.PlayGameMusic(AudioManager.SwitchDelay);
        var gc = _gamePage != null ? _gamePage.GetComponentInChildren<GameController>() : null;
        if (gc == null)
            gc = FindObjectOfType<GameController>();

        if (gc != null)
        {
            gc.gameObject.SetActive(true);
            gc.HandleGameStart(state);
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("[Lobby] 未找到 GameController, 请在场景中确保游戏页面存在 GameController 组件");
        }
    }

    private void UpdateNicknameDisplay()
    {
        if (_nicknameText == null) return;
        string playerName = _loginController != null ? _loginController.PlayerName : "未知";
        _nicknameText.text = playerName;
    }

    public void OnNicknameTextClicked()
    {
        ShowChangeNameDialog();
    }

    private void ShowChangeNameDialog()
    {
        if (_changeNameDialogGo != null) return;
        if (_changeNameDialogPrefab == null) return;

        var canvas = GetComponentInChildren<Canvas>();
        if (canvas == null) return;

        _changeNameDialogGo = Instantiate(_changeNameDialogPrefab, canvas.transform);

        var input = _changeNameDialogGo.GetComponentInChildren<TMP_InputField>();
        if (input != null && _loginController != null)
            input.text = _loginController.PlayerName;

        var confirmBtn = _changeNameDialogGo.transform.Find("ConfirmButton")?.GetComponent<Button>();
        if (confirmBtn != null)
        {
            confirmBtn.onClick.AddListener(() =>
            {
                string newName = input != null ? input.text.Trim() : "";
                if (!string.IsNullOrEmpty(newName))
                {
                    _client?.ChangeName(newName);
                }
                CloseChangeNameDialog();
            });
        }

        var cancelBtn = _changeNameDialogGo.transform.Find("CancelButton")?.GetComponent<Button>();
        if (cancelBtn != null)
            cancelBtn.onClick.AddListener(CloseChangeNameDialog);

        var bgBtn = _changeNameDialogGo.GetComponent<Button>();
        if (bgBtn != null)
            bgBtn.onClick.AddListener(CloseChangeNameDialog);
    }

    private void CloseChangeNameDialog()
    {
        if (_changeNameDialogGo != null) Destroy(_changeNameDialogGo);
        _changeNameDialogGo = null;
    }

    private void OnNameChangeResult(bool success, string msg)
    {
        if (success)
        {
            UpdateNicknameDisplay();
            ShowLobbyStatus("昵称修改成功");
        }
        else
        {
            ShowLobbyStatus(msg);
        }
    }

    private void BindConfigSlotButton(Button btn, int index)
    {
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OnConfigSlotSelect(index));
    }

    private void OnConfigSelectClick()
    {
        if (_configSelectPanel == null) return;
        bool currentlyOpen = _configSelectPanel.activeSelf;
        _configSelectPanel.SetActive(!currentlyOpen);
        if (_configSelectPanel.activeSelf)
            RefreshConfigSlotLabels();
    }

    private void CloseConfigSelectPanel()
    {
        if (_configSelectPanel != null)
            _configSelectPanel.SetActive(false);
    }

    private void OnConfigSlotSelect(int slotIndex)
    {
        var configs = _client?.IronConfigs;
        if (configs == null || configs.Count <= slotIndex) return;
        var config = configs[slotIndex];

        if (config == null || string.IsNullOrEmpty(config.characterId))
        {
            ShowLobbyStatus($"栏位 {slotIndex + 1} 没有配置");
            return;
        }

        _activeConfigIndex = slotIndex;
        RefreshConfigButton();

        if (_configSelectPanel != null)
            _configSelectPanel.SetActive(false);

        _client?.SendConfigIndexSelect(slotIndex);

        ShowLobbyStatus($"已选择栏位 {slotIndex + 1} 的配置");
    }

    private void RefreshConfigButton()
    {
        var configs = _client?.IronConfigs;
        bool hasConfig = false;
        string displayName = "无配置";

        if (_activeConfigIndex >= 0 && configs != null && configs.Count > _activeConfigIndex)
        {
            var config = configs[_activeConfigIndex];
            if (config != null && !string.IsNullOrEmpty(config.characterId))
            {
                hasConfig = true;
                var def = CharacterLibrary.GetCharacter(config.characterId);
                displayName = def?.characterName ?? config.characterId;
            }
        }

        if (_configSelectButtonLabel != null)
            _configSelectButtonLabel.text = hasConfig
                ? $"当前配置\n{displayName}"
                : "选择配置";

        UpdateAvatarDisplay();
    }

    private void UpdateAvatarDisplay()
    {
        if (_playerAvatarImage == null) return;

        string characterId = null;
        var configs = _client?.IronConfigs;
        if (_activeConfigIndex >= 0 && configs != null && configs.Count > _activeConfigIndex)
        {
            var config = configs[_activeConfigIndex];
            if (config != null)
                characterId = config.characterId;
        }

        if (!string.IsNullOrEmpty(characterId))
        {
            var sprite = CharacterLibrary.LoadPortraitSprite(characterId);
            if (sprite != null)
            {
                _playerAvatarImage.sprite = sprite;
                _playerAvatarImage.preserveAspect = true;
                _playerAvatarImage.enabled = true;
                return;
            }
        }

        _playerAvatarImage.enabled = false;
    }

    private void RefreshConfigSlotLabels()
    {
        var configs = _client?.IronConfigs;
        SetConfigSlotLabel(_configSlotLabel0, 0, configs);
        SetConfigSlotLabel(_configSlotLabel1, 1, configs);
        SetConfigSlotLabel(_configSlotLabel2, 2, configs);
        SetConfigSlotLabel(_configSlotLabel3, 3, configs);
    }

    private void SetConfigSlotLabel(TMP_Text label, int index, List<IronConfig> configs)
    {
        if (label == null) return;
        var config = configs != null && configs.Count > index ? configs[index] : null;
        bool hasConfig = config != null && !string.IsNullOrEmpty(config.characterId);
        if (hasConfig)
        {
            var def = CharacterLibrary.GetCharacter(config.characterId);
            label.text = $"栏位 {index + 1}\n{def?.characterName ?? config.characterId}";
        }
        else
        {
            label.text = $"栏位 {index + 1}: 空";
        }
    }

    private void OnIronConfigsDataReceived(IronConfigsData data)
    {
        if (data?.configs == null) return;
        RefreshConfigButton();
    }

    private void SwitchToLobbyView()
    {
        StopPanelSlide();

        if (_entryPanel != null) _entryPanel.SetActive(false);

        if (_outPanelRt != null && _inPanelRt != null && _panelContainerRt != null)
        {
            _panelSlideCoroutine = StartCoroutine(SlideToLobbyView());
        }
        else
        {
            if (_panel1 != null) _panel1.SetActive(true);
            if (_panel2 != null) _panel2.SetActive(false);
            if (_roomListPanel != null) _roomListPanel.SetActive(true);
            if (_inRoomPanel != null) _inRoomPanel.SetActive(false);
        }

        _isReady = false;
        _playerReadyStatus.Clear();
        _currentRoomPlayers.Clear();
        _currentRoomId = -1;
        _isHost = false;
        if (_roomPlayerPanel != null) _roomPlayerPanel.SetActive(false);
        UpdateStartButtonState();
        UpdateReadyButtonText();
    }

    private void SwitchToRoomView()
    {
        StopPanelSlide();

        if (_outPanelRt != null && _inPanelRt != null && _panelContainerRt != null)
        {
            _panelSlideCoroutine = StartCoroutine(SlideToRoomView());
        }
        else
        {
            if (_panel1 != null) _panel1.SetActive(false);
            if (_panel2 != null) _panel2.SetActive(true);
            if (_roomListPanel != null) _roomListPanel.SetActive(false);
            if (_inRoomPanel != null) _inRoomPanel.SetActive(true);
        }

        _isReady = false;
        _playerReadyStatus.Clear();
        UpdateReadyButtonText();
        UpdateInRoomDisplay();
    }

    private void InitPanelContainer()
    {
        _outPanelRt = _panel1 != null ? _panel1.GetComponent<RectTransform>() : null;
        _inPanelRt = _panel2 != null ? _panel2.GetComponent<RectTransform>() : null;
        _panelContainerRt = _outPanelRt != null ? _outPanelRt.parent as RectTransform : null;
        _panelSlideCoroutine = null;
        _entryPanelRt = _entryPanel != null ? _entryPanel.GetComponent<RectTransform>() : null;

        if (_entryPanelRt != null)
        {
            float slideDist = _panelContainerRt != null ? _panelContainerRt.rect.width : 1920f;
            _entryPanelRt.anchoredPosition = Vector2.zero;
            if (_entryPanel != null) _entryPanel.SetActive(true);
            if (_panel1 != null) _panel1.SetActive(false);
            if (_panel2 != null) _panel2.SetActive(false);
            if (_outPanelRt != null) _outPanelRt.anchoredPosition = new Vector2(slideDist, 0f);
            if (_inPanelRt != null) _inPanelRt.anchoredPosition = new Vector2(slideDist * 2f, 0f);
        }
        else
        {
            if (_outPanelRt != null)
                _outPanelRt.anchoredPosition = Vector2.zero;

            if (_inPanelRt != null)
            {
                float slideDist = _panelContainerRt != null ? _panelContainerRt.rect.width : 1920f;
                _inPanelRt.anchoredPosition = new Vector2(slideDist, 0f);
                if (_panel2 != null) _panel2.SetActive(false);
            }
        }
    }

    private void StopPanelSlide()
    {
        if (_panelSlideCoroutine != null)
        {
            StopCoroutine(_panelSlideCoroutine);
            _panelSlideCoroutine = null;
        }
    }

    private IEnumerator SlideToRoomView()
    {
        float slideDist = _panelContainerRt.rect.width;

        if (_panel1 != null) _panel1.SetActive(true);
        if (_panel2 != null) _panel2.SetActive(true);
        if (_roomListPanel != null) _roomListPanel.SetActive(true);
        if (_inRoomPanel != null) _inRoomPanel.SetActive(true);

        _outPanelRt.anchoredPosition = Vector2.zero;
        _inPanelRt.anchoredPosition = new Vector2(-slideDist, 0f);

        Vector2 outStart = Vector2.zero;
        Vector2 outEnd = new Vector2(slideDist, 0f);
        Vector2 inStart = new Vector2(-slideDist, 0f);
        Vector2 inEnd = Vector2.zero;

        float elapsed = 0f;
        while (elapsed < _panelSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _panelSlideDuration));
            _outPanelRt.anchoredPosition = Vector2.Lerp(outStart, outEnd, t);
            _inPanelRt.anchoredPosition = Vector2.Lerp(inStart, inEnd, t);
            yield return null;
        }

        _outPanelRt.anchoredPosition = outEnd;
        _inPanelRt.anchoredPosition = inEnd;

        if (_panel1 != null) _panel1.SetActive(false);
        if (_roomListPanel != null) _roomListPanel.SetActive(false);
        _panelSlideCoroutine = null;
    }

    private IEnumerator SlideToLobbyView()
    {
        float slideDist = _panelContainerRt.rect.width;

        if (_panel1 != null) _panel1.SetActive(true);
        if (_panel2 != null) _panel2.SetActive(true);
        if (_roomListPanel != null) _roomListPanel.SetActive(true);
        if (_inRoomPanel != null) _inRoomPanel.SetActive(true);

        _inPanelRt.anchoredPosition = Vector2.zero;
        _outPanelRt.anchoredPosition = new Vector2(-slideDist, 0f);

        Vector2 inStart = Vector2.zero;
        Vector2 inEnd = new Vector2(slideDist, 0f);
        Vector2 outStart = new Vector2(-slideDist, 0f);
        Vector2 outEnd = Vector2.zero;

        float elapsed = 0f;
        while (elapsed < _panelSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _panelSlideDuration));
            _inPanelRt.anchoredPosition = Vector2.Lerp(inStart, inEnd, t);
            _outPanelRt.anchoredPosition = Vector2.Lerp(outStart, outEnd, t);
            yield return null;
        }

        _inPanelRt.anchoredPosition = inEnd;
        _outPanelRt.anchoredPosition = outEnd;

        if (_panel2 != null) _panel2.SetActive(false);
        if (_inRoomPanel != null) _inRoomPanel.SetActive(false);
        _panelSlideCoroutine = null;
    }

    private void UpdateInRoomDisplay()
    {
        string myName = _client?.AccountName ?? "";

        string p1 = _currentRoomPlayers.Count > 0 ? _currentRoomPlayers[0] : "";
        string p2 = _currentRoomPlayers.Count > 1 ? _currentRoomPlayers[1] : "";

        if (_player1IdText != null)
            _player1IdText.text = string.IsNullOrEmpty(p1) ? "" : p1;
        if (_player2IdText != null)
            _player2IdText.text = string.IsNullOrEmpty(p2) ? "等待加入..." : p2;

        if (_player1ReadyText != null)
        {
            bool p1Ready = !string.IsNullOrEmpty(p1) && _playerReadyStatus.TryGetValue(p1, out bool r1) && r1;
            _player1ReadyText.text = string.IsNullOrEmpty(p1) ? "" : (p1Ready ? "准备就绪" : "未准备");
        }
        if (_player2ReadyText != null)
        {
            bool p2Ready = !string.IsNullOrEmpty(p2) && _playerReadyStatus.TryGetValue(p2, out bool r2) && r2;
            _player2ReadyText.text = string.IsNullOrEmpty(p2) ? "" : (p2Ready ? "准备就绪" : "未准备");
        }
    }

    private void OnReadyClick()
    {
        _isReady = !_isReady;
        if (_isReady)
            _client?.SendReady();
        else
            _client?.SendUnready();
        UpdateReadyButtonText();
    }

    private void UpdateReadyButtonText()
    {
        if (_readyButtonText != null)
            _readyButtonText.text = _isReady ? "取消准备" : "准备";
    }

    private void OnLeaveRoomClick()
    {
        _client?.LeaveRoom();
        SwitchToLobbyView();
        _client?.RequestRoomList();
    }

    private void OnReadyStatusUpdate(Dictionary<string, bool> status)
    {
        _playerReadyStatus = status ?? new Dictionary<string, bool>();

        string myName = _client?.AccountName ?? "";
        if (_playerReadyStatus.TryGetValue(myName, out bool myReady))
            _isReady = myReady;
        else
            _isReady = false;

        UpdateReadyButtonText();
        UpdateInRoomDisplay();
    }
}
