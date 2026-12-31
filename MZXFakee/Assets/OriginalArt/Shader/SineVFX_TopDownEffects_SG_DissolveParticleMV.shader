Shader "MZX Restored/SineVFX_TopDownEffects_SG_DissolveParticleMV"{
Properties{




		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Range(0, 10)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _MVMainMask ("MV Main Mask", 2D) = "white" {}
		[NoScaleOffset] _MVMainMaskMotionVectors ("MV Main Mask Motion Vectors", 2D) = "white" {}
		_MVMainMaskRotation ("MV Main Mask Rotation", Range(0, 1)) = 0
		_MVMainMaskExp ("MV Main Mask Exp", Range(0.2, 4)) = 1
		_MVRows ("MV Rows", Float) = 8
		_MVColums ("MV Colums", Float) = 8
		_MVDistortionFrameOffset ("MV Distortion Frame Offset", Float) = 0.001
		_MVAnimationSpeed ("MV Animation Speed", Float) = 1
		_MVRandomFrame ("MV Random Frame", Range(0, 1)) = 0
		[ToggleUI] _MVPARTICLEFRAMECONTROLENABLED ("MV Particle Frame Control Enabled", Float) = 0
		[NoScaleOffset] _SecondaryMask ("Secondary Mask", 2D) = "white" {}
		_SecondaryMaskNegate ("Secondary Mask Negate", Range(0, 1)) = 1
		_SecondaryMaskVSMoveU ("Secondary Mask VS Move U", Range(0, 1)) = 0
		_SecondaryMaskVSMoveV ("Secondary Mask VS Move V", Range(0, 1)) = 0
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 0
		_Noise01Exp ("Noise 01 Exp", Range(0.2, 8)) = 1
		_Noise01ScrollSpeedU ("Noise 01 Scroll Speed U", Float) = 0
		_Noise01ScrollSpeedV ("Noise 01 Scroll Speed V", Float) = 0
		_Noise01RandomMin ("Noise 01 Random Min", Range(0.5, 1)) = 0.9
		_Noise01RandomMax ("Noise 01 Random Max", Range(1, 1.5)) = 1.1
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DissolveTextureScaleU ("Dissolve Texture Scale U", Float) = 1
		_DissolveTextureScaleV ("Dissolve Texture Scale V", Float) = 1
		[ToggleUI] _DISSOLVETEXTUREFLIP ("Dissolve Texture Flip", Float) = 0
		_DissolveTextureRandomMin ("Dissolve Texture Random Min", Range(0.5, 1)) = 0.9
		_DissolveTextureRandomMax ("Dissolve Texture Random Max", Range(1, 1.5)) = 1.1
		_DissolveExp ("Dissolve Exp", Float) = 6.47
		_DissolveExpReversed ("Dissolve Exp Reversed", Float) = 2
		_DissolveGlowAmount ("Dissolve Glow Amount", Range(0, 120)) = 0
		_DissolveGlowPower ("Dissolve Glow Power", Range(0.2, 8)) = 1
		_DissolveGlowOffset ("Dissolve Glow Offset", Range(-1, 1)) = 0.125
		_DissolveGlowAffectsRamp ("Dissolve Glow Affects Ramp", Range(0, 1)) = 1
		[NoScaleOffset] _DissolveMask ("Dissolve Mask", 2D) = "black" {}
		_DissolveMaskRemapMin ("Dissolve Mask Remap Min", Range(-2, -1)) = -1
		_DissolveMaskScale ("Dissolve Mask Scale", Float) = 1
		[NoScaleOffset] _Distortion ("Distortion", 2D) = "white" {}
		_DistortionScaleU ("Distortion Scale U", Float) = 1
		_DistortionScaleV ("Distortion Scale V", Float) = 1
		_DistortionPower ("Distortion Power", Range(-1, 1)) = -0.31
		_DistortionExp ("Distortion Exp", Range(0.2, 8)) = 1
		_DistortionU ("Distortion U", Range(0, 1)) = 1
		_DistortionV ("Distortion V", Range(0, 1)) = 1
		_DistortionScrollSpeedU ("Distortion Scroll Speed U", Float) = 0
		_DistortionScrollSpeedV ("Distortion Scroll Speed V", Float) = 0
		[NoScaleOffset] _DistortionMask ("Distortion Mask", 2D) = "white" {}
		_DistortionMaskNegate ("Distortion Mask Negate", Range(0, 1)) = 0
		_DistortionMaskVSMoveU ("Distortion Mask VS Move U", Range(0, 1)) = 0
		_DistortionMaskVSMoveV ("Distortion Mask VS Move V", Range(0, 1)) = 0
		[ToggleUI] _EMISSIONVERTEXSTREAMENABLED ("Emission Vertex Stream Enabled", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
	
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
#pragma vertex Vertex
#pragma fragment Fragment
#pragma multi_compile_fog
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Ramp);SAMPLER(sampler_Ramp);
TEXTURE2D(_MVMainMask);SAMPLER(sampler_MVMainMask);
TEXTURE2D(_MVMainMaskMotionVectors);SAMPLER(sampler_MVMainMaskMotionVectors);
TEXTURE2D(_SecondaryMask);SAMPLER(sampler_SecondaryMask);
TEXTURE2D(_Noise01);SAMPLER(sampler_Noise01);
TEXTURE2D(_DissolveTexture);SAMPLER(sampler_DissolveTexture);
TEXTURE2D(_DissolveMask);SAMPLER(sampler_DissolveMask);
TEXTURE2D(_Distortion);SAMPLER(sampler_Distortion);
TEXTURE2D(_DistortionMask);SAMPLER(sampler_DistortionMask);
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
float4 _MVMainMask_ST;
float4 _MVMainMaskMotionVectors_ST;
float _MVMainMaskRotation;
float _MVMainMaskExp;
float _MVRows;
float _MVColums;
float _MVDistortionFrameOffset;
float _MVAnimationSpeed;
float _MVRandomFrame;
float _MVPARTICLEFRAMECONTROLENABLED;
float4 _SecondaryMask_ST;
float _SecondaryMaskNegate;
float _SecondaryMaskVSMoveU;
float _SecondaryMaskVSMoveV;
float4 _Noise01_ST;
float _Noise01ScaleU;
float _Noise01ScaleV;
float _Noise01Negate;
float _Noise01Exp;
float _Noise01ScrollSpeedU;
float _Noise01ScrollSpeedV;
float _Noise01RandomMin;
float _Noise01RandomMax;
float4 _DissolveTexture_ST;
float _DissolveTextureScaleU;
float _DissolveTextureScaleV;
float _DISSOLVETEXTUREFLIP;
float _DissolveTextureRandomMin;
float _DissolveTextureRandomMax;
float _DissolveExp;
float _DissolveExpReversed;
float _DissolveGlowAmount;
float _DissolveGlowPower;
float _DissolveGlowOffset;
float _DissolveGlowAffectsRamp;
float4 _DissolveMask_ST;
float _DissolveMaskRemapMin;
float _DissolveMaskScale;
float4 _Distortion_ST;
float _DistortionScaleU;
float _DistortionScaleV;
float _DistortionPower;
float _DistortionExp;
float _DistortionU;
float _DistortionV;
float _DistortionScrollSpeedU;
float _DistortionScrollSpeedV;
float4 _DistortionMask_ST;
float _DistortionMaskNegate;
float _DistortionMaskVSMoveU;
float _DistortionMaskVSMoveV;
float _EMISSIONVERTEXSTREAMENABLED;
float _QueueOffset;
float _QueueControl;
float _RAMPENABLED;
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
struct Attributes {float4 positionOS:POSITION;float4 color:COLOR;float4 uv:TEXCOORD0;float4 uv1:TEXCOORD1;float4 uv2:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Varyings {float4 positionCS:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float4 screen:TEXCOORD1;float3 positionWS:TEXCOORD2;float4 custom:TEXCOORD3;float fog:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
Varyings Vertex(Attributes i){Varyings o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);o.screen=ComputeScreenPos(o.positionCS);o.uv=i.uv.xy;o.color=i.color;o.fog=ComputeFogFactor(o.positionCS.z);o.custom=lerp(float4(i.uv.zw,i.uv1.xy),i.uv1,step(.5,_MZXHasUV2));return o;}
float FadeDepth(Varyings i,float distance){float2 uv=i.screen.xy/max(i.screen.w,.0001);float depth=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);float particle=-TransformWorldToView(i.positionWS).z;return saturate((depth-particle)/max(distance,.001));}

half4 Fragment(Varyings i):SV_Target{
 float2 uv=i.uv*_MZXMainTex_ST.xy+_MZXMainTex_ST.zw+_Time.y*_MZXUVSpeed.xy;
 float2 flow=SAMPLE_TEXTURE2D(_MZXFlowTex,sampler_MZXFlowTex,i.uv+_Time.y*_MZXUVSpeed.zw).rg*2-1;
 uv+=flow*_MZXDistortionPower*_MZXDistortionBound;
 half4 main=SAMPLE_TEXTURE2D(_MZXMainTex,sampler_MZXMainTex,uv);
 float mask=dot(SAMPLE_TEXTURE2D(_MZXMaskTex,sampler_MZXMaskTex,i.uv),_MZXMaskChannel);
 float noise=SAMPLE_TEXTURE2D(_MZXNoiseTex,sampler_MZXNoiseTex,uv+_Time.y*_MZXUVSpeed.zw).r;
 float mainMask=saturate(dot(main,_MZXMaskChannel));
 half alpha=saturate(main.a*mainMask*i.color.a*_MZXColor.a*lerp(1,mask,_MZXMaskBound)*lerp(1,noise,_MZXNoiseBound));
 alpha*=smoothstep(_MZXDissolve-.025,_MZXDissolve+.025,noise+.025);
 if(_MZXSoftDistance>0)alpha*=FadeDepth(i,_MZXSoftDistance);
 half3 ramp=SAMPLE_TEXTURE2D(_MZXRamp,sampler_MZXRamp,float2(mainMask,.5)).rgb;
 half3 color=i.color.rgb*_MZXColor.rgb*_MZXEmission*lerp(half3(1,1,1),ramp,_MZXRampEnabled);
 if(_MZXScreenDistortion>.5){float2 screen=i.screen.xy/max(i.screen.w,.0001);color=SampleSceneColor(saturate(screen+(main.rg*2-1)*_MZXDistortionPower*alpha));}
 return half4(MixFog(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),i.fog),alpha);
}

ENDHLSL
}}
}