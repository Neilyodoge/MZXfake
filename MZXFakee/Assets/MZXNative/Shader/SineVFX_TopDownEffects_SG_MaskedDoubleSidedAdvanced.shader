Shader "MZX Native Pending/SineVFX_TopDownEffects_SG_MaskedDoubleSidedAdvanced" {
	Properties {
		_AppearProgress ("Appear Progress", Range(-1, 1)) = 0
		_FinalPower ("Final Power", Float) = 2
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_RampColorTint ("Ramp Color Tint", Vector) = (1,1,1,1)
		_RampOffsetExp ("Ramp Offset Exp", Range(0.2, 8)) = 1
		_RampRemapMinOld ("Ramp Remap Min Old", Range(0, 0.5)) = 0
		_RampRemapMaxNew ("Ramp Remap Max New", Range(1, 1.5)) = 1
		_FrontSmokeColorOne ("Front Smoke Color One", Vector) = (0.2078431,0.2078431,0.2078431,1)
		_FrontSmokeColorTwo ("Front Smoke Color Two", Vector) = (0.2156863,0.2156863,0.2156863,1)
		_FrontSmokeExp ("Front Smoke Exp", Range(0.2, 8)) = 1
		[NoScaleOffset] _Noise01 ("Noise 01", 2D) = "white" {}
		_Noise01ScaleU ("Noise 01 Scale U", Float) = 1
		_Noise01ScaleV ("Noise 01 Scale V", Float) = 1
		_Noise01Negate ("Noise 01 Negate", Range(0, 1)) = 1
		_Noise01FrontAmount ("Noise 01 Front Amount", Range(-1, 1)) = 0
		_Noise01Twist ("Noise 01 Twist", Range(0, 4)) = 0
		_Noise01ScrollSpeedU ("Noise 01 Scroll Speed U", Float) = 0
		_Noise01ScrollSpeedV ("Noise 01 Scroll Speed V", Float) = 0
		[NoScaleOffset] _Noise02 ("Noise 02", 2D) = "white" {}
		_Noise02TilingU ("Noise 02 Tiling U", Float) = 1
		_Noise02TilingV ("Noise 02 Tiling V", Float) = 1
		_Noise02Negate ("Noise 02 Negate", Range(0, 1)) = 1
		_Noise02Amount ("Noise 02 Amount", Range(-1, 1)) = 0
		[NoScaleOffset] _Noise03 ("Noise 03", 2D) = "white" {}
		_Noise03Bias ("Noise 03 Bias", Range(0, 0.05)) = 0
		[NoScaleOffset] _Noise4 ("Noise 4", 2D) = "white" {}
		_Noise04ScaleU ("Noise 04 Scale U", Float) = 1
		_Noise04ScaleV ("Noise 04 Scale V", Float) = 1
		_Noise04Amount ("Noise 04 Amount", Float) = 0
		_EdgeGlowExp ("Edge Glow Exp", Range(0.2, 8)) = 2
		_EdgeGlowPower ("Edge Glow Power", Float) = 10
		_EdgeGlowSubtract ("Edge Glow Subtract", Range(0, 1)) = 0
		_TransitionExp ("Transition Exp", Range(0.2, 8)) = 1
		_TransitionMultiply ("Transition Multiply", Float) = 0
		_TransitionFixAmount ("Transition Fix Amount", Float) = 0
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