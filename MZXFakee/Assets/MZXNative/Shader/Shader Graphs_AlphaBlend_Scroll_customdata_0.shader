Shader "MZX Native Pending/Shader Graphs_AlphaBlend_Scroll_customdata_0" {
	Properties {
		[NoScaleOffset] _MainTex ("Main Texture", 2D) = "grey" {}
		_MainTexTiling ("MainTex Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _Noise ("Noise", 2D) = "white" {}
		_NoiseTiling ("Noise Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _Flow ("Flow", 2D) = "white" {}
		_FlowTiling ("Flow Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _Mask ("Mask", 2D) = "white" {}
		_MaskTiling ("Mask Tiling", Vector) = (1,1,0,0)
		_SpeedMainTexUVNoiseZW ("Scroll Texture U/V and Noise Z/W", Vector) = (0,0,0,0)
		_DistortionScrollXYPowerZ ("Distortion Scroll XY Power Z", Vector) = (0,0,0,0)
		_Emission ("Emission", Float) = 1
		[HDR] _Color ("Color", Vector) = (1,1,1,1)
		_Opacity ("Opacity", Float) = 1
		[ToggleUI] _Usecenterglow ("Use center glow", Float) = 0
		[ToggleUI] _Usedepth ("Use Depth", Float) = 0
		_Depthpower ("Depth power", Float) = 1
		Vector1_963351102bae4967a90f59cf807c0b33 ("AlphaClip", Range(0, 1)) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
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
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}