Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_DissolveParticleMV_v2" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Range(0, 10)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		[ToggleUI] _RAMPAFFECTEDBYVERTEXCOLOR ("Ramp Affected By Vertex Color", Float) = 0
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		_Ramp_Add ("Ramp Add", Float) = 0
		_Ramp_Add_VS_Switch ("Ramp Add VS Switch", Range(0, 1)) = 0
		_Ramp_Multiply_By_Main_Mask ("Ramp Multiply By Main Mask", Range(0, 1)) = 0
		[NoScaleOffset] _MVMainMask ("MV Main Mask", 2D) = "white" {}
		[NoScaleOffset] _MVMainMaskMotionVectors ("MV Main Mask Motion Vectors", 2D) = "white" {}
		_MVMainMaskRotation ("MV Main Mask Rotation", Range(0, 1)) = 0
		_MVMainMaskExp ("MV Main Mask Exp", Range(0.2, 4)) = 1
		_MVRows ("MV Rows", Float) = 8
		_MVColums ("MV Colums", Float) = 8
		_MVDistortionFrameOffset ("MV Distortion Frame Offset", Float) = 0.001
		_MVAnimationSpeed ("MV Animation Speed", Float) = 1
		_MVRandomFrame ("MV Random Frame", Range(0, 1)) = 0
		[ToggleUI] _MVPARTICLEFRAMECONTROLENABLED ("MV Particle Frame Control Enabled", Float) = 0
		[NoScaleOffset] _SecondaryMask ("Secondary Mask", 2D) = "white" {}
		_SecondaryMaskNegate ("Secondary Mask Negate", Range(0, 1)) = 1
		_SecondaryMaskVSMoveU ("Secondary Mask VS Move U", Range(0, 1)) = 0
		_SecondaryMaskVSMoveV ("Secondary Mask VS Move V", Range(0, 1)) = 0
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 0
		_Noise01Exp ("Noise 01 Exp", Range(0.2, 8)) = 1
		_Noise01ScrollSpeedU ("Noise 01 Scroll Speed U", Float) = 0
		_Noise01ScrollSpeedV ("Noise 01 Scroll Speed V", Float) = 0
		_Noise01RandomMin ("Noise 01 Random Min", Range(0.5, 1)) = 0.9
		_Noise01RandomMax ("Noise 01 Random Max", Range(1, 1.5)) = 1.1
		[NoScaleOffset] _DissolveTexture ("Dissolve Texture", 2D) = "white" {}
		_DissolveTextureScaleU ("Dissolve Texture Scale U", Float) = 1
		_DissolveTextureScaleV ("Dissolve Texture Scale V", Float) = 1
		[ToggleUI] _DISSOLVETEXTUREFLIP ("Dissolve Texture Flip", Float) = 0
		_DissolveTextureRandomMin ("Dissolve Texture Random Min", Range(0.5, 1)) = 0.9
		_DissolveTextureRandomMax ("Dissolve Texture Random Max", Range(1, 1.5)) = 1.1
		[ToggleUI] _Dissolve_Use_Mask_Texture ("Dissolve Use Mask Texture", Float) = 0
		_Dissolve_Smooth_Steepness ("Dissolve Smooth Steepness", Range(0.25, 4)) = 1
		[NoScaleOffset] _DissolveMask ("Dissolve Mask", 2D) = "black" {}
		_DissolveMaskRemapMin ("Dissolve Mask Remap Min", Range(-2, -1)) = -1
		_DissolveMaskScale ("Dissolve Mask Scale", Float) = 1
		[NoScaleOffset] _Distortion ("Distortion", 2D) = "white" {}
		_DistortionScaleU ("Distortion Scale U", Float) = 1
		_DistortionScaleV ("Distortion Scale V", Float) = 1
		_DistortionPower ("Distortion Amount", Range(-1, 1)) = -0.375
		_DistortionU ("Distortion U", Range(0, 1)) = 1
		_DistortionV ("Distortion V", Range(0, 1)) = 1
		_DistortionScrollSpeedU ("Distortion Scroll Speed U", Float) = 0
		_DistortionScrollSpeedV ("Distortion Scroll Speed V", Float) = 0
		[ToggleUI] _EMISSIONVERTEXSTREAMENABLED ("Emission Vertex Stream Enabled", Float) = 0
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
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