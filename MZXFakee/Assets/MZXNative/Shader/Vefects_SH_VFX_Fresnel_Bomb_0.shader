Shader "MZX Native Pending/Vefects_SH_VFX_Fresnel_Bomb_0" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[Space(33)] [Header(Dissolve)] [Space(13)] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DissolveUVScale ("Dissolve UV Scale", Vector) = (1,1,0,0)
		_DissolveUVSpeed ("Dissolve UV Speed", Vector) = (0,0.3,0,0)
		_DissolveInvert ("Dissolve Invert", Range(0, 1)) = 0
		_DissolveEro ("Dissolve Ero", Float) = 0
		_ColorIn ("Color In", Vector) = (1,1,1,0)
		_ColorExt ("Color Ext", Vector) = (0,0.6901961,1,0)
		_FrBias1 ("Fr Bias", Float) = 0
		_FrScale1 ("Fr Scale", Float) = 1
		_FrColorScale ("Fr Color Scale", Float) = 1
		_FrColorBias ("Fr Color Bias", Float) = 0
		_FrPower1 ("Fr Power", Float) = 1
		_FrColorPower ("Fr Color Power", Float) = 1
		_CorePower ("Core Power", Float) = 1
		_CoreIntensity ("Core Intensity", Float) = 0.6
		_GlowIntensity ("Glow Intensity", Float) = 1
		_AddDiss ("Add Diss", Float) = -0.690476
		_CoreColorDifferent ("Core Color Different", Float) = 0.5
		_Brightness ("Brightness", Float) = 1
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