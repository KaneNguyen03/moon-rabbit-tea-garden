Shader "VuonTra/Ground"
{
    Properties
    {
        [MainTexture] _BaseMap ("Tile", 2D) = "white" {}
        [MainColor] _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Ground ("Ground", Color) = (1, 1, 1, 1)
        _TileStrength ("Tile Strength", Range(0, 1)) = 1
        _Wash ("Wash", Color) = (0, 0, 0, 0)
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination Blend", Float) = 0
        [Toggle] _ZWrite ("Depth Write", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Blend [_SrcBlend] [_DstBlend]
        ZWrite [_ZWrite]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _Ground;
                half _TileStrength;
                half4 _Wash;
            CBUFFER_END

            struct Attributes
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 tile = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 colour = lerp(_Ground.rgb, tile.rgb, _TileStrength) * _BaseColor.rgb;
                colour = lerp(colour, _Wash.rgb, _Wash.a);
                return half4(colour, tile.a * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
