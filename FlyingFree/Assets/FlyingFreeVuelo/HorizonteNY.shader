Shader "Flying Free/Horizonte de Nueva York"
{
    Properties
    {
        _Horizonte ("Color del cielo", Color) = (.57,.77,.88,1)
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            fixed4 _Horizonte, _BrumaUrbana;
            half _NocheUrbana;

            struct Entrada
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Salida
            {
                float4 pos : SV_POSITION;
                float3 mundo : TEXCOORD0;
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
                o.mundo = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.color = v.color;
                return o;
            }

            fixed4 Frag(Salida input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float distancia = length(_WorldSpaceCameraPos - input.mundo);
                float bruma = smoothstep(97.0, 488.0, distancia);
                fixed3 base=lerp(input.color.rgb,input.color.rgb*fixed3(.30,.39,.61),_NocheUrbana);
                fixed3 horizonte=lerp(_Horizonte.rgb,_BrumaUrbana.rgb,max(.12,_NocheUrbana));
                return fixed4(lerp(base,horizonte,bruma),1);
            }
            ENDCG
        }
    }
}
