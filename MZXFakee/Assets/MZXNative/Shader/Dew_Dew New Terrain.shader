Shader "Dew/Dew New Terrain"{Properties{





		[Toggle(DEW_OCCLUSION_TEST)] _DoOcclusionTest ("Occlusion Test", Float) = 0
		[Toggle] _UseCameraRot ("Use Camera Rotation", Float) = 0
		[HDR] _L0Color0 ("Color 0", Color) = (0,0,0,1)
		[HDR] _L0Color1 ("Color 1", Color) = (1,1,1,1)
		_L0ColorSteps ("Steps", Float) = 6
		_L0MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L0Smoothness ("Smoothness", Range(0, 1)) = 0
		_L0Metallic ("Metallic", Range(0, 1)) = 0
		_L0Normal ("Normal", 2D) = "bump" {}
		_L0NormalScale ("Scale", Float) = 1
		_L0Noise ("Noise", 2D) = "grey" {}
		_L0NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L0Invert ("Invert", Float) = 0
		[Toggle] _L0Emissive ("Emissive", Float) = 0
		[HideInInspector] _L0NoiseWeight ("Noise Weight", Float) = 1
		[HideInInspector] _L0AngleWeight ("Angle Weight", Float) = 1
		[HideInInspector] _L0AlbedoWeight ("Albedo(R) Weight", Float) = 1
		[HideInInspector] _L0Threshold ("Threshold", Float) = 1
		[Toggle] _L1Enabled ("Enabled", Float) = 0
		[HDR] _L1Color0 ("Color 0", Color) = (0,1,0,1)
		[HDR] _L1Color1 ("Color 1", Color) = (0,1,1,1)
		_L1ColorSteps ("Steps", Float) = 6
		_L1MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L1Smoothness ("Smoothness", Range(0, 1)) = 0
		_L1Metallic ("Metallic", Range(0, 1)) = 0
		_L1Normal ("Normal", 2D) = "bump" {}
		_L1NormalScale ("Scale", Float) = 1
		_L1Noise ("Noise", 2D) = "grey" {}
		_L1NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L1Invert ("Invert", Float) = 0
		[Toggle] _L1Emissive ("Emissive", Float) = 0
		_L1NoiseWeight ("Noise Weight", Float) = 1
		_L1AngleWeight ("Angle Weight", Float) = 1
		_L1AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L1Threshold ("Threshold", Float) = 1
		[Toggle] _L2Enabled ("Enabled", Float) = 0
		[HDR] _L2Color0 ("Color 0", Color) = (0,0,1,1)
		[HDR] _L2Color1 ("Color 1", Color) = (1,1,0,1)
		_L2ColorSteps ("Steps", Float) = 6
		_L2MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L2Smoothness ("Smoothness", Range(0, 10)) = 0
		_L2Metallic ("Metallic", Range(0, 10)) = 0
		_L2Normal ("Normal", 2D) = "bump" {}
		_L2NormalScale ("Scale", Float) = 1
		_L2Noise ("Noise", 2D) = "grey" {}
		_L2NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L2Invert ("Invert", Float) = 0
		[Toggle] _L2Emissive ("Emissive", Float) = 0
		_L2NoiseWeight ("Noise Weight", Float) = 1
		_L2AngleWeight ("Angle Weight", Float) = 1
		_L2AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L2Threshold ("Threshold", Float) = 1
		[Toggle] _L3Enabled ("Enabled", Float) = 0
		[HDR] _L3Color0 ("Color 0", Color) = (1,0,0,1)
		[HDR] _L3Color1 ("Color 1", Color) = (1,0,1,1)
		_L3ColorSteps ("Steps", Float) = 6
		_L3MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L3Smoothness ("Smoothness", Range(0, 1)) = 0
		_L3Metallic ("Metallic", Range(0, 1)) = 0
		_L3Normal ("Normal", 2D) = "bump" {}
		_L3NormalScale ("Scale", Float) = 1
		_L3Noise ("Noise", 2D) = "grey" {}
		_L3NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L3Invert ("Invert", Float) = 0
		[Toggle] _L3Emissive ("Emissive", Float) = 0
		_L3NoiseWeight ("Noise Weight", Float) = 1
		_L3AngleWeight ("Angle Weight", Float) = 1
		_L3AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L3Threshold ("Threshold", Float) = 1
		[Toggle] _L4Enabled ("Enabled", Float) = 0
		[HDR] _L4Color0 ("Color 0", Color) = (1,0,0,1)
		[HDR] _L4Color1 ("Color 1", Color) = (1,0,1,1)
		_L4ColorSteps ("Steps", Float) = 6
		_L4MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L4Smoothness ("Smoothness", Range(0, 1)) = 0
		_L4Metallic ("Metallic", Range(0, 1)) = 0
		_L4Normal ("Normal", 2D) = "bump" {}
		_L4NormalScale ("Scale", Float) = 1
		_L4Noise ("Noise", 2D) = "grey" {}
		_L4NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L4Invert ("Invert", Float) = 0
		[Toggle] _L4Emissive ("Emissive", Float) = 0
		_L4NoiseWeight ("Noise Weight", Float) = 1
		_L4AngleWeight ("Angle Weight", Float) = 1
		_L4AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L4Threshold ("Threshold", Float) = 1
		[Toggle] _L5Enabled ("Enabled", Float) = 0
		[HDR] _L5Color0 ("Color 0", Color) = (1,0,0,1)
		[HDR] _L5Color1 ("Color 1", Color) = (1,0,1,1)
		_L5ColorSteps ("Steps", Float) = 6
		_L5MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L5Smoothness ("Smoothness", Range(0, 1)) = 0
		_L5Metallic ("Metallic", Range(0, 1)) = 0
		_L5Normal ("Normal", 2D) = "bump" {}
		_L5NormalScale ("Scale", Float) = 1
		_L5Noise ("Noise", 2D) = "grey" {}
		_L5NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L5Invert ("Invert", Float) = 0
		[Toggle] _L5Emissive ("Emissive", Float) = 0
		_L5NoiseWeight ("Noise Weight", Float) = 1
		_L5AngleWeight ("Angle Weight", Float) = 1
		_L5AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L5Threshold ("Threshold", Float) = 1
		[Toggle] _L6Enabled ("Enabled", Float) = 0
		[HDR] _L6Color0 ("Color 0", Color) = (1,0,0,1)
		[HDR] _L6Color1 ("Color 1", Color) = (1,0,1,1)
		_L6ColorSteps ("Steps", Float) = 6
		_L6MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L6Smoothness ("Smoothness", Range(0, 1)) = 0
		_L6Metallic ("Metallic", Range(0, 1)) = 0
		_L6Normal ("Normal", 2D) = "bump" {}
		_L6NormalScale ("Scale", Float) = 1
		_L6Noise ("Noise", 2D) = "grey" {}
		_L6NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L6Invert ("Invert", Float) = 0
		[Toggle] _L6Emissive ("Emissive", Float) = 0
		_L6NoiseWeight ("Noise Weight", Float) = 1
		_L6AngleWeight ("Angle Weight", Float) = 1
		_L6AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L6Threshold ("Threshold", Float) = 1
		[Toggle] _L7Enabled ("Enabled", Float) = 0
		[HDR] _L7Color0 ("Color 0", Color) = (1,0,0,1)
		[HDR] _L7Color1 ("Color 1", Color) = (1,0,1,1)
		_L7ColorSteps ("Steps", Float) = 6
		_L7MetallicSmoothnessMap ("Metallic(R) & Smoothness(A)", 2D) = "white" {}
		_L7Smoothness ("Smoothness", Range(0, 1)) = 0
		_L7Metallic ("Metallic", Range(0, 1)) = 0
		_L7Normal ("Normal", 2D) = "bump" {}
		_L7NormalScale ("Scale", Float) = 1
		_L7Noise ("Noise", 2D) = "grey" {}
		_L7NoiseScales ("Layer & Detail Scale", Vector) = (5,5,1,1)
		[Toggle] _L7Invert ("Invert", Float) = 0
		[Toggle] _L7Emissive ("Emissive", Float) = 0
		_L7NoiseWeight ("Noise Weight", Float) = 1
		_L7AngleWeight ("Angle Weight", Float) = 1
		_L7AlbedoWeight ("Albedo(R) Weight", Float) = 1
		_L7Threshold ("Threshold", Float) = 1
		[ToggleUI] [HideInInspector] _EnableHeightBlend ("EnableHeightBlend", Float) = 0
		_HeightTransition ("Height Transition", Range(0, 1)) = 0
		[HideInInspector] [PerRendererData] _NumLayersCount ("Total Layer Count", Float) = 1
		[HideInInspector] _Control ("Control (RGBA)", 2D) = "red" {}
		[HideInInspector] _Splat3 ("Layer 3 (A)", 2D) = "grey" {}
		[HideInInspector] _Splat2 ("Layer 2 (B)", 2D) = "grey" {}
		[HideInInspector] _Splat1 ("Layer 1 (G)", 2D) = "grey" {}
		[HideInInspector] _Splat0 ("Layer 0 (R)", 2D) = "grey" {}
		[HideInInspector] _Normal3 ("Normal 3 (A)", 2D) = "bump" {}
		[HideInInspector] _Normal2 ("Normal 2 (B)", 2D) = "bump" {}
		[HideInInspector] _Normal1 ("Normal 1 (G)", 2D) = "bump" {}
		[HideInInspector] _Normal0 ("Normal 0 (R)", 2D) = "bump" {}
		[HideInInspector] _Mask3 ("Mask 3 (A)", 2D) = "grey" {}
		[HideInInspector] _Mask2 ("Mask 2 (B)", 2D) = "grey" {}
		[HideInInspector] _Mask1 ("Mask 1 (G)", 2D) = "grey" {}
		[HideInInspector] _Mask0 ("Mask 0 (R)", 2D) = "grey" {}
		[HideInInspector] [Gamma] _Metallic0 ("Metallic 0", Range(0, 1)) = 0
		[HideInInspector] [Gamma] _Metallic1 ("Metallic 1", Range(0, 1)) = 0
		[HideInInspector] [Gamma] _Metallic2 ("Metallic 2", Range(0, 1)) = 0
		[HideInInspector] [Gamma] _Metallic3 ("Metallic 3", Range(0, 1)) = 0
		[HideInInspector] _Smoothness0 ("Smoothness 0", Range(0, 1)) = 0.5
		[HideInInspector] _Smoothness1 ("Smoothness 1", Range(0, 1)) = 0.5
		[HideInInspector] _Smoothness2 ("Smoothness 2", Range(0, 1)) = 0.5
		[HideInInspector] _Smoothness3 ("Smoothness 3", Range(0, 1)) = 0.5
		[HideInInspector] _MainTex ("BaseMap (RGB)", 2D) = "grey" {}
		[HideInInspector] _BaseColor ("Main Color", Color) = (1,1,1,1)
		[HideInInspector] _TerrainHolesTexture ("Holes Map (RGB)", 2D) = "white" {}
		[ToggleUI] _EnableInstancedPerPixelNormal ("Enable Instanced per-pixel normal", Float) = 1
	


		_DitherFade ("Dither Fade", Range(0, 1)) = 1
		[Toggle(DEW_FLOAT)] _DoFloat ("Enable Floating", Float) = 0
		_FloatSpeed ("Float Speed", Float) = 0.7
		_FloatMagnitude ("Float Magnitude", Float) = 0.5
		_FloatFrequencyX ("Float Frequency X", Float) = 0.03
		_FloatFrequencyZ ("Float Frequency Z", Float) = 0.08
		_WorkflowMode ("WorkflowMode", Float) = 1
		_BaseMap ("Albedo", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_MetallicGlossMap ("Metallic", 2D) = "white" {}
		_SpecColor ("Specular", Vector) = (0.2,0.2,0.2,1)
		_SpecGlossMap ("Specular", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Scale", Range(0.005, 0.08)) = 0.005
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Strength", Range(0, 1)) = 1
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		[HDR] _EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMapScale ("Scale", Range(0, 2)) = 1
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "linearGrey" {}
		_DetailNormalMapScale ("Scale", Range(0, 2)) = 1
		[Normal] _DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[HideInInspector] _ClearCoatMask ("_ClearCoatMask", Float) = 0
		[HideInInspector] _ClearCoatSmoothness ("_ClearCoatSmoothness", Float) = 0
		_Surface ("__surface", Float) = 0
		_Blend ("__blend", Float) = 0
		_Cull ("__cull", Float) = 2
		[ToggleUI] _AlphaClip ("__clip", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("__srcA", Float) = 1
		[HideInInspector] _DstBlendAlpha ("__dstA", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _AlphaToMask ("__alphaToMask", Float) = 0
		[HideInInspector] _AddPrecomputedVelocity ("_AddPrecomputedVelocity", Float) = 0
		[ToggleUI] _ReceiveShadows ("Receive Shadows", Float) = 1
		_QueueOffset ("Queue offset", Float) = 0
		[HideInInspector] _Color ("Base Color", Vector) = (1,1,1,1)
		[HideInInspector] _GlossMapScale ("Smoothness", Float) = 0
		[HideInInspector] _Glossiness ("Smoothness", Float) = 0
		[HideInInspector] _GlossyReflections ("EnvironmentReflections", Float) = 0
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}





_MZXTerrain("Terrain alphamap",Float)=1


}
// Reconstructed layer blending; original shader arithmetic was not exported.
// Surface layer composition corrected 2026-10-16.

SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass {Name "ForwardLit" Tags {"LightMode"="UniversalForwardOnly"} Cull [_Cull]
HLSLPROGRAM
#pragma target 4.5
#pragma vertex Vertex
#pragma fragment Fragment
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#pragma multi_compile_fog
#pragma multi_compile_instancing
#pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap
#pragma shader_feature_local _ALPHATEST_ON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Assets/MZX/Rendering/Shaders/OriginalDewLighting.hlsl"
// Original terrain DXBC shares all eight noise textures through inline s6, state 1.
// Fixed linear/repeat sampling preserves that contract and frees seven D3D11 sampler slots.
SAMPLER(sampler_MZXTerrainLinearRepeat);
TEXTURE2D(_L0MetallicSmoothnessMap);SAMPLER(sampler_L0MetallicSmoothnessMap);
TEXTURE2D(_L0Normal);SAMPLER(sampler_L0Normal);
TEXTURE2D(_L0Noise);
TEXTURE2D(_L1MetallicSmoothnessMap);SAMPLER(sampler_L1MetallicSmoothnessMap);
TEXTURE2D(_L1Normal);SAMPLER(sampler_L1Normal);
TEXTURE2D(_L1Noise);
TEXTURE2D(_L2MetallicSmoothnessMap);SAMPLER(sampler_L2MetallicSmoothnessMap);
TEXTURE2D(_L2Normal);SAMPLER(sampler_L2Normal);
TEXTURE2D(_L2Noise);
TEXTURE2D(_L3MetallicSmoothnessMap);SAMPLER(sampler_L3MetallicSmoothnessMap);
TEXTURE2D(_L3Normal);SAMPLER(sampler_L3Normal);
TEXTURE2D(_L3Noise);
TEXTURE2D(_L4MetallicSmoothnessMap);SAMPLER(sampler_L4MetallicSmoothnessMap);
TEXTURE2D(_L4Normal);SAMPLER(sampler_L4Normal);
TEXTURE2D(_L4Noise);
TEXTURE2D(_L5MetallicSmoothnessMap);SAMPLER(sampler_L5MetallicSmoothnessMap);
TEXTURE2D(_L5Normal);SAMPLER(sampler_L5Normal);
TEXTURE2D(_L5Noise);
TEXTURE2D(_L6MetallicSmoothnessMap);SAMPLER(sampler_L6MetallicSmoothnessMap);
TEXTURE2D(_L6Normal);SAMPLER(sampler_L6Normal);
TEXTURE2D(_L6Noise);
TEXTURE2D(_L7MetallicSmoothnessMap);SAMPLER(sampler_L7MetallicSmoothnessMap);
TEXTURE2D(_L7Normal);SAMPLER(sampler_L7Normal);
TEXTURE2D(_L7Noise);
TEXTURE2D(_Control);SAMPLER(sampler_Control);
TEXTURE2D(_Splat3);SAMPLER(sampler_Splat3);
TEXTURE2D(_Splat2);SAMPLER(sampler_Splat2);
TEXTURE2D(_Splat1);SAMPLER(sampler_Splat1);
TEXTURE2D(_Splat0);SAMPLER(sampler_Splat0);
TEXTURE2D(_Normal3);SAMPLER(sampler_Normal3);
TEXTURE2D(_Normal2);SAMPLER(sampler_Normal2);
TEXTURE2D(_Normal1);SAMPLER(sampler_Normal1);
TEXTURE2D(_Normal0);SAMPLER(sampler_Normal0);
TEXTURE2D(_Mask3);SAMPLER(sampler_Mask3);
TEXTURE2D(_Mask2);SAMPLER(sampler_Mask2);
TEXTURE2D(_Mask1);SAMPLER(sampler_Mask1);
TEXTURE2D(_Mask0);SAMPLER(sampler_Mask0);
TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
TEXTURE2D(_TerrainHolesTexture);SAMPLER(sampler_TerrainHolesTexture);
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
TEXTURE2D(_MetallicGlossMap);SAMPLER(sampler_MetallicGlossMap);
TEXTURE2D(_SpecGlossMap);SAMPLER(sampler_SpecGlossMap);
TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);
TEXTURE2D(_ParallaxMap);SAMPLER(sampler_ParallaxMap);
TEXTURE2D(_OcclusionMap);SAMPLER(sampler_OcclusionMap);
TEXTURE2D(_EmissionMap);SAMPLER(sampler_EmissionMap);
TEXTURE2D(_DetailMask);SAMPLER(sampler_DetailMask);
TEXTURE2D(_DetailAlbedoMap);SAMPLER(sampler_DetailAlbedoMap);
TEXTURE2D(_DetailNormalMap);SAMPLER(sampler_DetailNormalMap);
CBUFFER_START(UnityPerMaterial)
float _DoOcclusionTest;
float _UseCameraRot;
float4 _L0Color0;
float4 _L0Color1;
float _L0ColorSteps;
float4 _L0MetallicSmoothnessMap_ST;
float _L0Smoothness;
float _L0Metallic;
float4 _L0Normal_ST;
float _L0NormalScale;
float4 _L0Noise_ST;
float4 _L0NoiseScales;
float _L0Invert;
float _L0Emissive;
float _L0NoiseWeight;
float _L0AngleWeight;
float _L0AlbedoWeight;
float _L0Threshold;
float _L1Enabled;
float4 _L1Color0;
float4 _L1Color1;
float _L1ColorSteps;
float4 _L1MetallicSmoothnessMap_ST;
float _L1Smoothness;
float _L1Metallic;
float4 _L1Normal_ST;
float _L1NormalScale;
float4 _L1Noise_ST;
float4 _L1NoiseScales;
float _L1Invert;
float _L1Emissive;
float _L1NoiseWeight;
float _L1AngleWeight;
float _L1AlbedoWeight;
float _L1Threshold;
float _L2Enabled;
float4 _L2Color0;
float4 _L2Color1;
float _L2ColorSteps;
float4 _L2MetallicSmoothnessMap_ST;
float _L2Smoothness;
float _L2Metallic;
float4 _L2Normal_ST;
float _L2NormalScale;
float4 _L2Noise_ST;
float4 _L2NoiseScales;
float _L2Invert;
float _L2Emissive;
float _L2NoiseWeight;
float _L2AngleWeight;
float _L2AlbedoWeight;
float _L2Threshold;
float _L3Enabled;
float4 _L3Color0;
float4 _L3Color1;
float _L3ColorSteps;
float4 _L3MetallicSmoothnessMap_ST;
float _L3Smoothness;
float _L3Metallic;
float4 _L3Normal_ST;
float _L3NormalScale;
float4 _L3Noise_ST;
float4 _L3NoiseScales;
float _L3Invert;
float _L3Emissive;
float _L3NoiseWeight;
float _L3AngleWeight;
float _L3AlbedoWeight;
float _L3Threshold;
float _L4Enabled;
float4 _L4Color0;
float4 _L4Color1;
float _L4ColorSteps;
float4 _L4MetallicSmoothnessMap_ST;
float _L4Smoothness;
float _L4Metallic;
float4 _L4Normal_ST;
float _L4NormalScale;
float4 _L4Noise_ST;
float4 _L4NoiseScales;
float _L4Invert;
float _L4Emissive;
float _L4NoiseWeight;
float _L4AngleWeight;
float _L4AlbedoWeight;
float _L4Threshold;
float _L5Enabled;
float4 _L5Color0;
float4 _L5Color1;
float _L5ColorSteps;
float4 _L5MetallicSmoothnessMap_ST;
float _L5Smoothness;
float _L5Metallic;
float4 _L5Normal_ST;
float _L5NormalScale;
float4 _L5Noise_ST;
float4 _L5NoiseScales;
float _L5Invert;
float _L5Emissive;
float _L5NoiseWeight;
float _L5AngleWeight;
float _L5AlbedoWeight;
float _L5Threshold;
float _L6Enabled;
float4 _L6Color0;
float4 _L6Color1;
float _L6ColorSteps;
float4 _L6MetallicSmoothnessMap_ST;
float _L6Smoothness;
float _L6Metallic;
float4 _L6Normal_ST;
float _L6NormalScale;
float4 _L6Noise_ST;
float4 _L6NoiseScales;
float _L6Invert;
float _L6Emissive;
float _L6NoiseWeight;
float _L6AngleWeight;
float _L6AlbedoWeight;
float _L6Threshold;
float _L7Enabled;
float4 _L7Color0;
float4 _L7Color1;
float _L7ColorSteps;
float4 _L7MetallicSmoothnessMap_ST;
float _L7Smoothness;
float _L7Metallic;
float4 _L7Normal_ST;
float _L7NormalScale;
float4 _L7Noise_ST;
float4 _L7NoiseScales;
float _L7Invert;
float _L7Emissive;
float _L7NoiseWeight;
float _L7AngleWeight;
float _L7AlbedoWeight;
float _L7Threshold;
float _EnableHeightBlend;
float _HeightTransition;
float _NumLayersCount;
float4 _Control_ST;
float4 _Splat3_ST;
float4 _Splat2_ST;
float4 _Splat1_ST;
float4 _Splat0_ST;
float4 _Normal3_ST;
float4 _Normal2_ST;
float4 _Normal1_ST;
float4 _Normal0_ST;
float4 _Mask3_ST;
float4 _Mask2_ST;
float4 _Mask1_ST;
float4 _Mask0_ST;
float _Metallic0;
float _Metallic1;
float _Metallic2;
float _Metallic3;
float _Smoothness0;
float _Smoothness1;
float _Smoothness2;
float _Smoothness3;
float4 _MainTex_ST;
float4 _BaseColor;
float4 _TerrainHolesTexture_ST;
float _EnableInstancedPerPixelNormal;
float _DitherFade;
float _DoFloat;
float _FloatSpeed;
float _FloatMagnitude;
float _FloatFrequencyX;
float _FloatFrequencyZ;
float _WorkflowMode;
float4 _BaseMap_ST;
float _Cutoff;
float _Smoothness;
float _SmoothnessTextureChannel;
float _Metallic;
float4 _MetallicGlossMap_ST;
float4 _SpecColor;
float4 _SpecGlossMap_ST;
float _SpecularHighlights;
float _EnvironmentReflections;
float _BumpScale;
float4 _BumpMap_ST;
float _Parallax;
float4 _ParallaxMap_ST;
float _OcclusionStrength;
float4 _OcclusionMap_ST;
float4 _EmissionColor;
float4 _EmissionMap_ST;
float4 _DetailMask_ST;
float _DetailAlbedoMapScale;
float4 _DetailAlbedoMap_ST;
float _DetailNormalMapScale;
float4 _DetailNormalMap_ST;
float _ClearCoatMask;
float _ClearCoatSmoothness;
float _Surface;
float _Blend;
float _Cull;
float _AlphaClip;
float _SrcBlend;
float _DstBlend;
float _SrcBlendAlpha;
float _DstBlendAlpha;
float _ZWrite;
float _BlendModePreserveSpecular;
float _AlphaToMask;
float _AddPrecomputedVelocity;
float _ReceiveShadows;
float _QueueOffset;
float4 _Color;
float _GlossMapScale;
float _Glossiness;
float _GlossyReflections;
float _MZXTerrain;
CBUFFER_END


// Heightmap patch reconstruction uses the Unity URP14 TerrainLitInput contract.
#ifdef UNITY_INSTANCING_ENABLED
TEXTURE2D(_TerrainHeightmapTexture);
TEXTURE2D(_TerrainNormalmapTexture);
CBUFFER_START(_Terrain)
float4 _TerrainHeightmapRecipSize, _TerrainHeightmapScale;
CBUFFER_END
#endif
UNITY_INSTANCING_BUFFER_START(Terrain)
UNITY_DEFINE_INSTANCED_PROP(float4, _TerrainPatchInstanceData)
UNITY_INSTANCING_BUFFER_END(Terrain)
void MZXTerrainInstancing(inout float4 positionOS,inout float3 normalOS,inout float2 uv){
#ifdef UNITY_INSTANCING_ENABLED
 float4 patch=UNITY_ACCESS_INSTANCED_PROP(Terrain,_TerrainPatchInstanceData);
 float2 coordinates=(positionOS.xy+patch.xy)*patch.z;
 float height=UnpackHeightmap(_TerrainHeightmapTexture.Load(int3(coordinates,0)));
 positionOS.xz=coordinates*_TerrainHeightmapScale.xz;
 positionOS.y=height*_TerrainHeightmapScale.y;
 normalOS=_TerrainNormalmapTexture.Load(int3(coordinates,0)).rgb*2-1;
 uv=coordinates*_TerrainHeightmapRecipSize.zw;
#endif
}

struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Varyings {float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float2 uv:TEXCOORD2;float fog:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO};
Varyings Vertex(Attributes i){Varyings o;UNITY_SETUP_INSTANCE_ID(i);MZXTerrainInstancing(i.positionOS,i.normalOS,i.uv);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);o.normalWS=TransformObjectToWorldNormal(i.normalOS);o.uv=i.uv;o.fog=ComputeFogFactor(o.positionCS.z);return o;}
half4 Fragment(Varyings i):SV_Target{
#ifdef _ALPHATEST_ON
 clip(SAMPLE_TEXTURE2D(_TerrainHolesTexture,sampler_TerrainHolesTexture,i.uv).r-.0005);
#endif
 float3 n=normalize(i.normalWS);half4 base=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv*_BaseMap_ST.xy+_BaseMap_ST.zw)*_BaseColor;
 half4 control=SAMPLE_TEXTURE2D(_Control,sampler_Control,i.uv);
 // Procedural disabled layers must not receive terrain alphamap coverage.
 control*=half4(1,step(.5,_L1Enabled),step(.5,_L2Enabled),step(.5,_L3Enabled));
 float controlSum=dot(control,half4(1,1,1,1));
 control=controlSum>0.0001?control/controlSum:half4(1,0,0,0);
 half3 albedo=base.rgb;half3 emission=0;float3 normalTS=float3(0,0,1);half metallic=0;half smoothness=0;
float noise0=SAMPLE_TEXTURE2D(_L0Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L0NoiseScales.xy),float2(.001,.001)))*_L0Noise_ST.xy+_L0Noise_ST.zw).r;
 noise0=lerp(noise0,1-noise0,_L0Invert);
 float shade0=floor(saturate(noise0)*max(1,_L0ColorSteps))/max(1,_L0ColorSteps);
 half3 color0=lerp(_L0Color0.rgb,_L0Color1.rgb,shade0);
 float weight0=1;
