Shader "MZX Native Pending/Dew_Dew Particles Glitch Distortion" {
	Properties {
		[Header(Masking)] _BaseMap ("Mask (R = Strength)", 2D) = "white" {}
		_EdgeFade ("Edge Fade (0 = off)", Range(0, 1)) = 0.25
		[Header(Analog Glitch)] _GlitchFps ("Glitch Step FPS", Range(1, 60)) = 12
		_GlitchChance ("Glitch Chance Per Step", Range(0, 1)) = 0.4
		_BandCount ("Tear Band Count", Range(2, 128)) = 20
		_BandChance ("Band Tear Chance", Range(0, 1)) = 0.4
		_TearStrength ("Tear Strength", Range(0, 0.2)) = 0.03
		_TickJitter ("Whole Tick Jitter", Range(0, 0.05)) = 0.006
		_RGBSplit ("RGB Split", Range(0, 0.02)) = 0.002
		_GhostAmount ("Ghost (Afterimage)", Range(0, 1)) = 0.6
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
}