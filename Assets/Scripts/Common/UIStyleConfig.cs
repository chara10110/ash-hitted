using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class UIStyleConfig
{
    public static readonly Color BackgroundColor = new Color(0.08f, 0.1f, 0.16f, 1f);
    public static readonly Color PanelColor = new Color(1f, 1f, 1f, 0f);
    public static readonly Color PanelBorderColor = new Color(0.25f, 0.3f, 0.45f, 0.6f);
    public static readonly Color PrimaryTextColor = new Color(0.95f, 0.95f, 0.98f, 1f);
    public static readonly Color SecondaryTextColor = new Color(0.65f, 0.68f, 0.75f, 1f);
    public static readonly Color AccentColor = new Color(0.3f, 0.6f, 1f, 1f);
    public static readonly Color DangerColor = new Color(0.95f, 0.35f, 0.35f, 1f);
    public static readonly Color SuccessColor = new Color(0.35f, 0.85f, 0.45f, 1f);
    public static readonly Color WarningColor = new Color(1f, 0.75f, 0.2f, 1f);
    public static readonly Color DisabledColor = new Color(0.25f, 0.28f, 0.35f, 1f);
    public static readonly Color ButtonNormalColor = new Color(0.22f, 0.28f, 0.42f, 1f);
    public static readonly Color ButtonHoverColor = new Color(0.32f, 0.42f, 0.6f, 1f);
    public static readonly Color ButtonPressedColor = new Color(0.15f, 0.2f, 0.32f, 1f);
    public static readonly Color SelectedHighlightColor = new Color(0.25f, 0.55f, 0.95f, 0.5f);
    public static readonly Color ShadowColor = new Color(0f, 0f, 0f, 0.35f);
    public static readonly Color OverlayColor = new Color(0f, 0f, 0f, 0.6f);

    public const float CornerRadius = 8f;
    public const float PanelPadding = 20f;
    public const float ButtonHeight = 44f;
    public const float CardWidth = 120f;
    public const float CardHeight = 160f;
    public const float SmallSpacing = 8f;
    public const float MediumSpacing = 16f;
    public const float LargeSpacing = 24f;
    public const float TitleFontSize = 28f;
    public const float HeaderFontSize = 22f;
    public const float BodyFontSize = 16f;
    public const float SmallFontSize = 13f;

    public static void ApplyButtonStyle(Button btn, bool isPrimary = false)
    {
        if (btn == null) return;

        var colors = btn.colors;
        if (isPrimary)
        {
            colors.normalColor = AccentColor;
            colors.highlightedColor = AccentColor * 1.2f;
            colors.pressedColor = AccentColor * 0.8f;
        }
        else
        {
            colors.normalColor = ButtonNormalColor;
            colors.highlightedColor = ButtonHoverColor;
            colors.pressedColor = ButtonPressedColor;
        }
        colors.selectedColor = colors.normalColor;
        colors.disabledColor = DisabledColor;
        colors.fadeDuration = 0.15f;
        btn.colors = colors;

        if (btn.targetGraphic != null)
        {
            btn.targetGraphic.color = colors.normalColor;
        }
    }

    public static void ApplyPanelStyle(Image panel)
    {
        if (panel == null) return;

        panel.color = PanelColor;

        if (panel.sprite == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            panel.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            panel.type = Image.Type.Simple;
        }
    }

    public static void ApplyTextStyle(TMP_Text text, bool isHeader = false, bool isTitle = false)
    {
        if (text == null) return;

        if (isTitle)
        {
            text.fontSize = TitleFontSize;
        }
        else if (isHeader)
        {
            text.fontSize = HeaderFontSize;
            text.enableAutoSizing = true;
        }
        else
        {
            text.fontSize = BodyFontSize;
        }
    }

    public static void ApplyOverlayStyle(Image overlay)
    {
        if (overlay == null) return;

        overlay.color = OverlayColor;
    }
}
