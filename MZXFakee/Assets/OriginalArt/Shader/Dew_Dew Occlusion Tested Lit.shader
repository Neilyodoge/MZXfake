Shader "MZX Snow/Dew/Dew Occlusion Tested Lit" {
Properties {

		_WorkflowMode ("WorkflowMode", Float) = 1
		_BaseMap ("Albedo", 2D) = "white" {}
		_BaseColor ("Color", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_MetallicGlossMap ("Metallic", 2D) = "white" {}
		_SpecColor ("Specular", Vector) = (0.2,0.2,0.2,1)
		_SpecGlossMap ("Specular", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Scale", Range(0.005, 0.08)) = 0.005
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Strength", Range(0, 1)) = 1
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		[HDR] _EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMapScale ("Scale", Range(0, 2)) = 1
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "linearGrey" {}
		_DetailNormalMapScale ("Scale", Range(0, 2)) = 1
		[Normal] _DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[HideInInspector] _ClearCoatMask ("_ClearCoatMask", Float) = 0
		[HideInInspector] _ClearCoatSmoothness ("_ClearCoatSmoothness", Float) = 0
		_Surface ("__surface", Float) = 0
		_Blend ("__blend", Float) = 0
		_Cull ("__cull", Float) = 2
		[ToggleUI] _AlphaClip ("__clip", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("__srcA", Float) = 1
		[HideInInspector] _DstBlendAlpha ("__dstA", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _AlphaToMask ("__alphaToMask", Float) = 0
		[HideInInspector] _AddPrecomputedVelocity ("_AddPrecomputedVelocity", Float) = 0
		[ToggleUI] _ReceiveShadows ("Receive Shadows", Float) = 1
		_QueueOffset ("Queue offset", Float) = 0
		[HideInInspector] _MainTex ("BaseMap", 2D) = "white" {}
		[HideInInspector] _Color ("Base Color", Vector) = (1,1,1,1)
		[HideInInspector] _GlossMapScale ("Smoothness", Float) = 0
		[HideInInspector] _Glossiness ("Smoothness", Float) = 0
		[HideInInspector] _GlossyReflections ("EnvironmentReflections", Float) = 0
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	
 _SnowMain ("Restored source main texture", 2D) = "white" {}
 _SnowNoise ("Restored source noise", 2D) = "white" {}
 _SnowRamp ("Restored source ramp", 2D) = "white" {}
 _SnowNormal ("Restored source normal", 2D) = "bump" {}
 _SnowTint ("Restored source tint", Color) = (1,1,1,1)
 _SnowEmission ("Restored source emission", Float) = 0
 _SnowNormalStrength ("Restored source normal strength", Float) = 0
 _SnowSmoothness ("Restored source smoothness", Range(0,1)) = .5
 _SnowRefraction ("Restored source refraction", Float) = 0
 _SnowOpacity ("Restored source opacity", Float) = 1
 _SnowSpeed ("Restored source movement", Float) = .1
 _SnowMode ("Restored source family", Float) = 0

}
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass {Name "SnowForward" Tags {"LightMode"="UniversalForward"}
ZWrite On
Cull Back

 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
 TEXTURE2D(_SnowMain);SAMPLER(sampler_SnowMain);
 TEXTURE2D(_SnowNoise);SAMPLER(sampler_SnowNoise);
 TEXTURE2D(_SnowRamp);SAMPLER(sampler_SnowRamp);
 TEXTURE2D(_SnowNormal);SAMPLER(sampler_SnowNormal);
 CBUFFER_START(UnityPerMaterial)
 float4 _SnowMain_ST,_SnowTint;
 float _SnowEmission,_SnowNormalStrength,_SnowSmoothness,_SnowRefraction,_SnowOpacity,_SnowSpeed,_SnowMode;
 CBUFFER_END
 struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 tangentOS:TANGENT;float2 uv:TEXCOORD0;float4 color:COLOR;};
 struct Varyings {float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float4 tangentWS:TEXCOORD2;float2 uv:TEXCOORD3;float4 color:COLOR;half fog:TEXCOORD4;};
 Varyings vert(Attributes i){Varyings o;VertexPositionInputs p=GetVertexPositionInputs(i.positionOS.xyz);VertexNormalInputs n=GetVertexNormalInputs(i.normalOS,i.tangentOS);o.positionCS=p.positionCS;o.positionWS=p.positionWS;o.normalWS=n.normalWS;o.tangentWS=float4(n.tangentWS,i.tangentOS.w*GetOddNegativeScale());o.uv=TRANSFORM_TEX(i.uv,_SnowMain);o.color=i.color;o.fog=ComputeFogFactor(p.positionCS.z);return o;}
 half4 frag(Varyings i):SV_Target
 {
  float2 uv=i.uv;
  if(_SnowMode>2.5){float n=SAMPLE_TEXTURE2D(_SnowNoise,sampler_SnowNoise,uv+float2(0,_Time.y*_SnowSpeed)).r;uv.x+= (n-.5)*.06;}
  half4 tex=SAMPLE_TEXTURE2D(_SnowMain,sampler_SnowMain,uv);half4 base=tex*_SnowTint;
  half3 nts=UnpackNormalScale(SAMPLE_TEXTURE2D(_SnowNormal,sampler_SnowNormal,uv),_SnowNormalStrength);
  half3 normal=normalize(i.normalWS);half3 tangent=normalize(i.tangentWS.xyz);half3 bitangent=cross(normal,tangent)*i.tangentWS.w;
  normal=normalize(nts.x*tangent+nts.y*bitangent+nts.z*normal);
  half3 view=SafeNormalize(GetCameraPositionWS()-i.positionWS);
  if(_SnowMode>1.5 && _SnowMode<2.5){half n=SAMPLE_TEXTURE2D(_SnowNoise,sampler_SnowNoise,uv).r;half f=pow(1-saturate(dot(normal,view)),2);half3 ramp=SAMPLE_TEXTURE2D(_SnowRamp,sampler_SnowRamp,float2(saturate(n*.6+f*.4),.5)).rgb;base.rgb=lerp(base.rgb,ramp*_SnowTint.rgb,.6);}
  InputData input=(InputData)0;input.positionWS=i.positionWS;input.normalWS=normal;input.viewDirectionWS=view;input.shadowCoord=TransformWorldToShadowCoord(i.positionWS);input.bakedGI=SampleSH(normal);input.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS);input.shadowMask=half4(1,1,1,1);
  SurfaceData surface=(SurfaceData)0;surface.albedo=base.rgb;surface.alpha=saturate(base.a*_SnowOpacity);surface.normalTS=half3(0,0,1);surface.smoothness=_SnowSmoothness;surface.occlusion=1;surface.emission=base.rgb*_SnowEmission;
  half4 c=UniversalFragmentPBR(input,surface);
  if(_SnowMode>2.5){c.rgb=base.rgb*(1+_SnowEmission);c.a*=i.color.a;}
  if(_SnowRefraction>0){float2 screen=GetNormalizedScreenSpaceUV(i.positionCS);half3 scene=SampleSceneColor(screen+normal.xz*_SnowRefraction*.015);c.rgb=lerp(scene,c.rgb,saturate(surface.alpha+.15));}
  c.rgb=MixFog(c.rgb,i.fog);c.a=surface.alpha;return c;
 }
 ENDHLSL

}
}
}