Shader "Flying Free/Interfaz de vuelo"
{
    Properties
    {
        _MainTex ("Imagen", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _SoloAlfa ("Atlas de texto", Float) = 0
        _Opacidad ("Opacidad de transición", Range(0,1)) = 1
        _BordeSuave ("Borde suave", Float) = 0
        _Pastilla ("Ancho, alto, radio", Vector) = (1,1,0,0)
        [Enum(UnityEngine.Rendering.CompareFunction)] _PruebaProfundidad ("Prueba de profundidad", Float) = 4
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest [_PruebaProfundidad]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 _Color;
            float _SoloAlfa, _BordeSuave, _Opacidad;
            float4 _Pastilla;

            struct Entrada
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Salida
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Salida Vert(Entrada v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Salida o;
                UNITY_INITIALIZE_OUTPUT(Salida, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 Frag(Salida input) : SV_Target
            {
                fixed4 muestra = tex2D(_MainTex, input.uv);
                muestra.rgb = lerp(muestra.rgb, fixed3(1,1,1), _SoloAlfa);
                float2 borde = input.uv * 2 - 1;
                float degradado = smoothstep(0, .57, 1 - dot(borde,borde));
                muestra.a *= lerp(1, degradado, _BordeSuave);
                if (_Pastilla.z > 0)
                {
                    float2 q = abs(borde)*_Pastilla.xy*.5 - (_Pastilla.xy*.5-_Pastilla.z);
                    float distancia=length(max(q,0))+min(max(q.x,q.y),0)-_Pastilla.z;
                    muestra.a *= 1-smoothstep(-fwidth(distancia),0,distancia);
                }
                muestra.a *= _Opacidad;
                return muestra * _Color * input.color;
            }
            ENDCG
        }
    }
}
