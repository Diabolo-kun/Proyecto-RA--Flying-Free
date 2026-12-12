Shader "Flying Free/Cielo de atardecer"
{
    Properties
    {
        _Ciudad ("Siluetas", 2D) = "black" {}
        _Nubes ("Nubes", 2D) = "black" {}
        _Costa ("Horizonte abierto al este", Range(0,1)) = 0
        _Noche ("Noche", Range(0,1)) = 0
        _Rosa ("Rubor", Range(0,1)) = 0
        _Crepusculo ("Crepúsculo", Range(0,1)) = 0
        _Ambiente ("Tiempo", Float) = 0
        _Sol ("Dirección del sol", Vector) = (-.36,.38,.84,0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _Ciudad, _Nubes;
            float4 _Sol;
            half _Costa, _Noche, _Crepusculo, _Rosa;
            float _Ambiente;
            struct Entrada
            {
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Salida
            {
                float4 clip : SV_POSITION;
                half3 direccion : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Salida Vert(Entrada v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Salida o;
                UNITY_INITIALIZE_OUTPUT(Salida,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.clip=UnityObjectToClipPos(v.vertex);
                o.direccion=mul((float3x3)unity_ObjectToWorld,v.vertex.xyz);
                return o;
            }
            half4 Frag(Salida f) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
                half3 d=normalize(f.direccion);
                half luz=saturate(dot(d,normalize(_Sol.xyz)));
                half horizonte=smoothstep(-.075,.64,d.y);
                half3 claro=lerp(half3(.68,.82,.91),half3(.28,.58,.81),horizonte);
                half3 calido=lerp(half3(.98,.65,.42),half3(.33,.51,.73),horizonte);
                half3 rosa=lerp(half3(1,.50,.53),half3(.39,.42,.71),horizonte);
                calido=lerp(calido,rosa,_Rosa*.92);
                half3 noche=lerp(half3(.17,.24,.39),half3(.036,.073,.165),horizonte);
                half3 color=lerp(lerp(claro,calido,_Crepusculo),noche,_Noche);
                color=lerp(lerp(half3(.57,.60,.63),half3(.09,.15,.26),_Noche),color,smoothstep(-.40,.035,d.y));
                color+=lerp(half3(.22,.12,.038),half3(.12,.17,.27),_Noche)*pow(luz,14)*smoothstep(-.06,.22,d.y);
                color=lerp(color,lerp(half3(1,.93,.75),half3(.81,.88,1),_Noche),smoothstep(.9986,.99975,luz));
                float u=atan2(d.x,d.z)*.15915494+.5;
                float2 rejilla=float2(u*520,d.y*238);
                float ruido=frac(sin(dot(floor(rejilla),float2(12.9898,78.233)))*43758.5453);
                float estrella=(1-smoothstep(.03,.24,length(frac(rejilla)-.5)))*step(.987,ruido);
                color+=half3(.36,.43,.57)*estrella*_Noche*smoothstep(.08,.38,d.y);
                float y=(d.y+.081)/.52;
                half4 nube=tex2D(_Nubes,float2(u+_Ambiente*.00018,saturate(y)));
                color=lerp(color,nube.rgb*lerp(half3(1,1,1),half3(.35,.44,.62),_Noche),nube.a*step(y,1)*step(0,y));
                half4 edificios=tex2D(_Ciudad,float2(u,saturate(y)));
                half mar=_Costa*smoothstep(.15,.55,d.x);
                half3 fachada=edificios.rgb*lerp(half3(1,1,1),half3(.26,.35,.58),_Noche);
                color=lerp(color,fachada,edificios.a*step(y,1)*step(0,y)*(1-mar));
                return half4(color,1);
            }
            ENDCG
        }
    }
}
