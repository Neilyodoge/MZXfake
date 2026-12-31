Shader "HighlightPlus/Geometry/Outline" {
Properties {





		_MainTex ("Texture", 2D) = "white" {}
		_OutlineWidth ("Outline Offset", Float) = 0.01
		_OutlineGradientTex ("Outline Gradient Tex", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_Cull ("Cull Mode", Float) = 2
		_ConstantWidth ("Constant Width", Float) = 1
		_OutlineZTest ("ZTest", Float) = 4
		_CutOff ("CutOff", Float) = 0.5
		_OutlineStencilComp ("Stencil Comp", Float) = 6
	














}
// Unity 2022 implementation reconstructed from original runtime interfaces.
// Original compiled GPU-program equivalence remains unverified.

HLSLINCLUDE
#include "UnityCG.cginc"
sampler2D _MainTex,_NoiseTex,_OutlineGradientTex,_OverlayTexture,_HPComposeGlowFinal,_HPComposeOutlineFinal;
float4 _MainTex_ST,_Color,_OverlayColor,_OverlayData,_OverlayHitPosData,_OverlayTextureScrolling,_InnerGlowColor,_SeeThroughTintColor,_SeeThroughBorderColor,_Debug,_Flip;
float _CutOff,_OutlineWidth,_ConstantWidth,_SeeThrough,_SeeThroughBorderWidth,_InnerGlowWidth,_OverlayHitStartTime,_OutlineSharpness;
UNITY_INSTANCING_BUFFER_START(HP)
UNITY_DEFINE_INSTANCED_PROP(float4,_OutlineDirection)
UNITY_DEFINE_INSTANCED_PROP(float4,_GlowDirection)
UNITY_DEFINE_INSTANCED_PROP(float4,_GlowColor)
UNITY_DEFINE_INSTANCED_PROP(float4,_Glow)
UNITY_INSTANCING_BUFFER_END(HP)
float4 _OutlineColor,_Glow2;
struct HA {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct HV {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 normal:TEXCOORD1;float3 world:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO};
HV Geometry(HA v,float width,float2 direction) {
    HV o;UNITY_SETUP_INSTANCE_ID(v);UNITY_TRANSFER_INSTANCE_ID(v,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float4 expanded=v.vertex;expanded.xyz+=v.normal*width;
    float4 clip=UnityObjectToClipPos(expanded);
    float4 orig=UnityObjectToClipPos(v.vertex);
    clip.xy=lerp(clip.xy,orig.xy+(clip.xy-orig.xy)*orig.w,saturate(_ConstantWidth));
    clip.xy+=direction*width*clip.w;
    o.pos=clip;o.uv=TRANSFORM_TEX(v.uv,_MainTex);o.normal=UnityObjectToWorldNormal(v.normal);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;return o;
}
HV BaseVert(HA v){return Geometry(v,0,0);}
HV OutlineVert(HA v){UNITY_SETUP_INSTANCE_ID(v);return Geometry(v,_OutlineWidth,UNITY_ACCESS_INSTANCED_PROP(HP,_OutlineDirection).xy);}
HV GlowVert(HA v){UNITY_SETUP_INSTANCE_ID(v);float4 g=UNITY_ACCESS_INSTANCED_PROP(HP,_Glow);return Geometry(v,g.y+_Glow2.x,UNITY_ACCESS_INSTANCED_PROP(HP,_GlowDirection).xy);}
HV BorderVert(HA v){return Geometry(v,_SeeThroughBorderWidth,0);}
void ClipAlpha(HV i){
    #if defined(HP_ALPHACLIP)
    clip(tex2D(_MainTex,i.uv).a-_CutOff);
    #endif
}
float4 Zero(HV i):SV_Target {ClipAlpha(i);return 0;}
float4 Solid(HV i):SV_Target {ClipAlpha(i);return _Color;}
float4 Outline(HV i):SV_Target {ClipAlpha(i);float4 c=_OutlineColor;
    #if defined(HP_OUTLINE_GRADIENT_WS)
    c*=tex2D(_OutlineGradientTex,float2(i.world.y,0.5));
    #elif defined(HP_OUTLINE_GRADIENT_LS)
    c*=tex2D(_OutlineGradientTex,float2(i.uv.y,0.5));
    #endif
    return c;}
float4 Glow(HV i):SV_Target {UNITY_SETUP_INSTANCE_ID(i);ClipAlpha(i);float4 c=UNITY_ACCESS_INSTANCED_PROP(HP,_GlowColor);c.a*=UNITY_ACCESS_INSTANCED_PROP(HP,_Glow).x;return c;}
float4 Inner(HV i):SV_Target {ClipAlpha(i);float3 view=normalize(_WorldSpaceCameraPos-i.world);float edge=pow(1-abs(dot(normalize(i.normal),view)),max(0.01,_InnerGlowWidth));return float4(_InnerGlowColor.rgb,_InnerGlowColor.a*edge);}
float4 Overlay(HV i):SV_Target {ClipAlpha(i);float4 color=_OverlayColor;float2 uv=i.uv*max(_OverlayData.w,0.0001)+_OverlayTextureScrolling.xy*_Time.y;
    color*=tex2D(_OverlayTexture,uv);color.a*=lerp(1,0.5+0.5*sin(_Time.y*_OverlayData.x),saturate(_OverlayData.z));
    if(_OverlayHitPosData.w>0){float r=distance(i.world,_OverlayHitPosData.xyz)/_OverlayHitPosData.w;color.a*=saturate(1-r);}return color;}
float4 See(HV i):SV_Target {ClipAlpha(i);return float4(_SeeThroughTintColor.rgb,_SeeThroughTintColor.a*_SeeThrough);}
float4 Border(HV i):SV_Target {ClipAlpha(i);return _SeeThroughBorderColor;}
float4 Target(HV i):SV_Target {return tex2D(_MainTex,i.uv)*_Color;}
float4 ComposeGlow(HV i):SV_Target {float4 c=tex2D(_HPComposeGlowFinal,i.uv);return c+_Debug;}
float4 ComposeOutline(HV i):SV_Target {float4 c=tex2D(_HPComposeOutlineFinal,i.uv);c.a=saturate(c.a*max(1,_OutlineSharpness));return c+_Debug;}
HV ClearVert(HA v){HV o=(HV)0;o.pos=float4(v.vertex.xy*2,0,1);return o;}
ENDHLSL
SubShader { Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" } ZWrite Off
Pass { Name "Outline"
Cull [_Cull] ZTest [_OutlineZTest] Blend SrcAlpha OneMinusSrcAlpha Stencil { Ref 2 Comp [_OutlineStencilComp] ReadMask 3 }
HLSLPROGRAM
#pragma target 3.5
#pragma vertex OutlineVert
#pragma fragment Outline
#pragma multi_compile_instancing
#pragma multi_compile_local _ HP_ALPHACLIP
#pragma multi_compile_local _ HP_OUTLINE_GRADIENT_WS HP_OUTLINE_GRADIENT_LS
ENDHLSL
}
Pass { Name "OutlineMask"
Cull [_Cull] ZTest [_OutlineZTest] ColorMask 0 Stencil { Ref 2 Comp Always Pass Replace WriteMask 3 }
HLSLPROGRAM
#pragma target 3.5
#pragma vertex BaseVert
#pragma fragment Zero
#pragma multi_compile_instancing
#pragma multi_compile_local _ HP_ALPHACLIP
#pragma multi_compile_local _ HP_OUTLINE_GRADIENT_WS HP_OUTLINE_GRADIENT_LS
ENDHLSL
}
}
Fallback Off
}
