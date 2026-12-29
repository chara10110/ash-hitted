using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIBackgroundLighting : MonoBehaviour
{
    [Header("主光 Key - 左上暖金")]
    [SerializeField] private Color _keyColor = new Color(1f, 0.78f, 0.45f, 1f);
    [SerializeField] private float _keyRadius = 0.65f;
    [SerializeField] private float _keyBreathPeriod = 7f;
    [SerializeField] private float _keyBreathMin = 0.10f;
    [SerializeField] private float _keyBreathMax = 0.18f;

    [Header("补光 Fill - 右下冷蓝")]
    [SerializeField] private Color _fillColor = new Color(0.3f, 0.5f, 1f, 1f);
    [SerializeField] private float _fillRadius = 0.45f;
    [SerializeField] private float _fillBreathPeriod = 11f;
    [SerializeField] private float _fillBreathMin = 0.06f;
    [SerializeField] private float _fillBreathMax = 0.12f;

    [Header("压暗 Rim - 底部暗紫")]
    [SerializeField] private Color _bottomColor = new Color(0.08f, 0.04f, 0.16f, 1f);
    [SerializeField] private float _bottomStartY = 0.35f;
    [SerializeField] private float _bottomBreathPeriod = 13f;
    [SerializeField] private float _bottomBreathMin = 0.08f;
    [SerializeField] private float _bottomBreathMax = 0.16f;

    [Header("暗角 Vignette")]
    [SerializeField] private Color _vignetteColor = new Color(0f, 0f, 0f, 0.50f);
    [SerializeField] private float _vignetteStart = 0.55f;
    [SerializeField] private float _vignetteFeatherMin = 0.40f;

    [Header("体积光 God Rays")]
    [SerializeField] private Color _godRayColor = new Color(1f, 0.88f, 0.65f, 1f);
    [SerializeField] private Vector2 _godRayOrigin = new Vector2(0.08f, 0.93f);
    [SerializeField] private int _godRayCount = 14;
    [SerializeField] private float _godRayHalfWidth = 3.5f;
    [SerializeField] private float _godRayMaxAlpha = 0.07f;
    [SerializeField] private float _godRayBreathPeriod = 17f;
    [SerializeField] private float _godRayBreathMin = 0.03f;
    [SerializeField] private float _godRayBreathMax = 0.07f;

    [Header("顶部天空渐变")]
    [SerializeField] private Color _skyColor = new Color(0.02f, 0.03f, 0.10f, 1f);
    [SerializeField] private float _skyEndY = 0.45f;
    [SerializeField] private float _skyMaxAlpha = 0.12f;
    [SerializeField] private float _skyBreathPeriod = 19f;
    [SerializeField] private float _skyBreathMin = 0.05f;
    [SerializeField] private float _skyBreathMax = 0.12f;

    [Header("Debug - 关闭此项以隐藏调试层")]
    [SerializeField] private bool _showDebugOverlay = true;

    [Header("纹理精度")]
    [SerializeField] private int _textureSize = 256;

    [Header("色彩映射 - 统一调色")]
    [SerializeField] private Color _globalTint = new Color(0.02f, 0.02f, 0.08f, 0.12f);

    private Image _keyLayer;
    private Image _fillLayer;
    private Image _bottomLayer;
    private Image _vignetteLayer;
    private Image _godRayLayer;
    private Image _skyLayer;
    private Image _tintLayer;
    private Image _debugLayer;

    public bool TexturesReady { get; private set; }

    public bool Paused { get; set; }

    private Coroutine _buildCoroutine;
    private Coroutine _keyBreathCoroutine;
    private Coroutine _fillBreathCoroutine;
    private Coroutine _bottomBreathCoroutine;
    private Coroutine _godRayBreathCoroutine;
    private Coroutine _skyBreathCoroutine;

    private void Awake()
    {
        Debug.Log("[UIBackgroundLighting] Awake - 创建光照层容器");
        CreateLayerContainers();
    }

    private void Start()
    {
        _buildCoroutine = StartCoroutine(BuildTexturesCoroutine());
    }

    private void OnEnable()
    {
        Debug.Log("[UIBackgroundLighting] OnEnable - 启动呼吸动画");
        if (_keyLayer != null)
            _keyBreathCoroutine = StartCoroutine(Breathe(_keyLayer, _keyBreathMin, _keyBreathMax, _keyBreathPeriod, 0f));
        if (_fillLayer != null)
            _fillBreathCoroutine = StartCoroutine(Breathe(_fillLayer, _fillBreathMin, _fillBreathMax, _fillBreathPeriod, Mathf.PI * 0.4f));
        if (_bottomLayer != null)
            _bottomBreathCoroutine = StartCoroutine(Breathe(_bottomLayer, _bottomBreathMin, _bottomBreathMax, _bottomBreathPeriod, Mathf.PI * 0.7f));
        if (_godRayLayer != null)
            _godRayBreathCoroutine = StartCoroutine(Breathe(_godRayLayer, _godRayBreathMin, _godRayBreathMax, _godRayBreathPeriod, Mathf.PI * 1.1f));
        if (_skyLayer != null)
            _skyBreathCoroutine = StartCoroutine(Breathe(_skyLayer, _skyBreathMin, _skyBreathMax, _skyBreathPeriod, Mathf.PI * 0.2f));
    }

    private void OnDisable()
    {
        StopBreatheCoroutine(ref _keyBreathCoroutine);
        StopBreatheCoroutine(ref _fillBreathCoroutine);
        StopBreatheCoroutine(ref _bottomBreathCoroutine);
        StopBreatheCoroutine(ref _godRayBreathCoroutine);
        StopBreatheCoroutine(ref _skyBreathCoroutine);
    }

    private void StopBreatheCoroutine(ref Coroutine cr)
    {
        if (cr != null) { StopCoroutine(cr); cr = null; }
    }

    private void CreateLayerContainers()
    {
        _vignetteLayer = CreateLayer("Lighting_Vignette", true);
        _vignetteLayer.color = new Color(1f, 1f, 1f, _vignetteColor.a);

        _skyLayer = CreateLayer("Lighting_Sky", true);
        _skyLayer.color = new Color(1f, 1f, 1f, _skyMaxAlpha);

        _bottomLayer = CreateLayer("Lighting_Rim", true);
        _bottomLayer.color = new Color(1f, 1f, 1f, _bottomColor.a);

        _fillLayer = CreateLayer("Lighting_Fill", false);
        _fillLayer.color = new Color(1f, 1f, 1f, _fillColor.a);

        _keyLayer = CreateLayer("Lighting_Key", false);
        _keyLayer.color = new Color(1f, 1f, 1f, _keyColor.a);

        _godRayLayer = CreateLayer("Lighting_GodRays", false);
        _godRayLayer.color = new Color(1f, 1f, 1f, _godRayMaxAlpha);

        _tintLayer = CreateLayer("Lighting_Tint", false);

        if (_showDebugOverlay)
        {
            _debugLayer = CreateLayer("Lighting_Debug", false);
            _debugLayer.color = new Color(1f, 0f, 0f, 0.25f);
        }

        Debug.Log("[UIBackgroundLighting] 容器创建完成, 子物体数量: " + transform.childCount);
    }

    private Image CreateLayer(string name, bool asFirstSibling)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        if (asFirstSibling)
            go.transform.SetAsFirstSibling();

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = go.AddComponent<Image>();
        img.color = Color.white;
        img.raycastTarget = false;

        return img;
    }

    private IEnumerator BuildTexturesCoroutine()
    {
        _tintLayer.sprite = GenerateWhiteTexture();
        _tintLayer.color = _globalTint;
        yield return null;

        _vignetteLayer.sprite = GenerateVignette();
        yield return null;

        _skyLayer.sprite = GenerateTopGradient(_skyEndY, _skyColor);
        yield return null;

        _bottomLayer.sprite = GenerateVerticalGradient(_bottomStartY, _bottomColor);
        yield return null;

        _fillLayer.sprite = GenerateRadialGradient(new Vector2(1f, 0f), _fillRadius, _fillColor);
        yield return null;

        _keyLayer.sprite = GenerateRadialGradient(new Vector2(0f, 1f), _keyRadius, _keyColor);
        yield return null;

        _godRayLayer.sprite = GenerateGodRays();
        yield return null;

        if (_debugLayer != null)
        {
            _debugLayer.sprite = GenerateDebugOverlay();
            yield return null;
        }

        TexturesReady = true;
        Debug.Log("[UIBackgroundLighting] 纹理构建完成");
    }

    private Image CreateBottomLayer(string name, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        go.transform.SetAsFirstSibling();

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.raycastTarget = false;

        return img;
    }

    private Image CreateTopLayer(string name, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(transform, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.raycastTarget = false;

        return img;
    }

    private Sprite GenerateRadialGradient(Vector2 origin, float radius, Color color)
    {
        int size = _textureSize;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float r = color.r;
        float g = color.g;
        float b = color.b;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / (size - 1);
                float v = (float)y / (size - 1);
                float dx = u - origin.x;
                float dy = v - origin.y;
                float dist = Mathf.Sqrt(dx * dx + dy * dy) / radius;
                float alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(dist));
                alpha = Mathf.Pow(alpha, 1.8f);
                tex.SetPixel(x, y, new Color(r, g, b, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateVerticalGradient(float startY, Color color)
    {
        int size = _textureSize;
        var tex = new Texture2D(size, 2, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float r = color.r;
        float g = color.g;
        float b = color.b;

        for (int y = 0; y < 2; y++)
        {
            float v = (float)y / 1f;
            float alpha = v < startY ? 0f : Mathf.SmoothStep(startY, 1f, v);
            for (int x = 0; x < size; x++)
            {
                tex.SetPixel(x, y, new Color(r, g, b, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, 2), new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateTopGradient(float endY, Color color)
    {
        int size = _textureSize;
        var tex = new Texture2D(size, 2, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float r = color.r;
        float g = color.g;
        float b = color.b;

        for (int y = 0; y < 2; y++)
        {
            float v = 1f - (float)y / 1f;
            float alpha = v < endY ? 0f : Mathf.SmoothStep(endY, 1f, v);
            for (int x = 0; x < size; x++)
            {
                tex.SetPixel(x, y, new Color(r, g, b, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, 2), new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateGodRays()
    {
        int size = _textureSize;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float cr = _godRayColor.r;
        float cg = _godRayColor.g;
        float cb = _godRayColor.b;

        float originU = _godRayOrigin.x;
        float originV = _godRayOrigin.y;
        float halfWidthDeg = _godRayHalfWidth;
        float maxDist = Mathf.Sqrt(originU * originU + (1f - originV) * (1f - originV));

        float[] rayAngles = new float[_godRayCount];
        float[] rayWidths = new float[_godRayCount];
        float[] rayStrengths = new float[_godRayCount];

        float angleStart = -65f;
        float angleEnd = 25f;
        float angleRange = angleEnd - angleStart;

        for (int i = 0; i < _godRayCount; i++)
        {
            float t = (float)i / (_godRayCount - 1);
            float baseAngle = angleStart + t * angleRange;
            float jitter = (Mathf.PerlinNoise(i * 0.77f, 0.31f) - 0.5f) * angleRange * 0.3f;
            rayAngles[i] = (baseAngle + jitter) * Mathf.Deg2Rad;

            rayWidths[i] = halfWidthDeg * (0.6f + Mathf.PerlinNoise(i * 1.13f, 0.87f) * 0.8f);
            rayStrengths[i] = 0.5f + Mathf.PerlinNoise(i * 1.57f, 0.23f) * 0.5f;
        }

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / (size - 1);
                float v = (float)y / (size - 1);
                float dx = u - originU;
                float dy = v - originV;

                if (dx < 0f && dy > 0f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float pixelAngle = Mathf.Atan2(-dy, dx);

                float totalAlpha = 0f;

                for (int i = 0; i < _godRayCount; i++)
                {
                    float angleDiff = Mathf.Abs(Mathf.DeltaAngle(pixelAngle * Mathf.Rad2Deg, rayAngles[i] * Mathf.Rad2Deg));
                    if (angleDiff >= rayWidths[i] * 2f) continue;

                    float angleContribution = 1f - Mathf.Clamp01(angleDiff / rayWidths[i]);
                    angleContribution = Mathf.SmoothStep(0f, 1f, angleContribution);

                    float distFactor = 1f - Mathf.Clamp01(dist / (maxDist * 0.9f));
                    distFactor = distFactor * distFactor;

                    totalAlpha += angleContribution * distFactor * rayStrengths[i] * 0.6f;
                }

                totalAlpha = Mathf.Clamp01(totalAlpha);
                totalAlpha = Mathf.SmoothStep(0f, 1f, totalAlpha);

                tex.SetPixel(x, y, new Color(cr, cg, cb, totalAlpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateVignette()
    {
        int size = _textureSize;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float featherLen = _vignetteStart - _vignetteFeatherMin;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = Mathf.Abs(x - half) / half;
                float v = Mathf.Abs(y - half) / half;
                float edge = Mathf.Max(u, v);

                float alpha;
                if (edge < _vignetteFeatherMin)
                    alpha = 0f;
                else if (edge < _vignetteStart)
                    alpha = Mathf.SmoothStep(0f, 1f, (edge - _vignetteFeatherMin) / featherLen);
                else
                    alpha = Mathf.Lerp(1f, 1.4f, (edge - _vignetteStart) / (1f - _vignetteStart));

                tex.SetPixel(x, y, new Color(0f, 0f, 0f, Mathf.Clamp01(alpha)));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateWhiteTexture()
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }

    private Sprite GenerateDebugOverlay()
    {
        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        float inner = half * 0.85f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - half);
                float dy = Mathf.Abs(y - half);
                float maxD = Mathf.Max(dx, dy);

                float alpha;
                if (maxD < inner)
                    alpha = 0f;
                else
                    alpha = Mathf.SmoothStep(inner, half, maxD);

                tex.SetPixel(x, y, new Color(1f, 0.2f, 0.2f, alpha * 0.4f));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private IEnumerator Breathe(Image layer, float minAlpha, float maxAlpha, float period, float phaseOffset)
    {
        if (layer == null) yield break;
        while (layer != null && layer.gameObject != null)
        {
            if (!Paused)
            {
                float t = (Mathf.Sin(Time.time * 2f * Mathf.PI / period + phaseOffset) + 1f) * 0.5f;
                float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
                Color c = layer.color;
                c.a = alpha;
                layer.color = c;
            }
            yield return null;
        }
    }
}
