using UnityEngine;
using UnityEngine.UI;

public class FloatingCard : MonoBehaviour
{
    public static bool Enabled = false;

    [Header("Float Settings")]
    [SerializeField] private float _floatAmplitude = 3f;
    [SerializeField] private float _floatPeriodMin = 3f;
    [SerializeField] private float _floatPeriodMax = 4.5f;

    [Header("Shadow Settings")]
    [SerializeField] private Vector2 _shadowOffsetMin = new Vector2(4f, -4f);
    [SerializeField] private Vector2 _shadowOffsetMax = new Vector2(7f, -7f);
    [SerializeField] private float _shadowAlphaMin = 0.15f;
    [SerializeField] private float _shadowAlphaMax = 0.25f;

    [Header("Border Glow")]
    [SerializeField] private float _borderGlowExtend = 22f;
    [SerializeField] private float _borderBreathPeriod = 2.2f;
    [SerializeField] private float _borderAlphaMin = 0.7f;
    [SerializeField] private float _borderAlphaMax = 1.0f;
    [SerializeField] private int _borderParticleCount = 8;

    private RectTransform _rectTransform;
    private GameObject _shadowGo;
    private RectTransform _shadowRect;
    private Image _shadowImage;
    private Color _shadowBaseColor;

    private GameObject _borderGlowGo;
    private RectTransform _borderGlowRect;
    private Image _borderGlowImage;
    private Coroutine _borderGlowCoroutine;
    private static Texture2D _cachedGlowParticleTexture;
    private static Sprite _cachedGlowParticleSprite;
    private GlowParticle[] _glowParticles;

    private GameObject _playableGlowGo;
    private Image _playableGlowImage;
    private Coroutine _playableGlowCoroutine;
    private Color _playableGlowColor = new Color(1f, 0.85f, 0.35f, 1f);

    private struct GlowParticle
    {
        public GameObject go;
        public RectTransform rt;
        public Image img;
        public float phase;
        public float speed;
        public float orbitRadius;
        public float baseAngle;
    }

    private float _floatPeriod;
    private float _phaseOffset;
    private float _elapsedTime;

    private Vector2 _baseAnchoredPosition;

