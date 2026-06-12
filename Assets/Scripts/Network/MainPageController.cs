using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MainPageController : MonoBehaviour
{
    [Header("网络")]
    [SerializeField] private LoginController _loginController;

    [Header("页面入口按钮")]
    [SerializeField] private Button _enterLobbyButton;
    [SerializeField] private RectTransform _enterLobbyIcon;
    [SerializeField] private Button _backButton;
    [SerializeField] private RectTransform _backIcon;

    [Header("下一页面(大厅)")]
    [SerializeField] private GameObject _lobbyPage;

    [Header("配置页面(Iron)")]
    [SerializeField] private GameObject _ironPage;
    [SerializeField] private Button _enterIronButton;
    [SerializeField] private RectTransform _enterIronIcon;

    [Header("图鉴按钮")]
    [SerializeField] private Button _codexButton;
    [SerializeField] private RectTransform _codexIcon;

    [Header("返回开始页")]
    [SerializeField] private StartPageController _startPageController;

    [Header("设置按钮")]
    [SerializeField] private Button _settingsButton;
    [SerializeField] private GameObject _codexPrefab;
    [SerializeField] private RectTransform _settingsPanel;
    [SerializeField] private Button _exitButton;
    [SerializeField] private float _expandDuration = 0.25f;
    private float _panelDefaultHeight;
    private bool _settingsOpen;
    private Coroutine _settingsCoroutine;

    [Header("过渡页面")]
    [SerializeField] private TransitionOverlay _transitionOverlay;

    [Header("背景光照")]
    [SerializeField] private UIBackgroundLighting _backgroundLighting;
    [SerializeField] private Image _backgroundImage;
    [SerializeField] private FlowMapBackground _flowMapBackground;

    [Header("流场背景")]
    [SerializeField] private Texture2D _flowMapTexture;
    [SerializeField] private Shader _flowMapShader;
    [SerializeField] private float _flowSpeed = 0.8f;
    [SerializeField] private float _flowStrength = 0.10f;
    [SerializeField] private bool _useTestPattern = true;

    [Header("昵称")]
    [SerializeField] private TMP_Text _nicknameText;

    private Client _client;
    private static Client s_client;

    public bool IsReady { get; private set; }

    public static void SetSharedClient(Client client)
    {
        s_client = client;
    }

    private void OnEnable()
    {
        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 0f;

        var canvases = GetComponentsInChildren<Canvas>(true);
        if (canvases == null || canvases.Length == 0)
        {
            Debug.LogError("[MainPage] 主页面缺少 Canvas 组件! 请在 Inspector 中为主页面添加 Canvas");
            return;
        }

        foreach (var c in canvases)
        {
            c.gameObject.SetActive(true);
            UIHelper.EnsureCanvasScaler(c);
            UIHelper.EnsureGraphicRaycaster(c);
        }

        _client = _loginController != null ? _loginController.Client : s_client;
        if (_client == null)
            _client = FindObjectOfType<Client>();
        if (_client != null)
            s_client = _client;

        UpdateNicknameDisplay();

        if (_settingsPanel != null)
        {
            _panelDefaultHeight = _settingsPanel.sizeDelta.y;
            _settingsPanel.gameObject.SetActive(false);
            _settingsPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
        }

        EnsureBackgroundLighting();

        EnsureFlowMapBackground();

        BindButtons();
        ApplyStyles();

        StartCoroutine(PreWarmButtonGlowsCoroutine());
        StartCoroutine(UIAnimationHelper.FadePageIn(gameObject));
    }

    private void ApplyStyles()
    {
        UIHelper.ApplyButtonFeedback(_enterLobbyButton);
        UIHelper.ApplyButtonFeedback(_backButton);
        UIHelper.ApplyButtonFeedback(_codexButton);
        UIHelper.ApplyButtonFeedback(_enterIronButton);

        UIHelper.ApplyButtonEdgeHighlight(_enterLobbyButton, _enterLobbyIcon);
        UIHelper.ApplyButtonEdgeHighlight(_backButton, _backIcon);
        UIHelper.ApplyButtonEdgeHighlight(_codexButton, _codexIcon);
        UIHelper.ApplyButtonEdgeHighlight(_enterIronButton, _enterIronIcon);

        if (_settingsPanel != null)
        {
            var img = _settingsPanel.GetComponent<Image>();
            if (img != null) UIStyleConfig.ApplyPanelStyle(img);
        }
    }

    private void EnsureBackgroundLighting()
    {
        if (_backgroundLighting != null) return;

        var existing = GetComponentInChildren<UIBackgroundLighting>(true);
        if (existing != null)
        {
            _backgroundLighting = existing;
            return;
        }

        var canvas = GetComponentInChildren<Canvas>();
        var parent = canvas != null ? canvas.transform : transform;

        var lightingGo = new GameObject("BackgroundLighting");
        var lightingRt = lightingGo.AddComponent<RectTransform>();
        lightingRt.anchorMin = Vector2.zero;
        lightingRt.anchorMax = Vector2.one;
        lightingRt.offsetMin = Vector2.zero;
        lightingRt.offsetMax = Vector2.zero;
        lightingGo.transform.SetParent(parent, false);

        if (_backgroundImage != null && _backgroundImage.transform.parent == parent)
        {
            lightingGo.transform.SetSiblingIndex(_backgroundImage.transform.GetSiblingIndex() + 1);
        }

        _backgroundLighting = lightingGo.AddComponent<UIBackgroundLighting>();
    }

    private void EnsureFlowMapBackground()
    {
        if (_flowMapBackground != null) return;
        if (_backgroundImage == null) return;
        if (!_backgroundImage) return;

        var bgGo = new GameObject("FlowMapLayer");
        var bgRt = bgGo.AddComponent<RectTransform>();

        var imgRt = _backgroundImage.rectTransform;
        bgRt.anchorMin = imgRt.anchorMin;
        bgRt.anchorMax = imgRt.anchorMax;
        bgRt.pivot = imgRt.pivot;
        bgRt.anchoredPosition = imgRt.anchoredPosition;
        bgRt.sizeDelta = imgRt.sizeDelta;
        bgRt.localScale = imgRt.localScale;
        bgRt.localRotation = imgRt.localRotation;

        bgGo.transform.SetParent(imgRt.parent, false);
        bgGo.transform.SetSiblingIndex(imgRt.GetSiblingIndex() + 1);

        var rawImage = bgGo.AddComponent<RawImage>();
        rawImage.raycastTarget = false;

        var sprite = _backgroundImage.sprite;
        if (sprite != null && sprite.texture != null)
        {
            rawImage.texture = sprite.texture;

            var tex = sprite.texture;
            var spriteRect = sprite.rect;
            rawImage.uvRect = new Rect(
                spriteRect.x / tex.width,
                spriteRect.y / tex.height,
                spriteRect.width / tex.width,
                spriteRect.height / tex.height
            );
        }

        _flowMapBackground = bgGo.AddComponent<FlowMapBackground>();
        _flowMapBackground.FlowMapShader = _flowMapShader;
        _flowMapBackground.FlowSpeed = _flowSpeed;
        _flowMapBackground.FlowStrength = _flowStrength;
        _flowMapBackground.UseTestPattern = _useTestPattern;

        if (_flowMapTexture != null)
            _flowMapBackground.FlowMap = _flowMapTexture;

        Debug.Log("[MainPage] FlowMapLayer 已创建, 流场图="
            + (_flowMapTexture != null ? _flowMapTexture.name : "无(中性灰)"));
    }

    private void OnDisable()
    {
        IsReady = false;
        if (_settingsCoroutine != null) { StopCoroutine(_settingsCoroutine); _settingsCoroutine = null; }
    }

    private void Reset()
    {
        if (_flowMapShader == null)
            _flowMapShader = Shader.Find("UI/FlowMap");
    }

    private void OnValidate()
    {
        if (_flowMapShader == null)
            _flowMapShader = Shader.Find("UI/FlowMap");

        if (_flowMapBackground == null) return;
        _flowMapBackground.FlowMapShader = _flowMapShader;
        _flowMapBackground.FlowSpeed = _flowSpeed;
        _flowMapBackground.FlowStrength = _flowStrength;
        _flowMapBackground.UseTestPattern = _useTestPattern;
        if (_flowMapTexture != null)
            _flowMapBackground.FlowMap = _flowMapTexture;
    }

    private void BindButtons()
    {
        if (_enterLobbyButton != null)
        {
            _enterLobbyButton.onClick.RemoveAllListeners();
            _enterLobbyButton.onClick.AddListener(OnEnterLobbyClick);
        }
        if (_backButton != null)
        {
            _backButton.onClick.RemoveAllListeners();
            _backButton.onClick.AddListener(OnBackClick);
        }
        if (_codexButton != null)
        {
            _codexButton.onClick.RemoveAllListeners();
            _codexButton.onClick.AddListener(OpenCodex);
        }
        if (_settingsButton != null)
        {
            _settingsButton.onClick.RemoveAllListeners();
            _settingsButton.onClick.AddListener(AudioManager.PlayButtonClick);
            _settingsButton.onClick.AddListener(ToggleSettings);
        }
        BindSettingsToggles();
        if (_enterIronButton != null)
        {
            _enterIronButton.onClick.RemoveAllListeners();
            _enterIronButton.onClick.AddListener(OnEnterIronClick);
        }
    }

    private void OnEnterLobbyClick()
    {
        AudioManager.PlayLobbyMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(DoEnterLobby);
        }
        else
        {
            DoEnterLobby();
        }
    }

    private void DoEnterLobby()
    {
        if (_lobbyPage != null)
        {
            AudioManager.PlayLobbyEnterSFX();
            LobbyController.SetSharedClient(_client);
            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);
            _lobbyPage.SetActive(true);
        }
        else
        {
            Debug.LogError("[MainPage] _lobbyPage 未赋值! 请在 Inspector 中将大厅页面拖入 MainPageController 的 Lobby Page 字段");
        }
    }

    private void OnEnterIronClick()
    {
        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(DoEnterIron);
        }
        else
        {
            DoEnterIron();
        }
    }

    private void DoEnterIron()
    {
        if (_ironPage != null)
        {
            var ironCtrl = _ironPage.GetComponentInChildren<IronPageController>(true);
            if (ironCtrl != null)
            {
                var mainPageField = ironCtrl.GetType().GetField("_mainPageController",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (mainPageField != null)
                    mainPageField.SetValue(ironCtrl, this);

                var clientField = ironCtrl.GetType().GetField("_client",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (clientField != null)
                    clientField.SetValue(ironCtrl, _client);
            }

            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);
            _ironPage.SetActive(true);
        }
        else
        {
            Debug.LogError("[MainPage] _ironPage 未赋值! 请在 Inspector 中将配置页面拖入 MainPageController 的 Iron Page 字段");
        }
    }

    private void OnBackClick()
    {
        AudioManager.PlayLoginMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(DoBack);
        }
        else
        {
            DoBack();
        }
    }

    private void DoBack()
    {
        var startPage = _startPageController;
        if (startPage == null)
            startPage = FindObjectOfType<StartPageController>(true);

        if (startPage != null)
        {
            var cg = UIHelper.GetOrAddCanvasGroup(startPage.gameObject);
            cg.alpha = 0f;
            var canvas = startPage.GetComponentInChildren<Canvas>(true);
            if (canvas != null) canvas.gameObject.SetActive(true);
            startPage.StartCoroutine(UIAnimationHelper.FadePageIn(startPage.gameObject));
        }
        gameObject.SetActive(false);
    }

    public void OpenCodex()
    {
        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(null, null, DoOpenCodex);
        }
        else
        {
            DoOpenCodex();
        }
    }

    private void DoOpenCodex()
    {
        if (_codexPrefab != null)
        {
            var canvas = FindObjectOfType<Canvas>();
            GameObject codexInstance;
            if (canvas != null)
                codexInstance = Instantiate(_codexPrefab, canvas.transform);
            else
                codexInstance = Instantiate(_codexPrefab);

            var codexCtrl = codexInstance.GetComponent<CardCodexController>();
            if (codexCtrl != null)
                codexCtrl.SetTransitionOverlay(_transitionOverlay);
        }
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

    private void BindSettingsToggles()
    {
        if (_settingsPanel == null) return;
        if (_settingsPanel.childCount >= 1)
        {
            var musicToggle = _settingsPanel.GetChild(0).GetComponent<Toggle>();
            if (musicToggle != null)
            {
                musicToggle.isOn = AudioManager.IsBGMEnabled;
                musicToggle.onValueChanged.AddListener(AudioManager.SetBGMEnabled);
            }
        }
        if (_settingsPanel.childCount >= 2)
        {
            var fullscreenToggle = _settingsPanel.GetChild(1).GetComponent<Toggle>();
            if (fullscreenToggle != null)
            {
                fullscreenToggle.isOn = AudioManager.IsFullscreen;
                fullscreenToggle.onValueChanged.AddListener(AudioManager.SetFullscreen);
            }
        }
        if (_exitButton != null)
        {
            _exitButton.onClick.AddListener(QuitGame);
        }
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void UpdateNicknameDisplay()
    {
        if (_nicknameText == null) return;
        string playerName = _loginController != null ? _loginController.PlayerName : "未知";
        _nicknameText.text = playerName;
    }

    private System.Collections.IEnumerator PreWarmButtonGlowsCoroutine()
    {
        while (_backgroundLighting != null && !_backgroundLighting.TexturesReady)
            yield return null;

        while (_flowMapBackground != null && !_flowMapBackground.MaterialReady)
            yield return null;

        Button[] buttons = { _enterLobbyButton, _backButton, _codexButton, _enterIronButton };

        foreach (var btn in buttons)
        {
            if (btn == null) continue;

            var highlight = btn.GetComponent<ButtonEdgeHighlight>();
            if (highlight == null) continue;

            highlight.PreWarm();
            yield return null;
        }

        IsReady = true;
    }
}
