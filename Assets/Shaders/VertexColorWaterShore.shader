Shader "Aftersun/Vertex Color Water Shore"
{
    Properties
    {
        _OverrideColor ("Override Color", Color) = (0,0,0,0)
        _Waves ("_Waves", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"
            #include "cginc/VertexWiggle.cginc"
            #include "cginc/Utils.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 col : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 col : COLOR;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float4 _OverrideColor;
            float4 _Waves;

            // 4x4 Bayer matrix normalized to 0-1
            static const float4x4 bayerMatrix = float4x4(
                 0.0/16.0,  8.0/16.0,  2.0/16.0, 10.0/16.0,
                12.0/16.0,  4.0/16.0, 14.0/16.0,  6.0/16.0,
                 3.0/16.0, 11.0/16.0,  1.0/16.0,  9.0/16.0,
                15.0/16.0,  7.0/16.0, 13.0/16.0,  5.0/16.0
            );

            float windVertexDisplacement (appdata v, float steps) 
            {
                float phase = (v.vertex.y + 0.1) * 0.5 + v.vertex.x * 2; 

                float steppedTime = floor(_Time.y / (1.0 / steps)) / steps;

                float sway1 = sin(steppedTime * _Waves.z + phase);               
                float sway2 = sin(steppedTime * _Waves.z * 2.3 + phase * 1.7) * 0.5; 
                float sway3 = sin(steppedTime * _Waves.z * 0.4 + phase * 0.6) * 0.3;

                float sway = sway1 + sway2 + sway3;
                float wind = _Waves.x * sway * _Waves.w * v.col.a;

                return wind;
            }

            v2f vert (appdata v)
            {
                v2f o;

                o.uv = v.uv;
                v.vertex.x += windVertexDisplacement(v, 8);
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                //o.vertex = VertexWiggle(v.vertex);
                o.col = v.col;

                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Screen-space dither
                float2 screenPos = i.vertex.xy;
                uint2 pixel = uint2(screenPos) % 4;
                float threshold = bayerMatrix[pixel.x][pixel.y];

                clip(smoothstep(0.1, 0.7, i.uv.y) - threshold);

                // sample the texture
                fixed4 col = (1,1,1,1);
                float3 vertCol = GAMMA_CORRECTION(i.col);
                col.xyz = lerp(vertCol, _OverrideColor, _OverrideColor.a);
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
