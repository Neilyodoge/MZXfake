Shader "MZX Restored/Piloto Studio_UberFXSG_0"{
Properties{




		_MainTex ("Main Texture", 2D) = "white" {}
		_MainTextureChannel ("Main Texture Channel", Vector) = (1,1,1,0)
		_MainAlphaChannel ("Main Alpha Channel", Vector) = (0,0,0,1)
		_MainTexturePanning ("Main Texture Panning", Vector) = (0,0,0,0)
		_Desaturate ("Desaturate?", Range(0, 1)) = 0
		[Toggle(_USESOFTALPHA)] _USESOFTALPHA ("Use Soft Particles?", Float) = 0
		_SoftFadeFactor ("Soft Fade Factor", Range(0.1, 3)) = 0.1
		[Toggle(_USEALPHAOVERRIDE)] _USEALPHAOVERRIDE ("Use Alpha Override?", Float) = 0
		_AlphaOverride ("Alpha Override", 2D) = "white" {}
		_AlphaOverrideChannel ("Alpha Override Channel", Vector) = (0,0,0,1)
		_AlphaOverridePanning ("Alpha Override Panning", Vector) = (0,0,0,0)
		_Alpha_Clip_Threshold ("Alpha Clip Threshold", Float) = 0.5
		_DetailNoise ("Detail Noise", 2D) = "white" {}
		_DetailNoisePanning ("Detail Noise Panning", Vector) = (0,0,0,0)
		_DetailDistortionChannel ("Detail Distortion Channel", Vector) = (0,0,0,0)
		_DistortionIntensity ("Distortion Intensity", Range(0, 3)) = 0
		_DetailMultiplyChannel ("Detail Multiply Channel", Vector) = (0,0,0,0)
		_MultiplyNoiseDesaturation ("Multiply Noise Desaturation", Range(0, 1)) = 0
		_DetailAdditiveChannel ("Detail Additive Channel", Vector) = (0,0,0,0)
		_DetailDisolveChannel ("Detail Disolve Channel", Vector) = (1,0,0,0)
		_Disolve_Fade_Range ("Disolve Fade Range", Vector) = (-0.25,1,0,0)
		_DetailVertexOffsetChannel ("Detail Vertex Offset Channel", Vector) = (0,0,0,0)
		[Toggle(_USERAMP)] _USERAMP ("Use Color Ramping?", Float) = 0
		[HDR] _WhiteColor ("Highs", Vector) = (1,1,1,0)
		_MiddlePointPos ("Middle Point Highs", Range(-1, 0.99)) = 0.5
		[HDR] _MidColor ("Middles", Vector) = (0.5019608,0.5019608,0.5019608,0)
		_MiddlePointPos1 ("Middle Point Lows", Range(-1, 0.99)) = 0.5
		[HDR] _LastColor ("Lows", Vector) = (0,0,0,0)
		[Toggle(_FRESNEL)] _FRESNEL ("Use Fresnel?", Float) = 0
		_FresnelPower ("Fresnel Power", Float) = 1
		_FresnelScale ("Fresnel Scale", Float) = 1
		[ToggleUI] _Invert_Fresnel ("Invert Fresnel?", Float) = 0
		[HDR] _FresnelColor ("Fresnel Color", Vector) = (1,1,1,0)
		[ToggleUI] _Tint_Fresnel ("Tint Fresnel?", Float) = 0
		[Toggle(_USEUVOFFSET)] _USEUVOFFSET ("Use UV Offset?", Float) = 0
		[Toggle(_DISABLEEROSION)] _DISABLEEROSION ("Disable Erosion?", Float) = 0
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 0
		[HideInInspector] _Surface ("_Surface", Float) = 1
		[HideInInspector] _Blend ("_Blend", Float) = 0
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 0
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 0
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 0
		[HideInInspector] _AlphaToMask ("_AlphaToMask", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[HideInInspector] _BUILTIN_Surface ("Float", Float) = 1
		[HideInInspector] _BUILTIN_Blend ("Float", Float) = 0
		[HideInInspector] _BUILTIN_AlphaClip ("Float", Float) = 0
		[HideInInspector] _BUILTIN_SrcBlend ("Float", Float) = 1
		[HideInInspector] _BUILTIN_DstBlend ("Float", Float) = 0
		[HideInInspector] _BUILTIN_ZWrite ("Float", Float) = 0
		[HideInInspector] _BUILTIN_ZWriteControl ("Float", Float) = 0
		[HideInInspector] _BUILTIN_ZTest ("Float", Float) = 4
		[HideInInspector] _BUILTIN_CullMode ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
	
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
TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
TEXTURE2D(_AlphaOverride);SAMPLER(sampler_AlphaOverride);
TEXTURE2D(_DetailNoise);SAMPLER(sampler_DetailNoise);
TEXTURE2D(_MZXMainTex);SAMPLER(sampler_MZXMainTex);
TEXTURE2D(_MZXMaskTex);SAMPLER(sampler_MZXMaskTex);
TEXTURE2D(_MZXNoiseTex);SAMPLER(sampler_MZXNoiseTex);
TEXTURE2D(_MZXFlowTex);SAMPLER(sampler_MZXFlowTex);
TEXTURE2D(_MZXRamp);SAMPLER(sampler_MZXRamp);
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST;
float4 _MainTextureChannel;
float4 _MainAlphaChannel;
float4 _MainTexturePanning;
float _Desaturate;
float _USESOFTALPHA;
float _SoftFadeFactor;
float _USEALPHAOVERRIDE;
float4 _AlphaOverride_ST;
float4 _AlphaOverrideChannel;
float4 _AlphaOverridePanning;
float _Alpha_Clip_Threshold;
float4 _DetailNoise_ST;
float4 _DetailNoisePanning;
float4 _DetailDistortionChannel;
float _DistortionIntensity;
float4 _DetailMultiplyChannel;
float _MultiplyNoiseDesaturation;
float4 _DetailAdditiveChannel;
float4 _DetailDisolveChannel;
float4 _Disolve_Fade_Range;
float4 _DetailVertexOffsetChannel;
float _USERAMP;
float4 _WhiteColor;
float _MiddlePointPos;
float4 _MidColor;
float _MiddlePointPos1;
float4 _LastColor;
float _FRESNEL;
float _FresnelPower;
float _FresnelScale;
float _Invert_Fresnel;
float4 _FresnelColor;
float _Tint_Fresnel;
float _USEUVOFFSET;
float _DISABLEEROSION;
float _CastShadows;
float _Surface;
float _Blend;
float _AlphaClip;
float _SrcBlend;
float _DstBlend;
float _ZWrite;
float _ZWriteControl;
float _ZTest;
float _Cull;
float _AlphaToMask;
float _QueueOffset;
float _QueueControl;
float _BUILTIN_Surface;
float _BUILTIN_Blend;
float _BUILTIN_AlphaClip;
float _BUILTIN_SrcBlend;
float _BUILTIN_DstBlend;
float _BUILTIN_ZWrite;
float _BUILTIN_ZWriteControl;
float _BUILTIN_ZTest;
float _BUILTIN_CullMode;
float _BUILTIN_QueueOffset;
float _BUILTIN_QueueControl;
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