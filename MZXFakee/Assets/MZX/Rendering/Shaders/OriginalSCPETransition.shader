Shader "Hidden/SC Post Effects/Transition"
{
 Properties { _MainTex("Source",2D)="white"{} _Gradient("Original transition gradient",2D)="white"{} }
 // Reconstructed from the original SCPE runtime interface. Original GPU arithmetic
 // was not exported; the original gradient, progress and color drive this adapter.
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline"}
  Cull Off ZWrite Off ZTest Always
  Pass { Name "Transition"
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex VertTransition
   #pragma fragment FragTransition
   #pragma multi_compile_local _ _USE_DRAW_PROCEDURAL
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   TEXTURE2D(_BlitTexture);SAMPLER(sampler_BlitTexture);
   TEXTURE2D(_Gradient);SAMPLER(sampler_Gradient);
   float4 _Params, _TransitionColor, _BlitScaleBias;
   struct Input {float4 positionOS:POSITION;float2 uv:TEXCOORD0;uint vertexID:SV_VertexID;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Output {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
   Output VertTransition(Input i){
    Output o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    #if defined(_USE_DRAW_PROCEDURAL)
     float2 uv=float2((i.vertexID<<1)&2,i.vertexID&2);
     o.positionCS=float4(uv*2-1,0,1);
     #if UNITY_UV_STARTS_AT_TOP
      uv.y=1-uv.y;
     #endif
     o.uv=uv*_BlitScaleBias.xy+_BlitScaleBias.zw;
    #else
     o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=i.uv;
    #endif
    return o;
   }
   half4 FragTransition(Output i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    #if defined(_USE_DRAW_PROCEDURAL)
     half4 source=SAMPLE_TEXTURE2D(_BlitTexture,sampler_BlitTexture,i.uv);
    #else
     half4 source=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
    #endif
    float progress=saturate(_Params.x);
    float gradient=SAMPLE_TEXTURE2D(_Gradient,sampler_Gradient,i.uv).r;
    gradient=lerp(gradient,1-gradient,step(.5,_Params.y));
    float width=max(fwidth(gradient),.0001);
    float cover=smoothstep(gradient-width*.5,gradient+width*.5,progress);
    if(progress<=0)cover=0;if(progress>=1)cover=1;
    source.rgb=lerp(source.rgb,_TransitionColor.rgb,cover*saturate(_TransitionColor.a));
    return source;
   }
   ENDHLSL
  }
 }
 Fallback Off
}
