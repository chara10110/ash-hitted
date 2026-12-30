using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System;

[RequireComponent(typeof(LoginController))]
public class StartPageController : MonoBehaviour
{
    private LoginController _loginController;

    [Header("提示文字")]
    [SerializeField] private TMP_Text _hintText;

    [Header("设置面板(展开/收起)")]
    [SerializeField] private Button _settingsButton;
    [SerializeField] private RectTransform _settingsPanel;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private Toggle _fullscreenToggle;
    [SerializeField] private Button _exitButton;
    [SerializeField] private Button _settingsCloseButton;
    [SerializeField] private float _expandDuration = 0.25f;
    [SerializeField] private GameObject _codexPage;

    [Header("退出确认")]
    [SerializeField] private GameObject _exitConfirmPanel;
    [SerializeField] private Button _exitConfirmYesButton;
    [SerializeField] private Button _exitConfirmNoButton;

    private float _lastAppliedValue;
    private float _dragStartMouseX;
    private float _dragStartVolume;

    [Header("更多选项面板(展开/收起)")]
    [SerializeField] private Button _moreOptionsButton;
    [SerializeField] private RectTransform _moreOptionsPanel;
    private float _moreOptionsPanelDefaultHeight;
    private bool _moreOptionsOpen;
    private Coroutine _moreOptionsCoroutine;

    [Header("网络设置弹窗")]
    [SerializeField] private Button _networkButton;
    [SerializeField] private GameObject _networkPopup;
    [SerializeField] private TMP_InputField _ipInput;
    [SerializeField] private TMP_InputField _portInput;
    [SerializeField] private Button _networkSaveButton;
    [SerializeField] private Button _networkCloseButton;
    [SerializeField] private TMP_Text _networkStatusText;
    [SerializeField] private Button _arrowButton;
    [SerializeField] private GameObject _ipDropdownPanel;
    [SerializeField] private GameObject _ipRowPrefab;

    [Header("注册弹窗")]
    [SerializeField] private Button _registerButton;
    [SerializeField] private GameObject _registerPopup;
    [SerializeField] private TMP_InputField _registerAccountInput;
    [SerializeField] private TMP_InputField _registerNameInput;
    [SerializeField] private TMP_InputField _registerPasswordInput;
    [SerializeField] private Button _registerSaveButton;
    [SerializeField] private Button _registerCloseButton;
    [SerializeField] private TMP_Text _registerStatusText;

    [Header("登录弹窗")]
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPopup;
    [SerializeField] private TMP_InputField _loginAccountInput;
    [SerializeField] private TMP_InputField _loginPasswordInput;
    [SerializeField] private Button _loginSaveButton;
    [SerializeField] private Button _loginCloseButton;
    [SerializeField] private TMP_Text _loginStatusText;
    [SerializeField] private Button _loginToRegisterButton;

    [Header("自动更新")]
    [SerializeField] private string _updateVersionUrl = "https://raw.githubusercontent.com/chara10110/b001-update/main/version.json";
    [SerializeField] private GameObject _updatePopup;
    [SerializeField] private TMP_Text _updateStatusText;
    [SerializeField] private Button _updateDownloadButton;
    [SerializeField] private Button _updateInstallButton;
    [SerializeField] private Button _updateSkipButton;
    private AutoUpdater _autoUpdater;
    private VersionCheckResult _pendingUpdate;
    private string _downloadedFilePath;

    [Header("过渡页面")]
    [SerializeField] private TransitionOverlay _transitionOverlay;

    [Header("下一页面")]
    [SerializeField] private GameObject _nextPage;

    [Header("启动序列(封面渐入)")]
    [SerializeField] private Graphic _titleImage;
    [SerializeField] private CanvasGroup _backgroundGroup;
    [SerializeField] private CanvasGroup _uiGroup;
    [SerializeField] private float _titleFadeDuration = 1.2f;
    [SerializeField] private float _bgDelay = 0.6f;
    [SerializeField] private float _bgFadeDuration = 1.5f;
    [SerializeField] private float _uiDelay = 0.4f;
    [SerializeField] private float _uiFadeDuration = 0.8f;

