Shader "MZX Restored/SineVFX_TopDownEffects_SG_DissolveParticleDepth"{
Properties{




		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 0
		_FinalOpacityPower ("Final Opacity Power", Range(1, 8)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		[ToggleUI] _RIMMASKFLIP ("Rim Mask Flip", Float) = 0
		_RimMaskExp ("Rim Mask Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _OffsetNoise ("Offset Noise", 2D) = "white" {}
		_OffsetPower ("Offset Power", Float) = 0.5
		_OffsetScaleWithSizeFixSwitch ("Offset Scale With Size Fix Switch", Range(0, 1)) = 1
		[NoScaleOffset] _DissolveNoise ("Dissolve Noise", 2D) = "white" {}
		[ToggleUI] _DISSOLVENOISEFLIP ("Dissolve Noise Flip", Float) = 0
		_DissolveNoiseExp ("Dissolve Noise Exp", Float) = 6.47
		_DissolveNoiseExpReversed ("Dissolve Noise Exp Reversed", Float) = 2
		[ToggleUI] _DEPTHFADEMAXMODE ("Depth Fade Max Mode", Float) = 1
		[ToggleUI] _DEPTHFADEFLIP ("Depth Fade Flip", Float) = 1
		_DepthFadeDistance ("Depth Fade Distance", Float) = 1
		_DepthFadeExp ("Depth Fade Exp", Float) = 2
		_LossyScaleGlobal ("_LossyScaleGlobal", Float) = 1
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
		[Toggle] _RIMMASKENABLED ("Rim Mask Enabled", Float) = 0
	
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5
        _BumpMap("Normal Map", 2D) = "bump" {}
        [HDR] _EmissionColor("Color", Color) = (0,0,0)
        _EmissionMap("Emission", 2D) = "white" {}
        _SoftParticlesNearFadeDistance("Soft Particles Near Fade", Float) = 0.0
        _SoftParticlesFarFadeDistance("Soft Particles Far Fade", Float) = 1.0
        _CameraNearFadeDistance("Camera Near Fade", Float) = 1.0
        _CameraFarFadeDistance("Camera Far Fade", Float) = 2.0
        _DistortionBlend("Distortion Blend", Range(0.0, 1.0)) = 0.5
        _DistortionStrength("Distortion Strength", Float) = 1.0
        _Surface("__surface", Float) = 0.0
        _Blend("__mode", Float) = 0.0
        _Cull("__cull", Float) = 2.0
        [ToggleUI] _AlphaClip("__clip", Float) = 0.0
        [HideInInspector] _BlendOp("__blendop", Float) = 0.0
        [HideInInspector] _SrcBlend("__src", Float) = 1.0
        [HideInInspector] _DstBlend("__dst", Float) = 0.0
        [HideInInspector] _SrcBlendAlpha("__srcA", Float) = 1.0
        [HideInInspector] _DstBlendAlpha("__dstA", Float) = 0.0
        [HideInInspector] _ZWrite("__zw", Float) = 1.0
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0
        _ColorMode("_ColorMode", Float) = 0.0
        [HideInInspector] _BaseColorAddSubDiff("_ColorMode", Vector) = (0,0,0,0)
        [ToggleOff] _FlipbookBlending("__flipbookblending", Float) = 0.0
        [ToggleUI] _SoftParticlesEnabled("__softparticlesenabled", Float) = 0.0
        [ToggleUI] _CameraFadingEnabled("__camerafadingenabled", Float) = 0.0
        [ToggleUI] _DistortionEnabled("__distortionenabled", Float) = 0.0
        [HideInInspector] _SoftParticleFadeParams("__softparticlefadeparams", Vector) = (0,0,0,0)
        [HideInInspector] _CameraFadeParams("__camerafadeparams", Vector) = (0,0,0,0)
        [HideInInspector] _DistortionStrengthScaled("Distortion Strength Scaled", Float) = 0.1
        [HideInInspector] _FlipbookMode("flipbook", Float) = 0
        [HideInInspector] _Mode("mode", Float) = 0
        [HideInInspector] _Color("color", Color) = (1,1,1,1)

_MZXHasUV2("Custom stream packing",Float)=0
_MZXUseCustom1("Original custom dynamics enabled",Float)=0
_MZXDissolve("Dissolve threshold",Range(0,1))=0
_MZXSecondMaskBound("Second mask bound",Float)=0
_MZXMaskBound("Mask bound",Float)=0
_MZXNoiseBound("Noise bound",Float)=0
_MZXDistortionBound("Distortion bound",Float)=0
_MZXMainTex("Recovered primary texture",2D)="white"{}
_MZXMaskTex("Recovered opacity mask",2D)="white"{}
_MZXNoiseTex("Recovered noise texture",2D)="white"{}
_MZXFlowTex("Recovered flow texture",2D)="gray"{}
_MZXColor("Recovered HDR tint",Color)=(1,1,1,1)
_MZXEmission("Recovered emission",Float)=1
_MZXMaskChannel("Recovered mask channel",Vector)=(1,0,0,0)
_MZXUVSpeed("Recovered UV speeds",Vector)=(0,0,0,0)
_MZXDistortionPower("Recovered distortion power",Float)=0
_MZXSoftDistance("Recovered soft distance",Float)=0
_MZXZTest("Depth test",Float)=4
_MZXScreenDistortion("Screen distortion",Float)=0
_MZXRamp("Recovered color ramp",2D)="white"{}
_MZXRampEnabled("Color ramp enabled",Float)=0




}
// Reconstructed sampling and blending from original material fields. Original graph arithmetic is unavailable.
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
Pass {Name "ForwardLit" Tags {"LightMode"="UniversalForward"}
Blend [_SrcBlend] [_DstBlend]
ZWrite [_ZWrite]
Cull [_Cull]
ZTest [_MZXZTest]
HLSLPROGRAM
#pragma target 3.0
#pragma vertex Vertex
#pragma fragment Fragment
#pragma multi_compile_fog
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Ramp);SAMPLER(sampler_Ramp);
TEXTURE2D(_OffsetNoise);SAMPLER(sampler_OffsetNoise);
TEXTURE2D(_DissolveNoise);SAMPLER(sampler_DissolveNoise);
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);
TEXTURE2D(_EmissionMap);SAMPLER(sampler_EmissionMap);
TEXTURE2D(_MZXMainTex);SAMPLER(sampler_MZXMainTex);
TEXTURE2D(_MZXMaskTex);SAMPLER(sampler_MZXMaskTex);
TEXTURE2D(_MZXNoiseTex);SAMPLER(sampler_MZXNoiseTex);
TEXTURE2D(_MZXFlowTex);SAMPLER(sampler_MZXFlowTex);
TEXTURE2D(_MZXRamp);SAMPLER(sampler_MZXRamp);
CBUFFER_START(UnityPerMaterial)
float4 _FinalColor;
float _FinalPower;
float _FinalOpacityPower;
float _FinalOpacityExp;
float4 _Ramp_ST;
float4 _RampColorTint;
float _RAMPAFFECTEDBYVERTEXCOLOR;
float _RampAffectedByDynamics;
float _RampOffsetMultiply;
float _RampOffsetExp;
float _RIMMASKFLIP;
float _RimMaskExp;
float4 _OffsetNoise_ST;
float _OffsetPower;
float _OffsetScaleWithSizeFixSwitch;
float4 _DissolveNoise_ST;
float _DISSOLVENOISEFLIP;
float _DissolveNoiseExp;
float _DissolveNoiseExpReversed;
float _DEPTHFADEMAXMODE;
float _DEPTHFADEFLIP;
float _DepthFadeDistance;
float _DepthFadeExp;
float _LossyScaleGlobal;
float _QueueOffset;
float _QueueControl;
float _RAMPENABLED;
float _RIMMASKENABLED;
float4 _BaseMap_ST;
float4 _BaseColor;
float _Cutoff;
float4 _BumpMap_ST;
float4 _EmissionColor;
float4 _EmissionMap_ST;
float _SoftParticlesNearFadeDistance;
float _SoftParticlesFarFadeDistance;
float _CameraNearFadeDistance;
float _CameraFarFadeDistance;
float _DistortionBlend;
float _DistortionStrength;
float _Surface;
float _Blend;
float _Cull;
float _AlphaClip;
float _BlendOp;
float _SrcBlend;
float _DstBlend;
float _SrcBlendAlpha;
float _DstBlendAlpha;
float _ZWrite;
float _AlphaToMask;
float _ColorMode;
float4 _BaseColorAddSubDiff;
float _FlipbookBlending;
float _SoftParticlesEnabled;
float _CameraFadingEnabled;
float _DistortionEnabled;
float4 _SoftParticleFadeParams;
float4 _CameraFadeParams;
float _DistortionStrengthScaled;
float _FlipbookMode;
float _Mode;
float4 _Color;
float _MZXHasUV2;
float _MZXUseCustom1;
float _MZXDissolve;
float _MZXSecondMaskBound;
float _MZXMaskBound;
float _MZXNoiseBound;
float _MZXDistortionBound;
float4 _MZXMainTex_ST;
float4 _MZXMaskTex_ST;
float4 _MZXNoiseTex_ST;
float4 _MZXFlowTex_ST;
float4 _MZXColor;
float _MZXEmission;
float4 _MZXMaskChannel;
float4 _MZXUVSpeed;
float _MZXDistortionPower;
float _MZXSoftDistance;
float _MZXZTest;
float _MZXScreenDistortion;
float4 _MZXRamp_ST;
float _MZXRampEnabled;
CBUFFER_END

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 color:COLOR;float4 uv:TEXCOORD0;float4 uv1:TEXCOORD1;float4 uv2:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Varyings {float4 positionCS:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float4 screen:TEXCOORD1;float3 positionWS:TEXCOORD2;float4 custom:TEXCOORD3;float fog:TEXCOORD4;float3 normalWS:TEXCOORD5;UNITY_VERTEX_OUTPUT_STEREO};
Varyings Vertex(Attributes i){Varyings o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);float3 position=i.positionOS.xyz;
float offset=SAMPLE_TEXTURE2D_LOD(_OffsetNoise,sampler_OffsetNoise,i.uv.xy,0).r*2-1;
position+=i.normalOS*offset*_OffsetPower;
o.normalWS=TransformObjectToWorldNormal(i.normalOS);
o.positionWS=TransformObjectToWorld(position);o.positionCS=TransformWorldToHClip(o.positionWS);o.screen=ComputeScreenPos(o.positionCS);o.uv=i.uv.xy;o.color=i.color;o.fog=ComputeFogFactor(o.positionCS.z);o.custom=lerp(float4(i.uv.zw,i.uv1.xy),i.uv1,step(.5,_MZXHasUV2));return o;}
float FadeDepth(Varyings i,float distance){float2 uv=i.screen.xy/max(i.screen.w,.0001);float depth=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);float particle=-TransformWorldToView(i.positionWS).z;return saturate((depth-particle)/max(distance,.001));}


