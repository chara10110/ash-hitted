using UnityEngine;
using UnityEngine.UI;

public class FlowMapBackground : MonoBehaviour
{
    [SerializeField] private Texture2D _flowMap;
    [SerializeField] private float _flowSpeed = 0.8f;
    [SerializeField] private float _flowStrength = 0.10f;
    [SerializeField] private bool _useTestPattern = true;

    private RawImage _rawImage;
    private Material _material;
    private Shader _shader;

    public bool MaterialReady { get; private set; }

    private static Texture2D s_testFlowMap;

    public Shader FlowMapShader
    {
        get => _shader;
        set => _shader = value;
    }

    public Texture2D FlowMap
    {
        get => _flowMap;
        set
        {
            _flowMap = value;
            ApplyFlowMap();
        }
    }

    public float FlowSpeed
    {
        get => _flowSpeed;
        set
        {
            _flowSpeed = value;
            if (_material != null) _material.SetFloat("_FlowSpeed", value);
        }
    }

    public float FlowStrength
    {
        get => _flowStrength;
        set
        {
            _flowStrength = value;
            if (_material != null) _material.SetFloat("_FlowStrength", value);
        }
    }

    public bool UseTestPattern
    {
        get => _useTestPattern;
        set
        {
            _useTestPattern = value;
            ApplyFlowMap();
        }
    }

    public void SetBackgroundTexture(Texture2D texture)
    {
        if (_rawImage != null)
            _rawImage.texture = texture;
        if (_material != null)
            _material.SetTexture("_MainTex", texture);
    }

    private void Awake()
    {
        if (_shader == null)
            _shader = Shader.Find("UI/FlowMap");

        if (_shader == null)
        {
            Debug.LogError("[FlowMapBackground] 找不到 Shader UI/FlowMap!");
            return;
        }

        _rawImage = GetComponent<RawImage>();
        if (_rawImage == null)
            _rawImage = gameObject.AddComponent<RawImage>();
        _rawImage.raycastTarget = false;

        _material = new Material(_shader);
        _rawImage.material = _material;

        if (_rawImage.texture != null)
            _material.SetTexture("_MainTex", _rawImage.texture);

        ApplyFlowMap();
        _material.SetFloat("_FlowSpeed", _flowSpeed);
        _material.SetFloat("_FlowStrength", _flowStrength);

        MaterialReady = true;
        Debug.Log("[FlowMapBackground] Awake 完成, useTestPattern=" + _useTestPattern
            + " texture=" + (_rawImage.texture != null ? _rawImage.texture.name : "null"));
    }

    private void ApplyFlowMap()
    {
        if (_material == null) return;

        Texture2D fm;
        if (_flowMap != null)
        {
            fm = _flowMap;
        }
        else if (_useTestPattern)
        {
            fm = GetTestFlowMap();
        }
        else
        {
            fm = GetNeutralFlowMap();
        }

        _material.SetTexture("_FlowMap", fm);
        Debug.Log("[FlowMapBackground] 流场图已应用: " + fm.name
            + " (useTestPattern=" + _useTestPattern + ", flowMap=" + (_flowMap != null ? _flowMap.name : "null") + ")");
    }

    private static Texture2D GetNeutralFlowMap()
    {
        var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color neutral = new Color(0.5f, 0.5f, 0f, 1f);
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                tex.SetPixel(x, y, neutral);
        tex.Apply();
        return tex;
    }

    private static Texture2D GetTestFlowMap()
    {
        if (s_testFlowMap != null) return s_testFlowMap;

        int size = 256;
        s_testFlowMap = new Texture2D(size, size, TextureFormat.RGBA32, false);
        s_testFlowMap.filterMode = FilterMode.Bilinear;
        s_testFlowMap.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            float v = (float)y / (size - 1);
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / (size - 1);

                float r, g;

                if (v > 0.75f)
                {
                    r = 0.2f;
                    g = 0.5f;
                }
                else if (v > 0.50f)
                {
                    r = 0.8f;
                    g = 0.5f;
                }
                else if (v > 0.25f)
                {
                    r = 0.5f;
                    g = 0.3f;
                }
                else
                {
                    r = 0.5f;
                    g = 0.8f;
                }

                float ripple = Mathf.Sin(u * 20f + v * 15f) * 0.1f;
                r = Mathf.Clamp01(r + ripple);
                g = Mathf.Clamp01(g + ripple);

                s_testFlowMap.SetPixel(x, y, new Color(r, g, 0f, 1f));
            }
        }

        s_testFlowMap.Apply();
        return s_testFlowMap;
    }

    private void OnValidate()
    {
        if (_material == null) return;
        ApplyFlowMap();
        _material.SetFloat("_FlowSpeed", _flowSpeed);
        _material.SetFloat("_FlowStrength", _flowStrength);
    }

    private void OnDestroy()
    {
        if (_material != null)
            Destroy(_material);
    }
}
