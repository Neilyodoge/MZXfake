Shader "UI/TickedBar" {
Properties {


        _Color ("Tint", Color) = (1,1,1,1)
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_TickColor ("Tick Color", Vector) = (1,1,1,1)
		_MaxValue ("Max Value", Float) = 1000
		_BigTickSepValue ("Big Tick Separation", Float) = 100
		_SmallTickSepValue ("Small Tick Separation", Float) = 10
		_BigTickPixelWidth ("Big Tick Pixel Width", Float) = 1
		_SmallTickPixelWidth ("Small Tick Pixel Width", Float) = 1
		[HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
		[HideInInspector] _Stencil ("Stencil ID", Float) = 0
		[HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
		[HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
		[HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
		[HideInInspector] _ColorMask ("Color Mask", Float) = 15
	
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
 #include "Assets/MZX/Rendering/Shaders/OriginalUITicks.hlsl"
 ENDCG
 }
}
}