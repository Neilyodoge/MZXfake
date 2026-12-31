Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_DissolveParticleWave_v2" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Range(0, 10)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		_FinalOpacityDoubleAoLSwitch ("Final Opacity Double AoL Switch", Range(0, 1)) = 0
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		_RampIgnoreVertexColor ("Ramp Ignore Vertex Color", Range(0, 1)) = 0
		_RampAdd ("Ramp Add", Float) = 0
		_RampAddVSSwitch ("Ramp Add VS Switch", Range(0, 1)) = 0
		[NoScaleOffset] _MainMask ("Main Mask", 2D) = "white" {}
		_MainMaskScaleU ("Main Mask Scale U", Float) = 1
		_MainMaskScaleV ("Main Mask Scale V", Float) = 1
		_MainMaskChannelsMultiply ("Main Mask Channels Multiply", Vector) = (1,0,0,0)
		_MainMaskScrollSpeedU ("Main Mask Scroll Speed U", Float) = 0
		_MainMaskScrollSpeedV ("Main Mask Scroll Speed V", Float) = 0
		_MainMaskExp ("Main Mask Exp", Range(0.2, 4)) = 1
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 0
		_Noise01Exp ("Noise 01 Exp", Range(0.2, 8)) = 1
		_Noise01ScrollSpeedU ("Noise 01 Scroll Speed U", Float) = 0
		_Noise01ScrollSpeedV ("Noise 01 Scroll Speed V", Float) = 0
		_Noise01RandomMin ("Noise 01 Random Min", Range(0.5, 1)) = 0.9
		_Noise01RandomMax ("Noise 01 Random Max", Range(1, 1.5)) = 1.1
		_NOISE01RADIALScaleU ("Noise 01 Radial Scale U", Float) = 1
		_NOISE01RADIALScaleV ("Noise 01 Radial Scale V", Float) = 1
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DISSOLVETEXTUREFLIPSwitch ("Dissolve Texture Flip Switch", Range(0, 1)) = 1
		_DissolveTextureScaleU ("Dissolve Texture Scale U", Float) = 1
		_DissolveTextureScaleV ("Dissolve Texture Scale V", Float) = 1
		_DissolveTextureRandomMin ("Dissolve Texture Random Min", Range(0.5, 1)) = 0.9
		_DissolveTextureRandomMax ("Dissolve Texture Random Max", Range(1, 1.5)) = 1.1
		_DISSOLVETEXTURERADIALScaleU ("Dissolve Texture Radial Scale U", Float) = 1
		_DISSOLVETEXTURERADIALScaleV ("Dissolve Texture Radial Scale V", Float) = 1
		_DissolveExp ("Dissolve Exp", Float) = 2
		_DissolveExpReversed ("Dissolve Exp Reversed", Float) = 2
		_DissolveGlowAmount ("Dissolve Glow Amount", Range(0, 120)) = 0
		_DissolveGlowPower ("Dissolve Glow Power", Range(0.2, 8)) = 1
		_DissolveGlowOffset ("Dissolve Glow Offset", Range(-1, 1)) = 0.125
		_DissolveGlowAffectsRamp ("Dissolve Glow Affects Ramp", Range(0, 1)) = 1
		[NoScaleOffset] _DissolveMask ("Dissolve Mask", 2D) = "black" {}
		_DissolveMaskSteepness ("Dissolve Mask Steepness", Range(0, 10)) = 0
		[NoScaleOffset] _Distortion ("Distortion", 2D) = "white" {}
		_DistortionUseNormalInsteadSwitch ("Distortion Use Normal Instead Switch", Range(0, 1)) = 0
		[NoScaleOffset] _DistortionNormal ("Distortion Normal", 2D) = "white" {}
		_DistortionScaleU ("Distortion Scale U", Float) = 1
		_DistortionScaleV ("Distortion Scale V", Float) = 1
		_DistortionPower ("Distortion Power", Range(-4, 4)) = 0
		_DistortionRemapMin ("Distortion Remap Min", Range(-1, 0)) = 0
		_DistortionRemapMax ("Distortion Remap Max", Range(1, 2)) = 1
		_DistortionExp ("Distortion Exp", Range(0.2, 8)) = 1
		[ToggleUI] _DISTORTIONUVORSPHERICAL ("Distortion UV or Spherical", Float) = 0
		_DistortionSpheticalStyle ("Distortion Sphetical Style", Range(0, 1)) = 0
		_DistortionU ("Distortion U", Float) = 1
		_DistortionV ("Distortion V", Float) = 1
		_DistortionScrollSpeedU ("Distortion Scroll Speed U", Float) = 0
		_DistortionScrollSpeedV ("Distortion Scroll Speed V", Float) = 0
		_DistortionScrollVSSwitch ("Distortion Scroll VS Switch", Range(0, 1)) = 0
		[ToggleUI] _DISTORTIONRADIAL ("Distortion Radial", Float) = 0
		_DISTORTIONRADIALScaleU ("Distortion Radial Scale U", Float) = 1
		_DISTORTIONRADIALScaleV ("Distortion Radial Scale V", Float) = 1
		_DISTORTIONRADIALOldMethodSwitch ("Distortion Radial Old Method Switch", Range(0, 1)) = 0
		[NoScaleOffset] _DistortionMask ("Distortion Mask", 2D) = "white" {}
		_DistortionMaskNegate ("Distortion Mask Negate", Range(0, 1)) = 0
		_DistortionMaskVSMoveU ("Distortion Mask VS Move U", Range(0, 1)) = 0
		_DistortionMaskVSMoveV ("Distortion Mask VS Move V", Range(0, 1)) = 0
		_Rad_DistortionIntensitySwitch ("Radial Distortion Intensity Switch", Range(0, 1)) = 0
		_RadialDistortionExp ("Radial Distortion Exp", Range(0.125, 8)) = 2
		_RadialVisibilitySwitch ("Radial Visibility Switch", Range(0, 1)) = 0
		_RadialVisibilityMaskValue ("Radial Visibility Mask Value", Range(0, 0.5)) = 0.2
		_RadialVisibilityMaskExp ("Radial Visibility Mask Exp", Range(0.125, 8)) = 4
		_SoftParticlesDistance ("Soft Particles Distance", Float) = 0.2
		[ToggleUI] _EMISSIONVERTEXSTREAMENABLED ("Emission Vertex Stream Enabled", Float) = 0
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
		[Toggle] _NOISE01RADIAL ("Noise 01 Radial", Float) = 0
		[Toggle] _DISSOLVETEXTURERADIAL ("Dissolve Texture Radial", Float) = 0
		[Toggle] _DISTORTIONENABLED ("Distortion Enabled", Float) = 0
		[Toggle] _SOFTPARTICLESENABLED ("Soft Particles Enabled", Float) = 0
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