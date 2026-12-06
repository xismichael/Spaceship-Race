// A wall of light for the limits of the flight area.
// The wall shows a grid of lines. It is bright near the ship and it fades
// with distance, so the tunnel does not hide the course.
// The script CourseBarrier gives the ship position in _RaceShipPosition.
Shader "Race/Barrier"
{
    Properties
    {
        _Color ("Colour", Color) = (0.45, 0.9, 1.0, 1)
        _Glow ("Brightness", Float) = 1.6
        _GridSize ("Size of one grid square", Float) = 4
        _LineWidth ("Line width (0 to 0.5)", Range(0.005, 0.5)) = 0.04
        _LineAlpha ("Line strength", Range(0, 1)) = 0.55
        _FillAlpha ("Strength between the lines", Range(0, 1)) = 0.05
        _FarDistance ("Distance at which the wall goes out of view", Float) = 150
        _NearDistance ("Distance at which the wall starts to glow", Float) = 11
        _NearAlpha ("Glow strength near the ship", Range(0, 1)) = 0.6
        _PulseLength ("Length of one light pulse", Float) = 60
        _PulseSpeed ("Speed of the light pulse", Float) = 45
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "Barrier"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Glow;
                float _GridSize;
                float _LineWidth;
                half _LineAlpha;
                half _FillAlpha;
                float _FarDistance;
                float _NearDistance;
                half _NearAlpha;
                float _PulseLength;
                float _PulseSpeed;
            CBUFFER_END

            float4 _RaceShipPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Grid lines. The lines stay smooth at a distance.
                float2 cell = input.uv / max(_GridSize, 0.01);
                float2 fromLine = 0.5 - abs(frac(cell) - 0.5);
                float2 width = max(_LineWidth, fwidth(cell));
                float2 lines = 1.0 - smoothstep(width * 0.5, width, fromLine);
                half gridLine = max(lines.x, lines.y);

                float distanceToShip = distance(input.positionWS, _RaceShipPosition.xyz);
                half far = saturate(1.0 - distanceToShip / max(_FarDistance, 0.01));
                half near = saturate(1.0 - distanceToShip / max(_NearDistance, 0.01));

                // A pulse of light that moves along the tunnel.
                half pulse = 0.5 + 0.5 * sin((input.uv.y - _Time.y * _PulseSpeed) / max(_PulseLength, 0.01) * 6.2832);

                half alpha = (_FillAlpha + gridLine * _LineAlpha) * far * far * lerp(0.55, 1.0, pulse);
                alpha += near * near * _NearAlpha * lerp(0.5, 1.0, gridLine);

                half3 color = _Color.rgb * _Glow * lerp(1.0, 1.5, near);
                return half4(color, saturate(alpha));
            }
            ENDHLSL
        }
    }
}
