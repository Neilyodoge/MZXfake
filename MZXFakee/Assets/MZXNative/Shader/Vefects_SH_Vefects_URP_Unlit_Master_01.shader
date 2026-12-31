Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Unlit_Master_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_TexturesMultiplySoftLight ("Textures Multiply / Soft Light", Float) = 0
		_MaskMultiplySubtract ("Mask Multiply / Subtract", Float) = 0
		_ParticleColorLUT ("Particle Color / LUT", Float) = 0
		_BlendWithSecondaryTexture ("Blend With Secondary Texture", Float) = 0
		[Space(33)] [Header(Noise)] [Space(13)] _NoiseTexture ("Noise Texture", 2D) = "white" {}
		_NoiseTextureSelector ("Noise Texture Selector", Vector) = (0,1,0,0)
		_NoiseUVScale ("Noise UV Scale", Vector) = (0.3,1,0,0)
		_NoiseUVSpeed ("Noise UV Speed", Vector) = (0,0,0,0)
		[Space(33)] [Header(Secondary Noise)] [Space(13)] _SecondaryNoiseTexture ("Secondary Noise Texture", 2D) = "white" {}
		_SecondaryNoiseTextureSelector ("Secondary Noise Texture Selector", Vector) = (0,1,0,0)
		_SecondaryNoiseUVScale ("Secondary Noise UV Scale", Vector) = (0.3,1,0,0)
		_SecondaryNoiseUVSpeed ("Secondary Noise UV Speed", Vector) = (0,0,0,0)
		_ErosionSmoothness ("Erosion Smoothness", Float) = 1
		_Emission ("Emission", Float) = 1
		_DepthFade ("Depth Fade", Float) = 1
		[Space(33)] [Header(Distortion)] [Space(13)] _DistortionNoise ("Distortion Noise", 2D) = "white" {}
		_DistortionNoiseTextureSelector ("Distortion Noise Texture Selector", Vector) = (0,1,0,0)
		_DistortionIntensity1 ("Distortion Intensity", Float) = 0.1
		_DistortionNoiseUVScale ("Distortion Noise UV Scale", Vector) = (1,1,0,0)
		_DistortionNoiseUVPanSpeed ("Distortion Noise UV Pan Speed", Vector) = (0.05,-0.2,0,0)
		[Space(33)] [Header(Cutout)] [Space(13)] _CutoutTexture ("Cutout Texture", 2D) = "white" {}
		_CutoutTextureSelector ("Cutout Texture Selector", Vector) = (0,1,0,0)
		_CutoutErosion ("Cutout Erosion", Float) = 0
		_CutoutErosionSmoothness ("Cutout Erosion Smoothness", Float) = 1
		_CutoutMaskStrength ("Cutout Mask Strength", Float) = 1
		_FresnelErosion ("Fresnel Erosion", Float) = 0.1
		_FresnelErosionSmoothness ("Fresnel Erosion Smoothness", Float) = 0.3
		_FresnelFade ("Fresnel Fade", Float) = 0
		[Space(33)] [Header(LUT)] [Space(13)] _LUT ("LUT", 2D) = "white" {}
		_LUTAmplitude ("LUT Amplitude", Float) = 1
		_LUTOffset ("LUT Offset", Float) = 0
		_LUTPanSpeed ("LUT Pan Speed", Float) = 0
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