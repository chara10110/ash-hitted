using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class TransitionOverlay : MonoBehaviour
{
    [SerializeField] private Sprite[] _backgroundSprites;
    [SerializeField] private float _slideInDuration = 0.5f;
    [SerializeField] private float _stayDuration = 1.5f;
    [SerializeField] private float _slideOutDuration = 0.4f;

    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _panel;
    private Image _bgImage;
    private Coroutine _transitionRoutine;

    public void ShowTransition(Action onComplete)
    {
        EnsureComponents();

        if (_backgroundSprites != null && _backgroundSprites.Length > 0)
        {
            _bgImage.sprite = _backgroundSprites[UnityEngine.Random.Range(0, _backgroundSprites.Length)];
            _bgImage.color = Color.white;
            _bgImage.enabled = true;
        }
        else
        {
            _bgImage.enabled = false;
        }

        gameObject.SetActive(true);
        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;

        _panel.anchoredPosition = new Vector2(0f, 1080f);

        if (_transitionRoutine != null) StopCoroutine(_transitionRoutine);
        _transitionRoutine = StartCoroutine(TransitionRoutine(onComplete));
    }

    private void EnsureComponents()
    {
        if (_canvas != null) return;

        _canvas = GetComponent<Canvas>();
        if (_canvas == null)
            _canvas = gameObject.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 999;

        var scaler = GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1.0f;
        }

        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();

        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        Transform panelTr = transform.Find("Panel");
        if (panelTr == null)
        {
            var go = new GameObject("Panel", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            panelTr = go.transform;
        }
        _panel = panelTr as RectTransform;
        _panel.anchorMin = Vector2.zero;
        _panel.anchorMax = Vector2.one;
        _panel.pivot = new Vector2(0.5f, 0.5f);
        _panel.offsetMin = Vector2.zero;
        _panel.offsetMax = Vector2.zero;

        var panelImg = _panel.GetComponent<Image>();
        if (panelImg != null)
            Destroy(panelImg);

        Transform imgTr = _panel.Find("BgImage");
        if (imgTr == null)
        {
            var go = new GameObject("BgImage", typeof(RectTransform));
            go.transform.SetParent(_panel, false);
            imgTr = go.transform;
        }
        var imgRt = imgTr as RectTransform;
        imgRt.anchorMin = Vector2.zero;
        imgRt.anchorMax = Vector2.one;
        imgRt.offsetMin = Vector2.zero;
        imgRt.offsetMax = Vector2.zero;

        _bgImage = imgTr.GetComponent<Image>();
        if (_bgImage == null)
            _bgImage = imgTr.gameObject.AddComponent<Image>();
        _bgImage.raycastTarget = false;
    }

    private IEnumerator TransitionRoutine(Action onComplete)
    {
        yield return StartCoroutine(SlideTo(0f, _slideInDuration));
        yield return new WaitForSeconds(_stayDuration);
        onComplete?.Invoke();
        yield return StartCoroutine(SlideTo(1080f, _slideOutDuration));
        Finish();
    }

    private IEnumerator SlideTo(float targetY, float duration)
    {
        float elapsed = 0f;
        float startY = _panel.anchoredPosition.y;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInOutQuad(Mathf.Clamp01(elapsed / duration));
            _panel.anchoredPosition = new Vector2(0f, Mathf.Lerp(startY, targetY, t));
            yield return null;
        }
        _panel.anchoredPosition = new Vector2(0f, targetY);
    }

    private void Finish()
    {
        gameObject.SetActive(false);
        _canvasGroup.blocksRaycasts = false;
    }

    private void OnDestroy()
    {
        if (_transitionRoutine != null) StopCoroutine(_transitionRoutine);
    }
}
