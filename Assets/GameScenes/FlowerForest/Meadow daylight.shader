Shader "Storybook/Flower Forest/Meadow daylight"
{
    Properties
    {
        [MainTexture] _MainTex ("Painted color", 2D) = "white" {}
        _Canopy ("Canopy sunlight (R), meadow variation (G)", 2D) = "white" {}
        _Tint ("Paint tint", Color) = (1,1,1,1)
        _ShadeAmount ("Canopy influence", Range(0,1)) = 1
        _MeadowAmount ("Meadow color variation", Range(0,1)) = 1
        _Haze ("Distant air", Range(0,1)) = 1
        [HideInInspector] _SrcBlend ("Source blend", Float) = 1
        [HideInInspector] _DstBlend ("Destination blend", Float) = 0
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Cull", Float) = 0
    }

    SubShader
    {
        Pass
        {
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_CullMode]
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex, _Canopy;
            float4 _MainTex_ST;
            fixed4 _Tint;
            half _ShadeAmount, _MeadowAmount, _Haze;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 canopyUV : TEXCOORD1;
                half2 shadeAndHaze : TEXCOORD2;
                fixed4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(appdata_full v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                // Project back along the same sun direction used to bake the canopy.
                o.canopyUV = (world.xz + max(world.y, 0) * float2(.95, -.74) + float2(48, 54)) / 96;
                o.shadeAndHaze.x = saturate(1 - max(world.y, 0) * .075) * _ShadeAmount;
                o.shadeAndHaze.y = smoothstep(18, 83, length(world.xz - float2(0, -9))) * _Haze;
                o.color = v.color * _Tint;
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 paint = tex2D(_MainTex, i.uv) * i.color;
                half2 canopy = tex2D(_Canopy, i.canopyUV).rg;
                half sun = lerp(1, canopy.r, i.shadeAndHaze.x);
                half3 daylight = lerp(half3(.39,.55,.72), half3(1.16,1.07,.94), sun);
                half grass = (canopy.g - .5) * _MeadowAmount;
                daylight += grass * half3(.39,.12,-.20);
                paint.rgb = lerp(paint.rgb * daylight, half3(.39,.56,.58), i.shadeAndHaze.y * .57);
                return paint;
            }
            ENDCG
        }
    }
}
