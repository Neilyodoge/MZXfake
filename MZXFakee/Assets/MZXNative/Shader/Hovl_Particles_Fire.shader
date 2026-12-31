Shader "MZX Native Pending/Hovl_Particles_Fire" {
	Properties {
		_Tex1 ("Tex1", 2D) = "white" {}
		_Tex2 ("Tex2", 2D) = "white" {}
		_Mask ("Mask", 2D) = "white" {}
		_SpeedTex1 ("Speed Tex1", Vector) = (0,0,0,0)
		_SpeedTex2XYEmission ("Speed Tex2 XY / Emission", Vector) = (0,0,0,0)
		_Color2 ("Color 2", Vector) = (1,0,0,1)
		_Color1 ("Color 1", Vector) = (1,0.5423229,0,1)
		_Opacity ("Opacity", Range(0, 3)) = 1
		[MaterialToggle] _Usedepth ("Use depth?", Float) = 0
		_Depthpower ("Depth power", Float) = 1
		[HideInInspector] _texcoord ("", 2D) = "white" {}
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