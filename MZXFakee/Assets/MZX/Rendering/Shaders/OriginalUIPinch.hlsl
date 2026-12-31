// Recovered from original globalgamemanagers.assets Shader 697, variants 485-488.
// Preserve the original atlas UV, vertex color, ST center, /20 time and scalar distortion.
float _MZXUI_PINCH, _PinchUvAmount, _RandomSeed;
float2 OriginalPinchUV(float2 uv)
{
 float2 center = _MainTex_ST.xy * .5;
 float k = (_PinchUvAmount - .001) * 3.141592 / max(length(center), 1e-8);
 float2 delta = uv - center;
 float radius = length(delta);
 float factor = abs(k) < 1e-7 ? radius : .5 * atan(10 * k * radius) / atan(5 * k);
 return center + (radius > 1e-8 ? delta / radius * factor : float2(0,0));
}
half4 OriginalPinchSprite(v2f i)
{
 float2 uv = OriginalPinchUV(i.uv * _MainTex_ST.xy + _MainTex_ST.zw);
 if (_MZXUI_DISTORT > .5)
 {
  float t = UITime() * .05 + _RandomSeed;
  float2 noiseUV = i.uv * _DistortTex_ST.xy + _DistortTex_ST.zw;
  noiseUV += fmod(t * float2(_DistortTexXSpeed, _DistortTexYSpeed), 1);
  float displacement = (tex2D(_DistortTex, noiseUV).r - .5) * .2 * _DistortAmount;
  uv += displacement.xx;
 }
 half4 c = tex2D(_MainTex, uv) * i.originalVertexColor;
 if (_MZXUI_GLOW > .5) c.rgb *= c.a * c.a * _Glow * _GlowColor.rgb + _GlowGlobal;
 c.a *= _Alpha;
 if (_MZXUI_ALPHAROUND > .5) c.a = step(_AlphaRoundThreshold, c.a);
 if (_MZXUI_ALPHACUTOFF > .5) clip(c.a - _AlphaCutoffValue);
 return ClipUI(c * _Color, i);
}
