// Original globalgamemanagers.assets Shader 697: fragment blob 489, program 317.
// Parameter blob 367; matching original matLine / matCircle keywords.
// ONLYINNEROUTLINE_ON, ONLYOUTLINE_ON and OUTTEX_ON are inactive modifiers here:
// the original variant has no INNEROUTLINE_ON or OUTBASE_ON sampling code.
float _MZXUI_NATIVE_CONSTELLATION_BACKGROUND;
half4 OriginalConstellationBackgroundSprite(v2f i)
{
    float2 uv = i.uv * _MainTex_ST.xy + _MainTex_ST.zw;
    float2 center = _MainTex_ST.xy * .5;
    uv = (uv - center) * _ZoomUvAmount + center;
    float2 distortionUV = i.uv * _DistortTex_ST.xy + _DistortTex_ST.zw;
    distortionUV += fmod((UITime() * .05 + _RandomSeed) * float2(_DistortTexXSpeed, _DistortTexYSpeed), 1);
    float displacement = (tex2D(_DistortTex, distortionUV).r - .5) * .2 * _DistortAmount;
    uv += displacement.xx;
    half4 color = tex2D(_MainTex, uv) * i.originalVertexColor;
    half4 overlay = tex2D(_OverlayTex, uv * _OverlayTex_ST.xy + _OverlayTex_ST.zw) * _OverlayColor;
    overlay.rgb *= _OverlayGlow;
    color = lerp(color, color * overlay, _OverlayBlend);
    color.a *= _Alpha;
    // Clip-rect variants 619/684 multiply mask alpha before ALPHACUTOFF.
    // UI alpha clipping likewise runs before the material tint (blob 554).
    color = ClipUI(color, i);
    // Original ALPHACUTOFF: (1-cutoff) - (1-alpha) - .01, before material tint.
    clip(color.a - _AlphaCutoffValue - .01);
    return color * _Color;
}
