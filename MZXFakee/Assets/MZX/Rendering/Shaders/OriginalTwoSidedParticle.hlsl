// Compatibility reconstruction. Recovered Custom1.x is an opacity envelope;
// exact original noise/Fresnel graph math remains subject to reference capture.
half4 Fragment(Varyings i,FRONT_FACE_TYPE face:FRONT_FACE_SEMANTIC):SV_Target{
 float front=IS_FRONT_VFACE(face,1,0);
 half4 baseColor=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv*_MainTex_ST.xy+_MainTex_ST.zw+_Time.y*_SpeedMainTexUVNoiseZW.xy);
 baseColor=lerp(half4(1,1,1,1),baseColor,_MZXTwoMainBound);
 float mask=SAMPLE_TEXTURE2D(_Mask,sampler_Mask,i.uv*_Mask_ST.xy+_Mask_ST.zw).r;
 mask=lerp(1,mask,_MZXMaskBound);
 float noise=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,i.uv*_Noise_ST.xy+_Noise_ST.zw+_Time.y*_SpeedMainTexUVNoiseZW.zw).r;
 float envelope=lerp(1,max(0,i.custom.x),step(.5,_UseCustomData)*saturate(_MZXUseCustom1));
 float erosion=smoothstep(_Cutoff-.025,_Cutoff+.025,noise+envelope-.5);
 float opacity=mask*baseColor.a*lerp(1,erosion,_MZXNoiseBound)*saturate(envelope);
 opacity*=saturate(_MZXTwoMainBound+_MZXMaskBound); // Empty art slots never emit white quads.
 float3 normal=normalize(i.normalWS);float3 view=SafeNormalize(GetWorldSpaceViewDir(i.positionWS));
 float facing=saturate(abs(dot(normal,view)));
 float frontF=pow(max(1-facing,.0001),max(abs(_Fresnel),.01));
 float backF=pow(max(1-facing,.0001),max(abs(_BackFresnel),.01));
 half4 tint=lerp(_BackFacesColor,_FrontFacesColor,front);
 half3 color=tint.rgb*baseColor.rgb*_Emission;
 half3 fresnel=lerp(_BackFresnelColor.rgb*backF*_BackFresnelEmission*step(.5,_UseBackFresnel),_FresnelColor.rgb*frontF*_FresnelEmission*step(.5,_UseFresnel),front);
 color+=fresnel*lerp(1,_SeparateEmission,step(.5,_SeparateFresnel));
 if(_Sideopacity>.5)opacity*=1-facing;
 if(_Usesmoothcorners>.5)opacity*=smoothstep(0,.05,min(min(i.uv.x,1-i.uv.x),min(i.uv.y,1-i.uv.y)));
 half alpha=saturate(opacity*i.color.a*tint.a);color*=i.color.rgb;
 if(_MZXSoftDistance>0)alpha*=FadeDepth(i,_MZXSoftDistance);
 return half4(MixFog(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),i.fog),alpha);
}
