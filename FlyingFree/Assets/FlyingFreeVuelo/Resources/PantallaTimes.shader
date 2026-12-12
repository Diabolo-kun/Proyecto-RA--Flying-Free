Shader "Flying Free/Pantalla Times"
{
    Properties
    {
        _Carteles ("Campañas de Broadway", 2D)="black" {}
        _Estrenos ("Estrenos en Broadway", 2D)="black" {}
        _Tinta ("Luz del soporte", Color)=(1,.2,.3,1)
        _Estilo ("Diseño", Float)=0
        _Reloj ("Hora de animación", Float)=0
        _Proyeccion ("Luz proyectada", Float)=0
    }

    SubShader
    {
        Tags { "Queue"="Transparent-5" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _Carteles,_Estrenos;
            float4 _Tinta;
            float _Estilo,_Reloj,_Proyeccion,_NocheUrbana;

            struct Entrada
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 video : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Salida
            {
                float4 pos : SV_POSITION;
                float3 mundo : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float3 video : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Salida Vert(Entrada v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Salida o;
                UNITY_INITIALIZE_OUTPUT(Salida,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.mundo=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.uv=v.uv;
                o.video=v.video.xyz;
                return o;
            }

            float3 Cartel(float indice,float2 uv)
            {
                float id=fmod(indice,6);
                float2 celda=float2(fmod(id,3),1-floor(id/3));
                float2 atlas=(celda+clamp(uv,.012,.988))*float2(1.0/3,.5);
                if(indice<6) return tex2D(_Carteles,atlas).rgb;
                return tex2D(_Estrenos,atlas).rgb;
            }

            float3 Campana(float indice,float2 uv,float aspecto,float tiempo,float cerca)
            {
                // Encuadre distinto para un rótulo horizontal y para los carteles de la torre.
                float2 recorte=clamp(float2(1.18*aspecto,1.52/aspecto),float2(.63,.67),float2(.95,.95));
                float2 p=(uv-.5)*recorte;
                float2 movimiento=float2(sin(tiempo*.66+indice),cos(tiempo*.81+indice*.53))*.021*cerca;
                p=p*(1-.085*sin(tiempo*.54)*cerca)+movimiento;

                // Cada creatividad tiene su propia animación además de los cambios de campaña.
                if(indice>.5 && indice<1.5)
                {
                    p.x+=.014*sin(p.y*11+tiempo*1.6)*cerca;
                    p.y+=.020*sin(tiempo*1.17)*cerca;
                }
                if(indice>2.5 && indice<3.5)
                {
                    float ondulacion=1-smoothstep(-.31,.27,p.y);
                    p.x+=sin(p.y*12.4-tiempo*2.15)*(.012+.048*ondulacion)*cerca;
                    p.y+=.027*sin(tiempo*1.4+p.x*4.2)*cerca;
                }
                if(indice>3.5 && indice<4.5 || indice>5.5 && indice<6.5)
                    p.x+=.040*sin(tiempo*1.22)*cerca;
                if(indice>8.5 && indice<9.5)
                    p.x+=.033*sin(tiempo*1.55+p.y*9.2)*smoothstep(.06,.43,abs(p.x))*cerca;
                if(indice>10.5)
                    p.y+=.043*cos(tiempo*1.4+p.x*2.7)*cerca;

                float3 color=Cartel(indice,p+.5);
                float reflejo=exp2(-52*abs(uv.x+.31*uv.y-frac(tiempo*.22)*1.8+.23));
                if(indice>.5 && indice<1.5 || indice>3.5 && indice<4.5 || indice>7.5 && indice<8.5)
                    color+=reflejo*float3(.26,.26,.20)*cerca;
                if(indice>6.5 && indice<7.5)
                {
                    float radio=length(p*float2(1.0,1.08)-float2(0,.068));
                    float energia=exp2(-49*abs(radio-.29-.042*sin(tiempo*1.43)));
                    float vuelta=.50+.50*cos(atan2(p.y,p.x)*3-tiempo*1.54);
                    color+=energia*vuelta*float3(.17,.43,.70)*cerca;
                }
                if(indice>1.5 && indice<2.5)
                    color*=.87+.19*sin(tiempo*1.14+uv.x*2.4);
                return color;
            }

            float3 Marquesina(float2 uv,float pulso)
            {
                float2 p=float2(uv.x*71+pulso*5,uv.y*4);
                float onda=.5+.5*cos((p.x+p.y*.41)*.38);
                float lampara=1-smoothstep(.22,.48,length(frac(p)-.5));
                return lerp(_Tinta.rgb*.10,_Tinta.rgb*(.53+.47*onda),lampara)*(.67+.33*abs(uv.y-.5)*2);
            }

            float4 Frag(Salida f) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
                float2 uv=f.uv;
                float cerca=1-smoothstep(42,105,length(_WorldSpaceCameraPos-f.mundo));
                if(_Proyeccion>.5)
                {
                    float luz=sin(saturate(uv.x)*3.14159)*pow(1-saturate(uv.y),1.8);
                    luz*=smoothstep(0,.14,uv.y)*cerca*(.025+_NocheUrbana*.25);
                    return float4(_Tinta.rgb*luz,0);
                }
                float tiempo=_Reloj;
                float modo=f.video.z;
                float3 color;
                if(modo>.5 && modo<1.5)
                {
                    color=Marquesina(uv,tiempo);
                }
                else if(modo>1.5 && modo<2.5)
                {
                    // La misma escena marina continúa en las tres caras del panel curvo.
                    float2 p=uv;
                    p.x=.52+(p.x-.5)*.84+.058*sin(tiempo*.73+p.y*8.6);
                    p.y=.50+(p.y-.50)*.87+.039*cos(tiempo*1.01+uv.x*5);
                    float3 mar=Cartel(3,p);
                    float haz=sin((uv.x+p.y*.91)*26-tiempo*1.76)*.5+.5;
                    float espuma=pow(haz,8)*(.06+.13*uv.y);
                    float borde=smoothstep(.00,.09,uv.y)*smoothstep(1.0,.90,uv.y);
                    color=mar*(.72+.38*borde)+espuma*float3(.16,.44,.74);
                }
                else
                {
                    float inicio=floor(f.video.x*12);
                    float itinerario=tiempo/(modo>2.5?6.6:9.2)+f.video.x*4.85;
                    float turno=floor(itinerario);
                    float avance=frac(itinerario);
                    float primera=fmod(inicio+turno*5,12);
                    float segunda=fmod(primera+5,12);
                    float corte=smoothstep(.81,.985,avance);
                    if(modo>2.5 && (f.video.y>2.60 && _Estilo<3.5)) color=Marquesina(uv,tiempo);
                    else
                    {
                        color=Campana(primera,uv,f.video.y,tiempo,cerca);
                        if(corte>.001)
                            color=lerp(color,Campana(segunda,uv,f.video.y,tiempo+.47,cerca),corte);
                    }
                }
                float linea=sin(uv.y*627);
                color*=1-cerca*(.031+.023*linea);
                color+=_Tinta.rgb*(.015+.025*_NocheUrbana);
                return float4(color*(1.05+.19*_NocheUrbana),1);
            }
            ENDCG
        }
    }
}
