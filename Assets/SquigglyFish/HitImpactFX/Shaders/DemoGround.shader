// Floor of the demo scenes (the effects don't use it): one flat colour that fades into the
// background colour with distance, the same in every render pipeline. Unlit.
Shader "SquigglyFish/FX/DemoGround"
{
    Properties
    {
        _Color ("Color", Color) = (0.228, 0.228, 0.259, 1)
        _FogColor ("Fog Color (the camera background)", Color) = (0.09, 0.1, 0.13, 1)
        _FogStart ("Fog Start (metres)", Float) = 3
        _FogEnd ("Fog End (metres)", Float) = 35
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
            #include "DemoGround.hlsl"

            float4 frag(GroundVaryings i) : SV_Target
            {
                float fog = saturate((i.depth - _FogStart) / max(_FogEnd - _FogStart, 0.001));
                return float4(lerp(_Color.rgb, _FogColor.rgb, fog), 1.0);
            }
            ENDHLSL
        }

        Pass // so the ground is in the camera depth texture (URP depth prepass; the Built-in copy is a ShadowCaster)
        {
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "DemoGround.hlsl"

            float4 frag(GroundVaryings i) : SV_Target { return i.positionCS.z; }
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
            #include "DemoGround.hlsl"

            float4 frag(GroundVaryings i) : SV_Target
            {
                float fog = saturate((i.depth - _FogStart) / max(_FogEnd - _FogStart, 0.001));
                return float4(lerp(_Color.rgb, _FogColor.rgb, fog), 1.0);
            }
            ENDHLSL
        }

        Pass // so the ground is in the camera depth texture (URP depth prepass; the Built-in copy is a ShadowCaster)
        {
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask R

            HLSLPROGRAM
            #define FX_BUILTIN
            #pragma vertex vert
            #pragma fragment frag
            #include "DemoGround.hlsl"

            float4 frag(GroundVaryings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
    }
    // End of the Built-in copy.
}
