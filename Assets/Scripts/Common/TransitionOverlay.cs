using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;
using System.Collections.Generic;

public class TransitionOverlay : MonoBehaviour
{
    public class RenderTask
    {
        public string Name;
        public Func<bool> IsComplete;
    }

    [SerializeField] private float _fadeInDuration = 0.4f;
    [SerializeField] private float _fadeOutDuration = 0.4f;
    [SerializeField] private float _progressFadeOutDuration = 0.3f;

    [SerializeField] private Image _backgroundImage;
    [SerializeField] private string[] _transitionTitles;
    [SerializeField] private string[] _transitionDescriptions;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Image _progressBarFill;
    [SerializeField] private CanvasGroup _progressBarGroup;

    private CanvasGroup _canvasGroup;
    private Coroutine _routine;

    private void Awake()
    {
        _canvasGroup = UIHelper.GetOrAddCanvasGroup(gameObject);
    }

    private void OnEnable()
    {
        var canvases = GetComponentsInChildren<Canvas>(true);
        if (canvases == null) return;
        foreach (var c in canvases)
        {
            c.gameObject.SetActive(true);
            c.sortingOrder = 999;
            UIHelper.EnsureCanvasScaler(c);
            UIHelper.EnsureGraphicRaycaster(c);
            if (c.isRootCanvas)
                UIHelper.EnsureRenderTextureAdapter(c);
            else
                UIHelper.EnsureRenderTextureRaycaster(c);
        }
    }

    public void ShowTransition(Action onComplete, Action setupAction = null, CanvasGroup targetPage = null, Action cleanupAction = null, List<RenderTask> renderTasks = null)
    {
        if (_backgroundImage != null)
        {
            _backgroundImage.color = Color.black;
            _backgroundImage.enabled = true;
        }

        if (_titleText != null)
        {
            if (_transitionTitles != null && _transitionTitles.Length > 0)
            {
                _titleText.text = _transitionTitles[UnityEngine.Random.Range(0, _transitionTitles.Length)];
                _titleText.enabled = true;
            }
            else _titleText.enabled = false;
        }

        if (_descriptionText != null)
        {
            if (_transitionDescriptions != null && _transitionDescriptions.Length > 0)
            {
                _descriptionText.text = _transitionDescriptions[UnityEngine.Random.Range(0, _transitionDescriptions.Length)];
                _descriptionText.enabled = true;
            }
            else _descriptionText.enabled = false;
        }

        if (_progressBarFill != null) _progressBarFill.fillAmount = 0f;
        if (_progressBarGroup != null) _progressBarGroup.alpha = 0f;

        gameObject.SetActive(true);
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = true;

        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Run(onComplete, setupAction, targetPage, cleanupAction, renderTasks));
    }

    [Obsolete("Use ShowTransition with renderTasks parameter instead")]
    public void ShowTransition(Action onComplete, Func<bool> waitUntilReady, Action setupAction = null, CanvasGroup targetPage = null, Action cleanupAction = null)
    {
        List<RenderTask> tasks = null;
        if (waitUntilReady != null)
            tasks = new List<RenderTask> { new RenderTask { Name = "", IsComplete = waitUntilReady } };
        ShowTransition(onComplete, setupAction, targetPage, cleanupAction, tasks);
    }

    private IEnumerator Run(Action onComplete, Action setupAction, CanvasGroup targetPage, Action cleanupAction, List<RenderTask> renderTasks)
    {
        yield return StartCoroutine(Fade(0f, 1f, _fadeInDuration, UIAnimationHelper.EaseOutCubic));

        setupAction?.Invoke();
        yield return null;

        if (targetPage != null) targetPage.alpha = 1f;
        yield return null;

        Canvas.ForceUpdateCanvases();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        if (_progressBarFill != null) _progressBarFill.fillAmount = 0.5f;
        if (_progressBarGroup != null) _progressBarGroup.alpha = 1f;

        if (renderTasks != null && renderTasks.Count > 0)
        {
            bool[] done = new bool[renderTasks.Count];
            int doneCount = 0;
            float timeout = 5f;
            float elapsed = 0f;

            while (doneCount < renderTasks.Count && elapsed < timeout)
            {
                for (int i = 0; i < renderTasks.Count; i++)
                {
                    if (!done[i] && renderTasks[i].IsComplete())
                    {
                        done[i] = true;
                        doneCount++;
                    }
                }

                if (_progressBarFill != null)
                    _progressBarFill.fillAmount = 0.5f + 0.4f * doneCount / renderTasks.Count;

                if (doneCount < renderTasks.Count)
                {
                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }
        }

        onComplete?.Invoke();

        if (_progressBarFill != null) _progressBarFill.fillAmount = 1f;
        yield return null;

        if (_progressBarGroup != null)
        {
            float e = 0f;
            float a = _progressBarGroup.alpha;
            while (e < _progressFadeOutDuration)
            {
                e += Time.deltaTime;
                _progressBarGroup.alpha = Mathf.Lerp(a, 0f, e / _progressFadeOutDuration);
                yield return null;
            }
            _progressBarGroup.alpha = 0f;
        }

        var bgLighting = FindObjectOfType<UIBackgroundLighting>();
        if (bgLighting != null) bgLighting.Paused = true;

        yield return StartCoroutine(Fade(1f, 0f, _fadeOutDuration, UIAnimationHelper.EaseInCubic));

        if (bgLighting != null) bgLighting.Paused = false;

        cleanupAction?.Invoke();
        _routine = null;
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator Fade(float from, float to, float duration, Func<float, float> ease)
    {
        if (_canvasGroup == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (this == null || gameObject == null) yield break;
            elapsed += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(from, to, ease(Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        if (_canvasGroup != null) _canvasGroup.alpha = to;
    }

    private void OnDisable()
    {
        if (_routine != null) { StopCoroutine(_routine); _routine = null; }
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
        }
    }

    private void OnDestroy()
    {
        if (_routine != null) { StopCoroutine(_routine); _routine = null; }
    }
}
