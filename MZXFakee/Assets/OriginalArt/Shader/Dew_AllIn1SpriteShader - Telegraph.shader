Shader "MZX Restored/Dew_AllIn1SpriteShader - Telegraph" {
Properties{
		_MainTex ("Main Texture", 2D) = "white" {}
		_Color ("Main Color", Vector) = (1,1,1,1)
		_Alpha ("General Alpha", Range(0, 1)) = 1
		_GlowColor ("Glow Color", Vector) = (1,1,1,1)
		_Glow ("Glow Color Intensity", Range(0, 100)) = 10
		_GlowGlobal ("Global Glow Intensity", Range(1, 100)) = 1
		[NoScaleOffset] _GlowTex ("Glow Texture", 2D) = "white" {}
		_FadeTex ("Fade Texture", 2D) = "white" {}
		_FadeAmount ("Fade Amount", Range(-0.1, 1)) = -0.1
		_FadeBurnWidth ("Fade Burn Width", Range(0, 1)) = 0.025
		_FadeBurnTransition ("Burn Transition", Range(0.01, 0.5)) = 0.075
		_FadeBurnColor ("Fade Burn Color", Vector) = (1,1,0,1)
		_FadeBurnTex ("Fade Burn Texture", 2D) = "white" {}
		_FadeBurnGlow ("Fade Burn Glow", Range(1, 250)) = 2
		_OutlineColor ("Outline Base Color", Vector) = (1,1,1,1)
		_OutlineAlpha ("Outline Base Alpha", Range(0, 1)) = 1
		_OutlineGlow ("Outline Base Glow", Range(1, 100)) = 1.5
		_OutlineWidth ("Outline Base Width", Range(0, 0.2)) = 0.004
		_OutlinePixelWidth ("Outline Base Pixel Width", Float) = 1
		[Space] _OutlineTex ("Outline Texture", 2D) = "white" {}
		_OutlineTexXSpeed ("Texture scroll speed X", Range(-50, 50)) = 10
		_OutlineTexYSpeed ("Texture scroll speed Y", Range(-50, 50)) = 0
		[Space] _OutlineDistortTex ("Outline Distortion Texture", 2D) = "white" {}
		_OutlineDistortAmount ("Outline Distortion Amount", Range(0, 2)) = 0.5
		_OutlineDistortTexXSpeed ("Distortion scroll speed X", Range(-50, 50)) = 5
		_OutlineDistortTexYSpeed ("Distortion scroll speed Y", Range(-50, 50)) = 5
		_AlphaOutlineColor ("Color", Vector) = (1,1,1,1)
		_AlphaOutlineGlow ("Outline Glow", Range(1, 100)) = 5
		_AlphaOutlinePower ("Power", Range(0, 5)) = 1
		_AlphaOutlineMinAlpha ("Min Alpha", Range(0, 1)) = 0
		_AlphaOutlineBlend ("Blend", Range(0, 1)) = 1
		_GradBlend ("Gradient Blend", Range(0, 1)) = 1
		_GradTopLeftCol ("Top Color", Vector) = (1,0,0,1)
		_GradTopRightCol ("Top Color 2", Vector) = (1,1,0,1)
		_GradBotLeftCol ("Bot Color", Vector) = (0,0,1,1)
		_GradBotRightCol ("Bot Color 2", Vector) = (0,1,0,1)
		[NoScaleOffset] _ColorSwapTex ("Color Swap Texture", 2D) = "black" {}
		[HDR] _ColorSwapRed ("Red Channel", Vector) = (1,1,1,1)
		_ColorSwapRedLuminosity ("Red luminosity", Range(-1, 1)) = 0.5
		[HDR] _ColorSwapGreen ("Green Channel", Vector) = (1,1,1,1)
		_ColorSwapGreenLuminosity ("Green luminosity", Range(-1, 1)) = 0.5
		[HDR] _ColorSwapBlue ("Blue Channel", Vector) = (1,1,1,1)
		_ColorSwapBlueLuminosity ("Blue luminosity", Range(-1, 1)) = 0.5
		_HsvShift ("Hue Shift", Range(0, 360)) = 180
		_HsvSaturation ("Saturation", Range(0, 2)) = 1
		_HsvBright ("Brightness", Range(0, 2)) = 1
		_HitEffectColor ("Hit Effect Color", Vector) = (1,1,1,1)
		_HitEffectGlow ("Glow Intensity", Range(1, 100)) = 5
		[Space] _HitEffectBlend ("Hit Effect Blend", Range(0, 1)) = 1
		_NegativeAmount ("Negative Amount", Range(0, 1)) = 1
		_PixelateSize ("Pixelate size", Range(4, 512)) = 32
		[NoScaleOffset] _ColorRampTex ("Color ramp Texture", 2D) = "white" {}
		_ColorRampLuminosity ("Color ramp luminosity", Range(-1, 1)) = 0
		[Toggle()] _ColorRampOutline ("Affects everything?", Float) = 0
		_GreyscaleLuminosity ("Greyscale luminosity", Range(-1, 1)) = 0
		[Toggle()] _GreyscaleOutline ("Affects everything?", Float) = 0
		_GreyscaleTintColor ("Greyscale Tint Color", Vector) = (1,1,1,1)
		_PosterizeNumColors ("Number of Colors", Range(0, 100)) = 8
		_PosterizeGamma ("Posterize Amount", Range(0.1, 10)) = 0.75
		[Toggle()] _PosterizeOutline ("Affects everything?", Float) = 0
		_BlurIntensity ("Blur Intensity", Range(0, 100)) = 10
		[Toggle()] _BlurHD ("Blur is Low Res?", Float) = 0
		_MotionBlurAngle ("Motion Blur Angle", Range(-1, 1)) = 0.1
		_MotionBlurDist ("Motion Blur Distance", Range(-3, 3)) = 1.25
		_GhostColorBoost ("Ghost Color Boost", Range(0, 5)) = 1
		_GhostTransparency ("Ghost Transparency", Range(0, 1)) = 0
		_InnerOutlineColor ("Inner Outline Color", Vector) = (1,0,0,1)
		_InnerOutlineThickness ("Outline Thickness", Range(0, 3)) = 1
		_InnerOutlineAlpha ("Inner Outline Alpha", Range(0, 1)) = 1
		_InnerOutlineGlow ("Inner Outline Glow", Range(1, 250)) = 4
		_AlphaCutoffValue ("Alpha cutoff value", Range(0, 1)) = 0.25
		[Toggle()] _OnlyOutline ("Only render outline?", Float) = 0
		[Toggle()] _OnlyInnerOutline ("Only render inner outline?", Float) = 0
		_HologramStripesAmount ("Stripes Amount", Range(0, 1)) = 0.1
		_HologramUnmodAmount ("Unchanged Amount", Range(0, 1)) = 0
		_HologramStripesSpeed ("Stripes Speed", Range(-20, 20)) = 4.5
		_HologramMinAlpha ("Min Alpha", Range(0, 1)) = 0.1
		_HologramMaxAlpha ("Max Alpha", Range(0, 100)) = 0.75
		_ChromAberrAmount ("ChromAberr Amount", Range(0, 1)) = 1
		_ChromAberrAlpha ("ChromAberr Alpha", Range(0, 1)) = 0.4
		_GlitchAmount ("Glitch Amount", Range(0, 20)) = 3
		_FlickerPercent ("Flicker Percent", Range(0, 1)) = 0.05
		_FlickerFreq ("Flicker Frequency", Range(0, 5)) = 0.2
		_FlickerAlpha ("Flicker Alpha", Range(0, 1)) = 0
		_ShadowX ("Shadow X Axis", Range(-0.5, 0.5)) = 0.1
		_ShadowY ("Shadow Y Axis", Range(-0.5, 0.5)) = -0.05
		_ShadowAlpha ("Shadow Alpha", Range(0, 1)) = 0.5
		_ShadowColor ("Shadow Color", Vector) = (0,0,0,1)
		_HandDrawnAmount ("Hand Drawn Amount", Range(0, 20)) = 10
		_HandDrawnSpeed ("Hand Drawn Speed", Range(1, 15)) = 5
		_GrassSpeed ("Speed", Range(0, 50)) = 2
		_GrassWind ("Bend amount", Range(0, 50)) = 20
		[Space] [Toggle()] _GrassManualToggle ("Manually animated?", Float) = 0
		_GrassManualAnim ("Manual Anim Value", Range(-1, 1)) = 1
		_WaveAmount ("Wave Amount", Range(0, 25)) = 7
		_WaveSpeed ("Wave Speed", Range(0, 25)) = 10
		_WaveStrength ("Wave Strength", Range(0, 25)) = 7.5
		_WaveX ("Wave X Axis", Range(0, 1)) = 0
		_WaveY ("Wave Y Axis", Range(0, 1)) = 0.5
		_RectSize ("Rect Size", Range(1, 4)) = 1
		_OffsetUvX ("X axis", Range(-1, 1)) = 0
		_OffsetUvY ("Y axis", Range(-1, 1)) = 0
		_ClipUvLeft ("Clipping Left", Range(0, 1)) = 0
		_ClipUvRight ("Clipping Right", Range(0, 1)) = 0
		_ClipUvUp ("Clipping Up", Range(0, 1)) = 0
		_ClipUvDown ("Clipping Down", Range(0, 1)) = 0
		_TextureScrollXSpeed ("Speed X Axis", Range(-5, 5)) = 1
		_TextureScrollYSpeed ("Speed Y Axis", Range(-5, 5)) = 0
		_ZoomUvAmount ("Zoom Amount", Range(0.1, 5)) = 0.5
		_DistortTex ("Distortion Texture", 2D) = "white" {}
		_DistortAmount ("Distortion Amount", Range(0, 2)) = 0.5
		_DistortTexXSpeed ("Scroll speed X", Range(-50, 50)) = 5
		_DistortTexYSpeed ("Scroll speed Y", Range(-50, 50)) = 5
		_TwistUvAmount ("Twist Amount", Range(0, 3.1416)) = 1
		_TwistUvPosX ("Twist Pos X Axis", Range(0, 1)) = 0.5
		_TwistUvPosY ("Twist Pos Y Axis", Range(0, 1)) = 0.5
		_TwistUvRadius ("Twist Radius", Range(0, 3)) = 0.75
		_RotateUvAmount ("Rotate Angle(radians)", Range(0, 6.2831)) = 0
		_FishEyeUvAmount ("Fish Eye Amount", Range(0, 0.5)) = 0.35
		_PinchUvAmount ("Pinch Amount", Range(0, 0.5)) = 0.35
		_ShakeUvSpeed ("Shake Speed", Range(0, 20)) = 2.5
		_ShakeUvX ("X Multiplier", Range(0, 5)) = 1.5
		_ShakeUvY ("Y Multiplier", Range(0, 5)) = 1
		_ColorChangeTolerance ("Tolerance", Range(0, 1)) = 0.25
		_ColorChangeTarget ("Color to change", Vector) = (1,0,0,1)
		[HDR] _ColorChangeNewCol ("New Color", Vector) = (1,1,0,1)
		_ColorChangeLuminosity ("New Color Luminosity", Range(0, 1)) = 0
		_RoundWaveStrength ("Wave Strength", Range(0, 1)) = 0.7
		_RoundWaveSpeed ("Wave Speed", Range(0, 5)) = 2
		[Toggle()] _BillboardY ("Billboard on both axis?", Float) = 0
		_ZWrite ("Depth Write", Float) = 0
		_MySrcMode ("SrcMode", Float) = 5
		_MyDstMode ("DstMode", Float) = 10
		_ShineColor ("Shine Color", Vector) = (1,1,1,1)
		_ShineLocation ("Shine Location", Range(0, 1)) = 0.5
		_ShineRotate ("Rotate Angle(radians)", Range(0, 6.2831)) = 0
		_ShineWidth ("Shine Width", Range(0.05, 1)) = 0.1
		_ShineGlow ("Shine Glow", Range(0, 100)) = 1
		[NoScaleOffset] _ShineMask ("Shine Mask", 2D) = "white" {}
		_GlitchSize ("Glitch Size", Range(0.25, 5)) = 1
		_HologramStripeColor ("Stripes Color", Vector) = (0,1,1,1)
		_GradBoostX ("Boost X axis", Range(0.1, 5)) = 1.2
		_GradBoostY ("Boost Y axis", Range(0.1, 5)) = 1.2
		[Toggle()] _GradIsRadial ("Radial Gradient?", Float) = 0
		_AlphaRoundThreshold ("Round Threshold", Range(0.005, 1)) = 0.5
		_GrassRadialBend ("Radial Bend", Range(0, 5)) = 0.1
		_ColorChangeTolerance2 ("Tolerance 2", Range(0, 1)) = 0.25
		_ColorChangeTarget2 ("Color to change 2", Vector) = (1,0,0,1)
		[HDR] _ColorChangeNewCol2 ("New Color 2", Vector) = (1,1,0,1)
		_ColorChangeTolerance3 ("Tolerance 3", Range(0, 1)) = 0.25
		_ColorChangeTarget3 ("Color to change 3", Vector) = (1,0,0,1)
		[HDR] _ColorChangeNewCol3 ("New Color 3", Vector) = (1,1,0,1)
		_Contrast ("Contrast", Range(0, 6)) = 1
		_Brightness ("Brightness", Range(-1, 1)) = 0
		_ColorSwapBlend ("Color Swap Blend", Range(0, 1)) = 1
		_ColorRampBlend ("Color Ramp Blend", Range(0, 1)) = 1
		_GreyscaleBlend ("Greyscale Blend", Range(0, 1)) = 1
		_GhostBlend ("Ghost Blend", Range(0, 1)) = 1
		_HologramBlend ("Hologram Blend", Range(0, 1)) = 1
		[AllIn1ShaderGradient] _ColorRampTexGradient ("Color ramp Gradient", 2D) = "white" {}
		_OverlayTex ("Overlay Texture", 2D) = "white" {}
		_OverlayColor ("Overlay Color", Vector) = (1,1,1,1)
		_OverlayGlow ("Overlay Glow", Range(0, 25)) = 1
		_OverlayBlend ("Overlay Blend", Range(0, 1)) = 1
		_ZTestMode ("Z Test Mode", Float) = 4
		_CullingOption ("Culling Option", Float) = 0
		[HideInInspector] _MinXUV ("_MinXUV", Range(0, 1)) = 0
		[HideInInspector] _MaxXUV ("_MaxXUV", Range(0, 1)) = 1
		[HideInInspector] _MinYUV ("_MinYUV", Range(0, 1)) = 0
		[HideInInspector] _MaxYUV ("_MaxYUV", Range(0, 1)) = 1
		[HideInInspector] _RandomSeed ("_MaxYUV", Range(0, 10000)) = 0
		_EditorDrawers ("Editor Drawers", Float) = 6
	
_SrcBlend("Source blend",Float)=5
_DstBlend("Destination blend",Float)=10
_Cull("Cull",Float)=0
_ZWrite("Depth write",Float)=0

}
// Telegraph adapter preserves original textures, scrolling, wave, distortion, alpha and color fields.

SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
Pass {Name "ForwardLit" Tags {"LightMode"="UniversalForward"}
Blend [_SrcBlend] [_DstBlend] ZWrite [_ZWrite] Cull [_Cull] ZTest [_ZTestMode]
HLSLPROGRAM
#pragma vertex Vertex
#pragma fragment Fragment
#pragma shader_feature_local _ TEXTURESCROLL_ON
#pragma shader_feature_local _ WAVEUV_ON
#pragma shader_feature_local _ DISTORT_ON
#pragma shader_feature_local _ ALPHAROUND_ON
#pragma shader_feature_local _ GLOW_ON
#pragma shader_feature_local _ OUTLINE_ON
#pragma shader_feature_local _ GRADIENT_ON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
TEXTURE2D(_DistortTex);SAMPLER(sampler_DistortTex);
TEXTURE2D(_GlowTex);SAMPLER(sampler_GlowTex);
CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST,_MainTex_TexelSize,_Color,_GlowColor,_OutlineColor,_GradTopLeftCol,_GradTopRightCol,_GradBotLeftCol,_GradBotRightCol;
float _Alpha,_Glow,_GlowGlobal,_OutlineAlpha,_OutlineGlow,_OutlineWidth,_OutlinePixelWidth,_GradBlend;
float _TextureScrollXSpeed,_TextureScrollYSpeed,_WaveAmount,_WaveSpeed,_WaveStrength,_WaveX,_WaveY;
float _DistortAmount,_DistortTexXSpeed,_DistortTexYSpeed,_AlphaRoundThreshold;
CBUFFER_END
struct A{float4 positionOS:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
struct V{float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
V Vertex(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.uv=TRANSFORM_TEX(i.uv,_MainTex);o.color=i.color;return o;}
half4 Fragment(V i):SV_Target{
float2 uv=i.uv;
#if defined(TEXTURESCROLL_ON)
uv+=_Time.y*float2(_TextureScrollXSpeed,_TextureScrollYSpeed);
#endif
#if defined(WAVEUV_ON)
uv+=sin(i.uv.yx*_WaveAmount+_Time.y*_WaveSpeed)*_WaveStrength*.01*float2(_WaveX,_WaveY);
#endif
#if defined(DISTORT_ON)
uv+=(SAMPLE_TEXTURE2D(_DistortTex,sampler_DistortTex,i.uv+_Time.y*float2(_DistortTexXSpeed,_DistortTexYSpeed)).rg*2-1)*_DistortAmount;
#endif
half4 sample=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);half4 color=sample*_Color*i.color;color.a*=_Alpha;
#if defined(ALPHAROUND_ON)
color.a=step(_AlphaRoundThreshold,sample.a)*_Color.a*i.color.a*_Alpha;
#endif
#if defined(GRADIENT_ON)
half3 gradient=lerp(lerp(_GradBotLeftCol.rgb,_GradBotRightCol.rgb,i.uv.x),lerp(_GradTopLeftCol.rgb,_GradTopRightCol.rgb,i.uv.x),i.uv.y);color.rgb*=lerp(half3(1,1,1),gradient,_GradBlend);
#endif
#if defined(GLOW_ON)
color.rgb+=SAMPLE_TEXTURE2D(_GlowTex,sampler_GlowTex,uv).rgb*_GlowColor.rgb*_Glow*_GlowGlobal;
#endif
#if defined(OUTLINE_ON)
float2 w=max(_OutlineWidth.xx,_MainTex_TexelSize.xy*_OutlinePixelWidth);
half alpha=max(max(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(w.x,0)).a,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv-float2(w.x,0)).a),max(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(0,w.y)).a,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv-float2(0,w.y)).a));
color.rgb=lerp(_OutlineColor.rgb*_OutlineGlow,color.rgb,sample.a);color.a=max(color.a,saturate(alpha-sample.a)*_OutlineAlpha*i.color.a);
#endif
return color;
}
ENDHLSL
}}

}