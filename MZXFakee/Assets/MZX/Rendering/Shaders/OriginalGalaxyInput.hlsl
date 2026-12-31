
#ifndef MZX_GALAXY_INPUT
#define MZX_GALAXY_INPUT
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURECUBE(_StarsTexture);SAMPLER(sampler_StarsTexture);
TEXTURECUBE(_CloudsTexture);SAMPLER(sampler_CloudsTexture);
TEXTURECUBE(_DarkCloudsTexture);SAMPLER(sampler_DarkCloudsTexture);
TEXTURE2D(_CloudsRamp);SAMPLER(sampler_CloudsRamp);
TEXTURE2D(_NormalTexture);SAMPLER(sampler_NormalTexture);
TEXTURE2D(_RimNoiseTexture);SAMPLER(sampler_RimNoiseTexture);
TEXTURE2D(_RimNoiseDistortionTexture);SAMPLER(sampler_RimNoiseDistortionTexture);
CBUFFER_START(UnityPerMaterial)
float4 _RotationAxis,_StarsColorTint,_CloudsRampColorTint,_RimColor,_BaseColor,_RimNoiseSpherizePosition;
float _FinalPower,_RotationStars,_RotationClouds,_RotationDarkClouds;
float _StarsEmissionPower,_StarsRotationSpeed,_StarsExp,_StarsExpNegate;
float _CloudsOpacityPower,_CloudsOpacityExp,_CloudsEmissionPower,_CloudsRotationSpeed,_CloudsRampOffsetExp,_CloudsRampOffsetExp2;
float _DarkCloudsLighten,_DarkCloudsThicker,_DarkCloudsRotationSpeed,_DarkCloudsEdgesGlowStyle,_DarkCloudsEdgesGlowPower,_DarkCloudsEdgesGlowExp,_DarkCloudsEdgesGlowClamp;
float Vector1_01254a41763b429cb33b364bf1814cf9;
float _NormalAmount,_Eta,_EtaFresnelExp,_EtaFresnelExp2,_EtaAAEdgesFix;
float _RimAddOrMultiply,_RimEmissionPower,_RimExp,_RimExp2;
float _RimNoiseTilingU,_RimNoiseTilingV,_RimNoiseAmount,_RimNoiseRefraction,_RimNoiseScrollSpeed,_RimNoiseTwistAmount;
float _RimNoiseCAAmount,_RimNoiseCAU,_RimNoiseCAV,_RimNoiseCARimMaskExp;
float _RimNoiseDistortionTilingU,_RimNoiseDistortionTilingV,_RimNoiseDistortionAmount,_RimNoiseSpherize;
float _RIMENABLED,_RIMNOISECAENABLED,_DARKCLOUDSENABLED;
float _MZXCloudsBound,_MZXDarkCloudsBound,_MZXNormalBound;
float _MZXTimeOverride,_MZXTime,_SrcBlend,_DstBlend,_ZWrite,_Cull;
CBUFFER_END
float MZXGalaxyTime(){return lerp(_Time.y,_MZXTime,saturate(_MZXTimeOverride));}
float3 GalaxyRotate(float3 p,float angle){
 float3 axis=_RotationAxis.xyz;axis=dot(axis,axis)>.00001?normalize(axis):float3(0,1,0);
 float s,c;sincos(angle,s,c);return p*c+cross(axis,p)*s+axis*dot(axis,p)*(1-c);
}
float GalaxyPower(float x,float exponent){return pow(saturate(x),max(exponent,.01));}
float3 GalaxyLayers(float3 direction){
 float t=MZXGalaxyTime(),lod=round(Vector1_01254a41763b429cb33b364bf1814cf9);
 float3 starDirection=GalaxyRotate(direction,_RotationStars+t*_StarsRotationSpeed);
 float3 cloudDirection=GalaxyRotate(direction,_RotationClouds+t*_CloudsRotationSpeed);
 float3 darkDirection=GalaxyRotate(direction,_RotationDarkClouds+t*_DarkCloudsRotationSpeed);
 // Original GalaxyMaterial DXBC program 8, lines 256-264: scalar luminance mask, additive bias, then RGB tint.
 float3 stars=SAMPLE_TEXTURECUBE_LOD(_StarsTexture,sampler_StarsTexture,starDirection,lod).rgb;
 float starMask=saturate(pow(max(dot(stars,float3(.22,.707,.071)),0),_StarsExp)+_StarsExpNegate);
 stars*=starMask*_StarsColorTint.rgb*_StarsEmissionPower;
 float3 cloudSample=SAMPLE_TEXTURECUBE_LOD(_CloudsTexture,sampler_CloudsTexture,cloudDirection,lod).rgb;
 // Original cloud density is the red channel, not RGB luminance.
 float density=saturate(cloudSample.r)*_MZXCloudsBound;
 float rampUV=1-GalaxyPower(1-GalaxyPower(density,_CloudsRampOffsetExp),_CloudsRampOffsetExp2);
 float3 cloud=SAMPLE_TEXTURE2D(_CloudsRamp,sampler_CloudsRamp,float2(rampUV,0)).rgb*_CloudsRampColorTint.rgb*_CloudsEmissionPower;
 float opacity=saturate(GalaxyPower(density,_CloudsOpacityExp)*_CloudsOpacityPower);
 float3 result=stars*(1-opacity)+cloud*opacity;
 if(_DARKCLOUDSENABLED>.5 && _MZXDarkCloudsBound>.5){
  // Original GalaxyMaterialSkybox DXBC program 13: packed R transmission, G/B edge channels.
  float3 darkSample=SAMPLE_TEXTURECUBE_LOD(_DarkCloudsTexture,sampler_DarkCloudsTexture,darkDirection,lod).rgb;
  float transmission=saturate(pow(max(darkSample.r,0),_DarkCloudsThicker)*_DarkCloudsLighten);
  float edgeChannel=_DarkCloudsEdgesGlowStyle!=0?darkSample.b:darkSample.g;
  float edgeBoost=clamp(1+pow(max(edgeChannel,0),_DarkCloudsEdgesGlowExp)*_DarkCloudsEdgesGlowPower,0,_DarkCloudsEdgesGlowClamp);
  result*=edgeBoost*transmission;
 }
 return max(result,0)*max(_FinalPower,0);
}
struct GalaxyAttributes{float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 tangentOS:TANGENT;float2 uv:TEXCOORD0;float4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct GalaxyVaryings{float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float4 tangentWS:TEXCOORD2;float2 uv:TEXCOORD3;float3 skyDirection:TEXCOORD4;UNITY_VERTEX_OUTPUT_STEREO};
GalaxyVaryings GalaxyVertex(GalaxyAttributes input){
 GalaxyVaryings o=(GalaxyVaryings)0;UNITY_SETUP_INSTANCE_ID(input);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.positionWS=TransformObjectToWorld(input.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.positionWS);
 o.normalWS=TransformObjectToWorldNormal(input.normalOS);o.tangentWS=float4(TransformObjectToWorldDir(input.tangentOS.xyz),input.tangentOS.w*GetOddNegativeScale());
 o.uv=input.uv;o.skyDirection=input.positionOS.xyz;
#if defined(MZX_GALAXY_SKY)
 o.positionCS.z=o.positionCS.w*UNITY_RAW_FAR_CLIP_VALUE;
#endif
 return o;
}
half4 GalaxyFragment(GalaxyVaryings input):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
#if defined(MZX_GALAXY_SKY)
 return half4(GalaxyLayers(normalize(input.skyDirection)),1);
#else
 float3 n=normalize(input.normalWS),v=GetWorldSpaceNormalizeViewDir(input.positionWS);
 if(dot(n,v)<0)n=-n;
 if(_MZXNormalBound>.5 && dot(input.tangentWS.xyz,input.tangentWS.xyz)>.001){
  float3 tangent=normalize(input.tangentWS.xyz),bitangent=cross(n,tangent)*input.tangentWS.w;
  float3 normalTS=UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalTexture,sampler_NormalTexture,input.uv),_NormalAmount);
  n=normalize(tangent*normalTS.x+bitangent*normalTS.y+n*normalTS.z);
 }
 float fresnel=saturate(1-dot(n,v));
 float3 direction=refract(-v,n,max(.02,1+_Eta));
 float f=1-GalaxyPower(1-GalaxyPower(fresnel,_EtaFresnelExp),_EtaFresnelExp2);
 direction=normalize(lerp(direction,-v,f*_EtaAAEdgesFix));
 float3 color=GalaxyLayers(direction);float alpha=_BaseColor.a;
 if(_RIMENABLED>.5){
  float2 uv=input.uv*float2(_RimNoiseTilingU,_RimNoiseTilingV)+float2(0,MZXGalaxyTime()*_RimNoiseScrollSpeed);
  float2 sphere=uv-_RimNoiseSpherizePosition.xy;uv+=sphere*dot(sphere,sphere)*_RimNoiseSpherize;
  float2 distortion=SAMPLE_TEXTURE2D(_RimNoiseDistortionTexture,sampler_RimNoiseDistortionTexture,input.uv*float2(_RimNoiseDistortionTilingU,_RimNoiseDistortionTilingV)).rg*2-1;
  uv+=distortion*_RimNoiseDistortionAmount*.1;uv.x+=sin(uv.y*6.283)*_RimNoiseTwistAmount;
  float noise=SAMPLE_TEXTURE2D(_RimNoiseTexture,sampler_RimNoiseTexture,uv).r;
  float rim=1-GalaxyPower(1-GalaxyPower(fresnel,_RimExp),_RimExp2);
  rim=saturate(rim+(noise-.5)*_RimNoiseAmount*rim);
  float3 rimColor=_RimColor.rgb;
  if(_RIMNOISECAENABLED>.5){
   float2 ca=float2(_RimNoiseCAU,_RimNoiseCAV)*_RimNoiseCAAmount*GalaxyPower(fresnel,_RimNoiseCARimMaskExp);
   rimColor*=float3(SAMPLE_TEXTURE2D(_RimNoiseTexture,sampler_RimNoiseTexture,uv+ca).r,noise,SAMPLE_TEXTURE2D(_RimNoiseTexture,sampler_RimNoiseTexture,uv-ca).r);
  }
  float3 rimEmission=rimColor*rim*_RimEmissionPower;
  color=lerp(color+rimEmission,color*(1-rim)+rimEmission,saturate(_RimAddOrMultiply));
  color+=GalaxyLayers(normalize(direction+float3(distortion,0)*_RimNoiseRefraction*.1))*rim*_RimNoiseRefraction;
 }
 color*=_BaseColor.rgb;if(abs(_SrcBlend-1)<.001)color*=alpha;
 return half4(color,saturate(alpha));
#endif
}
#endif
