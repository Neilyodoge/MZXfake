Shader "Hidden/VolumetricFog2/Noise2DGen"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _SpecularColor ("Specular Color", Color) = (1,1,1,1)
        _SpecularIntensity ("Specular Intensity", Float) = 0
        _SpecularThreshold ("Specular Threshold", Float) = 1
        _SunDir ("Sun Direction", Vector) = (0,1,0,0)
    }
    // Unity 2022 reconstruction of recovered noise-lighting uniforms.
    // Original GPU-program equivalence and main volume rendering are pending.
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize, _Color, _SpecularColor, _SunDir;
            float _SpecularIntensity, _SpecularThreshold;
            float4 frag(v2f_img input) : SV_Target
            {
                float density = tex2D(_MainTex, input.uv).r;
                float2 gradient = float2(
                    tex2D(_MainTex, input.uv + float2(_MainTex_TexelSize.x,0)).r - density,
                    tex2D(_MainTex, input.uv + float2(0,_MainTex_TexelSize.y)).r - density);
                float3 normal = normalize(float3(-gradient.x, 0.05, -gradient.y));
                float3 sun = normalize(_SunDir.xyz + float3(0,0.00001,0));
                float highlight = saturate(dot(normal,sun)) * max(0.0,_SpecularThreshold);
                highlight = saturate(highlight) * max(0.0,_SpecularIntensity);
                return float4(_Color.rgb + _SpecularColor.rgb * highlight, density);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
