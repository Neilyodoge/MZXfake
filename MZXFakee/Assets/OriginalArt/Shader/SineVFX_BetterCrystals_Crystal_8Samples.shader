Shader "MZX Snow/SineVFX/BetterCrystals/Crystal_8Samples" {
Properties {

		Vector1_fe56c97684ff456fa23df48b30b4ecf3 ("MASTER Emission", Float) = 1
		[NoScaleOffset] _Thickness ("Mask", 2D) = "white" {}
		Vector2_09f358951cff4d4c899963920e518eae ("Main Textures Scale UV", Vector) = (1,1,0,0)
		_Step_Length ("Step Length", Float) = 1
		[ToggleUI] _World_Or_Local ("World Or Local", Float) = 0
		[ToggleUI] Boolean_91260987e0c147b79b1a75a7720e7e32 ("Local One To One Scale", Float) = 0
		Vector1_4b6be30c4d4e4a15a95681787c9ce9c0 ("Normal Spherical", Range(0, 1)) = 0
		[NoScaleOffset] [Normal] _SurfaceNormal ("SurfaceNormal", 2D) = "bump" {}
		_SurfaceNormalStrength ("SurfaceNormalStrength", Range(0, 10)) = 1
		[NoScaleOffset] _MS ("MetallicSmoothness", 2D) = "white" {}
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0
		_TestP1 ("Refraction", Float) = 2
		[ToggleUI] Boolean_1c5a851ce6624fd4b5a35a176be18714 ("Refraction Surface Noise Enabled", Float) = 0
		Vector1_8553fcc6dd894aa58ad41a33f56b47ba ("Refraction Surface Noise Negate", Range(0, 1)) = 0
		[NoScaleOffset] Texture2D_2de354cb12ac46fca9b64be97c2b0aa3 ("Refraction Surface Noise", 2D) = "white" {}
		Vector1_746d020fdf284832ac1caf098b8726b1 ("Refraction Surface Noise Scale", Float) = 1
		Vector1_1d44e4cc65884a80841f2262696ac363 ("Refraction Surface Noise Parallax", Float) = 0
		[NoScaleOffset] _CustomVolumeNoise ("Volume Noise", 2D) = "white" {}
		_TestP2 ("Volume Noise Scale", Float) = 0.5
		Vector3_afabd58825364584bbcccf7824928f52 ("Volume Noise Offset", Vector) = (0,0,0,0)
		_NoisePow ("Volume Noise Exp", Range(0.2, 8)) = 2
		_NoiseS ("Volume Noise Multiply", Float) = 4
		[NoScaleOffset] _CutoutNoise ("Volume Noise 2", 2D) = "black" {}
		_TestP5 ("Volume Noise 2 Scale", Float) = 1
		_TestP4 ("Volume Noise 2 Exp", Range(0.1, 10)) = 1
		_TestP6 ("Volume Noise 2 Multiply", Float) = 1
		Vector1_f9d59b2bae324e1a86e8cba6969f01d7 ("Volume Noise 2 Intersect", Range(0, 1)) = 0
		[NoScaleOffset] _Ramp ("Ramp", 2D) = "white" {}
		_Final_Power ("Ramp Emission Power", Float) = 1
		_Ramp_Exp ("Ramp Exp", Range(0.2, 8)) = 2
		Vector1_ed4f9a816f734c2c9bc91a66e4819008 ("Ramp Main Mask Exp", Range(0.2, 8)) = 1
		_Ramp_Color_Tint ("Ramp Color Tint", Vector) = (1,1,1,1)
		Vector1_eeb7678b0dbf460b82e5fbb15339f864 ("Ramp Fresnel Exp", Range(0.2, 8)) = 1
		_FP2 ("Ramp Fresnel Exp 2", Range(0.2, 8)) = 1
		_Fadd ("Ramp Fresnel Negate", Range(0, 1)) = 0.75
		_Desaturate_Amount ("Desaturate Amount", Range(0, 1)) = 0
		_Desaturate_Fresnel_Exp_2 ("Desaturate Fresnel Exp 2", Range(0.2, 8)) = 2
		_Desaturate_Fresnel_Exp ("Desaturate Fresnel Exp", Range(0.2, 8)) = 2
		_Desaturate_Lighten ("Desaturate Lighten", Range(0, 2)) = 0
		Vector1_7201ad468b204e8ebd6e136d56519f03 ("Desaturate Thickness", Range(0, 1)) = 0
		[ToggleUI] Boolean_bdac3b5b68634e478668c8eab270e820 ("Thickness Invert", Float) = 0
		Vector1_be97424e49f342eda01f40076c037996 ("Thickness Exp", Range(0.2, 8)) = 1
		Vector1_332c0ee36b1f49f68ea6037aa04c5228 ("Thickness Exp 2", Range(0.2, 8)) = 1
		Vector1_d57b0467f48041b295149ed1074b4711 ("Thickness Negate", Range(0, 1)) = 0
		Vector1_a55b7f1cc2f042feab43c3fd2be4b689 ("Thickness Negate Fresnel", Range(0, 1)) = 0
		Vector1_a12ac76294214e05a2bc4937684b84b7 ("Edges Emission", Range(-1, 1)) = 0
		Vector1_91e4019c09794d1a9b77085b221abd41 ("Edges Parallax", Range(0, 16)) = 4
		Vector1_1e880f7600f14be49963aa37296fbc80 ("Edges Style", Range(0, 1)) = 0
		Vector1_9f1189b5f65d46eeaabb899d390ea6cf ("Edges Only On Masked", Range(0, 1)) = 0
		[ToggleUI] Boolean_ce96ad646aa44bb7aee82f3bfd417dae ("Edges Use Thickness Instead", Float) = 0
		Vector1_9fe64973e986404b85628be3ef4c9eeb ("Linear Mask Scale", Float) = 1
		Vector1_0bc4214c7b4a4878bcb91d16f0228f16 ("Linear Mask Negate", Range(0, 1)) = 0
		Vector1_c05ba65e3e6d4af6a224e4b14daa048b ("Linear Mask Offset", Float) = 0
		Vector3_f4bb37ba449e4c7fbd4efe8f79c684d7 ("Linear Mask Vector", Vector) = (0,1,0,0)
		Vector3_c0e02a42c46346dea376e8fc925c6855 ("Linear Mask Vector World Offset", Vector) = (0,0,0,0)
		[NoScaleOffset] Texture2D_1dc45479ac5a444c9110201811c738dd ("Blend Mask", 2D) = "white" {}
		Vector1_0e3f9de81aa14b7ab147528998f12fdf ("Blend Mask Triplanar Scale", Float) = 1
		Vector1_ad8e6fa7af5b4490945c3ccc9da6d77f ("Blend Mask Triplanar Blend", Float) = 1
		Vector1_2a75d7285ef247bd9396a61f7e7d3a07 ("Blend Mask Contrast", Range(1, 16)) = 2
		Vector3_f8eca329c5e3479aa959b01663e745ab ("Blend Linear Vector", Vector) = (0,1,0,0)
		Vector3_c3cb428520324766b92e0cf287b3b628 ("Blend Linear World Offset", Vector) = (0,0,0,0)
		[ToggleUI] Boolean_d990bad5ee0a4c6d84006aefd8e391b2 ("Blend Linear Vector World Or Local", Float) = 0
		Vector1_569637fa9de04d12bcd885a5688d3f89 ("Blend Linear Offset", Float) = 0
		Vector1_7f1b73970ab746b1a69f3bfc8ec1492a ("Blend Linear Scale", Float) = 0.5
		Vector1_3fef6bcb39d04190a6ef50afb75dee6a ("Blend Linear Boost", Float) = 1
		[NoScaleOffset] Texture2D_7018b7577fb745668ed958829011f6f9 ("Blend Texture Color", 2D) = "white" {}
		[NoScaleOffset] Texture2D_1cd1466f3e854ae4832edef8fdf7cf90 ("Blend Texture Normal", 2D) = "white" {}
		[NoScaleOffset] Texture2D_b560548b312e4d9496d39f52f51c6b2e ("Blend Texture  Metallic Smoothness", 2D) = "white" {}
		Vector1_ef3954301eab4411a497f7dffb194da0 ("Blend Texture Scale", Float) = 1
		Vector1_7083ab7005b04de09f15ff15f544b30b ("Blend Texture Triplanar Scale", Float) = 1
		Vector3_7c755b3ba4484ec18b4550a264465b41 ("Blend Texture Triplanar Offset", Vector) = (0,0,0,0)
		Vector1_2db11a3a887a4b52ac62859495d6f28e ("Blend Texture Triplanar Blend", Float) = 1
		Vector3_b2db1d46cb364e6b91230ddbf5adfb0f ("Blend Ground Normal Vector", Vector) = (0,1,0,0)
		Vector3_d816410bca844fe982af37671338f0e1 ("Blend Ground Normal Vector World Offset", Vector) = (0,0,0,0)
		Vector1_b63b830fab2546a2b3d6a4cb3271a5b2 ("Blend Ground Normal Offset", Float) = 0
		Vector1_7ad35afe9db04644a9275ed395a8b1ca ("Blend Ground Normal Scale", Float) = 0
		Vector1_7d25e8f8bd704a12b870e5c8e9921e81 ("Blend Ground Normal Exp", Range(0.2, 10)) = 1
		Vector1_cc8c3ecb44514a33a2044509e0404dde ("Blend Ground Normal Dot", Range(0.5, 6)) = 2
		[Toggle] BOOLEAN_538A3E7D78FA488EB92B70D343DB8715 ("POM Enabled", Float) = 0
		[Toggle] BOOLEAN_8FFC86E3829C4EDC803214888AFF1D54 ("Blend Enabled", Float) = 0
		[Toggle] BOOLEAN_F3D0CF71807843B1AEC5A3E6B039F1D0 ("Blend Triplanar Enabled", Float) = 0
		[Toggle] BOOLEAN_3F5E1EF38C7B4545B5DBF3B8AA883DF4 ("Blend Ground Normal Enabled", Float) = 0
		[Toggle] BOOLEAN_37310F92108D473E992CF210C7A197BB ("Blend Linear Or Vertex Paint RG Enabled", Float) = 0
		[Toggle] BOOLEAN_DA86705C04FD4AC4BCD8E981DF6EF480 ("Desaturation Enabled", Float) = 1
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
SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
Pass {Name "SnowForward" Tags {"LightMode"="UniversalForward"}
Blend SrcAlpha OneMinusSrcAlpha
ZWrite Off
Cull Off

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