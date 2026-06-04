using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class BuffTooltip : MonoBehaviour, IPointerMoveHandler, IPointerExitHandler
{
    private GameObject _tooltipPanel;
    private TMP_Text _tooltipText;
    private RectTransform _tooltipRect;
    private float _padding = 10f;
    private float _edgeMargin = 8f;

    private TMP_Text _buffText;
    private Canvas _canvas;
    private Camera _uiCamera;
    private RectTransform _canvasRect;
    private string _currentLinkId;

    private static BuffTooltip _activeInstance;

    public void Init(GameObject tooltipPanel, TMP_Text tooltipText, RectTransform tooltipRect)
    {
        _tooltipPanel = tooltipPanel;
        _tooltipText = tooltipText;
        _tooltipRect = tooltipRect;
        Debug.Log($"[BuffTooltip] Init: panel={tooltipPanel != null}, text={tooltipText != null}, buffText={_buffText?.text}");
    }

    private void Awake()
    {
        _buffText = GetComponent<TMP_Text>();
        if (_buffText == null)
            _buffText = GetComponentInChildren<TMP_Text>();

        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            _canvas = canvas;
            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            _canvasRect = canvas.GetComponent<RectTransform>();
        }

        var rt = GetComponent<RectTransform>();
        Debug.Log($"[BuffTooltip] Awake: buffText={_buffText != null}, canvas={_canvas != null}, raycastTarget={(_buffText as Graphic)?.raycastTarget}, rectSize={rt?.rect.size}, text='{_buffText?.text}', siblingIndex={transform.GetSiblingIndex()}, parent='{transform.parent?.name}'");
    }

    private int _moveLogCount;
    public void OnPointerMove(PointerEventData eventData)
    {
        if (_moveLogCount < 5) { Debug.Log($"[BuffTooltip] OnPointerMove: pos={eventData.position}, buffText={_buffText?.text}"); _moveLogCount++; }

        if (Input.touchCount > 1 || eventData.pointerId > 0)
        {
            HideTooltip();
            return;
        }

        if (_buffText == null || _tooltipPanel == null) return;
        if (_buffText.textInfo == null) return;

        int linkIndex = TMP_TextUtilities.FindIntersectingLink(_buffText, eventData.position, _uiCamera);
        if (linkIndex < 0)
        {
            if (!string.IsNullOrEmpty(_buffText.text) && _buffText.text.Contains("<link"))
                Debug.Log($"[BuffTooltip] No link found at {eventData.position}, text='{_buffText.text}', linkCount={_buffText.textInfo.linkCount}");
            HideTooltip();
            return;
        }

        string linkId = _buffText.textInfo.linkInfo[linkIndex].GetLinkID();
        if (string.IsNullOrEmpty(linkId))
        {
            HideTooltip();
            return;
        }

        if (_currentLinkId == linkId && _tooltipPanel.activeSelf)
        {
            UpdateTooltipPosition(eventData.position);
            return;
        }

        _currentLinkId = linkId;

        if (BuffDefs.Descriptions.TryGetValue(linkId, out string description))
        {
            ShowTooltip(description, eventData.position);
        }
        else
        {
            HideTooltip();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideTooltip();
    }

    private void OnDisable()
    {
        HideTooltip();
    }

    private void ShowTooltip(string description, Vector2 screenPos)
    {
        if (_activeInstance != null && _activeInstance != this)
            _activeInstance.HideTooltip();
        _activeInstance = this;

        _tooltipText.text = description;
        _tooltipPanel.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(_tooltipRect);
        UpdateTooltipPosition(screenPos);
    }

    private void HideTooltip()
    {
        if (_tooltipPanel != null)
            _tooltipPanel.SetActive(false);
        _currentLinkId = null;

        if (_activeInstance == this)
            _activeInstance = null;
    }

    private void UpdateTooltipPosition(Vector2 screenPos)
    {
        if (_tooltipRect == null || _canvasRect == null) return;

        Vector2 anchoredPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRect, screenPos, _uiCamera, out anchoredPos);

        float tooltipW = _tooltipRect.rect.width;
        float tooltipH = _tooltipRect.rect.height;
        float canvasW = _canvasRect.rect.width;
        float canvasH = _canvasRect.rect.height;

        float halfW = tooltipW * 0.5f;
        float halfH = tooltipH * 0.5f;

        float minX = -canvasW * 0.5f + halfW + _edgeMargin;
        float maxX = canvasW * 0.5f - halfW - _edgeMargin;
        float minY = -canvasH * 0.5f + halfH + _edgeMargin;
        float maxY = canvasH * 0.5f - halfH - _edgeMargin;

        float targetX = anchoredPos.x + tooltipW * 0.5f + _padding;
        if (targetX > maxX)
            targetX = anchoredPos.x - tooltipW * 0.5f - _padding;
        targetX = Mathf.Clamp(targetX, minX, maxX);

        float targetY = anchoredPos.y + tooltipH * 0.5f + _padding;
        if (targetY > maxY)
            targetY = anchoredPos.y - tooltipH * 0.5f - _padding;
        targetY = Mathf.Clamp(targetY, minY, maxY);

        _tooltipRect.anchoredPosition = new Vector2(targetX, targetY);
    }
}