weight0=lerp(weight0,control[0],_MZXTerrain);
albedo=color0*lerp(1,weight0,_MZXTerrain);
float3 ln0=UnpackNormalScale(SAMPLE_TEXTURE2D(_L0Normal,sampler_L0Normal,i.positionWS.xz*_L0Normal_ST.xy+_L0Normal_ST.zw),_L0NormalScale);
 half4 ms0=SAMPLE_TEXTURE2D(_L0MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L0MetallicSmoothnessMap_ST.xy+_L0MetallicSmoothnessMap_ST.zw);
 half lm0=saturate(ms0.r*_L0Metallic);half ls0=saturate(ms0.a*_L0Smoothness);
 normalTS=ln0*weight0;emission=color0*_L0Emissive*weight0;metallic=lm0*weight0;smoothness=ls0*weight0;
if (_L1Enabled>.5 || _MZXTerrain>.5) {
float noise1=SAMPLE_TEXTURE2D(_L1Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L1NoiseScales.xy),float2(.001,.001)))*_L1Noise_ST.xy+_L1Noise_ST.zw).r;
 noise1=lerp(noise1,1-noise1,_L1Invert);
 float shade1=floor(saturate(noise1)*max(1,_L1ColorSteps))/max(1,_L1ColorSteps);
 half3 color1=lerp(_L1Color0.rgb,_L1Color1.rgb,shade1);
 float weight1=_L1Enabled*smoothstep(_L1Threshold-.05,_L1Threshold+.05,noise1*_L1NoiseWeight+(1-n.y)*_L1AngleWeight+base.r*_L1AlbedoWeight);
