#ifndef MZX_ORIGINAL_FOLIAGE_WIND_INCLUDED
#define MZX_ORIGINAL_FOLIAGE_WIND_INCLUDED

// Original ShaderManager drives these global quality switches.
int _WindEnabled;
int _GustEnabled;

// Gradient Noise node used by the original Dew/Dew Tree Grass Lit shader.
float2 MZXTreeGradientDirection(float2 p)
{
    p = fmod(p, 289.0);
    float x = fmod((34.0 * p.x + 1.0) * p.x, 289.0) + p.y;
    x = fmod((34.0 * x + 1.0) * x, 289.0);
    x = frac(x / 41.0) * 2.0 - 1.0;
    return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
}

float MZXTreeGradientNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    float d00 = dot(MZXTreeGradientDirection(cell), f);
    float d01 = dot(MZXTreeGradientDirection(cell + float2(0, 1)), f - float2(0, 1));
    float d10 = dot(MZXTreeGradientDirection(cell + float2(1, 0)), f - float2(1, 0));
    float d11 = dot(MZXTreeGradientDirection(cell + float2(1, 1)), f - float2(1, 1));
    float2 blend = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    return lerp(lerp(d00, d01, blend.y), lerp(d10, d11, blend.y), blend.x) + 0.5;
}

float3 MZXWind(float3 positionOS, float2 uv)
{
#if defined(MZX_FOLIAGE)
    // Original DXBC operates in object space and anchors the mesh by UV.y.
    // _WindDirection is expressed in half turns; original time is _Time.z.
    const float pi = 3.14159265358979323846;
    float3 displaced = positionOS;
    float direction = _WindDirection * pi;
    if (_WindEnabled != 0)
    {
        float noise = (MZXTreeGradientNoise(uv * _WindFrequency) * 2.0 - 1.0) * _WindNoise;
        float angle = direction + noise;
        float projection = positionOS.x * sin(angle) + positionOS.z * cos(angle);
        float phase = _Time.z * _WindSpeed + noise + projection * _WindFrequency;
        float amount = sin(phase) * uv.y * _WindIntensity;
        displaced += amount * float3(0.1, 0.02, 0.1);
    }
    if (_GustEnabled != 0)
    {
        float gustTime = _Time.z * _GustSpeed;
        float projection = positionOS.x * sin(direction) + positionOS.z * cos(direction);
        float pulse = 1.0 - abs(sin(projection * _GustFrequency + gustTime * 1.5));
        pulse = pulse * pulse * pulse;
        // Algebraic form of the original polar rotation (atan2(z,x) + angle).
        // Avoids the undefined atan2(0,0) at the mesh origin.
        float rotation = direction - pi * 0.25;
        float2 rotated = float2(
            positionOS.x * cos(rotation) - positionOS.z * sin(rotation),
            positionOS.x * sin(rotation) + positionOS.z * cos(rotation));
        float noise = MZXTreeGradientNoise((rotated + gustTime) * 0.2);
        float shape = saturate((noise - 0.2) / 0.7);
        shape = shape * shape * (3.0 - 2.0 * shape);
        float amount = shape * pulse * uv.y * _GustIntensity;
        displaced.xz += (2.0 * abs(uv.x - 0.5) * amount).xx;
        displaced.y += 0.5 * amount;
    }
    return displaced;
#else
    return positionOS;
#endif
}

// Entity shader wrappers share OriginalLitInput but do not use foliage motion.
float3 MZXWind(float3 positionOS)
{
    return positionOS;
}

#endif
