Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Area_Indicator_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_DepthFade ("Depth Fade", Float) = 0
		_Emission ("Emission", Float) = 1
		_IsAdd ("Is Add", Float) = 0
		_ErosionSmoothness ("Erosion Smoothness", Float) = 0.777
		[Space(33)] [Header(Texture 01)] [Space(13)] _Texture01 ("Texture 01", 2D) = "white" {}
		_Texture01Selector ("Texture 01 Selector", Vector) = (1,0,0,0)
		_Texture01UVScale ("Texture 01 UV Scale", Vector) = (1,1,0,0)
		_Texture01UVPanSpeed ("Texture 01 UV Pan Speed", Vector) = (0,0,0,0)
		[Space(33)] [Header(Texture 02)] [Space(13)] _Texture02 ("Texture 02", 2D) = "white" {}
		_Texture02Selector ("Texture 02 Selector", Vector) = (0,1,0,0)
		_Texture02UVScale ("Texture 02 UV Scale", Vector) = (1,1,0,0)
		_Texture02UVPanSpeed ("Texture 02 UV Pan Speed", Vector) = (0,0,0,0)
		[Space(33)] [Header(LUT)] [Space(13)] _LUT ("LUT", 2D) = "white" {}
		_LUTAmplitude ("LUT Amplitude", Float) = 1
		_LUTOffset ("LUT Offset", Float) = 0
		_LUTPanSpeed ("LUT Pan Speed", Float) = 0
		_LUTErosionSmoothness ("LUT Erosion Smoothness", Float) = 0.777
		[Space(33)] [Header(Distortion Texture)] [Space(13)] _DistortionTexture ("Distortion Texture", 2D) = "white" {}
		_DistortionUVScale ("Distortion UV Scale", Vector) = (1,1,0,0)
		_DistortionUVPanSpeed ("Distortion UV Pan Speed", Vector) = (-0.005,0.03,0,0)
		_DistortionAmount ("Distortion Amount", Float) = 0.3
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