weight1=lerp(weight1,control[1],_MZXTerrain);
albedo=_MZXTerrain>.5?albedo+color1*weight1:lerp(albedo,color1,saturate(weight1));
float3 ln1=UnpackNormalScale(SAMPLE_TEXTURE2D(_L1Normal,sampler_L0Normal,i.positionWS.xz*_L1Normal_ST.xy+_L1Normal_ST.zw),_L1NormalScale);
 half4 ms1=SAMPLE_TEXTURE2D(_L1MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L1MetallicSmoothnessMap_ST.xy+_L1MetallicSmoothnessMap_ST.zw);
 half lm1=saturate(ms1.r*_L1Metallic);half ls1=saturate(ms1.a*_L1Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln1*weight1;emission+=color1*_L1Emissive*weight1;metallic+=lm1*weight1;smoothness+=ls1*weight1;}
 else{float w=saturate(weight1);normalTS=lerp(normalTS,ln1,w);emission=lerp(emission,color1*_L1Emissive,w);metallic=lerp(metallic,lm1,w);smoothness=lerp(smoothness,ls1,w);}
}
if (_L2Enabled>.5 || _MZXTerrain>.5) {
float noise2=SAMPLE_TEXTURE2D(_L2Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L2NoiseScales.xy),float2(.001,.001)))*_L2Noise_ST.xy+_L2Noise_ST.zw).r;
 noise2=lerp(noise2,1-noise2,_L2Invert);
 float shade2=floor(saturate(noise2)*max(1,_L2ColorSteps))/max(1,_L2ColorSteps);
 half3 color2=lerp(_L2Color0.rgb,_L2Color1.rgb,shade2);
 float weight2=_L2Enabled*smoothstep(_L2Threshold-.05,_L2Threshold+.05,noise2*_L2NoiseWeight+(1-n.y)*_L2AngleWeight+base.r*_L2AlbedoWeight);
