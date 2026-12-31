Shader "Dew/DamageNumberSDF" {
	Properties {
		[PerRendererData] _MainTex ("Atlas", 2D) = "white" {}
		[HDR] _Color ("Tint", Vector) = (1,1,1,1)
		_Threshold ("Edge Threshold", Range(0, 1)) = 0.5
		_OutlineWidth ("Outline Width", Range(0, 0.5)) = 0
		_OutlineColor ("Outline Color", Vector) = (0,0,0,1)
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	    // Unity 2022 adapter: retain original sprites, colors and stencil clipping.
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #pragma shader_feature_local _ OVERLAY_ON
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct appdata { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float4 outline:TANGENT; };
            struct v2f { float4 vertex:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; float4 local:TEXCOORD1; float4 outline:TEXCOORD2; };
            sampler2D _MainTex;
            sampler2D _OverlayTex;
            float4 _OverlayTex_ST;
            float _OverlayBlend;
            fixed4 _Color, _TextureSampleAdd;
            float4 _ClipRect;
            float _Threshold, _OutlineWidth;
            v2f vert(appdata v) { v2f o; o.local=v.vertex; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color*_Color; o.outline=v.outline; return o; }
            fixed4 frag(v2f i):SV_Target
            {
                fixed4 color=(tex2D(_MainTex,i.uv)+_TextureSampleAdd)*i.color;
                #ifdef OVERLAY_ON
                fixed3 overlay=tex2D(_OverlayTex,i.uv*_OverlayTex_ST.xy+_OverlayTex_ST.zw).rgb;
                color.rgb=lerp(color.rgb,overlay*i.color.rgb,saturate(_OverlayBlend));
                #endif
                float distance=tex2D(_MainTex,i.uv).a; float softness=max(fwidth(distance),.005); float face=smoothstep(_Threshold-softness,_Threshold+softness,distance); float alpha=smoothstep(_Threshold-_OutlineWidth-softness,_Threshold-_OutlineWidth+softness,distance); color.rgb=lerp(i.outline.rgb,i.color.rgb,face); color.a=alpha*i.color.a;
                #ifdef UNITY_UI_CLIP_RECT
                color.a*=UnityGet2DClipping(i.local.xy,_ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a-.001);
                #endif
                return color;
            }
            ENDCG
        }
    }
}
