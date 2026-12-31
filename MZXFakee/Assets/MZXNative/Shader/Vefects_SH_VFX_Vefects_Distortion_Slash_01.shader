Shader "MZX Native Pending/Vefects_SH_VFX_Vefects_Distortion_Slash_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		[Space(33)] [Header(Cookie Cutter)] [Space(13)] _CookieCutter ("Cookie Cutter", 2D) = "white" {}
		_CutoutMaskSelector ("Cutout Mask Selector", Vector) = (0,1,0,0)
		[Space(33)] [Header(Cutout)] [Space(13)] _Cutout ("Cutout", 2D) = "white" {}
		_CutoutErosion ("Cutout Erosion", Float) = 0
		_CutoutErosionSmoothness ("Cutout Erosion Smoothness", Float) = 0.05
		_CutoutRotation ("Cutout Rotation", Float) = 0
		_CutoutOffset ("Cutout Offset", Vector) = (0,0,0,0)
		[Space(33)] [Header(Distortion Noise)] [Space(13)] _DistortionNoise ("Distortion Noise", 2D) = "white" {}
		_DistortionNoiseSelector ("Distortion Noise Selector", Vector) = (0,1,0,0)
		_DistUVS ("Dist UV S", Vector) = (1,1,0,0)
		_DistUVP ("Dist UV P", Vector) = (0,0,0,0)
		_DistortionLerp ("Distortion Lerp", Float) = 1
		[Space(33)] [Header(Distortion Dist Noise)] [Space(13)] _DistortionDist ("Distortion Dist", 2D) = "white" {}
		_DistortionDistSelector ("Distortion Dist Selector", Vector) = (0,1,0,0)
		_DistDistUVS ("Dist Dist UV S", Vector) = (1,1,0,0)
		_DistDistUVP ("Dist Dist UV P", Vector) = (0,0,0,0)
		_DistortionDistLerp ("Distortion Dist Lerp", Float) = 0.1
		[Space(33)] [Header(AR)] [Space(13)] _Cull ("Cull", Float) = 0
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