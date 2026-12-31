// Original graph was not exported. Scale is an explicit compatibility mapping,
// not a claim that recovered Distortionpower is a pixel count.
half4 Fragment(Varyings i):SV_Target{
 half4 encoded=SAMPLE_TEXTURE2D(_NormalMap,sampler_NormalMap,i.uv*_NormalMap_ST.xy+_NormalMap_ST.zw);
 float3 normal=UnpackNormal(encoded);
 float2 screen=i.screen.xy/max(i.screen.w,.0001);
 float soft=FadeDepth(i,1/max(_InvFade,.001));
 half alpha=saturate(i.color.a)*soft*_MZXOriginalNormalBound;
 float2 offset=normal.xy*_Distortionpower*_MZXOriginalDistortionScale*alpha;
 half3 color=SampleSceneColor(saturate(screen+offset));
 return half4(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),alpha);
}
