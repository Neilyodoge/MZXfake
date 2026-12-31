Shader "MZX/Original Dew Post Processing"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
            TEXTURE2D(_VFNoise); SAMPLER(sampler_VFNoise);
            TEXTURE2D(_RefractionNormal); SAMPLER(sampler_RefractionNormal);
            float _Finishing,_SharpenAmount,_SharpenRadius,_SharpenContrast,_Refraction;
            float _ThicknessMultiplier, _OutlineMultiplier, _CartoonOutline;
            float _VFIntensity, _VFIntensityBottom, _VFNoiseWeight;
            float4 _VFRange, _VFRangeBottom, _VFColor, _VFNoiseScale, _VFNoiseScroll;
            int _VFSteps;
            half4 Fragment(Varyings input):SV_Target
            {
                float2 uv = input.texcoord;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                if(_Finishing>.5)
                {
                    float2 normal=SAMPLE_TEXTURE2D(_RefractionNormal,sampler_RefractionNormal,uv).rg*2-1;
                    uv=saturate(uv+normal*_Refraction*.05);
                    color=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv);
                    float2 delta=rcp(_ScaledScreenParams.xy)*max(_SharpenRadius,.1);
                    half3 blurred=(SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+float2(delta.x,0)).rgb+SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv-float2(delta.x,0)).rgb+SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+float2(0,delta.y)).rgb+SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv-float2(0,delta.y)).rgb)*.25;
                    color.rgb=max(0,color.rgb+(color.rgb-blurred)*_SharpenAmount*_SharpenContrast);
                    return color;
                }
                float raw = SampleSceneDepth(uv);
                float eye = LinearEyeDepth(raw, _ZBufferParams);
                float2 pixel = rcp(_ScaledScreenParams.xy) * max(_ThicknessMultiplier, .1);
                float3 normal = SampleSceneNormals(uv);
                float edge = 0;
                const float2 directions[4] = { float2(1,0), float2(-1,0), float2(0,1), float2(0,-1) };
                [unroll] for (int k=0; k<4; k++)
                {
                    float2 q = saturate(uv+directions[k]*pixel);
                    float depth = LinearEyeDepth(SampleSceneDepth(q), _ZBufferParams);
                    float3 neighbour = SampleSceneNormals(q);
                    edge += saturate(abs(depth-eye)/max(eye,.01)*12) + saturate(1-dot(normal,neighbour))*.25;
                }
                color.rgb *= 1-saturate(edge*_OutlineMultiplier)*saturate(_CartoonOutline)*.65;
                #if !UNITY_REVERSED_Z
                raw = lerp(UNITY_NEAR_CLIP_VALUE,1,raw);
                #endif
                float3 world = ComputeWorldSpacePosition(uv,raw,UNITY_MATRIX_I_VP);
                float3 start = _WorldSpaceCameraPos;
                float density = 0;
                int steps = max(_VFSteps,1);
                [loop] for (int s=0; s<steps; s++)
                {
                    float3 samplePosition = lerp(start,world,(s+.5)/steps);
                    float upper = saturate((samplePosition.y-_VFRange.x)/max(_VFRange.y-_VFRange.x,.001))*_VFIntensity;
                    float lower = (1-saturate((samplePosition.y-_VFRangeBottom.x)/max(_VFRangeBottom.y-_VFRangeBottom.x,.001)))*_VFIntensityBottom;
                    float noise = SAMPLE_TEXTURE2D(_VFNoise,sampler_VFNoise,samplePosition.xz*_VFNoiseScale.xy*.1+_Time.y*_VFNoiseScroll.xy).r;
                    density += (upper+lower)*lerp(1,noise,saturate(_VFNoiseWeight));
                }
                float fog = 1-exp(-density/steps*distance(start,world)*.025);
                color.rgb = lerp(color.rgb,_VFColor.rgb,saturate(fog));
                return color;
            }
            ENDHLSL
        }
    }
}
