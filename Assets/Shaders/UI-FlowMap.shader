Shader "UI/FlowMap"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _FlowMap ("Flow Map (R=U G=V)", 2D) = "gray" {}
        _FlowSpeed ("Flow Speed", Range(0.01, 2)) = 0.3
        _FlowStrength ("Flow Strength", Range(0, 0.2)) = 0.03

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
            "Queue"="Transparent"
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
            };

            sampler2D _MainTex;
            sampler2D _FlowMap;
            float _FlowSpeed;
            float _FlowStrength;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.texcoord = v.texcoord;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 flowSample = tex2D(_FlowMap, i.texcoord);
                float2 flowDir = (flowSample.rg - 0.5) * 2.0;

                float t = frac(_Time.y * _FlowSpeed);
                float t2 = frac(t + 0.5);

                float2 uvA = i.texcoord + flowDir * (t - 0.5) * _FlowStrength;
                float2 uvB = i.texcoord + flowDir * (t2 - 0.5) * _FlowStrength;

                fixed4 colA = tex2D(_MainTex, uvA);
                fixed4 colB = tex2D(_MainTex, uvB);

                float blend = abs(t - 0.5) * 2.0;
                fixed4 col = lerp(colA, colB, blend);

                return col * i.color;
            }
            ENDCG
        }
    }
}
