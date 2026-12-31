Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_DissolveParticleNonLinearFlow_v2" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Float) = 1
		_Final_Opacity_Exp_Reversed ("Final Opacity Exp Reversed", Range(0.125, 8)) = 1
		_Final_UV_U_Scale ("Final UV U Scale", Float) = 1
		_Final_UV_Rotation ("Final UV Rotation", Range(0, 1)) = 0
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		_Ramp_Add ("Ramp Add", Float) = 0
		_Ramp_Add_VS_Switch ("Ramp Add VS Switch", Range(0, 1)) = 0
		_Ramp_Multiply_By_Main_Mask ("Ramp Multiply By Main Mask", Range(0, 1)) = 0
		[NoScaleOffset] _MainTex ("Flow Texture", 2D) = "white" {}
		_Flow_Scale_U ("Flow Scale U", Float) = 1
		_Flow_Curve_Exp ("Flow Curve Exp", Range(0.125, 4)) = 0.25
		_Flow_Scroll_Speed ("Flow Scroll Speed", Float) = 1
		_Flow_Mask_SS11 ("Flow Mask SS11", Float) = 0
		_Flow_Mask_SS12 ("Flow Mask SS12", Float) = 0.25
		_Flow_Mask_SS21 ("Flow Mask SS21", Float) = 1
		_Flow_Mask_SS22 ("Flow Mask SS22", Float) = 0.75
		[NoScaleOffset] _Flow_Texture_2 ("Flow Texture 2", 2D) = "white" {}
		_Flow_Texture_2_Scale_U ("Flow Texture 2 Scale U", Float) = 1
		_Flow_Texture_2_Scroll_Speed ("Flow Texture 2 Scroll Speed", Float) = 1
		_Flow_Texture_2_Negate ("Flow Texture 2 Negate", Range(0, 1)) = 1
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "black" {}
		[ToggleUI] _DISSOLVETEXTUREFLIP ("Dissolve Texture Flip", Float) = 0
		_Dissolve_Texture_Scale ("Dissolve Texture Scale", Vector) = (1,1,0,0)
		_Dissolve_Scroll_Speed ("Dissolve Scroll Speed", Float) = 0
		[ToggleUI] _Dissolve_Use_Flow_Texture ("Dissolve Use Flow Texture", Float) = 0
		_Dissolve_Smooth_Steepness ("Dissolve Smooth Steepness", Range(0.25, 4)) = 1
		[ToggleUI] _Dissolve_Simple_Enabled ("Dissolve Simple Enabled", Float) = 0
		[ToggleUI] _Dissolve_Mask_Enabled ("Dissolve Mask Enabled", Float) = 0
		[NoScaleOffset] _Dissolve_Mask ("Dissolve Mask", 2D) = "white" {}
		[ToggleUI] _Dissolve_Mask_Simple ("Dissolve Mask Simple", Float) = 0
		[ToggleUI] _Dissolve_Mask_Flip ("Dissolve Mask Flip", Float) = 0
		_Dissolve_Mask_Steepness ("Dissolve Mask Steepness", Range(0.25, 4)) = 1
		[NoScaleOffset] _Distortion_Normal ("Distortion Normal", 2D) = "white" {}
		_Distortion_Amount ("Distortion Amount", Float) = 0
		_Distortion_Dissolve_Amount ("Distortion Dissolve Amount", Float) = 0
		_Distortion_UV_Scale ("Distortion UV Scale", Vector) = (1,1,0,0)
		_Distortion_Scroll_Speed ("Distortion Scroll Speed", Vector) = (0,0,0,0)
		[ToggleUI] _Distortion_Mask_Enabled ("Distortion Mask Enabled", Float) = 0
		[NoScaleOffset] _Distortion_Mask ("Distortion Mask", 2D) = "white" {}
		_Distortion_Mask_Negate ("Distortion Mask Negate", Range(0, 1)) = 1
		[ToggleUI] _Horizontal_Mask_Enabled ("Horizontal Mask Enabled", Float) = 0
		_Horizontal_Mask_SS1 ("Horizontal Mask SS1", Float) = 0
		_Horizontal_Mask_SS2 ("Horizontal Mask SS2", Float) = 1
		[ToggleUI] _Global_Mask_Enabled ("Global Mask Enabled", Float) = 0
		[NoScaleOffset] _Global_Mask ("Global Mask", 2D) = "white" {}
		[ToggleUI] _Time_VS_Enabled ("Time VS Enabled", Float) = 0
		[ToggleUI] _Emission_VS_Enabled ("Emission VS Enabled", Float) = 0
		[ToggleUI] _Flip_UV_Direction ("Flip UV Direction", Float) = 0
		[ToggleUI] _Random_Time_Offset ("Random Time Offset", Float) = 0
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