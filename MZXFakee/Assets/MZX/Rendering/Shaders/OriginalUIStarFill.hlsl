// Original globalgamemanagers.assets Shader 697, blobs 475/476 (fragment 303/304).
// OVERLAYMULT_ON is only a modifier: without OVERLAY_ON the original shader does
// not sample the overlay. Texture scrolling uses seconds, distortion uses time/20.
float _MZXUI_NATIVE_STARFILL;
half4 OriginalStarFillSprite(v2f i)
{
    float time = UITime();
    float2 uv = i.uv * _MainTex_ST.xy + _MainTex_ST.zw;
    float2 distortionUV = i.uv * _DistortTex_ST.xy + _DistortTex_ST.zw;
    distortionUV += fmod((time * .05 + _RandomSeed) * float2(_DistortTexXSpeed, _DistortTexYSpeed), 1);
    float displacement = (tex2D(_DistortTex, distortionUV).r - .5) * .2 * _DistortAmount;
    uv += displacement.xx;
    uv += fmod((time + _RandomSeed) * float2(_TextureScrollXSpeed, _TextureScrollYSpeed), 1);
    half4 color = tex2D(_MainTex, uv) * i.originalVertexColor;
    color.rgb *= color.a * color.a * _Glow * _GlowColor.rgb + _GlowGlobal;
    color.a *= _Alpha;
    return ClipUI(color * _Color, i);
}
