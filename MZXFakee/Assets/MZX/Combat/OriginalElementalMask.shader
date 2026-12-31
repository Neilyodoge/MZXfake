Shader "MZX/Original Elemental Mask"
{
    Properties
    {
        _MainTex("Original Mask",2D)="white"{}
        _Ramp("Original Color Ramp",2D)="white"{}
        _UseRamp("Use Original Ramp",Float)=0
        _Tint("Tint",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
            TEXTURE2D(_Ramp);SAMPLER(sampler_Ramp);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 _Tint;
            float _UseRamp;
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
                half mask=sample.r*sample.a;
                half3 ramp=SAMPLE_TEXTURE2D(_Ramp,sampler_Ramp,float2(mask,.5)).rgb;
                half3 color=lerp(half3(1,1,1),ramp,saturate(_UseRamp))*input.color.rgb*_Tint.rgb;
                return half4(color,saturate(mask*input.color.a*_Tint.a));
            }
            ENDHLSL
        }
    }
}