weight2=lerp(weight2,control[2],_MZXTerrain);
albedo=_MZXTerrain>.5?albedo+color2*weight2:lerp(albedo,color2,saturate(weight2));
float3 ln2=UnpackNormalScale(SAMPLE_TEXTURE2D(_L2Normal,sampler_L0Normal,i.positionWS.xz*_L2Normal_ST.xy+_L2Normal_ST.zw),_L2NormalScale);
 half4 ms2=SAMPLE_TEXTURE2D(_L2MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L2MetallicSmoothnessMap_ST.xy+_L2MetallicSmoothnessMap_ST.zw);
 half lm2=saturate(ms2.r*_L2Metallic);half ls2=saturate(ms2.a*_L2Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln2*weight2;emission+=color2*_L2Emissive*weight2;metallic+=lm2*weight2;smoothness+=ls2*weight2;}
 else{float w=saturate(weight2);normalTS=lerp(normalTS,ln2,w);emission=lerp(emission,color2*_L2Emissive,w);metallic=lerp(metallic,lm2,w);smoothness=lerp(smoothness,ls2,w);}
}
if (_L3Enabled>.5 || _MZXTerrain>.5) {
float noise3=SAMPLE_TEXTURE2D(_L3Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L3NoiseScales.xy),float2(.001,.001)))*_L3Noise_ST.xy+_L3Noise_ST.zw).r;
 noise3=lerp(noise3,1-noise3,_L3Invert);
 float shade3=floor(saturate(noise3)*max(1,_L3ColorSteps))/max(1,_L3ColorSteps);
 half3 color3=lerp(_L3Color0.rgb,_L3Color1.rgb,shade3);
 float weight3=_L3Enabled*smoothstep(_L3Threshold-.05,_L3Threshold+.05,noise3*_L3NoiseWeight+(1-n.y)*_L3AngleWeight+base.r*_L3AlbedoWeight);
