Shader "UI/InvertCircle"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Radius ("Radius", Range(0, 2)) = 0
        _Softness ("Softness", Range(0.001, 0.15)) = 0.03
        _EdgeWidth ("Edge Width", Range(0, 0.1)) = 0.015
        _Intensity ("Intensity", Range(0, 1)) = 1

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Overlay"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        GrabPass { "_GrabTexture" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 grabPos : TEXCOORD1;
            };

            float _Radius;
            float _Softness;
            float _EdgeWidth;
            float _Intensity;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.texcoord = v.texcoord;
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                return o;
            }

            sampler2D _GrabTexture;

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 grab = tex2Dproj(_GrabTexture, i.grabPos);

                float2 centerVec = i.texcoord - 0.5;
                float dist = length(centerVec);

                float innerEdge = _Radius - _Softness * 0.5f;
                float outerEdge = _Radius + _Softness * 0.5f + _EdgeWidth * 1.5f;

                float inCircle = smoothstep(innerEdge, _Radius + _Softness * 0.1f, dist);
                float edgeGlow = smoothstep(_Radius - _EdgeWidth, _Radius + _EdgeWidth, dist);

                fixed4 inverted = fixed4(lerp(grab.rgb, 1 - grab.rgb, _Intensity), 1);
                fixed3 insideRegion = lerp(inverted.rgb, grab.rgb, inCircle);

                fixed3 edgeBright = fixed3(1, 1, 1);
                fixed3 withEdge = lerp(insideRegion, edgeBright, edgeGlow * (1 - edgeGlow) * 4);

                float edgeFade = smoothstep(0, outerEdge, dist);
                fixed3 outerRegion = lerp(withEdge, grab.rgb, edgeFade);

                float alpha = smoothstep(_Radius + _Softness, _Radius - _Softness, dist);
                alpha += (1 - edgeGlow) * edgeGlow * 2;
                alpha = saturate(alpha * 0.85f);

                return fixed4(outerRegion, alpha) * i.color;
            }
            ENDCG
        }
    }
}
