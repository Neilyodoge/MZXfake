#ifndef MZX_ORIGINAL_FOLIAGE_OCCLUSION_INCLUDED
#define MZX_ORIGINAL_FOLIAGE_OCCLUSION_INCLUDED

// Original Dew/Dew Tree Grass Lit, PC DXBC: ForwardLit + GBuffer only.
// CameraManager and ShaderManager own these globals in the original game.
float4 _CharacterPositions[16];
int _CharacterPositionsCount;
bool _DisableOcclusionTransparency;
float _DistanceFromCameraMultiplier;
bool _UseDitheredTransparency;

float MZXFoliageOcclusionCoverage(float3 positionWS, float2 positionSS)
{
    float3 cameraDelta = _WorldSpaceCameraPos.xyz - positionWS;
    float cameraDistance = length(cameraDelta);
    float2 cameraForward = normalize(-UNITY_MATRIX_V[2].xz);
    float fragmentForward = dot(positionWS.xz - _WorldSpaceCameraPos.xz, cameraForward);
    float cameraFade = 1.0 - saturate(1.0 -
        (cameraDistance - _DistanceFromCameraMultiplier * 6.5) / _DistanceFromCameraMultiplier);
    float2 screenUV = positionSS / _ScreenParams.xy;
    float aspect = _ScreenParams.x / _ScreenParams.y;
    float occlusion = 0.0;

    [loop]
    for (int index = 0; index < 16 && index < _CharacterPositionsCount; ++index)
    {
        float4 character = _CharacterPositions[index];
        float4 characterCS = TransformWorldToHClip(character.xyz);
        float2 characterScreen = characterCS.xy / characterCS.w * 0.5 + 0.5;
        // D3D SV_POSITION is top down; the original PC DXBC flips projected Y.
        // Match Unity's platform projection convention for other graphics APIs.
#if UNITY_UV_STARTS_AT_TOP
        characterScreen.y = 1.0 - characterScreen.y;
#endif
        float2 screenDelta = characterScreen - screenUV;
        screenDelta.x *= aspect;
        float screenDistance = length(screenDelta);
        if (screenDistance < 0.25)
        {
            float heightDifference = abs(_WorldSpaceCameraPos.y - character.y) - abs(cameraDelta.y);
            if (heightDifference > 1.0)
            {
                float screenWeight = 1.0 - screenDistance * 4.0;
                float heightWeight = saturate((heightDifference - 1.0) * (2.0 / 3.0));
                float characterForward = dot(character.xz - _WorldSpaceCameraPos.xz, cameraForward);
                float depthWeight = saturate(characterForward - fragmentForward);
                occlusion = max(occlusion, heightWeight * screenWeight * depthWeight * character.w);
            }
        }
    }
    float value = saturate((cameraFade - saturate(occlusion) - 0.3) * 2.5);
    return value * value * (3.0 - 2.0 * value);
}

float MZXFoliageOcclusionThreshold(float2 positionSS)
{
    float2 pixel = positionSS / _ScaledScreenParams.xy * _ScreenParams.xy;
    if (_UseDitheredTransparency)
    {
        static const float thresholds[16] = {
             1.0 / 17.0,  9.0 / 17.0,  3.0 / 17.0, 11.0 / 17.0,
            13.0 / 17.0,  5.0 / 17.0, 15.0 / 17.0,  7.0 / 17.0,
             4.0 / 17.0, 12.0 / 17.0,  2.0 / 17.0, 10.0 / 17.0,
            16.0 / 17.0,  8.0 / 17.0, 14.0 / 17.0,  6.0 / 17.0
        };
        uint2 coordinate = (uint2)pixel;
        return thresholds[((coordinate.x & 3u) << 2u) | (coordinate.y & 3u)];
    }
    float2 p = frac((floor(pixel) + floor(_Time.y * 144.0) * float2(7.123, 13.456)) * 0.1031);
    p += dot(p.xyx, p.yxx + 33.33);
    return frac(p.x * (p.x + p.y));
}

void MZXFoliageOcclusionClip(float3 positionWS, float4 positionCS)
{
    if (!_DisableOcclusionTransparency)
        clip(MZXFoliageOcclusionCoverage(positionWS, positionCS.xy) - MZXFoliageOcclusionThreshold(positionCS.xy));
}

#endif
