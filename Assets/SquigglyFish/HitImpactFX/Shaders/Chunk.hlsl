// Shared part of the passes of Chunk.shader. A separate file because a SubShader-level HLSLINCLUDE
// block would also land in the shader's other (URP / Built-in) SubShader.
#ifndef SQUIGGLYFISH_FX_CHUNK_INCLUDED
#define SQUIGGLYFISH_FX_CHUNK_INCLUDED

#include "FxCommon.hlsl"

CBUFFER_START(UnityPerMaterial)
float4 _Light, _Mid, _Dark;
CBUFFER_END

struct ChunkVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    UNITY_VERTEX_OUTPUT_STEREO
};

ChunkVaryings vert(FxAttributes v)
{
    ChunkVaryings o = (ChunkVaryings)0;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 center = v.centerSpeed.xyz;
    float3 position = center + (v.positionOS.xyz - center) * (1.0 - smoothstep(0.75, 1.0, v.uvAgeSize.z));
    o.positionWS = TransformObjectToWorld(position);
    o.positionCS = TransformWorldToHClip(o.positionWS);
    return o;
}

#endif
