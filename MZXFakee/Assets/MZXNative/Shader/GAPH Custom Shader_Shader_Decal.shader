Shader "GAPH Custom Shader/Shader_Decal" {
	Properties {
		[Header(Main Settings)] [Space] [HDR] _TintColor ("TintColor", Color) = (1,1,1,1)
		[Toggle(IS_USE_SECOND_TINTCOLOR)] _SecondTintColor ("Is Use Second Tintcolor", Float) = 0
		[HDR] _TintColor2 ("TintColor2", Color) = (1,1,1,1)
		_MainTex ("MainTexture", 2D) = "white" {}
		_ColorFactor ("Color Factor", Float) = 1
		[Toggle(IS_TEXTURE_ANIMATE)] _TextureAnimate ("Is Texture Animate", Float) = 0
		_TextureAnimateSpeed ("Texture Animate Speed", Float) = 1
		[Toggle(IS_NORMAL_DISTORTION)] _NormalDistortion ("Is Normal Distortion", Float) = 0
		_NormalTex ("Normal Tex", 2D) = "white" {}
		_NormalDistortionFactor ("Normal Distortion Factor", Float) = 1
		[Toggle(IS_NORMAL_ANIMATE)] _NormalAnimate ("Is Normal Animate", Float) = 0
		_NormalAnimateSpeed ("Normal Animate Speed", Float) = 1
		[Toggle(IS_MASK_FADE)] _MaskFade ("Is Mask Fade", Float) = 0
		_MaskTex ("Mask Tex", 2D) = "white" {}
		_MaskCutOut ("Mask CutOut", Range(0, 1)) = 1
		[Header(Render)] [Space] [Toggle] _ZWrite ("ZWrite On/Off", Float) = 0
		[Enum(Culling Off,0, Culling Front, 1, Culling Back, 2)] _Culling ("Culling", Float) = 2
		[Enum(UnityEngine.Rendering.BlendMode)] _BlendSrc ("BlendSrc", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _BlendDst ("BlendDst", Float) = 1
		_ZTest1 ("_ZTest1", Float) = 5
	}

    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass {
            Name "OriginalProjectedDecal"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend [_BlendSrc] [_BlendDst]
            ZWrite Off
            ZTest [_ZTest1]
            Cull Front
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex MZXDecalVertex
            #pragma fragment MZXDecalFragment
            #pragma multi_compile_instancing
            #pragma shader_feature_local _ IS_MASK_FADE
            #pragma shader_feature_local _ IS_TEXTURE_ANIMATE
            #pragma shader_feature_local _ IS_NORMAL_ANIMATE
            #pragma shader_feature_local _ IS_NORMAL_DISTORTION
            #include "Assets/MZX/Rendering/Shaders/OriginalProjectedDecal.hlsl"
            ENDHLSL
        }
    }
}
