Shader "UI/RadialFade"
{
    Properties
    {
        _Color ("Fade Color", Color) = (0,0,0,1)
        _Radius ("Fade", Range(0,1)) = 0.5
        _Softness ("Edge Softness", Range(0.001,0.5)) = 0.2
        _Aspect ("Aspect Ratio", Float) = 1.777 // 화면 가로/세로 비율
        _HeightScale ("Height Scale", Float) = 1.0 // 세로 늘리기
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Lighting Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            fixed4 _Color;
            float _Radius;
            float _Softness;
            float _Aspect;
            float _HeightScale;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                // -1~1 좌표
                o.uv = v.uv * 2 - 1;

                // 가로 비율 보정
                o.uv.x *= _Aspect;

                // 세로 스케일 조정
                o.uv.y *= _HeightScale;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float dist = length(i.uv);

                // 반경 기준으로 fade
                float fade = smoothstep(_Radius - _Softness, _Radius, dist);

                // 반전: 중앙 투명, 바깥쪽 검은색
                return fixed4(_Color.rgb, fade * _Color.a);
            }
            ENDCG
        }
    }
}
