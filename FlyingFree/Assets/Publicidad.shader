Shader "Hidden/FlyingFree/Publicidad"
{
    Properties
    {
        _MainTex ("Logo", 2D) = "white" {}
        _LogoHeight ("Altura del logo", Float) = .52
        _Seconds ("Tiempo", Float) = 0
        _FullScreen ("Imagen completa", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _LogoHeight, _Seconds, _FullScreen;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            Varyings vert(appdata_base v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                UNITY_INITIALIZE_OUTPUT(Varyings, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }
            fixed4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float diagonal = uv.y + .3 * uv.x - .045 * _Seconds;
                float ribbon = pow(saturate(.5 + .5 * cos(diagonal * 15)), 9);
                float3 color = lerp(float3(.018,.052,.10), float3(.028,.16,.22), uv.y);
                color += float3(.015,.12,.15) * ribbon;
                float side = 1 - smoothstep(.008, .016, min(uv.x, 1-uv.x));
                float ends = 1 - smoothstep(.004, .009, min(uv.y, 1-uv.y));
                color = lerp(color, float3(.18,.73,.83), side);
                color = lerp(color, float3(1,.60,.12), ends);
                float2 logoUV = (uv - .5) / float2(.92, _LogoHeight) + .5;
                float inside = step(0,logoUV.x) * step(logoUV.x,1) * step(0,logoUV.y) * step(logoUV.y,1);
                fixed4 logo = tex2D(_MainTex, saturate(logoUV));
                color = lerp(color, logo.rgb, logo.a * inside);
                // La trama LED queda tenue para evitar parpadeos al acercarse.
                float lines = .99 + .01 * cos(uv.y * 1696.46);
                return fixed4(lerp(color, tex2D(_MainTex, uv).rgb, _FullScreen) * lines, 1);
            }
            ENDCG
        }
    }
}
