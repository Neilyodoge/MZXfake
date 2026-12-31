#ifndef MZX_ORIGINAL_PROJECTED_DECAL_INCLUDED
#define MZX_ORIGINAL_PROJECTED_DECAL_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
TEXTURE2D(_NormalTex); SAMPLER(sampler_NormalTex);
TEXTURE2D(_MaskTex); SAMPLER(sampler_MaskTex);
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST, _NormalTex_ST, _MaskTex_ST;
float4 _TintColor, _TintColor2;
float _ColorFactor, _MaskCutOut;
float _TextureAnimateSpeed, _NormalAnimateSpeed, _NormalDistortionFactor;
CBUFFER_END

struct MZXDecalAttributes
{
    float4 positionOS : POSITION;
    float4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct MZXDecalVaryings
{
    float4 positionCS : SV_POSITION;
    float alpha : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

MZXDecalVaryings MZXDecalVertex(MZXDecalAttributes input)
{
    MZXDecalVaryings output = (MZXDecalVaryings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
    output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
    output.alpha = input.color.a;
    return output;
}

float2 MZXDecalNormal(float2 uv)
{
    float4 packed = SAMPLE_TEXTURE2D(_NormalTex, sampler_NormalTex, uv);
    // Exact RG-or-AG decoding used by the original compiled shader.
    return float2(packed.r * packed.a, packed.g) * 2.0 - 1.0;
}

float4 MZXDecalSample(float2 projectedUV, float vertexAlpha)
{
    float2 mainUV = projectedUV * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(IS_NORMAL_DISTORTION)
    float2 normalUV = projectedUV * _NormalTex_ST.xy + _NormalTex_ST.zw;
    float2 normalTime = _Time.xy * _NormalAnimateSpeed;
    float2 distortion = MZXDecalNormal(normalUV + normalTime * 0.05);
    distortion += MZXDecalNormal(normalUV - normalTime * 0.05 + float2(0.5, 0.15));
    distortion += MZXDecalNormal(normalUV * 0.5 - normalTime * 0.1 + float2(0.15, 0.5));
    distortion += MZXDecalNormal(normalUV * 0.5 - normalTime * 0.1 + float2(-0.5, -0.15));
    mainUV += distortion * _NormalDistortionFactor;
#endif

    float4 main;
#if defined(IS_TEXTURE_ANIMATE)
    float2 time = _Time.xy * _TextureAnimateSpeed * 0.1;
    float4 a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, mainUV - time);
    float4 b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, mainUV - time + float2(0.25, -0.25));
    float4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, mainUV + time);
    float4 d = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, mainUV + time + float2(0.15, -0.15));
    main = (a * b + c * d) * (2.0 / 3.0);
#else
    main = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, mainUV);
#endif

    float mask;
#if defined(IS_MASK_FADE)
    float2 maskUV = projectedUV * _MaskTex_ST.xy + _MaskTex_ST.zw;
    float maskRed = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, maskUV).r;
    mask = pow(saturate(maskRed + _MaskCutOut - 1.0), 1.5);
#else
    mask = main.a * _MaskCutOut;
#endif
    float4 result = main * _TintColor * _ColorFactor;
    // Original alpha repeats tint alpha and ColorFactor; preserve this formula.
    result.a *= vertexAlpha * mask * _ColorFactor * _TintColor.a;
    return result;
}

float4 MZXDecalFragment(MZXDecalVaryings input) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);
    float rawDepth = SampleSceneDepth(screenUV);
#if !UNITY_REVERSED_Z
    rawDepth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, rawDepth);
#endif
    // URP equivalent of the original view-ray/depth/CameraToWorld reconstruction.
    float3 positionWS = ComputeWorldSpacePosition(screenUV, rawDepth, UNITY_MATRIX_I_VP);
    float3 positionOS = TransformWorldToObject(positionWS);
    // Draw the scene surface inside the original unit cube, not the cube itself.
    clip(0.5 - abs(positionOS));
    return MZXDecalSample(saturate(positionOS.xz + 0.5), input.alpha);
}

#endif
