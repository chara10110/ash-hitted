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

    public Vector3 RestingScale { get; private set; }

    [Header("Pickup Settings")]
    [SerializeField] private float _pickupLiftDistance = 20f;
    [SerializeField] private float _pickupScaleMultiplier = 1.25f;
    [SerializeField] private float _pickupDuration = 0.15f;
    [SerializeField] private float _pickupRotationRange = 3f;

    [Header("Pickup Shadow")]
    [SerializeField] private Vector2 _pickupShadowOffset = new Vector2(12f, -12f);
    [SerializeField] private float _pickupShadowAlpha = 0.5f;

    [Header("Return Settings")]
    [SerializeField] private float _returnDuration = 0.3f;

    [Header("Center Drop Detection")]
    [SerializeField] private float _centerDetectionPadding = 80f;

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
    private static readonly Color DropZoneHighlightColor = new Color(0.3f, 0.6f, 1f, 0.3f);

    private static Image _centerDropZoneImage;
    private static Color _centerDropZoneOriginalColor;

    private Coroutine _returnCoroutine;
    private bool _isReturning;

    private void Awake()
    {
        _rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
        _cardImage = GetComponent<Image>();
        _floatingCard = GetComponent<FloatingCard>();
        _hoverableCard = GetComponent<HoverableCard>();

        HomePosition = _rectTransform.anchoredPosition;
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
            _floatingCard.SetRespondFlame(active);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!DropAllowed) return;
        if (CanDragCard != null && !CanDragCard(HandIndex)) return;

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
            transform.SetParent(_originalParent, false);
            transform.SetSiblingIndex(_originalSiblingIndex);
            transform.localScale = RestingScale;
            transform.rotation = Quaternion.identity;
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

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = false;

        if (_cardImage != null)
        {
            _originalColor = _cardImage.color;
            _cardImage.color = DragHighlightColor;
        }

        HighlightDropZone(true);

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

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, eventData.position, _rootCanvas.worldCamera, out Vector2 pointerPos);
        _pointerOffset = _rectTransform.anchoredPosition - pointerPos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!DropAllowed) return;
        RectTransform canvasRect = _rootCanvas.transform as RectTransform;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            _rootCanvas.worldCamera,
            out Vector2 localPoint))
        {
            _rectTransform.anchoredPosition = localPoint + _pointerOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!DropAllowed) return;
        bool droppedOnCenter = DropAllowed && CardOverlapsCenterZone();

        if (droppedOnCenter)
        {
            OnCardDroppedOnCenter?.Invoke(HandIndex, this);
            HighlightDropZone(false);
            return;
        }

        HighlightDropZone(false);

        if (_returnCoroutine != null)
            StopCoroutine(_returnCoroutine);
        _returnCoroutine = StartCoroutine(ReturnToOriginalPosition());
    }

    private IEnumerator ReturnToOriginalPosition()
    {
        _isReturning = true;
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
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _returnDuration));

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            transform.localScale = Vector3.Lerp(startScale, RestingScale, t);
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startRotationZ, 0f, t));

            yield return null;
        }

        transform.SetParent(_originalParent, false);
        transform.SetSiblingIndex(_originalSiblingIndex);
        transform.localScale = RestingScale;
        transform.rotation = Quaternion.identity;
        _rectTransform.anchoredPosition = HomePosition;

        if (_cardImage != null)
            _cardImage.color = _originalColor;

        if (_floatingCard != null)
        {
            _floatingCard.SetShadowValues(Vector2.zero, _floatingCard.GetShadowAlpha());
            _floatingCard.Paused = false;
            _floatingCard.ResetBasePosition();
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

        Vector3[] cardCorners = new Vector3[4];
        _rectTransform.GetWorldCorners(cardCorners);
        Vector3[] centerCorners = new Vector3[4];
        centerRect.GetWorldCorners(centerCorners);

        Camera cam = _rootCanvas.worldCamera;

        Vector2 cardMin = RectTransformUtility.WorldToScreenPoint(cam, cardCorners[0]);
        Vector2 cardMax = RectTransformUtility.WorldToScreenPoint(cam, cardCorners[2]);

        Vector2 centerMin = RectTransformUtility.WorldToScreenPoint(cam, centerCorners[0]);
        Vector2 centerMax = RectTransformUtility.WorldToScreenPoint(cam, centerCorners[2]);

        centerMin -= new Vector2(_centerDetectionPadding, _centerDetectionPadding);
        centerMax += new Vector2(_centerDetectionPadding, _centerDetectionPadding);

        return cardMin.x < centerMax.x && cardMax.x > centerMin.x &&
               cardMin.y < centerMax.y && cardMax.y > centerMin.y;
    }

    private void HighlightDropZone(bool highlight)
    {
        if (CenterDropZone == null) return;
        if (_centerDropZoneImage == null)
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

    private void OnDestroy()
    {
        _isReturning = false;
        if (_returnCoroutine != null)
            StopCoroutine(_returnCoroutine);
    }
}
