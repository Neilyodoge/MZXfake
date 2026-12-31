Shader "MZX Native Pending/sh_vefects_urp_vfx_character_showoff" {
	Properties {
		[HideInInspector] _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_BaseColor ("Base Color", Vector) = (1,1,1,0)
		_EdgesColor ("Edges Color", Vector) = (1,1,1,0)
		_EmissionIntensity ("Emission Intensity", Float) = 1
		_Smoothness ("Smoothness", Float) = 0
		_Specular ("Specular", Float) = 0
		_EdgesPower ("Edges Power", Float) = 1
		_EdgesMultiply ("Edges Multiply", Float) = 1
		_EdgesBias ("Edges Bias", Float) = 0
		_BaseColorEdgesLerp ("Base Color Edges Lerp", Float) = 0
		_WorldNoiseTiling ("World Noise Tiling", Vector) = (1,1,0,0)
		_WorldNoiseSpeed ("World Noise Speed", Vector) = (0,0,0,0)
		_NoiseEdgesTexture ("Noise Edges Texture", 2D) = "white" {}
		_NoiseDepth ("Noise Depth", Float) = 0
		[ToggleOff(_SPECULARHIGHLIGHTS_OFF)] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[HideInInspector] _AlphaClip ("__clip", Float) = 0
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
	//CustomEditor "UnityEditor.ShaderGraphLitGUI"
}