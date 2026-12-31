Shader "Hidden/MZX/VerificationDepthProbe"{
Properties{_MZXDepthTexture("Depth attachment",2D)="black"{}}
SubShader{Tags{"RenderPipeline"="UniversalPipeline"}Pass{ZTest Always ZWrite Off Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D_FLOAT(_MZXDepthTexture);SAMPLER(sampler_MZXDepthTexture);
struct A{float4 vertex:POSITION;float2 uv:TEXCOORD0;};
struct V{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
V vert(A i){V o;o.vertex=TransformObjectToHClip(i.vertex.xyz);o.uv=i.uv;return o;}
half4 frag(V i):SV_Target{
 float d=SAMPLE_TEXTURE2D(_MZXDepthTexture,sampler_MZXDepthTexture,i.uv).r;
#if UNITY_REVERSED_Z
 float visible=step(.00001,d);
#else
 float visible=1-step(.99999,d);
#endif
 return half4(visible,visible,visible,1);
}
ENDHLSL
}}}
