Shader "Hidden/SC Post Effects/Sharpen"
{
    Properties { _MainTex ("Source", 2D) = "white" {} }
    HLSLINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex;
    float4 _MainTex_TexelSize, _Params;
    // Recovered SCPE interface: x amount, y sample radius, z contrast; pass 0/1 modes.
    // Unity 2022 reconstruction; original compiled GPU-program equivalence is pending.
    float Luminance(float3 color) { return dot(color, float3(0.2126,0.7152,0.0722)); }
    float4 LuminanceEnhancement(v2f_img input) : SV_Target
    {
        float4 center=tex2D(_MainTex,input.uv);
        float2 offset=abs(_MainTex_TexelSize.xy)*max(0.1,_Params.y);
        float3 blur=(tex2D(_MainTex,input.uv+offset).rgb+
                     tex2D(_MainTex,input.uv-offset).rgb+
                     tex2D(_MainTex,input.uv+float2(offset.x,-offset.y)).rgb+
                     tex2D(_MainTex,input.uv+float2(-offset.x,offset.y)).rgb)*0.25;
        float detail=Luminance(center.rgb)-Luminance(blur);
        float limit=lerp(0.05,0.5,saturate(_Params.z));
        float enhancement=clamp(detail,-limit,limit)*saturate(_Params.x);
        return float4(max(0,center.rgb+enhancement),center.a);
    }
    float4 ContrastAdaptive(v2f_img input) : SV_Target
    {
        float2 offset=abs(_MainTex_TexelSize.xy)*max(0.1,_Params.y);
        float4 center=tex2D(_MainTex,input.uv);
        float3 sum=0,minColor=center.rgb,maxColor=center.rgb;
        [unroll] for(int y=-1;y<=1;y++)
        [unroll] for(int x=-1;x<=1;x++)
        {
            float3 color=tex2D(_MainTex,input.uv+float2(x,y)*offset).rgb;
            sum+=color;minColor=min(minColor,color);maxColor=max(maxColor,color);
        }
        float3 range=maxColor-minColor;
        float contrast=Luminance(range);
        float gain=saturate(_Params.x)*lerp(1.0,saturate(1.0-contrast),saturate(_Params.z));
        float3 result=center.rgb+(center.rgb-sum/9.0)*gain;
        return float4(clamp(result,max(0,minColor-range*0.25),maxColor+range*0.25),center.a);
    }
    ENDHLSL
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            Name "Luminance Enhancement"
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment LuminanceEnhancement
            ENDHLSL
        }
        Pass
        {
            Name "Contrast Adaptive"
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment ContrastAdaptive
            ENDHLSL
        }
    }
    Fallback Off
}
