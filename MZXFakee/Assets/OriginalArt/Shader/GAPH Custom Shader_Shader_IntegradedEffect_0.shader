Shader "MZX Restored/GAPH Custom Shader_Shader_IntegradedEffect_0"{
Properties{





		[Header(Main)] [Space] [HDR] _TintColor ("Color", Vector) = (1,1,1,1)
		[Toggle(IS_USE_SECOND_COLOR)] _SecondColor ("Is use second color", Float) = 0
		[HDR] _TintColor2 ("Color2", Vector) = (1,1,1,1)
		_MainTex ("Main Tex", 2D) = "white" {}
		_ColorFactor ("Color Factor", Float) = 1
		[Toggle(IS_TEXTURE_ANIMATE)] _TextureAnimate ("Is Texture Animate", Float) = 0
		_TextureAnimateSpeed ("Texture Animate Speed", Float) = 1
		_TextureAnimateStyle ("Texture Animate Style", Range(0, 2)) = 1
		[Toggle(IS_TEXTURE_ANIMATE_ADVANCED)] _TextureAnimateAdvanced ("Is Texture Animate Advanced", Float) = 0
		_MaxIndex ("Texture Mix Count", Float) = 2
		[Toggle(IS_TEXTURE_BLEND)] _TextureBlend ("Is Texture Blend", Float) = 0
		[Toggle(IS_UNITY_PARTICLE_INSTANCING_ENABLED)] _ParticleInstancing ("Is Unity Paticle Instancing Enable", Float) = 0
		[Toggle(IS_ALL_TEXTURE_STRAIGHT_MOVE)] _MixedMove ("Is All Texture Straight Move", Float) = 0
		_TexPosMove ("xPosMove", Range(-1, 1)) = 0
		[Header(Soft Particle)] [Space] [Toggle(IS_SOFT_PARTICLES)] _SoftParticle ("Is Soft Particles", Float) = 1
		_InvFade ("Soft Particle Factor", Float) = 1
		[Header(Normal)] [Space] [Toggle(IS_NORMAL_DISTORTION)] _NormalDistortion ("Is Normal Distortion", Float) = 0
		_NormalTex ("Normal Tex", 2D) = "white" {}
		_NormalDistortionFactor ("Normal Distortion Factor", Float) = 1
		[Toggle(IS_NORMAL_ANIMATE)] _NormalAnimate ("Is Normal Animate", Float) = 0
		_NormalAnimateSpeed ("Normal Animate Speed", Float) = 1
		[Toggle(IS_TEXTURE_NOISE)] _TextureNoise ("Is Texture Noise", Float) = 0
		_NoiseNormal ("Noise Normal", 2D) = "white" {}
		_NoiseNormalFactor ("NoiseNormalFactor", Float) = 1
		[Header(Mask Fade)] [Space] [Toggle(IS_MASK_FADE)] _MaskFade ("Is Mask Fade", Float) = 0
		[Toggle(IS_USE_TEXANIMATION)] _UseTexAnimation ("Is UseTexAnimation", Float) = 0
		_FixedMaskTex ("Fixed Mask Tex", 2D) = "white" {}
		_MaskTex ("Mask Tex", 2D) = "white" {}
		_MaskOffsetFactor ("Mask Offset Factor", Float) = 1
		_MaskDistortion ("Mask Distortion Tex", 2D) = "white" {}
		_MaskAnimatedSpeed ("_MaskAnimatedSpeed", Float) = 1
		_MaskCutOut ("Mask CutOut", Range(0, 1)) = 1
		[Header(Render)] [Space] [Toggle] _ZWrite ("ZWrite On/Off", Float) = 0
		[Enum(Culling Off,0, Culling Front, 1, Culling Back, 2)] _Culling ("Culling", Float) = 2
		[Enum(UnityEngine.Rendering.BlendMode)] _BlendSrc ("BlendSrc", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _BlendDst ("BlendDst", Float) = 1
		_ZTest2 ("_ZTest2", Float) = 2
		[Header(VertexAnimation)] [Space] [Toggle(IS_VERTEXANIMATION)] _VertexAnimation ("Is Vertex Animation", Float) = 0
		_NoiseTex ("Vertex Animation Noise Map", 2D) = "black" {}
		_NoiseValue ("Noise Value", Vector) = (1,1,1,0)
		_NoiseScale ("Noise Scale", Float) = 1
		[Header(RimLight)] [Space] [Toggle(IS_RIMLIGHT)] _RimLight ("Is Rim Light", Float) = 0
		[HDR] _RimColor ("RimColor", Vector) = (1,1,1,1)
		_RimScale ("Rim Light Power", Float) = 1
		_RimStrength ("Rim Light Strength", Float) = 1
		[Header(Impact)] [Space] [Toggle(IS_IMPACT)] _Impact ("Is Impact", Float) = 0
		_ImpactSize ("Impact Size", Float) = 0.5
		_ImpactFactor ("Impact Factor", Float) = 1
		[Header(Texcoord)] [Space] [Toggle(IS_TEXCOORD_MOVE)] _TexcoordMove ("Is Texcoord Move", Float) = 0
		_xTexcoordMove ("xTexcoordMove", Range(-1, 1)) = 0
		_yTexcoordMove ("yTexcoordMove", Range(-1, 1)) = 0
		_TexcoordMoveStrength ("TexcoordMoveStrength", Float) = 0
		[Toggle(IS_TEXCOORD_MOVE_USING_CUSTOM)] _TexcoordMoveUsingCustom ("Is Texcoord Move Using Custom", Float) = 0
		[Header(LinePass)] [Space] [Toggle(IS_LINEPASS)] _LinePass ("Is LinePass", Float) = 0
		_TexLength ("TexLength", Range(0, 1)) = 1
		_LinePassTex ("LinePassTex", 2D) = "white" {}
	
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
        _QueueOffset("Queue offset", Float) = 0.0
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
TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
TEXTURE2D(_NormalTex);SAMPLER(sampler_NormalTex);
TEXTURE2D(_NoiseNormal);SAMPLER(sampler_NoiseNormal);
TEXTURE2D(_FixedMaskTex);SAMPLER(sampler_FixedMaskTex);
TEXTURE2D(_MaskTex);SAMPLER(sampler_MaskTex);
TEXTURE2D(_MaskDistortion);SAMPLER(sampler_MaskDistortion);
TEXTURE2D(_NoiseTex);SAMPLER(sampler_NoiseTex);
TEXTURE2D(_LinePassTex);SAMPLER(sampler_LinePassTex);
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);
TEXTURE2D(_EmissionMap);SAMPLER(sampler_EmissionMap);
TEXTURE2D(_MZXMainTex);SAMPLER(sampler_MZXMainTex);
TEXTURE2D(_MZXMaskTex);SAMPLER(sampler_MZXMaskTex);
TEXTURE2D(_MZXNoiseTex);SAMPLER(sampler_MZXNoiseTex);
TEXTURE2D(_MZXFlowTex);SAMPLER(sampler_MZXFlowTex);
TEXTURE2D(_MZXRamp);SAMPLER(sampler_MZXRamp);
CBUFFER_START(UnityPerMaterial)
float4 _TintColor;
float _SecondColor;
float4 _TintColor2;
float4 _MainTex_ST;
float _ColorFactor;
float _TextureAnimate;
float _TextureAnimateSpeed;
float _TextureAnimateStyle;
float _TextureAnimateAdvanced;
float _MaxIndex;
float _TextureBlend;
float _ParticleInstancing;
float _MixedMove;
float _TexPosMove;
float _SoftParticle;
float _InvFade;
float _NormalDistortion;
float4 _NormalTex_ST;
float _NormalDistortionFactor;
float _NormalAnimate;
float _NormalAnimateSpeed;
float _TextureNoise;
float4 _NoiseNormal_ST;
float _NoiseNormalFactor;
float _MaskFade;
float _UseTexAnimation;
float4 _FixedMaskTex_ST;
float4 _MaskTex_ST;
float _MaskOffsetFactor;
float4 _MaskDistortion_ST;
float _MaskAnimatedSpeed;
float _MaskCutOut;
float _ZWrite;
float _Culling;
float _BlendSrc;
float _BlendDst;
float _ZTest2;
float _VertexAnimation;
float4 _NoiseTex_ST;
float4 _NoiseValue;
float _NoiseScale;
float _RimLight;
float4 _RimColor;
float _RimScale;
float _RimStrength;
float _Impact;
float _ImpactSize;
float _ImpactFactor;
float _TexcoordMove;
float _xTexcoordMove;
float _yTexcoordMove;
float _TexcoordMoveStrength;
float _TexcoordMoveUsingCustom;
float _LinePass;
float _TexLength;
float4 _LinePassTex_ST;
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
float _QueueOffset;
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
 float2 uv=i.uv*_MainTex_ST.xy+_MainTex_ST.zw;
 if(_MixedMove>.5)uv.x+=_Time.y*_TexPosMove;
 if(_TextureAnimate>.5)uv.y+=_Time.y*_TextureAnimateSpeed;
 float2 normal=SAMPLE_TEXTURE2D(_NormalTex,sampler_NormalTex,uv+_Time.y*_NormalAnimateSpeed).rg*2-1;
 uv+=normal*_NormalDistortionFactor*_NormalDistortion*.05;
 half4 main=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
 float mask=SAMPLE_TEXTURE2D(_MaskTex,sampler_MaskTex,i.uv+_Time.y*_MaskAnimatedSpeed).r;
 float fixedMask=SAMPLE_TEXTURE2D(_FixedMaskTex,sampler_FixedMaskTex,i.uv).r;
 half alpha=saturate(main.a*i.color.a*_TintColor.a);
 if(_MaskFade>.5)alpha*=smoothstep(_MaskCutOut-.03,_MaskCutOut+.03,mask)*fixedMask;
 alpha*=lerp(1,FadeDepth(i,1/max(_InvFade,.001)),step(.5,_SoftParticle));
 half3 color=main.rgb*i.color.rgb*lerp(_TintColor.rgb,_TintColor2.rgb,main.r*_SecondColor)*_ColorFactor;
 return half4(MixFog(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),i.fog),alpha);
}

ENDHLSL
}}
}