weight3=lerp(weight3,control[3],_MZXTerrain);
albedo=_MZXTerrain>.5?albedo+color3*weight3:lerp(albedo,color3,saturate(weight3));
float3 ln3=UnpackNormalScale(SAMPLE_TEXTURE2D(_L3Normal,sampler_L0Normal,i.positionWS.xz*_L3Normal_ST.xy+_L3Normal_ST.zw),_L3NormalScale);
 half4 ms3=SAMPLE_TEXTURE2D(_L3MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L3MetallicSmoothnessMap_ST.xy+_L3MetallicSmoothnessMap_ST.zw);
 half lm3=saturate(ms3.r*_L3Metallic);half ls3=saturate(ms3.a*_L3Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln3*weight3;emission+=color3*_L3Emissive*weight3;metallic+=lm3*weight3;smoothness+=ls3*weight3;}
 else{float w=saturate(weight3);normalTS=lerp(normalTS,ln3,w);emission=lerp(emission,color3*_L3Emissive,w);metallic=lerp(metallic,lm3,w);smoothness=lerp(smoothness,ls3,w);}
}
if (_L4Enabled>.5) {
float noise4=SAMPLE_TEXTURE2D(_L4Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L4NoiseScales.xy),float2(.001,.001)))*_L4Noise_ST.xy+_L4Noise_ST.zw).r;
 noise4=lerp(noise4,1-noise4,_L4Invert);
 float shade4=floor(saturate(noise4)*max(1,_L4ColorSteps))/max(1,_L4ColorSteps);
 half3 color4=lerp(_L4Color0.rgb,_L4Color1.rgb,shade4);
 float weight4=_L4Enabled*smoothstep(_L4Threshold-.05,_L4Threshold+.05,noise4*_L4NoiseWeight+(1-n.y)*_L4AngleWeight+base.r*_L4AlbedoWeight);
