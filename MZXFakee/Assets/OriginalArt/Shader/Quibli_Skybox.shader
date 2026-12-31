Shader "Quibli/Skybox" {
Properties {

		[Gradient(1024)] _Gradient ("Gradient", 2D) = "white" {}
		[Space] _Intensity ("Intensity", Range(0, 5)) = 1
		_Exponent ("Exponent", Range(0, 5)) = 1
		[Space] _DirectionYaw ("Direction X angle", Range(0, 1)) = 0
		_DirectionPitch ("Direction Y angle", Range(0, 1)) = 0
	
}

SubShader {
 Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Gradient);SAMPLER(sampler_Gradient);
 CBUFFER_START(UnityPerMaterial)
 float _Intensity,_Exponent,_DirectionYaw,_DirectionPitch;
 CBUFFER_END
 struct Attributes{float3 positionOS:POSITION;};struct Varyings{float4 positionCS:SV_POSITION;float3 direction:TEXCOORD0;};
 Varyings vert(Attributes i){Varyings o;o.positionCS=TransformObjectToHClip(i.positionOS);o.direction=TransformObjectToWorldDir(i.positionOS);return o;}
 half4 frag(Varyings i):SV_Target{
  float yaw=_DirectionYaw*6.283185,pitch=_DirectionPitch*3.14159;
  float3 axis=float3(cos(yaw)*sin(pitch),cos(pitch),sin(yaw)*sin(pitch));
  float height=pow(saturate(dot(normalize(i.direction),axis)*.5+.5),max(.001,_Exponent));
  return half4(SAMPLE_TEXTURE2D(_Gradient,sampler_Gradient,float2(height,.5)).rgb*_Intensity,1);
 }
 ENDHLSL
 }
}
}