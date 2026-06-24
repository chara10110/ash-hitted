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
    // ===== 坐标系统说明（勿删，曾因此误改导致几乎所有预制体坐标偏移） =====
    //
    // 本组件所有坐标比较都在"画布坐标"下进行：
    //   mousePos = RenderTextureAdapterManager.GetMousePosition()
    //     → 内部调用 ScreenToCanvasPoint(Input.mousePosition)
    //     → 将屏幕像素坐标转换为 Canvas 的 referenceResolution 坐标系
    //
    // GetFixedAreaScreenRect() 输出的 Rect 也必须在同一坐标系下：
    //   - 非 previewOnly 路径：通过 lossyScale 计算尺寸，已与画布坐标对齐
    //   - previewOnly 路径：GetWorldCorners→WorldToScreenPoint 得到屏幕坐标，
    //     对于主 Canvas (ScreenSpace-Overlay) 世界坐标=屏幕坐标=画布坐标，映射一致
    //
    // 错误尝试：曾将 previewOnly 的 mousePos 改为 Input.mousePosition（屏幕坐标），
    // 导致 GetFixedAreaScreenRect 返回的画布坐标与屏幕坐标不匹配，
    // 场地卡、架势卡等所有非手牌区预制体的悬浮检测全部偏移。
    // 根本原因是嵌套 Canvas 与非嵌套 Canvas 的映射不同，不能混用坐标系。
    //
    // previewOnly 悬浮不生效时的排查顺序：
    //   1. 检查 CardId 是否被正确设置（GameController.UpdateFieldCardImage / ApplyStanceImage）
    //   2. 检查 HoverableCard 组件是否挂载且 enabled
    //   3. 不要修改本文件的坐标逻辑
    // ====================================================================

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
        }

        bool mouseInside = _cachedFixedArea.Contains(mousePos);
        bool blocked = mouseInside && IsBlockedByHigherSibling(mousePos);

        if (mouseInside && !_isHovered)
        {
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
        if (_previewShown)
        {
            _previewShown = false;
            OnPreviewHide?.Invoke();
        }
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
