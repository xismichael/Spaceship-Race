// Each object changes colour through a palette of five colours.
// The start point comes from the object position. The rate comes from the
// object size: small objects change quickly, large objects change slowly.
// The shader needs no script and no data for each object.
Shader "Race/ColorCycle"
{
    Properties
    {
        _Color0 ("Colour 1", Color) = (1.00, 0.45, 0.72, 1)
        _Color1 ("Colour 2", Color) = (0.62, 0.50, 1.00, 1)
        _Color2 ("Colour 3", Color) = (0.35, 0.95, 0.72, 1)
        _Color3 ("Colour 4", Color) = (1.00, 0.85, 0.30, 1)
        _Color4 ("Colour 5", Color) = (0.35, 0.70, 1.00, 1)
        _Glow ("Brightness", Float) = 1.3
        _Shade ("Shade on dark sides (0 to 1)", Range(0, 1)) = 0.55
        _RateSmall ("Colours per second, small objects", Float) = 1.3
        _RateLarge ("Colours per second, large objects", Float) = 0.2
        _SizeSmall ("Size of a small object", Float) = 0.5
        _SizeLarge ("Size of a large object", Float) = 4
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Color0;
            half4 _Color1;
            half4 _Color2;
            half4 _Color3;
            half4 _Color4;
            half _Glow;
            half _Shade;
            float _RateSmall;
            float _RateLarge;
            float _SizeSmall;
            float _SizeLarge;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalWS : TEXCOORD0;
                half3 color : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            half3 Palette(float index)
            {
                if (index < 0.5) return _Color0.rgb;
                if (index < 1.5) return _Color1.rgb;
                if (index < 2.5) return _Color2.rgb;
                if (index < 3.5) return _Color3.rgb;
                return _Color4.rgb;
            }

            float Hash(float3 p, float3 k)
            {
                return frac(sin(dot(p, k)) * 43758.5453);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);

                // Position and size of the object, from its matrix.
                float4x4 m = GetObjectToWorldMatrix();
                float3 objectPosition = float3(m._m03, m._m13, m._m23);
                float size = (length(float3(m._m00, m._m10, m._m20))
                            + length(float3(m._m01, m._m11, m._m21))
                            + length(float3(m._m02, m._m12, m._m22))) / 3.0;

                float sizeBlend = saturate((size - _SizeSmall) / max(_SizeLarge - _SizeSmall, 0.001));
                float rate = lerp(_RateSmall, _RateLarge, sizeBlend);
                rate *= lerp(0.7, 1.3, Hash(objectPosition, float3(39.346, 11.135, 83.155)));
                float phase = Hash(objectPosition, float3(12.9898, 78.233, 37.719)) * 5.0;

                float t = _Time.y * rate + phase;
                float index = fmod(floor(t), 5.0);
                float next = fmod(index + 1.0, 5.0);
                output.color = lerp(Palette(index), Palette(next), smoothstep(0.0, 1.0, frac(t)));
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                Light mainLight = GetMainLight();
                half lit = saturate(dot(normalize(input.normalWS), mainLight.direction)) * 0.5 + 0.5;
                half shade = lerp(1.0 - _Shade, 1.0, lit);
                return half4(input.color * shade * _Glow, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
