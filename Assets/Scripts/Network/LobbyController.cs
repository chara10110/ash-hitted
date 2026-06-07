using UnityEngine;
using UnityEngine.UI;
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
    [SerializeField] private Button _leaveLobbyButton;

    [Header("下一页面(游戏)")]
    [SerializeField] private GameObject _gamePage;

    [Header("返回开始页")]
    [SerializeField] private StartPageController _startPageController;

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
    [SerializeField] private GameObject _codexPrefab;
    [SerializeField] private RectTransform _settingsPanel;
    [SerializeField] private float _expandDuration = 0.25f;
    private float _panelDefaultHeight;
    private bool _settingsOpen;
    private Coroutine _settingsCoroutine;
    private Coroutine _statusCoroutine;

    [Header("过渡页面")]
    [SerializeField] private TransitionOverlay _transitionOverlay;

    [Header("昵称")]
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private GameObject _changeNameDialogPrefab;

    private Client _client;
    private readonly List<RoomEntry> _roomEntries = new List<RoomEntry>();
    private readonly List<string> _currentRoomPlayers = new List<string>();
    private bool _isHost;
    private int _currentRoomId = -1;
    private bool _isRejoining;
    private GameObject _changeNameDialogGo;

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
        var cg = UIHelper.GetOrAddCanvasGroup(gameObject);
        cg.alpha = 0f;

        var canvases = GetComponentsInChildren<Canvas>(true);
        if (canvases == null || canvases.Length == 0)
        {
            Debug.LogError("[Lobby] 大厅页面缺少 Canvas 组件! 请在 Inspector 中为大厅页面添加 Canvas");
            return;
        }

        if (_roomPlayerPanel != null)
            _roomPlayerPanel.SetActive(false);

        ApplyLobbyStyles();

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
            _client.OnNameChangeResult += OnNameChangeResult;

            _client.RequestRoomList();

            UpdateNicknameDisplay();
        }

        UpdateStartButtonState();

        if (_settingsPanel != null)
        {
            _panelDefaultHeight = _settingsPanel.sizeDelta.y;
            _settingsPanel.gameObject.SetActive(false);
            _settingsPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
        }

        DestroyStaleChildren();
        SetupRoomPanelLayout();

        BindButtons();

        StartCoroutine(RequestRoomListRoutine());
        StartCoroutine(UIAnimationHelper.FadePageIn(gameObject));
    }

    private void ApplyLobbyStyles()
    {
        UIStyleConfig.ApplyTextStyle(_lobbyStatusText);
        if (_roomPlayerListText != null) UIStyleConfig.ApplyTextStyle(_roomPlayerListText, isHeader: true);

        if (_roomPanel != null)
        {
            var img = _roomPanel.GetComponent<Image>();
            if (img != null) UIStyleConfig.ApplyPanelStyle(img);
        }
        if (_roomPlayerPanel != null)
        {
            var img = _roomPlayerPanel.GetComponent<Image>();
            if (img != null) UIStyleConfig.ApplyPanelStyle(img);
        }
        if (_settingsPanel != null)
        {
            var img = _settingsPanel.GetComponent<Image>();
            if (img != null) UIStyleConfig.ApplyPanelStyle(img);
        }

        UIHelper.ApplyButtonFeedback(_joinRoomButton);
        UIHelper.ApplyButtonFeedback(_createRoomButton);
        UIHelper.ApplyButtonFeedback(_spectateButton);
        UIHelper.ApplyButtonFeedback(_startGameButton);
        UIHelper.ApplyButtonFeedback(_leaveLobbyButton);
        UIHelper.ApplyButtonFeedback(_settingsButton);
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
        if (_settingsCoroutine != null) { StopCoroutine(_settingsCoroutine); _settingsCoroutine = null; }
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
            _client.OnNameChangeResult -= OnNameChangeResult;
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
        if (_leaveLobbyButton != null)
        {
            _leaveLobbyButton.onClick.RemoveAllListeners();
            _leaveLobbyButton.onClick.AddListener(OnLeaveLobbyClick);
        }
        if (_settingsButton != null)
        {
            _settingsButton.onClick.RemoveAllListeners();
            _settingsButton.onClick.AddListener(ToggleSettings);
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

        AudioManager.PlayLoginMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(DoLeaveLobby);
        }
        else
        {
            DoLeaveLobby();
        }
    }

    private void DoLeaveLobby()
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
        if (_codexPrefab != null)
        {
            var canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
                Instantiate(_codexPrefab, canvas.transform);
            else
                Instantiate(_codexPrefab);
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
            if (_isHost && _currentRoomPlayers.Count >= 2)
                ShowLobbyStatus("对手已加入");
        }
    }

    private void OnPlayerLeft(int playerId, string playerName)
    {
        if (_currentRoomPlayers.Remove(playerName))
        {
            RefreshPlayerListUI();
            UpdateStartButtonState();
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
        ResetSelection();
        ClearRoomEntries();
        DestroyStaleChildren();

        if (_roomPanel == null) return;

        CreateTableHeader();

        for (int i = 0; i < rooms.Count; i++)
        {
            CreateRoomTableRow(i, rooms[i]);
        }
    }

    private void OnRoomUpdate(RoomInfo info)
    {
        if (info.roomId == _currentRoomId && info.playerNames != null)
        {
            PopulateRoomPlayers(info.playerNames);
            UpdateStartButtonState();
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
            PopulateRoomPlayers(info.playerNames);
            UpdateStartButtonState();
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
                string myName = _loginController != null ? _loginController.PlayerName : "";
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

    private void OnGameError(string msg)
    {
        ShowLobbyStatus(msg);
    }

    private void OnGameInitialDraw(InitialDrawInfo info)
    {
        AudioManager.PlayGameMusic(AudioManager.SwitchDelay);

        if (_transitionOverlay != null)
        {
            _transitionOverlay.ShowTransition(() => DoGameInitialDraw(info));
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
            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);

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
            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);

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
}
