Shader "MZX/Original Growth Mask"
{
    Properties
    {
        _MainTex("Original Mask",2D)="white"{}
        _Tint("Original Tint",Color)=(1,1,1,1)
        [Enum(UnityEngine.Rendering.BlendMode)]_SrcBlend("Source Blend",Float)=5
        [Enum(UnityEngine.Rendering.BlendMode)]_DstBlend("Destination Blend",Float)=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 _Tint;
            CBUFFER_END
            struct Attributes {float4 position:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            struct Varyings {float4 position:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            Varyings Vertex(Attributes input)
            {
                Varyings output;output.position=TransformObjectToHClip(input.position.xyz);
                output.uv=TRANSFORM_TEX(input.uv,_MainTex);output.color=input.color;return output;
            }
            half4 Fragment(Varyings input):SV_Target
            {
                half4 sample=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv);
                return half4(input.color.rgb*_Tint.rgb,saturate(sample.r*sample.a*input.color.a*_Tint.a));
            }
            ENDHLSL
        }
    }
}
