using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class UIHelper
{
    public static CanvasGroup GetOrAddCanvasGroup(GameObject go)
    {
        if (go == null) return null;
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    public static void EnsureCanvasScaler(Canvas canvas)
    {
        if (canvas == null) return;
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1.0f;
        }
    }

    public static void EnsureRenderTextureAdapter(Canvas canvas)
    {
        if (canvas == null) return;
        if (canvas.renderMode == RenderMode.WorldSpace) return;

        if (RenderTextureAdapterManager.Instance == null)
        {
            var existing = Object.FindObjectOfType<RenderTextureAdapterManager>();
            if (existing == null)
            {
                var go = new GameObject("[RenderTextureAdapter]");
                go.AddComponent<RenderTextureAdapterManager>();
            }
        }

        if (RenderTextureAdapterManager.Instance != null)
            RenderTextureAdapterManager.Instance.RegisterCanvas(canvas);
    }

    public static void EnsureRenderTextureRaycaster(Canvas canvas)
    {
        if (canvas == null) return;
        if (canvas.renderMode == RenderMode.WorldSpace) return;

        if (RenderTextureAdapterManager.Instance == null)
        {
            var existing = Object.FindObjectOfType<RenderTextureAdapterManager>();
            if (existing == null)
            {
                var go = new GameObject("[RenderTextureAdapter]");
                go.AddComponent<RenderTextureAdapterManager>();
            }
        }

        if (RenderTextureAdapterManager.Instance != null)
            RenderTextureAdapterManager.Instance.SetupRaycasterOnly(canvas);
    }

    public static void EnsureGraphicRaycaster(Canvas canvas)
    {
        if (canvas == null) return;
        var raycaster = canvas.GetComponent<GraphicRaycaster>();
        if (raycaster == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    public static void EnsurePanelAnchor(RectTransform rt, string preset)
    {
        if (rt == null) return;

        switch (preset)
        {
            case "center":
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                break;
            case "topFull":
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 0f);
                break;
            case "bottomFull":
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, 0f);
                break;
            case "topRight":
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = Vector2.zero;
                break;
            case "topLeft":
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = Vector2.zero;
                break;
            case "bottomRight":
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(1f, 0f);
                rt.anchoredPosition = Vector2.zero;
                break;
            case "bottomLeft":
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = new Vector2(0f, 0f);
                rt.anchoredPosition = Vector2.zero;
                break;
            case "fill":
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = Vector2.zero;
                break;
            case "leftFull":
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(0f, rt.sizeDelta.y);
                break;
            case "rightFull":
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(0f, rt.sizeDelta.y);
                break;
            default:
                Debug.LogWarning("UIHelper.EnsurePanelAnchor: unrecognized preset '" + preset + "'");
                break;
        }
    }

    public static void ApplyDropShadow(GameObject target, float distance = 22f)
    {
        if (target == null) return;

        var shadowGo = new GameObject("Shadow");
        shadowGo.transform.SetParent(target.transform, false);
        shadowGo.transform.SetAsFirstSibling();

        var rt = shadowGo.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = Vector2.zero;
        rt.offsetMin = new Vector2(distance, -distance);
        rt.offsetMax = new Vector2(distance, -distance);

        shadowGo.AddComponent<CanvasRenderer>();

        var img = shadowGo.AddComponent<Image>();
        Color shadowColor = UIStyleConfig.ShadowColor;
        shadowColor.a = Mathf.Min(shadowColor.a * 1.4f, 0.8f);
        img.color = shadowColor;
        img.raycastTarget = false;
    }

    public static void ApplyCardContainerStyle(Transform container)
    {
        if (container == null) return;

        var layout = container.GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
        {
            layout = container.gameObject.AddComponent<HorizontalLayoutGroup>();
        }

        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.spacing = UIStyleConfig.MediumSpacing;
    }

    public static UIButtonFeedback ApplyButtonFeedback(Button button)
    {
        if (button == null) return null;
        var feedback = button.GetComponent<UIButtonFeedback>();
        if (feedback == null)
            feedback = button.gameObject.AddComponent<UIButtonFeedback>();
        return feedback;
    }

    public static void ApplyButtonEdgeHighlight(Button button, RectTransform iconRt = null)
    {
        if (button == null) return;
        var highlight = button.GetComponent<ButtonEdgeHighlight>();
        if (highlight == null)
            highlight = button.gameObject.AddComponent<ButtonEdgeHighlight>();
        if (iconRt != null)
            highlight.SetTargetIcon(iconRt);
    }

    public static Button CreateExitButton(RectTransform parent)
    {
        if (parent == null) return null;

        var btnGo = new GameObject("ExitButton");
        btnGo.transform.SetParent(parent, false);

        var btnRt = btnGo.AddComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(0.5f, 0.5f);
        btnRt.anchorMax = new Vector2(0.5f, 0.5f);
        btnRt.pivot = new Vector2(0.5f, 0.5f);
        btnRt.sizeDelta = new Vector2(200, 50);

        btnGo.AddComponent<CanvasRenderer>();

        var btnImg = btnGo.AddComponent<Image>();
        btnImg.color = UIStyleConfig.DangerColor;

        var button = btnGo.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = UIStyleConfig.DangerColor;
        colors.highlightedColor = new Color(0.85f, 0.3f, 0.3f, 1f);
        colors.pressedColor = new Color(0.7f, 0.2f, 0.2f, 1f);
        colors.disabledColor = UIStyleConfig.DisabledColor;
        button.colors = colors;

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(btnGo.transform, false);

        var textRt = textGo.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;

        textGo.AddComponent<CanvasRenderer>();

        var text = textGo.AddComponent<TextMeshProUGUI>();
        text.text = "退出游戏";
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;

        button.onClick.AddListener(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });

        return button;
    }
}
