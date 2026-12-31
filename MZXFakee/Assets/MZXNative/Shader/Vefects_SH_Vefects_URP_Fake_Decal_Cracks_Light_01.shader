Shader "MZX Native Pending/Vefects_SH_Vefects_URP_Fake_Decal_Cracks_Light_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff ("Alpha Cutoff ", Range(0, 1)) = 0.5
		_Specular ("Specular", Float) = 0
		_Smoothness ("Smoothness", Float) = 0
		_NoiseEmissive ("Noise Emissive", 2D) = "white" {}
		_Emissive ("Emissive", Float) = 1
		_EmissiveErosionSmoothness ("Emissive Erosion Smoothness", Float) = 0.5
		_EmissivePanSpeed ("Emissive Pan Speed", Float) = 0.3
		[Space(33)] [Header(Decal)] [Space(13)] _DecalTexture ("Decal Texture", 2D) = "white" {}
		_DecalRotation ("Decal Rotation", Float) = 0
		_DecalScaleFromCenter ("Decal Scale From Center", Float) = 1
		_DecalScaleFromCenterNonUniform ("Decal Scale From Center Non Uniform", Vector) = (1,1,0,0)
		[Space(33)] [Header(Fake Decal)] [Space(13)] _FakeDecalDepthFade ("Fake Decal Depth Fade", Float) = 1
		_FakeDecalDepthFadeErosion ("Fake Decal Depth Fade Erosion", Float) = 0
		_FakeDecalDepthFadeErosionSmoothness ("Fake Decal Depth Fade Erosion Smoothness", Float) = 0.1
		_ErosionSmoothness ("Erosion Smoothness", Float) = 0.5
		[Space(33)] [Header(LUT)] [Space(13)] _LUT ("LUT", 2D) = "white" {}
		_LUTAmplitude ("LUT Amplitude", Float) = 1
		_LUTOffset ("LUT Offset", Float) = 0
		_LUTPanSpeed ("LUT Pan Speed", Float) = 0
		[Space(33)] [Header(AR)] [Space(13)] _Cull ("Cull", Float) = 2
		_Src ("Src", Float) = 5
		_Dst ("Dst", Float) = 10
		_ZWrite ("ZWrite", Float) = 0
		_ZTest ("ZTest", Float) = 2
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
		[ToggleUI] _ReceiveShadows ("Receive Shadows", Float) = 1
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
	//CustomEditor "UnityEditor.ShaderGraphLitGUI"
}