Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_FakeTrailAndMeshFireParticle" {
	Properties {
		_FinalColor ("Final Color", Vector) = (1,1,1,1)
		_FinalPower ("Final Power", Range(0, 60)) = 4
		_FinalOpacityPower ("Final Opacity Power", Range(0, 40)) = 1
		_FinalOpacityExp ("Final Opacity Exp", Float) = 4
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampAffectedByDynamics ("Ramp Affected By Dynamics", Range(0, 1)) = 1
		_RampOffsetMultiply ("Ramp Offset Multiply", Float) = 1
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _MainMask ("Main Mask", 2D) = "white" {}
		_MainMaskScaleU ("Main Mask Scale U", Float) = 1
		_MainMaskScaleV ("Main Mask Scale V", Float) = 1
		_MainMaskScrollSpeed ("Main Mask Scroll Speed", Float) = 0
		_MainMaskExp ("Main Mask Exp", Range(0.2, 4)) = 1
		[NoScaleOffset] _Distortion ("Distortion", 2D) = "white" {}
		_DistortionScaleU ("Distortion Scale U", Float) = 1
		_DistortionScaleV ("Distortion Scale V", Float) = 1
		[NoScaleOffset] _DistortionMask ("Distortion Mask", 2D) = "white" {}
		_DistortionPowerU ("Distortion Power U", Range(-1, 1)) = 0
		_DistortionPowerV ("Distortion Power V", Range(-1, 1)) = 0
		_DistortionScrollSpeedU ("Distortion Scroll Speed U", Float) = 0
		_DistortionScrollSpeedV ("Distortion Scroll Speed V", Float) = 0
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 0
		_Noise01Exp ("Noise 01 Exp", Range(0.2, 8)) = 1
		_Noise01ScrollSpeed ("Noise 01 Scroll Speed", Float) = 0
		_SqueezeUVAmount ("Squeeze UV Amount", Float) = 0
		_SqueezeUVExp ("Squeeze UV Exp", Range(0.2, 8)) = 1
		_EndPointMaskExp ("End Point Mask Exp", Range(0.2, 8)) = 2
		_StartPointMaskAdd ("Start Point Mask Add", Range(0, 1)) = 0
		_StartPointMaskExp ("Start Point Mask Exp", Range(0.2, 8)) = 1
		_RimMaskExp ("Rim Mask Exp", Range(0.2, 8)) = 1
		_RimStartPointBoostPower ("Rim Start Point Boost Power", Range(0, 20)) = 0
		_RimStartPointBoostExp ("Rim Start Point Boost Exp", Range(0.2, 8)) = 1
		_FakeTrailScrollMultiplier ("Fake Trail Scroll Multiplier", Float) = 0.15
		_FakeTrailScrollRandomMin ("Fake Trail Scroll Random Min", Range(0.5, 1)) = 0.8
		_FakeTrailScrollRandomMax ("Fake Trail Scroll Random Max", Range(1, 1.5)) = 1.1
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[Toggle] _RAMPENABLED ("Ramp Enabled", Float) = 0
		[Toggle] _RIMMASKENABLED ("Rim Mask Enabled", Float) = 0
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