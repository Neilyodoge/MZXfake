Shader "MZX Native Pending/Shader Graphs_ErebosMapLitShader" {
	Properties {
		[NoScaleOffset] _Base_Map ("Base Map", 2D) = "white" {}
		[NoScaleOffset] _Emission_Map ("Emission Map", 2D) = "white" {}
		[NoScaleOffset] _Stripe_Mask_Map ("Stripe Mask Map", 2D) = "white" {}
		[NoScaleOffset] _Dot_Mask_Map ("Dot Mask Map", 2D) = "white" {}
		_pulseSpeed ("pulseSpeed", Float) = 1
		_distortionSpeed ("distortionSpeed", Float) = 0
		_distortionScale ("distortionScale", Float) = 0
		_distortionStrength ("distortionStrength", Float) = 0
		[NoScaleOffset] [Normal] _Normal_Map ("Normal Map", 2D) = "bump" {}
		_Metallic_Map ("Metallic Map", Range(0, 1)) = 0
		_Smoothness_Map ("Smoothness Map", Range(0, 1)) = 0
		_Normal_Intensity ("Normal Intensity", Float) = 1
		_Base_Color ("Base Color", Vector) = (1,1,1,1)
		_StripeEmission_Intensity ("StripeEmission Intensity", Range(0, 10)) = 1
		_DotEmission_Intensity ("DotEmission Intensity", Range(0, 10)) = 1
		_StripeDistortionSpeed ("StripeDistortionSpeed", Float) = 0
		_StripeDistortionScale ("StripeDistortionScale", Float) = 0
		_StripeDistortionStrength ("StripeDistortionStrength", Float) = 0
		_NormalDistortionStrength ("NormalDistortionStrength", Float) = 0
		_NormalDistortionScale ("NormalDistortionScale", Float) = 0
		_NormalDistortionSpeed ("NormalDistortionSpeed", Float) = 0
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