float4 MZXParticleDynamics(Varyings input,float4 defaults){
 return lerp(defaults,input.custom,saturate(_MZXUseCustom1));
}
float MZXParticleErosion(float noise,float threshold){
 return smoothstep(threshold-.025,threshold+.025,noise+.025)*(1-step(.99999,threshold));
}

half4 Fragment(Varyings i):SV_Target{
 float3 normal=normalize(i.normalWS);float3 view=GetWorldSpaceNormalizeViewDir(i.positionWS);
 float rim=pow(saturate(1-abs(dot(normal,view))),max(_RimMaskExp,.01));
 rim=lerp(rim,1-rim,saturate(_RIMMASKFLIP));rim=lerp(1,rim,step(.5,_RIMMASKENABLED));
 float fade=FadeDepth(i,max(_DepthFadeDistance,.001));fade=lerp(fade,1-fade,saturate(_DEPTHFADEFLIP));
 fade=pow(saturate(fade),max(_DepthFadeExp,.01));
 float mask=lerp(rim*fade,max(rim,fade),saturate(_DEPTHFADEMAXMODE));
 float noise=SAMPLE_TEXTURE2D(_DissolveNoise,sampler_DissolveNoise,i.uv).r;
 noise=lerp(noise,1-noise,saturate(_DISSOLVENOISEFLIP));
 noise=1-pow(max(1-pow(saturate(noise),max(_DissolveNoiseExp,.01)),0),max(_DissolveNoiseExpReversed,.01));
 float threshold=lerp(_MZXDissolve,max(_MZXDissolve,i.custom.y),saturate(_MZXUseCustom1));
 mask*=MZXParticleErosion(noise,threshold);
 half alpha=saturate(pow(saturate(mask),max(_FinalOpacityExp,.01))*_FinalOpacityPower*_FinalColor.a*i.color.a);
 float rampUV=pow(saturate(lerp(noise,mask,saturate(_RampAffectedByDynamics))),max(_RampOffsetExp,.01))*_RampOffsetMultiply;
 half3 ramp=SAMPLE_TEXTURE2D(_Ramp,sampler_Ramp,float2(saturate(rampUV),.5)).rgb*_RampColorTint.rgb;
 half3 color=_FinalColor.rgb*_FinalPower*lerp(1,max(i.custom.x,0),saturate(_MZXUseCustom1));
 color*=lerp(half3(1,1,1),ramp,step(.5,_RAMPENABLED));
 color*=lerp(i.color.rgb,half3(1,1,1),step(.5,_RAMPENABLED)*(1-step(.5,_RAMPAFFECTEDBYVERTEXCOLOR)));
 return half4(MixFog(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),i.fog),alpha);
}

ENDHLSL
}}
}