albedo=_MZXTerrain>.5?albedo+color4*weight4:lerp(albedo,color4,saturate(weight4));
float3 ln4=UnpackNormalScale(SAMPLE_TEXTURE2D(_L4Normal,sampler_L0Normal,i.positionWS.xz*_L4Normal_ST.xy+_L4Normal_ST.zw),_L4NormalScale);
 half4 ms4=SAMPLE_TEXTURE2D(_L4MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L4MetallicSmoothnessMap_ST.xy+_L4MetallicSmoothnessMap_ST.zw);
 half lm4=saturate(ms4.r*_L4Metallic);half ls4=saturate(ms4.a*_L4Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln4*weight4;emission+=color4*_L4Emissive*weight4;metallic+=lm4*weight4;smoothness+=ls4*weight4;}
 else{float w=saturate(weight4);normalTS=lerp(normalTS,ln4,w);emission=lerp(emission,color4*_L4Emissive,w);metallic=lerp(metallic,lm4,w);smoothness=lerp(smoothness,ls4,w);}
}
if (_L5Enabled>.5) {
float noise5=SAMPLE_TEXTURE2D(_L5Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L5NoiseScales.xy),float2(.001,.001)))*_L5Noise_ST.xy+_L5Noise_ST.zw).r;
 noise5=lerp(noise5,1-noise5,_L5Invert);
 float shade5=floor(saturate(noise5)*max(1,_L5ColorSteps))/max(1,_L5ColorSteps);
 half3 color5=lerp(_L5Color0.rgb,_L5Color1.rgb,shade5);
 float weight5=_L5Enabled*smoothstep(_L5Threshold-.05,_L5Threshold+.05,noise5*_L5NoiseWeight+(1-n.y)*_L5AngleWeight+base.r*_L5AlbedoWeight);
