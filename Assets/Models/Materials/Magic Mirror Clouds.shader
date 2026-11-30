Shader "Magic Mirror/Clouds"
{
    Properties
    {
        _MagicTexture ("Cloud Texture", 2D) = "white" {}
        _Opacity ("Opacity", Range(0, 1)) = 0.3
        _ScrollX ("Horizontal Speed", Float) = 5
        _ScrollY ("Vertical Speed", Float) = 2
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"

            sampler2D _MagicTexture;
            float4 _MagicTexture_ST;
            float _Opacity;
            float _ScrollX;
            float _ScrollY;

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
                o.uv = TRANSFORM_TEX(v.uv, _MagicTexture) + _Time.y * float2(_ScrollX, _ScrollY);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 color = tex2D(_MagicTexture, i.uv);
                color.a *= _Opacity;
                return color;
            }
            ENDCG
        }
    }
}
