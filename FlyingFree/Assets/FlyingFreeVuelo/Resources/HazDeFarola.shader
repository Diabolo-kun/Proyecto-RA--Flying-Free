Shader "Flying Free/Haz suave de farola"
{
    Properties
    {
        _Color ("Color", Color) = (1,.78,.46,0.12)
        _Ventana ("Apertura rectangular", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            half _Ventana;
            struct Entrada
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Salida
            {
                float4 pos : SV_POSITION;
                float3 mundo : TEXCOORD0;
                half3 normal : TEXCOORD1;
                float alto : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Salida vert(Entrada v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Salida o;
                UNITY_INITIALIZE_OUTPUT(Salida,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.mundo=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.alto=v.uv.y;
                return o;
            }
            fixed4 frag(Salida f) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
                half frontal=abs(dot(normalize(f.normal),normalize(UnityWorldSpaceViewDir(f.mundo))));
                half difusion=smoothstep(.04,.77,frontal);
                half largo=smoothstep(0,.15,f.alto)*(1-smoothstep(.48,1,f.alto));
                half apertura=(.27+.73*frontal)*(1-smoothstep(.03,1,f.alto))*(.53+.47*smoothstep(.014,.22,f.alto));
                return fixed4(_Color.rgb,_Color.a*lerp(difusion*largo*.67,apertura,_Ventana));
            }
            ENDCG
        }
    }
}
