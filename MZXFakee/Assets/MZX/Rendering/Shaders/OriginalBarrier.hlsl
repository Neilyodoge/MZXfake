#ifndef MZX_ORIGINAL_BARRIER_INCLUDED
#define MZX_ORIGINAL_BARRIER_INCLUDED
// Dew/Dew Barrier, original -5873235209349155941. The barrier uses mesh UV
// for its envelope, noise and waves; it is not a depth-opacity water surface.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
TEXTURE2D(_NoiseMap); SAMPLER(sampler_NoiseMap);
TEXTURE2D(_ColorGradient); SAMPLER(sampler_ColorGradient);
CBUFFER_START(UnityPerMaterial)
float4 _ColorShallow, _ColorDeep, _CrestColor, _FoamColor;
float _ColorMode, _FadeDistance, _WaterDepth, _LightContribution, _WaterClearness, _ShadowStrength, _CrestSize, _CrestSharpness;
float _WaveMode, _WaveSpeed, _WaveAmplitude, _WaveFrequency, _WaveDirection, _WaveNoise;
float _FoamMode, _FoamDepth, _FoamNoiseAmount, _FoamAmount, _FoamScale, _FoamStretchX, _FoamStretchY, _FoamSharpness, _FoamSpeed, _FoamDirection;
float _RefractionFrequency, _RefractionAmplitude, _RefractionSpeed, _RefractionScale, _Opaque;
CBUFFER_END

