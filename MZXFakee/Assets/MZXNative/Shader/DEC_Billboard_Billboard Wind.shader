Shader "MZX Native Pending/DEC_Billboard_Billboard Wind" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		[ASEBegin] [Header(DEBUG SETTINGS)] [Enum(Off,0,On,1)] _ZWriteMode ("ZWrite Mode", Float) = 1
		[Enum(None,0,Alpha,1,Red,8,Green,4,Blue,2,RGB,14,RGBA,15)] _ColorMask ("Color Mask Mode", Float) = 15
		[Toggle(_RECEIVE_SHADOWS_OFF)] _RECEIVE_SHADOWS_OFF ("Receive Shadows", Float) = 0
		[Header(GLOBAL SETTINGS)] [Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Cull Mode", Float) = 0
		[Enum(Default,0,Flip,1,Mirror,2)] _NormalMode ("Normal Mode", Float) = 0
		[Enum(Off,0,Active,1)] _GlancingClipMode ("Clip Glancing Angle Mode", Float) = 1
		[Header(MAP MAIN TEXTURE)] _Color ("Albedo Tint", Vector) = (1,1,1,1)
		[SingleLineTexture] _MainTex ("Albedo Map", 2D) = "white" {}
		_Brightness ("Brightness", Range(0, 2)) = 1.5
		_AlphaCutoffBias ("Alpha Cutoff Bias", Range(0, 1)) = 0.5
		_AlphaCutoffBiasShadow ("Alpha Cutoff Bias Shadow", Range(0.01, 1)) = 0.5
		_TilingX ("Tiling X", Float) = 1
		_TilingY ("Tiling Y", Float) = 1
		_OffsetX ("Offset X", Float) = 0
		_OffsetY ("Offset Y", Float) = 0
		[SingleLineTexture] [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
		_NormalStrength ("Normal Strength", Float) = 1
		_MetallicStrength ("Metallic Strength", Range(0, 1)) = 0
		[Enum(Default,0,Baked,1)] _OcclusionSourceMode ("Occlusion Source Mode", Float) = 1
		_OcclusionStrengthAO ("Occlusion Strength", Range(0, 1)) = 0
		_SmoothnessStrength ("Smoothness Strength", Range(0, 1)) = 0.1
		[Enum(Off,0,Global,1,Local,2)] [Header(WIND)] _WindMode ("Wind Mode", Float) = 1
		[Header(WIND MODE GLOBAL)] _GlobalWindInfluenceBillboard ("Wind Strength", Float) = 1
		[Header(WIND MODE LOCAL)] _LocalWindStrength ("Wind Strength", Float) = 1
		_LocalWindPulse ("Wind Pulse", Float) = 0.1
		_LocalWindDirection ("Wind Direction", Float) = 1
		[ASEEnd] _LocalRandomWindOffset ("Wind Random Offset", Float) = 0.2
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
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy) * _Color;
			}

			ENDHLSL
		}
	}
	Fallback " "
	//CustomEditor "UnityEditor.ShaderGraph.PBRMasterGUI"
}