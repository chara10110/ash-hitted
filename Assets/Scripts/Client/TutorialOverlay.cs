using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class TutorialOverlay : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private Canvas _overlayCanvas;
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("遮罩（四块黑色半透明 Image，铺满 Canvas）")]
    [SerializeField] private Image _maskTop;
    [SerializeField] private Image _maskBottom;
    [SerializeField] private Image _maskLeft;
    [SerializeField] private Image _maskRight;

    [Header("高亮边框（Image，Type=Sliced，默认禁用）")]
    [SerializeField] private Image _highlightBorder;

    [Header("气泡提示")]
    [SerializeField] private RectTransform _bubbleRoot;
    [SerializeField] private TMP_Text _bubbleText;
    [SerializeField] private CanvasGroup _bubbleGroup;

    [Header("跳过按钮")]
    [SerializeField] private Button _skipButton;

    [Header("动画参数")]
    [SerializeField] private float _fadeInDuration = 0.25f;
    [SerializeField] private float _fadeOutDuration = 0.2f;
    [SerializeField] private float _highlightPadding = 12f;
    [SerializeField] private float _borderPulseMin = 0.4f;
    [SerializeField] private float _borderPulseMax = 1f;
    [SerializeField] private float _borderPulseSpeed = 2.5f;
    [SerializeField] private float _bubbleGap = 20f;

    private RectTransform _canvasRect;
    private Coroutine _fadeCoroutine;
    private Coroutine _pulseCoroutine;
    private bool _isShowing;
    private RectTransform _cachedTarget;

    public event System.Action OnSkipClicked;
    public bool IsShowing => _isShowing;

    private void Awake()
    {
        if (_overlayCanvas != null)
            _canvasRect = _overlayCanvas.GetComponent<RectTransform>();

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
        }

        if (_skipButton != null)
            _skipButton.onClick.AddListener(HandleSkipClicked);

        gameObject.SetActive(false);
    }

    public void Show(RectTransform target, string message)
    {
        if (target == null) return;

        gameObject.SetActive(true);
        _isShowing = true;
        _cachedTarget = target;

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = true;

        UpdateMaskRects(target);
        PositionBubble(target);
        UpdateHighlightBorder(target);

        if (_bubbleText != null)
            _bubbleText.text = message ?? string.Empty;

        StartFadeIn();
        StartPulseBorder();
    }

    public void UpdateTarget(RectTransform target)
    {
        if (!_isShowing || target == null) return;

        _cachedTarget = target;
        UpdateMaskRects(target);
        PositionBubble(target);
        UpdateHighlightBorder(target);
    }

    public void SetMessage(string message)
    {
        if (_bubbleText != null)
            _bubbleText.text = message ?? string.Empty;
    }

    public void Hide()
    {
        if (!_isShowing) return;

        StopPulseBorder();
        StartFadeOut();
    }

    public void HideImmediate()
    {
        StopPulseBorder();

        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }

        _isShowing = false;
        _cachedTarget = null;

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
        }

        if (_highlightBorder != null)
            _highlightBorder.enabled = false;

        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }
        StopPulseBorder();
        _isShowing = false;

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
        }
    }

    private void OnDestroy()
    {
        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        if (_pulseCoroutine != null) StopCoroutine(_pulseCoroutine);
    }

    private void HandleSkipClicked()
    {
        OnSkipClicked?.Invoke();
    }

    private Vector2 GetTargetScreenRect(RectTransform target, out Vector2 screenCenter, out Vector2 screenSize)
    {
        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);

        Camera cam = null;
        Canvas targetCanvas = target.GetComponentInParent<Canvas>();
        if (targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = targetCanvas.worldCamera;

        Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
        Vector2 topRight = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);

        float scaleX = _canvasRect.rect.width / Screen.width;
        float scaleY = _canvasRect.rect.height / Screen.height;

        Vector2 localBottomLeft = new Vector2(bottomLeft.x * scaleX, bottomLeft.y * scaleY);
        Vector2 localTopRight = new Vector2(topRight.x * scaleX, topRight.y * scaleY);

        screenCenter = (localBottomLeft + localTopRight) * 0.5f;
        screenSize = localTopRight - localBottomLeft;

        return localBottomLeft;
    }

    private void UpdateMaskRects(RectTransform target)
    {
        if (_maskTop == null || _maskBottom == null || _maskLeft == null || _maskRight == null) return;
        if (_canvasRect == null) return;

        float canvasW = _canvasRect.rect.width;
        float canvasH = _canvasRect.rect.height;

        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);
        Camera cam = null;
        Canvas targetCanvas = target.GetComponentInParent<Canvas>();
        if (targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = targetCanvas.worldCamera;

        float scaleX = canvasW / Screen.width;
        float scaleY = canvasH / Screen.height;

        Vector2 sBL = new Vector2(
            RectTransformUtility.WorldToScreenPoint(cam, corners[0]).x * scaleX,
            RectTransformUtility.WorldToScreenPoint(cam, corners[0]).y * scaleY);
        Vector2 sTR = new Vector2(
            RectTransformUtility.WorldToScreenPoint(cam, corners[2]).x * scaleX,
            RectTransformUtility.WorldToScreenPoint(cam, corners[2]).y * scaleY);

        float pad = _highlightPadding;
        float left = sBL.x - pad;
        float right = sTR.x + pad;
        float bottom = sBL.y - pad;
        float top = sTR.y + pad;

        SetMaskRect(_maskTop, 0f, top, canvasW, canvasH - top);
        SetMaskRect(_maskBottom, 0f, 0f, canvasW, bottom);
        SetMaskRect(_maskLeft, 0f, top, left, top - bottom);
        SetMaskRect(_maskRight, right, top, canvasW - right, top - bottom);
    }

    private void SetMaskRect(Image mask, float x, float y, float width, float height)
    {
        if (mask == null) return;
        var rt = mask.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(Mathf.Max(0f, width), Mathf.Max(0f, height));
    }

    private void UpdateHighlightBorder(RectTransform target)
    {
        if (_highlightBorder == null || _canvasRect == null) return;

        float canvasW = _canvasRect.rect.width;
        float canvasH = _canvasRect.rect.height;

        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);

        Camera cam = null;
        Canvas targetCanvas = target.GetComponentInParent<Canvas>();
        if (targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = targetCanvas.worldCamera;

        float scaleX = canvasW / Screen.width;
        float scaleY = canvasH / Screen.height;

        Vector2 sBL = new Vector2(
            RectTransformUtility.WorldToScreenPoint(cam, corners[0]).x * scaleX,
            RectTransformUtility.WorldToScreenPoint(cam, corners[0]).y * scaleY);
        Vector2 sTR = new Vector2(
            RectTransformUtility.WorldToScreenPoint(cam, corners[2]).x * scaleX,
            RectTransformUtility.WorldToScreenPoint(cam, corners[2]).y * scaleY);

        float pad = _highlightPadding;
        float left = sBL.x - pad;
        float bottom = sBL.y - pad;
        float width = (sTR.x + pad) - left;
        float height = (sTR.y + pad) - bottom;

        var rt = _highlightBorder.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.zero;
        rt.pivot = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(left, bottom);
        rt.sizeDelta = new Vector2(Mathf.Max(0f, width), Mathf.Max(0f, height));
        _highlightBorder.enabled = true;
    }

    private void PositionBubble(RectTransform target)
    {
        if (_bubbleRoot == null || _canvasRect == null) return;

        float canvasW = _canvasRect.rect.width;
        float canvasH = _canvasRect.rect.height;

        GetTargetScreenRect(target, out Vector2 screenCenter, out Vector2 screenSize);

        float bubblePreferredHeight = LayoutUtility.GetPreferredHeight(_bubbleRoot);
        if (bubblePreferredHeight <= 0f)
            bubblePreferredHeight = 100f;

        float bubbleW = _bubbleRoot.sizeDelta.x;
        float bubbleH = bubblePreferredHeight;

        float bubbleX = screenCenter.x - bubbleW * 0.5f;
        float bubbleY;

        if (screenCenter.y > canvasH * 0.5f)
        {
            bubbleY = screenCenter.y - screenSize.y * 0.5f - _bubbleGap;
            _bubbleRoot.pivot = new Vector2(0.5f, 1f);
        }
        else
        {
            bubbleY = screenCenter.y + screenSize.y * 0.5f + _bubbleGap;
            _bubbleRoot.pivot = new Vector2(0.5f, 0f);
        }

        bubbleX = Mathf.Clamp(bubbleX, 10f, canvasW - bubbleW - 10f);
        bubbleY = Mathf.Clamp(bubbleY, bubbleH + 10f, canvasH - 10f);

        _bubbleRoot.anchoredPosition = new Vector2(bubbleX, bubbleY);
    }

    private void StartFadeIn()
    {
        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = StartCoroutine(FadeInRoutine());
    }

    private void StartFadeOut()
    {
        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        if (_canvasGroup == null) yield break;
        yield return UIAnimationHelper.FadeIn(_canvasGroup, _fadeInDuration);
        _fadeCoroutine = null;
    }

    private IEnumerator FadeOutRoutine()
    {
        if (_canvasGroup == null) yield break;
        yield return UIAnimationHelper.FadeOut(_canvasGroup, _fadeOutDuration);

        _isShowing = false;
        _cachedTarget = null;
        _canvasGroup.blocksRaycasts = false;

        if (_highlightBorder != null)
            _highlightBorder.enabled = false;

        gameObject.SetActive(false);
        _fadeCoroutine = null;
    }

    private void StartPulseBorder()
    {
        StopPulseBorder();
        _pulseCoroutine = StartCoroutine(PulseBorderRoutine());
    }

    private void StopPulseBorder()
    {
        if (_pulseCoroutine != null)
        {
            StopCoroutine(_pulseCoroutine);
            _pulseCoroutine = null;
        }
    }

    private IEnumerator PulseBorderRoutine()
    {
        if (_highlightBorder == null) yield break;

        Color baseColor = _highlightBorder.color;
        float elapsed = 0f;

        while (true)
        {
            if (this == null || gameObject == null) yield break;

            elapsed += Time.deltaTime;
            float t = (Mathf.Sin(elapsed * _borderPulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
            float alpha = Mathf.Lerp(_borderPulseMin, _borderPulseMax, t);

            if (_highlightBorder != null)
                _highlightBorder.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }
    }
}
