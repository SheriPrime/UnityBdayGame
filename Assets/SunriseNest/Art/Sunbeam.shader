Shader "Wiss/Sunbeam"
{
    Properties { _Ray ("Ray", Float) = 0
        [PerRendererData] _MainTex ("Light",2D)="white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off Blend SrcAlpha One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct V {float4 pos:POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR;};
            struct F {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR;};
            sampler2D _MainTex;
            float _Ray;
            F vert(V v) { F f; f.pos=UnityObjectToClipPos(v.pos); f.uv=v.uv; f.tint=v.tint; return f; }
            half4 frag(F f):SV_Target
            {
                half4 c=tex2D(_MainTex,f.uv);
                if (_Ray>0.5)
                {
                    float distance=abs(f.uv.y-.5);
                    float core=1-smoothstep(.04,.08,distance);
                    c.rgb=lerp(half3(1,.46,.07),half3(1,.86,.36),core);
                    c.a=max(c.a*.36,core+.44*exp(-distance*8));
                }
                return c*f.tint;
            }
            ENDHLSL
        }
    }
}
