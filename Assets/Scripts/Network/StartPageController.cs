using UnityEngine;
using UnityEngine.UI;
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
    [SerializeField] private float _expandDuration = 0.25f;
    private float _panelDefaultHeight;
    private bool _settingsOpen;
    private Coroutine _settingsCoroutine;

    [Header("网络设置弹窗")]
    [SerializeField] private Button _networkButton;
    [SerializeField] private GameObject _networkPopup;
    [SerializeField] private TMP_InputField _ipInput;
    [SerializeField] private TMP_InputField _portInput;
    [SerializeField] private Button _networkSaveButton;
    [SerializeField] private Button _networkCloseButton;
    [SerializeField] private TMP_Text _networkStatusText;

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

    [Header("下一页面")]
    [SerializeField] private GameObject _nextPage;

    private bool _connectionFailed;
    private bool _authFailed;
    private string _savedIp = "175.27.167.249";
    private int _savedPort = 8888;
    private string _savedAccount = "";
    private string _savedPassword = "";
    private bool _isAutoLogin;

    private void Awake()
    {
        _loginController = GetComponent<LoginController>();
    }

    private void Start()
    {
        ShowStartPage();
        ActivateAllCanvases();
        ApplyStyles();
        AudioManager.PlayLoginMusic();

        BindSettingsButton();
        BindNetworkPopup();
        BindRegisterPopup();
        BindLoginPopup();
        BindBackgroundClick();

        _panelDefaultHeight = _settingsPanel.sizeDelta.y;
        _settingsPanel.gameObject.SetActive(false);
        _settingsPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);

        HidePopup(_networkPopup);
        HidePopup(_registerPopup);
        HidePopup(_loginPopup);

        if (_ipInput != null) _ipInput.text = _savedIp;
        if (_portInput != null) _portInput.text = _savedPort.ToString();

        _savedAccount = PlayerPrefs.GetString("LastAccount", "");
        _savedPassword = PlayerPrefs.GetString("LastPassword", "");

        if (_nextPage != null) _nextPage.SetActive(false);

        UpdateHintText();

        if (!string.IsNullOrEmpty(_savedAccount) && !string.IsNullOrEmpty(_savedPassword))
        {
            StartCoroutine(AutoLoginRoutine());
        }
    }

    private void ShowStartPage()
    {
        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 0f;
        gameObject.SetActive(true);
        StartCoroutine(UIAnimationHelper.FadePageIn(gameObject));
    }

    private void ActivateAllCanvases()
    {
        var canvases = GetComponentsInChildren<Canvas>(true);
        foreach (var c in canvases)
        {
            c.gameObject.SetActive(true);
            UIHelper.EnsureCanvasScaler(c);
            UIHelper.EnsureGraphicRaycaster(c);
        }
    }

    private void BindSettingsButton()
    {
        if (_settingsButton == null || _settingsPanel == null) return;
        _settingsButton.onClick.AddListener(ToggleSettings);
    }

    private void ToggleSettings()
    {
        _settingsOpen = !_settingsOpen;

        if (_settingsCoroutine != null)
            StopCoroutine(_settingsCoroutine);

        if (_settingsOpen)
        {
            _settingsPanel.gameObject.SetActive(true);
            _settingsCoroutine = StartCoroutine(UIAnimationHelper.ExpandPanel(_settingsPanel, 0f, _panelDefaultHeight, _expandDuration));
        }
        else
        {
            _settingsCoroutine = StartCoroutine(UIAnimationHelper.ExpandPanel(_settingsPanel, _panelDefaultHeight, 0f, _expandDuration, () =>
            {
                _settingsPanel.gameObject.SetActive(false);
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
        int port = 8888;
        if (_portInput != null && !int.TryParse(_portInput.text.Trim(), out port))
            port = 8888;

        _savedIp = ip;
        _savedPort = port;

        HidePopup(_networkPopup);

        ShowNetworkStatus("正在连接...");

        _loginController.ConnectToServer(ip, port);

        StartCoroutine(WaitForConnection(ip, port));
    }

    private IEnumerator WaitForConnection(string ip, int port)
    {
        float timeout = 0f;
        while (!_loginController.IsConnected && timeout < 5f)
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

        HidePopup(_registerPopup);
        ShowRegisterStatus("正在注册...");

        _loginController.OnRegisterResult -= HandleRegisterResult;
        _loginController.OnRegisterResult += HandleRegisterResult;

        _loginController.RegisterAccount(account, password, name);
    }

    private void HandleRegisterResult(bool success, string msg, string name)
    {
        _loginController.OnRegisterResult -= HandleRegisterResult;

        if (success)
        {
            ShowRegisterStatus("注册成功");
        }
        else
        {
            ShowRegisterStatus(msg);
        }
    }

    private void BindLoginPopup()
    {
        if (_loginButton != null)
            _loginButton.onClick.AddListener(OpenLoginPopup);

        if (_loginSaveButton != null)
            _loginSaveButton.onClick.AddListener(OnLoginSave);

        if (_loginCloseButton != null)
            _loginCloseButton.onClick.AddListener(() => HidePopup(_loginPopup));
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
                    _hintText.text = $"欢迎回来，{_loginController.PlayerName}";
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

        foreach (Transform child in canvas.transform)
        {
            if (child.gameObject == bgGo) continue;
            var childImg = child.GetComponent<Image>();
            if (childImg != null && child.GetComponent<Button>() == null)
            {
                childImg.raycastTarget = false;
                var childRt = child as RectTransform;
                if (childRt != null && childRt.anchorMin == Vector2.zero && childRt.anchorMax == Vector2.one)
                {
                    childRt.offsetMin = Vector2.zero;
                    childRt.offsetMax = Vector2.zero;
                }
                else if (childRt != null)
                {
                    childRt.anchorMin = Vector2.zero;
                    childRt.anchorMax = Vector2.one;
                    childRt.offsetMin = Vector2.zero;
                    childRt.offsetMax = Vector2.zero;
                }
            }
        }

        bgGo.transform.SetAsFirstSibling();
    }

    private void OnBackgroundClick()
    {
        if (_loginController.IsConnected && _loginController.IsLoggedIn)
        {
            ProceedToNextPage();
        }
        else
        {
            if (!_loginController.IsConnected)
            {
                _connectionFailed = true;
                ShowNetworkStatus("未连接");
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
        AudioManager.PlayLobbyMusic(AudioManager.SwitchDelay);
        if (_nextPage != null)
        {
            LobbyController.SetSharedClient(_loginController != null ? _loginController.Client : null);
            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);
            _nextPage.SetActive(true);
        }
        else
        {
            Debug.LogError("[StartPage] _nextPage 未赋值！请在 Inspector 中将大厅页面拖入 StartPageController 的 Next Page 字段");
            ShowLoginStatus("系统错误: 缺少大厅页面, 请检查场景设置");
            if (_hintText != null) _hintText.text = "请在Inspector设置 Next Page";
        }
    }

    private void UpdateHintText()
    {
        if (_hintText == null) return;

        if (_connectionFailed || _authFailed)
        {
            _hintText.text = "检查连接";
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
        popup.transform.SetAsLastSibling();
        StartCoroutine(ShowPopupAnimated(popup));
    }

    private void HidePopup(GameObject popup)
    {
        if (popup == null) return;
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

    private void OnDestroy()
    {
        if (_loginController != null)
        {
            _loginController.OnRegisterResult -= HandleRegisterResult;
            _loginController.OnAuthResult -= HandleAuthResult;
        }
    }

    private void ApplyStyles()
    {
        UIStyleConfig.ApplyTextStyle(_hintText, isTitle: true);

        StylePopup(_networkPopup);
        StylePopup(_registerPopup);
        StylePopup(_loginPopup);
    }

    private void StylePopup(GameObject popup)
    {
        if (popup == null) return;

        var img = popup.GetComponent<Image>();
        if (img != null) UIStyleConfig.ApplyPanelStyle(img);

        var rt = popup.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
        }

        var cg = UIHelper.GetOrAddCanvasGroup(popup);

        var texts = popup.GetComponentsInChildren<TMP_Text>(true);
        foreach (var t in texts) UIStyleConfig.ApplyTextStyle(t);

        var inputs = popup.GetComponentsInChildren<TMP_InputField>(true);
        foreach (var input in inputs)
        {
            if (input.textComponent != null) UIStyleConfig.ApplyTextStyle(input.textComponent);
            if (input.placeholder != null)
            {
                var placeholderText = input.placeholder.GetComponent<TMP_Text>();
                if (placeholderText != null)
                {
                    placeholderText.color = UIStyleConfig.SecondaryTextColor;
                    placeholderText.fontSize = UIStyleConfig.BodyFontSize;
                }
            }
        }
    }

    private IEnumerator ShowPopupAnimated(GameObject popup)
    {
        yield return UIAnimationHelper.FadeInPanel(popup);
    }

    private IEnumerator HidePopupAnimated(GameObject popup)
    {
        yield return UIAnimationHelper.FadeOutPanel(popup);
    }
}
