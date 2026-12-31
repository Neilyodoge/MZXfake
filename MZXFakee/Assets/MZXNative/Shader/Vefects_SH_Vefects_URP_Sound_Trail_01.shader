Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Sound_Trail_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_IsAdd ("Is Add", Float) = 0
		_EmissionOverall ("Emission Overall", Float) = 1
		_EmissionParticleColor ("Emission Particle Color", Float) = 1
		_EmissionLUT ("Emission LUT", Float) = 1
		[Space(33)] [Header(Main Texture)] [Space(13)] _MainTexture ("Main Texture", 2D) = "white" {}
		_MainTextureUVScale ("Main Texture UV Scale", Vector) = (5,1,0,0)
		_MainTextureUVPanSpeed ("Main Texture UV Pan Speed", Vector) = (0,0,0,0)
		_ErosionSmoothness ("Erosion Smoothness", Float) = 1
		[Space(33)] [Header(Distortion)] [Space(13)] _DistortionNoise ("Distortion Noise", 2D) = "white" {}
		_DistortionNoiseTextureSelector ("Distortion Noise Texture Selector", Vector) = (0,1,0,0)
		_DistortionNoiseUVScale ("Distortion Noise UV Scale", Vector) = (1,1,0,0)
		_DistortionNoiseUVPanSpeed ("Distortion Noise UV Pan Speed", Vector) = (0.05,-0.2,0,0)
		_DistortionIntensity ("Distortion Intensity", Float) = 0.03
		[Space(33)] [Header(LUT)] [Space(13)] _LUT ("LUT", 2D) = "white" {}
		_LUTAmplitude ("LUT Amplitude", Float) = 3
		_LUTOffset ("LUT Offset", Float) = 0
		_LUTPanSpeed ("LUT Pan Speed", Float) = 0.3
		[Space(33)] [Header(WPO)] [Space(13)] _WPONoise ("WPO Noise", 2D) = "white" {}
		_WPONoiseTextureSelector ("WPO Noise Texture Selector", Vector) = (0,1,0,0)
		_WPONoiseUVScale ("WPO Noise UV Scale", Vector) = (1,1,0,0)
		_WPONoiseUVPanSpeed ("WPO Noise UV Pan Speed", Vector) = (0.05,-0.2,0,0)
		_WPOIntensity ("WPO Intensity", Float) = 1
		[Space(33)] [Header(AR)] [Space(13)] _Cull ("Cull", Float) = 2
		_Src ("Src", Float) = 5
		_Dst ("Dst", Float) = 10
		_ZWrite ("ZWrite", Float) = 0
		_ZTest ("ZTest", Float) = 2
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