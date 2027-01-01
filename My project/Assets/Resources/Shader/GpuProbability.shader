Shader "Atom/GpuProbability"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Sample { float4 position; float4 color; };
            StructuredBuffer<Sample> _Samples;
            float4x4 _LocalToWorld;
            float _Clock, _Rate, _Size, _Brightness, _Slice, _Phase;
            int _Count;
            uint hash(uint x)
            {
                x ^= x >> 16; x *= 0x7feb352du;
                x ^= x >> 15; x *= 0x846ca68bu;
                return x ^ (x >> 16);
            }
            struct Vary { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 col : COLOR; };
            Vary vert(uint id : SV_VertexID)
            {
                uint pointIndex = id / 6;
                float offset = (hash(pointIndex) & 65535u) / 65536.0;
                float speed = lerp(0.75, 1.25, (hash(pointIndex + 193u) & 65535u) / 65536.0);
                float clock = _Clock * _Rate * speed + offset;
                uint cycle = (uint)floor(clock);
                uint index = hash(pointIndex ^ hash(cycle + 1u)) % (uint)max(_Count, 1);
                Sample s = _Samples[index];
                float2 corners[6] = { float2(-1,-1), float2(-1,1), float2(1,1),
                                      float2(-1,-1), float2(1,1), float2(1,-1) };
                float2 uv = corners[id % 6];
                float4 world = mul(_LocalToWorld, float4(s.position.xyz, 1));
                float4 clip = mul(UNITY_MATRIX_VP, world);
                float2 pixel = 2.0 / _ScreenParams.xy;
                clip.xy += uv * _Size * pixel * clip.w;
                Vary o;
                o.pos = clip;
                o.uv = uv;
                // Mỗi chấm sáng lên, mờ dần rồi đổi vị trí trong chu kỳ tiếp theo.
                float life = frac(clock);
                float pulse = sin(3.14159265 * saturate(life / 0.7));
                o.col = s.color;
                if (_Phase > 0.5) o.col.rgb = s.position.w > 0.5 ? float3(1,.3,.3) : float3(.3,.5,1);
                o.col.a *= max(0.0, pulse) * _Brightness;
                if (_Slice > 0.5 && abs(world.z) > 0.05 * length(_LocalToWorld[0].xyz)) o.col.a = 0;
                return o;
            }
            float4 frag(Vary i) : SV_Target
            {
                float d = dot(i.uv, i.uv);
                return float4(i.col.rgb, i.col.a * saturate(exp(-4*d)-0.018));
            }
            ENDHLSL
        }
    }
}
