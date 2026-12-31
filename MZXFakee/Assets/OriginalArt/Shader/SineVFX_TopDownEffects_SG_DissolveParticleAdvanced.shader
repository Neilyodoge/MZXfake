Shader "MZX Restored/SineVFX_TopDownEffects_SG_DissolveParticleAdvanced"{
Properties{





		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Range(0, 10)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		_RampIgnoreVertexColor ("Ramp Ignore Vertex Color", Range(0, 1)) = 0
		[NoScaleOffset] _CustomColorMask ("Custom Color Mask", 2D) = "white" {}
		_CustomColorMaskChannels ("Custom Color Mask Channels", Vector) = (1,0,0,0)
		_CustomColorMaskSwitch ("Custom Color Mask Switch", Range(0, 1)) = 0
		_CustomColorMaskAffectedByDynamics ("Custom Color Mask Affected By Dynamics", Range(0, 1)) = 1
		[NoScaleOffset] _MainMask ("Main Mask", 2D) = "white" {}
		_MainMaskScaleU ("Main Mask Scale U", Float) = 1
		_MainMaskScaleV ("Main Mask Scale V", Float) = 1
		_MainMaskChannelsMultiply ("Main Mask Channels Multiply", Vector) = (1,0,0,0)
		_MainMaskScrollSpeedU ("Main Mask Scroll Speed U", Float) = 0
		_MainMaskScrollSpeedV ("Main Mask Scroll Speed V", Float) = 0
		_MainMaskExp ("Main Mask Exp", Range(0.2, 4)) = 1
		[NoScaleOffset] _SecondMask ("Second Mask", 2D) = "white" {}
		_SecondMaskScaleU ("Second Mask Scale U", Float) = 1
		_SecondMaskScaleV ("Second Mask Scale V", Float) = 1
		[NoScaleOffset] _SecondMaskProfile ("Second Mask Profile", 2D) = "white" {}
		_SecondMaskNegate ("Second Mask Negate", Range(0, 1)) = 1
		_SecondMaskVSMoveU ("Second Mask VS Move U", Range(0, 1)) = 0
		_SecondMaskVSMoveV ("Second Mask VS Move V", Range(0, 1)) = 0
		_SecondMaskAffectsDistortion ("Second Mask Affects Distortion", Range(0, 1)) = 0
		_SecondMaskAffectsNoise01Negate ("Second Mask Affects Noise 01 Negate", Range(0, 1)) = 0
		_SecondMaskAffectsRamp ("Second Mask Affects Ramp", Range(0, 1)) = 0
		_SecondMaskBoostsEmission ("Second Mask Boosts Emission", Range(0, 40)) = 0
		_SecondMaskFractSwitch ("Second Mask Fract Switch", Range(0, 1)) = 0
		_SecondMaskFractShrink ("Second Mask Fract Shrink", Float) = 1
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 0
		_Noise01Exp ("Noise 01 Exp", Range(0.2, 8)) = 1
		_Noise01ScrollSpeedU ("Noise 01 Scroll Speed U", Float) = 0
		_Noise01ScrollSpeedV ("Noise 01 Scroll Speed V", Float) = 0
		_Noise01RandomMin ("Noise 01 Random Min", Range(0.5, 1)) = 0.9
		_Noise01RandomMax ("Noise 01 Random Max", Range(1, 1.5)) = 1.1
		_NOISE01RADIALScaleU ("Noise 01 Radial Scale U", Float) = 1
		_NOISE01RADIALScaleV ("Noise 01 Radial Scale V", Float) = 1
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DISSOLVETEXTUREFLIPSwitch ("Dissolve Texture Flip Switch", Range(0, 1)) = 1
		_DissolveTextureScaleU ("Dissolve Texture Scale U", Float) = 1
		_DissolveTextureScaleV ("Dissolve Texture Scale V", Float) = 1
		_DissolveTextureRandomMin ("Dissolve Texture Random Min", Range(0.5, 1)) = 0.9
		_DissolveTextureRandomMax ("Dissolve Texture Random Max", Range(1, 1.5)) = 1.1
		_DISSOLVETEXTURERADIALScaleU ("Dissolve Texture Radial Scale U", Float) = 1
		_DISSOLVETEXTURERADIALScaleV ("Dissolve Texture Radial Scale V", Float) = 1
		_DissolveExp ("Dissolve Exp", Float) = 2
		_DissolveExpReversed ("Dissolve Exp Reversed", Float) = 2
		_DissolveGlowAmount ("Dissolve Glow Amount", Range(0, 120)) = 0
		_DissolveGlowPower ("Dissolve Glow Power", Range(0.2, 8)) = 1
		_DissolveGlowOffset ("Dissolve Glow Offset", Range(-1, 1)) = 0.125
		_DissolveGlowAffectsRamp ("Dissolve Glow Affects Ramp", Range(0, 1)) = 1
		[NoScaleOffset] _DissolveMask ("Dissolve Mask", 2D) = "black" {}
		_DissolveMaskSteepness ("Dissolve Mask Steepness", Range(0, 10)) = 0
		[NoScaleOffset] _Distortion ("Distortion", 2D) = "white" {}
		_DistortionScaleU ("Distortion Scale U", Float) = 1
		_DistortionScaleV ("Distortion Scale V", Float) = 1
		_DistortionPower ("Distortion Power", Range(-1, 1)) = 0
		_DistortionRemapMin ("Distortion Remap Min", Range(-1, 0)) = 0
		_DistortionRemapMax ("Distortion Remap Max", Range(1, 2)) = 1
		_DistortionExp ("Distortion Exp", Range(0.2, 8)) = 1
		[ToggleUI] _DISTORTIONUVORSPHERICAL ("Distortion UV or Spherical", Float) = 0
		_DistortionSpheticalStyle ("Distortion Sphetical Style", Range(0, 1)) = 0
		_DistortionU ("Distortion U", Float) = 1
		_DistortionV ("Distortion V", Float) = 1
		_DistortionScrollSpeedU ("Distortion Scroll Speed U", Float) = 0
		_DistortionScrollSpeedV ("Distortion Scroll Speed V", Float) = 0
		[ToggleUI] _DISTORTIONRADIAL ("Distortion Radial", Float) = 0
		_DISTORTIONRADIALScaleU ("Distortion Radial Scale U", Float) = 1
		_DISTORTIONRADIALScaleV ("Distortion Radial Scale V", Float) = 1
		_DISTORTIONRADIALOldMethodSwitch ("Distortion Radial Old Method Switch", Range(0, 1)) = 0
		[NoScaleOffset] _DistortionMask ("Distortion Mask", 2D) = "white" {}
		_DistortionMaskNegate ("Distortion Mask Negate", Range(0, 1)) = 0
		_DistortionMaskVSMoveU ("Distortion Mask VS Move U", Range(0, 1)) = 0
		_DistortionMaskVSMoveV ("Distortion Mask VS Move V", Range(0, 1)) = 0
		[ToggleUI] _EMISSIONVERTEXSTREAMENABLED ("Emission Vertex Stream Enabled", Float) = 0
		_SoftParticlesDistance ("Soft Particles Distance", Float) = 0.2
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
		[Toggle] _NOISE01RADIAL ("Noise 01 Radial", Float) = 0
		[Toggle] _DISSOLVETEXTURERADIAL ("Dissolve Texture Radial", Float) = 0
		[Toggle] _DISTORTIONENABLED ("Distortion Enabled", Float) = 0
		[Toggle] _SOFTPARTICLESENABLED ("Soft Particles Enabled", Float) = 0
		_AlphaClipping ("AlphaClipping", Range(0, 1)) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	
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
#pragma vertex Vertex
#pragma fragment Fragment
#pragma multi_compile_fog
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Ramp);SAMPLER(sampler_Ramp);
TEXTURE2D(_CustomColorMask);SAMPLER(sampler_CustomColorMask);
TEXTURE2D(_MainMask);SAMPLER(sampler_MainMask);
TEXTURE2D(_SecondMask);SAMPLER(sampler_SecondMask);
TEXTURE2D(_SecondMaskProfile);SAMPLER(sampler_SecondMaskProfile);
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
float _RampAffectedByDynamics;
float _RampOffsetMultiply;
float _RampOffsetExp;
float _RampIgnoreVertexColor;
float4 _CustomColorMask_ST;
float4 _CustomColorMaskChannels;
float _CustomColorMaskSwitch;
float _CustomColorMaskAffectedByDynamics;
float4 _MainMask_ST;
float _MainMaskScaleU;
float _MainMaskScaleV;
float4 _MainMaskChannelsMultiply;
float _MainMaskScrollSpeedU;
float _MainMaskScrollSpeedV;
float _MainMaskExp;
float4 _SecondMask_ST;
float _SecondMaskScaleU;
float _SecondMaskScaleV;
float4 _SecondMaskProfile_ST;
float _SecondMaskNegate;
float _SecondMaskVSMoveU;
float _SecondMaskVSMoveV;
float _SecondMaskAffectsDistortion;
float _SecondMaskAffectsNoise01Negate;
float _SecondMaskAffectsRamp;
float _SecondMaskBoostsEmission;
float _SecondMaskFractSwitch;
float _SecondMaskFractShrink;
float4 _Noise01_ST;
float _Noise01ScaleU;
float _Noise01ScaleV;
float _Noise01Negate;
float _Noise01Exp;
float _Noise01ScrollSpeedU;
float _Noise01ScrollSpeedV;
float _Noise01RandomMin;
float _Noise01RandomMax;
float _NOISE01RADIALScaleU;
float _NOISE01RADIALScaleV;
float4 _DissolveTexture_ST;
float _DISSOLVETEXTUREFLIPSwitch;
float _DissolveTextureScaleU;
float _DissolveTextureScaleV;
float _DissolveTextureRandomMin;
float _DissolveTextureRandomMax;
float _DISSOLVETEXTURERADIALScaleU;
float _DISSOLVETEXTURERADIALScaleV;
float _DissolveExp;
float _DissolveExpReversed;
float _DissolveGlowAmount;
float _DissolveGlowPower;
float _DissolveGlowOffset;
float _DissolveGlowAffectsRamp;
float4 _DissolveMask_ST;
float _DissolveMaskSteepness;
float4 _Distortion_ST;
float _DistortionScaleU;
float _DistortionScaleV;
float _DistortionPower;
float _DistortionRemapMin;
float _DistortionRemapMax;
float _DistortionExp;
float _DISTORTIONUVORSPHERICAL;
float _DistortionSpheticalStyle;
float _DistortionU;
float _DistortionV;
float _DistortionScrollSpeedU;
float _DistortionScrollSpeedV;
float _DISTORTIONRADIAL;
float _DISTORTIONRADIALScaleU;
float _DISTORTIONRADIALScaleV;
float _DISTORTIONRADIALOldMethodSwitch;
float4 _DistortionMask_ST;
float _DistortionMaskNegate;
float _DistortionMaskVSMoveU;
float _DistortionMaskVSMoveV;
float _EMISSIONVERTEXSTREAMENABLED;
float _SoftParticlesDistance;
float _RAMPENABLED;
float _NOISE01RADIAL;
float _DISSOLVETEXTURERADIAL;
float _DISTORTIONENABLED;
float _SOFTPARTICLESENABLED;
float _AlphaClipping;
float _QueueOffset;
float _QueueControl;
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
struct Attributes {float4 positionOS:POSITION;float4 color:COLOR;float4 uv:TEXCOORD0;float4 uv1:TEXCOORD1;float4 uv2:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Varyings {float4 positionCS:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float4 screen:TEXCOORD1;float3 positionWS:TEXCOORD2;float4 custom:TEXCOORD3;float fog:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
Varyings Vertex(Attributes i){Varyings o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);o.screen=ComputeScreenPos(o.positionCS);o.uv=i.uv.xy;o.color=i.color;o.fog=ComputeFogFactor(o.positionCS.z);o.custom=lerp(float4(i.uv.zw,i.uv1.xy),i.uv1,step(.5,_MZXHasUV2));return o;}
float FadeDepth(Varyings i,float distance){float2 uv=i.screen.xy/max(i.screen.w,.0001);float depth=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);float particle=-TransformWorldToView(i.positionWS).z;return saturate((depth-particle)/max(distance,.001));}


float4 MZXParticleDynamics(Varyings input,float4 defaults){
 return lerp(defaults,input.custom,saturate(_MZXUseCustom1));
}
float MZXParticleErosion(float noise,float threshold){
 return smoothstep(threshold-.025,threshold+.025,noise+.025)*(1-step(.99999,threshold));
}

half4 Fragment(Varyings i):SV_Target{
 float4 dynamics=MZXParticleDynamics(i,float4(0,1,0,1));
 float2 uv=i.uv;
 float2 duv=uv*float2(_DistortionScaleU,_DistortionScaleV)+_Time.y*float2(_DistortionScrollSpeedU,_DistortionScrollSpeedV);
 float2 distortion=SAMPLE_TEXTURE2D(_Distortion,sampler_Distortion,duv).rg*2-1;
 uv+=distortion*_DistortionPower*_MZXDistortionBound;
 float2 muv=uv*float2(_MainMaskScaleU,_MainMaskScaleV)+_Time.y*float2(_MainMaskScrollSpeedU,_MainMaskScrollSpeedV);
 float mask=saturate(dot(SAMPLE_TEXTURE2D(_MainMask,sampler_MainMask,muv),_MainMaskChannelsMultiply));
 mask=pow(max(mask,.00001),max(_MainMaskExp,.01));
 float2 nuv=uv*float2(_Noise01ScaleU,_Noise01ScaleV)+_Time.y*float2(_Noise01ScrollSpeedU,_Noise01ScrollSpeedV);
 float noise=SAMPLE_TEXTURE2D(_Noise01,sampler_Noise01,nuv).r;
 noise=pow(max(lerp(noise,1-noise,_Noise01Negate),.00001),max(_Noise01Exp,.01));
 mask*=lerp(1,noise,_MZXNoiseBound);
 float second=SAMPLE_TEXTURE2D(_SecondMask,sampler_SecondMask,uv*float2(_SecondMaskScaleU,_SecondMaskScaleV)).r;
 mask*=lerp(1,lerp(second,1-second,_SecondMaskNegate),_MZXSecondMaskBound);
 float dissolve=SAMPLE_TEXTURE2D(_DissolveTexture,sampler_DissolveTexture,uv*float2(_DissolveTextureScaleU,_DissolveTextureScaleV)).r;
 mask*=MZXParticleErosion(dissolve,max(_MZXDissolve,dynamics.z));
 half3 ramp=SAMPLE_TEXTURE2D(_Ramp,sampler_Ramp,float2(saturate(pow(abs(max(mask,0)),max(_RampOffsetExp,.01))*_RampOffsetMultiply),.5)).rgb;
 half3 color=_FinalColor.rgb*_FinalPower*i.color.rgb*max(dynamics.w,0);
 color*=lerp(half3(1,1,1),ramp*_RampColorTint.rgb,step(.5,_RAMPENABLED));
 half alpha=saturate(pow(max(mask,.00001),max(_FinalOpacityExp,.01))*_FinalOpacityPower*_FinalColor.a*i.color.a);
 alpha*=saturate(dynamics.y);
 alpha*=lerp(1,FadeDepth(i,max(_SoftParticlesDistance,.001)),step(.5,_SOFTPARTICLESENABLED));
 return half4(MixFog(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),i.fog),alpha);
}

ENDHLSL
}}
}