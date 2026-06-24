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

    [Header("音效")]
    [SerializeField] private AudioClip _transitionSound;
    [SerializeField] [Range(0f, 1f)] private float _soundVolume = 0.7f;

    [Header("叠加图片")]
    [SerializeField] private Sprite _overlaySprite;
    [SerializeField] private Color _overlayColor = new Color(1f, 1f, 1f, 0.5f);

    [Header("进度条")]
    [SerializeField] private Color _progressBarBgColor = new Color(0f, 0f, 0f, 0.5f);
    [SerializeField] private Color _progressBarFillColor = new Color(1f, 1f, 1f, 0.9f);
    [SerializeField] private float _progressBarWidth = 400f;
    [SerializeField] private float _progressBarHeight = 8f;
    [SerializeField] private Vector2 _progressBarOffset = new Vector2(0f, -200f);
    [SerializeField] private float _progressFadeOutDuration = 0.3f;
    [SerializeField] private float _progressSmoothSpeed = 2f;

    [Header("文本")]
    [SerializeField] private string[] _transitionTitles = new string[] { "加载中", "准备就绪", "即将开始" };
    [SerializeField] private string[] _transitionDescriptions = new string[] { "正在加载游戏资源", "初始化游戏状态", "准备游戏场景" };
    [SerializeField] private Font _textFont;
    [SerializeField] private int _titleFontSize = 36;
    [SerializeField] private int _descriptionFontSize = 18;
    [SerializeField] private Color _titleColor = Color.white;
    [SerializeField] private Color _descriptionColor = new Color(1f, 1f, 1f, 0.7f);
    [SerializeField] private Vector2 _titlePosition = new Vector2(0f, -150f);
    [SerializeField] private Vector2 _descriptionPosition = new Vector2(0f, -180f);

    [Header("暗色遮罩(Vignette)")]
    [SerializeField] private Color _vignetteColor = new Color(0f, 0f, 0f, 0.5f);
    [SerializeField] private float _vignetteScale = 1.6f;

    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _panel;
    private Image _bgImage;
    private Image _overlayImage;
    private Image _vignetteOverlay;
    private Image _progressBarBg;
    private Image _progressBarFill;
    private CanvasGroup _progressBarGroup;
    private Text _titleText;
    private Text _descriptionText;
    private Coroutine _transitionRoutine;
    private Sprite _vignetteSprite;
    private Func<bool> _waitUntilReady;
    private Action _setupAction;
    private float _currentProgress;
    private float _targetProgress;
    private Coroutine _progressSmoothRoutine;

    public void ShowTransition(Action onComplete, Func<bool> waitUntilReady = null, Action setupAction = null)
    {
        _waitUntilReady = waitUntilReady;
        _setupAction = setupAction;
        _currentProgress = 0f;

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

        if (_overlaySprite != null)
        {
            _overlayImage.sprite = _overlaySprite;
            _overlayImage.color = _overlayColor;
            _overlayImage.enabled = true;
        }
        else
        {
            _overlayImage.enabled = false;
        }

        if (_transitionTitles != null && _transitionTitles.Length > 0)
        {
            _titleText.text = _transitionTitles[UnityEngine.Random.Range(0, _transitionTitles.Length)];
            _titleText.enabled = true;
        }
        else
        {
            _titleText.enabled = false;
        }

        if (_transitionDescriptions != null && _transitionDescriptions.Length > 0)
        {
            _descriptionText.text = _transitionDescriptions[UnityEngine.Random.Range(0, _transitionDescriptions.Length)];
            _descriptionText.enabled = true;
        }
        else
        {
            _descriptionText.enabled = false;
        }

        _progressBarFill.fillAmount = 0f;
        _progressBarGroup.alpha = 0f;
        _currentProgress = 0f;

        if (_transitionSound != null)
        {
            AudioManager.PlaySFX(_transitionSound, _soundVolume);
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

        UIHelper.EnsureRenderTextureAdapter(_canvas);

        BuildVignetteSprite();
        EnsureVignetteOverlay();
        EnsurePanel();
        EnsureProgressBar();
        EnsureTextElements();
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

        Transform overlayTr = _panel.Find("OverlayImage");
        if (overlayTr == null)
        {
            var go = new GameObject("OverlayImage", typeof(RectTransform));
            go.transform.SetParent(_panel, false);
            overlayTr = go.transform;
        }
        var overlayRt = overlayTr as RectTransform;
        overlayRt.anchorMin = Vector2.zero;
        overlayRt.anchorMax = Vector2.one;
        overlayRt.offsetMin = Vector2.zero;
        overlayRt.offsetMax = Vector2.zero;

        _overlayImage = overlayTr.GetComponent<Image>();
        if (_overlayImage == null)
            _overlayImage = overlayTr.gameObject.AddComponent<Image>();
        _overlayImage.raycastTarget = false;
        _overlayImage.enabled = false;
    }

    private void EnsureProgressBar()
    {
        Transform barTr = _panel.Find("ProgressBar");
        if (barTr == null)
        {
            var go = new GameObject("ProgressBar", typeof(RectTransform));
            go.transform.SetParent(_panel, false);
            barTr = go.transform;
        }
        var barRt = barTr as RectTransform;
        barRt.anchorMin = new Vector2(0.5f, 0.5f);
        barRt.anchorMax = new Vector2(0.5f, 0.5f);
        barRt.pivot = new Vector2(0.5f, 0.5f);
        barRt.sizeDelta = new Vector2(_progressBarWidth, _progressBarHeight);
        barRt.anchoredPosition = _progressBarOffset;

        _progressBarGroup = barTr.GetComponent<CanvasGroup>();
        if (_progressBarGroup == null)
            _progressBarGroup = barTr.gameObject.AddComponent<CanvasGroup>();

        Transform bgTr = barTr.Find("Background");
        if (bgTr == null)
        {
            var go = new GameObject("Background", typeof(RectTransform));
            go.transform.SetParent(barTr, false);
            bgTr = go.transform;
        }
        var bgRt = bgTr as RectTransform;
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        _progressBarBg = bgTr.GetComponent<Image>();
        if (_progressBarBg == null)
            _progressBarBg = bgTr.gameObject.AddComponent<Image>();
        _progressBarBg.color = _progressBarBgColor;
        _progressBarBg.raycastTarget = false;

        Transform fillTr = barTr.Find("Fill");
        if (fillTr == null)
        {
            var go = new GameObject("Fill", typeof(RectTransform));
            go.transform.SetParent(barTr, false);
            fillTr = go.transform;
        }
        var fillRt = fillTr as RectTransform;
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;

        _progressBarFill = fillTr.GetComponent<Image>();
        if (_progressBarFill == null)
            _progressBarFill = fillTr.gameObject.AddComponent<Image>();
        _progressBarFill.color = _progressBarFillColor;
        _progressBarFill.type = Image.Type.Filled;
        _progressBarFill.fillMethod = Image.FillMethod.Horizontal;
        _progressBarFill.fillAmount = 0f;
        _progressBarFill.raycastTarget = false;
    }

    private void EnsureTextElements()
    {
        Transform textContainerTr = _panel.Find("TextContainer");
        if (textContainerTr == null)
        {
            var go = new GameObject("TextContainer", typeof(RectTransform));
            go.transform.SetParent(_panel, false);
            textContainerTr = go.transform;
        }
        var textContainerRt = textContainerTr as RectTransform;
        textContainerRt.anchorMin = Vector2.zero;
        textContainerRt.anchorMax = Vector2.one;
        textContainerRt.offsetMin = Vector2.zero;
        textContainerRt.offsetMax = Vector2.zero;

        Transform titleTr = textContainerTr.Find("Title");
        if (titleTr == null)
        {
            var go = new GameObject("Title", typeof(RectTransform));
            go.transform.SetParent(textContainerTr, false);
            titleTr = go.transform;
        }
        var titleRt = titleTr as RectTransform;
        titleRt.anchorMin = new Vector2(0.5f, 0.5f);
        titleRt.anchorMax = new Vector2(0.5f, 0.5f);
        titleRt.pivot = new Vector2(0.5f, 0.5f);
        titleRt.sizeDelta = new Vector2(800f, _titleFontSize * 2f);
        titleRt.anchoredPosition = _titlePosition;

        _titleText = titleTr.GetComponent<Text>();
        if (_titleText == null)
            _titleText = titleTr.gameObject.AddComponent<Text>();
        _titleText.alignment = TextAnchor.MiddleCenter;
        _titleText.fontSize = _titleFontSize;
        _titleText.color = _titleColor;
        _titleText.font = _textFont;
        _titleText.raycastTarget = false;

        textContainerTr.SetAsLastSibling();

        Transform descTr = textContainerTr.Find("Description");
        if (descTr == null)
        {
            var go = new GameObject("Description", typeof(RectTransform));
            go.transform.SetParent(textContainerTr, false);
            descTr = go.transform;
        }
        var descRt = descTr as RectTransform;
        descRt.anchorMin = new Vector2(0.5f, 0.5f);
        descRt.anchorMax = new Vector2(0.5f, 0.5f);
        descRt.pivot = new Vector2(0.5f, 0.5f);
        descRt.sizeDelta = new Vector2(800f, _descriptionFontSize * 2f);
        descRt.anchoredPosition = _descriptionPosition;

        _descriptionText = descTr.GetComponent<Text>();
        if (_descriptionText == null)
            _descriptionText = descTr.gameObject.AddComponent<Text>();
        _descriptionText.alignment = TextAnchor.MiddleCenter;
        _descriptionText.fontSize = _descriptionFontSize;
        _descriptionText.color = _descriptionColor;
        _descriptionText.font = _textFont;
        _descriptionText.raycastTarget = false;
    }

    public void SetProgress(float progress)
    {
        _targetProgress = Mathf.Clamp01(progress);
        if (_progressSmoothRoutine != null)
            StopCoroutine(_progressSmoothRoutine);
        _progressSmoothRoutine = StartCoroutine(SmoothProgressRoutine());
    }

    public void CompleteProgress()
    {
        _targetProgress = 1f;
        if (_progressSmoothRoutine != null)
            StopCoroutine(_progressSmoothRoutine);
        _progressSmoothRoutine = StartCoroutine(SmoothProgressRoutine(() => StartCoroutine(FadeOutProgressBar())));
    }

    private IEnumerator SmoothProgressRoutine(Action onComplete = null)
    {
        while (Mathf.Abs(_currentProgress - _targetProgress) > 0.001f)
        {
            _currentProgress = Mathf.Lerp(_currentProgress, _targetProgress, Time.deltaTime * _progressSmoothSpeed);
            if (_progressBarFill != null)
                _progressBarFill.fillAmount = _currentProgress;
            yield return null;
        }

        _currentProgress = _targetProgress;
        if (_progressBarFill != null)
            _progressBarFill.fillAmount = _currentProgress;

        _progressSmoothRoutine = null;
        onComplete?.Invoke();
    }

    private IEnumerator FadeOutProgressBar()
    {
        float elapsed = 0f;
        float startAlpha = _progressBarGroup.alpha;

        while (elapsed < _progressFadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _progressFadeOutDuration;
            _progressBarGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }

        _progressBarGroup.alpha = 0f;
    }

    private IEnumerator TransitionRoutine(Action onComplete)
    {
        yield return StartCoroutine(SlideAndFadeIn());

        _progressBarFill.fillAmount = 0f;
        _currentProgress = 0f;
        _progressBarGroup.alpha = 1f;

        if (_setupAction != null)
        {
            _setupAction();
            _setupAction = null;
        }

        float stayElapsed = 0f;
        float readyWaitTimeout = 5f;
        float readyElapsed = 0f;

        while (stayElapsed < _stayDuration || (_waitUntilReady != null && !_waitUntilReady() && readyElapsed < readyWaitTimeout))
        {
            stayElapsed += Time.deltaTime;
            readyElapsed += Time.deltaTime;

            float totalDuration = Mathf.Max(_stayDuration, _waitUntilReady != null ? readyWaitTimeout : _stayDuration);
            float progress = Mathf.Clamp01(readyElapsed / totalDuration);
            _progressBarFill.fillAmount = progress;
            _currentProgress = progress;

            yield return null;
        }

        _progressBarFill.fillAmount = 1f;
        _currentProgress = 1f;
        yield return StartCoroutine(FadeOutProgressBar());

        onComplete?.Invoke();

        yield return null;
        yield return null;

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
        if (_transitionRoutine != null) { StopCoroutine(_transitionRoutine); _transitionRoutine = null; }
        if (_progressSmoothRoutine != null) { StopCoroutine(_progressSmoothRoutine); _progressSmoothRoutine = null; }
    }
}
