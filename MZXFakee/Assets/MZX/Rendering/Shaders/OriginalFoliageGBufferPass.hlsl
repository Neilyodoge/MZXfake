#ifndef MZX_ORIGINAL_FOLIAGE_GBUFFER_PASS_INCLUDED
#define MZX_ORIGINAL_FOLIAGE_GBUFFER_PASS_INCLUDED

#ifndef REQUIRES_WORLD_SPACE_POS_INTERPOLATOR
#define REQUIRES_WORLD_SPACE_POS_INTERPOLATOR
#endif
#include "Assets/MZX/Rendering/Shaders/OriginalFoliageOcclusion.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitGBufferPass.hlsl"

FragmentOutput MZXOcclusionLitGBufferPassFragment(Varyings input)
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    MZXFoliageOcclusionClip(input.positionWS, input.positionCS);
    return LitGBufferPassFragment(input);
}

#endif
