Shader "MZX Adapted/volumetricfog2durp" {
Properties {

		[HideInInspector] _MainTex ("Main Texture", 2D) = "white" {}
		[HideInInspector] _Color ("Color", Vector) = (1,1,1,1)
		[HideInInspector] _NoiseTex ("Noise Texture", 2D) = "white" {}
		[HideInInspector] _DetailTex ("Detail Texture", 3D) = "white" {}
		[HideInInspector] _NoiseScale ("Noise Scale", Float) = 0.025
		[HideInInspector] _NoiseFinalMultiplier ("Noise Scale", Float) = 1
		[HideInInspector] _NoiseStrength ("Noise Strength", Float) = 1
		[HideInInspector] _Density ("Density", Float) = 1
		[HideInInspector] _DeepObscurance ("Deep Obscurance", Range(0, 2)) = 0.7
		[HideInInspector] _LightColor ("Light Color", Vector) = (1,1,1,1)
		[HideInInspector] _LightDiffusionData ("Sun Diffusion Data", Vector) = (32,0.4,100,1)
		[HideInInspector] _SunDir ("Sun Direction", Vector) = (1,0,0,1)
		[HideInInspector] _ShadowData ("Shadow Data", Vector) = (0.5,0,62500,1)
		[HideInInspector] _WindDirection ("Wind Direction", Vector) = (1,0,0,1)
		[HideInInspector] _DetailWindDirection ("Detail Wind Direction", Vector) = (1,0,0,1)
		[HideInInspector] _RayMarchSettings ("Raymarch Settings", Vector) = (2,0.01,1,0.1)
		[HideInInspector] _BoundsCenter ("Bounds Center", Vector) = (0,0,0,1)
		[HideInInspector] _BoundsExtents ("Bounds Size", Vector) = (0,0,0,1)
		[HideInInspector] _BoundsBorder ("Bounds Border", Vector) = (0,1,0,1)
		[HideInInspector] _BoundsData ("Bounds Data", Vector) = (0,0,1,1)
		[HideInInspector] _DetailData ("Detail Data", Vector) = (0.5,4,-0.5,0)
		[HideInInspector] _DetailColor ("Detail Color", Vector) = (0.5,0.5,0.5,0)
		[HideInInspector] _DetailOffset ("Detail Offset", Float) = -0.5
		[HideInInspector] _DistanceData ("Distance Data", Vector) = (0,5,1,1)
		[HideInInspector] _DepthGradientTex ("Depth Gradient Texture", 2D) = "white" {}
		[HideInInspector] _HeightGradientTex ("Height Gradient Texture", 2D) = "white" {}
		[HideInInspector] _SpecularThreshold ("Specular Threshold", Float) = 0.5
		[HideInInspector] _SpecularIntensity ("Specular Intensity", Float) = 0
		[HideInInspector] _SpecularColor ("Specular Color", Vector) = (0.5,0.5,0.5,0)
		[HideInInspector] _FogOfWarCenterAdjusted ("FoW Center Adjusted", Vector) = (0,0,0,1)
		[HideInInspector] _FogOfWarSize ("FoW Size", Vector) = (0,0,0,1)
		[HideInInspector] _FogOfWarCenter ("FoW Center", Vector) = (0,0,0,1)
		[HideInInspector] _FogOfWar ("FoW Texture", 2D) = "white" {}
		[HideInInspector] _BlueNoise ("_Blue Noise Texture", 2D) = "white" {}
		[HideInInspector] _MaxDistanceData ("Max Lengh Data", Vector) = (100000,0.00001,0,1)
		[HideInInspector] _NativeLightsMultiplier ("Native Lights Multiplier", Float) = 1
		[HideInInspector] _APVIntensityMultiplier ("APV Intensity Multiplier", Float) = 1
		[HideInInspector] _NearStepping ("Near Stepping", Float) = 8
	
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
}
// URP14 compatibility adapter. Original shading graph is not recovered.
SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" } UsePass "Universal Render Pipeline/Particles/Unlit/ForwardLit" }
}
