// Unity 2022 reconstruction using recovered textures and particle stream layout.
// Graph arithmetic was not exported; interpolation is verified separately from visual parity.
float2 MZXMVRotate(float2 uv,float degrees){float s,c;sincos(radians(degrees),s,c);uv-=.5;return float2(uv.x*c-uv.y*s,uv.x*s+uv.y*c)+.5;}
float2 MZXMVCellUV(float2 uv,float frame,float2 grid){
 float count=grid.x*grid.y;frame=frame-floor(frame/count)*count;
 float2 cell=float2(frame-floor(frame/grid.x)*grid.x,grid.y-1-floor(frame/grid.x));
 float2 inset=min(.499,.5*_MVMainMask_TexelSize.xy*grid);
 return (clamp(uv,inset,1-inset)+cell)/grid;
}
half4 Fragment(Varyings i):SV_Target{
 float4 dynamics=lerp(float4(0,0,0,1),i.custom,saturate(_MZXUseCustom1));
 float4 secondary=i.custom2*saturate(_MZXUseCustom2);
 float2 grid=max(1,floor(float2(_MVColums,_MVRows)));
 float clock=_Time.y*_MVAnimationSpeed+dynamics.y*_MVRandomFrame*grid.x*grid.y;
 float frame=lerp(clock,secondary.w,step(.5,_MVPARTICLEFRAMECONTROLENABLED)*saturate(_MZXUseCustom2));
 float baseFrame=floor(frame),weight=frac(frame);
 float2 uv=MZXMVRotate(i.uv,dynamics.x*_MVMainMaskRotation);
 float inside=step(0,uv.x)*step(uv.x,1)*step(0,uv.y)*step(uv.y,1);
 float2 flow=SAMPLE_TEXTURE2D(_Distortion,sampler_Distortion,uv*float2(_DistortionScaleU,_DistortionScaleV)+_Time.y*float2(_DistortionScrollSpeedU,_DistortionScrollSpeedV)).rg*2-1;
 flow=sign(flow)*pow(abs(flow),max(_DistortionExp,.01));
 float dmask=SAMPLE_TEXTURE2D(_DistortionMask,sampler_DistortionMask,uv+secondary.xy*float2(_DistortionMaskVSMoveU,_DistortionMaskVSMoveV)).r;
 dmask=lerp(1,lerp(dmask,1-dmask,_DistortionMaskNegate),_MZXMVDistortionMaskBound);
 uv+=flow*float2(_DistortionU,_DistortionV)*_DistortionPower*dmask*_MZXDistortionBound;
 float2 uv0=MZXMVCellUV(uv,baseFrame,grid),uv1=MZXMVCellUV(uv,baseFrame+1,grid);
 float2 mv0=SAMPLE_TEXTURE2D(_MVMainMaskMotionVectors,sampler_MVMainMaskMotionVectors,uv0).rg*2-1;
 float2 mv1=SAMPLE_TEXTURE2D(_MVMainMaskMotionVectors,sampler_MVMainMaskMotionVectors,uv1).rg*2-1;
 // Vectors are atlas-space offsets. Clamp warped samples to their own frame.
 uv0=MZXMVCellUV(uv-mv0*_MVDistortionFrameOffset*weight*grid*_MZXMVVectorsBound,baseFrame,grid);
 uv1=MZXMVCellUV(uv+mv1*_MVDistortionFrameOffset*(1-weight)*grid*_MZXMVVectorsBound,baseFrame+1,grid);
 float mask0=SAMPLE_TEXTURE2D(_MVMainMask,sampler_MVMainMask,uv0).r;
 float mask1=SAMPLE_TEXTURE2D(_MVMainMask,sampler_MVMainMask,uv1).r;
 float mainMask=pow(saturate(lerp(mask0,mask1,weight)),max(_MVMainMaskExp,.01))*inside*_MZXMVMainBound;
 float second=SAMPLE_TEXTURE2D(_SecondaryMask,sampler_SecondaryMask,i.uv+secondary.xy*float2(_SecondaryMaskVSMoveU,_SecondaryMaskVSMoveV)).r;
 float mask=mainMask*lerp(1,lerp(second,1-second,_SecondaryMaskNegate),_MZXMVSecondaryBound);
 float noise=SAMPLE_TEXTURE2D(_Noise01,sampler_Noise01,uv*float2(_Noise01ScaleU,_Noise01ScaleV)+_Time.y*float2(_Noise01ScrollSpeedU,_Noise01ScrollSpeedV)).r;
 mask*=lerp(1,pow(saturate(lerp(noise,1-noise,_Noise01Negate)),max(_Noise01Exp,.01)),_MZXNoiseBound);
 float dissolve=SAMPLE_TEXTURE2D(_DissolveTexture,sampler_DissolveTexture,uv*float2(_DissolveTextureScaleU,_DissolveTextureScaleV)).r;
 dissolve=lerp(dissolve,1-dissolve,saturate(_DISSOLVETEXTUREFLIP));
 dissolve=1-pow(max(1-pow(saturate(dissolve),max(_DissolveExp,.01)),0),max(_DissolveExpReversed,.01));
 float threshold=max(_MZXDissolve,dynamics.z);
 float dm=SAMPLE_TEXTURE2D(_DissolveMask,sampler_DissolveMask,uv*_DissolveMaskScale).r;
 threshold+=lerp(0,lerp(_DissolveMaskRemapMin,1,dm),_MZXMVDissolveMaskBound);
 float erosion=smoothstep(threshold-.025,threshold+.025,dissolve+.025)*(1-step(.99999,threshold));
 mask*=lerp(1,erosion,_MZXMVDissolveBound);
 float edge=pow(saturate(1-abs(dissolve-threshold-_DissolveGlowOffset)/.1),max(_DissolveGlowPower,.01))*_DissolveGlowAmount*_MZXMVDissolveBound;
 float rampUV=pow(saturate(mainMask*lerp(1,erosion,_RampAffectedByDynamics)+edge*_DissolveGlowAffectsRamp),max(_RampOffsetExp,.01))*_RampOffsetMultiply;
 half3 ramp=SAMPLE_TEXTURE2D(_Ramp,sampler_Ramp,float2(saturate(rampUV),.5)).rgb*_RampColorTint.rgb;
 float rampEnabled=_MZXRampEnabled*step(.5,_RAMPENABLED);
 half3 color=_FinalColor.rgb*(_FinalPower+edge)*lerp(1,max(dynamics.w,0),saturate(_EMISSIONVERTEXSTREAMENABLED));
 color*=lerp(half3(1,1,1),ramp,rampEnabled)*lerp(i.color.rgb,half3(1,1,1),rampEnabled*(1-step(.5,_RAMPAFFECTEDBYVERTEXCOLOR)));
 half alpha=saturate(pow(saturate(mask),max(_FinalOpacityExp,.01))*_FinalOpacityPower*_FinalColor.a*i.color.a);
 if(_MZXSoftDistance>0)alpha*=FadeDepth(i,_MZXSoftDistance);
 return half4(MixFog(color*lerp(1,alpha,step(abs(_SrcBlend-1),.001)),i.fog),alpha);
}
