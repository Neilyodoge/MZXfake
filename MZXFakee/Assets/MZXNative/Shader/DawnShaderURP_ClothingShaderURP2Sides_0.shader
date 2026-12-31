Shader "MZX Native Pending/DawnShaderURP_ClothingShaderURP2Sides_0" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		[ASEBegin] _DitherBoosts ("Dither Boosts", Range(0, 100)) = 45
		_OpacityBoots ("Opacity Boots", Range(0, 4)) = 0.5
		_Dirt ("Dirt", 2D) = "white" {}
		_DirtBoots ("Dirt Boots", Range(0, 2)) = 0
		_AO ("AO", 2D) = "white" {}
		_Normal ("Normal", 2D) = "bump" {}
		_Mask ("Mask", 2D) = "white" {}
		_Metallic ("Metallic", 2D) = "white" {}
		_MetallicBoots01 ("Metallic Boots 01", Range(0, 4)) = 0
		_MetallicBoots02 ("Metallic Boots 02", Range(0, 4)) = 1
		_MetallicBoots03 ("Metallic Boots 03", Range(0, 4)) = 0
		_MetallicBoots04 ("Metallic Boots 04", Range(0, 4)) = 1
		_Roughness ("Roughness", 2D) = "white" {}
		_RoughnessBoost01 ("Roughness Boost 01", Range(0, 4)) = 1
		_RoughnessBoost02 ("Roughness Boost 02", Range(0, 4)) = 1
		_RoughnessBoost03 ("Roughness Boost 03", Range(0, 4)) = 1
		_RoughnessBoost04 ("Roughness Boost 04", Range(0, 4)) = 1
		_BC ("Base Color", 2D) = "white" {}
		_BlendColor01 ("Blend Color 01", Vector) = (1,1,1,0)
		_BlendColorPower01 ("Blend Color Power 01", Range(0, 1)) = 0
		_BlendColor02 ("Blend Color 02", Vector) = (1,1,1,0)
		_BlendColorPower02 ("Blend Color Power 02", Range(0, 1)) = 0
		_BlendColor03 ("Blend Color 03", Vector) = (1,1,1,0)
		_BlendColorPower03 ("Blend Color Power 03", Range(0, 1)) = 0
		_BlendColor04 ("Blend Color 04", Vector) = (1,1,1,0)
		_BlendColorPower04 ("Blend Color Power 04", Range(0, 1)) = 0
		[Toggle(_BLENDTEXTUREMODE_ON)] _BlendTextureMode ("Blend Texture Mode", Float) = 0
		[Toggle(_BLENDTEXTURE01_ON)] _BlendTexture01 ("Blend Texture 01", Float) = 0
		[Toggle(_BLENDTEXTURE02_ON)] _BlendTexture02 ("Blend Texture 02", Float) = 0
		[Toggle(_BLENDTEXTURE03_ON)] _BlendTexture03 ("Blend Texture 03", Float) = 0
		[Toggle(_BLENDTEXTURE04_ON)] _BlendTexture04 ("Blend Texture 04", Float) = 0
		_Texture01 ("Texture 01", 2D) = "white" {}
		_Texture02 ("Texture 02", 2D) = "white" {}
		_Texture03 ("Texture 03", 2D) = "white" {}
		_Texture04 ("Texture 04", 2D) = "white" {}
		_EmissiveMask1 ("Emissive Mask", 2D) = "white" {}
		_EmissiveColor2 ("Emissive Color 01", Vector) = (0,0,0,0)
		_EmissiveBoots2 ("Emissive Boots 1", Float) = 0
		_EmissiveColor3 ("Emissive Color 02", Vector) = (0,0,0,0)
		_EmissiveBoots3 ("Emissive Boots 2", Float) = 0
		_EmissiveColor4 ("Emissive Color 03", Vector) = (0,0,0,0)
		_EmissiveBoots4 ("Emissive Boots 3", Float) = 0
		_EmissiveColor5 ("Emissive Color 04", Vector) = (0,0,0,0)
		_EmissiveBoots5 ("Emissive Boots 4", Float) = 0
		_EmissivePannerMap1 ("Emissive Panner Map", 2D) = "white" {}
		_EmissivePannerTilling1 ("Emissive Panner Tilling", Float) = 1
		[ASEEnd] _PannerProperty1 ("Panner Property", Vector) = (0,0,0,0)
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[ToggleOff] [HideInInspector] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] [HideInInspector] _EnvironmentReflections ("Environment Reflections", Float) = 1
		[ToggleOff] [HideInInspector] _ReceiveShadows ("Receive Shadows", Float) = 1
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/InternalErrorShader"
	//CustomEditor "UnityEditor.ShaderGraphLitGUI"
}