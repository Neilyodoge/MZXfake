Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_DissolveParticleDepth_v2" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 0
		_FinalOpacityPower ("Final Opacity Power", Range(1, 8)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		[ToggleUI] _Opacity_Affected_by_Vertex_Color ("Opacity Affected by Vertex Color", Float) = 0
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		[ToggleUI] _RIMMASKFLIP ("Rim Mask Flip", Float) = 0
		_RimMaskExp ("Rim Mask Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _OffsetNoise ("Offset Noise", 2D) = "white" {}
		_OffsetPower ("Offset Power", Float) = 0.5
		_OffsetScaleWithSizeFixSwitch ("Offset Scale With Size Fix Switch", Range(0, 1)) = 1
		[NoScaleOffset] _DissolveNoise ("Dissolve Noise", 2D) = "white" {}
		[ToggleUI] _DISSOLVENOISEFLIP ("Dissolve Noise Flip", Float) = 0
		_DissolveNoiseExp ("Dissolve Noise Exp", Float) = 6.47
		_DissolveNoiseExpReversed ("Dissolve Noise Exp Reversed", Float) = 2
		[ToggleUI] _Smooth_Dissolve_Enabled ("Smooth Dissolve Enabled", Float) = 0
		_Smooth_Dissolve_Steepness ("Smooth Dissolve Steepness", Range(1, 4)) = 1
		[ToggleUI] _DEPTHFADEMAXMODE ("Depth Fade Max Mode", Float) = 1
		[ToggleUI] _DEPTHFADEFLIP ("Depth Fade Flip", Float) = 1
		_DepthFadeDistance ("Depth Fade Distance", Float) = 1
		_DepthFadeExp ("Depth Fade Exp", Float) = 2
		_LossyScaleGlobal ("_LossyScaleGlobal", Float) = 1
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
		[Toggle] _RIMMASKENABLED ("Rim Mask Enabled", Float) = 0
		[ToggleUI] _Rim_Mask_SS_Enabled ("Rim Mask SS Enabled", Float) = 0
		_Rim_Mask_SS1 ("Rim Mask SS1", Float) = 0
		_Rim_Mask_SS2 ("Rim Mask SS2", Float) = 1
		[ToggleUI] _Depth_Fade_Enabled ("Depth Fade Enabled", Float) = 1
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