Shader "VolumetricFog2/VolumetricFog2DURP" {
Properties {






		[HideInInspector] _MainTex ("Main Texture", 2D) = "white" {}
		[HideInInspector] _Color ("Color", Vector) = (1,1,1,1)
		[HideInInspector] _NoiseTex ("Noise Texture", 2D) = "white" {}
		[HideInInspector] _DetailTex ("Detail Texture", 3D) = "white" {}
		[HideInInspector] _NoiseScale ("Noise Scale", Float) = 0.025
		[HideInInspector] _NoiseFinalMultiplier ("Noise Scale", Float) = 1
		[HideInInspector] _NoiseStrength ("Noise Strength", Float) = 1
		[HideInInspector] _Density ("Density", Float) = 1
		[HideInInspector] _DeepObscurance ("Deep Obscurance", Range(0, 2)) = 0.7
		[HideInInspector] _LightColor ("Light Color", Vector) = (1,1,1,1)
		[HideInInspector] _LightDiffusionData ("Sun Diffusion Data", Vector) = (32,0.4,100,1)
		[HideInInspector] _SunDir ("Sun Direction", Vector) = (1,0,0,1)
		[HideInInspector] _ShadowData ("Shadow Data", Vector) = (0.5,0,62500,1)
		[HideInInspector] _WindDirection ("Wind Direction", Vector) = (1,0,0,1)
		[HideInInspector] _DetailWindDirection ("Detail Wind Direction", Vector) = (1,0,0,1)
		[HideInInspector] _RayMarchSettings ("Raymarch Settings", Vector) = (2,0.01,1,0.1)
		[HideInInspector] _BoundsCenter ("Bounds Center", Vector) = (0,0,0,1)
		[HideInInspector] _BoundsExtents ("Bounds Size", Vector) = (0,0,0,1)
		[HideInInspector] _BoundsBorder ("Bounds Border", Vector) = (0,1,0,1)
		[HideInInspector] _BoundsData ("Bounds Data", Vector) = (0,0,1,1)
		[HideInInspector] _DetailData ("Detail Data", Vector) = (0.5,4,-0.5,0)
		[HideInInspector] _DetailColor ("Detail Color", Vector) = (0.5,0.5,0.5,0)
		[HideInInspector] _DetailOffset ("Detail Offset", Float) = -0.5
		[HideInInspector] _DistanceData ("Distance Data", Vector) = (0,5,1,1)
		[HideInInspector] _DepthGradientTex ("Depth Gradient Texture", 2D) = "white" {}
		[HideInInspector] _HeightGradientTex ("Height Gradient Texture", 2D) = "white" {}
		[HideInInspector] _SpecularThreshold ("Specular Threshold", Float) = 0.5
		[HideInInspector] _SpecularIntensity ("Specular Intensity", Float) = 0
		[HideInInspector] _SpecularColor ("Specular Color", Vector) = (0.5,0.5,0.5,0)
		[HideInInspector] _FogOfWarCenterAdjusted ("FoW Center Adjusted", Vector) = (0,0,0,1)
		[HideInInspector] _FogOfWarSize ("FoW Size", Vector) = (0,0,0,1)
		[HideInInspector] _FogOfWarCenter ("FoW Center", Vector) = (0,0,0,1)
		[HideInInspector] _FogOfWar ("FoW Texture", 2D) = "white" {}
		[HideInInspector] _BlueNoise ("_Blue Noise Texture", 2D) = "white" {}
		[HideInInspector] _MaxDistanceData ("Max Lengh Data", Vector) = (100000,0.00001,0,1)
		[HideInInspector] _NativeLightsMultiplier ("Native Lights Multiplier", Float) = 1
		[HideInInspector] _APVIntensityMultiplier ("APV Intensity Multiplier", Float) = 1
		[HideInInspector] _NearStepping ("Near Stepping", Float) = 8
	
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
        _QueueOffset("Queue offset", Float) = 0.0
        [HideInInspector] _FlipbookMode("flipbook", Float) = 0
        [HideInInspector] _Mode("mode", Float) = 0





}
// Unity 2022 implementation reconstructed from original runtime interfaces.
// Original compiled GPU-program equivalence remains unverified.

SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
Pass { Name "VolumetricFog" Tags { "LightMode"="UniversalForward" }
Cull Front ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
HLSLPROGRAM
#pragma target 3.5
#pragma vertex VertFog
#pragma fragment FragFog
#pragma multi_compile_local _ VF2_SHAPE_SPHERE
#pragma multi_compile_local _ VF2_CONSTANT_DENSITY VF2_DETAIL_NOISE
#pragma multi_compile_local _ VF2_FOW
#pragma multi_compile_local _ VF2_DISTANCE
#pragma multi_compile_local _ VF2_HEIGHT_GRADIENT
#pragma multi_compile_local _ VF2_DEPTH_GRADIENT
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
TEXTURE2D(_NoiseTex); SAMPLER(sampler_NoiseTex);
TEXTURE3D(_DetailTex); SAMPLER(sampler_DetailTex);
TEXTURE2D(_FogOfWar); SAMPLER(sampler_FogOfWar);
TEXTURE2D(_DepthGradientTex); SAMPLER(sampler_DepthGradientTex);
TEXTURE2D(_HeightGradientTex); SAMPLER(sampler_HeightGradientTex);
float4 _BoundsCenter,_BoundsExtents,_BoundsBorder,_BoundsData,_LightColor,_SunDir;
float4 _WindDirection,_DetailWindDirection,_RayMarchSettings,_DetailData,_DetailColor;
float4 _DistanceData,_MaxDistanceData,_FogOfWarCenterAdjusted,_FogOfWarSize,_LightDiffusionData;
float _NoiseScale,_Density,_DeepObscurance;
int _ForcedInvisible;
struct A {float4 positionOS:POSITION;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct V {float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
V VertFog(A i){V o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);return o;}
float2 IntersectBox(float3 ro,float3 rd,float3 extent){
    float3 safe=sign(rd)*max(abs(rd),0.000001);safe+=float3(rd.x==0?0.000001:0,rd.y==0?0.000001:0,rd.z==0?0.000001:0);
    float3 a=(-extent-ro)/safe,b=(extent-ro)/safe;
    float3 lo=min(a,b),hi=max(a,b);return float2(max(lo.x,max(lo.y,lo.z)),min(hi.x,min(hi.y,hi.z)));
}
half4 FragFog(V i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    if(_ForcedInvisible!=0)return 0;
    float2 uv=i.positionCS.xy/_ScaledScreenParams.xy;
    float3 ro=_WorldSpaceCameraPos,rd=normalize(i.positionWS-ro);
    if(unity_OrthoParams.w>0.5){
        rd=-UNITY_MATRIX_V[2].xyz;
        ro=i.positionWS-rd*dot(i.positionWS-_WorldSpaceCameraPos,rd);
    }
    float3 relative=ro-_BoundsCenter.xyz;
    float3 ext=max(_BoundsExtents.xyz,0.0001);
    float2 span;
    #if defined(VF2_SHAPE_SPHERE)
    float radius=sqrt(ext.x);float b=dot(relative,rd),c=dot(relative,relative)-radius*radius;float d=b*b-c;
    if(d<=0)return 0;d=sqrt(d);span=float2(-b-d,-b+d);
    #else
    span=IntersectBox(relative,rd,ext);
    #endif
    float rawDepth=SampleSceneDepth(uv);
    #if !UNITY_REVERSED_Z
    rawDepth=lerp(UNITY_NEAR_CLIP_VALUE,1,rawDepth);
    #endif
    float3 opaque=ComputeWorldSpacePosition(uv,rawDepth,UNITY_MATRIX_I_VP);
    float stop=dot(opaque-ro,rd);
    float start=max(0,span.x),end=min(span.y,stop);
    end=min(end,_MaxDistanceData.x);
    if(end<=start||_Density<=0)return 0;
    int steps=clamp((int)ceil(1/max(_RayMarchSettings.x,0.00001)),8,96);
    float ds=(end-start)/steps;
    float jitter=frac(sin(dot(i.positionCS.xy,float2(12.9898,78.233)))*43758.5453);
    float t=start+ds*lerp(0.5,jitter,saturate(_RayMarchSettings.z));
    float4 accum=0;
    [loop]for(int s=0;s<96;s++) {
        if(s>=steps||accum.a>0.995)break;
        float3 p=ro+rd*t,local=p-_BoundsCenter.xyz;
        float4 noise=SAMPLE_TEXTURE2D_LOD(_NoiseTex,sampler_NoiseTex,(p.xz+_WindDirection.xz)*_NoiseScale,0);
        float density=_Density;
        #if !defined(VF2_CONSTANT_DENSITY)
        density*=saturate(noise.a);
        #endif
        #if defined(VF2_DETAIL_NOISE)
        float detail=SAMPLE_TEXTURE3D_LOD(_DetailTex,sampler_DetailTex,(p+_DetailWindDirection.xyz)*_DetailData.z,0).r;
        density*=saturate(lerp(1,detail+_DetailData.y,_DetailData.x));
        #endif
        float border=1;
        #if !defined(VF2_SHAPE_SPHERE)
        border=saturate((ext.x-abs(local.x))/max(_BoundsBorder.x,0.0001))*saturate((ext.z-abs(local.z))/max(_BoundsBorder.z,0.0001));
        #endif
        density*=border*saturate((ext.y-abs(local.y))/max(ext.y*0.1,0.0001));
        #if defined(VF2_FOW)
        float2 fowUV=p.xz/max(_FogOfWarSize.xz,0.00001)-_FogOfWarCenterAdjusted.xz;
        density*=SAMPLE_TEXTURE2D_LOD(_FogOfWar,sampler_FogOfWar,fowUV,0).a;
        #endif
        #if defined(VF2_DISTANCE)
        density*=saturate(t*t*_DistanceData.w-_DistanceData.y);
        #endif
        float4 tint=float4(noise.rgb*_LightColor.rgb,_LightColor.a);
        #if defined(VF2_CONSTANT_DENSITY)
        tint.rgb=_DetailColor.rgb*_LightColor.rgb;
        #endif
        #if defined(VF2_HEIGHT_GRADIENT)
        tint*=SAMPLE_TEXTURE2D_LOD(_HeightGradientTex,sampler_HeightGradientTex,float2(saturate((p.y-_BoundsData.y)/max(_BoundsData.z,0.0001)),0.5),0);
        #endif
        #if defined(VF2_DEPTH_GRADIENT)
        tint*=SAMPLE_TEXTURE2D_LOD(_DepthGradientTex,sampler_DepthGradientTex,float2(saturate(t*t*_DistanceData.z),0.5),0);
        #endif
        float alpha=(1-exp(-max(0,density)*ds))*saturate(tint.a);
        float diffusion=pow(saturate(dot(rd,_SunDir.xyz)),max(1,_LightDiffusionData.x))*_LightDiffusionData.y;
        float3 color=tint.rgb*(1+diffusion)*exp(-accum.a*max(0,_DeepObscurance));
        accum.rgb+=(1-accum.a)*color*alpha;accum.a+=(1-accum.a)*alpha;t+=ds;
    }return accum;
}
ENDHLSL }
}

Fallback Off
}
