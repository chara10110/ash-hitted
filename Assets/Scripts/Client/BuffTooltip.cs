using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuffTooltip : MonoBehaviour
{
    private GameObject _tooltipPanel;
    private TMP_Text _tooltipText;
    private RectTransform _tooltipRect;
    private float _padding = 10f;
    private float _edgeMargin = 8f;

    private RectTransform _rectTransform;
    private Canvas _canvas;
    private Camera _uiCamera;
    private RectTransform _canvasRect;
    private string _currentBuffId;
    private string _directBuffId;
    private bool _isHovered;

    private static BuffTooltip _activeInstance;

    public void Init(GameObject tooltipPanel, TMP_Text tooltipText, RectTransform tooltipRect)
    {
        _tooltipPanel = tooltipPanel;
        _tooltipText = tooltipText;
        _tooltipRect = tooltipRect;
    }

    public void SetDirectBuffId(string buffId)
    {
        _directBuffId = buffId;
    }

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();

        var canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            _canvas = canvas;
            _uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            _canvasRect = canvas.GetComponent<RectTransform>();
        }
    }

    private void Update()
    {
        if (_tooltipPanel == null || _rectTransform == null) return;

        Vector2 mousePos = RenderTextureAdapterManager.GetMousePosition();
        bool isPointerOver = IsPointerOverRect(mousePos);

        if (isPointerOver)
        {
            if (!_isHovered)
            {
                _isHovered = true;
                OnHoverEnter(mousePos);
            }
            else
            {
                UpdateTooltipPosition(mousePos);
            }
        }
        else if (_isHovered)
        {
            _isHovered = false;
            OnHoverExit();
        }
    }

    private bool IsPointerOverRect(Vector2 screenPos)
    {
        if (_rectTransform == null) return false;
        return RectTransformUtility.RectangleContainsScreenPoint(
            _rectTransform, screenPos, _uiCamera);
    }

    private void OnHoverEnter(Vector2 screenPos)
    {
        if (string.IsNullOrEmpty(_directBuffId)) return;

        _currentBuffId = _directBuffId;

        if (BuffDefs.Descriptions.TryGetValue(_directBuffId, out string desc))
        {
            ShowTooltip(desc, screenPos);
        }
    }

    private void OnHoverExit()
    {
        HideTooltip();
    }

    private void OnDisable()
    {
        _isHovered = false;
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
        _currentBuffId = null;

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
