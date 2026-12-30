using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class TutorialController : MonoBehaviour
{
    [Header("引用")]
    [SerializeField] private GameController _gameController;
    [SerializeField] private GameObject _mainPage;

    [Header("步骤1 - 游戏说明面板（依次显示，用户确定关闭下一个）")]
    [SerializeField] private GameObject[] _introPanels;

    [Header("步骤1 - 出牌说明面板")]
    [SerializeField] private GameObject _step1PlayPanel;

    [Header("步骤1 - 出牌完成面板")]
    [SerializeField] private GameObject _step1DonePanel;

    [Header("步骤2 - 响应说明面板")]
    [SerializeField] private GameObject _step2ResponsePanel;

    [Header("步骤2 - 响应完成面板")]
    [SerializeField] private GameObject _step2DonePanel;

    [Header("按钮控制")]
    [SerializeField] private Button _endTurnButton;
    [SerializeField] private Button _confirmButton;

    private Client _client;
    private int _currentStep;
    private bool _isActive;
    private bool _blockEndTurn;
    private bool _blockConfirm;
    private bool _stepResolved;
    private int _animCompleteCount;
    private int _animCompleteTarget;
    private bool _gameStarted;
    private bool _pendingAutoClose;

    private Coroutine _flowCoroutine;

    public event Action OnTutorialComplete;

    private Button _panelButton;
    private UnityEngine.Events.UnityAction _panelAction;

    private void UnbindPanel()
    {
        if (_panelButton != null && _panelAction != null)
            _panelButton.onClick.RemoveListener(_panelAction);
        _panelButton = null;
        _panelAction = null;
    }

    private void OnDisable()
    {
        CleanupSubscriptions();
        StopFlow();
        _isActive = false;
        _blockEndTurn = false;
        _blockConfirm = false;
        _gameStarted = false;
        _pendingAutoClose = false;
        _animCompleteCount = 0;
        _animCompleteTarget = 0;
    }

    private void OnDestroy()
    {
        StopFlow();
    }

    private void Update()
    {
        if (!_isActive) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideAllPanels();
            EndTutorial(false);
            return;
        }

        if (_blockEndTurn && _endTurnButton != null)
            _endTurnButton.interactable = false;
        if (_blockConfirm && _confirmButton != null)
            _confirmButton.interactable = false;
    }

    public void BeginTutorial(Client client)
    {
        if (client == null)
        {
            Debug.LogError("[TutorialController] Client is null");
            return;
        }

        CleanupSubscriptions();
        StopFlow();
        foreach (var canvas in GetComponentsInChildren<Canvas>(true))
        {
            UIHelper.EnsureCanvasScaler(canvas);
            UIHelper.EnsureGraphicRaycaster(canvas);
            UIHelper.EnsureRenderTextureAdapter(canvas);
        }
        _client = client;
        _isActive = true;
        _currentStep = 1;
        _blockEndTurn = false;
        _blockConfirm = false;
        _gameStarted = false;
        _pendingAutoClose = false;
        _animCompleteCount = 0;
        _animCompleteTarget = 0;

        HideAllPanels();

        _client.OnTutorialReady += HandleTutorialReady;
        _client.OnDisconnected += HandleDisconnect;
    }

    private void HandleDisconnect()
    {
        HideAllPanels();
        gameObject.SetActive(false);
    }

    private void CleanupSubscriptions()
    {
        if (_client != null)
        {
            _client.OnDisconnected -= HandleDisconnect;
            _client.OnTutorialReady -= HandleTutorialReady;
            _client.OnGameStart -= HandleGameStart;
            _client.OnPlayCardSent -= HandlePlayCardSent;
            _client.OnGameResolve -= HandleResolve;
            _client.OnResolveAnimComplete -= HandleResolveAnimComplete;
            _client.OnGameEnd -= HandleGameEnd;
        }
    }

    private void StopFlow()
    {
        UnbindPanel();
        if (_flowCoroutine != null)
        {
            StopCoroutine(_flowCoroutine);
            _flowCoroutine = null;
        }
    }

    private void HandleTutorialReady(TutorialReadyDTO info)
    {
        if (!_isActive || info == null || info.step != _currentStep) return;

        StopFlow();
        _flowCoroutine = StartCoroutine(TutorialFlowRoutine(info));
    }

    private IEnumerator TutorialFlowRoutine(TutorialReadyDTO info)
    {
        if (_gameController != null)
            yield return _gameController.PrepareTutorialGamePanel(info);

        if (_currentStep == 1)
        {
            yield return ShowPanelsSequentially(_introPanels);

            _blockEndTurn = true;
            _gameStarted = false;

            _animCompleteCount = 0;
            _stepResolved = false;
            SubscribeGameEvents();
            _client.SendTutorialProceed();

            yield return new WaitUntil(() => _gameStarted || !_isActive);

            yield return ShowPanel(_step1PlayPanel);

            yield return new WaitUntil(() => _stepResolved || !_isActive);

            _animCompleteTarget = 1;
            yield return WaitForAnimations();

            _stepResolved = false;
            _animCompleteCount = 0;
            _animCompleteTarget = 0;
            UnsubscribeGameEvents();
            _blockEndTurn = false;

            yield return ShowPanel(_step1DonePanel);

            yield return FadeOutAndReset();

            _currentStep = 2;
            _client.SendTutorialStart(2);
        }
        else if (_currentStep == 2)
        {
            yield return ShowPanel(_step2ResponsePanel);

            _blockConfirm = true;

            _animCompleteCount = 0;
            _stepResolved = false;
            SubscribeGameEvents();
            _client.SendTutorialProceed();

            yield return new WaitUntil(() => _stepResolved || !_isActive);

            _animCompleteTarget = 2;
            yield return WaitForAnimations();

            _stepResolved = false;
            _animCompleteCount = 0;
            _animCompleteTarget = 0;
            UnsubscribeGameEvents();
            _blockConfirm = false;

            yield return ShowPanel(_step2DonePanel);

            EndTutorial();
        }

        _flowCoroutine = null;
    }

    private IEnumerator WaitForAnimations()
    {
        float elapsed = 0;
        while (_isActive && _animCompleteCount < _animCompleteTarget && elapsed < 15f)
        {
            if (_client != null && !_client.IsReconnecting) elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private void SubscribeGameEvents()
    {
        if (_client == null) return;
        _client.OnGameStart += HandleGameStart;
        _client.OnPlayCardSent += HandlePlayCardSent;
        _client.OnGameResolve += HandleResolve;
        _client.OnResolveAnimComplete += HandleResolveAnimComplete;
        _client.OnGameEnd += HandleGameEnd;
    }

    private void UnsubscribeGameEvents()
    {
        if (_client == null) return;
        _client.OnGameStart -= HandleGameStart;
        _client.OnPlayCardSent -= HandlePlayCardSent;
        _client.OnGameResolve -= HandleResolve;
        _client.OnResolveAnimComplete -= HandleResolveAnimComplete;
        _client.OnGameEnd -= HandleGameEnd;
    }

    private void HandlePlayCardSent()
    {
        if (!_isActive) return;
        if (_currentStep != 1) return;

        // A play after dismissing the hint must not dismiss the next panel.
        if (_step1PlayPanel != null && _step1PlayPanel.activeInHierarchy)
            _pendingAutoClose = true;
    }

    private void HandleGameStart(ClientGameState state)
    {
        if (!_isActive) return;
        _gameStarted = true;
    }

    private void HandleResolve(ResolveDTO info)
    {
        if (!_isActive) return;
        _stepResolved = true;
    }

    private void HandleGameEnd(GameEndInfo info)
    {
        if (!_isActive) return;
        _stepResolved = true;
    }

    private void HandleResolveAnimComplete()
    {
        if (!_isActive) return;
        _animCompleteCount++;
    }

    private IEnumerator ShowPanelsSequentially(GameObject[] panels)
    {
        if (panels == null) yield break;

        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] == null) continue;
            yield return ShowPanel(panels[i]);
        }
    }

    private IEnumerator ShowPanel(GameObject panel)
    {
        if (panel == null) yield break;

        panel.SetActive(true);
        var cg = UIHelper.GetOrAddCanvasGroup(panel);
        bool confirmed = false;
        _panelButton = FindConfirmButton(panel);
        if (_panelButton != null)
        {
            _panelButton.transform.SetAsLastSibling();
            _panelAction = () => confirmed = true;
            _panelButton.onClick.AddListener(_panelAction);
        }
        else confirmed = true;

        yield return UIAnimationHelper.FadeIn(cg, 0.3f);
        yield return new WaitUntil(() => confirmed || _pendingAutoClose || !_isActive);
        UnbindPanel();
        _pendingAutoClose = false;

        if (panel != null && panel.activeSelf && cg != null)
            yield return UIAnimationHelper.FadeOut(cg, 0.2f);

        if (panel != null)
            panel.SetActive(false);
    }

    private Button FindConfirmButton(GameObject panel)
    {
        if (panel == null) return null;
        var btn = panel.GetComponentInChildren<Button>();
        return btn;
    }

    private IEnumerator FadeOutAndReset()
    {
        if (_gameController != null)
        {
            var gcCg = _gameController.GetComponent<CanvasGroup>();
            if (gcCg != null)
            {
                float elapsed = 0f;
                while (elapsed < 0.4f)
                {
                    if (_gameController == null) yield break;
                    elapsed += Time.deltaTime;
                    gcCg.alpha = Mathf.Lerp(1f, 0f, elapsed / 0.4f);
                    yield return null;
                }
                gcCg.alpha = 0f;
            }

            _gameController.ResetForTutorial();
        }
    }

    private void EndTutorial(bool completed = true)
    {
        _isActive = false;
        _blockEndTurn = false;
        _blockConfirm = false;

        CleanupSubscriptions();
        StopFlow();

        if (completed)
        {
            _client?.SendTutorialComplete();
            OnTutorialComplete?.Invoke();
        }
        else _client?.LeaveRoom();

        if (_gameController != null)
        {
            var gcCg = _gameController.GetComponent<CanvasGroup>();
            if (gcCg != null)
                gcCg.alpha = 0f;

            _gameController.ResetForTutorial();
            _gameController.gameObject.SetActive(false);
        }

        if (_mainPage != null)
        {
            _mainPage.SetActive(true);
            UIHelper.GetOrAddCanvasGroup(_mainPage).alpha = 1f;
        }
        gameObject.SetActive(false);
    }

    private void HideAllPanels()
    {
        HidePanel(_step1PlayPanel);
        HidePanel(_step1DonePanel);
        HidePanel(_step2ResponsePanel);
        HidePanel(_step2DonePanel);

        if (_introPanels != null)
        {
            foreach (var p in _introPanels)
                HidePanel(p);
        }
    }

    private void HidePanel(GameObject panel)
    {
        if (panel != null) panel.SetActive(false);
    }
}
