Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_DissolveParticleNonLinearProjectile_v2" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Float) = 1
		_Final_Opacity_Exp ("Final Opacity Exp", Range(0.25, 16)) = 1
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		_Ramp_Add ("Ramp Add", Float) = 0
		_Ramp_Add_VS_Switch ("Ramp Add VS Switch", Range(0, 1)) = 0
		_Ramp_Multiply_By_Main_Mask ("Ramp Multiply By Main Mask", Range(0, 1)) = 0
		[NoScaleOffset] _MainTex ("MainTex", 2D) = "white" {}
		[ToggleUI] _MainTex_Flip_UV ("MainTex Flip UV", Float) = 0
		_Mask_01_SS1 ("Mask 01 SS1", Float) = 0.125
		_Mask_01_SS2 ("Mask 01 SS2", Float) = 0.5
		_Mask_02_Exp ("Mask 02 Exp", Range(0.25, 4)) = 1.5
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "black" {}
		_Dissolve_Texture_Scale ("Dissolve Texture Scale", Vector) = (1,1,0,0)
		[ToggleUI] _DISSOLVETEXTUREFLIP ("Dissolve Texture Flip", Float) = 0
		_Dissolve_Smooth_Steepness ("Dissolve Smooth Steepness", Range(0.25, 4)) = 1
		[ToggleUI] _Dissolve_Simple_Enabled ("Dissolve Simple Enabled", Float) = 0
		[NoScaleOffset] _Distortion_Normal ("Distortion Normal", 2D) = "white" {}
		_Distortion_Amount ("Distortion Amount", Float) = 0
		_Distortion_UV_Scale ("Distortion UV Scale", Vector) = (1,1,0,0)
		_Non_Linear_Curve_Exp ("Non Linear Curve Exp", Range(0.125, 1)) = 0.25
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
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