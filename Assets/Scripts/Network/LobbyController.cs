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
    [SerializeField] private RectTransform _settingsPanel;
    [SerializeField] private float _expandDuration = 0.25f;
    private float _panelDefaultHeight;
    private bool _settingsOpen;
    private Coroutine _settingsCoroutine;
    private Coroutine _statusCoroutine;

    private Client _client;
    private readonly List<RoomEntry> _roomEntries = new List<RoomEntry>();
    private readonly List<string> _currentRoomPlayers = new List<string>();
    private bool _isHost;
    private int _currentRoomId = -1;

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

    private void Awake()
    {
        _client = _loginController != null ? _loginController.Client : null;
    }

    private void OnEnable()
    {
        var canvases = GetComponentsInChildren<Canvas>(true);
        if (canvases == null || canvases.Length == 0)
        {
            Debug.LogError("[Lobby] 大厅页面缺少 Canvas 组件！请在 Inspector 中为大厅页面添加 Canvas");
            return;
        }
        foreach (var c in canvases)
        {
            c.gameObject.SetActive(true);
            UIHelper.EnsureCanvasScaler(c);
            UIHelper.EnsureGraphicRaycaster(c);
        }

        if (_client == null && _loginController != null)
            _client = _loginController.Client;

        if (_client != null)
        {
            _client.OnRoomListReceived += OnRoomListReceived;
            _client.OnRoomUpdate += OnRoomUpdate;
            _client.OnCreateRoomResult += OnCreateRoomResult;
            _client.OnJoinRoomResult += OnJoinRoomResult;
            _client.OnSpectateRoomResult += OnSpectateRoomResult;
            _client.OnGameInitialDraw += OnGameInitialDraw;
            _client.OnPlayerJoined += OnPlayerJoined;
            _client.OnPlayerLeft += OnPlayerLeft;
            _client.OnGameError += OnGameError;
        }

        if (_roomPlayerPanel != null)
            _roomPlayerPanel.SetActive(false);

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

        StartCoroutine(RequestRoomListDelayed());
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
            layout.spacing = 4;
            layout.padding = new RectOffset(8, 8, 8, 8);
        }
    }

    private void CreateTableHeader()
    {
        if (_roomPanel == null || _roomEntryPrefab == null) return;

        var rowGo = Instantiate(_roomEntryPrefab, _roomPanel);
        rowGo.name = "HeaderRow";

        var layout = rowGo.GetComponent<LayoutElement>();
        layout.preferredHeight = 28f;

        var bg = rowGo.GetComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);

        Destroy(rowGo.GetComponent<Button>());

        var texts = rowGo.GetComponentsInChildren<TMP_Text>();
        if (texts.Length >= 2)
        {
            texts[0].text = "房间名称";
            texts[0].alignment = TextAlignmentOptions.Left;
            texts[0].fontSize = 14;
            texts[0].color = new Color(0.8f, 0.8f, 0.8f, 1f);

            texts[1].text = "房主 | 人数";
            texts[1].alignment = TextAlignmentOptions.Right;
            texts[1].fontSize = 14;
            texts[1].color = new Color(0.8f, 0.8f, 0.8f, 1f);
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
        _roomEntries.Add(entry);
        return entry;
    }

    private void OnDisable()
    {
        if (_client != null)
        {
            _client.OnRoomListReceived -= OnRoomListReceived;
            _client.OnRoomUpdate -= OnRoomUpdate;
            _client.OnCreateRoomResult -= OnCreateRoomResult;
            _client.OnJoinRoomResult -= OnJoinRoomResult;
            _client.OnSpectateRoomResult -= OnSpectateRoomResult;
            _client.OnGameInitialDraw -= OnGameInitialDraw;
            _client.OnPlayerJoined -= OnPlayerJoined;
            _client.OnPlayerLeft -= OnPlayerLeft;
            _client.OnGameError -= OnGameError;
        }
        ResetSelection();
        ClearRoomEntries();
    }

    private IEnumerator RequestRoomListDelayed()
    {
        yield return null;
        if (_client != null && _client.IsConnected)
            _client.RequestRoomList();
    }

    private void BindButtons()
    {
        if (_joinRoomButton != null)
            _joinRoomButton.onClick.AddListener(OnJoinRoomClick);
        if (_createRoomButton != null)
            _createRoomButton.onClick.AddListener(OnCreateRoomClick);
        if (_spectateButton != null)
            _spectateButton.onClick.AddListener(OnSpectateClick);
        if (_startGameButton != null)
            _startGameButton.onClick.AddListener(OnStartGameClick);
        if (_leaveLobbyButton != null)
            _leaveLobbyButton.onClick.AddListener(OnLeaveLobbyClick);
        if (_settingsButton != null)
            _settingsButton.onClick.AddListener(ToggleSettings);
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

        if (_selectedEntryIndex >= 0 && _selectedEntryIndex < _roomEntries.Count)
        {
            var prev = _roomEntries[_selectedEntryIndex];
            if (prev.button != null && prev.button.targetGraphic != null)
                prev.button.targetGraphic.color = prev.originalColor;
        }

        _selectedEntryIndex = idx;
        _selectedRoomId = _roomEntries[idx].roomId;

        var entry = _roomEntries[idx];
        if (entry.button != null && entry.button.targetGraphic != null)
            entry.button.targetGraphic.color = SelectedColor;

        Debug.Log($"[Lobby] 选中房间 {_selectedRoomId}");
    }

    private void ResetSelection()
    {
        if (_selectedEntryIndex >= 0 && _selectedEntryIndex < _roomEntries.Count)
        {
            var prev = _roomEntries[_selectedEntryIndex];
            if (prev.button != null && prev.button.targetGraphic != null)
                prev.button.targetGraphic.color = prev.originalColor;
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

        var startPage = _startPageController;
        if (startPage == null)
            startPage = FindObjectOfType<StartPageController>(true);

        if (startPage != null)
        {
            var canvas = startPage.GetComponentInChildren<Canvas>(true);
            if (canvas != null) canvas.gameObject.SetActive(true);
        }
        gameObject.SetActive(false);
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

        _lobbyStatusText.text = msg;
        _lobbyStatusText.gameObject.SetActive(true);

        _statusCoroutine = StartCoroutine(HideStatusAfterDelay(3f));
    }

    private System.Collections.IEnumerator HideStatusAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_lobbyStatusText != null)
            _lobbyStatusText.gameObject.SetActive(false);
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
                _roomPlayerListText.text = "房间玩家：\n" + string.Join("\n", parts);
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
        if (!_currentRoomPlayers.Contains(playerName))
        {
            _currentRoomPlayers.Add(playerName);
            RefreshPlayerListUI();
            UpdateStartButtonState();
            ShowLobbyStatus($"{playerName} 加入了房间");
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

    private void OnJoinRoomResult(bool success, string msg, RoomInfo info)
    {
        if (success)
        {
            Debug.Log($"[Lobby] 加入房间成功: {info?.roomName}");
            ShowLobbyStatus("加入房间成功");
            if (info != null)
            {
                _currentRoomId = info.roomId;
                string myName = _loginController != null ? _loginController.PlayerName : "";
                _isHost = info.hostName == myName;
                PopulateRoomPlayers(info.playerNames);
                UpdateStartButtonState();
            }
        }
        else
        {
            Debug.Log($"[Lobby] 加入失败: {msg}");
            ShowLobbyStatus(msg);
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
            Debug.LogError("[Lobby] 未找到 GameController，请在场景中确保游戏页面存在 GameController 组件");
        }
    }
}
