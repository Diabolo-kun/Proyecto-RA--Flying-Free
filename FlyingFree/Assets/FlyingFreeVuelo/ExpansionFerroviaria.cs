using UnityEngine;
using C = AcabadoCalle;

internal sealed partial class ExpansionNY
{
    const float CentroVia=2.86f;

    void PatioFerroviario(GeometriaCalle g)
    {
        FrenteCostero(g,new[] {(0f,22f),(17f,24.5f),(42f,24.5f),(76f,27.2f),
            (90f,35f),(103f,50.4f),(116f,59f)},.019f);
        g.Caja(C.Pavimento,-12f,-.21f,LargoPatio*.5f,24f,.458f,LargoPatio);
        g.Caja(C.Piedra,0,-.113f,5.2f,17.37f,.28f,10.4f);
        g.Caja(C.Asfalto,0,-.044f,109.0f,5.5f,.152f,14.4f);
        g.Caja(C.Bordillo,2.85f,.078f,109.12f,.18f,.15f,13.50f);
        g.Caja(C.Bordillo,-2.85f,.078f,109.12f,.18f,.15f,13.50f);
        for(int i=0;i<11;i++)
            g.Caja(C.Freno,(i-5)*.49f,.048f,5.24f,.21f,.010f,1.24f);
        for(float lado=-1;lado<=1;lado+=2)
        {
            g.Barra(C.AceroVerde,new Vector3(lado*4.85f,1.21f,5.64f),new Vector3(lado*2.83f,1.21f,5.64f),.065f,.069f);
            g.Caja(C.Carbon,lado*4.85f,.77f,5.64f,.19f,1.44f,.24f);
            g.Caja(C.Rojo,lado*4.19f,1.242f,5.64f,.17f,.075f,.074f);
        }
        g.Caja(C.Tierra,0,-.101f,57.5f,12.9f,.26f,97f);
        g.Caja(C.Junta,0,.022f,57.5f,1.53f,.067f,97f);
        foreach(int lado in new[] {-1,1})
        {
            float x=lado*CentroVia;
            Via(g,x,11.62f,105.15f);
            Via(g,lado*6.86f,23.2f,98.91f);
            TopeDeVia(lado*6.86f,23.4f);
            Sandstone(g,lado*8.65f,53.79f,1.83f,86.6f,.21f);
            Baranda(g,C.Amarillo,lado*5.30f,.11f,14.4f,100.0f,true);
            for(int i=0;i<5;i++)
            {
                float zz=20+i*18.7f;
                g.Caja(C.Carbon,lado*6.10f,1.78f,zz,.07f,3.55f,.08f);
                g.Barra(C.Carbon,new Vector3(lado*6.10f,3.53f,zz),new Vector3(lado*5.26f,3.65f,zz),.11f,.092f);
                g.Caja(C.Luz,lado*5.25f,3.58f,zz,.31f,.10f,.29f);
                luces.FarolaDeCalle(raiz,new Vector3(lado*5.25f,3.522f,zz),new Vector3(lado*4.86f,.092f,zz));
                g.Caja(C.AceroClaro,lado*7.7f,.74f,zz-1.6f,.68f,.95f,.61f);
            }
        }
        for(int i=0;i<4;i++)
            Nave(g,-14.5f,18+i*24f,10.15f,22.2f,8.35f+(i%2)*.7f,false);
        TallerDeTrenes(g,9.43f,36f,30f);
        TallerDeTrenes(g,9.43f,73f,29.8f);
        g.Caja(C.Piedra,10.12f,.25f,91.14f,1.85f,.49f,7.54f);
        Franja(g,0,.075f,100.7f,9.60f,.89f,18);

        PasoDeServicio(g,43.9f,5.67f);
        PasoDeServicio(g,77.8f,3.92f);
        g.Caja(C.Piedra,0,.19f,54.95f,1.08f,.38f,1.35f,true);
        g.Caja(C.AceroVerde,0,1.47f,54.95f,.84f,2.50f,.89f,true);
        g.Caja(C.Carbon,0,2.76f,54.95f,.98f,.15f,.96f);
        g.Caja(C.Luz,0,2.94f,54.95f,.15f,.22f,.13f);
        g.Caja(C.Amarillo,0,2.54f,54.47f,.79f,.14f,.078f);
        foreach(float z in new[] {45.5f,67.1f,81.1f})
        {
            float x=z>80?0:z<50?-4.80f:4.83f;
            g.Caja(C.AceroClaro,x,.89f,z,.97f,1.66f,.55f,true);
            Franja(g,x,1.72f,z,.97f,.55f,8);
            g.Caja(C.Carbon,x,.90f,z-.295f,.79f,.89f,.084f);
            g.Caja(C.Luz,x+.18f,1.13f,z-.35f,.078f,.092f,.057f);
        }
        // Fijado a la cara del almacén, fuera del volumen de ladrillo.
        g.Caja(C.VerdeTaller,-9.376f,3.74f,9.95f,.119f,.48f,3.80f);
        rotulo("EAST RIVER RAIL YARD",new Vector3(-9.306f,3.74f,9.95f),-90,.226f);
        foreach(float z in new[] {8.15f,11.75f})
            g.Caja(C.AceroClaro,-9.308f,3.74f,z,.026f,.052f,.052f);
        foreach(float lado in new[] {-1f,1f})
        {
            CurvaDeSalida(lado*CentroVia,105.15f,lado,1f,9.20f,44.4f);
            CurvaDeSalida(lado*6.86f,98.91f,lado,1f,10.15f,44.4f);
            CurvaDeSalida(lado*CentroVia,11.62f,lado,-1f,7.85f,lado>0?21.9f:31.3f);
            PortalFerroviario(lado*42.5f,111.69f,8.13f,7.65f);
            PortalFerroviario(lado*(lado>0?20.25f:29.2f),3.77f,3.8f,5.2f);
        }
        TallerDeCruce(g);

        void TopeDeVia(float x,float z)
        {
            foreach(float carril in new[] {-.746f,.746f})
            {
                g.Barra(C.Carbon,new Vector3(x+carril,.16f,z+.74f),
                    new Vector3(x+carril,.71f,z),.14f,.15f);
                g.Caja(C.Carbon,x+carril,.32f,z,.18f,.54f,.18f);
            }
            g.Caja(C.Carbon,x,.69f,z,1.71f,.24f,.27f);
            for(int i=0;i<5;i++)
                g.Caja(C.Amarillo,x+(i-2)*.32f,.69f,z-.142f,.17f,.20f,.017f);
        }

        void CurvaDeSalida(float x,float z,float lado,float sentidoZ,float radio,float hasta)
        {
            Vector3 Pos(float a) => new Vector3(x+lado*radio*(1-Mathf.Cos(a)),.067f,z+sentidoZ*radio*Mathf.Sin(a));
            Vector3 Rumbo(float a) => new Vector3(lado*Mathf.Sin(a),0,sentidoZ*Mathf.Cos(a));
            const int pasos=16;
            for(int i=0;i<pasos;i++)
            {
                float a=i*Mathf.PI/(pasos*2f), b=(i+1)*Mathf.PI/(pasos*2f);
                Vector3 p=Pos(a),q=Pos(b);
                g.Barra(C.Junta,p-Vector3.up*.030f,q-Vector3.up*.030f,2.47f,.091f);
                g.Barra(C.Madera,p,p+Rumbo(a)*.19f,2.38f,.085f);
                foreach(float carril in new[] {-.746f,.746f})
                    g.Barra(C.AceroClaro,p+Vector3.Cross(Vector3.up,Rumbo(a))*carril+Vector3.up*.106f,
                        q+Vector3.Cross(Vector3.up,Rumbo(b))*carril+Vector3.up*.106f,.087f,.039f);
            }
            Vector3 fin=Pos(Mathf.PI*.5f), salida=new Vector3(lado*hasta,fin.y,fin.z);
            g.Barra(C.Junta,fin-Vector3.up*.029f,salida-Vector3.up*.029f,2.47f,.091f);
            for(float d=.23f;d<Vector3.Distance(fin,salida);d+=.62f)
            {
                Vector3 p=fin+Vector3.right*(d*lado);
                g.Barra(C.Madera,p,p+Vector3.right*(lado*.18f),2.40f,.086f);
            }
            foreach(float dz in new[] {-.746f,.746f})
                g.Barra(C.AceroClaro,fin+new Vector3(0,.106f,dz),salida+new Vector3(0,.106f,dz),.087f,.039f);
        }

        void PortalFerroviario(float x,float z,float ancho,float fondo)
        {
            float lado=Mathf.Sign(x), fachada=x-lado*fondo*.5f;
            float anchoUtil=ancho-.76f;
            g.Caja(C.LadrilloMuelle,x,3.59f,z,fondo,.41f,ancho);
            g.Caja(C.Carbon,x,3.86f,z,fondo+.31f,.14f,ancho+.24f);
            g.Caja(C.LadrilloMuelle,fachada,3.15f,z,.30f,.64f,ancho);
            g.Caja(C.Piedra,fachada-lado*.24f,2.92f,z,.22f,.163f,ancho+.067f);
            g.Caja(C.Carbon,x+lado*(fondo*.45f),1.53f,z,.22f,3.06f,anchoUtil);
            if(ancho>6f)
            {
                g.Caja(C.LadrilloMuelle,x,1.56f,z,fondo,3.08f,.48f);
                g.Caja(C.Piedra,fachada,1.46f,z,.41f,2.96f,.56f);
            }
            foreach(float plafon in ancho>6f ? new[] {-2.6f,2.6f} : new[] {0f})
            {
                g.Caja(C.Carbon,fachada+lado*.78f,2.97f,z+plafon,.40f,.13f,.64f);
                g.Caja(C.Luz,fachada+lado*.78f,2.892f,z+plafon,.25f,.039f,.49f);
            }
            for(int s=-1;s<=1;s+=2)
            {
                float zz=z+s*(anchoUtil*.5f+.18f);
                g.Caja(C.LadrilloMuelle,x,1.62f,zz,fondo,3.23f,.38f);
                g.Caja(C.Piedra,fachada-lado*.13f,1.44f,zz,.28f,2.89f,.44f);
                g.Caja(C.Luz,fachada+lado*.31f,2.71f,zz-s*.18f,.19f,.069f,.29f);
            }
        }

        Vector3 TrenDerecho(float t)=>new Vector3(CentroVia,.05f,Mathf.Lerp(24f,87f,IdaYVuelta(t+5,35f)));
        Vector3 TrenIzquierdo(float t)=>new Vector3(-CentroVia,.05f,Mathf.Lerp(19.5f,88.6f,IdaYVuelta(t+7,40f)));
        Pieza("Tren plateado · vía este",m=>Formacion(m,3,C.AceroTren),TrenDerecho,
            CajaMovil(0,1.54f,0,2.40f,2.69f,16.22f),CajaMovil(0,2.98f,0,1.71f,.22f,15.92f));
        Pieza("Tren de maniobras · vía oeste",m=>Formacion(m,2,C.VerdeTaller),TrenIzquierdo,
            CajaMovil(0,1.54f,0,2.40f,2.69f,10.88f),CajaMovil(0,2.98f,0,1.70f,.20f,10.53f));
        SenalDeVia(g,CentroVia-1.66f,16f,TrenDerecho);
        SenalDeVia(g,-CentroVia+1.66f,16f,TrenIzquierdo);
        SenalDeVia(g,CentroVia-1.66f,53.0f,TrenDerecho);
        SenalDeVia(g,-CentroVia+1.66f,53.0f,TrenIzquierdo);
        Pieza("Carretilla de mantenimiento · cruce de servicio",m=>
        {
            m.Caja(C.Carbon,-.23f,.39f,0,1.94f,.33f,1.37f);
            m.Caja(C.Amarillo,-.50f,.673f,0,1.12f,.52f,1.24f);
            m.Caja(C.VerdeTaller,-.86f,.82f,0,.60f,.38f,1.18f);
            m.Caja(C.Carbon,-.49f,1.05f,.06f,.42f,.09f,.47f);
            m.Caja(C.Carbon,-.68f,1.20f,.06f,.08f,.36f,.42f);
            m.Caja(C.Carbon,-.16f,1.23f,0,.29f,.16f,.48f);
            m.Caja(C.AceroVerde,-.41f,1.77f,0,1.13f,.092f,1.27f);
            m.Caja(C.Amarillo,-.41f,1.835f,0,1.18f,.058f,1.30f);
            m.Caja(C.Luz,-.35f,1.952f,.37f,.17f,.18f,.164f);
            foreach(float lado in new[] {-1f,1f})
            {
                float z=lado*.50f;
                m.Barra(C.AceroVerde,new Vector3(-.86f,.88f,z),new Vector3(-.87f,1.76f,z),.075f,.076f);
                m.Barra(C.AceroVerde,new Vector3(.093f,.68f,z),new Vector3(.076f,1.76f,z),.070f,.068f);
                m.Caja(C.Carbon,.48f,1.098f,z*.66f,.098f,1.77f,.098f);
                m.Caja(C.AceroClaro,.58f,.487f,z*.66f,.097f,.55f,.08f);
                m.Caja(C.AceroClaro,1.04f,.310f,z*.65f,1.01f,.097f,.135f);
                m.Caja(C.Luz,-.004f,.726f,z,.084f,.097f,.128f);
                foreach(float eje in new[] {-.84f,.22f})
                {
                    m.Prisma(C.Carbon,new Vector3(eje,.268f,lado*.659f),.267f,.16f,12,-1,Quaternion.Euler(90,0,0));
                    m.Prisma(C.AceroClaro,new Vector3(eje,.268f,lado*.75f),.125f,.033f,10,-1,Quaternion.Euler(90,0,0));
                }
            }
            m.Caja(C.Carbon,.508f,1.33f,0,.13f,.073f,.82f);
            m.Caja(C.Carbon,.524f,.724f,0,.13f,.068f,.80f);
            for(int i=0;i<5;i++)
                m.Caja(C.Carbon,-.906f,.80f,(i-2)*.128f,.029f,.186f,.075f);
        },t=>new Vector3(Mathf.Lerp(-6.47f,6.52f,Suave(avanceLocal,84.1f,117.3f)),.03f,100.7f),
            CajaMovil(-.25f,.53f,0,2.1f,.89f,1.53f),CajaMovil(-.18f,1.34f,0,1.40f,.97f,1.24f));
    }

