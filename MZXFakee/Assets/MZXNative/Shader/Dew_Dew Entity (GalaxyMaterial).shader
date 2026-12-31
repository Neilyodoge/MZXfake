Shader "MZX Native Pending/Dew_Dew Entity (GalaxyMaterial)" {
	Properties {
		Vector1_01254a41763b429cb33b364bf1814cf9 ("LOD", Range(0, 6)) = 0
		_FinalPower ("Final Power", Float) = 1
		[NoScaleOffset] [Normal] _NormalTexture ("Normal Texture", 2D) = "bump" {}
		_NormalAmount ("Normal Amount", Range(0, 1)) = 1
		_RimAddOrMultiply ("Rim Add Or Multiply", Range(0, 1)) = 0
		_RimColor ("Rim Color", Vector) = (1,1,1,1)
		_RimEmissionPower ("Rim Emission Power", Float) = 1
		_RimExp ("Rim Exp", Range(0.2, 10)) = 4
		_RimExp2 ("Rim Exp 2", Range(0.2, 10)) = 2
		[NoScaleOffset] _RimNoiseTexture ("Rim Noise Texture", 2D) = "white" {}
		_RimNoiseTilingU ("Rim Noise Tiling U", Float) = 1
		_RimNoiseTilingV ("Rim Noise Tiling V", Float) = 1
		_RimNoiseAmount ("Rim Noise Amount", Float) = -2.5
		_RimNoiseRefraction ("Rim Noise Refraction", Range(0, 1)) = 0
		_RimNoiseScrollSpeed ("Rim Noise Scroll Speed", Float) = 0.1
		_RimNoiseTwistAmount ("Rim Noise Twist Amount", Range(0, 2)) = 0
		_RimNoiseCAAmount ("Rim Noise CA Amount", Range(0, 0.1)) = 0.1
		_RimNoiseCAU ("Rim Noise CA U", Range(0, 1)) = 1
		_RimNoiseCAV ("Rim Noise CA V", Range(0, 1)) = 0
		_RimNoiseCARimMaskExp ("Rim Noise CA Rim Mask Exp", Range(0.2, 8)) = 4
		[NoScaleOffset] _RimNoiseDistortionTexture ("Rim Noise Distortion Texture", 2D) = "white" {}
		_RimNoiseDistortionTilingU ("Rim Noise Distortion Tiling U", Float) = 2
		_RimNoiseDistortionTilingV ("Rim Noise Distortion Tiling V", Float) = 4
		_RimNoiseDistortionAmount ("Rim Noise Distortion Amount", Float) = 0
		_RimNoiseSpherize ("Rim Noise Spherize", Range(0, 1)) = 0
		_RimNoiseSpherizePosition ("Rim Noise Spherize Position", Vector) = (0,0,0,0)
		_Eta ("Eta", Range(-1, 0)) = -0.1
		_EtaFresnelExp ("Eta Fresnel Exp", Range(1, 8)) = 3
		_EtaFresnelExp2 ("Eta Fresnel Exp 2", Range(1, 8)) = 1
		_EtaAAEdgesFix ("Eta AA Edges Fix", Range(0, 0.5)) = 0
		_RotationAxis ("Rotation Axis", Vector) = (0,1,0,0)
		_RotationStars ("Rotation Stars", Float) = 0
		_RotationClouds ("Rotation Clouds", Float) = 0
		_RotationDarkClouds ("Rotation Dark Clouds", Float) = 0
		[NoScaleOffset] _StarsTexture ("Stars Texture", Cube) = "" {}
		_StarsEmissionPower ("Stars Emission Power", Float) = 4
		_StarsRotationSpeed ("Stars Rotation Speed", Float) = 0.1
		_StarsExp ("Stars Exp", Range(0.2, 8)) = 1
		_StarsExpNegate ("Stars Exp Negate", Range(0, 1)) = 1
		_StarsColorTint ("Stars Color Tint", Vector) = (1,1,1,1)
		[NoScaleOffset] _CloudsTexture ("Clouds Texture", Cube) = "" {}
		_CloudsOpacityPower ("Clouds Opacity Power", Float) = 1
		_CloudsOpacityExp ("Clouds Opacity Exp", Range(0.2, 4)) = 1
		_CloudsEmissionPower ("Clouds Emission Power", Float) = 1
		_CloudsRotationSpeed ("Clouds Rotation Speed", Float) = 0.1
		[NoScaleOffset] _CloudsRamp ("Clouds Ramp", 2D) = "white" {}
		_CloudsRampColorTint ("Clouds Ramp Color Tint", Vector) = (1,1,1,1)
		_CloudsRampOffsetExp ("Clouds Ramp Offset Exp", Range(0.2, 8)) = 1
		_CloudsRampOffsetExp2 ("Clouds Ramp Offset Exp 2", Range(0.2, 8)) = 1
		[NoScaleOffset] _DarkCloudsTexture ("Dark Clouds Texture", Cube) = "" {}
		_DarkCloudsLighten ("Dark Clouds Lighten", Range(1, 10)) = 1
		_DarkCloudsThicker ("Dark Clouds Thicker", Range(0.2, 4)) = 1
		_DarkCloudsRotationSpeed ("Dark Clouds Rotation Speed", Float) = 0.1
		[ToggleUI] _DarkCloudsEdgesGlowStyle ("Dark Clouds Edges Glow Style", Float) = 0
		_DarkCloudsEdgesGlowPower ("Dark Clouds Edges Glow Power", Float) = 50
		_DarkCloudsEdgesGlowExp ("Dark Clouds Edges Glow Exp", Range(0.2, 4)) = 1
		_DarkCloudsEdgesGlowClamp ("Dark Clouds Edges Glow Clamp", Range(1, 4)) = 2
		[Toggle] _RIMENABLED ("Rim Enabled", Float) = 0
		[Toggle] _RIMNOISECAENABLED ("Rim Noise CA Enabled", Float) = 0
		[Toggle] _DARKCLOUDSENABLED ("Dark Clouds Enabled", Float) = 0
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
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}