    private bool _connectionFailed;
    private bool _authFailed;
    private bool _isCheckingUpdate;
    private string _savedIp = "175.27.167.249";
    private int _savedPort = 8888;
    private string _savedAccount = "";
    private string _savedPassword = "";
    private bool _isAutoLogin;
    private string _pendingRegisterAccount;
    private string _pendingRegisterPassword;
    private GameObject _activePopup;

    private const string SavedIPsKey = "SavedIPs";
    private static readonly string[] DefaultIPs = { "175.27.167.249", "127.0.0.1" };

    private void Awake()
    {
        Application.targetFrameRate = 120;
        _loginController = GetComponent<LoginController>();
        _autoUpdater = gameObject.AddComponent<AutoUpdater>();
    }

    private void Start()
    {
        ShowStartPage();
        ActivateAllCanvases();
        BindSettingsButton();
        BindMoreOptionsButton();
        BindNetworkPopup();
        BindRegisterPopup();
        BindLoginPopup();
        BindUpdatePopup();
        BindBackgroundClick();

        _settingsPanel.gameObject.SetActive(false);

        if (_moreOptionsPanel != null)
        {
            _moreOptionsPanelDefaultHeight = _moreOptionsPanel.sizeDelta.y;
            _moreOptionsPanel.gameObject.SetActive(false);
            _moreOptionsPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
        }

        HidePopup(_networkPopup);
        HidePopup(_registerPopup);
        HidePopup(_loginPopup);
        HidePopup(_updatePopup);

        _savedIp = PlayerPrefs.GetString("ServerIP", _savedIp);
        _savedPort = PlayerPrefs.GetInt("ServerPort", _savedPort);
        if (_ipInput != null) _ipInput.text = _savedIp;
        if (_portInput != null) _portInput.text = _savedPort.ToString();

        if (_arrowButton != null)
            _arrowButton.onClick.AddListener(ToggleIpDropdown);
        if (_ipDropdownPanel != null)
            _ipDropdownPanel.SetActive(false);

        EnsureDefaultIPs();

        _savedAccount = PlayerPrefs.GetString("LastAccount", "");
        _savedPassword = PlayerPrefs.GetString("LastPassword", "");

        if (_nextPage != null) _nextPage.SetActive(false);

        UpdateHintText();

        if (!string.IsNullOrEmpty(_savedAccount) && !string.IsNullOrEmpty(_savedPassword))
        {
            StartCoroutine(AutoLoginRoutine());
        }

        _loginController.OnKickedIdle += HandleKickedIdle;

        StartCoroutine(CheckUpdateRoutine());
    }

    private void ShowStartPage()
    {
        _isCheckingUpdate = true;

        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 1f;
        gameObject.SetActive(true);

        if (_titleImage != null)
        {
            var c = _titleImage.color;
            c.a = 0f;
            _titleImage.color = c;
            _titleImage.raycastTarget = false;
        }
        if (_backgroundGroup != null)
        {
            _backgroundGroup.alpha = 0f;
            _backgroundGroup.blocksRaycasts = false;
        }
        if (_uiGroup != null)
        {
            _uiGroup.alpha = 0f;
            _uiGroup.blocksRaycasts = false;
        }

        StartCoroutine(StartupSequenceRoutine());
    }

    private IEnumerator StartupSequenceRoutine()
    {
        if (_titleImage != null)
            yield return StartCoroutine(FadeInGraphic(_titleImage, _titleFadeDuration));

        yield return new WaitForSeconds(_bgDelay);

        AudioManager.PlayLoginMusic();
        if (_backgroundGroup != null)
        {
            _backgroundGroup.alpha = 0f;
            _backgroundGroup.gameObject.SetActive(true);
            StartCoroutine(UIAnimationHelper.FadeIn(_backgroundGroup, _bgFadeDuration));
        }

        yield return new WaitForSeconds(_bgFadeDuration + _uiDelay);

        if (_uiGroup != null)
        {
            _uiGroup.alpha = 0f;
            _uiGroup.gameObject.SetActive(true);
            _uiGroup.blocksRaycasts = !_isCheckingUpdate;
            yield return UIAnimationHelper.FadeIn(_uiGroup, _uiFadeDuration);
        }

        if (_isCheckingUpdate)
            UpdateHintText();
    }

