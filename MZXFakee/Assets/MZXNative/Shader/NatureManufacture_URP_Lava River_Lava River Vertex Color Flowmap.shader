Shader "MZX Native Pending/NatureManufacture_URP_Lava River_Lava River Vertex Color Flowmap" {
	Properties {
		_GlobalTiling ("Global Tiling", Range(0.001, 100)) = 1
		[ToggleUI] _UVVDirection1UDirection0 ("UV Direction - V(T) U(F)", Float) = 1
		_ColdLavaMainSpeed ("Cold Lava Main Speed", Vector) = (-0.3,0.3,0,0)
		_MediumLavaMainSpeed ("Medium Lava Main Speed", Vector) = (-0.3,0.3,0,0)
		_HotLavaMainSpeed ("Hot Lava Main Speed", Vector) = (-0.3,0.3,0,0)
		[NoScaleOffset] _ColdLavaAlbedo_SM ("Cold Lava Albedo_SM", 2D) = "white" {}
		_ColdLavaAlbedoColor ("Cold Lava Albedo Color", Vector) = (1,1,1,0)
		_ColdLavaAlbedoColorMultiply ("Cold Lava Albedo Color Multiply ", Float) = 1
		_ColdLavaTiling ("Cold Lava Tiling", Vector) = (1,1,0,0)
		_ColdLavaSmoothness ("Cold Lava Smoothness", Range(0, 1)) = 1
		[NoScaleOffset] [Normal] _ColdLavaNormal ("Cold Lava Normal", 2D) = "bump" {}
		_ColdLavaNormalScale ("Cold Lava Normal Scale", Float) = 1
		[NoScaleOffset] _ColdLavaMT_AO_H_EM ("Cold Lava MT_AO_H_EM", 2D) = "black" {}
		_ColdLavaMetalic ("Cold Lava Metalic", Range(0, 1)) = 1
		_ColdLavaAO ("Cold Lava AO", Range(0, 1)) = 1
		_ColdLavaTessScale ("Cold Lava Tess Scale", Float) = 0.05
		_MediumLavaAngle ("Medium Lava Angle", Range(0.001, 90)) = 4
		_MediumLavaAngleFalloff ("Medium Lava Angle Falloff", Range(0, 80)) = 0.7
		_MediumLavaHeightBlendTreshold ("Medium Lava Height Blend Treshold", Range(0, 10)) = 3.76
		_MediumLavaHeightBlendStrenght ("Medium Lava Height Blend Strenght", Range(0, 20)) = 2.75
		[NoScaleOffset] _MediumLavaAlbedo_SM ("Medium Lava Albedo_SM", 2D) = "white" {}
		_MediumLavaAlbedoColor ("Medium Lava Albedo Color", Vector) = (1,1,1,0)
		_MediumLavaAlbedoColorMultiply ("Medium Lava Albedo Color Multiply ", Float) = 1
		_MediumLavaTiling ("Medium Lava Tiling", Vector) = (2,2,0,0)
		_MediumLavaSmoothness ("Medium Lava Smoothness", Range(0, 1)) = 1
		[NoScaleOffset] [Normal] _MediumLavaNormal ("Medium Lava Normal", 2D) = "bump" {}
		_MediumLavaNormalScale ("Medium Lava Normal Scale", Float) = 1
		[NoScaleOffset] _MediumLavaMT_AO_H_EM ("Medium Lava MT_AO_H_EM", 2D) = "black" {}
		_MediumLavaMetallic ("Medium Lava Metallic", Range(0, 1)) = 1
		_MediumLavaAO ("Medium Lava AO", Range(0, 1)) = 1
		_MediumLavaTessScale ("Medium Lava Tess Scale", Float) = 0.15
		_HotLavaAngle ("Hot Lava Angle", Range(0.001, 90)) = 9.8
		_HotLavaAngleFalloff ("Hot Lava Angle Falloff", Range(0, 80)) = 1.5
		_HotLavaHeightBlendTreshold ("Hot Lava Height Blend Treshold", Range(0, 10)) = 3.09
		_HotLavaHeightBlendStrenght ("Hot Lava Height Blend Strenght", Range(0, 20)) = 2.37
		[NoScaleOffset] _HotLavaAlbedo_SM ("Hot Lava Albedo_SM", 2D) = "white" {}
		_HotLavaAlbedoColor ("Hot Lava Albedo Color", Vector) = (1,1,1,0)
		_HotLavaAlbedoColorMultiply ("Hot Lava Albedo Color Multiply ", Float) = 1
		_HotLavaTiling ("Hot Lava Tiling", Vector) = (1,1,0,0)
		_HotLavaSmoothness ("Hot Lava Smoothness", Range(0, 1)) = 1
		[NoScaleOffset] [Normal] _HotLavaNormal ("Hot Lava Normal", 2D) = "bump" {}
		_HotLavaNormalScale ("Hot Lava Normal Scale", Float) = 1
		[NoScaleOffset] _HotLavaMT_AO_H_EM ("Hot Lava MT_AO_H_EM", 2D) = "black" {}
		_HotLavaMetallic ("Hot Lava Metallic", Range(0, 1)) = 1
		_HotLavaAO ("Hot Lava AO", Range(0, 1)) = 1
		_HotLavaTessScale ("Hot Lava Tess Scale", Float) = 0.3
		_ColdLavaFlowUVRefresSpeed ("Cold Lava Flow UV Refresh Speed", Range(0, 1)) = 0.1
		_MediumLavaFlowUVRefreshSpeed ("Medium Lava Flow UV Refresh Speed", Range(0, 1)) = 0.1
		_HotLavaFlowUVRefreshSpeed ("Hot Lava Flow UV Refresh Speed", Range(0, 1)) = 0.1
		_EmissionColor ("Emission Color", Vector) = (1,0.1862055,0,0)
		_ColdLavaEmissionMaskIntensivity ("Cold Lava Emission Mask Intensivity", Range(0, 100)) = 1.9
		_ColdLavaEmissionMaskTreshold ("Cold Lava Emission Mask Treshold", Float) = 2.55
		_MediumLavaEmissionMaskIntesivity ("Medium Lava Emission Mask Intesivity", Range(0, 100)) = 3.8
		_MediumLavaEmissionMaskTreshold ("Medium Lava Emission Mask Treshold", Float) = 3.15
		_HotLavaEmissionMaskIntensivity ("Hot Lava Emission Mask Intensivity", Range(0, 100)) = 2
		_HotLavaEmissionMaskTreshold ("Hot Lava Emission Mask Treshold", Float) = 9.52
		_RimColor ("Rim Color", Vector) = (1,0,0,0)
		_RimLightPower ("Rim Light Power", Float) = 4
		[NoScaleOffset] _Noise ("Noise", 2D) = "white" {}
		_NoiseTiling ("Noise Tiling", Vector) = (1,1,0,0)
		_NoiseSpeed ("Noise Speed", Vector) = (0.5,0.5,0,0)
		_ColdLavaNoisePower ("Cold Lava Noise Power", Range(0, 10)) = 6.45
		_MediumLavaNoisePower ("Medium Lava Noise Power", Range(0, 10)) = 2.47
		_HotLavaNoisePower ("Hot Lava Noise Power", Range(0, 10)) = 5.48
		_VCColdLavaHeightBlendStrenght ("VC Cold Lava Height Blend Strenght", Range(0, 10)) = 10
		_VCMediumLavaHeightBlendStrenght ("VC Medium Lava Height Blend Strenght", Range(0, 10)) = 10
		_VCHotLavaHeightBlendStrenght ("VC Hot Lava Height Blend Strenght", Range(0, 10)) = 10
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
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}