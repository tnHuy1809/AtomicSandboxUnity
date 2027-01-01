Shader "Atom/GpuBoxField"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            StructuredBuffer<float4> _Charges;
            int _ChargeCount;
            float _Spacing, _Bend, _Reference, _Opacity, _FadeStart, _FadeEnd, _Extent;
            struct Input { float4 vertex : POSITION; float4 color : COLOR; };
            struct Output { float4 pos : SV_POSITION; float4 color : COLOR; };
            Output vert(Input v)
            {
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 field = 0;
                for (int i = 0; i < _ChargeCount; i++)
                {
                    float3 r = world - _Charges[i].xyz;
                    float d2 = dot(r,r) + 0.04;
                    field += r * (_Charges[i].w / (d2 * sqrt(d2)));
                }
                float strength = length(field);
                float weight = strength / (strength + max(_Reference, 0.0001));
                world += field / max(strength, 1e-8) * (_Spacing * _Bend * weight * v.color.a);
                float fade = 1 - smoothstep(_FadeStart, _FadeEnd,
                    distance(_WorldSpaceCameraPos, world) / max(_Extent, 1e-6));
                Output o;
                o.pos = mul(UNITY_MATRIX_VP, float4(world, 1));
                o.color = float4(.52,.66,.74, _Opacity * .4 * lerp(.45,1,weight) * fade);
                return o;
            }
            float4 frag(Output i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
