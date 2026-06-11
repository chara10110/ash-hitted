using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HoverableCard : MonoBehaviour
{
    public static System.Action<Sprite> OnPreviewShow;
    public static System.Action OnPreviewHide;

    [Header("Hover Settings")]
    [SerializeField] private float _hoverLiftDistance = 32f;
    [SerializeField] private float _hoverScaleMultiplier = 1.12f;
    [SerializeField] private float _hoverDuration = 0.2f;

    [Header("Preview Settings")]
    [SerializeField] private float _previewDelay = 0.5f;

    [Header("Hover Shadow")]
    [SerializeField] private Vector2 _hoverShadowOffset = new Vector2(22f, -22f);
    [SerializeField] private float _hoverShadowAlpha = 0.6f;

    public bool previewOnly;

    public bool HoverPaused { get; set; }

    private RectTransform _rectTransform;
    private Image _cardImage;
    private FloatingCard _floatingCard;
    private DraggableCard _draggableCard;
    private Coroutine _hoverCoroutine;

    private Vector2 _restPosition;
    private Vector3 _restScale;
    private Vector2 _restShadowOffset;
    private float _restShadowAlpha;

    private bool _isDragging;
    private bool _isHovered;

    private Vector2 _fixedPosition;
    private float _fixedAngle;
    private Vector2 _fixedAreaSize;

    private float _previewTimer;
    private bool _previewShown;

    public Vector2 FixedPosition
    {
        get { return _fixedPosition; }
        set { _fixedPosition = value; }
    }

    public float FixedAngle
    {
        get { return _fixedAngle; }
        set { _fixedAngle = value; }
    }

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _cardImage = GetComponent<Image>();
        _floatingCard = GetComponent<FloatingCard>();
    }

    private void Start()
    {
        _draggableCard = GetComponent<DraggableCard>();
        _fixedPosition = _rectTransform.anchoredPosition;
        _fixedAreaSize = _rectTransform.rect.size;
        if (_draggableCard == null)
            _restScale = transform.localScale;
    }

    private Rect GetFixedAreaScreenRect()
    {
        if (previewOnly)
        {
            Vector3[] corners = new Vector3[4];
            _rectTransform.GetWorldCorners(corners);
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? canvas.worldCamera : null;
            if (cam != null)
            {
                for (int i = 0; i < 4; i++)
                    corners[i] = RectTransformUtility.WorldToScreenPoint(cam, corners[i]);
            }
            return new Rect(corners[0].x, corners[0].y, corners[3].x - corners[0].x, corners[1].y - corners[0].y);
        }

        Canvas canvas2 = GetComponentInParent<Canvas>();
        Camera cam2 = (canvas2 != null && canvas2.renderMode != RenderMode.ScreenSpaceOverlay)
            ? canvas2.worldCamera : null;

        RectTransform parentRect = _rectTransform.parent as RectTransform;
        if (parentRect == null)
            return new Rect(0, 0, 0, 0);

        Vector3 worldPos = parentRect.TransformPoint(_fixedPosition);

        Vector2 screenCenter = cam2 != null
            ? RectTransformUtility.WorldToScreenPoint(cam2, worldPos)
            : (Vector2)worldPos;

        float scaleY = _rectTransform.lossyScale.y;
        float halfW = _fixedAreaSize.x * scaleY * 0.5f;
        float halfH = _fixedAreaSize.y * scaleY * 0.5f + _hoverLiftDistance * scaleY;

        return new Rect(
            screenCenter.x - halfW,
            screenCenter.y - halfH - _hoverLiftDistance * scaleY,
            halfW * 2f,
            halfH * 2f);
    }

    private Rect GetMyFixedArea()
    {
        return _cachedFixedArea;
    }

    private Rect _cachedFixedArea;

    private void Update()
    {
        if (_isDragging || HoverPaused) return;

        Vector2 mousePos = Input.mousePosition;
        _cachedFixedArea = GetFixedAreaScreenRect();

        bool mouseInside = _cachedFixedArea.Contains(mousePos);
        bool blocked = mouseInside && IsBlockedByHigherSibling(mousePos);

        if (mouseInside && !blocked && !_isHovered)
        {
            _isHovered = true;
            _previewTimer = 0f;
            _previewShown = false;

            if (!previewOnly)
            {
                if (_floatingCard != null)
                    _floatingCard.Paused = true;

                if (_draggableCard != null)
                {
                    _restPosition = _draggableCard.HomePosition;
                    _restScale = _draggableCard.RestingScale;
                }
                else
                {
                    _restPosition = _fixedPosition;
                }
                transform.localScale = _restScale;

                if (_floatingCard != null)
                {
                    _restShadowOffset = _floatingCard.GetShadowOffset();
                    _restShadowAlpha = _floatingCard.GetShadowAlpha();
                }

                if (_hoverCoroutine != null)
                    StopCoroutine(_hoverCoroutine);
                _hoverCoroutine = StartCoroutine(HoverUp());
            }
        }
        else if ((!mouseInside || blocked) && _isHovered)
        {
            _isHovered = false;
            _previewTimer = 0f;

            if (_previewShown)
            {
                _previewShown = false;
                OnPreviewHide?.Invoke();
            }

            if (!previewOnly)
            {
                if (_hoverCoroutine != null)
                    StopCoroutine(_hoverCoroutine);
                _hoverCoroutine = StartCoroutine(HoverDown());
            }
        }

        if (_isHovered && !_previewShown)
        {
            _previewTimer += Time.deltaTime;
            if (_previewTimer >= _previewDelay)
            {
                _previewShown = true;
                if (_cardImage != null && _cardImage.sprite != null)
                    OnPreviewShow?.Invoke(_cardImage.sprite);
                else
                    Debug.LogWarning($"[HoverableCard] preview suppressed: _cardImage={_cardImage != null}, sprite={_cardImage != null && _cardImage.sprite != null}, gameObject={name}");
            }
        }
    }

    public void OnDragBegin()
    {
        _isDragging = true;
        _previewTimer = 0f;

        if (_previewShown)
        {
            _previewShown = false;
            OnPreviewHide?.Invoke();
        }

        if (_hoverCoroutine != null)
        {
            StopCoroutine(_hoverCoroutine);
            _hoverCoroutine = null;
        }

        _isHovered = false;

        _rectTransform.anchoredPosition = _restPosition;
        transform.localScale = _draggableCard != null ? _draggableCard.RestingScale : _restScale;

        if (_floatingCard != null)
            _floatingCard.Paused = true;
    }

    public void OnDragEnd()
    {
        _isDragging = false;

        if (_draggableCard != null)
        {
            _rectTransform.anchoredPosition = _draggableCard.HomePosition;
            transform.localScale = _draggableCard.RestingScale;
            transform.localRotation = Quaternion.Euler(0f, 0f, _draggableCard.FixedAngle);
        }
        else
        {
            _rectTransform.anchoredPosition = _fixedPosition;
            transform.localRotation = Quaternion.Euler(0f, 0f, _fixedAngle);
        }

        if (_floatingCard != null)
            _floatingCard.ResetBasePosition();

        if (_floatingCard != null)
            _floatingCard.Paused = false;
    }

    private bool IsBlockedByHigherSibling(Vector2 mousePos)
    {
        Transform parent = transform.parent;
        if (parent == null) return false;

        int myIndex = transform.GetSiblingIndex();

        for (int i = myIndex + 1; i < parent.childCount; i++)
        {
            var sibling = parent.GetChild(i);
            if (!sibling.gameObject.activeSelf) continue;
            var siblingHover = sibling.GetComponent<HoverableCard>();
            if (siblingHover == null) continue;
            if (siblingHover.GetMyFixedArea().Contains(mousePos))
                return true;
        }

        return false;
    }

    public void CancelHover()
    {
        _isHovered = false;
        _previewTimer = 0f;

        if (_previewShown)
        {
            _previewShown = false;
            OnPreviewHide?.Invoke();
        }

        if (_hoverCoroutine != null)
        {
            StopCoroutine(_hoverCoroutine);
            _hoverCoroutine = null;
        }

        if (_draggableCard != null)
        {
            _rectTransform.anchoredPosition = _draggableCard.HomePosition;
            transform.localScale = _draggableCard.RestingScale;
            transform.localRotation = Quaternion.Euler(0f, 0f, _draggableCard.FixedAngle);
        }
        else
        {
            _rectTransform.anchoredPosition = _fixedPosition;
            transform.localRotation = Quaternion.Euler(0f, 0f, _fixedAngle);
        }

        if (_floatingCard != null)
        {
            _floatingCard.ResetBasePosition();
            _floatingCard.Paused = false;
        }
    }

    private IEnumerator HoverUp()
    {
        float elapsed = 0f;
        Vector2 startPos = _restPosition;
        Vector3 startScale = _restScale;
        Vector2 targetPos = new Vector2(startPos.x, startPos.y + _hoverLiftDistance);
        Vector3 targetScale = startScale * _hoverScaleMultiplier;

        Vector2 startShadowOffset = _restShadowOffset;
        float startShadowAlpha = _restShadowAlpha;

        while (elapsed < _hoverDuration)
        {
            if (HoverPaused) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutBack(Mathf.Clamp01(elapsed / _hoverDuration));

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            if (_floatingCard != null)
            {
                Vector2 shadowOff = Vector2.Lerp(startShadowOffset, _hoverShadowOffset, t);
                float shadowA = Mathf.Lerp(startShadowAlpha, _hoverShadowAlpha, t);
                _floatingCard.SetShadowValues(shadowOff, shadowA);
            }

            yield return null;
        }

        if (HoverPaused) yield break;
        _rectTransform.anchoredPosition = targetPos;
        transform.localScale = targetScale;
    }

    private IEnumerator HoverDown()
    {
        float elapsed = 0f;
        Vector2 startPos = _rectTransform.anchoredPosition;
        Vector3 startScale = transform.localScale;

        if (_floatingCard != null)
        {
            _restShadowOffset = _floatingCard.GetShadowOffset();
            _restShadowAlpha = _floatingCard.GetShadowAlpha();
        }

        float startShadowAlpha = _restShadowAlpha;
        Vector2 startShadowOffset = _restShadowOffset;

        while (elapsed < _hoverDuration)
        {
            if (HoverPaused)
            {
                transform.localScale = _draggableCard != null ? _draggableCard.RestingScale : _restScale;
                if (_floatingCard != null)
                    _floatingCard.Paused = false;
                yield break;
            }
            elapsed += Time.deltaTime;

            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _hoverDuration));

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, _restPosition, t);
            transform.localScale = Vector3.Lerp(startScale, _restScale, t);

            if (_floatingCard != null)
            {
                Vector2 shadowOff = Vector2.Lerp(startShadowOffset, _restShadowOffset, t);
                float shadowA = Mathf.Lerp(startShadowAlpha, _restShadowAlpha, t);
                _floatingCard.SetShadowValues(shadowOff, shadowA);
            }

            yield return null;
        }

        if (HoverPaused)
        {
            transform.localScale = _draggableCard != null ? _draggableCard.RestingScale : _restScale;
            if (_floatingCard != null)
                _floatingCard.Paused = false;
            yield break;
        }

        Vector2 homePos = _draggableCard != null ? _draggableCard.HomePosition : _restPosition;
        Vector3 restScale = _draggableCard != null ? _draggableCard.RestingScale : _restScale;
        _rectTransform.anchoredPosition = homePos;
        transform.localScale = restScale;

        if (_floatingCard != null)
        {
            _floatingCard.Paused = false;
            _floatingCard.ResetBasePosition();
        }
    }

    private void OnDisable()
    {
        _isHovered = false;
        _previewShown = false;
        _previewTimer = -1f;
        HoverPaused = false;
        if (_hoverCoroutine != null)
        {
            StopCoroutine(_hoverCoroutine);
            _hoverCoroutine = null;
        }
    }

    private void OnDestroy()
    {
        if (_hoverCoroutine != null)
            StopCoroutine(_hoverCoroutine);

        if (_previewShown)
        {
            _previewShown = false;
            OnPreviewHide?.Invoke();
        }
    }
}
