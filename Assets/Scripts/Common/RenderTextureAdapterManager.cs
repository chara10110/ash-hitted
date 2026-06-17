using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RenderTextureAdapterManager : MonoBehaviour
{
    public static RenderTextureAdapterManager Instance { get; private set; }

    [Header("参考分辨率")]
    [SerializeField] private int _referenceWidth = 1920;
    [SerializeField] private int _referenceHeight = 1080;

    [Header("背景")]
    [SerializeField] private Color _letterboxColor = Color.black;

    [Header("可选：黑边装饰")]
    [SerializeField] private Sprite _letterboxDecoration;
    [SerializeField] private Color _letterboxDecorationColor = Color.white;

    private Camera _uiCamera;
    private RenderTexture _renderTexture;
    private Canvas _displayCanvas;
    private RawImage _displayImage;
    private RectTransform _displayRect;
    private Image _letterboxLeft;
    private Image _letterboxRight;
    private Image _letterboxTop;
    private Image _letterboxBottom;
    private CanvasGroup _displayCanvasGroup;

    private readonly List<Canvas> _managedCanvases = new List<Canvas>();
    private int _lastScreenWidth;
    private int _lastScreenHeight;
    private float _targetAspect;

    public Camera UICamera => _uiCamera;
    public RenderTexture RenderTex => _renderTexture;
    public Canvas DisplayCanvas => _displayCanvas;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _targetAspect = (float)_referenceWidth / _referenceHeight;

        CreateRenderTexture();
        CreateUICamera();
        CreateDisplayCanvas();
        UpdateLayout();

        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        Debug.Log("[RenderTextureAdapterManager] Awake 完成, RT=" + _renderTexture.width + "x" + _renderTexture.height);
    }

    private void Update()
    {
        if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
        {
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;
            UpdateLayout();
        }

        CleanupDestroyedCanvases();
    }

    private void CleanupDestroyedCanvases()
    {
        for (int i = _managedCanvases.Count - 1; i >= 0; i--)
        {
            if (_managedCanvases[i] == null)
                _managedCanvases.RemoveAt(i);
        }
    }

    private void OnDestroy()
    {
        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
        }

        if (Instance == this)
            Instance = null;
    }

    private void CreateRenderTexture()
    {
        _renderTexture = new RenderTexture(_referenceWidth, _referenceHeight, 24, RenderTextureFormat.ARGB32);
        _renderTexture.antiAliasing = 1;
        _renderTexture.filterMode = FilterMode.Bilinear;
        _renderTexture.wrapMode = TextureWrapMode.Clamp;
        _renderTexture.name = "UI_RenderTexture";
        _renderTexture.Create();
    }

    private void CreateUICamera()
    {
        var camGo = new GameObject("UICamera");
        camGo.transform.SetParent(transform, false);

        _uiCamera = camGo.AddComponent<Camera>();
        _uiCamera.clearFlags = CameraClearFlags.SolidColor;
        _uiCamera.backgroundColor = _letterboxColor;
        _uiCamera.cullingMask = -1;
        _uiCamera.orthographic = true;
        _uiCamera.orthographicSize = 5f;
        _uiCamera.depth = 100;
        _uiCamera.targetTexture = _renderTexture;
        _uiCamera.allowHDR = false;
        _uiCamera.allowMSAA = false;
        _uiCamera.useOcclusionCulling = false;
        _uiCamera.nearClipPlane = 0.1f;
        _uiCamera.farClipPlane = 100f;

        var audioListener = camGo.GetComponent<AudioListener>();
        if (audioListener != null)
            Destroy(audioListener);
    }

    private void CreateDisplayCanvas()
    {
        var displayGo = new GameObject("DisplayCanvas");
        displayGo.transform.SetParent(transform, false);

        _displayCanvas = displayGo.AddComponent<Canvas>();
        _displayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _displayCanvas.sortingOrder = 10000;

        _displayCanvasGroup = displayGo.AddComponent<CanvasGroup>();
        _displayCanvasGroup.alpha = 1f;
        _displayCanvasGroup.interactable = false;
        _displayCanvasGroup.blocksRaycasts = false;

        var scaler = displayGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(_referenceWidth, _referenceHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink;
        scaler.matchWidthOrHeight = 0.5f;

        CreateLetterboxBorders(displayGo.transform);

        CreateDisplayRawImage(displayGo.transform);

        Debug.Log("[RenderTextureAdapterManager] DisplayCanvas 创建完成, RT assigned=" + (_displayImage != null && _displayImage.texture != null));
    }

    private void CreateLetterboxBorders(Transform parent)
    {
        _letterboxLeft = CreateBorderImage(parent, "LetterboxLeft");
        _letterboxRight = CreateBorderImage(parent, "LetterboxRight");
        _letterboxTop = CreateBorderImage(parent, "LetterboxTop");
        _letterboxBottom = CreateBorderImage(parent, "LetterboxBottom");

        _letterboxLeft.transform.SetAsFirstSibling();
        _letterboxRight.transform.SetAsFirstSibling();
        _letterboxTop.transform.SetAsFirstSibling();
        _letterboxBottom.transform.SetAsFirstSibling();
    }

    private Image CreateBorderImage(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        go.AddComponent<CanvasRenderer>();

        var img = go.AddComponent<Image>();
        img.color = _letterboxColor;
        img.raycastTarget = false;

        if (_letterboxDecoration != null)
        {
            img.sprite = _letterboxDecoration;
            img.type = Image.Type.Tiled;
            img.color = _letterboxDecorationColor;
        }

        return img;
    }

    private void CreateDisplayRawImage(Transform parent)
    {
        var go = new GameObject("DisplayImage");
        go.transform.SetParent(parent, false);

        _displayRect = go.AddComponent<RectTransform>();
        _displayRect.anchorMin = Vector2.zero;
        _displayRect.anchorMax = Vector2.one;
        _displayRect.pivot = new Vector2(0.5f, 0.5f);
        _displayRect.offsetMin = Vector2.zero;
        _displayRect.offsetMax = Vector2.zero;

        go.AddComponent<CanvasRenderer>();

        _displayImage = go.AddComponent<RawImage>();
        _displayImage.texture = _renderTexture;
        _displayImage.raycastTarget = false;
        _displayImage.color = Color.white;
        _displayImage.material = null;

        _displayRect.SetAsFirstSibling();
    }

    private void UpdateLayout()
    {
        if (_displayRect == null) return;

        float screenAspect = (float)Screen.width / Screen.height;

        if (Mathf.Approximately(screenAspect, _targetAspect))
        {
            _displayRect.anchorMin = Vector2.zero;
            _displayRect.anchorMax = Vector2.one;
            _displayRect.offsetMin = Vector2.zero;
            _displayRect.offsetMax = Vector2.zero;

            SetBorderActive(false, false, false, false);
        }
        else if (screenAspect > _targetAspect)
        {
            float normalizedWidth = _targetAspect / screenAspect;
            float offset = (1f - normalizedWidth) * 0.5f;

            _displayRect.anchorMin = new Vector2(offset, 0f);
            _displayRect.anchorMax = new Vector2(1f - offset, 1f);
            _displayRect.offsetMin = Vector2.zero;
            _displayRect.offsetMax = Vector2.zero;

            SetBorderActive(true, true, false, false);
            UpdateSideBorders(offset);
        }
        else
        {
            float normalizedHeight = screenAspect / _targetAspect;
            float offset = (1f - normalizedHeight) * 0.5f;

            _displayRect.anchorMin = new Vector2(0f, offset);
            _displayRect.anchorMax = new Vector2(1f, 1f - offset);
            _displayRect.offsetMin = Vector2.zero;
            _displayRect.offsetMax = Vector2.zero;

            SetBorderActive(false, false, true, true);
            UpdateTopBottomBorders(offset);
        }
    }

    private void SetBorderActive(bool left, bool right, bool top, bool bottom)
    {
        if (_letterboxLeft != null) _letterboxLeft.gameObject.SetActive(left);
        if (_letterboxRight != null) _letterboxRight.gameObject.SetActive(right);
        if (_letterboxTop != null) _letterboxTop.gameObject.SetActive(top);
        if (_letterboxBottom != null) _letterboxBottom.gameObject.SetActive(bottom);
    }

    private void UpdateSideBorders(float offset)
    {
        if (_letterboxLeft != null)
        {
            var rt = _letterboxLeft.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(offset, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        if (_letterboxRight != null)
        {
            var rt = _letterboxRight.rectTransform;
            rt.anchorMin = new Vector2(1f - offset, 0f);
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    private void UpdateTopBottomBorders(float offset)
    {
        if (_letterboxBottom != null)
        {
            var rt = _letterboxBottom.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(1f, offset);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        if (_letterboxTop != null)
        {
            var rt = _letterboxTop.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f - offset);
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    public void RegisterCanvas(Canvas canvas)
    {
        if (canvas == null || _managedCanvases.Contains(canvas)) return;

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = _uiCamera;
        canvas.planeDistance = 10f;
        canvas.sortingLayerName = "Default";

        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(_referenceWidth, _referenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1.0f;
        }

        RenderTextureGraphicRaycaster.EnsureOnCanvas(canvas, _displayRect, _referenceWidth, _referenceHeight);

        _managedCanvases.Add(canvas);

        Debug.Log("[RenderTextureAdapterManager] 注册Canvas: " + canvas.name + " (共" + _managedCanvases.Count + "个)");
    }

    public void SetupRaycasterOnly(Canvas canvas)
    {
        if (canvas == null) return;
        RenderTextureGraphicRaycaster.EnsureOnCanvas(canvas, _displayRect, _referenceWidth, _referenceHeight);
    }

    public void UnregisterCanvas(Canvas canvas)
    {
        if (canvas == null) return;

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.worldCamera = null;

        _managedCanvases.Remove(canvas);
    }

    public void RegisterAllCanvasesInScene()
    {
        var allCanvases = FindObjectsOfType<Canvas>(true);
        int count = 0;

        foreach (var canvas in allCanvases)
        {
            if (canvas == _displayCanvas) continue;
            if (canvas.renderMode == RenderMode.WorldSpace) continue;

            RegisterCanvas(canvas);
            count++;
        }

        Debug.Log("[RenderTextureAdapterManager] RegisterAllCanvasesInScene 完成, 注册了 " + count + " 个 Canvas");
    }

    public Vector2 ScreenToCanvasPoint(Vector2 screenPos)
    {
        if (_displayRect == null || _renderTexture == null)
            return screenPos;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _displayRect, screenPos, null, out localPoint);

        Vector2 rectSize = _displayRect.rect.size;
        if (rectSize.x <= 0 || rectSize.y <= 0)
            return screenPos;

        float canvasX = (localPoint.x / rectSize.x + 0.5f) * _referenceWidth;
        float canvasY = (localPoint.y / rectSize.y + 0.5f) * _referenceHeight;

        return new Vector2(canvasX, canvasY);
    }

    public static Vector2 ConvertScreenPoint(Vector2 screenPos)
    {
        if (Instance == null)
            return screenPos;

        return Instance.ScreenToCanvasPoint(screenPos);
    }

    public static Vector2 GetMousePosition()
    {
        return ConvertScreenPoint(Input.mousePosition);
    }

    public void SetLetterboxColor(Color color)
    {
        _letterboxColor = color;

        if (_uiCamera != null)
            _uiCamera.backgroundColor = color;

        if (_letterboxLeft != null) _letterboxLeft.color = color;
        if (_letterboxRight != null) _letterboxRight.color = color;
        if (_letterboxTop != null) _letterboxTop.color = color;
        if (_letterboxBottom != null) _letterboxBottom.color = color;
    }

    public void SetLetterboxDecoration(Sprite decoration, Color color)
    {
        _letterboxDecoration = decoration;
        _letterboxDecorationColor = color;

        var borders = new[] { _letterboxLeft, _letterboxRight, _letterboxTop, _letterboxBottom };
        foreach (var border in borders)
        {
            if (border == null) continue;

            if (decoration != null)
            {
                border.sprite = decoration;
                border.type = Image.Type.Tiled;
                border.color = color;
            }
            else
            {
                border.sprite = null;
                border.type = Image.Type.Simple;
                border.color = _letterboxColor;
            }
        }
    }

    public void SetDisplayAlpha(float alpha)
    {
        if (_displayCanvasGroup != null)
            _displayCanvasGroup.alpha = Mathf.Clamp01(alpha);
    }
}
