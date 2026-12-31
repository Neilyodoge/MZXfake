Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_Props" {
	Properties {
		[NoScaleOffset] _AlbedoDecalMask ("AlbedoDecalMask", 2D) = "white" {}
		_AlbedoColorTint ("Albedo Color Tint", Vector) = (1,1,1,1)
		_AlbedoDecalColor ("Albedo Decal Color", Vector) = (1,0,0,1)
		_AlbedoDecalNegate ("Albedo Decal Negate", Range(0, 1)) = 0
		[NoScaleOffset] [Normal] _Normal ("Normal", 2D) = "bump" {}
		[NoScaleOffset] _MetallicSmoothness ("MetallicSmoothness", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 1
		[NoScaleOffset] _Emission ("Emission", 2D) = "white" {}
		_EmissionColor ("Emission Color", Vector) = (0,0,0,0)
		_EmissionPower ("Emission Power", Range(0, 60)) = 0
		_RimEmissionNormal ("Rim Emission Normal", Range(0, 1)) = 1
		_RimEmissionColor ("Rim Emission Color", Vector) = (1,0,0,1)
		_RimEmissionExp ("Rim Emission Exp", Range(0.1, 10)) = 3
		_RimEmissionPower ("Rim Emission Power", Range(0, 60)) = 6
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DissolveTextureScaleU ("Dissolve Texture Scale U", Float) = 1
		_DissolveTextureScaleV ("Dissolve Texture Scale V", Float) = 1
		[ToggleUI] _DISSOLVETEXTUREFLIP ("Dissolve Texture Flip", Float) = 0
		[NoScaleOffset] _DissolveDirectionMask ("Dissolve Direction Mask", 2D) = "black" {}
		[ToggleUI] _DISSOLVEDIRECTIONMASKFLIP ("Dissolve Direction Mask Flip", Float) = 0
		_DissolveDirectionScale ("Dissolve Direction Scale", Range(0, 4)) = 1
		_DissolveEmissionOffset ("Dissolve Emission Offset", Float) = 0
		_DissolveEmissionColor ("Dissolve Emission Color", Vector) = (1,0,0,1)
		_DissolveEmissionPower ("Dissolve Emission Power", Range(0, 80)) = 1
		_DissolveEmissionRemapMax ("Dissolve Emission Remap Max", Range(0, 1)) = 0.25
		_DissolveEmissionExp ("Dissolve Emission Exp", Range(0.2, 8)) = 1
		[ToggleUI] _DISSOLVEMANUALCONTROL ("Dissolve Manual Control", Float) = 0
		_DissolveManualProgress ("Dissolve Manual Progress", Range(-2, 2)) = 0
		[ToggleUI] _EMISSIONVSCONTROLENABLED ("Emission VS Control Enabled", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[Toggle] _RIMEMISSIONENABLED ("Rim Emission Enabled", Float) = 0
		[Toggle] _RIMEMISSIONAFFECTSMASK ("Rim Emission Affects Mask", Float) = 0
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