albedo=_MZXTerrain>.5?albedo+color5*weight5:lerp(albedo,color5,saturate(weight5));
float3 ln5=UnpackNormalScale(SAMPLE_TEXTURE2D(_L5Normal,sampler_L0Normal,i.positionWS.xz*_L5Normal_ST.xy+_L5Normal_ST.zw),_L5NormalScale);
 half4 ms5=SAMPLE_TEXTURE2D(_L5MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L5MetallicSmoothnessMap_ST.xy+_L5MetallicSmoothnessMap_ST.zw);
 half lm5=saturate(ms5.r*_L5Metallic);half ls5=saturate(ms5.a*_L5Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln5*weight5;emission+=color5*_L5Emissive*weight5;metallic+=lm5*weight5;smoothness+=ls5*weight5;}
 else{float w=saturate(weight5);normalTS=lerp(normalTS,ln5,w);emission=lerp(emission,color5*_L5Emissive,w);metallic=lerp(metallic,lm5,w);smoothness=lerp(smoothness,ls5,w);}
}
if (_L6Enabled>.5) {
float noise6=SAMPLE_TEXTURE2D(_L6Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L6NoiseScales.xy),float2(.001,.001)))*_L6Noise_ST.xy+_L6Noise_ST.zw).r;
 noise6=lerp(noise6,1-noise6,_L6Invert);
 float shade6=floor(saturate(noise6)*max(1,_L6ColorSteps))/max(1,_L6ColorSteps);
 half3 color6=lerp(_L6Color0.rgb,_L6Color1.rgb,shade6);
 float weight6=_L6Enabled*smoothstep(_L6Threshold-.05,_L6Threshold+.05,noise6*_L6NoiseWeight+(1-n.y)*_L6AngleWeight+base.r*_L6AlbedoWeight);