float BarrierOriginalMod289(float x)
{
    // Preserve the original DXBC's signed reciprocal/frac/re-multiply order.
    precise float signValue = x >= 0.0 ? 1.0 : -1.0;
    precise float reciprocal = signValue * (1.0 / 289.0);
    precise float quotient = x * reciprocal;
    precise float fraction = frac(quotient);
    return fraction * (signValue * 289.0);
}
float BarrierOriginalMod289Add(float x, float addend)
{
    precise float signValue = x >= 0.0 ? 1.0 : -1.0;
    precise float reciprocal = signValue * (1.0 / 289.0);
    precise float quotient = x * reciprocal;
    precise float fraction = frac(quotient);
    // The original hash joins Y with this final modulo multiplication in one
    // mad instruction. Rounding the multiplication before adding Y changes
    // the subsequent high-coordinate lattice hash.
    return mad(fraction, signValue * 289.0, addend);
}
float2 BarrierGradientDirection(float2 coordinate)
{
    // The hash is sensitive to reassociation at the large UVs used by foam.
    // Keep each original multiply / mad / modulo step in its original order.
    precise float2 p = float2(BarrierOriginalMod289(coordinate.x), BarrierOriginalMod289(coordinate.y));
    precise float firstFactor = mad(p.x, 34.0, 1.0);
    precise float firstHash = p.x * firstFactor;
    precise float joinedHash = BarrierOriginalMod289Add(firstHash, p.y);
    precise float secondFactor = mad(joinedHash, 34.0, 1.0);
    precise float secondHash = joinedHash * secondFactor;
    precise float remainder = BarrierOriginalMod289(secondHash);
    precise float fraction = frac(remainder * (1.0 / 41.0));
    precise float x = mad(fraction, 2.0, -1.0);
    precise float shift = mad(fraction, 2.0, -0.5);
    precise float2 direction = float2(x - floor(shift), abs(x) - 0.5);
    return direction * rsqrt(dot(direction, direction));
}
float BarrierGradientNoise(float2 p)
{
    float2 ip = floor(p), fp = frac(p);
    float d00 = dot(BarrierGradientDirection(ip), fp);
    float d01 = dot(BarrierGradientDirection(ip + float2(0, 1)), fp - float2(0, 1));
    float d10 = dot(BarrierGradientDirection(ip + float2(1, 0)), fp - float2(1, 0));
    float d11 = dot(BarrierGradientDirection(ip + 1), fp - 1);
    precise float2 cubic = fp * fp * fp;
    precise float2 blend = cubic * mad(fp, mad(fp, 6.0, -15.0), 10.0);
    precise float left = mad(blend.y, d01 - d00, d00);
    precise float right = mad(blend.y, d11 - d10, d10);
    return mad(blend.x, right - left, left) + 0.5;
}
float BarrierEnvelope(float2 uv)
{
    float side = saturate(abs(0.5 - uv.x) * 4.0 - 1.0);
    side = 1.0 - side * side * (3.0 - 2.0 * side);
    float vertical = uv.y <= 0.1 ? uv.y * 10.0 : (1.0 - uv.y) * (10.0 / 9.0);
    return saturate(side * abs(vertical));
}
float BarrierWave(float2 uv, float3 positionWS)
{
    if (_WaveMode < 0.5) return 0;
    float noise = (BarrierGradientNoise(uv * _WaveFrequency) * 2.0 - 1.0) * _WaveNoise;
    float angle = _WaveDirection * PI + noise;
    float phase = (positionWS.x * sin(angle) + positionWS.z * cos(angle)) * _WaveFrequency;
    float offset = _Time.z * _WaveSpeed + noise;
    return sin(phase + offset);
}
float BarrierSmooth(float low, float high, float value)
{
    float x = saturate((value - low) / (high - low));
    return x * x * (3.0 - 2.0 * x);
}
float BarrierFoam(float2 uv, float depth)
{
    if (_FoamMode < 0.5) return 0;
    float angle = atan2(uv.y, uv.x) + _FoamDirection * PI;
    float s = sin(angle), c = cos(angle);
    float2 p = float2(uv.x * c - uv.y * s, uv.y * c + uv.x * s);
    p = (p * 100.0 + _Time.z * _FoamSpeed) * float2(_FoamStretchX, _FoamStretchY) * _FoamScale;
    float noise = _FoamMode > 1.5 ? SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, p).r : BarrierGradientNoise(p);
    float softness = 1.0 - _FoamSharpness;
    float low = 0.5 - softness * 0.5, high = 0.5 + softness * 0.5;
    float shoreEnd = 0.1 + softness * 0.3;
    float shore = saturate(depth / _FoamDepth);
    float result = saturate(BarrierSmooth(shoreEnd, 0.1, shore)
        + BarrierSmooth(low, high, noise) * BarrierSmooth(1.0, shoreEnd, shore) * _FoamNoiseAmount);
    float body = BarrierSmooth(0, softness, _FoamAmount - noise);
    return min(1.0, result + BarrierSmooth(low, high, body)) * _FoamColor.a;
}

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct Varyings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float2 uv : TEXCOORD1;
    float wave : TEXCOORD2;
    float fog : TEXCOORD3;
    float4 screen : TEXCOORD4;
    UNITY_VERTEX_OUTPUT_STEREO
};
Varyings vert(Attributes input)
{
    Varyings output = (Varyings)0;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
    output.uv = input.uv;
    output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
    output.wave = BarrierWave(input.uv, output.positionWS);
    // Original VS multiplies the normal by object-to-world, then normalizes it.
    float3 normalWS = normalize(mul((float3x3)unity_ObjectToWorld, input.normalOS));
    output.positionWS += normalWS * output.wave * _WaveAmplitude;
    output.positionCS = TransformWorldToHClip(output.positionWS);
    output.screen = ComputeScreenPos(output.positionCS);
    output.fog = ComputeFogFactor(output.positionCS.z);
    return output;
}
float BarrierEyeDepth(float raw)
{
    return lerp(LinearEyeDepth(raw, _ZBufferParams),
        LinearDepthToEyeDepth(raw), unity_OrthoParams.w);
}
half4 frag(Varyings input) : SV_Target
{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    float2 screenUV = input.screen.xy / input.screen.w;
    float surfaceEye = -TransformWorldToView(input.positionWS).z;
    float depth = saturate((BarrierEyeDepth(SampleSceneDepth(screenUV)) - surfaceEye - _FadeDistance) / _WaterDepth);
    float refraction = (BarrierGradientNoise((input.uv * _RefractionFrequency + _Time.z * _RefractionSpeed) * _RefractionScale) * 2.0 - 1.0) * _RefractionAmplitude;
    float2 refractedUV = screenUV + refraction * depth;
    float refractedDepth = saturate((BarrierEyeDepth(SampleSceneDepth(refractedUV)) - surfaceEye - _FadeDistance) / _WaterDepth);
    if (refractedDepth <= 0) { refractedUV = screenUV; refractedDepth = depth; }
    float4 tint = lerp(_ColorShallow, _ColorDeep, refractedDepth);
    if (_ColorMode > 0.5) tint = SAMPLE_TEXTURE2D(_ColorGradient, sampler_ColorGradient, float2(refractedDepth, 0.5));
    float3 color = lerp(tint.rgb, SampleSceneColor(refractedUV), tint.a * _WaterClearness);
    float crest = BarrierSmooth(1.0 - _CrestSize, saturate(2.0 - _CrestSize - _CrestSharpness), input.wave) * _CrestColor.a;
    color = lerp(color, _CrestColor.rgb, crest);
    color = lerp(color, _FoamColor.rgb, BarrierFoam(input.uv, refractedDepth));
    Light light = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
    color = lerp(color, color * _ColorShallow.rgb, (1.0 - light.shadowAttenuation) * _ShadowStrength);
    color *= lerp(float3(1, 1, 1), light.color, _LightContribution);
    return half4(MixFog(color, input.fog), BarrierEnvelope(input.uv));
}
#endif
