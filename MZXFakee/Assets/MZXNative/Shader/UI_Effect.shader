Shader "UI/Effect" {
Properties {


		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		_GradientSpeedX ("Gradient Speed X", Float) = -0.07
		_GradientSpeedY ("Gradient Speed Y", Float) = 0.03
		_GradientNoiseScale ("Gradient Noise Scale", Float) = 6
		_EffectTilingX ("Effect Tiling X", Float) = 1
		_EffectTilingY ("Effect Tiling Y", Float) = 0.5
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		_FadeDirection ("Fade Direction", Float) = -1
		_FadePower ("Fade Power", Float) = 1
		_QuantitizeAlpha ("Quantitize Alpha", Float) = 10
		[Toggle(POWER_ALPHA)] _PowerAlpha ("Power Alpha", Float) = 0
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	
[HideInInspector] _MZXUITestTime("Verification time",Float)=-1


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
 #include "Assets/MZX/Rendering/Shaders/OriginalUIWave.hlsl"
 ENDCG
 }
}
}