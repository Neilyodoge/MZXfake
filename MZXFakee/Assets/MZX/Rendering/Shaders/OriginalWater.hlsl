
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
TEXTURE2D(_NoiseMap);SAMPLER(sampler_NoiseMap);
TEXTURE2D(_ColorGradient);SAMPLER(sampler_ColorGradient);
CBUFFER_START(UnityPerMaterial)
float4 _ColorShallow,_ColorDeep,_CrestColor,_FoamColor;
float _ColorMode,_FadeDistance,_WaterDepth,_LightContribution,_WaterClearness,_ShadowStrength,_CrestSize,_CrestSharpness;
float _WaveMode,_WaveSpeed,_WaveAmplitude,_WaveFrequency,_WaveDirection,_WaveNoise;
float _FoamMode,_FoamDepth,_FoamNoiseAmount,_FoamAmount,_FoamScale,_FoamStretchX,_FoamStretchY,_FoamSharpness,_FoamSpeed,_FoamDirection;
float _RefractionFrequency,_RefractionAmplitude,_RefractionSpeed,_RefractionScale,_Opaque;
CBUFFER_END
struct Attributes{float4 positionOS:POSITION;float3 normalOS:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Varyings{float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float wave:TEXCOORD2;float fog:TEXCOORD3;UNITY_VERTEX_OUTPUT_STEREO};
float Hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float Noise(float2 p){float2 b=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(Hash(b),Hash(b+float2(1,0)),f.x),lerp(Hash(b+float2(0,1)),Hash(b+1),f.x),f.y);}
float Wave(float3 p){
 if(_WaveMode<.5)return 0;
 float a=_WaveDirection*3.14159;float2 axis=float2(cos(a),sin(a));float phase=dot(p.xz,axis)*_WaveFrequency+_Time.y*_WaveSpeed;
 float w=sin(phase);if(_WaveMode>1.5)w=(w+sin(dot(p.xz,float2(-axis.y,axis.x))*_WaveFrequency+_Time.y*_WaveSpeed))*.5;
 if(_WaveMode>2.5)w=1-abs(w)*2;
 return lerp(w,Noise(p.xz*_WaveFrequency+_Time.y*_WaveSpeed)*2-1,_WaveNoise)*_WaveAmplitude;
}
Varyings vert(Attributes i){
 Varyings o=(Varyings)0;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.positionWS=TransformObjectToWorld(i.positionOS.xyz);o.normalWS=TransformObjectToWorldNormal(i.normalOS);
 o.wave=Wave(o.positionWS);o.positionWS+=o.normalWS*o.wave;o.positionCS=TransformWorldToHClip(o.positionWS);o.fog=ComputeFogFactor(o.positionCS.z);return o;
}
half4 frag(Varyings i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float2 screenUV=GetNormalizedScreenSpaceUV(i.positionCS);float raw=SampleSceneDepth(screenUV);
 #if !UNITY_REVERSED_Z
 raw=lerp(UNITY_NEAR_CLIP_VALUE,1,raw);
 #endif
 float3 world=ComputeWorldSpacePosition(screenUV,raw,UNITY_MATRIX_I_VP);
 float depth=max(0,abs(dot(world-i.positionWS,normalize(i.normalWS))));
 float blend=saturate(depth/max(.001,_FadeDistance));half4 tint=lerp(_ColorShallow,_ColorDeep,blend);
 if(_ColorMode>.5)tint=SAMPLE_TEXTURE2D(_ColorGradient,sampler_ColorGradient,float2(saturate(depth/max(.001,_WaterDepth)),.5));
 float foam=0;
 if(_FoamMode>.5){
  float angle=_FoamDirection*3.14159;float2 direction=float2(cos(angle),sin(angle));float2 p=i.positionWS.xz*_FoamScale*float2(max(.001,_FoamStretchX),max(.001,_FoamStretchY))+_Time.y*_FoamSpeed*direction;
  float noise=_FoamMode>1.5?SAMPLE_TEXTURE2D(_NoiseMap,sampler_NoiseMap,p).r:Noise(p);
  float shore=saturate(1-depth/max(.001,_FoamDepth));float value=shore+_FoamAmount*noise-lerp(0,1-noise,_FoamNoiseAmount);
  foam=smoothstep(1-_FoamSharpness-max(.001,fwidth(value)),1-_FoamSharpness+max(.001,fwidth(value)),value);
 }
 float crest=0;if(_WaveMode>.5&&_WaveAmplitude>0){float level=i.wave/max(.001,_WaveAmplitude)*.5+.5;crest=smoothstep(1-_CrestSize-max(.001,1-_CrestSharpness)*.05,1-_CrestSize+max(.001,1-_CrestSharpness)*.05,level);}
 half3 rgb=lerp(tint.rgb,_FoamColor.rgb,foam*_FoamColor.a);rgb=lerp(rgb,_CrestColor.rgb,crest*_CrestColor.a);
 Light light=GetMainLight(TransformWorldToShadowCoord(i.positionWS));rgb*=lerp(half3(1,1,1),light.color,_LightContribution)*lerp(1,light.shadowAttenuation,_ShadowStrength);
 float2 refraction=sin(i.positionWS.xz*_RefractionFrequency*_RefractionScale+_Time.y*_RefractionSpeed)*_RefractionAmplitude;
 float2 distorted=saturate(screenUV+refraction*saturate(depth));half3 opaque=SampleSceneColor(distorted);
 rgb=lerp(rgb,opaque,saturate(_WaterClearness)*(1-foam));rgb=MixFog(rgb,i.fog);
 return half4(rgb,_Opaque>.5?1:max(tint.a,foam*_FoamColor.a));
}