    public bool Paused { get; set; }

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        FindOrCreateShadow();
        _floatPeriod = Random.Range(_floatPeriodMin, _floatPeriodMax);
        _phaseOffset = Random.Range(0f, _floatPeriod);
    }

    private static Sprite _cachedSoftShadowSprite;
    private static float _cachedSoftShadowCardW;
    private static float _cachedSoftShadowCardH;

    private void FindOrCreateShadow()
    {
        _shadowGo = transform.Find("Shadow")?.gameObject;
        if (_shadowGo != null)
        {
            _shadowRect = _shadowGo.GetComponent<RectTransform>();
            _shadowImage = _shadowGo.GetComponent<Image>();
            if (_shadowImage != null)
            {
                _shadowImage.raycastTarget = false;
                _shadowBaseColor = _shadowImage.color;
                float cardW = _rectTransform.sizeDelta.x;
                float cardH = _rectTransform.sizeDelta.y;
                if (cardW > 1f && cardH > 1f)
                    _shadowImage.sprite = GetSoftShadowSprite(cardW, cardH);
            }
            FixShadowSorting();
            return;
        }

        UIHelper.ApplyDropShadow(gameObject);
        _shadowGo = transform.Find("Shadow")?.gameObject;
        if (_shadowGo != null)
        {
            _shadowRect = _shadowGo.GetComponent<RectTransform>();
            _shadowImage = _shadowGo.GetComponent<Image>();
            if (_shadowImage != null)
            {
                _shadowImage.raycastTarget = false;
                _shadowBaseColor = _shadowImage.color;
                float cardW = _rectTransform.sizeDelta.x;
                float cardH = _rectTransform.sizeDelta.y;
                if (cardW > 1f && cardH > 1f)
                    _shadowImage.sprite = GetSoftShadowSprite(cardW, cardH);
            }
            FixShadowSorting();
        }
    }

    private Sprite GetSoftShadowSprite(float cardW, float cardH)
    {
        float targetW = Mathf.Round(cardW);
        float targetH = Mathf.Round(cardH);
        if (_cachedSoftShadowSprite != null && Mathf.Approximately(_cachedSoftShadowCardW, targetW) && Mathf.Approximately(_cachedSoftShadowCardH, targetH))
            return _cachedSoftShadowSprite;

        int texSize = 256;
        var tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float hs = (texSize - 1) * 0.5f;

        float hashVal = (gameObject.GetInstanceID() & 0xFF) / 255f;
        float blurBase = 0.28f;
        float blurVariation = hashVal * 0.18f;
        float blurNorm = blurBase + blurVariation;

        float aspectRatio = Mathf.Max(cardW, cardH) > 0f ? cardH / cardW : 1.3f;
        float hw = hs * 0.72f;
        float hh = hw * aspectRatio;

        Color[] pixels = new Color[texSize * texSize];

        for (int py = 0; py < texSize; py++)
        {
            for (int px = 0; px < texSize; px++)
            {
                float fx = px - hs;
                float fy = py - hs;
                float ax = Mathf.Abs(fx);
                float ay = Mathf.Abs(fy);
                float dx = ax - hw;
                float dy = ay - hh;
                float edgeDist = Mathf.Max(dx, dy);

                float blurPx = blurNorm * hs;
                float a;
                if (edgeDist <= -blurPx * 0.5f)
                    a = 1f;
                else if (edgeDist >= blurPx * 0.5f)
                    a = 0f;
                else
                {
                    float t = (edgeDist + blurPx * 0.5f) / blurPx;
                    t = Mathf.Clamp01(t);
                    a = 1f - t * t * (3f - 2f * t);
                }

                pixels[py * texSize + px] = new Color(0f, 0f, 0f, a);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        _cachedSoftShadowSprite = Sprite.Create(tex, new Rect(0, 0, texSize, texSize), new Vector2(0.5f, 0.5f));
        _cachedSoftShadowCardW = targetW;
        _cachedSoftShadowCardH = targetH;
        return _cachedSoftShadowSprite;
    }

    private void FixShadowSorting()
    {
        if (_shadowGo == null) return;
        var shadowCanvas = _shadowGo.GetComponent<Canvas>();
        if (shadowCanvas == null)
            shadowCanvas = _shadowGo.AddComponent<Canvas>();
        shadowCanvas.overrideSorting = true;
        shadowCanvas.sortingOrder = 1;
        if (_shadowGo.GetComponent<UnityEngine.UI.GraphicRaycaster>() != null)
            Destroy(_shadowGo.GetComponent<UnityEngine.UI.GraphicRaycaster>());

        int idx = transform.GetSiblingIndex();
        var cardCanvas = gameObject.GetComponent<Canvas>();
        if (cardCanvas == null)
            cardCanvas = gameObject.AddComponent<Canvas>();
        var rootCanvas = cardCanvas.rootCanvas;
        if (rootCanvas != cardCanvas)
        {
            cardCanvas.renderMode = rootCanvas.renderMode;
            cardCanvas.worldCamera = rootCanvas.worldCamera;
        }
        cardCanvas.overrideSorting = true;
        cardCanvas.sortingOrder = 2 + idx;
        UIHelper.EnsureRenderTextureRaycaster(cardCanvas);
    }

    public void UpdateSortingOrderBySibling()
    {
        var cc = GetComponent<Canvas>();
        if (cc != null) cc.sortingOrder = 2 + transform.GetSiblingIndex();
    }

    private void OnEnable()
    {
        var draggable = GetComponent<DraggableCard>();
        if (draggable != null)
            _baseAnchoredPosition = draggable.HomePosition;
        else
            _baseAnchoredPosition = _rectTransform.anchoredPosition;
        _elapsedTime = _phaseOffset;
    }

    public void ResetBasePosition()
    {
        var draggable = GetComponent<DraggableCard>();
        if (draggable != null)
            _baseAnchoredPosition = draggable.HomePosition;
        else
            _baseAnchoredPosition = _rectTransform.anchoredPosition;
    }

    private void Update()
    {
        if (!Enabled || Paused) return;

        _elapsedTime += Time.deltaTime;
        float t = _elapsedTime / _floatPeriod;
        float sinVal = Mathf.Sin(t * Mathf.PI * 2f);
        float offsetY = sinVal * _floatAmplitude;

        _rectTransform.anchoredPosition = new Vector2(_baseAnchoredPosition.x, _baseAnchoredPosition.y + offsetY);

        UpdateShadow(sinVal);
    }

    private void UpdateShadow(float sinVal)
    {
        if (_shadowRect == null || _shadowImage == null) return;

        float t = (sinVal + 1f) / 2f;
        Vector2 shadowOffset = Vector2.Lerp(_shadowOffsetMin, _shadowOffsetMax, t);
        _shadowRect.offsetMin = new Vector2(shadowOffset.x, shadowOffset.y);
        _shadowRect.offsetMax = new Vector2(shadowOffset.x, shadowOffset.y);

        float alpha = Mathf.Lerp(_shadowAlphaMin, _shadowAlphaMax, t);
        Color targetColor = _shadowBaseColor;
        targetColor.a = alpha;
        _shadowImage.color = Color.Lerp(_shadowImage.color, targetColor, Time.deltaTime * 8f);
    }

    public void SetShadowValues(Vector2 offset, float alpha)
    {
        if (_shadowRect != null)
        {
            _shadowRect.offsetMin = new Vector2(offset.x, offset.y);
            _shadowRect.offsetMax = new Vector2(offset.x, offset.y);
        }
        if (_shadowImage != null)
        {
            Color c = _shadowBaseColor;
            c.a = alpha;
            _shadowImage.color = c;
        }
    }

    public Vector2 GetShadowOffset()
    {
        if (_shadowRect != null)
            return _shadowRect.offsetMin;
        return Vector2.zero;
    }

    public float GetShadowAlpha()
    {
        if (_shadowImage != null)
            return _shadowImage.color.a;
        return 0f;
    }

    public void SetRespondFlame(bool active)
    {
        if (active && !gameObject.activeInHierarchy) return;
        if (active)
            CreateBorderGlow();
        else
            DestroyBorderGlow();
    }

    public void SetPlayableGlow(bool active, Color? glowColor = null)
    {
        if (active && !gameObject.activeInHierarchy) return;

        Color targetColor = glowColor ?? new Color(1f, 0.85f, 0.35f, 1f);

        if (active)
        {
            if (_playableGlowGo != null && _playableGlowColor == targetColor) return;

            if (_playableGlowGo != null)
            {
                if (_playableGlowCoroutine != null) { StopCoroutine(_playableGlowCoroutine); _playableGlowCoroutine = null; }
                Destroy(_playableGlowGo);
                _playableGlowGo = null; _playableGlowImage = null;
            }

            _playableGlowColor = targetColor;

            Canvas.ForceUpdateCanvases();

            float cardW = _rectTransform.sizeDelta.x;
            float cardH = _rectTransform.sizeDelta.y;
            if (cardW < 1f) cardW = 180f;
            if (cardH < 1f) cardH = 234f;

            float extend = _borderGlowExtend;

            _playableGlowGo = new GameObject("PlayableGlow", typeof(RectTransform), typeof(Image));
            _playableGlowGo.transform.SetParent(transform, false);
            _playableGlowGo.transform.SetAsFirstSibling();
            var glowRt = _playableGlowGo.GetComponent<RectTransform>();
            glowRt.anchorMin = new Vector2(0.5f, 0.5f);
            glowRt.anchorMax = new Vector2(0.5f, 0.5f);
            glowRt.pivot = new Vector2(0.5f, 0.5f);
            glowRt.sizeDelta = new Vector2(cardW + extend * 2f, cardH + extend * 2f);
            glowRt.anchoredPosition = Vector2.zero;

            _playableGlowImage = _playableGlowGo.GetComponent<Image>();
            _playableGlowImage.sprite = BuildPlayableGlowSprite(cardW, cardH, extend, targetColor);
            _playableGlowImage.raycastTarget = false;
            _playableGlowImage.color = new Color(1f, 1f, 1f, 0.4f);

            _playableGlowCoroutine = StartCoroutine(AnimatePlayableGlow());
        }
        else
        {
            if (_playableGlowCoroutine != null) { StopCoroutine(_playableGlowCoroutine); _playableGlowCoroutine = null; }
            if (_playableGlowGo != null) { Destroy(_playableGlowGo); _playableGlowGo = null; _playableGlowImage = null; }
        }
    }

    private Sprite BuildPlayableGlowSprite(float cardW, float cardH, float extend, Color glowColor)
    {
        float glowW = cardW + extend * 2f;
        float glowH = cardH + extend * 2f;
        float ratioW = cardW / glowW * 0.5f;
        float ratioH = cardH / glowH * 0.5f;

        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float inFadeTex = 18f;
        float outGlowTex = 25f;

        Color[] pixels = new Color[size * size];
        float hs = (size - 1) * 0.5f;
        float hW = size * ratioW;
        float hH = size * ratioH;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                float fx = px - hs;
                float fy = py - hs;
                float ax = Mathf.Abs(fx);
                float ay = Mathf.Abs(fy);
                float dx = ax - hW;
                float dy = ay - hH;
                float edgeDist = Mathf.Max(dx, dy);

                if (edgeDist < -inFadeTex || edgeDist > outGlowTex) { pixels[py * size + px] = Color.clear; continue; }

                float a;
                if (edgeDist <= 0f)
                {
                    float distIn = -edgeDist;
                    float t = Mathf.Clamp01(distIn / inFadeTex);
                    a = Mathf.Pow(1f - t, 2.2f);
                }
                else
                {
                    float t = Mathf.Clamp01(edgeDist / outGlowTex);
                    a = Mathf.Pow(1f - t, 3f) * 0.9f;
                }

                Color col = glowColor;
                col.a = a;
                pixels[py * size + px] = col;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private System.Collections.IEnumerator AnimatePlayableGlow()
    {
        float t = 0f;
        float period = 1.8f;

        while (_playableGlowGo != null)
        {
            t += Time.deltaTime;
            float phase = t / period;
            float sinVal = Mathf.Sin(phase * Mathf.PI * 2f);
            float normalizedVal = (sinVal + 1f) * 0.5f;
            float alpha = Mathf.Lerp(0.4f, 0.8f, normalizedVal);

            if (_playableGlowImage != null)
            {
                Color c = _playableGlowImage.color;
                c.a = alpha;
                _playableGlowImage.color = c;
            }

            yield return null;
        }
    }

    private Sprite BuildBorderGlowSprite(float cardW, float cardH, float extend)
    {
        float glowW = cardW + extend * 2f;
        float glowH = cardH + extend * 2f;
        float ratioW = cardW / glowW * 0.5f;
        float ratioH = cardH / glowH * 0.5f;

        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color glowColor = new Color(1f, 0.35f, 0.02f);
        float inFadeTex = 18f;
        float outGlowTex = 25f;
        float borderPeakTex = 1.5f;

        Color[] pixels = new Color[size * size];
        float hs = (size - 1) * 0.5f;
        float hW = size * ratioW;
        float hH = size * ratioH;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                float fx = px - hs;
                float fy = py - hs;
                float ax = Mathf.Abs(fx);
                float ay = Mathf.Abs(fy);
                float dx = ax - hW;
                float dy = ay - hH;
                float edgeDist = Mathf.Max(dx, dy);

                if (edgeDist < -inFadeTex || edgeDist > outGlowTex) { pixels[py * size + px] = Color.clear; continue; }

                float a;
                if (edgeDist <= 0f)
                {
                    float distIn = -edgeDist;
                    float t = Mathf.Clamp01(distIn / inFadeTex);
                    a = Mathf.Pow(1f - t, 2.2f);
                    float peak = Mathf.Clamp01(distIn / borderPeakTex);
                    a = Mathf.Max(a, peak * 0.55f);
                }
                else
                {
                    float t = Mathf.Clamp01(edgeDist / outGlowTex);
                    a = Mathf.Pow(1f - t, 3f) * 0.9f;
                }

                Color col = glowColor;
                col.a = a;
                pixels[py * size + px] = col;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private static Sprite GetOrCreateGlowParticleSprite()
    {
        if (_cachedGlowParticleSprite != null) return _cachedGlowParticleSprite;

        int s = 32;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[s * s];
        float center = (s - 1) * 0.5f;
        float maxR = s * 0.5f;

        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float r = Mathf.Sqrt(dx * dx + dy * dy) / maxR;
                if (r >= 1f) { pixels[y * s + x] = Color.clear; continue; }
                float a = 1f - r;
                a = a * a * a;
                Color col = new Color(1f, 0.75f, 0.3f, a);
                pixels[y * s + x] = col;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        _cachedGlowParticleTexture = tex;
        _cachedGlowParticleSprite = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
        return _cachedGlowParticleSprite;
    }

    private void CreateBorderGlow()
    {
        if (_borderGlowGo != null) return;

        Canvas.ForceUpdateCanvases();

        float cardW = _rectTransform.sizeDelta.x;
        float cardH = _rectTransform.sizeDelta.y;
        if (cardW < 1f) cardW = 180f;
        if (cardH < 1f) cardH = 234f;

        _borderGlowGo = new GameObject("BorderGlow", typeof(RectTransform), typeof(Image));
        _borderGlowGo.transform.SetParent(transform, false);
        _borderGlowGo.transform.SetAsFirstSibling();
        _borderGlowRect = _borderGlowGo.GetComponent<RectTransform>();
        _borderGlowRect.anchorMin = new Vector2(0.5f, 0.5f);
        _borderGlowRect.anchorMax = new Vector2(0.5f, 0.5f);
        _borderGlowRect.pivot = new Vector2(0.5f, 0.5f);

        float extend = _borderGlowExtend;
        _borderGlowRect.sizeDelta = new Vector2(cardW + extend * 2f, cardH + extend * 2f);
        _borderGlowRect.anchoredPosition = Vector2.zero;
        _borderGlowImage = _borderGlowGo.GetComponent<Image>();
        _borderGlowImage.sprite = BuildBorderGlowSprite(cardW, cardH, extend);
        _borderGlowImage.raycastTarget = false;
        _borderGlowImage.color = new Color(1f, 1f, 1f, _borderAlphaMin);

        CreateGlowParticles(cardW, cardH);

        _borderGlowCoroutine = StartCoroutine(AnimateBorderGlow());
    }

    private void CreateGlowParticles(float cardW, float cardH)
    {
        if (_borderParticleCount <= 0) return;
        _glowParticles = new GlowParticle[_borderParticleCount];
        float hw = cardW * 0.5f;
        float hh = cardH * 0.5f;

        for (int i = 0; i < _borderParticleCount; i++)
        {
            var go = new GameObject("GlowParticle", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(11f, 11f);
            var img = go.GetComponent<Image>();
            img.sprite = GetOrCreateGlowParticleSprite();
            img.raycastTarget = false;
            img.color = new Color(1f, 1f, 1f, 0f);

            float angle = Random.Range(0f, Mathf.PI * 2f);
            rt.anchoredPosition = new Vector2(Mathf.Cos(angle) * hw, Mathf.Sin(angle) * hh);

            _glowParticles[i] = new GlowParticle
            {
                go = go, rt = rt, img = img,
                phase = Random.Range(0f, Mathf.PI * 2f),
                speed = Random.Range(0.6f, 1.4f),
                orbitRadius = Random.Range(14f, 43f),
                baseAngle = angle
            };
        }
    }

    private void DestroyBorderGlow()
    {
        if (_borderGlowCoroutine != null) { StopCoroutine(_borderGlowCoroutine); _borderGlowCoroutine = null; }
        if (_borderGlowGo != null) { Destroy(_borderGlowGo); _borderGlowGo = null; _borderGlowRect = null; _borderGlowImage = null; }
        if (_glowParticles != null)
        {
            for (int i = 0; i < _glowParticles.Length; i++)
                if (_glowParticles[i].go != null) Destroy(_glowParticles[i].go);
            _glowParticles = null;
        }
    }

    private System.Collections.IEnumerator AnimateBorderGlow()
    {
        float t = 0f;
        float cardW = _rectTransform.sizeDelta.x;
        float cardH = _rectTransform.sizeDelta.y;
        if (cardW < 1f) cardW = 180f;
        if (cardH < 1f) cardH = 234f;
        float hw = cardW * 0.5f;
        float hh = cardH * 0.5f;

        while (_borderGlowGo != null)
        {
            t += Time.deltaTime;
            float phase = t / _borderBreathPeriod;
            float sinVal = Mathf.Sin(phase * Mathf.PI * 2f);
            float normalizedVal = (sinVal + 1f) * 0.5f;

            float alpha = Mathf.Lerp(_borderAlphaMin, _borderAlphaMax, normalizedVal);

            if (_borderGlowImage != null)
            {
                Color c = _borderGlowImage.color;
                c.a = alpha;
                _borderGlowImage.color = c;
            }

            if (_glowParticles != null)
            {
                for (int i = 0; i < _glowParticles.Length; i++)
                {
                    var p = _glowParticles[i];
                    if (p.go == null) continue;

                    float pPhase = p.phase + t * p.speed;
                    float angle = p.baseAngle + Mathf.Sin(pPhase * 0.7f) * 0.6f;
                    float r = hw + p.orbitRadius + Mathf.Sin(pPhase * 1.3f) * 11f;
                    float x = Mathf.Cos(angle) * r;
                    float y = Mathf.Sin(angle) * r * (hh / hw);

                    float vertPhase = pPhase * 1.7f;
                    float vertOffset = Mathf.Sin(vertPhase) * 14f;
                    y += vertOffset;

                    p.rt.anchoredPosition = new Vector2(x, y);

                    float pAlpha = 0.25f + normalizedVal * 0.45f + Mathf.Sin(pPhase) * 0.15f;
                    Color pc = p.img.color;
                    pc.a = Mathf.Clamp01(pAlpha);
                    p.img.color = pc;

                    float sz = 1f + Mathf.Sin(pPhase * 2f) * 0.5f;
                    p.rt.sizeDelta = new Vector2(11f * sz, 11f * sz);
                }
            }

            yield return null;
        }
    }

    private void OnDestroy()
    {
        if (_borderGlowCoroutine != null) { StopCoroutine(_borderGlowCoroutine); _borderGlowCoroutine = null; }
        if (_playableGlowCoroutine != null) { StopCoroutine(_playableGlowCoroutine); _playableGlowCoroutine = null; }
        SetPlayableGlow(false);
        DestroyBorderGlow();
        if (_shadowGo != null)
            Destroy(_shadowGo);
        _shadowGo = null;
        _shadowRect = null;
        _shadowImage = null;
        Paused = true;
    }
}
