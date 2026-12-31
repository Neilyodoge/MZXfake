Shader "MZX Native Pending/Vefects_SH_VFX_Vefects_Piercing_URP_New" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		_Color_1 ("Color 01", Vector) = (1,0,0.6261435,0)
		_Color_2 ("Color 02", Vector) = (0.06587124,0,1,0)
		[Space(33)] [Header(Emissive Noise)] [Space(13)] _Emissive_Noise_Texture ("Emissive Noise Texture", 2D) = "white" {}
		_Texture0 ("Emissive Noise Mask Texture", 2D) = "white" {}
		_EmissiveDissolve_Scale ("Emissive Noise Scale", Vector) = (1,1,0,0)
		_EmissiveDissolve_Speed ("Emissive Noise Speed", Vector) = (1,1,0,0)
		_Emissive_Color ("Emissive Color", Vector) = (1,0,0.6261435,0)
		_Emissive_Intensity ("Emissive Intensity", Float) = 3
		[Space(33)] [Header(Piercing Texture)] [Space(13)] _Piercing_Texture ("Piercing Texture", 2D) = "white" {}
		_TextureSample1 ("Piercing Noises Texture", 2D) = "white" {}
		_Piercing_Noise_Scale ("Piercing Noise Scale", Vector) = (1,1,0,0)
		_Piercing_Noise_Speed ("Piercing Noise Speed", Vector) = (-1,0.5,0,0)
		_Piercing_Noise_Intesnity ("Piercing Noise Intensity", Float) = 3
		[Space(33)] [Header(Distortion Noise)] [Space(13)] _Distortion_Noise_Texture ("Distortion Noise Texture", 2D) = "white" {}
		_Distortion_Noise_Scale ("Distortion Noise Scale", Vector) = (1,1,0,0)
		_Distortion_Noise_Speed ("Distortion Noise Speed", Vector) = (1,1,0,0)
		_Distortion_Intensity ("Distortion Intensity", Float) = 1
		_Distortion_Mask ("Distortion Mask", 2D) = "white" {}
		[Space(33)] [Header(Color Noise Texture)] [Space(13)] _Color_Noise_Texture ("Color Noise Texture", 2D) = "white" {}
		_ColorNoise_Scale ("Color Noise Scale", Vector) = (1,1,0,0)
		_ColorNoise_Speed ("Color Noise Speed", Vector) = (1,1,0,0)
		_Color_Boost ("Color Boost", Float) = 1
		[Space(33)] [Header(Opacity Mask)] [Space(13)] _Texture1 ("Opacity Mask Texture", 2D) = "white" {}
		_Opacity_Boost ("Opacity Boost", Float) = 1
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