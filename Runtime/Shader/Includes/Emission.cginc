//UNITY_SHADER_NO_UPGRADE
#ifndef GLTF_HLSL_INCLUDE
#define GLTF_HLSL_INCLUDE

// Works around Shader Graph bug UUM-94425 on UNITY_6000_0 before 6000.0.38f1: the Built-in target's Deferred
// pass fails to compile with Shadowmask or Subtractive lighting.
#if defined(BUILTIN_TARGET_API)
#ifndef UNITY_ALLOWED_MRT_COUNT
#define UNITY_ALLOWED_MRT_COUNT 8
#endif
#if !defined(LIGHTMAP_ON) && defined(LIGHTMAP_SHADOW_MIXING) && !defined(SHADOWS_SHADOWMASK)
#undef LIGHTMAP_SHADOW_MIXING
#endif
#endif

/// This is a replacement for HDRP's Emission Node that compiles/works on other targets as well
void glTFast_HDRP_GetEmissionHDRColor_float(float3 Color, float ExposureWeight, out float3 Output)
{
    float3 hdrColor = Color;

    #if SHADEROPTIONS_PRE_EXPOSITION // ExposureWeight Only in HDRP
    #ifdef SHADERGRAPH_PREVIEW
    float inverseExposureMultiplier = 1.0;
    #else
    float inverseExposureMultiplier = GetInverseCurrentExposureMultiplier();
    #endif
    // Inverse pre-expose using _EmissiveExposureWeight weight
    hdrColor = lerp(hdrColor * inverseExposureMultiplier, hdrColor, ExposureWeight);
    #endif

    Output = hdrColor;
}

#endif
