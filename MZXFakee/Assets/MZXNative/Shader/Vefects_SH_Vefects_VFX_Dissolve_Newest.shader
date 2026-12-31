Shader "MZX Native Pending/Vefects_SH_Vefects_VFX_Dissolve_Newest" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_IsAdd ("Is Add", Float) = 0
		_CameraOffset ("Camera Offset", Float) = 0
		_Color ("Color", Vector) = (1,1,1,0)
		_Emissive ("Emissive", Float) = 1
		_GlobalSpeed ("Global Speed", Float) = 1
		_Dissolve ("Dissolve", Float) = 0
		_OpacityBoost ("Opacity Boost", Float) = 5
		_DepthFade ("Depth Fade", Float) = 1
		[Space(33)] [Header(Noise 01)] [Space(13)] _Noise01Texture ("Noise 01 Texture", 2D) = "white" {}
		_Noise01UVScale ("Noise 01 UV Scale", Vector) = (0.8,0.8,0,0)
		_Noise01PanSpeed ("Noise 01 Pan Speed", Vector) = (0.5,0.5,0,0)
		[Space(33)] [Header(Noise 02)] [Space(13)] _Noise02Texture ("Noise 02 Texture", 2D) = "white" {}
		_Noise02UVScale ("Noise 02 UV Scale", Vector) = (1,1,0,0)
		_Noise02PanSpeed ("Noise 02 Pan Speed", Vector) = (-0.2,0.4,0,0)
		_NoisesPower ("Noises Power", Float) = 1
		_NoisesMultiply ("Noises Multiply", Float) = 1
		[Space(33)] [Header(Mask)] [Space(13)] _MaskTexture ("Mask Texture", 2D) = "white" {}
		_MaskUVScale ("Mask UV Scale", Vector) = (1,1,0,0)
		_MaskUVOffset ("Mask UV Offset", Vector) = (0,0,0,0)
		_MasksSpeed ("Masks Speed", Float) = 0
		_MaskPower ("Mask Power", Float) = 1
		_MaskMultiply ("Mask Multiply", Float) = 1
		_MaskDistortion ("Mask Distortion", Float) = 0
		[Space(33)] [Header(Mask Move)] [Space(13)] _MaskMoveTexture ("Mask Move Texture", 2D) = "white" {}
		_MaskMoveUVScale ("Mask Move UV Scale", Vector) = (1,1,0,0)
		_MaskMovePower ("Mask Move Power", Float) = 1
		_MaskMoveMultiply ("Mask Move Multiply", Float) = 1
		[Space(33)] [Header(Noise Distortion)] [Space(13)] _DistortionTexture ("Distortion Texture", 2D) = "white" {}
		_DistortionUVScale ("Distortion UV Scale", Vector) = (1,1,0,0)
		_DistortionPanSpeed ("Distortion Pan Speed", Vector) = (0.2,0.25,0,0)
		_DistortionMultiply ("Distortion Multiply", Float) = 1
		_IsFresnel ("Is Fresnel", Float) = 0
		_IsFresnelInverted ("Is Fresnel Inverted", Float) = 0
		_FresnelScale ("Fresnel Scale", Float) = 1
		_FresnelPower ("Fresnel Power", Float) = 1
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
		Tags { "RenderType"="Opaque" }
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraphUnlitGUI"
}