    void TallerDeCruce(GeometriaCalle g)
    {
        g.Caja(C.Pavimento,9.98f,-.074f,104.25f,11.29f,.22f,12.66f);
        // Las bandas de hormigón sostienen los carriles en los cruces de mantenimiento.
        foreach(float z in new[] {3.77f,111.69f})
        {
            g.Caja(C.Piedra,0,.015f,z,5.54f,.086f,2.4f);
            g.Caja(C.Junta,0,.062f,z-1.11f,5.49f,.012f,.056f);
            g.Caja(C.Junta,0,.062f,z+1.11f,5.49f,.012f,.056f);
        }
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.VerdeTaller,lado*4.85f,.69f,102.1f,.19f,1.37f,.21f);
            g.Caja(C.Piedra,lado*4.85f,.095f,102.1f,.42f,.19f,.37f);
            g.Caja(C.Carbon,lado*4.85f,1.36f,102.06f,.34f,.15f,.34f);
            g.Caja(C.Luz,lado*4.85f,1.388f,101.883f,.125f,.054f,.069f);
        }
        for(int i=0;i<4;i++)
        {
            float x=17.25f+3.92f*i;
            g.Caja(C.Piedra,x,.222f,96.10f,2.79f,.42f,1.46f);
            g.Caja(C.Carbon,x,.477f,96.10f,2.50f,.105f,1.26f);
            for(int j=0;j<4;j++) g.Caja(C.Madera,x,.55f,95.66f+j*.244f,2.46f,.09f,.174f);
            g.Caja(C.AceroVerde,x+.36f,1.16f,96.08f,.75f,1.16f,.74f);
            g.Caja(C.AceroClaro,x+.36f,1.75f,96.08f,.82f,.09f,.81f);
        }
    }

    void SenalDeVia(GeometriaCalle g,float x,float z,System.Func<float,Vector3> tren)
    {
        g.Caja(C.Carbon,x,2.06f,z,.095f,4.12f,.10f,true);
        g.Caja(C.Carbon,x,4.13f,z,.41f,.59f,.24f);
        g.Caja(C.AceroClaro,x,4.15f,z-.145f,.25f,.351f,.09f);
        var rojo=Pieza("Señal ferroviaria · ocupada",m=>
        {
            m.Caja(C.Rojo,0,0,0,.167f,.154f,.054f);
            m.Caja(C.Carbon,0,.11f,-.08f,.235f,.058f,.23f);
        },_=>new Vector3(x,4.25f,z-.217f)).GetComponent<MeshRenderer>();
        var verde=Pieza("Señal ferroviaria · libre",m=>
            m.Caja(C.Ruta,0,0,0,.167f,.154f,.054f),
            _=>new Vector3(x,4.03f,z-.217f)).GetComponent<MeshRenderer>();
        Articular(t=>
        {
            bool ocupada=Mathf.Abs(tren(t).z-z)<31f;
            rojo.enabled=ocupada;
            verde.enabled=!ocupada;
        });
    }

    static void Via(GeometriaCalle g,float x,float desde,float hasta)
    {
        float centro=(desde+hasta)*.5f,largo=hasta-desde;
        g.Caja(C.Junta,x,.013f,centro,2.47f,.073f,largo);
        for(float z=desde+.21f;z<hasta;z+=.62f)
            g.Caja(C.Madera,x,.055f,z,2.41f,.11f,.218f);
        foreach(int lado in new[] {-1,1})
        {
            float xx=x+lado*.746f;
            g.Caja(C.Carbon,xx,.106f,centro,.097f,.123f,largo);
            g.Caja(C.AceroClaro,xx,.173f,centro,.086f,.034f,largo);
        }
    }

    static void PasoDeServicio(GeometriaCalle g,float z,float abajo)
    {
        g.Caja(C.VerdeTaller,0,abajo+.31f,z,19.5f,.62f,2.66f,true);
        g.Caja(C.Piedra,0,abajo+.66f,z,19.48f,.147f,2.64f);
        foreach(int lado in new[] {-1,1})
        {
            float x=lado*7.35f;
            g.Caja(C.Piedra,x,.30f,z,1.27f,.60f,2.08f,true);
            g.Caja(C.VerdeTaller,x,abajo*.50f,z,.79f,abajo,1.55f,true);
            g.Barra(C.VerdeTaller,new Vector3(x,abajo-1.59f,z),new Vector3(x-lado*1.58f,abajo+.04f,z),.38f,.37f);
            g.Caja(C.Amarillo,0,abajo+1.60f,z+lado*1.24f,19.24f,.069f,.081f);
            g.Caja(C.Amarillo,0,abajo+1.16f,z+lado*1.24f,19.24f,.055f,.065f);
            for(int i=-8;i<=8;i++)
                g.Caja(C.Amarillo,i*1.08f,abajo+1.19f,z+lado*1.24f,.053f,.87f,.064f);
        }
        for(int i=-5;i<=5;i++)
            g.Caja(C.AceroClaro,i*1.37f,abajo+.13f,z-1.37f,.55f,.15f,.063f);
        g.Caja(C.Luz,0,abajo-.025f,z,2.91f,.049f,.12f);
    }

    static void TallerDeTrenes(GeometriaCalle g,float x,float z,float largo)
    {
        const float h=6.72f, fondo=8.35f;
        g.Caja(C.LadrilloMuelle,x+fondo*.5f,h+.01f,z,fondo,.35f,largo,true);
        g.Caja(C.Carbon,x+fondo*.5f,h+.24f,z,fondo+.30f,.16f,largo+.28f);
        g.Caja(C.LadrilloMuelle,x+fondo,h*.50f,z,.43f,h,largo,true);
        g.Caja(C.LadrilloMuelle,x+.17f,5.75f,z,.51f,1.65f,largo,true);
        for(int i=0;i<=4;i++)
        {
            float zz=z-largo*.5f+i*largo/4;
            g.Caja(C.LadrilloMuelle,x+.17f,2.72f,zz,.69f,5.44f,.83f,true);
            g.Caja(C.VerdeTaller,x-.029f,2.38f,zz+.47f,.082f,4.65f,.14f);
        }
        for(int i=0;i<4;i++)
        {
            float zz=z-largo*.375f+i*largo*.25f;
            g.Caja(C.Luz,x+2.06f,4.86f,zz,2.25f,.117f,.15f);
            g.Caja(C.Rojo,x+1.88f,.67f,zz+.75f,.63f,1.19f,1.33f);
            g.Caja(C.AceroClaro,x+1.548f,.80f,zz+.75f,.046f,.059f,1.13f);
            g.Caja(C.Madera,x+3.12f,.85f,zz-1.12f,1.11f,.16f,2.08f);
            g.Caja(C.AceroVerde,x+3.12f,.38f,zz-1.12f,.13f,.82f,1.69f);
        }
    }

    static void Formacion(GeometriaCalle g,int vagones,C color)
    {
        for(int i=0;i<vagones;i++)
        {
            float z=(i-(vagones-1)*.5f)*5.45f;
            g.Caja(color,0,1.54f,z,2.39f,2.58f,4.87f);
            g.Caja(color,0,1.54f,z,1.91f,2.60f,5.36f);
            g.Caja(color,0,2.88f,z,1.91f,.19f,5.21f);
            g.Caja(color,0,3.01f,z,1.42f,.13f,5.05f);
            g.Caja(C.Carbon,0,.36f,z,1.84f,.34f,5.16f);
            g.Caja(C.Carbon,0,.62f,z+2.74f,.54f,.31f,.30f);
            foreach(int lado in new[] {-1,1})
            {
                float x=lado*1.21f;
                float frente=z+lado*2.693f;
                foreach(int costado in new[] {-1,1})
                {
                    var a=new Vector3(costado*.95f,.24f,frente-lado*.014f);
                    var b=new Vector3(costado*1.194f,.24f,z+lado*2.426f);
                    if(costado==lado) g.Superficie(color,a,b,b+Vector3.up*2.60f,a+Vector3.up*2.60f);
                    else g.Superficie(color,b,a,a+Vector3.up*2.60f,b+Vector3.up*2.60f);
                    float ladoVentana=costado*.49f;
                    g.Caja(C.Carbon,ladoVentana,2.08f,frente,.82f,.73f,.072f);
                    g.Caja(C.Vidrio,ladoVentana,2.09f,frente+lado*.040f,.74f,.60f,.041f);
                    g.Caja(C.CristalClaro,ladoVentana-.093f,2.23f,frente+lado*.066f,.45f,.13f,.021f);
                    float lente=costado*.70f;
                    g.Prisma(C.Carbon,new Vector3(lente,.94f,frente+lado*.071f),.15f,.095f,8,-1,Quaternion.Euler(90,0,0));
                    g.Prisma(C.Luz,new Vector3(lente,.94f,frente+lado*.125f),.103f,.03f,8,-1,Quaternion.Euler(90,0,0));
                }
                g.Caja(C.Carbon,0,2.61f,frente,.48f,.19f,.065f);
                g.Caja(C.Luz,0,2.61f,frente+lado*.040f,.14f,.075f,.036f);
                g.Caja(C.AceroClaro,0,1.97f,frente+lado*.070f,.061f,.88f,.043f);
                g.Caja(C.Freno,0,1.37f,frente+lado*.06f,1.62f,.071f,.043f);
                g.Caja(C.Carbon,0,.61f,frente+lado*.10f,.90f,.157f,.181f);
                for(int n=-2;n<=2;n++)
                {
                    float zz=z+n*.918f;
                    g.Caja(C.Carbon,x,2.07f,zz,.043f,.72f,.73f);
                    g.Caja(n%2==0?C.CristalClaro:C.Vidrio,x+lado*.028f,2.07f,zz,.034f,.61f,.63f);
                    g.Caja(C.Carbon,x+lado*.05f,2.07f,zz,.034f,.64f,.029f);
                    if(Mathf.Abs(n)==1)
                    {
                        g.Caja(C.AceroClaro,x,1.66f,zz,.071f,1.63f,.83f);
                        g.Caja(C.Carbon,x+lado*.049f,1.64f,zz,.021f,1.54f,.029f);
                        g.Caja(C.Carbon,x+lado*.048f,2.08f,zz,.044f,.53f,.52f);
                        foreach(int j in new[] {-1,1})
                            g.Caja(C.Vidrio,x+lado*.073f,2.08f,zz+j*.132f,.031f,.44f,.220f);
                    }
                }
                for(int n=0;n<3;n++) g.Caja(C.AceroClaro,x,.81f+n*.18f,z,.048f,.036f,5.21f);
                foreach(float eje in new[] {-1.72f,1.72f})
                    g.Prisma(C.Carbon,new Vector3(lado*.87f,.37f,z+eje),.27f,.15f,8,-1,Quaternion.Euler(0,0,90));
            }
        }
    }
}
