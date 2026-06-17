using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HoverableCard : MonoBehaviour
{
    public static System.Action<Sprite, int> OnPreviewShow;
    public static System.Action OnPreviewHide;

    public int CardId { get; set; } = -1;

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

        if (cam2 != null)
        {
            Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(cam2, worldPos);
            Vector3 worldHalfSize = new Vector3(
                _fixedAreaSize.x * _rectTransform.lossyScale.x * 0.5f,
                _fixedAreaSize.y * _rectTransform.lossyScale.y * 0.5f,
                0);
            Vector2 screenEdge = RectTransformUtility.WorldToScreenPoint(cam2, worldPos + worldHalfSize);
            float halfW = Mathf.Abs(screenEdge.x - screenCenter.x);
            float halfH = Mathf.Abs(screenEdge.y - screenCenter.y);

            return new Rect(
                screenCenter.x - halfW,
                screenCenter.y - halfH - _hoverLiftDistance,
                halfW * 2f,
                halfH * 2f + _hoverLiftDistance * 2f);
        }

        Vector2 overlayCenter = (Vector2)worldPos;
        float overlayHalfW = _fixedAreaSize.x * _rectTransform.lossyScale.x * 0.5f;
        float overlayHalfH = _fixedAreaSize.y * _rectTransform.lossyScale.y * 0.5f + _hoverLiftDistance;

        return new Rect(
            overlayCenter.x - overlayHalfW,
            overlayCenter.y - overlayHalfH - _hoverLiftDistance,
            overlayHalfW * 2f,
            overlayHalfH * 2f);
    }

    private Rect GetMyFixedArea()
    {
        return _cachedFixedArea;
    }

    private Rect _cachedFixedArea;
    private bool _loggedOnce;

    private void Update()
    {
        if (_isDragging || HoverPaused) return;

        Vector2 mousePos = RenderTextureAdapterManager.GetMousePosition();
        _cachedFixedArea = GetFixedAreaScreenRect();

        if (!_loggedOnce)
        {
            _loggedOnce = true;
            Canvas cv = GetComponentInParent<Canvas>();
            Camera cvCam = (cv != null && cv.renderMode != RenderMode.ScreenSpaceOverlay) ? cv.worldCamera : null;
            RectTransform prt = _rectTransform.parent as RectTransform;
            Vector3 wp = prt != null ? prt.TransformPoint(_fixedPosition) : _rectTransform.position;
            Debug.Log($"[HoverInit] name={name} fixedPos={_fixedPosition} worldPos={wp} screenCenter=({_cachedFixedArea.center.x:F0},{_cachedFixedArea.center.y:F0}) " +
                $"rect=({_cachedFixedArea.xMin:F0},{_cachedFixedArea.yMin:F0},{_cachedFixedArea.xMax:F0},{_cachedFixedArea.yMax:F0}) " +
                $"canvas={cv?.name} renderMode={cv?.renderMode} cam={cvCam?.name} " +
                $"mouseNow={RenderTextureAdapterManager.GetMousePosition()} scale={_rectTransform.lossyScale} fixedSize={_fixedAreaSize}");
        }

        bool mouseInside = _cachedFixedArea.Contains(mousePos);
        bool blocked = mouseInside && IsBlockedByHigherSibling(mousePos);

        if (mouseInside && !_isHovered)
        {
            Debug.Log($"[Hover] name={name} mousePos={mousePos} screenCenter=({_cachedFixedArea.center.x:F0},{_cachedFixedArea.center.y:F0}) rect={_cachedFixedArea} blocked={blocked} " +
                $"fixedPos={_fixedPosition} pos={_rectTransform.position} anchored={_rectTransform.anchoredPosition} parent={transform.parent?.name}");
        }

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
                    OnPreviewShow?.Invoke(_cardImage.sprite, CardId);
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
