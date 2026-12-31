Shader "MZX Snow/NatureManufacture/URP/Ice/Ice Specular Lit Cover" {
Properties {

		_DeepColor ("Deep Color", Vector) = (0,0,0,0)
		_BaseColor ("Ice Base Color", Vector) = (1,1,1,0)
		[NoScaleOffset] _BaseColorMap ("Ice Base Map", 2D) = "white" {}
		[ToggleUI] _BaseUsePlanarUV ("Ice Base Use Planar UV", Float) = 0
		_BaseTilingOffset ("Ice Base Tiling and Offset", Vector) = (1,1,0,0)
		_IceNoiseScale ("Ice Noise Scale", Float) = 3
		_IceNoiseContrast ("Ice Noise Contrast", Float) = 1
		_IceNoisePower ("Ice Noise Power", Float) = 1
		[NoScaleOffset] [Normal] _BaseNormalMap ("Ice Normal Map", 2D) = "bump" {}
		_BaseNormalScale ("Ice Base Normal Scale", Range(0, 8)) = 0.3
		[NoScaleOffset] _IceNoiseNormal ("Ice Noise Normal", 2D) = "white" {}
		_NoiseNormalScale ("Ice Noise Normal Scale", Range(0, 8)) = 0.05
		_BaseSpecular ("Ice Base Specular", Range(0, 1)) = 0.1
		_BaseAO ("Ice Base AO", Range(0, 1)) = 1
		_IceSmoothness ("Ice Smoothness", Range(0, 1)) = 0.9
		_IceCrackSmoothness ("Ice Crack Smoothness", Range(0, 1)) = 0.2
		_IceNoiseSmoothness ("Ice Noise Smoothness", Range(0, 1)) = 0.9
		[NoScaleOffset] _ParalaxMap ("Ice Parallax Map", 2D) = "black" {}
		_ParalaxOffset ("Ice Parallax Offset", Float) = 0
		_IceParallaxSteps ("Ice Parallax Steps", Float) = 40
		_IceDepth ("Ice Parallax Depth", Float) = -0.1
		_ParallaxFalloff ("Ice Parallax Falloff", Range(0, 1)) = 0.6
		_IceParallaxNoiseScale ("Ice Parallax Noise Scale", Float) = 3
		_IceParallaxNoiseMin ("Ice Parallax Noise Remap Min", Range(0, 1)) = 0
		_IceParallaxNoiseMax ("Ice Parallax Noise Remap Max", Range(0, 1)) = 1
		[NoScaleOffset] _CoverMaskA ("Cover Mask (A)", 2D) = "white" {}
		_CoverMaskPower ("Cover Mask Power", Range(0, 10)) = 1
		_Cover_Amount_Grow_Speed ("Cover Amount Grow Speed", Range(0, 3)) = 3
		_Cover_Amount ("Cover Amount", Range(0, 2)) = 2
		_Cover_Max_Angle ("Cover Max Angle", Range(0.001, 90)) = 35
		_Cover_Min_Height ("Cover Min Height", Float) = -10000
		_Cover_Min_Height_Blending ("Cover Min Height Blending", Range(0, 500)) = 1
		_CoverHardness ("Cover Hardness", Range(0, 10)) = 5
		_CoverBaseColor ("Cover Base Color", Vector) = (1,1,1,0)
		[NoScaleOffset] _CoverBaseColorMap ("Cover Base Map", 2D) = "white" {}
		[ToggleUI] _CoverUsePlanarUV ("Cover Use Planar UV", Float) = 1
		_CoverTilingOffset ("Cover Tiling Offset", Vector) = (1,1,0,0)
		[NoScaleOffset] [Normal] _CoverNormalMap ("Cover Normal Map", 2D) = "bump" {}
		_CoverNormalScale ("Cover Normal Scale", Range(0, 8)) = 1
		_CoverHeightMapMin ("Cover Height Map Min", Float) = 0
		_CoverHeightMapMax ("Cover Height Map Max", Float) = 1
		_CoverHeightMapOffset ("Cover Height Map Offset", Float) = 0
		[NoScaleOffset] _CoverMaskMap ("Cover Mask Map SP(R) AO(G) H(B) SM(A)", 2D) = "white" {}
		_CoverSpecular ("Cover Specular", Range(0, 1)) = 1
		_CoverAORemapMin ("Cover AO Remap Min", Range(0, 1)) = 0
		_CoverAORemapMax ("Cover AO Remap Max", Range(0, 1)) = 1
		_CoverSmoothnessRemapMin ("Cover Smoothness Remap Min", Range(0, 1)) = 0
		_CoverSmoothnessRemapMax ("Cover Smoothness Remap Max", Range(0, 1)) = 1
		[NoScaleOffset] _DetailMap ("Detail Map Base (R) Ny(G) Sm(B) Nx(A)", 2D) = "white" {}
		_DetailTilingOffset ("Detail Tiling Offset", Vector) = (1,1,0,0)
		_DetailAlbedoScale ("Detail Albedo Scale", Range(0, 2)) = 0
		_DetailNormalScale ("Detail Normal Scale", Range(0, 2)) = 0
		_DetailSmoothnessScale ("Detail Smoothness Scale", Range(0, 2)) = 0
		_WetColor ("Wet Color Vertex(R)", Vector) = (0.7735849,0.7735849,0.7735849,0)
		_WetSmoothness ("Wet Smoothness Vertex(R)", Range(0, 1)) = 1
		[Toggle] _USEDYNAMICCOVERTSTATICMASKF ("Use Dynamic Cover (T) Static Mask (F)", Float) = 1
		[HideInInspector] _WorkflowMode ("_WorkflowMode", Float) = 0
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 1
		[HideInInspector] _ReceiveShadows ("_ReceiveShadows", Float) = 1
		[HideInInspector] _Surface ("_Surface", Float) = 0
		[HideInInspector] _Blend ("_Blend", Float) = 0
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 1
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 1
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 2
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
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