Shader "MZX Native Pending/dissolveparticlecloudycenterdistorted_v2" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Float) = 1
		_FinalOpacityPower_1 ("Final Opacity Exp", Range(0.25, 8)) = 1
		[NoScaleOffset] _Smoke_Lighting_Texture ("Smoke Lighting Texture", 2D) = "white" {}
		[NoScaleOffset] _Smoke_Heat_Texture ("Smoke Heat Texture", 2D) = "white" {}
		_Smoke_Texture_Scale_U ("Smoke Texture Scale U", Float) = 1
		_Smoke_Texture_Scale_V ("Smoke Texture Scale V", Float) = 1
		_Smoke_Texture_Scroll_Speed ("Smoke Texture Scroll Speed", Float) = -0.25
		_Smoke_Texture_Spherical_Distortion ("Smoke Texture Spherical Distortion", Float) = -0.1
		[ToggleUI] _Smoke_Texture_Spherical_Move_Up ("Smoke Texture Spherical Move Up", Float) = 0
		[NoScaleOffset] _Ramp ("Ramp Smoke", 2D) = "white" {}
		_RampOffsetExp_1 ("Ramp Smoke Offset Exp", Range(0.2, 8)) = 1
		_RampOffsetExp_2 ("Ramp Smoke Offset Exp 2", Range(0.2, 8)) = 1
		_RampColorTint_1 ("Ramp Smoke Color Tint", Vector) = (1,1,1,1)
		_Ramp_Smoke_Add ("Ramp Smoke Add", Float) = 0
		_Ramp_Smoke_Add_VS_Switch ("Ramp Smoke Add VS Switch", Range(0, 1)) = 0
		[ToggleUI] _Ramp_Smoke_Two_Colors_Mode ("Ramp Smoke Two Colors Mode", Float) = 0
		_Ramp_Smoke_Color_1 ("Ramp Smoke Color 1", Vector) = (0.6792453,0.6792453,0.6792453,1)
		_Ramp_Smoke_Color_2 ("Ramp Smoke Color 2", Vector) = (0.8301887,0.8301887,0.8301887,1)
		[NoScaleOffset] _Ramp_Heat ("Ramp Heat", 2D) = "white" {}
		_RampOffsetExp ("Ramp Heat Offset Exp", Range(0.2, 8)) = 1
		_RampColorTint ("Ramp Heat Color Tint", Vector) = (1,1,1,1)
		_Ramp_Heat_Add ("Ramp Heat Add", Float) = -0.25
		_Ramp_Heat_Add_VS_Switch ("Ramp Heat Add VS Switch", Range(0, 1)) = 0
		[NoScaleOffset] _Ramp_Heat_Add_Mask ("Ramp Heat Add Mask", 2D) = "black" {}
		_Ramp_Heat_Add_Mask_Exp ("Ramp Heat Add Mask Exp", Range(0.25, 8)) = 1
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Heat Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Heat Affected By Dynamics", Range(0, 1)) = 1
		[NoScaleOffset] _MainTex ("Main Mask", 2D) = "white" {}
		_Main_Mask_Exp ("Main Mask Exp", Range(0.25, 8)) = 2
		[ToggleUI] _DISSOLVETEXTUREFLIP ("Dissolve Texture Flip", Float) = 0
		_DissolveExp ("Dissolve Exp", Float) = 2
		[ToggleUI] _Smooth_Dissolve_Enabled ("Smooth Dissolve Enabled", Float) = 0
		_Smooth_Dissolve_Steepness ("Smooth Dissolve Steepness", Range(0.25, 4)) = 1
		[NoScaleOffset] _Distortion_Mask_Normal ("Distortion Mask Normal", 2D) = "white" {}
		_Distortion_Mask_Scale ("Distortion Mask Scale", Vector) = (0.5,0.5,0,0)
		_Distortion_Mask_Amount ("Distortion Mask Amount", Float) = 0.075
		_Distortion_Mask_Scroll_Speed ("Distortion Mask Scroll Speed", Float) = -0.25
		[NoScaleOffset] _Distortion_Double_Texture ("Distortion Double Texture", 2D) = "black" {}
		_Distortion_Double_Amount ("Distortion Double Amount", Float) = 0
		_Border_Smooth_Amount ("Border Smooth Amount", Range(0, 1)) = 0
		_Center_Offset_Multiply ("Center Offset Multiply", Float) = 1
		_Center_Light_Attenuation ("Center Light Attenuation", Float) = 0
		_Center_Light_Exp ("Center Light Exp", Range(0.125, 16)) = 2
		_Center_Light_Emission_Power ("Center Light Emission Power", Float) = 1
		_Center_Light_Color ("Center Light Color", Vector) = (0,0,0,0)
		[NoScaleOffset] _Center_Distortion_Noise ("Center Distortion Noise", 2D) = "white" {}
		_Center_Distortion_Noise_Negate ("Center Distortion Noise Negate", Range(0, 1)) = 0
		_Center_Distortion_Noise_Scale_U ("Center Distortion Noise Scale U", Float) = 1
		_Center_Distortion_Noise_Scale_V ("Center Distortion Noise Scale V", Float) = 1
		_Center_Distortion_Amount ("Center Distortion Amount", Float) = 1
		[ToggleUI] _Center_Distortion_Random_Rotation ("Center Distortion Random Rotation", Float) = 0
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