Shader "MZX Native Pending/Vefects_SH_Vefects_VFX_Fresnel_Newest" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_Noise_Color_Texture ("Noise_Color_Texture", 2D) = "white" {}
		_Noise_01_Texture ("Noise_01_Texture", 2D) = "white" {}
		_TextureSample0 ("Texture Sample 0", 2D) = "white" {}
		_Noise_02_Texture ("Noise_02_Texture", 2D) = "white" {}
		_NoiseDistortion_Texture ("NoiseDistortion_Texture", 2D) = "white" {}
		_NoiseColor_Scale ("NoiseColor_Scale", Vector) = (1,1,0,0)
		_Noise_01_Scale ("Noise_01_Scale", Vector) = (0.8,0.8,0,0)
		_Noise_02_Scale ("Noise_02_Scale", Vector) = (1,1,0,0)
		_NoiseDistortion_Scale ("NoiseDistortion_Scale", Vector) = (1,1,0,0)
		_Noise_01_Speed ("Noise_01_Speed", Vector) = (0.5,0.5,0,0)
		_NoiseColor_Speed ("NoiseColor_Speed", Vector) = (0,0,0,0)
		_Noise_02_Speed ("Noise_02_Speed", Vector) = (-0.2,0.4,0,0)
		_NoiseColor_Power ("NoiseColor_Power", Float) = 1
		_Vector0 ("Vector 0", Vector) = (1,1,0,0)
		_NoiseColor_Intensity ("NoiseColor_Intensity", Float) = 1
		_Mask_Offset ("Mask_Offset", Vector) = (0,0,0,0)
		_NoiseDistortion_Speed ("NoiseDistortion_Speed", Vector) = (0.2,0.25,0,0)
		_NoiseDistortion_Intensity ("NoiseDistortion_Intensity", Float) = 1
		_Opacity_Boost ("Opacity_Boost", Float) = 10
		_Mask_Multiply ("Mask_Multiply", Float) = 1
		_Opacity_Power ("Opacity_Power", Float) = 1
		_Fresnel_Scale ("Fresnel_Scale", Float) = 1
		_Fresnel_Power ("Fresnel_Power", Float) = 5
		_Color_2 ("Color_2", Vector) = (1,1,1,0)
		_Color_1 ("Color_1", Vector) = (1,1,1,0)
		_Mask_Power ("Mask_Power", Float) = 1
		_Opacity_DepthFade_Intensity ("Opacity_DepthFade_Intensity", Float) = 1
		_DepthFade_Distance ("DepthFade_Distance", Float) = 1
		_DistortionMask ("DistortionMask", Float) = 0
		_Global_Speed ("Global_Speed", Float) = 1
		_Dissolve ("Dissolve", Float) = 0
		_Emissive_Intensity ("Emissive_Intensity", Float) = 1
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
		[ToggleOff] [HideInInspector] _ReceiveShadows ("Receive Shadows", Float) = 1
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