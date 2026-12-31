Shader "MZX Native Pending/DawnShaderURP_HairShaderURP_V2_0" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		[ASEBegin] _TextNoise ("TextNoise", 2D) = "white" {}
		_NoiseTilling ("Noise Tilling", Float) = 24
		_Root ("Root", 2D) = "white" {}
		_HairBaseColor ("Hair Base Color", 2D) = "white" {}
		_DyeMask ("DyeMask", 2D) = "white" {}
		_Alpha ("Alpha", 2D) = "white" {}
		_ID ("ID", 2D) = "white" {}
		[Toggle(_ISDYED_ON)] _isDyed ("isDyed", Float) = 0
		_DyedColor ("Dyed Color", Vector) = (1,0,0,0)
		_TipColor ("Tip Color", Vector) = (0.1226415,0.06746172,0.03297437,0)
		_RootColor ("Root Color", Vector) = (0.3113208,0.184846,0.1072001,0)
		_OpacityBoots ("Opacity Boots", Range(0, 4)) = 1
		_DitherBoost ("Dither Boost", Range(0, 100)) = 45
		_Brightness ("Brightness", Float) = 2
		_RoughnessRoot ("Roughness Root", Range(0, 5)) = 0.06
		_RoughnessTip ("Roughness Tip", Range(0, 5)) = 0.04
		_MetallicBoost ("Metallic Boost", Range(0, 5)) = 0.7
		_MipBias ("MipBias", Float) = -1
		_TangentA ("TangentA", Vector) = (0,0.2367066,0.8679245,0.003921569)
		[ASEEnd] _TangentB ("TangentB", Vector) = (0.4374777,0.6237929,0.8207547,0.003921569)
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[ToggleOff] [HideInInspector] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] [HideInInspector] _EnvironmentReflections ("Environment Reflections", Float) = 1
		[ToggleOff] [HideInInspector] _ReceiveShadows ("Receive Shadows", Float) = 1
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
	Fallback "Hidden/InternalErrorShader"
	//CustomEditor "UnityEditor.ShaderGraphLitGUI"
}