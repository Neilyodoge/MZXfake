Shader "HighlightPlus/Geometry/BlurOutline" {
Properties {





		_Color ("Color", Vector) = (1,1,0,1)
		_BlurScale ("Blur Scale", Float) = 2
		_BlurScaleFirstHoriz ("Blur Scale First Horiz", Float) = 4
	




}
// Unity 2022 implementation reconstructed from original runtime interfaces.
// Original compiled GPU-program equivalence remains unverified.

HLSLINCLUDE
#include "UnityCG.cginc"
sampler2D _MainTex,_BlurredTex,_CameraDepthTexture,_DownsampledDepth,_BlueNoise;
float4 _MainTex_TexelSize,_MiscData,_VFRTSize,_ScatteringData,_ScatteringTint;
float _BlurScale,_ResampleScale,_BlurScaleFirstHoriz;
struct FS {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
FS FullVert(appdata_img v){FS o;o.pos=float4(v.vertex.xy,0,1);o.uv=v.texcoord;return o;}
float WeightDepth(float2 uv,float2 center){
    float d=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
    float c=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,center));
    return exp(-abs(d-c)/max(_MiscData.z,0.0001));
}
float4 Blur(float2 uv,float2 axis){
    float2 offset=axis*max(_BlurScale,0.1)*abs(_MainTex_TexelSize.xy);
    float4 result=tex2D(_MainTex,uv)*0.227027;float sum=0.227027;
    [unroll]for(int k=1;k<=2;k++){
        float w=k==1?0.316216:0.070270;float f=k==1?1.384615:3.230769;
        float2 a=uv+offset*f,b=uv-offset*f;
        float wa=w,wb=w;
        #if defined(EDGE_PRESERVE) || defined(EDGE_PRESERVE_UPSCALING)
        wa*=WeightDepth(a,uv);wb*=WeightDepth(b,uv);
        #endif
        result+=tex2D(_MainTex,a)*wa+tex2D(_MainTex,b)*wb;sum+=wa+wb;
    }return result/max(sum,0.00001);
}
float4 BlurH(FS i):SV_Target{return Blur(i.uv,float2(1,0));}
float4 BlurV(FS i):SV_Target{return Blur(i.uv,float2(0,1));}
float4 Copy(FS i):SV_Target{return tex2D(_MainTex,i.uv);}
float4 Depth(FS i):SV_Target{
    float2 d=abs(_MainTex_TexelSize.xy)*0.5;
    float z=SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,i.uv);
    [unroll]for(int y=-1;y<=1;y+=2)[unroll]for(int x=-1;x<=1;x+=2){
        float s=SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,i.uv+float2(x,y)*d);
        #if UNITY_REVERSED_Z
        z=max(z,s);
        #else
        z=min(z,s);
        #endif
    }return z;
}
float4 Resample(FS i):SV_Target{
    float2 d=abs(_MainTex_TexelSize.xy);
    return (tex2D(_MainTex,i.uv+d)+tex2D(_MainTex,i.uv-d)+tex2D(_MainTex,i.uv+float2(d.x,-d.y))+tex2D(_MainTex,i.uv+float2(-d.x,d.y)))*0.25;
}
float4 Combine(FS i):SV_Target {return Resample(i)+tex2D(_BlurredTex,i.uv);}
float4 Prefilter(FS i):SV_Target {
    float4 c=Resample(i);float l=max(c.r,max(c.g,c.b));
    c.rgb*=max(0,l-_ScatteringData.x)/max(l,0.00001);return c;
}
float4 Scatter(FS i):SV_Target {float4 c=tex2D(_MainTex,i.uv);return float4(c.rgb*_ScatteringTint.rgb*_ScatteringData.y*_ScatteringData.w,0);}
ENDHLSL
SubShader { Tags { "RenderPipeline"="UniversalPipeline" } Cull Off ZWrite Off ZTest Always
Pass { Name "Horizontal"

HLSLPROGRAM
#pragma target 3.5
#pragma vertex FullVert
#pragma fragment BlurH

ENDHLSL
}
Pass { Name "Vertical"

HLSLPROGRAM
#pragma target 3.5
#pragma vertex FullVert
#pragma fragment BlurV

ENDHLSL
}
Pass { Name "Resample"

HLSLPROGRAM
#pragma target 3.5
#pragma vertex FullVert
#pragma fragment Resample

ENDHLSL
}
Pass { Name "InitialResample"

HLSLPROGRAM
#pragma target 3.5
#pragma vertex FullVert
#pragma fragment Resample

ENDHLSL
}
}
Fallback Off
}
