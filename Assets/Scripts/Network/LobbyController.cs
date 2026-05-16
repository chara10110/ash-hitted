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

    private Client _client;
    private readonly List<RoomEntry> _roomEntries = new List<RoomEntry>();

    [Serializable]
    private class RoomEntry
    {
        public GameObject gameObject;
        public TMP_Text nameText;
        public TMP_Text infoText;
        public Button button;
        public int roomId;
    }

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
        }

        InitializeRoomPanel();

        if (_settingsPanel != null)
        {
            _panelDefaultHeight = _settingsPanel.sizeDelta.y;
            _settingsPanel.gameObject.SetActive(false);
            _settingsPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f);
        }

        BindButtons();

        StartCoroutine(RequestRoomListDelayed());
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
        }
    }

    private IEnumerator RequestRoomListDelayed()
    {
        yield return null;
        if (_client != null && _client.IsConnected)
            _client.RequestRoomList();
    }

    private void InitializeRoomPanel()
    {
        if (_roomPanel == null) return;

        _roomEntries.Clear();

        for (int i = 0; i < _roomPanel.childCount; i++)
        {
            var child = _roomPanel.GetChild(i);
            var entry = CreateEntryFromTransform(child);
            if (entry != null)
            {
                _roomEntries.Add(entry);
                child.gameObject.SetActive(false);
            }
        }
    }

    private RoomEntry CreateEntryFromTransform(Transform child)
    {
        var entry = new RoomEntry { gameObject = child.gameObject };

        var texts = child.GetComponentsInChildren<TMP_Text>();
        foreach (var t in texts)
        {
            if (entry.nameText == null) entry.nameText = t;
            else if (entry.infoText == null) entry.infoText = t;
        }

        entry.button = child.GetComponent<Button>();
        if (entry.button != null)
        {
            int idx = _roomEntries.Count;
            entry.button.onClick.AddListener(() => OnRoomEntryClicked(idx));
        }

        return entry;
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
            Debug.Log("[Lobby] 请先选择房间");
            return;
        }

        _client?.JoinRoom(_selectedRoomId);
    }

    private int _selectedRoomId = -1;

    private void OnRoomEntryClicked(int idx)
    {
        if (idx < 0 || idx >= _roomEntries.Count) return;

        _selectedRoomId = _roomEntries[idx].roomId;
        Debug.Log($"[Lobby] 选中房间 {_selectedRoomId}");
    }

    private void OnCreateRoomClick()
    {
        _client?.CreateRoom((_loginController != null ? _loginController.PlayerName : "Player") + "的房间");
    }

    private void OnSpectateClick()
    {
        if (_selectedRoomId < 0) return;
        _client?.SpectateRoom(_selectedRoomId);
    }

    private void OnLeaveLobbyClick()
    {
        _client?.LeaveRoom();
        var startPage = FindObjectOfType<StartPageController>(true);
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
            _settingsCoroutine = StartCoroutine(ExpandPanel(_settingsPanel, 0f, _panelDefaultHeight, _expandDuration));
        }
        else
        {
            _settingsCoroutine = StartCoroutine(ExpandPanel(_settingsPanel, _panelDefaultHeight, 0f, _expandDuration, () =>
            {
                _settingsPanel.gameObject.SetActive(false);
            }));
        }
    }

    private IEnumerator ExpandPanel(RectTransform panel, float from, float to, float duration, Action onDone = null)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
            float h = Mathf.Lerp(from, to, t);
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
            yield return null;
        }

        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, to);
        onDone?.Invoke();
    }

    private void OnRoomListReceived(List<RoomInfo> rooms)
    {
        int count = Mathf.Min(rooms.Count, _roomEntries.Count);

        for (int i = 0; i < _roomEntries.Count; i++)
        {
            if (i < count)
            {
                var info = rooms[i];
                var entry = _roomEntries[i];
                entry.roomId = info.roomId;
                entry.gameObject.SetActive(true);

                if (entry.nameText != null)
                    entry.nameText.text = info.roomName;

                if (entry.infoText != null)
                    entry.infoText.text = $"{info.hostName} | {info.playerCount}/{info.maxPlayers}人";
            }
            else
            {
                _roomEntries[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnRoomUpdate(RoomInfo info)
    {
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
            _client?.RequestRoomList();
        }
        else
        {
            Debug.Log("[Lobby] 房间创建失败");
        }
    }

    private void OnJoinRoomResult(bool success, string msg, RoomInfo info)
    {
        if (success)
        {
            Debug.Log($"[Lobby] 加入房间成功: {info?.roomName}");
        }
        else
        {
            Debug.Log($"[Lobby] 加入失败: {msg}");
        }
    }

    private void OnSpectateRoomResult(bool success, string msg, RoomInfo info)
    {
        if (success)
        {
            Debug.Log($"[Lobby] 观战中: {info?.roomName}");
        }
        else
        {
            Debug.Log($"[Lobby] 观战失败: {msg}");
        }
    }

    private void OnStartGameClick()
    {
        _client?.RequestGameStart();
    }

    private void OnGameInitialDraw(InitialDrawInfo info)
    {
        if (_gamePage != null)
        {
            var canvas = GetComponentInChildren<Canvas>();
            if (canvas != null) canvas.gameObject.SetActive(false);

            _gamePage.SetActive(true);
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("[Lobby] _gamePage 未赋值！请在 Inspector 中拖入游戏页面");
        }
    }
}
