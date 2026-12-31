Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Coaster_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_Emission ("Emission", Float) = 1
		_IsAdd ("Is Add", Float) = 0
		_ErosionSmoothness ("Erosion Smoothness", Float) = 1
		_ParticleColorLUT ("Particle Color / LUT", Float) = 1
		[Space(33)] [Header(Main Texture)] [Space(13)] _MainTexture ("Main Texture", 2D) = "white" {}
		_MainTextureSelector ("Main Texture Selector", Vector) = (1,0,0,0)
		_MainTextureUVScale ("Main Texture UV Scale", Vector) = (1,1,0,0)
		[Space(33)] [Header(LUT)] [Space(13)] _LUT ("LUT", 2D) = "white" {}
		_LUTAmplitude ("LUT Amplitude", Float) = 1
		_LUTOffset ("LUT Offset", Float) = 0
		_LUTPanSpeed ("LUT Pan Speed", Float) = 0
		_LUTErosionSmoothness ("LUT Erosion Smoothness", Float) = 1
		[Space(33)] [Header(Distortion Texture)] [Space(13)] _DistortionTexture ("Distortion Texture", 2D) = "white" {}
		_DistortionUVScale ("Distortion UV Scale", Vector) = (1,1,0,0)
		_DistortionUVPanSpeed ("Distortion UV Pan Speed", Vector) = (-0.02,0.5,0,0)
		_DistortionAmount ("Distortion Amount", Float) = 0.1
		[Space(33)] [Header(Cutout Mask)] [Space(33)] _CutoutMask ("Cutout Mask", 2D) = "white" {}
		_CutoutMaskErosion ("Cutout Mask Erosion", Float) = 0
		_CutoutMaskErosionSmoothness ("Cutout Mask Erosion Smoothness", Float) = 0.2
		[Space(33)] [Header(Fresnel Opacity Edges)] [Space(13)] _FresnelScale ("Fresnel Scale", Float) = 1
		_FresnelPower ("Fresnel Power", Float) = 1
		_FresnelBias ("Fresnel Bias", Float) = 0
		_FrenselErosion ("Frensel Erosion", Float) = 0
		_FrenselErosionSmoothstep ("Frensel Erosion Smoothstep", Float) = 1
		[Space(33)] [Header(AR)] [Space(13)] _Cull ("Cull", Float) = 2
		_Src ("Src", Float) = 5
		_Dst ("Dst", Float) = 10
		_ZWrite ("ZWrite", Float) = 0
		_ZTest ("ZTest", Float) = 2
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[ToggleOff] [HideInInspector] _ReceiveShadows ("Receive Shadows", Float) = 0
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
	//CustomEditor "UnityEditor.ShaderGraphUnlitGUI"
}