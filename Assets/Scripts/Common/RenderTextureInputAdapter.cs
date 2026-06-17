using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class RenderTextureGraphicRaycaster : GraphicRaycaster
{
    private RectTransform _displayRect;
    private int _rtWidth;
    private int _rtHeight;
    private Canvas _cachedCanvas;
    private Camera _fallbackCamera;

    public void Setup(RectTransform displayRect, int rtWidth, int rtHeight)
    {
        _displayRect = displayRect;
        _rtWidth = rtWidth;
        _rtHeight = rtHeight;
        _cachedCanvas = GetComponent<Canvas>();
        _fallbackCamera = null;
    }

    private Camera GetEffectiveCamera()
    {
        if (_cachedCanvas == null) return null;
        Camera cam = _cachedCanvas.worldCamera;
        if (cam != null) return cam;

        if (_fallbackCamera != null) return _fallbackCamera;

        var rootCanvas = _cachedCanvas.rootCanvas;
        if (rootCanvas != null && rootCanvas != _cachedCanvas)
            _fallbackCamera = rootCanvas.worldCamera;

        return _fallbackCamera;
    }

    public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
    {
        if (_displayRect == null || _cachedCanvas == null)
        {
            base.Raycast(eventData, resultAppendList);
            return;
        }

        Camera effectiveCam = GetEffectiveCamera();
        if (effectiveCam == null)
        {
            base.Raycast(eventData, resultAppendList);
            return;
        }

        Vector2 originalPos = eventData.position;
        eventData.position = TransformScreenPosition(originalPos);

        bool needsRestore = _cachedCanvas.worldCamera == null;
        RenderMode savedMode = _cachedCanvas.renderMode;
        if (needsRestore)
            _cachedCanvas.worldCamera = effectiveCam;

        base.Raycast(eventData, resultAppendList);

        if (needsRestore)
        {
            _cachedCanvas.worldCamera = null;
            _cachedCanvas.renderMode = savedMode;
        }

        eventData.position = originalPos;
    }

    private Vector2 TransformScreenPosition(Vector2 screenPos)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _displayRect, screenPos, null, out localPoint);

        Vector2 rectSize = _displayRect.rect.size;
        if (rectSize.x <= 0 || rectSize.y <= 0)
            return screenPos;

        float normalizedX = (localPoint.x / rectSize.x) + 0.5f;
        float normalizedY = (localPoint.y / rectSize.y) + 0.5f;

        normalizedX = Mathf.Clamp01(normalizedX);
        normalizedY = Mathf.Clamp01(normalizedY);

        return new Vector2(normalizedX * _rtWidth, normalizedY * _rtHeight);
    }

    public static void EnsureOnCanvas(Canvas canvas, RectTransform displayRect, int rtWidth, int rtHeight)
    {
        if (canvas == null) return;

        var existing = canvas.GetComponent<GraphicRaycaster>();
        if (existing != null && !(existing is RenderTextureGraphicRaycaster))
        {
            Destroy(existing);
        }

        var raycaster = canvas.GetComponent<RenderTextureGraphicRaycaster>();
        if (raycaster == null)
            raycaster = canvas.gameObject.AddComponent<RenderTextureGraphicRaycaster>();

        raycaster.Setup(displayRect, rtWidth, rtHeight);
    }
}