albedo=_MZXTerrain>.5?albedo+color6*weight6:lerp(albedo,color6,saturate(weight6));
float3 ln6=UnpackNormalScale(SAMPLE_TEXTURE2D(_L6Normal,sampler_L0Normal,i.positionWS.xz*_L6Normal_ST.xy+_L6Normal_ST.zw),_L6NormalScale);
 half4 ms6=SAMPLE_TEXTURE2D(_L6MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L6MetallicSmoothnessMap_ST.xy+_L6MetallicSmoothnessMap_ST.zw);
 half lm6=saturate(ms6.r*_L6Metallic);half ls6=saturate(ms6.a*_L6Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln6*weight6;emission+=color6*_L6Emissive*weight6;metallic+=lm6*weight6;smoothness+=ls6*weight6;}
 else{float w=saturate(weight6);normalTS=lerp(normalTS,ln6,w);emission=lerp(emission,color6*_L6Emissive,w);metallic=lerp(metallic,lm6,w);smoothness=lerp(smoothness,ls6,w);}
}
if (_L7Enabled>.5) {
float noise7=SAMPLE_TEXTURE2D(_L7Noise,sampler_MZXTerrainLinearRepeat,(i.positionWS.xz/max(abs(_L7NoiseScales.xy),float2(.001,.001)))*_L7Noise_ST.xy+_L7Noise_ST.zw).r;
 noise7=lerp(noise7,1-noise7,_L7Invert);
 float shade7=floor(saturate(noise7)*max(1,_L7ColorSteps))/max(1,_L7ColorSteps);
 half3 color7=lerp(_L7Color0.rgb,_L7Color1.rgb,shade7);
 float weight7=_L7Enabled*smoothstep(_L7Threshold-.05,_L7Threshold+.05,noise7*_L7NoiseWeight+(1-n.y)*_L7AngleWeight+base.r*_L7AlbedoWeight);
albedo=_MZXTerrain>.5?albedo+color7*weight7:lerp(albedo,color7,saturate(weight7));
float3 ln7=UnpackNormalScale(SAMPLE_TEXTURE2D(_L7Normal,sampler_L0Normal,i.positionWS.xz*_L7Normal_ST.xy+_L7Normal_ST.zw),_L7NormalScale);
 half4 ms7=SAMPLE_TEXTURE2D(_L7MetallicSmoothnessMap,sampler_L0MetallicSmoothnessMap,i.positionWS.xz*_L7MetallicSmoothnessMap_ST.xy+_L7MetallicSmoothnessMap_ST.zw);
 half lm7=saturate(ms7.r*_L7Metallic);half ls7=saturate(ms7.a*_L7Smoothness);
 if(_MZXTerrain>.5){normalTS+=ln7*weight7;emission+=color7*_L7Emissive*weight7;metallic+=lm7*weight7;smoothness+=ls7*weight7;}
 else{float w=saturate(weight7);normalTS=lerp(normalTS,ln7,w);emission=lerp(emission,color7*_L7Emissive,w);metallic=lerp(metallic,lm7,w);smoothness=lerp(smoothness,ls7,w);}
}

 normalTS=normalize(normalTS);float3 tangent=abs(n.y)<.999?normalize(cross(float3(0,1,0),n)):float3(1,0,0);float3 bitangent=normalize(cross(n,tangent));n=normalize(tangent*normalTS.x+bitangent*normalTS.y+n*normalTS.z);
 InputData input=(InputData)0;input.positionWS=i.positionWS;input.normalWS=n;input.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.positionWS);input.shadowCoord=TransformWorldToShadowCoord(i.positionWS);input.bakedGI=SampleSH(n);input.fogCoord=i.fog;input.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS);input.shadowMask=half4(1,1,1,1);
 SurfaceData surface=(SurfaceData)0;surface.albedo=albedo;surface.alpha=1;surface.metallic=saturate(metallic);surface.specular=half3(.04,.04,.04);surface.smoothness=saturate(smoothness);surface.normalTS=normalTS;surface.occlusion=1;surface.emission=emission;
 half4 color=MZXDewUniversalFragmentPBR(input,surface);return half4(MixFog(color.rgb,i.fog),1);
}
ENDHLSL
}
UsePass "Universal Render Pipeline/Terrain/Lit/ShadowCaster"
UsePass "Universal Render Pipeline/Terrain/Lit/DepthOnly"
UsePass "Universal Render Pipeline/Terrain/Lit/DepthNormals"
}

}