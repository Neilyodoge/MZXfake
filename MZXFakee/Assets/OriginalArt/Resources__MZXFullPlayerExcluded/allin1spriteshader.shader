Shader "MZX Adapted/allin1spriteshader" {
Properties {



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
	
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5
        _BumpMap("Normal Map", 2D) = "bump" {}
        [HDR] _EmissionColor("Color", Color) = (0,0,0)
        _EmissionMap("Emission", 2D) = "white" {}
        _SoftParticlesNearFadeDistance("Soft Particles Near Fade", Float) = 0.0
        _SoftParticlesFarFadeDistance("Soft Particles Far Fade", Float) = 1.0
        _CameraNearFadeDistance("Camera Near Fade", Float) = 1.0
        _CameraFarFadeDistance("Camera Far Fade", Float) = 2.0
        _DistortionBlend("Distortion Blend", Range(0.0, 1.0)) = 0.5
        _DistortionStrength("Distortion Strength", Float) = 1.0
        _Surface("__surface", Float) = 0.0
        _Blend("__mode", Float) = 0.0
        _Cull("__cull", Float) = 2.0
        [ToggleUI] _AlphaClip("__clip", Float) = 0.0
        [HideInInspector] _BlendOp("__blendop", Float) = 0.0
        [HideInInspector] _SrcBlend("__src", Float) = 1.0
        [HideInInspector] _DstBlend("__dst", Float) = 0.0
        [HideInInspector] _SrcBlendAlpha("__srcA", Float) = 1.0
        [HideInInspector] _DstBlendAlpha("__dstA", Float) = 0.0
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0
        _ColorMode("_ColorMode", Float) = 0.0
        [HideInInspector] _BaseColorAddSubDiff("_ColorMode", Vector) = (0,0,0,0)
        [ToggleOff] _FlipbookBlending("__flipbookblending", Float) = 0.0
        [ToggleUI] _SoftParticlesEnabled("__softparticlesenabled", Float) = 0.0
        [ToggleUI] _CameraFadingEnabled("__camerafadingenabled", Float) = 0.0
        [ToggleUI] _DistortionEnabled("__distortionenabled", Float) = 0.0
        [HideInInspector] _SoftParticleFadeParams("__softparticlefadeparams", Vector) = (0,0,0,0)
        [HideInInspector] _CameraFadeParams("__camerafadeparams", Vector) = (0,0,0,0)
        [HideInInspector] _DistortionStrengthScaled("Distortion Strength Scaled", Float) = 0.1
        _QueueOffset("Queue offset", Float) = 0.0
        [HideInInspector] _FlipbookMode("flipbook", Float) = 0
        [HideInInspector] _Mode("mode", Float) = 0

[HideInInspector] _MZXUI_GLOW("Original GLOW",Float)=0
[HideInInspector] _MZXUI_DISTORT("Original DISTORT",Float)=0
[HideInInspector] _MZXUI_ALPHAROUND("Original ALPHAROUND",Float)=0
[HideInInspector] _MZXUI_OVERLAY("Original OVERLAY",Float)=0
[HideInInspector] _MZXUI_OVERLAYMULT("Original OVERLAYMULT",Float)=0
[HideInInspector] _MZXUI_FADE("Original FADE",Float)=0
[HideInInspector] _MZXUI_TEXTURESCROLL("Original TEXTURESCROLL",Float)=0
[HideInInspector] _MZXUI_ZOOMUV("Original ZOOMUV",Float)=0
[HideInInspector] _MZXUI_SHINE("Original SHINE",Float)=0
[HideInInspector] _MZXUI_HSV("Original HSV",Float)=0
[HideInInspector] _MZXUI_CLIPPING("Original CLIPPING",Float)=0
[HideInInspector] _MZXUI_GRADIENT2COL("Original GRADIENT2COL",Float)=0
[HideInInspector] _MZXUI_GRADIENT("Original GRADIENT",Float)=0
[HideInInspector] _MZXUI_BLUR("Original BLUR",Float)=0
[HideInInspector] _MZXUI_ALPHACUTOFF("Original ALPHACUTOFF",Float)=0
[HideInInspector] _MZXUI_CONTRAST("Original CONTRAST",Float)=0
[HideInInspector] _MZXUI_ROUNDWAVEUV("Original ROUNDWAVEUV",Float)=0
[HideInInspector] _MZXUI_OFFSETUV("Original OFFSETUV",Float)=0
[HideInInspector] _MZXUI_GREYSCALE("Original GREYSCALE",Float)=0
[HideInInspector] _MZXUI_POSTERIZE("Original POSTERIZE",Float)=0
[HideInInspector] _MZXUI_OUTBASE("Original OUTBASE",Float)=0
[HideInInspector] _MZXUI_OUTBASE8DIR("Original OUTBASE8DIR",Float)=0
[HideInInspector] _MZXUI_OUTTEX("Original OUTTEX",Float)=0
[HideInInspector] _MZXUI_OUTDIST("Original OUTDIST",Float)=0
[HideInInspector] _MZXUI_ONLYINNEROUTLINE("Original ONLYINNEROUTLINE",Float)=0
[HideInInspector] _MZXUI_POSTERIZEOUTLINE("Original POSTERIZEOUTLINE",Float)=0
[HideInInspector] _MZXUITestTime("Verification time",Float)=-1

[HideInInspector] _StencilComp("_StencilComp",Float)=8
[HideInInspector] _Stencil("_Stencil",Float)=0
[HideInInspector] _StencilOp("_StencilOp",Float)=0
[HideInInspector] _StencilWriteMask("_StencilWriteMask",Float)=255
[HideInInspector] _StencilReadMask("_StencilReadMask",Float)=255
[HideInInspector] _ColorMask("_ColorMask",Float)=15

[HideInInspector] _MZXUI_GLOW("Original GLOW",Float)=0
[HideInInspector] _MZXUI_DISTORT("Original DISTORT",Float)=0
[HideInInspector] _MZXUI_ALPHAROUND("Original ALPHAROUND",Float)=0
[HideInInspector] _MZXUI_OVERLAY("Original OVERLAY",Float)=0
[HideInInspector] _MZXUI_OVERLAYMULT("Original OVERLAYMULT",Float)=0
[HideInInspector] _MZXUI_FADE("Original FADE",Float)=0
[HideInInspector] _MZXUI_TEXTURESCROLL("Original TEXTURESCROLL",Float)=0
[HideInInspector] _MZXUI_ZOOMUV("Original ZOOMUV",Float)=0
[HideInInspector] _MZXUI_SHINE("Original SHINE",Float)=0
[HideInInspector] _MZXUI_HSV("Original HSV",Float)=0
[HideInInspector] _MZXUI_CLIPPING("Original CLIPPING",Float)=0
[HideInInspector] _MZXUI_GRADIENT2COL("Original GRADIENT2COL",Float)=0
[HideInInspector] _MZXUI_GRADIENT("Original GRADIENT",Float)=0
[HideInInspector] _MZXUI_BLUR("Original BLUR",Float)=0
[HideInInspector] _MZXUI_ALPHACUTOFF("Original ALPHACUTOFF",Float)=0
[HideInInspector] _MZXUI_CONTRAST("Original CONTRAST",Float)=0
[HideInInspector] _MZXUI_ROUNDWAVEUV("Original ROUNDWAVEUV",Float)=0
[HideInInspector] _MZXUI_OFFSETUV("Original OFFSETUV",Float)=0
[HideInInspector] _MZXUI_GREYSCALE("Original GREYSCALE",Float)=0
[HideInInspector] _MZXUI_POSTERIZE("Original POSTERIZE",Float)=0
[HideInInspector] _MZXUI_OUTBASE("Original OUTBASE",Float)=0
[HideInInspector] _MZXUI_OUTBASE8DIR("Original OUTBASE8DIR",Float)=0
[HideInInspector] _MZXUI_OUTTEX("Original OUTTEX",Float)=0
[HideInInspector] _MZXUI_OUTDIST("Original OUTDIST",Float)=0
[HideInInspector] _MZXUI_ONLYINNEROUTLINE("Original ONLYINNEROUTLINE",Float)=0
[HideInInspector] _MZXUI_POSTERIZEOUTLINE("Original POSTERIZEOUTLINE",Float)=0
[HideInInspector] _MZXUISpriteRect("Sprite UV bounds",Vector)=(0,0,1,1)
[HideInInspector] _MZXUIUseSpriteRect("Sprite UV bounds enabled",Float)=0
[HideInInspector] _MZXUITestTime("Verification time",Float)=-1

}
// Parameter reconstruction for URP14; original compiled shader source was not exported.

SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
 Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
 Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
 Blend SrcAlpha OneMinusSrcAlpha
 ColorMask [_ColorMask]
 Pass {
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
 #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
 #include "Assets/MZX/Rendering/Shaders/OriginalUISprite.hlsl"
 ENDCG
 }
}
}