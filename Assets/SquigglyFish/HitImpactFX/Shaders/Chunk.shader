// Flat-shaded three-tone debris chunk for a low-poly mesh (Mesh render mode). Unlit, so it looks
// the same under any lighting; shrinks away at the end of its life. Opaque: it sorts correctly against dust.
Shader "SquigglyFish/FX/Chunk"
{
    Properties
    {
        _Light ("Light", Color) = (0.62, 0.55, 0.47, 1)
        _Mid ("Mid", Color) = (0.36, 0.31, 0.27, 1)
        _Dark ("Dark", Color) = (0.17, 0.14, 0.13, 1)
    }
    SubShader
    {
        PackageRequirements { "com.unity.render-pipelines.universal" }
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "RenderType" = "Opaque" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Chunk.hlsl"

            float4 frag(ChunkVaryings i) : SV_Target
            {
                float3 n = normalize(cross(ddx(i.positionWS), ddy(i.positionWS))); // facet normal
                n = dot(n, GetViewForwardDir()) > 0.0 ? -n : n; // make it face the camera
                float d = dot(n, normalize(float3(0.35, 1.0, -0.3)));
                return float4(d > 0.4 ? _Light.rgb : (d > -0.15 ? _Mid.rgb : _Dark.rgb), 1.0);
            }
            ENDHLSL
        }

        Pass // so the chunks are in the camera depth texture (URP depth prepass; the Built-in copy is a ShadowCaster)
        {
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Chunk.hlsl"

            float4 frag(ChunkVaryings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
    }
    // Built-in Render Pipeline copy of the SubShader above, written by tools/shader_pipelines.py. Edit the one above, then re-run the tool.
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }

        Pass
        {
            HLSLPROGRAM
            #define FX_BUILTIN
            #pragma vertex vert
            #pragma fragment frag
            #include "Chunk.hlsl"

            float4 frag(ChunkVaryings i) : SV_Target
            {
                float3 n = normalize(cross(ddx(i.positionWS), ddy(i.positionWS))); // facet normal
                n = dot(n, GetViewForwardDir()) > 0.0 ? -n : n; // make it face the camera
                float d = dot(n, normalize(float3(0.35, 1.0, -0.3)));
                return float4(d > 0.4 ? _Light.rgb : (d > -0.15 ? _Mid.rgb : _Dark.rgb), 1.0);
            }
            ENDHLSL
        }

        Pass // so the chunks are in the camera depth texture (URP depth prepass; the Built-in copy is a ShadowCaster)
        {
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask R

            HLSLPROGRAM
            #define FX_BUILTIN
            #pragma vertex vert
            #pragma fragment frag
            #include "Chunk.hlsl"

            float4 frag(ChunkVaryings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
    }
    // End of the Built-in copy.
}
