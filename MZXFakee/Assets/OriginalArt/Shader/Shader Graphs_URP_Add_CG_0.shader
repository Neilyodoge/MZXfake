Shader "MZX Restored/Shader Graphs_URP_Add_CG_0"{
Properties{





		[NoScaleOffset] _MainTex ("MainTex", 2D) = "white" {}
		_MainTexTiling ("MainTex Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _Noise ("Noise", 2D) = "white" {}
		_NoiseTiling ("Noise Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _Flow ("Flow", 2D) = "white" {}
		_FlowTiling ("Flow Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _Mask ("Mask", 2D) = "white" {}
		_MaskTiling ("Mask Tiling", Vector) = (1,1,0,0)
		_SpeedMainTexUVNoiseZW ("Speed MainTex U/V + Noise Z/W", Vector) = (0,0,0,0)
		_DistortionSpeedXYPowerZ ("Distortion Speed XY Power Z", Vector) = (0,0,0,0)
		_Emission ("Emission", Float) = 2
		[HDR] _Color ("Color", Vector) = (1,1,1,1)
		[ToggleUI] _Usecenterglow ("Use center glow?", Float) = 0
		[ToggleUI] _Usedepth ("Use depth?", Float) = 0
		_Depthpower ("Depth power", Float) = 1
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
TEXTURE2D(_Noise);SAMPLER(sampler_Noise);
TEXTURE2D(_Flow);SAMPLER(sampler_Flow);
TEXTURE2D(_Mask);SAMPLER(sampler_Mask);
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);
TEXTURE2D(_EmissionMap);SAMPLER(sampler_EmissionMap);
TEXTURE2D(_MZXMainTex);SAMPLER(sampler_MZXMainTex);
TEXTURE2D(_MZXMaskTex);SAMPLER(sampler_MZXMaskTex);
TEXTURE2D(_MZXNoiseTex);SAMPLER(sampler_MZXNoiseTex);
TEXTURE2D(_MZXFlowTex);SAMPLER(sampler_MZXFlowTex);
TEXTURE2D(_MZXRamp);SAMPLER(sampler_MZXRamp);
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST;
float4 _MainTexTiling;
float4 _Noise_ST;
float4 _NoiseTiling;
float4 _Flow_ST;
float4 _FlowTiling;
float4 _Mask_ST;
float4 _MaskTiling;
float4 _SpeedMainTexUVNoiseZW;
float4 _DistortionSpeedXYPowerZ;
float _Emission;
float4 _Color;
float _Usecenterglow;
float _Usedepth;
float _Depthpower;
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
 float2 uv=i.uv*_MainTexTiling.xy+_MainTexTiling.zw+_Time.y*_SpeedMainTexUVNoiseZW.xy;
 float2 flowuv=i.uv*_FlowTiling.xy+_FlowTiling.zw+_Time.y*_DistortionSpeedXYPowerZ.xy;
 float2 flow=SAMPLE_TEXTURE2D(_Flow,sampler_Flow,flowuv).rg*2-1;
 uv+=flow*_DistortionSpeedXYPowerZ.z*_MZXDistortionBound;
 half4 main=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
 float mask=SAMPLE_TEXTURE2D(_Mask,sampler_Mask,i.uv*_MaskTiling.xy+_MaskTiling.zw).r;
 float noise=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,i.uv*_NoiseTiling.xy+_NoiseTiling.zw+_Time.y*_SpeedMainTexUVNoiseZW.zw).r;
 half alpha=saturate(main.r*main.a*i.color.a*_Color.a*lerp(1,mask,_MZXMaskBound)*lerp(1,noise,_MZXNoiseBound));
 alpha*=lerp(1,FadeDepth(i,max(_Depthpower,.001)),step(.5,_Usedepth));
 return half4(MixFog(i.color.rgb*_Color.rgb*_Emission,i.fog),alpha);
}

ENDHLSL
}}
}