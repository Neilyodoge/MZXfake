Shader "Dew/Dew Post Processing" {
Properties {


		[Toggle(ENABLED)] __enabled ("Enabled", Float) = 1
		[MainTex] [HideInInspector] _MainTex ("Base Map", 2D) = "white" {}
		_HighlightedBoost ("Highlighted Boost", Float) = 100
		[HDR] _Color ("Color", Vector) = (1,1,1,1)
		_Thickness ("Thickness", Float) = 0
		[HideInInspector] _ThicknessMultiplier ("Thickness Multiplier", Float) = 1
		[HideInInspector] _OutlineMultiplier ("Thickness Multiplier", Float) = 1
		[HideInInspector] _CartoonOutline ("_CartoonOutline", Float) = 0
		_DepthTightening ("Depth Tightening", Float) = 0
		_DepthStrength ("Depth Strength", Float) = 0
		_AcuteAngleStartDot ("Acute Angle Start Dot", Float) = 0
		_AcuteDepthThreshold ("Acute Depth Threshold", Float) = 0
		_DepthThreshold ("Depth Threshold", Float) = 0
		_NormalTightening ("Normal Tightening", Float) = 0
		_NormalStrength ("Normal Strength", Float) = 0
		_NormalAdjustNearDepth ("Normal Adjust Near Depth", Float) = 0
		_NormalAdjustFarDepth ("Normal Adjust Far Depth", Float) = 0
		_NormalFarThreshold ("Normal Far Threshold", Float) = 0
		_NormalThreshold ("Normal Threshold", Float) = 0
		[HideInInspector] _VFIntensity ("Vertical Fog Intensity", Float) = 0
		[HideInInspector] _VFIntensityBottom ("Vertical Fog Intensity", Float) = 0
		[HideInInspector] _VFColor ("Vertical Fog Color", Vector) = (0,0,0,1)
		[HideInInspector] _VFRange ("Vertical Fog Range", Vector) = (0,100,0,0)
		[HideInInspector] _VFRangeBottom ("Vertical Fog Range Bottom", Vector) = (-99999,-99998,0,0)
		[HideInInspector] _VFNoise ("Vertical Fog Noise", 2D) = "white" {}
		[HideInInspector] _VFNoiseScale ("Vertical Fog Noise Scale", Vector) = (0,100,0,0)
		[HideInInspector] _VFNoiseWeight ("Vertical Fog Noise Weight", Float) = 0
		[HideInInspector] _VFNoiseScroll ("Vertical Fog Noise Weight", Vector) = (0,0,0,0)
	

}
// Unity 2022 implementation reconstructed from original runtime interfaces.
// Original compiled GPU-program equivalence remains unverified.

SubShader { Tags { "RenderPipeline"="UniversalPipeline" } Cull Off ZWrite Off ZTest Always
Pass { Name "DewPostProcess" HLSLPROGRAM
#pragma target 3.5
#pragma vertex Vert
#pragma fragment Frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
TEXTURE2D(_VFNoise); SAMPLER(sampler_VFNoise);
float4 _Color,_VFColor,_VFRange,_VFRangeBottom,_VFNoiseScale,_VFNoiseScroll,_BlitTexture_TexelSize;
float _Thickness,_ThicknessMultiplier,_OutlineMultiplier,_DepthThreshold,_DepthStrength,_NormalThreshold,_NormalStrength,_CartoonOutline;
float _VFIntensity,_VFIntensityBottom,_VFNoiseWeight;int _VFSteps;
float4x4 _ViewProjectInverse;
half4 Frag(Varyings i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float2 uv=i.texcoord;half4 color=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv);
    float raw=SampleSceneDepth(uv);float depth=LinearEyeDepth(raw,_ZBufferParams);
    float2 delta=_BlitTexture_TexelSize.xy*max(0,_Thickness*_ThicknessMultiplier);
    float3 normal=SampleSceneNormals(uv);float de=0,ne=0;
    [unroll]for(int y=-1;y<=1;y+=2)[unroll]for(int x=-1;x<=1;x+=2){
        float2 sampleUV=uv+float2(x,y)*delta;
        float d=LinearEyeDepth(SampleSceneDepth(sampleUV),_ZBufferParams);
        de=max(de,abs(d-depth)/max(depth,0.01));ne=max(ne,length(SampleSceneNormals(sampleUV)-normal));
    }
    float edge=saturate(max(max(0,de-_DepthThreshold)*_DepthStrength,max(0,ne-_NormalThreshold)*_NormalStrength)*_OutlineMultiplier);
    color.rgb=lerp(color.rgb,_Color.rgb,edge*saturate(_CartoonOutline));
    #if !UNITY_REVERSED_Z
    raw=lerp(UNITY_NEAR_CLIP_VALUE,1,raw);
    #endif
    float3 world=ComputeWorldSpacePosition(uv,raw,_ViewProjectInverse);
    float3 ro=_WorldSpaceCameraPos;float travel=distance(ro,world);
    int steps=clamp(_VFSteps,1,32);float density=0;
    [loop]for(int s=0;s<32;s++){
        if(s>=steps)break;float3 p=lerp(ro,world,(s+0.5)/steps);
        float top=saturate((p.y-_VFRange.x)/max(_VFRange.y-_VFRange.x,0.0001))*_VFIntensity;
        float bottom=(1-saturate((p.y-_VFRangeBottom.x)/max(_VFRangeBottom.y-_VFRangeBottom.x,0.0001)))*_VFIntensityBottom;
        float noise=SAMPLE_TEXTURE2D_LOD(_VFNoise,sampler_VFNoise,p.xz*_VFNoiseScale.xy+_Time.y*_VFNoiseScroll.xy,0).r;
        density+=(top+bottom)*lerp(1,noise,saturate(_VFNoiseWeight));
    }
    float opacity=1-exp(-density*travel/max(1,steps));color.rgb=lerp(color.rgb,_VFColor.rgb,saturate(opacity));return color;
}
ENDHLSL }
}

Fallback Off
}
