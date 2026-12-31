Shader "MZX Native Pending/FlatKit_GradientSkybox" {
	Properties {
		_Color2 ("Top Color", Vector) = (0.97,0.67,0.51,0)
		_Color1 ("Bottom Color", Vector) = (0,0.7,0.74,0)
		[Space] _Intensity ("Intensity", Range(0, 2)) = 1
		_Exponent ("Exponent", Range(0, 3)) = 1
		[Space] _DirectionYaw ("Direction X angle", Range(0, 180)) = 0
		_DirectionPitch ("Direction Y angle", Range(0, 180)) = 0
		[HideInInspector] _Direction ("Direction", Vector) = (0,1,0,0)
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
	//CustomEditor "GradientSkyboxEditor"
}