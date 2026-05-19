using UnityEngine;
using System.Collections;

public class HoverableCard : MonoBehaviour
{
    [Header("Hover Settings")]
    [SerializeField] private float _hoverLiftDistance = 15f;
    [SerializeField] private float _hoverScaleMultiplier = 1.05f;
    [SerializeField] private float _hoverDuration = 0.2f;

    [Header("Hover Shadow")]
    [SerializeField] private Vector2 _hoverShadowOffset = new Vector2(8f, -8f);
    [SerializeField] private float _hoverShadowAlpha = 0.5f;

    private RectTransform _rectTransform;
    private FloatingCard _floatingCard;
    private DraggableCard _draggableCard;
    private Coroutine _hoverCoroutine;

    private Vector2 _restPosition;
    private Vector3 _restScale;
    private Vector2 _restShadowOffset;
    private float _restShadowAlpha;

    private bool _isDragging;
    private bool _isHovered;

    private Rect _staticRestAreaScreenRect;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _floatingCard = GetComponent<FloatingCard>();
        _draggableCard = GetComponent<DraggableCard>();
        _restScale = Vector3.one;
    }

    private void Start()
    {
        CacheStaticRestArea();
    }

    private void CacheStaticRestArea()
    {
        Camera cam = null;
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
            cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        Vector3[] corners = new Vector3[4];
        _rectTransform.GetWorldCorners(corners);

        float xMin = float.MaxValue, xMax = float.MinValue;
        float yMin = float.MaxValue, yMax = float.MinValue;
        for (int i = 0; i < 4; i++)
        {
            Vector2 sp = cam != null
                ? RectTransformUtility.WorldToScreenPoint(cam, corners[i])
                : (Vector2)corners[i];
            xMin = Mathf.Min(xMin, sp.x);
            xMax = Mathf.Max(xMax, sp.x);
            yMin = Mathf.Min(yMin, sp.y);
            yMax = Mathf.Max(yMax, sp.y);
        }

        float scaleY = _rectTransform.lossyScale.y;
        float width = xMax - xMin;
        float height = yMax - yMin + _hoverLiftDistance * scaleY;
        _staticRestAreaScreenRect = new Rect(xMin, yMin - _hoverLiftDistance * scaleY, width, height);
    }

    private void Update()
    {
        if (_isDragging) return;

        bool mouseInside = _staticRestAreaScreenRect.Contains(Input.mousePosition);

        if (mouseInside && !_isHovered)
        {
            _isHovered = true;

            if (_floatingCard != null)
                _floatingCard.Paused = true;

            if (_draggableCard != null)
                _restPosition = _draggableCard.HomePosition;
            else
                _restPosition = _rectTransform.anchoredPosition;
            _restScale = transform.localScale;

            if (_floatingCard != null)
            {
                _restShadowOffset = _floatingCard.GetShadowOffset();
                _restShadowAlpha = _floatingCard.GetShadowAlpha();
            }

            if (_hoverCoroutine != null)
                StopCoroutine(_hoverCoroutine);
            _hoverCoroutine = StartCoroutine(HoverUp());
        }
        else if (!mouseInside && _isHovered)
        {
            _isHovered = false;

            if (_hoverCoroutine != null)
                StopCoroutine(_hoverCoroutine);
            _hoverCoroutine = StartCoroutine(HoverDown());
        }
    }

    public void OnDragBegin()
    {
        _isDragging = true;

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
        }

        if (_floatingCard != null)
            _floatingCard.ResetBasePosition();

        if (_floatingCard != null)
            _floatingCard.Paused = false;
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

        _rectTransform.anchoredPosition = _restPosition;
        transform.localScale = _draggableCard != null ? _draggableCard.RestingScale : _restScale;

        if (_floatingCard != null)
        {
            _floatingCard.Paused = false;
            _floatingCard.ResetBasePosition();
        }
    }

    private void OnDestroy()
    {
        if (_hoverCoroutine != null)
            StopCoroutine(_hoverCoroutine);
    }
}
