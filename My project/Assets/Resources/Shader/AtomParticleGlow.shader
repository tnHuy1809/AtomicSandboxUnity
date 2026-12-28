Shader "Atom/ParticleGlow"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct v2f
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_full input)
            {
                v2f output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.texcoord.xy * 2.0 - 1.0;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float distanceSquared = dot(input.uv, input.uv);
                if (distanceSquared > 1.0) discard;

                // A compact bright center with a soft additive halo.
                float core = exp(-distanceSquared * 14.0);
                float halo = exp(-distanceSquared * 3.5) * 0.28;
                float glow = core + halo;
                return fixed4(input.color.rgb * glow, input.color.a * glow);
            }
            ENDCG
        }
    }
}
