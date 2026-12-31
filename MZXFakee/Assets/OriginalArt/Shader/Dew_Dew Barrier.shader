Shader "MZX Restored/Dew_Dew Barrier" {
Properties {


		[Header(Colors)] [Space] [KeywordEnum(Linear, Gradient Texture)] _ColorMode ("     Source{Colors}", Float) = 0
		[HDR] _ColorShallow ("[_COLORMODE_LINEAR]     Shallow", Vector) = (0.35,0.6,0.75,0.8)
		[HDR] _ColorDeep ("[_COLORMODE_LINEAR]     Deep", Vector) = (0.65,0.9,1,1)
		[NoScaleOffset] _ColorGradient ("[_COLORMODE_GRADIENT_TEXTURE]     Gradient", 2D) = "white" {}
		_FadeDistance ("     Shallow depth", Float) = 0.5
		_WaterDepth ("     Gradient size", Float) = 5
		_LightContribution ("     Light Color Contribution", Range(0, 1)) = 0
		[Space] _WaterClearness ("     Transparency", Range(0, 1)) = 0.3
		_ShadowStrength ("     Shadow strength", Range(0, 1)) = 0.35
		[Header(Crest)] [Space] _CrestColor ("     Color{Crest}", Vector) = (1,1,1,0.9)
		_CrestSize ("     Size{Crest}", Range(0, 1)) = 0.1
		_CrestSharpness ("     Sharp transition{Crest}", Range(0, 1)) = 0.1
		[Space] [Header(Wave geometry)] [Space] [KeywordEnum(None, Round, Grid, Pointy)] _WaveMode ("     Shape{Wave}", Float) = 1
		_WaveSpeed ("[!_WAVEMODE_NONE]     Speed{Wave}", Float) = 0.5
		_WaveAmplitude ("[!_WAVEMODE_NONE]     Amplitude{Wave}", Float) = 0.25
		_WaveFrequency ("[!_WAVEMODE_NONE]     Frequency{Wave}", Float) = 1
		_WaveDirection ("[!_WAVEMODE_NONE]     Direction{Wave}", Range(-1, 1)) = 0
		_WaveNoise ("[!_WAVEMODE_NONE]     Noise{Wave}", Range(0, 1)) = 0.25
		[Space] [Header(Foam)] [Space] [KeywordEnum(None, Gradient Noise, Texture)] _FoamMode ("     Source{Foam}", Float) = 1
		[NoScaleOffset] _NoiseMap ("[_FOAMMODE_TEXTURE]           Texture{Foam}", 2D) = "white" {}
		[HDR] _FoamColor ("[!_FOAMMODE_NONE]     Color{Foam}", Vector) = (1,1,1,1)
		[Space] _FoamDepth ("[!_FOAMMODE_NONE]     Shore Depth{Foam}", Float) = 0.5
		_FoamNoiseAmount ("[!_FOAMMODE_NONE]     Shore Blending{Foam}", Range(0, 1)) = 1
		[Space] _FoamAmount ("[!_FOAMMODE_NONE]     Amount{Foam}", Range(0, 3)) = 0.25
		[Space] _FoamScale ("[!_FOAMMODE_NONE]     Scale{Foam}", Range(0, 3)) = 1
		_FoamStretchX ("[!_FOAMMODE_NONE]     Stretch X{Foam}", Range(0, 10)) = 1
		_FoamStretchY ("[!_FOAMMODE_NONE]     Stretch Y{Foam}", Range(0, 10)) = 1
		[Space] _FoamSharpness ("[!_FOAMMODE_NONE]     Sharpness{Foam}", Range(0, 1)) = 0.5
		[Space] _FoamSpeed ("[!_FOAMMODE_NONE]     Speed{Foam}", Float) = 0.1
		_FoamDirection ("[!_FOAMMODE_NONE]     Direction{Foam}", Range(-1, 1)) = 0
		[Space] [Header(Refraction)] [Space] _RefractionFrequency ("     Frequency", Float) = 35
		_RefractionAmplitude ("     Amplitude", Range(0, 0.1)) = 0.01
		_RefractionSpeed ("     Speed", Float) = 0.1
		_RefractionScale ("     Scale", Float) = 1
		[Space] [Header(Rendering options)] [Space] [ToggleOff] _Opaque ("     Opaque", Float) = 0
		[HideInInspector] _QueueOffset ("Queue offset", Float) = 0
	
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
        [HideInInspector] _ZWrite("__zw", Float) = 1.0
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0
        [HideInInspector] _BaseColorAddSubDiff("_ColorMode", Vector) = (0,0,0,0)
        [ToggleOff] _FlipbookBlending("__flipbookblending", Float) = 0.0
        [ToggleUI] _SoftParticlesEnabled("__softparticlesenabled", Float) = 0.0
        [ToggleUI] _CameraFadingEnabled("__camerafadingenabled", Float) = 0.0
        [ToggleUI] _DistortionEnabled("__distortionenabled", Float) = 0.0
        [HideInInspector] _SoftParticleFadeParams("__softparticlefadeparams", Vector) = (0,0,0,0)
        [HideInInspector] _CameraFadeParams("__camerafadeparams", Vector) = (0,0,0,0)
        [HideInInspector] _DistortionStrengthScaled("Distortion Strength Scaled", Float) = 0.1
        [HideInInspector] _FlipbookMode("flipbook", Float) = 0
        [HideInInspector] _Mode("mode", Float) = 0
        [HideInInspector] _Color("color", Color) = (1,1,1,1)

}
// Barrier-specific UV envelope, waves, depth gradient and foam restored from original DXBC.

SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
  Name "OriginalBarrier" Tags { "LightMode"="UniversalForward" }
  Cull Off ZWrite [_ZWrite] Blend SrcAlpha OneMinusSrcAlpha
  HLSLPROGRAM
  #pragma target 3.0
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
  #pragma multi_compile_fragment _ _SHADOWS_SOFT
  #pragma multi_compile_fog
  #pragma multi_compile_instancing
  #include "Assets/MZX/Rendering/Shaders/OriginalBarrier.hlsl"
  ENDHLSL
 }
}
}