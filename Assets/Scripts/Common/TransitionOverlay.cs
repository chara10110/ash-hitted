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

    [Header("暗色遮罩(Vignette)")]
    [SerializeField] private Color _vignetteColor = new Color(0f, 0f, 0f, 0.5f);
    [SerializeField] private float _vignetteScale = 1.6f;

    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _panel;
    private Image _bgImage;
    private Image _vignetteOverlay;
    private Coroutine _transitionRoutine;
    private Sprite _vignetteSprite;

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

        _vignetteOverlay.sprite = _vignetteSprite;
        _vignetteOverlay.color = new Color(_vignetteColor.r, _vignetteColor.g, _vignetteColor.b, 0f);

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

        BuildVignetteSprite();
        EnsureVignetteOverlay();
        EnsurePanel();
    }

    private void BuildVignetteSprite()
    {
        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float radius = half / _vignetteScale;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - half;
                float dy = y + 0.5f - half;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01((dist - radius * 0.3f) / (radius * 0.7f));
                alpha = Mathf.SmoothStep(0f, 1f, alpha);
                alpha *= _vignetteColor.a;
                tex.SetPixel(x, y, new Color(_vignetteColor.r, _vignetteColor.g, _vignetteColor.b, alpha));
            }
        }

        tex.Apply();
        _vignetteSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private void EnsureVignetteOverlay()
    {
        Transform overlayTr = transform.Find("Vignette");
        if (overlayTr == null)
        {
            var go = new GameObject("Vignette", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            overlayTr = go.transform;
        }

        var rt = overlayTr as RectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.SetAsFirstSibling();

        _vignetteOverlay = overlayTr.GetComponent<Image>();
        if (_vignetteOverlay == null)
            _vignetteOverlay = overlayTr.gameObject.AddComponent<Image>();
        _vignetteOverlay.color = new Color(0f, 0f, 0f, 0f);
        _vignetteOverlay.raycastTarget = false;
    }

    private void EnsurePanel()
    {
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
        yield return StartCoroutine(SlideAndFadeIn());
        yield return new WaitForSeconds(_stayDuration);
        onComplete?.Invoke();
        yield return StartCoroutine(SlideAndFadeOut());
        Finish();
    }

    private IEnumerator SlideAndFadeIn()
    {
        float elapsed = 0f;
        float startY = _panel.anchoredPosition.y;
        float duration = _slideInDuration;
        float panelDelay = 0.08f;

        while (elapsed < duration + panelDelay)
        {
            elapsed += Time.deltaTime;

            float vignetteT = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(elapsed / duration));
            _vignetteOverlay.color = new Color(
                _vignetteColor.r, _vignetteColor.g, _vignetteColor.b,
                Mathf.Lerp(0f, _vignetteColor.a, vignetteT));

            float panelElapsed = elapsed - panelDelay;
            if (panelElapsed > 0f)
            {
                float panelT = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(panelElapsed / duration));
                _panel.anchoredPosition = new Vector2(0f, Mathf.Lerp(startY, 0f, panelT));
            }

            yield return null;
        }

        _panel.anchoredPosition = Vector2.zero;

        _vignetteOverlay.color = _vignetteColor;
    }

    private IEnumerator SlideAndFadeOut()
    {
        float elapsed = 0f;
        float startY = _panel.anchoredPosition.y;
        float duration = _slideOutDuration;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float panelT = UIAnimationHelper.EaseInCubic(Mathf.Clamp01(elapsed / duration));
            _panel.anchoredPosition = new Vector2(0f, Mathf.Lerp(startY, 1080f, panelT));

            float vignetteElapsed = Mathf.Max(0f, elapsed - 0.08f);
            float vignetteT = UIAnimationHelper.EaseInCubic(Mathf.Clamp01(vignetteElapsed / duration));
            _vignetteOverlay.color = new Color(
                _vignetteColor.r, _vignetteColor.g, _vignetteColor.b,
                Mathf.Lerp(_vignetteColor.a, 0f, vignetteT));

            yield return null;
        }

        _panel.anchoredPosition = new Vector2(0f, 1080f);

        _vignetteOverlay.color = new Color(0f, 0f, 0f, 0f);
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
