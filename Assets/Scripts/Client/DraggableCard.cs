using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class DraggableCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static Transform CenterDropZone;
    public static Transform StartDragZone;
    public static System.Action<int, DraggableCard> OnCardDroppedOnCenter;
    public static bool DropAllowed;
    public static System.Func<int, bool> CanDragCard;

    public int HandIndex;

    [Header("Home Position")]
    public Vector2 HomePosition;
    public float FixedAngle;

    public Vector3 RestingScale { get; private set; }

    [Header("Pickup Settings")]
    [SerializeField] private float _pickupLiftDistance = 36f;
    [SerializeField] private float _pickupScaleMultiplier = 1.25f;
    [SerializeField] private float _pickupDuration = 0.15f;
    [SerializeField] private float _pickupRotationRange = 3f;

    [Header("Pickup Shadow")]
    [SerializeField] private Vector2 _pickupShadowOffset = new Vector2(22f, -22f);
    [SerializeField] private float _pickupShadowAlpha = 0.5f;

    [Header("Return Settings")]
    [SerializeField] private float _returnDuration = 0.3f;

    [Header("Drag Glow")]
    [SerializeField] private float _dragGlowExtend = 22f;
    [SerializeField] private float _dragGlowBreathPeriod = 1.2f;
    [SerializeField] private float _dragGlowAlphaMin = 0.6f;
    [SerializeField] private float _dragGlowAlphaMax = 0.95f;

    private Canvas _rootCanvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;
    private Image _cardImage;
    private FloatingCard _floatingCard;
    private HoverableCard _hoverableCard;

    private Transform _originalParent;
    private int _originalSiblingIndex;
    private Vector3 _originalScale;
    private Vector2 _pointerOffset;
    private Vector2 _originalCanvasPosition;

    private Color _originalColor = Color.white;
    private static readonly Color DragHighlightColor = new Color(1f, 1f, 1f, 0.85f);
    private static readonly Color DropZoneHighlightColor = new Color(0.3f, 0.7f, 1f, 0.6f);

    private static Image _centerDropZoneImage;
    private static Color _centerDropZoneOriginalColor;

    private Coroutine _returnCoroutine;
    private bool _isReturning;

    private GameObject _dragGlowGo;
    private Image _dragGlowImage;
    private Coroutine _dragGlowCoroutine;



    public static readonly Color InstantPlayableGlowColor = new Color(0.1f, 0.4f, 1f, 1f);
    public static readonly Color RespondFlameColor = new Color(1f, 0.35f, 0.02f, 1f);

    private void Awake()
    {
        _rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
        _cardImage = GetComponent<Image>();
        _floatingCard = GetComponent<FloatingCard>();
        _hoverableCard = GetComponent<HoverableCard>();

        HomePosition = _rectTransform.anchoredPosition;
    }

    private void Start()
    {
        RestingScale = transform.localScale;
    }

    public void SetDraggable(bool canDrag)
    {
        if (_cardImage != null)
            _cardImage.raycastTarget = canDrag;
    }

    public void SetRespondFlame(bool active)
    {
        if (_floatingCard != null)
            _floatingCard.SetPlayableGlow(active, RespondFlameColor);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!DropAllowed) return;
        if (CanDragCard != null && !CanDragCard(HandIndex)) return;

        Camera cam = _rootCanvas.worldCamera;
        var cardCanvas = GetComponent<Canvas>();
        Debug.Log($"[DragBegin] name={name} pos={_rectTransform.position} anchored={_rectTransform.anchoredPosition} localPos={_rectTransform.localPosition} " +
            $"hasCanvas={cardCanvas != null} canvasRenderMode={(cardCanvas != null ? cardCanvas.renderMode.ToString() : "N/A")} " +
            $"rootCanvasRenderMode={_rootCanvas.renderMode} parent={transform.parent?.name}");
        Vector2 cardScreenPos = RectTransformUtility.WorldToScreenPoint(cam, _rectTransform.position);
        Debug.Log($"[DragBegin] cardScreenPos={cardScreenPos}");

        if (_hoverableCard != null)
            _hoverableCard.OnDragBegin();

        if (_floatingCard != null)
            _floatingCard.Paused = true;

        if (_returnCoroutine != null)
        {
            StopCoroutine(_returnCoroutine);
            _returnCoroutine = null;
        }

        if (_isReturning)
        {
            DestroyDragGlow();

            transform.SetParent(_originalParent, false);
            transform.SetSiblingIndex(_originalSiblingIndex);
            transform.localScale = RestingScale;
            transform.rotation = Quaternion.Euler(0f, 0f, FixedAngle);
            _rectTransform.anchoredPosition = HomePosition;

            if (_cardImage != null)
                _cardImage.color = _originalColor;

            if (_floatingCard != null)
            {
                _floatingCard.Paused = false;
                _floatingCard.ResetBasePosition();
            }

            if (_hoverableCard != null)
                _hoverableCard.OnDragEnd();

            _isReturning = false;

            if (_hoverableCard != null)
                _hoverableCard.OnDragBegin();

            if (_floatingCard != null)
                _floatingCard.Paused = true;

            cardScreenPos = RectTransformUtility.WorldToScreenPoint(cam, _rectTransform.position);
        }

        AudioManager.PlaySFX(AudioManager.Instance?.PlayCardSound);

        _originalParent = transform.parent;
        _originalSiblingIndex = transform.GetSiblingIndex();
        _originalScale = transform.localScale;

        RectTransform canvasRect = _rootCanvas.transform as RectTransform;
        RectTransform parentRect = _originalParent as RectTransform;

        Vector3 homeWorldPos = parentRect != null
            ? parentRect.TransformPoint(HomePosition)
            : _rectTransform.position;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(_rootCanvas.worldCamera, homeWorldPos),
            _rootCanvas.worldCamera,
            out _originalCanvasPosition);

        float randomRotation = Random.Range(-_pickupRotationRange, _pickupRotationRange);

        transform.SetParent(_rootCanvas.transform, true);
        transform.SetAsLastSibling();
        Debug.Log($"[DragBegin] afterSetParent anchored={_rectTransform.anchoredPosition} pos={_rectTransform.position}");

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, cardScreenPos, cam, out Vector2 correctedLocal))
        {
            _rectTransform.anchoredPosition = correctedLocal;
            Debug.Log($"[DragBegin] correctedLocal={correctedLocal} finalAnchored={_rectTransform.anchoredPosition}");
        }

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = false;

        if (_cardImage != null)
        {
            _originalColor = _cardImage.color;
            _cardImage.color = DragHighlightColor;
        }

        HighlightDropZone(true);

        CreateDragGlow();

        Vector2 rtPos = RenderTextureAdapterManager.ConvertScreenPoint(eventData.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, rtPos, _rootCanvas.worldCamera, out Vector2 pointerPos);
        _pointerOffset = _rectTransform.anchoredPosition - pointerPos;
        Debug.Log($"[DragBegin] pointerPos={pointerPos} pointerOffset={_pointerOffset} finalAnchored={_rectTransform.anchoredPosition}");

        _returnCoroutine = StartCoroutine(PickupAnimation(randomRotation, canvasRect, eventData));
    }

    private IEnumerator PickupAnimation(float targetRotation, RectTransform canvasRect, PointerEventData eventData)
    {
        Vector2 startPos = _rectTransform.anchoredPosition;
        Vector2 targetPos = startPos + new Vector2(0f, _pickupLiftDistance);
        Vector3 startScale = _originalScale;
        Vector3 targetScale = _originalScale * _pickupScaleMultiplier;

        Vector2 startShadowOffset = _floatingCard != null ? _floatingCard.GetShadowOffset() : Vector2.zero;
        float startShadowAlpha = _floatingCard != null ? _floatingCard.GetShadowAlpha() : 0f;

        float elapsed = 0f;
        while (elapsed < _pickupDuration)
        {
            if (this == null || gameObject == null) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(elapsed / _pickupDuration));

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, targetRotation, t));

            if (_floatingCard != null)
            {
                Vector2 shadowOff = Vector2.Lerp(startShadowOffset, _pickupShadowOffset, t);
                float shadowA = Mathf.Lerp(startShadowAlpha, _pickupShadowAlpha, t);
                _floatingCard.SetShadowValues(shadowOff, shadowA);
            }

            yield return null;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!DropAllowed) return;
        RectTransform canvasRect = _rootCanvas.transform as RectTransform;
        Vector2 rtPos = RenderTextureAdapterManager.ConvertScreenPoint(eventData.position);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            rtPos,
            _rootCanvas.worldCamera,
            out Vector2 localPoint))
        {
            _rectTransform.anchoredPosition = localPoint + _pointerOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!DropAllowed) return;
        bool droppedOnCenter = DropAllowed && CardOverlapsCenterZone();

        if (droppedOnCenter)
        {
            DestroyDragGlow();
            OnCardDroppedOnCenter?.Invoke(HandIndex, this);
            HighlightDropZone(false);
            return;
        }

        DestroyDragGlow();
        HighlightDropZone(false);

        if (_returnCoroutine != null)
            StopCoroutine(_returnCoroutine);
        _returnCoroutine = StartCoroutine(ReturnToOriginalPosition());
    }

    private IEnumerator ReturnToOriginalPosition()
    {
        _isReturning = true;
        float startTime = Time.time;
        Vector2 startPos = _rectTransform.anchoredPosition;
        Vector2 targetPos = _originalCanvasPosition;
        Vector3 startScale = transform.localScale;
        float startRotationZ = transform.rotation.eulerAngles.z;
        if (startRotationZ > 180f) startRotationZ -= 360f;

        Vector2 startShadowOffset = _floatingCard != null ? _floatingCard.GetShadowOffset() : Vector2.zero;
        float startShadowAlpha = _floatingCard != null ? _floatingCard.GetShadowAlpha() : 0f;

        float elapsed = 0f;
        while (elapsed < _returnDuration)
        {
            if (this == null || gameObject == null) yield break;
            if (Time.time - startTime > 3f) break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _returnDuration));

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            transform.localScale = Vector3.Lerp(startScale, RestingScale, t);
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startRotationZ, FixedAngle, t));

            yield return null;
        }

        if (_originalParent == null)
        {
            Destroy(gameObject);
            yield break;
        }

        transform.SetParent(_originalParent, false);
        transform.SetSiblingIndex(_originalSiblingIndex);
        transform.localScale = RestingScale;
        transform.rotation = Quaternion.Euler(0f, 0f, FixedAngle);
        _rectTransform.anchoredPosition = HomePosition;

        if (_cardImage != null)
            _cardImage.color = _originalColor;

        if (_floatingCard != null)
        {
            _floatingCard.SetShadowValues(Vector2.zero, _floatingCard.GetShadowAlpha());
            _floatingCard.Paused = false;
            _floatingCard.ResetBasePosition();
            _floatingCard.UpdateSortingOrderBySibling();
        }

        if (_hoverableCard != null)
            _hoverableCard.OnDragEnd();

        _isReturning = false;

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = true;
    }

    private bool CardOverlapsCenterZone()
    {
        if (CenterDropZone == null) return false;
        RectTransform centerRect = CenterDropZone as RectTransform;
        if (centerRect == null) return false;

        Camera cam = _rootCanvas.worldCamera;

        Vector2 cardCenterScreen = RectTransformUtility.WorldToScreenPoint(
            cam, _rectTransform.position);

        Vector3[] centerCorners = new Vector3[4];
        centerRect.GetWorldCorners(centerCorners);

        Vector2 centerMin = RectTransformUtility.WorldToScreenPoint(cam, centerCorners[0]);
        Vector2 centerMax = RectTransformUtility.WorldToScreenPoint(cam, centerCorners[2]);

        return cardCenterScreen.x >= centerMin.x && cardCenterScreen.x <= centerMax.x &&
               cardCenterScreen.y >= centerMin.y && cardCenterScreen.y <= centerMax.y;
    }

    private void HighlightDropZone(bool highlight)
    {
        if (CenterDropZone == null) return;
        if (_centerDropZoneImage == null || _centerDropZoneImage.transform != CenterDropZone)
            _centerDropZoneImage = CenterDropZone.GetComponent<Image>();
        if (_centerDropZoneImage == null) return;

        if (highlight)
        {
            _centerDropZoneOriginalColor = _centerDropZoneImage.color;
            _centerDropZoneImage.color = DropZoneHighlightColor;
        }
        else
        {
            _centerDropZoneImage.color = _centerDropZoneOriginalColor;
        }
    }

    private void CreateDragGlow()
    {
        if (_dragGlowGo != null) return;

        Canvas.ForceUpdateCanvases();
        float cardW = _rectTransform.sizeDelta.x;
        float cardH = _rectTransform.sizeDelta.y;
        if (cardW < 1f) cardW = 180f;
        if (cardH < 1f) cardH = 234f;

        float extend = _dragGlowExtend;
        float glowW = cardW + extend * 2f;
        float glowH = cardH + extend * 2f;

        int texSize = 256;
        var tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float hs = (texSize - 1) * 0.5f;
        float hW = cardW / glowW * hs;
        float hH = cardH / glowH * hs;
        float inFade = 22f;
        float outGlow = 32f;

        Color[] pixels = new Color[texSize * texSize];
        Color glowColor = UIStyleConfig.AccentColor;

        for (int py = 0; py < texSize; py++)
        {
            for (int px = 0; px < texSize; px++)
            {
                float fx = px - hs;
                float fy = py - hs;
                float ax = Mathf.Abs(fx);
                float ay = Mathf.Abs(fy);
                float dx = ax - hW;
                float dy = ay - hH;
                float edgeDist = Mathf.Max(dx, dy);

                if (edgeDist < -inFade || edgeDist > outGlow)
                {
                    pixels[py * texSize + px] = Color.clear;
                    continue;
                }

                float a;
                if (edgeDist <= 0f)
                {
                    float t = Mathf.Clamp01(-edgeDist / inFade);
                    a = Mathf.Pow(1f - t, 1.3f);
                }
                else
                {
                    float t = Mathf.Clamp01(edgeDist / outGlow);
                    a = Mathf.Pow(1f - t, 5f) * 0.18f;
                }

                Color col = glowColor;
                col.a = a;
                pixels[py * texSize + px] = col;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        var glowSprite = Sprite.Create(tex, new Rect(0, 0, texSize, texSize), new Vector2(0.5f, 0.5f));

        _dragGlowGo = new GameObject("DragGlow", typeof(RectTransform), typeof(Image));
        _dragGlowGo.transform.SetParent(transform, false);
        _dragGlowGo.transform.SetAsFirstSibling();

        var glowRt = _dragGlowGo.GetComponent<RectTransform>();
        glowRt.anchorMin = new Vector2(0.5f, 0.5f);
        glowRt.anchorMax = new Vector2(0.5f, 0.5f);
        glowRt.pivot = new Vector2(0.5f, 0.5f);
        glowRt.sizeDelta = new Vector2(glowW, glowH);
        glowRt.anchoredPosition = Vector2.zero;

        _dragGlowImage = _dragGlowGo.GetComponent<Image>();
        _dragGlowImage.sprite = glowSprite;
        _dragGlowImage.raycastTarget = false;
        _dragGlowImage.color = new Color(1f, 1f, 1f, _dragGlowAlphaMin);

        _dragGlowCoroutine = StartCoroutine(AnimateDragGlow());
    }

    private void DestroyDragGlow()
    {
        if (_dragGlowCoroutine != null)
        {
            StopCoroutine(_dragGlowCoroutine);
            _dragGlowCoroutine = null;
        }
        if (_dragGlowGo != null)
        {
            Destroy(_dragGlowGo);
            _dragGlowGo = null;
            _dragGlowImage = null;
        }
    }

    private IEnumerator AnimateDragGlow()
    {
        float t = 0f;
        while (_dragGlowGo != null)
        {
            t += Time.deltaTime;
            float sinVal = Mathf.Sin(t / _dragGlowBreathPeriod * Mathf.PI * 2f);
            float normalizedVal = (sinVal + 1f) * 0.5f;
            float alpha = Mathf.Lerp(_dragGlowAlphaMin, _dragGlowAlphaMax, normalizedVal);

            if (_dragGlowImage != null)
            {
                Color c = _dragGlowImage.color;
                c.a = alpha;
                _dragGlowImage.color = c;
            }

            yield return null;
        }
    }

    public void SetPlayableGlow(bool show, Color? glowColor = null)
    {
        if (_floatingCard != null)
            _floatingCard.SetPlayableGlow(show, glowColor);
    }





    private void OnDestroy()
    {
        DestroyDragGlow();
        _isReturning = false;
        if (_returnCoroutine != null)
            StopCoroutine(_returnCoroutine);
    }
}
