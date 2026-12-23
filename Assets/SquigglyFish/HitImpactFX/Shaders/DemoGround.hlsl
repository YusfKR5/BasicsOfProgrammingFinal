// Shared part of the passes of DemoGround.shader (see Chunk.hlsl for why it is a separate file).
#ifndef SQUIGGLYFISH_FX_DEMO_GROUND_INCLUDED
#define SQUIGGLYFISH_FX_DEMO_GROUND_INCLUDED

#include "FxCommon.hlsl"

CBUFFER_START(UnityPerMaterial)
float4 _Color, _FogColor;
float _FogStart, _FogEnd;
CBUFFER_END

struct GroundAttributes
{
    float4 positionOS : POSITION;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct GroundVaryings
{
    float4 positionCS : SV_POSITION;
    float depth : TEXCOORD0; // eye depth
    UNITY_VERTEX_OUTPUT_STEREO
};

GroundVaryings vert(GroundAttributes v)
{
    GroundVaryings o = (GroundVaryings)0;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 positionVS = TransformWorldToView(TransformObjectToWorld(v.positionOS.xyz));
    o.positionCS = TransformWViewToHClip(positionVS);
    o.depth = -positionVS.z;
    return o;
}

#endif
