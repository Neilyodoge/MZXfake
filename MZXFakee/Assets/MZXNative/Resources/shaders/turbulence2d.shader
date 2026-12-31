Shader "Hidden/VolumetricFog2/Turbulence2D"
{
    Properties
    {
        _MainTex ("Noise", 2D) = "white" {}
        _TurbulenceAmount ("Turbulence Amount", Float) = 0.5
        _NoiseStrength ("Noise Strength", Float) = 1
        _NoiseFinalMultiplier ("Noise Final Multiplier", Float) = 1
    }
    // Unity 2022 reconstruction of the recovered two-pass noise interface.
    // Uses the original profile texture. Original GPU-program equivalence is pending.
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
            float _TurbulenceAmount, _NoiseStrength, _NoiseFinalMultiplier;
            float4 frag(v2f_img input) : SV_Target
            {
                float2 drift = float2(_TurbulenceAmount * 0.013, _TurbulenceAmount * -0.017);
                float2 flow = tex2D(_MainTex, input.uv + drift).rg * 2.0 - 1.0;
                float density = tex2D(_MainTex, input.uv + flow * 0.025 + drift * 0.5).r;
                density = saturate(lerp(1.0, density, saturate(_NoiseStrength)) * max(0.0, _NoiseFinalMultiplier));
                return density.xxxx;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
