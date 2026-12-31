// Unity 2022 compatibility reconstruction from the recovered Sine material fields.
// Original graph arithmetic was not exported. Frame selection and stream packing
// follow the recovered particle renderers; pixel parity remains a separate check.
float2 MZXFBRotate(float2 uv, float degrees)
{
    float s, c;
    sincos(radians(degrees), s, c);
    uv -= .5;
    return float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c) + .5;
}

half4 Fragment(Varyings i) : SV_Target
{
    float4 dynamics = lerp(float4(0, 0, 0, 1), i.custom, saturate(_MZXUseCustom1));
    float4 secondary = i.custom2 * saturate(_MZXUseCustom2);
    float columns = max(1, floor(_FBColums));
    float rows = max(1, floor(_FBRows));
    float count = columns * rows;
    float clockFrame = _Time.y * _FBAnimationSpeed + secondary.w * _FBRandomFrame;
    float frame = lerp(clockFrame, secondary.w,
        step(.5, _FBPARTICLEFRAMECONTROLENABLED) * saturate(_MZXUseCustom2));
    frame = floor(frame) - floor(floor(frame) / count) * count;
    float2 cell = float2(frame - floor(frame / columns) * columns,
        rows - 1 - floor(frame / columns));

    float2 uv = MZXFBRotate(i.uv, dynamics.x * _FBMainMaskRotation);
    float inside = step(0, uv.x) * step(uv.x, 1) * step(0, uv.y) * step(uv.y, 1);
    float2 distortUV = uv * float2(_DistortionScaleU, _DistortionScaleV)
        + _Time.y * float2(_DistortionScrollSpeedU, _DistortionScrollSpeedV);
    float2 distortion = SAMPLE_TEXTURE2D(_Distortion, sampler_Distortion, distortUV).rg * 2 - 1;
    distortion = sign(distortion) * pow(abs(distortion), max(_DistortionExp, .01));
    float distortionMask = SAMPLE_TEXTURE2D(_DistortionMask, sampler_DistortionMask,
        uv + secondary.xy * float2(_DistortionMaskVSMoveU, _DistortionMaskVSMoveV)).r;
    distortionMask = lerp(1, lerp(distortionMask, 1 - distortionMask, _DistortionMaskNegate),
        _MZXFBDistortionMaskBound);
    distortionMask *= lerp(1, SAMPLE_TEXTURE2D(_DistortionFixMask, sampler_DistortionFixMask, uv).r,
        _MZXFBDistortionFixMaskBound);
    uv += distortion * float2(_DistortionU, _DistortionV) * _DistortionPower
        * distortionMask * _MZXDistortionBound;

    // Clamp within the selected cell so filtering never imports an adjacent frame.
    float2 inset = min(.499, .5 * _FBMainMask_TexelSize.xy * float2(columns, rows));
    float2 atlasUV = (clamp(uv, inset, 1 - inset) + cell) / float2(columns, rows);
    atlasUV = atlasUV * _FBMainMask_ST.xy + _FBMainMask_ST.zw;
    float mainMask = saturate(dot(SAMPLE_TEXTURE2D(_FBMainMask, sampler_FBMainMask, atlasUV),
        _FBMainMaskChannelsMultiply));
    mainMask = pow(mainMask, max(_FBMainMaskExp, .01)) * inside * _MZXFBMainMaskBound;

    float second = SAMPLE_TEXTURE2D(_SecondaryMask, sampler_SecondaryMask,
        i.uv + secondary.xy * float2(_SecondaryMaskVSMoveU, _SecondaryMaskVSMoveV)).r;
    float mask = mainMask * lerp(1, lerp(second, 1 - second, _SecondaryMaskNegate),
        _MZXFBSecondaryMaskBound);
    float noise = SAMPLE_TEXTURE2D(_Noise01, sampler_Noise01,
        uv * float2(_Noise01ScaleU, _Noise01ScaleV)
        + _Time.y * float2(_Noise01ScrollSpeedU, _Noise01ScrollSpeedV)).r;
    noise = pow(saturate(lerp(noise, 1 - noise, _Noise01Negate)), max(_Noise01Exp, .01));
    mask *= lerp(1, noise, _MZXNoiseBound);

    float dissolve = SAMPLE_TEXTURE2D(_DissolveTexture, sampler_DissolveTexture,
        uv * float2(_DissolveTextureScaleU, _DissolveTextureScaleV)).r;
    dissolve = lerp(dissolve, 1 - dissolve, saturate(_DISSOLVETEXTUREFLIP));
    dissolve = 1 - pow(max(1 - pow(saturate(dissolve), max(_DissolveExp, .01)), 0),
        max(_DissolveExpReversed, .01));
    float dissolveMask = SAMPLE_TEXTURE2D(_DissolveMask, sampler_DissolveMask,
        uv * _DissolveMaskScale).r;
    float threshold = max(_MZXDissolve, dynamics.y);
    threshold += lerp(0, lerp(_DissolveMaskRemapMin, 1, dissolveMask), _MZXFBDissolveMaskBound);
    float erosion = smoothstep(threshold - .025, threshold + .025, dissolve + .025)
        * (1 - step(.99999, threshold));
    mask *= lerp(1, erosion, _MZXFBDissolveBound);

    float rampUV = pow(saturate(mainMask * lerp(1, erosion, _RampAffectedByDynamics)),
        max(_RampOffsetExp, .01)) * _RampOffsetMultiply;
    half3 ramp = SAMPLE_TEXTURE2D(_Ramp, sampler_Ramp, float2(saturate(rampUV), .5)).rgb
        * _RampColorTint.rgb;
    half3 color = _FinalColor.rgb * _FinalPower;
    color *= lerp(1, max(dynamics.w, 0), saturate(_EMISSIONVERTEXSTREAMENABLED));
    color *= lerp(half3(1, 1, 1), ramp, _MZXRampEnabled * step(.5, _RAMPENABLED));
    color *= lerp(i.color.rgb, half3(1, 1, 1),
        _MZXRampEnabled * step(.5, _RAMPENABLED) * (1 - step(.5, _RAMPAFFECTEDBYVERTEXCOLOR)));
    half alpha = saturate(pow(saturate(mask), max(_FinalOpacityExp, .01))
        * _FinalOpacityPower * _FinalColor.a * i.color.a);
    if (_MZXSoftDistance > 0) alpha *= FadeDepth(i, _MZXSoftDistance);
    return half4(MixFog(color * lerp(1, alpha, step(abs(_SrcBlend - 1), .001)), i.fog), alpha);
}
