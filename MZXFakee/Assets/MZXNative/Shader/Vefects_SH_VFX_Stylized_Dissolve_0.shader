Shader "MZX Native Pending/Vefects_SH_VFX_Stylized_Dissolve_0" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[Space(33)] [Header(Main Texture)] [Space(13)] _Texture ("Texture", 2D) = "white" {}
		_TextureChannel ("Texture Channel", Vector) = (0,1,0,0)
		_TextureRotation ("Texture Rotation", Float) = 0
		_TexturePanSpeed ("Texture Pan Speed", Vector) = (0,0,0,0)
		[Space(33)] [Header(Color Texture)] [Space(13)] _ColorTexture ("Color Texture", 2D) = "white" {}
		_ColorRotation ("Color Rotation", Float) = 0
		[Space(33)] [Header(Gradient Shape)] [Space(13)] _GradientShape ("Gradient Shape", 2D) = "white" {}
		_GradientShapeChannel ("Gradient Shape Channel", Vector) = (0,1,0,0)
		_GradientShapeRotation ("Gradient Shape Rotation", Float) = 0
		[Space(33)] [Header(Gradient Map)] [Space(13)] _GradientMap ("Gradient Map", 2D) = "white" {}
		_GradientMapDisplacement ("Gradient Map Displacement", Float) = 0.1
		_InvertGradient ("Invert Gradient", Float) = 0
		[Space(33)] [Header(Distortion)] [Space(13)] _DistortionMask ("Distortion Mask", 2D) = "white" {}
		_DistortionMaskChannel ("Distortion Mask Channel", Vector) = (0,1,0,0)
		_DistortionMaskRotation ("Distortion Mask Rotation", Float) = 0
		_DistortionMaskPanSpeed ("Distortion Mask Pan Speed", Vector) = (0,0,0,0)
		_DistortionIntensity ("Distortion Intensity", Float) = 0
		[Space(33)] [Header(Dissolve)] [Space(13)] _DissolveMask ("Dissolve Mask", 2D) = "white" {}
		_DissolveMaskChannel ("Dissolve Mask Channel", Vector) = (0,1,0,0)
		_DissolveMaskRotation ("Dissolve Mask Rotation", Float) = 0
		_DissolveMaskPanSpeed ("Dissolve Mask Pan Speed", Vector) = (0,0,0,0)
		_DissolveMaskInvert ("Dissolve Mask Invert", Range(0, 1)) = 0
		_DissolveOffset ("Dissolve Offset", Float) = 0
		[Space(33)] [Header(Properties)] [Space(13)] _EmissionIntensity ("Emission Intensity", Float) = 1
		_CoreColor ("Core Color", Vector) = (1,1,1,0)
		_DifferentCoreColor ("Different Core Color", Float) = 0
		_CorePower ("Core Power", Float) = 1
		_CoreIntensity ("Core Intensity", Float) = 0
		_GlowIntensity ("Glow Intensity", Float) = 1
		_AlphaBoldness ("Alpha Boldness", Float) = 1
		[Toggle( _CUSTOMPANSWITCH_ON )] _CustomPanSwitch ("CustomPanSwitch", Float) = 0
		[Toggle( _MESHVERTEXCOLOR_ON )] _MeshVertexColor ("MeshVertexColor", Float) = 0
		[Toggle( _STEP_ON )] _Step ("Step", Float) = 0
		_ValueStep ("Value Step", Float) = 0
		_ValueStepAdd ("Value Step Add", Float) = 0.1
		[Space(33)] [Header(Depth Fade)] [Space(13)] [Toggle( _USEDEPTHFADE_ON )] _UseDepthFade ("Use Depth Fade", Float) = 0
		_DepthFadeIntensity ("Depth Fade Intensity", Float) = 0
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