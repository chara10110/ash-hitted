using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ButtonEdgeHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform _targetIcon;
    [SerializeField] private Color _glowColor = new Color(1f, 0.92f, 0.7f, 0.5f);
    [SerializeField] private float _glowExtend = 16f;
    [SerializeField] private float _fadeInDuration = 0.2f;
    [SerializeField] private float _fadeOutDuration = 0.25f;
    [SerializeField] private int _maxSourceSize = 256;

    private Image _glowImage;
    private RectTransform _glowRt;
    private Coroutine _fadeCoroutine;
    private Button _button;
    private bool _isHovered;
    private bool _initialized;

    public void SetTargetIcon(RectTransform iconRt)
    {
        _targetIcon = iconRt;
    }

    public void PreWarm()
    {
        EnsureInitialized();
        if (_glowImage != null && _glowImage.sprite == null)
            _glowImage.sprite = BuildGlowSprite();
    }

    private void EnsureInitialized()
    {
        if (_initialized) return;
        _initialized = true;
        _button = GetComponent<Button>();
        CreateGlowImage();
    }

    private void CreateGlowImage()
    {
        if (_glowImage != null) return;

        RectTransform iconRt = GetIconRt();

        var glowGo = new GameObject("EdgeGlow", typeof(RectTransform));
        glowGo.transform.SetParent(iconRt, false);
        glowGo.transform.SetAsFirstSibling();

        _glowRt = glowGo.GetComponent<RectTransform>();
        _glowRt.anchorMin = new Vector2(0.5f, 0.5f);
        _glowRt.anchorMax = new Vector2(0.5f, 0.5f);
        _glowRt.pivot = new Vector2(0.5f, 0.5f);
        _glowRt.anchoredPosition = Vector2.zero;
        _glowRt.sizeDelta = Vector2.zero;

        _glowImage = glowGo.AddComponent<Image>();
        _glowImage.raycastTarget = false;
        _glowImage.color = new Color(_glowColor.r, _glowColor.g, _glowColor.b, 0f);
        _glowImage.type = Image.Type.Sliced;
    }

    private RectTransform GetIconRt()
    {
        if (_targetIcon != null) return _targetIcon;
        var img = GetComponent<Image>();
        if (img != null) return img.rectTransform;
        return transform as RectTransform;
    }

    private void UpdateGlowSize()
    {
        if (_glowRt == null) return;

        RectTransform iconRt = GetIconRt();
        if (iconRt == null) return;

        Vector2 iconSize = iconRt.rect.size;
        if (iconSize.x <= 0f) iconSize.x = iconRt.sizeDelta.x;
        if (iconSize.y <= 0f) iconSize.y = iconRt.sizeDelta.y;
        if (iconSize.x <= 0f) iconSize.x = 200f;
        if (iconSize.y <= 0f) iconSize.y = 200f;

        _glowRt.sizeDelta = new Vector2(iconSize.x + _glowExtend * 2f, iconSize.y + _glowExtend * 2f);
    }

    private Sprite BuildGlowSprite()
    {
        RectTransform iconRt = GetIconRt();
        Image iconImg = iconRt != null ? iconRt.GetComponent<Image>() : null;
        Sprite srcSprite = iconImg != null ? iconImg.sprite : null;

        if (srcSprite == null) return BuildFallbackBoxGlow();

        float[] srcAlpha;
        int srcW, srcH;
        if (!ReadSpriteAlpha(srcSprite, out srcAlpha, out srcW, out srcH))
            return BuildFallbackBoxGlow();

        if (srcW <= 0 || srcH <= 0) return BuildFallbackBoxGlow();

        UpdateGlowSize();
        Vector2 size = _glowRt.sizeDelta;
        int glowW = Mathf.RoundToInt(size.x);
        int glowH = Mathf.RoundToInt(size.y);
        glowW = Mathf.Clamp(glowW, 1, 1024);
        glowH = Mathf.Clamp(glowH, 1, 1024);

        float extendPixels = _glowExtend;
        int searchRadius = Mathf.CeilToInt(extendPixels) + 1;
        float extendSq = extendPixels * extendPixels;

        float scaleW = (float)glowW / (srcW + extendPixels * 2f);
        float scaleH = (float)glowH / (srcH + extendPixels * 2f);

        var glowTex = new Texture2D(glowW, glowH, TextureFormat.RGBA32, false);
        glowTex.wrapMode = TextureWrapMode.Clamp;
        glowTex.filterMode = FilterMode.Bilinear;
        Color clear = Color.clear;

        for (int y = 0; y < glowH; y++)
        {
            for (int x = 0; x < glowW; x++)
            {
                float srcFX = x / scaleW - extendPixels;
                float srcFY = y / scaleH - extendPixels;

                int srcIX = Mathf.RoundToInt(srcFX - 0.001f);
                int srcIY = Mathf.RoundToInt(srcFY - 0.001f);

                bool insideSource = srcIX >= 0 && srcIX < srcW && srcIY >= 0 && srcIY < srcH;

                if (insideSource && srcAlpha[srcIY * srcW + srcIX] > 0.01f)
                {
                    glowTex.SetPixel(x, y, clear);
                    continue;
                }

                float nearestSq = float.MaxValue;
                int sr = Mathf.Min(searchRadius, Mathf.Max(glowW, glowH));

                for (int dy = -sr; dy <= sr; dy++)
                {
                    int ny = srcIY + dy;
                    if (ny < 0 || ny >= srcH) continue;
                    float dySq = dy * dy;
                    int rowBase = ny * srcW;

                    for (int dx = -sr; dx <= sr; dx++)
                    {
                        int nx = srcIX + dx;
                        if (nx < 0 || nx >= srcW) continue;

                        if (srcAlpha[rowBase + nx] > 0.01f)
                        {
                            float distSq = dx * dx + dy * dy;
                            if (distSq < nearestSq)
                                nearestSq = distSq;
                        }
                    }
                }

                if (nearestSq < float.MaxValue)
                {
                    float dist = Mathf.Sqrt(nearestSq);
                    float alpha = 1f - Mathf.Clamp01(dist / extendPixels);
                    alpha = Mathf.SmoothStep(0f, 1f, alpha);
                    alpha *= _glowColor.a;
                    glowTex.SetPixel(x, y, new Color(_glowColor.r, _glowColor.g, _glowColor.b, alpha));
                }
                else
                {
                    glowTex.SetPixel(x, y, clear);
                }
            }
        }

        glowTex.Apply();
        return Sprite.Create(glowTex, new Rect(0, 0, glowW, glowH), new Vector2(0.5f, 0.5f));
    }

    private bool ReadSpriteAlpha(Sprite sprite, out float[] alpha, out int width, out int height)
    {
        alpha = null;
        width = 0;
        height = 0;

        Texture2D tex = sprite.texture;
        if (tex == null) return false;

        Rect rect = sprite.rect;
        int srcW = Mathf.RoundToInt(rect.width);
        int srcH = Mathf.RoundToInt(rect.height);
        if (srcW <= 0 || srcH <= 0) return false;

        int maxSize = Mathf.Max(srcW, srcH);
        float scale = 1f;
        if (maxSize > _maxSourceSize)
            scale = (float)_maxSourceSize / maxSize;

        width = Mathf.RoundToInt(srcW * scale);
        height = Mathf.RoundToInt(srcH * scale);
        alpha = new float[width * height];

        bool readable = tex.isReadable;
        Texture2D readableTex = null;

        if (!readable)
        {
            readableTex = MakeReadableCopy(sprite);
            if (readableTex == null) return false;
        }
        else
        {
            readableTex = tex;
        }

        try
        {
            int srcRX = Mathf.RoundToInt(rect.x);
            int srcRY = Mathf.RoundToInt(rect.y);

            for (int y = 0; y < height; y++)
            {
                int srcY = srcRY + Mathf.FloorToInt(y / scale);
                int rowBase = y * width;
                for (int x = 0; x < width; x++)
                {
                    int srcX = srcRX + Mathf.FloorToInt(x / scale);
                    Color c = readableTex.GetPixel(srcX, srcY);
                    alpha[rowBase + x] = c.a;
                }
            }
        }
        finally
        {
            if (!readable && readableTex != null)
                DestroyImmediate(readableTex);
        }

        return true;
    }

    private Texture2D MakeReadableCopy(Sprite sprite)
    {
        Texture2D srcTex = sprite.texture;
        if (srcTex == null) return null;

        Rect rect = sprite.rect;
        int w = Mathf.RoundToInt(rect.width);
        int h = Mathf.RoundToInt(rect.height);
        if (w <= 0 || h <= 0) return null;

        var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        rt.filterMode = FilterMode.Bilinear;

        var prevActive = RenderTexture.active;
        RenderTexture.active = rt;

        GL.Clear(true, true, Color.clear);

        Graphics.Blit(srcTex, rt);

        var copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Rect pixelRect = new Rect(rect.x, srcTex.height - rect.y - rect.height, rect.width, rect.height);

        float scale = (float)w / rect.width;
        copy.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        copy.Apply();

        RenderTexture.active = prevActive;
        RenderTexture.ReleaseTemporary(rt);

        return copy;
    }

    private Sprite BuildFallbackBoxGlow()
    {
        UpdateGlowSize();
        Vector2 size = _glowRt.sizeDelta;
        int texSize = 128;
        int w = texSize;
        int h = texSize;

        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float innerX = _glowExtend / size.x;
        float innerY = _glowExtend / size.y;
        float halfW = w * 0.5f;
        float halfH = h * 0.5f;
        float innerW = halfW * (1f - innerX * 2f);
        float innerH = halfH * (1f - innerY * 2f);
        if (innerW < 1f) innerW = 1f;
        if (innerH < 1f) innerH = 1f;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Abs(x - halfW);
                float dy = Mathf.Abs(y - halfH);

                float edgeX = (dx - innerW) / (halfW - innerW);
                float edgeY = (dy - innerH) / (halfH - innerH);
                float edge = Mathf.Max(edgeX, edgeY);
                edge = Mathf.Clamp01(edge);

                float alpha = Mathf.SmoothStep(0f, 1f, edge);
                alpha *= _glowColor.a;

                tex.SetPixel(x, y, new Color(_glowColor.r, _glowColor.g, _glowColor.b, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_button != null && !_button.interactable) return;
        _isHovered = true;

        EnsureInitialized();

        if (_glowImage != null && _glowImage.sprite == null)
            _glowImage.sprite = BuildGlowSprite();

        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = StartCoroutine(FadeGlow(1f, _fadeInDuration));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;

        EnsureInitialized();

        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = StartCoroutine(FadeGlow(0f, _fadeOutDuration));
    }

    private IEnumerator FadeGlow(float targetAlpha, float duration)
    {
        if (_glowImage == null) yield break;
        _glowImage.gameObject.SetActive(true);

        float startAlpha = _glowImage.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            Color c = _glowImage.color;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            _glowImage.color = c;
            yield return null;
        }

        Color final = _glowImage.color;
        final.a = targetAlpha;
        _glowImage.color = final;

        if (targetAlpha <= 0.01f)
            _glowImage.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_glowRt != null)
            UpdateGlowSize();
    }

    private void OnDisable()
    {
        _isHovered = false;
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }
        if (_glowImage != null)
        {
            _glowImage.color = new Color(_glowColor.r, _glowColor.g, _glowColor.b, 0f);
            _glowImage.gameObject.SetActive(false);
        }
    }
}
