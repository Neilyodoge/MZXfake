Shader "MZX Native Pending/Shader Graphs_Patricles Additive_0" {
	Properties {
		[HDR] _TintColor ("TintColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _MainTex ("MainTex", 2D) = "white" {}
		[NoScaleOffset] _MaskTex ("MaskTex", 2D) = "white" {}
		_MainTex_Offset ("MainTex_Offset", Vector) = (1,1,0,0)
		_MaskTex_Offset ("MaskTex_Offset", Vector) = (1,1,0,0)
		[NoScaleOffset] _WaveTex ("WaveTex", 2D) = "white" {}
		_Wave_Offset ("Wave_Offset", Vector) = (1,1,0,0)
		_Wave_Value ("Wave_Value", Float) = 0
		[HDR] _DissolveColor ("DissolveColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _DissolveTex ("DissolveTex", 2D) = "white" {}
		_Dissolve_Offset ("Dissolve_Offset", Vector) = (1,1,0,0)
		_Dissolve_Side ("Dissolve_Side", Float) = 0
		[NoScaleOffset] _VertexAinTex ("VertexAinTex", 2D) = "white" {}
		_VertexAinTex_Offset ("VertexAinTex_Offset", Vector) = (1,1,0,0)
		_VertexAin_Value ("VertexAin Value", Float) = 0
		_MaskWave_Value ("MaskWave_Value", Float) = 0
		_MainTex_Rotation ("MainTex_Rotation", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[KeywordEnum(A, B, C)] MAINTEX_OFFSET_MODE ("MainTex_Offset Mode", Float) = 0
		[KeywordEnum(A, B, C)] VERTEXAIN_OFFSET_MODE ("VertexAin_Offset Mode", Float) = 0
		[KeywordEnum(A, B, C)] DISSOLVE_OFFSET_MODE ("Dissolve_Offset Mode", Float) = 0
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
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy);
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}