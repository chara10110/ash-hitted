using UnityEngine;
using UnityEngine.UI;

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

    public static void ApplyButtonFeedback(Button button)
    {
        if (button == null) return;
        if (button.GetComponent<UIButtonFeedback>() == null)
            button.gameObject.AddComponent<UIButtonFeedback>();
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
}