    private IEnumerator FadeInGraphic(Graphic graphic, float duration)
    {
        float elapsed = 0f;
        Color c = graphic.color;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            c.a = Mathf.Lerp(0f, 1f, t);
            graphic.color = c;
            yield return null;
        }
        c.a = 1f;
        graphic.color = c;
    }

    private void ActivateAllCanvases()
    {
        var canvases = GetComponentsInChildren<Canvas>(true);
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
    }

    private void BindSettingsButton()
    {
        if (_settingsButton == null || _settingsPanel == null) return;
        _settingsButton.onClick.AddListener(AudioManager.PlayButtonClick);
        _settingsButton.onClick.AddListener(ToggleSettings);
        BindSettingsToggles();

        if (_settingsCloseButton != null)
            _settingsCloseButton.onClick.AddListener(CloseSettings);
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

    private void BindMoreOptionsButton()
    {
        if (_moreOptionsButton == null || _moreOptionsPanel == null) return;
        _moreOptionsButton.onClick.AddListener(AudioManager.PlayButtonClick);
        _moreOptionsButton.onClick.AddListener(ToggleMoreOptions);
    }

    private void ToggleMoreOptions()
    {
        _moreOptionsOpen = !_moreOptionsOpen;

        if (_moreOptionsCoroutine != null)
            StopCoroutine(_moreOptionsCoroutine);

        if (_moreOptionsOpen)
        {
            _moreOptionsPanel.gameObject.SetActive(true);
            _moreOptionsCoroutine = StartCoroutine(UIAnimationHelper.ExpandPanel(_moreOptionsPanel, 0f, _moreOptionsPanelDefaultHeight, _expandDuration));
        }
        else
        {
            _moreOptionsCoroutine = StartCoroutine(UIAnimationHelper.ExpandPanel(_moreOptionsPanel, _moreOptionsPanelDefaultHeight, 0f, _expandDuration, () =>
            {
                _moreOptionsPanel.gameObject.SetActive(false);
            }));
        }
    }

    private void BindNetworkPopup()
    {
        if (_networkButton != null)
            _networkButton.onClick.AddListener(() => ShowPopup(_networkPopup));

        if (_networkSaveButton != null)
            _networkSaveButton.onClick.AddListener(OnNetworkSave);

        if (_networkCloseButton != null)
            _networkCloseButton.onClick.AddListener(() => HidePopup(_networkPopup));
    }

    private void OnNetworkSave()
    {
        string ip = _ipInput != null ? _ipInput.text.Trim() : "127.0.0.1";

        if (!IsValidIPAddress(ip))
        {
            ShowNetworkStatus("IP 格式无效");
            return;
        }

        int port = 8888;
        if (_portInput != null && !int.TryParse(_portInput.text.Trim(), out port))
            port = 8888;

        _savedIp = ip;
        _savedPort = port;

        PlayerPrefs.SetString("ServerIP", ip);
        PlayerPrefs.SetInt("ServerPort", port);
        AddSavedIP(ip);
        CloseIpDropdown();

        HidePopup(_networkPopup);

        ShowNetworkStatus("正在连接...");

        if (_loginController.IsConnected)
            _loginController.Client.Disconnect();

        _loginController.ConnectToServer(ip, port);

        StartCoroutine(WaitForConnectionAndAutoLogin(ip, port));
    }

    private IEnumerator WaitForConnection(string ip, int port)
    {
        float timeout = 0f;
        while (!_loginController.IsConnected && _loginController.Client.Connecting && timeout < 5f)
        {
            yield return new WaitForSeconds(0.2f);
            timeout += 0.2f;
        }

        if (_loginController.IsConnected)
        {
            ShowNetworkStatus("已连接");
            _connectionFailed = false;
            UpdateHintText();
        }
        else
        {
            ShowNetworkStatus("连接失败");
            _connectionFailed = true;
            UpdateHintText();
        }
    }

    private void BindRegisterPopup()
    {
        if (_registerButton != null)
            _registerButton.onClick.AddListener(OpenRegisterPopup);

        if (_registerSaveButton != null)
            _registerSaveButton.onClick.AddListener(OnRegisterSave);

        if (_registerCloseButton != null)
            _registerCloseButton.onClick.AddListener(() => HidePopup(_registerPopup));
    }

    private void OpenRegisterPopup()
    {
        ShowPopup(_registerPopup);
    }

    private void OnRegisterSave()
    {
        string account = _registerAccountInput != null ? _registerAccountInput.text.Trim() : "";
        string name = _registerNameInput != null ? _registerNameInput.text.Trim() : "";
        string password = _registerPasswordInput != null ? _registerPasswordInput.text.Trim() : "";

        if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
        {
            ShowRegisterStatus("请输入账号和密码");
            return;
        }

        if (!_loginController.IsConnected)
        {
            ShowRegisterStatus("请先连接服务器");
            return;
        }

        ShowRegisterStatus("正在注册...");
        SetRegisterInputInteractable(false);

        _pendingRegisterAccount = account;
        _pendingRegisterPassword = password;

        _loginController.OnRegisterResult -= HandleRegisterResult;
        _loginController.OnRegisterResult += HandleRegisterResult;

        _loginController.RegisterAccount(account, password, name);
    }

    private void HandleRegisterResult(bool success, string msg, string name)
    {
        _loginController.OnRegisterResult -= HandleRegisterResult;

        if (success)
        {
            ShowRegisterStatus("注册成功，正在登录...");
            HidePopup(_registerPopup);
            SetRegisterInputInteractable(true);

            _savedAccount = _pendingRegisterAccount;
            _savedPassword = _pendingRegisterPassword;

            _loginController.OnAuthResult -= HandleAuthResult;
            _loginController.OnAuthResult += HandleAuthResult;
            _loginController.LoginAccount(_pendingRegisterAccount, _pendingRegisterPassword);
        }
        else
        {
            ShowRegisterStatus(msg);
            SetRegisterInputInteractable(true);
        }
    }

    private void SetRegisterInputInteractable(bool interactable)
    {
        if (_registerAccountInput != null) _registerAccountInput.interactable = interactable;
        if (_registerNameInput != null) _registerNameInput.interactable = interactable;
        if (_registerPasswordInput != null) _registerPasswordInput.interactable = interactable;
        if (_registerSaveButton != null) _registerSaveButton.interactable = interactable;
    }

    private void BindLoginPopup()
    {
        if (_loginButton != null)
            _loginButton.onClick.AddListener(OpenLoginPopup);

        if (_loginSaveButton != null)
            _loginSaveButton.onClick.AddListener(OnLoginSave);

        if (_loginCloseButton != null)
            _loginCloseButton.onClick.AddListener(() => HidePopup(_loginPopup));

        if (_loginToRegisterButton != null)
            _loginToRegisterButton.onClick.AddListener(OnLoginToRegister);
    }

    private void OnLoginToRegister()
    {
        HidePopup(_loginPopup);
        ShowPopup(_registerPopup);
    }

    private void OpenLoginPopup()
    {
        if (_loginAccountInput != null) _loginAccountInput.text = _savedAccount;
        if (_loginPasswordInput != null) _loginPasswordInput.text = _savedPassword;
        ShowPopup(_loginPopup);
    }

    private void OnLoginSave()
    {
        string account = _loginAccountInput != null ? _loginAccountInput.text.Trim() : "";
        string password = _loginPasswordInput != null ? _loginPasswordInput.text.Trim() : "";

        if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
        {
            ShowLoginStatus("请输入完整信息");
            return;
        }

        _savedAccount = account;
        _savedPassword = password;

        if (!_loginController.IsConnected)
        {
            ShowLoginStatus("请先连接服务器");
            _authFailed = true;
            UpdateHintText();
            return;
        }

        HidePopup(_loginPopup);
        ShowLoginStatus("正在验证...");

        _loginController.OnAuthResult -= HandleAuthResult;
        _loginController.OnAuthResult += HandleAuthResult;

        _loginController.LoginAccount(account, password);
    }

    private void HandleAuthResult(bool success, string msg)
    {
        _loginController.OnAuthResult -= HandleAuthResult;

        if (success)
        {
            ShowLoginStatus("登录成功");
            _authFailed = false;
            PlayerPrefs.SetString("LastAccount", _savedAccount);
            PlayerPrefs.SetString("LastPassword", _savedPassword);
            PlayerPrefs.Save();

            if (_isAutoLogin)
            {
                _isAutoLogin = false;
                if (_hintText != null)
                    _hintText.text = $"欢迎回来,{_loginController.PlayerName}";
                return;
            }
        }
        else
        {
            ShowLoginStatus(msg);
            _authFailed = true;
        }
        UpdateHintText();
    }

    private void BindBackgroundClick()
    {
        var canvas = GetComponentInChildren<Canvas>();
        if (canvas == null) return;

        var bgGo = new GameObject("BgClick", typeof(RectTransform), typeof(Image), typeof(Button));
        bgGo.transform.SetParent(canvas.transform, false);

        var rt = bgGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = bgGo.GetComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = true;

        var btn = bgGo.GetComponent<Button>();
        btn.onClick.AddListener(OnBackgroundClick);

        if (_titleImage != null) _titleImage.raycastTarget = false;
        if (_hintText != null) _hintText.raycastTarget = false;
        if (_backgroundGroup != null) _backgroundGroup.blocksRaycasts = false;

        bgGo.transform.SetAsFirstSibling();
    }

    private void OnBackgroundClick()
    {
        if (_isCheckingUpdate) return;

        if (_loginController.IsConnected && _loginController.IsLoggedIn)
        {
            ProceedToNextPage();
        }
        else
        {
            if (!_loginController.IsConnected)
            {
                if (_loginController.Client.Connecting) return;
                _connectionFailed = true;
                ShowNetworkStatus("正在重新连接…");
                _loginController.ConnectToServer(_savedIp, _savedPort);
                StartCoroutine(WaitForConnectionAndAutoLogin(_savedIp, _savedPort));
            }
            else if (!_loginController.IsLoggedIn)
            {
                _authFailed = true;
                ShowLoginStatus("未登录");
            }
            UpdateHintText();
        }
    }

    private void ProceedToNextPage()
    {
        AudioManager.PlayMainMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            var mainPageCtrl = _nextPage != null ? _nextPage.GetComponent<MainPageController>() : null;
            var mainPageCg = _nextPage != null ? UIHelper.GetOrAddCanvasGroup(_nextPage) : null;
            _transitionOverlay.ShowTransition(
                onComplete: () =>
                {
                },
                setupAction: () =>
                {
                    if (_nextPage != null)
                    {
                        MainPageController.SetSharedClient(_loginController != null ? _loginController.Client : null);
                        _nextPage.SetActive(true);
                    }
                    var canvas = GetComponentInChildren<Canvas>();
                    if (canvas != null) canvas.gameObject.SetActive(false);
                },
                targetPage: mainPageCg,
                renderTasks: new System.Collections.Generic.List<TransitionOverlay.RenderTask>
                {
                    new TransitionOverlay.RenderTask { Name = "主页面就绪", IsComplete = () => mainPageCtrl != null && mainPageCtrl.IsReady }
                });
        }
        else
        {
            DoProceedToNextPage();
        }
    }

    private void DoProceedToNextPage()
    {
        if (_nextPage != null)
        {
            AudioManager.PlayLobbyEnterSFX();
            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("[StartPage] _nextPage 未赋值! 请在 Inspector 中将主页面拖入 StartPageController 的 Next Page 字段");
            ShowLoginStatus("系统错误: 缺少主页面, 请检查场景设置");
            if (_hintText != null) _hintText.text = "请在Inspector设置 Next Page";
        }
    }

    private void UpdateHintText()
    {
        if (_hintText == null) return;

        if (_isCheckingUpdate)
        {
            _hintText.text = "检查更新中";
        }
        else if (_connectionFailed || _authFailed)
        {
            _hintText.text = _connectionFailed ? "连接失败，点击重试" : "请登录或注册";
        }
        else
        {
            _hintText.text = "点击任意位置继续";
        }
    }

    private IEnumerator AutoLoginRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        if (string.IsNullOrEmpty(_savedAccount) || string.IsNullOrEmpty(_savedPassword))
            yield break;

        _isAutoLogin = true;

        ShowNetworkStatus("正在连接...");
        _loginController.ConnectToServer(_savedIp, _savedPort);
        yield return StartCoroutine(WaitForConnection(_savedIp, _savedPort));

        if (!_loginController.IsConnected)
        {
            _isAutoLogin = false;
            yield break;
        }

        _loginController.OnAuthResult -= HandleAuthResult;
        _loginController.OnAuthResult += HandleAuthResult;
        _loginController.LoginAccount(_savedAccount, _savedPassword);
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

    private void ShowNetworkStatus(string text)
    {
        if (_networkStatusText != null)
            _networkStatusText.text = text;
    }

    private void ShowRegisterStatus(string text)
    {
        if (_registerStatusText != null)
            _registerStatusText.text = text;
    }

    private void ShowLoginStatus(string text)
    {
        if (_loginStatusText != null)
            _loginStatusText.text = text;
    }

    private IEnumerator WaitForConnectionAndAutoLogin(string ip, int port)
    {
        yield return StartCoroutine(WaitForConnection(ip, port));

        if (_loginController.IsConnected && !string.IsNullOrEmpty(_savedAccount) && !string.IsNullOrEmpty(_savedPassword))
        {
            ShowLoginStatus("自动登录中...");
            _loginController.OnAuthResult -= HandleAuthResult;
            _loginController.OnAuthResult += HandleAuthResult;
            _loginController.LoginAccount(_savedAccount, _savedPassword);
        }
    }

    private void ToggleIpDropdown()
    {
        if (_ipDropdownPanel == null) return;
        if (_ipDropdownPanel.activeSelf)
            CloseIpDropdown();
        else
            OpenIpDropdown();
    }

    private void OpenIpDropdown()
    {
        if (_ipDropdownPanel == null) return;
        PopulateIpDropdown();
        _ipDropdownPanel.SetActive(true);
    }

    private void CloseIpDropdown()
    {
        if (_ipDropdownPanel != null)
            _ipDropdownPanel.SetActive(false);
    }

    private void PopulateIpDropdown()
    {
        foreach (Transform child in _ipDropdownPanel.transform)
            Destroy(child.gameObject);

        if (_ipRowPrefab == null)
        {
            Debug.Log("[StartPage] _ipRowPrefab is null");
            return;
        }

        string[] ips = GetSavedIPs();
        foreach (string ip in ips)
        {
            if (string.IsNullOrEmpty(ip)) continue;
            string capturedIp = ip;

            var rowGo = Instantiate(_ipRowPrefab, _ipDropdownPanel.transform);
            rowGo.name = "IPRow_" + ip;

            var selectBtn = rowGo.transform.Find("SelectBtn");
            if (selectBtn != null)
            {
                var btn = selectBtn.GetComponent<Button>();
                if (btn != null) btn.onClick.AddListener(() => OnIpSelected(capturedIp));

                var txtTf = selectBtn.Find("Text");
                if (txtTf != null)
                {
                    var txt = txtTf.GetComponent<TMP_Text>();
                    if (txt != null) txt.text = ip;
                }
            }

            var deleteBtn = rowGo.transform.Find("DeleteBtn");
            if (deleteBtn != null)
            {
                var delBtn = deleteBtn.GetComponent<Button>();
                if (delBtn != null) delBtn.onClick.AddListener(() => OnIpDelete(capturedIp));
            }
        }
    }

    private void OnIpSelected(string ip)
    {
        if (_ipInput != null) _ipInput.text = ip;
        CloseIpDropdown();
    }

    private void OnIpDelete(string ip)
    {
        RemoveSavedIP(ip);
        PopulateIpDropdown();
        string[] remaining = GetSavedIPs();
        if (remaining.Length == 0)
        {
            EnsureDefaultIPs();
            PopulateIpDropdown();
        }
    }

    private void RemoveSavedIP(string ip)
    {
        string[] existing = GetSavedIPs();
        var list = new System.Collections.Generic.List<string>();
        foreach (string s in existing)
        {
            if (!string.IsNullOrEmpty(s) && s != ip)
                list.Add(s);
        }
        PlayerPrefs.SetString(SavedIPsKey, string.Join("|", list));
        PlayerPrefs.Save();
    }

    private bool IsValidIPAddress(string ip)
    {
        if (string.IsNullOrEmpty(ip)) return false;
        System.Net.IPAddress addr;
        return System.Net.IPAddress.TryParse(ip, out addr);
    }

    private string[] GetSavedIPs()
    {
        string saved = PlayerPrefs.GetString(SavedIPsKey, "");
        if (string.IsNullOrEmpty(saved))
            return DefaultIPs;
        return saved.Split('|');
    }

    private void AddSavedIP(string ip)
    {
        string[] existing = GetSavedIPs();
        var list = new System.Collections.Generic.List<string>();
        list.Add(ip);
        foreach (string s in existing)
        {
            if (!string.IsNullOrEmpty(s) && s != ip)
                list.Add(s);
        }
        PlayerPrefs.SetString(SavedIPsKey, string.Join("|", list));
        PlayerPrefs.Save();
    }

    private void EnsureDefaultIPs()
    {
        if (!PlayerPrefs.HasKey(SavedIPsKey))
            PlayerPrefs.SetString(SavedIPsKey, string.Join("|", DefaultIPs));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (_loginPopup != null && _loginPopup.activeInHierarchy) OnLoginSave();
            else if (_registerPopup != null && _registerPopup.activeInHierarchy) OnRegisterSave();
        }
        if (_ipDropdownPanel != null && _ipDropdownPanel.activeSelf && Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = RenderTextureAdapterManager.GetMousePosition();
            bool insidePanel = RectTransformUtility.RectangleContainsScreenPoint(
                _ipDropdownPanel.GetComponent<RectTransform>(), mousePos);
            bool insideArrow = _arrowButton != null && RectTransformUtility.RectangleContainsScreenPoint(
                _arrowButton.GetComponent<RectTransform>(), mousePos);
            if (!insidePanel && !insideArrow)
                CloseIpDropdown();
        }
    }

    private void OnDestroy()
    {
        if (_moreOptionsCoroutine != null) { StopCoroutine(_moreOptionsCoroutine); _moreOptionsCoroutine = null; }
        if (_loginController != null)
        {
            _loginController.OnRegisterResult -= HandleRegisterResult;
            _loginController.OnAuthResult -= HandleAuthResult;
            _loginController.OnKickedIdle -= HandleKickedIdle;
        }
        if (_autoUpdater != null)
        {
            _autoUpdater.OnCheckComplete -= OnUpdateCheckComplete;
            _autoUpdater.OnDownloadProgress -= OnUpdateDownloadProgress;
            _autoUpdater.OnDownloadComplete -= OnUpdateDownloadComplete;
            _autoUpdater.OnError -= OnUpdateError;
        }
    }

    private void BindUpdatePopup()
    {
        if (_updateDownloadButton != null)
            _updateDownloadButton.onClick.AddListener(OnUpdateDownloadClick);

        if (_updateInstallButton != null)
        {
            _updateInstallButton.onClick.AddListener(OnUpdateInstallClick);
            _updateInstallButton.gameObject.SetActive(false);
        }

        if (_updateSkipButton != null)
            _updateSkipButton.onClick.AddListener(OnUpdateSkipClick);
    }

    private IEnumerator CheckUpdateRoutine()
    {
        yield return new WaitForSeconds(2f);

        if (_autoUpdater == null)
        {
            FinishUpdateCheck();
            yield break;
        }

        if (!string.IsNullOrEmpty(_updateVersionUrl))
            _autoUpdater.VersionUrl = _updateVersionUrl;

        _autoUpdater.OnCheckComplete += OnUpdateCheckComplete;
        _autoUpdater.OnDownloadProgress += OnUpdateDownloadProgress;
        _autoUpdater.OnDownloadComplete += OnUpdateDownloadComplete;
        _autoUpdater.OnError += OnUpdateError;

        string currentVersion = Application.version;
        _autoUpdater.CheckForClientUpdate(currentVersion);
    }

    private void FinishUpdateCheck()
    {
        _isCheckingUpdate = false;
        if (_uiGroup != null)
            _uiGroup.blocksRaycasts = true;
        UpdateHintText();
    }

    private void OnUpdateCheckComplete(VersionCheckResult result)
    {
        FinishUpdateCheck();

        if (!result.HasUpdate)
        {
            Debug.Log("[StartPage] 已是最新版本");
            return;
        }

        _pendingUpdate = result;
        Debug.Log($"[StartPage] 发现新版本: {result.RemoteVersion}");

        if (_updateStatusText != null)
        {
            string notes = string.IsNullOrEmpty(result.ReleaseNotes) ? "" : $"\n{result.ReleaseNotes}";
            _updateStatusText.text = $"发现新版本 v{result.RemoteVersion}\n当前版本 v{result.CurrentVersion}{notes}";
        }

        if (result.IsStoreRedirect && _updateDownloadButton != null)
        {
            var buttonText = _updateDownloadButton.GetComponentInChildren<TMPro.TMP_Text>();
            if (buttonText != null) buttonText.text = "前往更新";
        }

        ShowPopup(_updatePopup);
    }

    private void OnUpdateDownloadClick()
    {
        if (_pendingUpdate == null || _autoUpdater == null) return;

        if (_pendingUpdate.IsStoreRedirect)
        {
            AutoUpdater.OpenStoreUrl(_pendingUpdate.DownloadUrl);
            return;
        }

        if (_updateStatusText != null)
            _updateStatusText.text = "正在下载更新... 0%";

        if (_updateDownloadButton != null)
            _updateDownloadButton.interactable = false;

        string fileName = AutoUpdater.IsMobile()
            ? $"update_v{_pendingUpdate.RemoteVersion}.apk"
            : $"update_v{_pendingUpdate.RemoteVersion}.zip";
        _autoUpdater.DownloadUpdate(_pendingUpdate.DownloadUrl, fileName);
    }

    private void OnUpdateDownloadProgress(float progress)
    {
        if (_updateStatusText != null)
        {
            int percent = Mathf.RoundToInt(progress * 100f);
            _updateStatusText.text = $"正在下载更新... {percent}%";
        }
    }

    private void OnUpdateDownloadComplete(string filePath)
    {
        _downloadedFilePath = filePath;

        if (_updateStatusText != null)
            _updateStatusText.text = "下载完成，点击安装或稍后更新";

        if (_updateDownloadButton != null)
            _updateDownloadButton.gameObject.SetActive(false);

        if (_updateInstallButton != null)
            _updateInstallButton.gameObject.SetActive(true);

    }

    private void OnUpdateInstallClick()
    {
        if (string.IsNullOrEmpty(_downloadedFilePath)) return;
        if (_updateInstallButton != null) _updateInstallButton.interactable = false;
        AutoUpdater.RunInstaller(_downloadedFilePath);
    }

    private void OnUpdateSkipClick()
    {
        HidePopup(_updatePopup);
        _pendingUpdate = null;
    }

    private void OnUpdateError(string error)
    {
        Debug.LogWarning($"[StartPage] 更新检查错误: {error}");
        FinishUpdateCheck();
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

    private void HandleKickedIdle(string reason)
    {
        ForceReturnToStart(reason);
    }

    public void ForceReturnToStart(string statusMessage = null)
    {
        var mainPage = FindObjectOfType<MainPageController>(true);
        if (mainPage != null)
            mainPage.gameObject.SetActive(false);

        var lobbyPage = FindObjectOfType<LobbyController>(true);
        if (lobbyPage != null)
            lobbyPage.gameObject.SetActive(false);

        var gamePage = FindObjectOfType<GameController>(true);
        if (gamePage != null)
            gamePage.gameObject.SetActive(false);

        var ironPage = FindObjectOfType<IronPageController>(true);
        if (ironPage != null)
            ironPage.gameObject.SetActive(false);

        var canvas = GetComponentInChildren<Canvas>(true);
        if (canvas != null) canvas.gameObject.SetActive(true);

        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 0f;
        StartCoroutine(UIAnimationHelper.FadePageIn(gameObject));

        if (!string.IsNullOrEmpty(statusMessage))
        {
            _authFailed = true;
            ShowLoginStatus(statusMessage);
            if (_hintText != null) _hintText.text = statusMessage;
        }

        AudioManager.PlayLoginMusic();
    }
}
