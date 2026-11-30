
Shader "UI/BackgroundBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _BlurSize ("Blur Size", Range(0, 10)) = 3
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BlurSize;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 offset = _MainTex_TexelSize.xy * _BlurSize;

                fixed4 color = tex2D(_MainTex, i.uv) * 0.20;

                color += tex2D(_MainTex, i.uv + float2(offset.x, 0)) * 0.12;
                color += tex2D(_MainTex, i.uv - float2(offset.x, 0)) * 0.12;
                color += tex2D(_MainTex, i.uv + float2(0, offset.y)) * 0.12;
                color += tex2D(_MainTex, i.uv - float2(0, offset.y)) * 0.12;

                color += tex2D(_MainTex, i.uv + offset) * 0.08;
                color += tex2D(_MainTex, i.uv - offset) * 0.08;
                color += tex2D(_MainTex, i.uv + float2(offset.x, -offset.y)) * 0.08;
                color += tex2D(_MainTex, i.uv + float2(-offset.x, offset.y)) * 0.08;

                return color;
            }
            ENDCG
        }
    }
}
