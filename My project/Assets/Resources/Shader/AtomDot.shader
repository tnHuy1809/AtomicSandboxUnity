Shader "Atom/Dot"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One   // cộng dồn ánh sáng
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.texcoord.xy * 2 - 1;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float d = dot(i.uv, i.uv);
                fixed4 c = i.color;
                c.a *= saturate(exp(-4 * d) - 0.018); // tròn, viền mềm
                return c;
            }
            ENDCG
        }
    }
}