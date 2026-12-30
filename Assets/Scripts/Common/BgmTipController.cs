using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// 正在播放曲目提示条（bgmtips）。
/// 切歌时横条从屏幕左侧外滑入到设计位置，停留若干秒后再滑出屏幕。
/// 挂在 bgmtips 根节点上；实际移动的是 Image 子节点，两行文本会随 Image 一起移动。
/// </summary>
[DisallowMultipleComponent]
public class BgmTipController : MonoBehaviour
{
    [Header("引用")]
    [SerializeField] private RectTransform _barRect;
    [SerializeField] private TMP_Text _songNameText;
    [SerializeField] private TMP_Text _sourceText;

    [Header("显示")]
    [SerializeField] private bool _autoFillTrackText = true;

    [Header("滑动")]
    [SerializeField] private float _slideInDuration = 0.55f;
    [SerializeField] private float _stayDuration = 4f;
    [SerializeField] private float _slideOutDuration = 0.45f;
    [SerializeField] private float _offscreenMargin = 40f;
    [SerializeField] private bool _exitToRight = false;

    private const float FallbackCanvasHalfWidth = 960f;

    private Vector2 _homeAnchoredPosition;
    private Coroutine _tipCoroutine;
    private bool _hasHomePosition;

    private void Awake()
    {
        if (_barRect == null) return;
        _homeAnchoredPosition = _barRect.anchoredPosition;
        _hasHomePosition = true;
        _barRect.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        AudioManager.TrackChanged += HandleTrackChanged;
    }

    private void OnDisable()
    {
        AudioManager.TrackChanged -= HandleTrackChanged;
        StopTipRoutine();
        HideBarImmediate();
    }

    private void OnDestroy()
    {
        AudioManager.TrackChanged -= HandleTrackChanged;
        StopTipRoutine();
    }

    private void HandleTrackChanged(AudioClip clip)
    {
        if (clip == null || _barRect == null || !_hasHomePosition) return;
        if (!AudioManager.IsBGMEnabled) return;

        if (_autoFillTrackText)
            ApplyTrackText(clip);

        // 先停旧再启新：切歌打断上一条提示时，不会出现两条协程同时写 anchoredPosition。
        StopTipRoutine();

        _barRect.gameObject.SetActive(true);
        SetAnchoredX(GetOffscreenX(false));

        _tipCoroutine = StartCoroutine(PlayTipRoutine());
    }

    private void ApplyTrackText(AudioClip clip)
    {
        BgmTrackCatalog.TrackInfo info = BgmTrackCatalog.Resolve(clip);
        if (_songNameText != null) _songNameText.text = info.Title;
        if (_sourceText != null) _sourceText.text = "来源 " + info.Source;
    }

    private IEnumerator PlayTipRoutine()
    {
        if (_barRect == null)
        {
            _tipCoroutine = null;
            yield break;
        }

        float startX = GetOffscreenX(false);
        float homeX = _homeAnchoredPosition.x;

        yield return SlideX(startX, homeX, _slideInDuration, UIAnimationHelper.EaseOutCubic);

        if (_stayDuration > 0f)
            yield return new WaitForSeconds(_stayDuration);

        float endX = _exitToRight ? GetOffscreenX(true) : startX;
        yield return SlideX(homeX, endX, _slideOutDuration, UIAnimationHelper.EaseInCubic);

        if (_barRect != null)
            _barRect.gameObject.SetActive(false);
        _tipCoroutine = null;
    }

    private IEnumerator SlideX(float fromX, float toX, float duration, Func<float, float> ease)
    {
        if (_barRect == null) yield break;

        if (duration <= 0f)
        {
            SetAnchoredX(toX);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (this == null || _barRect == null) yield break;
            elapsed += Time.deltaTime;
            float t = ease(Mathf.Clamp01(elapsed / duration));
            SetAnchoredX(Mathf.LerpUnclamped(fromX, toX, t));
            yield return null;
        }

        if (_barRect != null)
            SetAnchoredX(toX);
    }

    /// <summary>
    /// 计算屏外 X：按 Canvas 实际宽度 + 横条自身宽度计算，适配任意宽高比。
    /// 横条锚点为中心（0.5, 0.5），anchoredPosition.x 是相对画布中心的值。
    /// </summary>
    private float GetOffscreenX(bool right)
    {
        if (_barRect == null) return 0f;
        Canvas canvas = _barRect.GetComponentInParent<Canvas>();
        RectTransform canvasRect = canvas != null ? canvas.transform as RectTransform : null;
        float halfCanvasWidth = canvasRect != null && canvasRect.rect.width > 1f
            ? canvasRect.rect.width * 0.5f
            : FallbackCanvasHalfWidth;
        float halfBarWidth = _barRect.rect.width * Mathf.Abs(_barRect.localScale.x) * 0.5f;
        float distance = halfCanvasWidth + halfBarWidth + _offscreenMargin;
        return right ? distance : -distance;
    }

    private void SetAnchoredX(float x)
    {
        if (_barRect == null) return;
        Vector2 pos = _barRect.anchoredPosition;
        pos.x = x;
        _barRect.anchoredPosition = pos;
    }

    private void StopTipRoutine()
    {
        if (_tipCoroutine != null)
        {
            StopCoroutine(_tipCoroutine);
            _tipCoroutine = null;
        }
    }

    private void HideBarImmediate()
    {
        if (_barRect == null) return;
        _barRect.gameObject.SetActive(false);
    }
}
