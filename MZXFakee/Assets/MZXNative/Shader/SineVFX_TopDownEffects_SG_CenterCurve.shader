Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_CenterCurve" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,0,0,1)
		_FinalPower ("Final Power", Range(0, 80)) = 0
		_FinalOpacityPower ("Final Opacity Power", Range(1, 8)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampOffsetMultiply ("Ramp Offset Multiply", Range(1, 8)) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _MainMask ("Main Mask", 2D) = "white" {}
		[ToggleUI] _MAINMASKCHANNELSADDORMULTIPLY ("Main Mask Channels Add or Multiply", Float) = 0
		_MainMaskChannelsMultiply ("Main Mask Channels Multiply", Vector) = (1,0,0,0)
		_MainMaskChannelsAdd ("Main Mask Channels Add", Vector) = (0,0,0,0)
		_FresnelMaskPower ("Fresnel Mask Power", Float) = 1
		_FresnelMaskScale ("Fresnel Mask Scale", Float) = 1
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 0
		_Noise01ScrollSpeed ("Noise 01 Scroll Speed", Float) = 0
		[NoScaleOffset] _Noise01Distortion ("Noise 01 Distortion", 2D) = "white" {}
		_Noise01DistortionScaleU ("Noise 01 Distortion Scale U", Float) = 1
		_Noise01DistortionScaleV ("Noise 01 Distortion Scale V", Float) = 1
		_Noise01DistortionPower ("Noise 01 Distortion Power", Range(0, 1)) = 0
		[NoScaleOffset] _SecondMask ("Second Mask", 2D) = "white" {}
		_SecondMaskRotation ("Second Mask Rotation", Range(0, 1)) = 0
		_SecondMaskDirectionSwitch ("Second Mask Direction Switch", Range(0, 1)) = 0
		_SecondMaskLifetimeStretch ("Second Mask Lifetime Stretch", Range(0.2, 4)) = 1
		[NoScaleOffset] _SecondMaskDistortion ("Second Mask Distortion", 2D) = "white" {}
		_SecondMaskDistortionScaleU ("Second Mask Distortion Scale U", Float) = 1
		_SecondMaskDistortionScaleV ("Second Mask Distortion Scale V", Float) = 1
		_SecondMaskDistortionAmount ("Second Mask Distortion Amount", Range(0, 1)) = 0
		_SecondMaskDistortionRemapMin ("Second Mask Distortion Remap Min", Float) = -0.25
		_SecondMaskDistortionRemapMax ("Second Mask Distortion Remap Max", Float) = 0.75
		[ToggleUI] _SECONDMASKFLIPUV ("Second Mask Flip UV", Float) = 0
		[ToggleUI] _SECONDMASKFLIPANIMATION ("Second Mask Flip Animation", Float) = 0
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DissolveTextureScaleU ("Dissolve Texture Scale U", Float) = 1
		_DissolveTextureScaleV ("Dissolve Texture Scale V", Float) = 1
		_DissolveTextureRemapMax ("Dissolve Texture Remap Max", Range(0.5, 1)) = 0.75
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
		[Toggle] _FRESNELMASKENABLED ("Fresnel Mask Enabled", Float) = 0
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
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}