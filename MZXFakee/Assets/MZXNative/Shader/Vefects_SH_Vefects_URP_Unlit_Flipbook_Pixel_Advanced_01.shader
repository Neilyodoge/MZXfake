Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Unlit_Flipbook_Pixel_Advanced_01" {
	Properties {
		_Emissive ("Emissive", Float) = 1
		_FlipbookX ("Flipbook X", Float) = 7
		_FlipbookY ("Flipbook Y", Float) = 1
		[Space(13)] [Header(Main Texture)] [Space(13)] _MainTexture ("Main Texture", 2D) = "white" {}
		[HDR] _R ("R", Vector) = (1,0.9719134,0.5896226,0)
		[HDR] _G ("G", Vector) = (1,0.7230805,0.25,0)
		[HDR] _B ("B", Vector) = (0.5943396,0.259371,0.09812209,0)
		[HDR] _Outline ("Outline", Vector) = (0.2169811,0.03320287,0.02354041,0)
		_FlatColor ("Flat Color", Range(0, 1)) = 0
		_UVS ("UV S", Vector) = (1,1,0,0)
		_UVP ("UV P", Vector) = (0,0,0,0)
		[Space(13)] [Header(DisolveMapping)] [Space(13)] _disolveMap ("disolveMap", 2D) = "white" {}
		_DissolveMapScale ("Dissolve Map Scale", Float) = 1
		[Space(13)] [Header(Distortion)] [Space(13)] _DistortionTexture ("Distortion Texture", 2D) = "white" {}
		_DistortionLerp ("Distortion Lerp", Range(0, 0.1)) = 0
		_UVDS ("UV D S", Vector) = (1,1,0,0)
		_UVDP ("UV D P", Vector) = (0.1,-0.2,0,0)
		[Space(33)] [Header(Pixelate)] [Space(13)] [Toggle( _PIXELATE_ON )] _Pixelate ("Pixelate", Float) = 0
		_PixelsMultiplier ("Pixels Multiplier", Float) = 1
		_PixelsX ("Pixels X", Float) = 32
		_PixelsY ("Pixels Y", Float) = 32
		[Space(13)] [Header(AR)] [Space(13)] _Cull ("Cull", Float) = 2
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