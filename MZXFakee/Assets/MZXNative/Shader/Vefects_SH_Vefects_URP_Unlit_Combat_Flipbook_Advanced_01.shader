Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Unlit_Combat_Flipbook_Advanced_01" {
	Properties {
		[Space(33)] [Header(Flipbook Frames)] [Space(13)] _FlipbookX ("Flipbook X", Float) = 4
		_FlipbookY ("Flipbook Y", Float) = 4
		[Space(33)] [Header(Mask Texture)] [Space(13)] _MaskTexture ("Mask Texture", 2D) = "white" {}
		_MaskUVScale ("Mask UV Scale", Vector) = (1,1,0,0)
		_MaskUVPan ("Mask UV Pan", Vector) = (0,0,0,0)
		[HDR] _R ("R", Vector) = (1,0.9719134,0.5896226,0)
		[HDR] _G ("G", Vector) = (1,0.7230805,0.25,0)
		[HDR] _B ("B", Vector) = (0.5943396,0.259371,0.09812209,0)
		[HDR] _Outline ("Outline", Vector) = (0.2169811,0.03320287,0.02354041,0)
		_FlatColor ("Flat Color", Range(0, 1)) = 0
		_Emissive ("Emissive", Float) = 1
		[Space(33)] [Header(Alpha Texture)] [Space(13)] _AlphaTexture ("Alpha Texture", 2D) = "white" {}
		_AlphaGlow ("Alpha Glow", Float) = 0
		[Space(33)] [Header(Erosion Noise)] [Space(13)] _ErosionNoise ("Erosion Noise", 2D) = "white" {}
		_ErosionNoiseUVScaleOverall ("Erosion Noise UV Scale Overall", Float) = 1
		_ErosionNoiseUVPan ("Erosion Noise UV Pan", Vector) = (0,0,0,0)
		_ErosionIntensity ("Erosion Intensity", Float) = 0
		_ErosionSmoothness ("Erosion Smoothness", Float) = 1
		_DepthFade ("Depth Fade", Float) = 0.1
		[Space(33)] [Header(Distortion)] [Space(13)] _DistortionTexture ("Distortion Texture", 2D) = "white" {}
		_DistortionLerp ("Distortion Lerp", Range(0, 0.1)) = 0
		_DistortionUVScale ("Distortion UV Scale", Vector) = (1,1,0,0)
		_DistortionUVPan ("Distortion UV Pan", Vector) = (0.1,-0.2,0,0)
		[Space(33)] [Header(Pixelate)] [Space(13)] [Toggle( _PIXELATE_ON )] _Pixelate ("Pixelate", Float) = 0
		_PixelsMultiplier ("Pixels Multiplier", Float) = 1
		_PixelsX ("Pixels X", Float) = 32
		_PixelsY ("Pixels Y", Float) = 32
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