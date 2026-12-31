Shader "Hidden/SC Post Effects/Refraction" {
Properties {





	



_MainTex ("Source",2D)="white" {}


}
// Unity 2022 implementation reconstructed from original runtime interfaces.
// Original compiled GPU-program equivalence remains unverified.

SubShader { Tags { "RenderPipeline"="UniversalPipeline" } Cull Off ZWrite Off ZTest Always
Pass { Name "Refraction" HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert_img
#pragma fragment Frag
#include "UnityCG.cginc"
sampler2D _MainTex,_RefractionNormal;
float4 _Params, _Tint;
half4 Frag(v2f_img i):SV_Target {
    float3 n=UnpackNormal(tex2D(_RefractionNormal,i.uv));
    float2 uv=saturate(i.uv+n.xy*_Params.x);
    half4 color=tex2D(_MainTex,uv);
    color.rgb=lerp(color.rgb,color.rgb*_Tint.rgb,saturate(_Tint.a));
    return color;
}
ENDHLSL }
}

Fallback Off
}
