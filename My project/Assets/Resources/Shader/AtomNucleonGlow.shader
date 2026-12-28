Shader "Atom/NucleonGlow"
{
    Properties
    {
        _Color ("Particle Color", Color) = (1, 1, 1, 1)
        _GlowIntensity ("Rim Glow", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _GlowIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 position : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDirection : TEXCOORD1;
            };

            v2f vert(appdata input)
            {
                v2f output;
                float3 worldPosition = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.position = UnityObjectToClipPos(input.vertex);
                output.worldNormal = UnityObjectToWorldNormal(input.normal);
                output.viewDirection = UnityWorldSpaceViewDir(worldPosition);
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float3 normal = normalize(input.worldNormal);
                float3 viewDirection = normalize(input.viewDirection);
                float rim = pow(1.0 - saturate(dot(normal, viewDirection)), 2.0);
                float3 color = _Color.rgb * (1.12 + rim * _GlowIntensity);
                return fixed4(color, _Color.a);
            }
            ENDCG
        }
    }
}
