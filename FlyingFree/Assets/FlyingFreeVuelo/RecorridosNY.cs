using System;
using UnityEngine;
using C = AcabadoCalle;
using Gesto = ModelosDeLaCiudad.Gesto;

internal enum DistritoNY { Avenida, Elevado, Lofts, Mercado, Muelle, PatioFerroviario, Azoteas, TimesSquare, Museo }

internal static class RecorridosNY
{
    const float CotaVestibulo=-2.18f;
    const float CotaVia=-2.64f;
    const float CotaAnden=-1.60f;
    const float Extension=CiudadSinFin.ExtensionSubway;
    const float FinViaInferior=68.95f+Extension;
    internal const float FinRampaSubway=82.08f+Extension;
    internal const float EscalaTrenInferior=1.35f;
    internal const float DesnivelTrenInferior=CotaVia+.18f-6.74f*EscalaTrenInferior;
    internal static void Puente(GeometriaCalle g,Action<string,Vector3,float,float> rotulo)
    {
        const float z=44.0f, enlace=13.30f;
        g.Caja(C.AceroVerde,0,4.43f,z,28.30f,.77f,3.32f,true);
        g.Caja(C.Piedra,0,4.83f,z,28.52f,.18f,3.65f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            float zz=z+lado*1.72f;
            g.Caja(C.Carbon,0,4.19f,zz,27.8f,.14f,.22f);
            g.Caja(C.AceroVerde,0,4.73f,zz,27.8f,.14f,.20f);
            int tramo=lado>0?10:12;
            for(int j=-tramo;j<=tramo;j++)
            {
                float centro=j*1.11f;
                g.Caja(C.AceroVerde,centro,5.35f,zz,.085f,.96f,.094f);
                g.Barra(C.AceroVerde,new Vector3(centro,4.88f,zz),
                    new Vector3(centro+.56f,5.78f,zz),.083f,.083f);
            }
            g.Caja(C.Carbon,0,5.81f,zz,lado>0?23.2f:28.05f,.090f,.091f);

            float x=lado*enlace;
            g.Caja(C.AceroVerde,x,4.45f,47.73f,3.30f,.75f,5.67f);
            g.Caja(C.Piedra,x,4.82f,47.73f,3.47f,.18f,5.73f);
            g.Caja(C.Piedra,x,5.46f,49.19f,3.21f,3.10f,1.10f);
            g.Caja(C.AceroVerde,x,5.50f,48.609f,2.77f,2.77f,.14f);
            g.Caja(C.Vidrio,x,5.70f,48.523f,2.18f,1.62f,.034f);
            g.Caja(C.Carbon,x,5.70f,48.499f,.073f,1.64f,.025f);
            g.Caja(C.Luz,x,6.11f,48.494f,1.91f,.07f,.041f);
            for(int canto=-1;canto<=1;canto+=2)
            {
                float borde=x+canto*1.54f;
                g.Caja(C.Carbon,borde,5.69f,47.15f,.096f,.088f,2.86f);
                for(int n=0;n<4;n++)
                    g.Caja(C.AceroVerde,borde,5.27f,45.73f+n*.92f,.075f,.87f,.074f);
                g.Barra(C.AceroVerde,new Vector3(borde,4.37f,46.6f),
                    new Vector3(borde,2.94f,49.42f),.134f,.17f);
            }
        }
        g.Caja(C.Carbon,0,4.43f,z-1.82f,3.71f,.49f,.11f);
        foreach(float x in new[] {-1.32f,1.32f})
            g.Barra(C.AceroVerde,new Vector3(x,4.56f,z-1.81f),
                new Vector3(x,4.56f,z-.82f),.085f,.096f);
        rotulo("LOW CLEARANCE",new Vector3(0,4.43f,z-1.89f),0,.237f);
    }

    internal static void Subway(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,
        Action<Vector3,int,Gesto> viajero)
    {
        const float desde=9f,hasta=ComienzoCurva,centro=(desde+hasta)*.5f;
        g.Colision(new Vector3(0,6.64f,centro),new Vector3(8.61f,.24f,hasta-desde));
        foreach(int lado in new[] {-1,1})
        {
            float x=lado*4.06f;
            g.Caja(C.AceroVerde,x,6.12f,centro,.73f,.79f,hasta-desde);
            g.Caja(C.AceroVerde,x,5.72f,centro,.91f,.14f,hasta-desde);
            g.Caja(C.AceroClaro,x,6.55f,centro,.80f,.17f,hasta-desde);
            for(float z=desde+3.1f;z<hasta-1.6f;z+=6.43f)
            {
                if(lado>0 && z>=51.65f && z<=68.47f) continue;
                g.Caja(C.AceroVerde,x,7.05f,z,.078f,.94f,.073f);
                if(z+6.32f<hasta-1.6f && !(lado>0 && z<68.5f && z+6.32f>51.65f)) g.Barra(C.AceroVerde,new Vector3(x,6.69f,z),
                    new Vector3(x,7.53f,z+6.32f),.055f,.066f);
            }
            if(lado<0) g.Caja(C.Carbon,x,7.48f,centro,.08f,.067f,hasta-desde-.72f);
            else
            {
                g.Caja(C.Carbon,x,7.48f,(desde+51.65f)*.5f,.08f,.067f,51.65f-desde);
                g.Caja(C.Carbon,x,7.48f,(68.47f+hasta)*.5f,.08f,.067f,hasta-68.47f);
            }
            g.Caja(C.AceroClaro,lado*2.35f,6.88f,centro,.10f,.108f,hasta-desde-.08f);
            g.Caja(C.AceroClaro,lado*.77f,6.88f,centro,.095f,.108f,hasta-desde-.08f);

            for(float z=12.25f;z<hasta-2f;z+=16.1f)
            {
                Columna(g,lado*4.62f,z,false);
                g.Barra(C.AceroVerde,new Vector3(lado*4.62f,4.77f,z),
                    new Vector3(lado*3.47f,5.70f,z),.168f,.214f);
            }
        }

        for(int i=0;10.6f+i*13f<hasta-2f;i++)
        {
            float z=10.6f+i*13f;
            g.Caja(C.AceroVerde,0,5.85f,z,9.43f,.58f,.52f,true);
            g.Caja(C.Carbon,0,5.57f,z,8.74f,.12f,.655f);
            g.Caja(C.Luz,i%2==0?1.83f:-1.83f,5.55f,z,.73f,.055f,.31f);
        }
        for(float z=desde+.75f;z<hasta-.22f;z+=1.52f)
            g.Caja(C.Madera,0,6.64f,z,8.72f,.13f,.176f);
        g.Caja(C.AceroVerde,0,6.25f,centro,.52f,.49f,hasta-desde);
        PasoHundido(g,rotulo,viajero);
        float[] pilares={27f,45.8f,64.9f,83.8f,102.4f,118.35f};
        for(int i=0;i<pilares.Length;i++)
        {
            int lado=i%2==0?-1:1;
            float x=lado*(i==2?1.58f:1.75f),z=pilares[i];
            Columna(g,x,z,true);
        }

        g.Caja(C.Carbon,0,6.12f,8.81f,5.78f,.48f,.256f);
        foreach(float x in new[] {-2.42f,2.42f})
            g.Caja(C.AceroVerde,x,6.13f,9.045f,.129f,.16f,.31f);
        rotulo("31 ST  ·  SUBWAY",new Vector3(0,6.12f,8.669f),0,.306f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            const float z=9.42f;
            float x=lado*1.55f;
            g.Caja(C.AceroVerde,x,7.035f,z,1.72f,.28f,.135f);
            g.Barra(C.AceroVerde,new Vector3(x-.71f,6.91f,z-.39f),new Vector3(x-.71f,7.22f,z),.102f,.10f);
            g.Barra(C.AceroVerde,new Vector3(x+.71f,6.91f,z-.39f),new Vector3(x+.71f,7.22f,z),.102f,.10f);
            g.Caja(C.Freno,x,7.27f,z-.068f,.33f,.21f,.067f);
        }
        for(int lado=-1;lado<=1;lado+=2)
        {
            float x=lado*3.18f;
            g.Caja(C.AceroVerde,x,8.255f,10.26f,.11f,2.91f,.13f);
            g.Caja(C.Carbon,x,8.75f,10.19f,.32f,.45f,.13f);
            g.Caja(C.Freno,x,8.74f,10.10f,.23f,.23f,.052f);
        }
        Estacion(g,rotulo,viajero);
        ViaductoHaciaElOeste(g);
    }

    internal const float ComienzoCurva=116.30f;
    const float RadioCurva=14.85f;

    internal static (Vector3 punto, Vector3 rumbo) ViaElevada(float distancia,float lateral)
    {
        if(distancia<=ComienzoCurva)
            return (new Vector3(lateral,0,distancia),Vector3.forward);
        float radio=RadioCurva+lateral;
        float arco=radio*Mathf.PI*.5f;
        float t=distancia-ComienzoCurva;
        float a=Mathf.Min(t,arco)/radio;
        Vector3 p=new(-RadioCurva+radio*Mathf.Cos(a),0,ComienzoCurva+radio*Mathf.Sin(a));
        p.x-=Mathf.Max(0,t-arco);
        return (p,new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a)));
    }

    static void ViaductoHaciaElOeste(GeometriaCalle g)
    {
        const float remate=88f;
        float longitud=RadioCurva*Mathf.PI*.5f+remate;
        for(float t=0;t<longitud;t+=1.36f)
        {
            float siguiente=Mathf.Min(t+1.36f,longitud);
            var (p,rumbo)=ViaElevada(ComienzoCurva+t,0f);
            var (q,fin)=ViaElevada(ComienzoCurva+siguiente,0f);
            Vector3 transversal=Vector3.Cross(Vector3.up,rumbo), ladoFinal=Vector3.Cross(Vector3.up,fin);
            Vector3 Pos(Vector3 centro,Vector3 lado,float x,float y)=>centro+lado*x+Vector3.up*y;
            g.Superficie(C.AceroVerde,Pos(p,transversal,-4.25f,6.52f),Pos(q,ladoFinal,-4.25f,6.52f),
                Pos(q,ladoFinal,4.25f,6.52f),Pos(p,transversal,4.25f,6.52f));
            g.Barra(C.AceroVerde,p+Vector3.up*6.28f-rumbo*.075f,q+Vector3.up*6.28f+fin*.075f,8.48f,.50f,true);
            g.Barra(C.Madera,p+Vector3.up*6.64f,p+Vector3.up*6.64f+rumbo*.176f,8.42f,.13f);
            foreach(float carril in new[] {-2.35f,-.77f,.77f,2.35f})
                g.Barra(C.AceroClaro,Pos(p,transversal,carril,6.88f),Pos(q,ladoFinal,carril,6.88f),.10f,.108f);
            foreach(float borde in new[] {-4.07f,4.07f})
            {
                g.Barra(C.AceroVerde,Pos(p,transversal,borde,6.36f),Pos(q,ladoFinal,borde,6.36f),.33f,.51f);
                g.Barra(C.AceroVerde,Pos(p,transversal,borde,7.47f),Pos(q,ladoFinal,borde,7.47f),.076f,.068f);
                g.Barra(C.AceroVerde,Pos(p,transversal,borde,6.55f),Pos(p,transversal,borde,7.47f),.077f,.073f);
            }
        }
        foreach(float t in new[] {8.4f,22.3f,36.1f,51f,66.1f,79.8f,94.0f,108.2f})
        {
            var (p,rumbo)=ViaElevada(ComienzoCurva+t,0f);
            Vector3 eje=Vector3.Cross(Vector3.up,rumbo);
            g.Barra(C.AceroVerde,p-eje*4.44f+Vector3.up*5.86f,p+eje*4.44f+Vector3.up*5.86f,.52f,.61f);
            foreach(float lado in new[] {-1f,1f})
            {
                Vector3 baseP=p+eje*lado*3.86f;
                g.Caja(C.Piedra,baseP.x,.17f,baseP.z,.88f,.40f,.87f);
                g.Caja(C.AceroVerde,baseP.x,2.92f,baseP.z,.55f,5.75f,.61f,t<38f);
                g.Barra(C.AceroVerde,baseP+Vector3.up*4.33f,
                    baseP-eje*lado*1.10f+Vector3.up*5.75f,.14f,.19f);
            }
        }
        var (final, _) = ViaElevada(ComienzoCurva+longitud,0f);
        g.Caja(C.LadrilloMuelle,final.x,9.40f,final.z,10.8f,4.0f,9.3f);
        g.Caja(C.Carbon,final.x,11.44f,final.z,11.19f,.19f,9.69f);
        g.Caja(C.Piedra,final.x+5.22f,8.56f,final.z,.49f,.31f,8.95f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            g.Caja(C.LadrilloMuelle,final.x,3.55f,final.z+lado*4.44f,10.72f,7.10f,.46f);
            g.Caja(C.Piedra,final.x+5.23f,4.16f,final.z+lado*4.43f,.50f,8.32f,.53f);
        }
        g.Caja(C.Carbon,final.x-4.1f,4.22f,final.z,.42f,8.46f,8.57f);
    }

    static void PasoHundido(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,
        Action<Vector3,int,Gesto> viajero)
    {
        const float piso=CotaVestibulo;
        g.Barra(C.Asfalto,new Vector3(0,-.076f,8.94f),
            new Vector3(0,piso-.108f,23.08f),7.58f,.213f,true);
        g.Caja(C.Asfalto,0,piso-.104f,30.19f,7.58f,.208f,14.24f,true);
        g.Barra(C.Asfalto,new Vector3(0,piso-.104f,37.30f),
            new Vector3(0,CotaVia-.104f,42.84f),7.58f,.208f,true);
        g.Caja(C.Asfalto,0,CotaVia-.104f,(42.79f+FinViaInferior)*.5f,7.58f,.208f,FinViaInferior-42.79f,true);
        g.Barra(C.Asfalto,new Vector3(0,CotaVia-.104f,FinViaInferior),
            new Vector3(0,-.075f,FinRampaSubway),7.58f,.213f,true);

        for(int lado=-1;lado<=1;lado+=2)
        {
            float x=lado*3.88f;
            g.Caja(C.Piedra,x,-1.25f,45.57f+Extension*.5f,.30f,2.93f,73.08f+Extension,true);
            g.Caja(C.AceroVerde,x,.22f,45.57f+Extension*.5f,.37f,.29f,73.05f+Extension);
            g.Caja(C.Crema,x-lado*.158f,-.41f,46f+Extension*.5f,.025f,.09f,45.95f+Extension);
            for(float z=10.4f;z<80.5f+Extension;z+=5.84f)
            {
                g.Caja(C.AceroVerde,x,.61f,z,.086f,.64f,.093f);
                g.Caja(C.AceroVerde,x,.89f,z+2.6f,.054f,.065f,5.46f);
                if(z>=22f&&z<69f+Extension)
                {
                    g.Caja(C.Carbon,x-lado*.19f,-.86f,z,.17f,.26f,.49f);
                    g.Caja(C.Luz,x-lado*.286f,-.86f,z,.025f,.17f,.39f);
                    g.Caja(C.Acera,x-lado*.163f,-1.69f,z+2.8f,.036f,.23f,5.11f);
                }
            }
        }


        for(int n=0;n<2;n++)
        {
            float z=n==0?33.62f:56.90f;
            g.Caja(C.Piedra,0,.24f,z,12.40f,.42f,5.34f,true);
            g.Caja(C.AceroVerde,0,.12f,z-2.67f,7.82f,.33f,.29f,true);
            g.Caja(C.Piedra,0,2.95f,z+.22f,12.35f,5.68f,3.65f,true);
            g.Caja(C.AceroVerde,0,5.92f,z+.22f,12.51f,.31f,3.91f);
            for(int panel=-3;panel<=3;panel++)
            {
                float x=panel*1.61f;
                g.Caja(C.Carbon,x,3.53f,z-1.632f,1.40f,2.47f,.18f);
                for(int liston=0;liston<6;liston++)
                    g.Caja(C.AceroVerde,x,2.58f+liston*.36f,z-1.742f,1.27f,.15f,.08f);
            }
        }
        g.Caja(C.Piedra,0,.22f,88f,12.58f,.43f,9.20f,true);
        g.Caja(C.Asfalto,0,.442f,88f,12.52f,.044f,8.83f);
        foreach (float lado in new[] {-1f,1f})
            g.Barra(C.Asfalto,new Vector3(lado*6.25f,.435f,88f),
                new Vector3(lado*8.80f,.005f,88f),8.83f,.055f,true);
        BocaDeEstacion(g,rotulo);
        Vestibulo(g,rotulo);
        ViasHundidas(g,rotulo,viajero);
    }

    static void BocaDeEstacion(GeometriaCalle g,Action<string,Vector3,float,float> rotulo)
    {
        const float z=10.12f;
        g.Caja(C.Carbon,1.22f,2.57f,z,4.29f,.69f,.175f);
        g.Caja(C.Crema,1.22f,2.252f,z-.102f,4.24f,.067f,.054f);
        rotulo("31 ST STATION",new Vector3(1.02f,2.70f,z-.105f),0,.278f);
        rotulo("DOWNTOWN ENTRANCE",new Vector3(1.01f,2.49f,z-.105f),0,.129f);
        g.Prisma(C.Azul,new Vector3(2.94f,2.62f,z-.105f),.232f,.061f,16,-1,Quaternion.Euler(90,0,0));
        rotulo("E",new Vector3(2.94f,2.62f,z-.142f),0,.235f);

        foreach(float x in new[] {-.92f,3.36f})
        {
            g.Caja(C.AceroVerde,x,1.28f,z,.128f,2.60f,.137f);
            g.Caja(C.AceroVerde,x,.22f,z,.35f,.48f,.36f);
            g.Prisma(C.AceroVerde,new Vector3(x,2.89f,z),.114f,.15f,8);
            g.Prisma(C.Ruta,new Vector3(x,3.063f,z),.181f,.238f,8,.127f);
        }

        for(int i=0;i<11;i++)
        {
            float zz=10.08f+i*1.14f;
            float y=Mathf.Lerp(-.11f,-2.16f,Mathf.InverseLerp(9.0f,23.08f,zz));
            g.Caja(C.Acera,3.26f,y+.08f,zz,.94f,.16f,1.13f);
            if(i%2==0) g.Caja(C.AceroVerde,2.76f,y+.39f,zz,.075f,.70f,.077f);
        }
        g.Barra(C.AceroVerde,new Vector3(2.76f,.70f,9.62f),new Vector3(2.76f,-1.36f,22.72f),.068f,.070f);

    }
    static void Vestibulo(GeometriaCalle g,Action<string,Vector3,float,float> rotulo)
    {
        const float fondo=-2.18f, techo=.055f;
        g.Caja(C.Crema,-2.06f,-1.08f,26.24f,3.47f,2.29f,13.63f,true);
        g.Caja(C.Crema,3.686f,-1.10f,27.14f,.217f,2.17f,17.00f);
        g.Caja(C.Acera,1.65f,.197f,27.75f,4.17f,.27f,8.43f,true);
        g.Caja(C.Acera,1.67f,fondo+.034f,27.69f,4.02f,.069f,9.07f);
        foreach(float x in new[] {-.307f,3.568f})
        {
            float cara=x+Mathf.Sign(-x)*.016f;
            g.Caja(C.AceroVerde,cara,-.406f,27.04f,.035f,.218f,15.10f);
            g.Caja(C.AceroVerde,cara,-1.84f,27.04f,.034f,.137f,15.10f);
            for(int fila=0;fila<4;fila++)
                g.Caja(C.Junta,cara,-1.70f+fila*.335f,27.04f,.017f,.011f,15.09f);
            for(int n=0;n<27;n++)
                g.Caja(C.Junta,cara,-1.12f,19.92f+n*.544f,.018f,1.46f,.016f);
        }
        for(int i=0;i<7;i++)
        {
            float z=23.18f+i*1.58f;
            g.Caja(C.Junta,1.60f,fondo+.072f,z,3.79f,.009f,.019f);
            if(i%2!=0)
            {
                g.Caja(C.Carbon,1.53f,techo-.12f,z,1.39f,.154f,.276f);
                g.Caja(C.Luz,1.53f,techo-.201f,z,1.22f,.041f,.201f);
            }
        }

        g.Caja(C.Carbon,1.50f,-.243f,24.38f,2.67f,.33f,.108f);
        rotulo("TO TRAINS",new Vector3(1.50f,-.242f,24.317f),0,.164f);
        g.Caja(C.AceroClaro,-.040f,-1.65f,26.06f,.55f,1.04f,.89f,true);
        g.Caja(C.AceroClaro,3.21f,-1.65f,26.06f,.55f,1.04f,.89f,true);
        g.Caja(C.Carbon,.42f,-1.59f,25.89f,.45f,.68f,.86f,true);
        g.Caja(C.Carbon,2.75f,-1.59f,25.89f,.45f,.68f,.86f,true);
        foreach(float x in new[] {.35f,2.82f})
        {
            g.Caja(C.AceroClaro,x,-1.214f,25.89f,.47f,.103f,.90f);
            g.Caja(C.Carbon,x,-1.152f,25.68f,.32f,.048f,.30f);
            g.Caja(C.Ruta,x,-1.118f,25.68f,.192f,.027f,.156f);
            g.Caja(C.AceroVerde,x,-1.612f,25.434f,.24f,.173f,.035f);
        }
        Torno(g,.687f,-1.428f,26.12f,1);
        Torno(g,2.50f,-1.428f,26.12f,-1);
        foreach(float x in new[] {.35f,2.61f})
        {
            g.Caja(C.AceroClaro,x,.006f,24.38f,.072f,.30f,.075f);
            g.Caja(C.AceroClaro,x,.002f,31.42f,.072f,.31f,.075f);
        }

        g.Caja(C.Carbon,3.11f,-1.20f,29.3f,.93f,1.93f,.83f);
        g.Caja(C.Vidrio,2.635f,-.731f,29.3f,.05f,.59f,.69f);
        g.Caja(C.Crema,2.624f,-1.128f,29.3f,.077f,.15f,.76f);
        g.Caja(C.AceroVerde,-.269f,-.973f,29.1f,.061f,1.15f,1.63f);
        g.Caja(C.Crema,-.232f,-.973f,29.1f,.035f,1.021f,1.48f);
        for(int i=0;i<6;i++)
        {
            float zz=28.55f+i*.211f;
            g.Caja(i%2==0?C.Rojo:C.ToldoAzul,-.213f,-.909f+i*.024f,zz,.021f,.037f,.28f);
            g.Caja(i%2==0?C.Rojo:C.ToldoAzul,-.211f,-.956f+i*.024f,zz+.12f,.021f,.12f,.035f);
        }
        g.Caja(C.Carbon,1.68f,-.21f,31.42f,2.72f,.30f,.11f);
        rotulo("PLATFORM  ←",new Vector3(1.68f,-.210f,31.351f),0,.165f);
    }

    static void Torno(GeometriaCalle g,float x,float y,float z,int lado)
    {
        var pivote=new Vector3(x,y,z);
        g.Prisma(C.Carbon,pivote,.15f,.145f,10,-1,Quaternion.Euler(0,0,90));
        for(int i=0;i<3;i++)
        {
            float angulo=i*2*Mathf.PI/3;
            Vector3 extremo=pivote+new Vector3(lado*.24f,Mathf.Cos(angulo)*.31f,Mathf.Sin(angulo)*.33f);
            g.Barra(C.AceroClaro,pivote,extremo,.059f,.061f,true);
        }
    }

    static void ViasHundidas(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,
        Action<Vector3,int,Gesto> viajero)
    {
        const float anchoVia=1.38f;
        const float coronacion=.095f,cimiento=CotaVia-.035f;
        float centroMuro=(coronacion+cimiento)*.5f;
        Vector3 inicio=new Vector3(3.64f,centroMuro,32.10f), final=new Vector3(.94f,centroMuro,43.82f);
        g.Barra(C.Crema,inicio,Vector3.Lerp(inicio,final,.23f),.37f,coronacion-cimiento,true);
        g.Barra(C.Crema,Vector3.Lerp(inicio,final,.43f),final,.37f,coronacion-cimiento,true);
        g.Caja(C.Piedra,0,.39f,62.76f,7.65f,.30f,41.24f,true);
        g.Caja(C.Piedra,0,.39f,102.22f,7.65f,.30f,20.44f,true);

        g.Caja(C.Piedra,-2.16f,-.463f,42.33f,3.23f,.954f,1.16f);
        g.Caja(C.AceroVerde,-2.25f,-.775f,41.697f,3.01f,.225f,.17f);
        g.Caja(C.Carbon,-1.08f,-.318f,41.67f,2.02f,.356f,.085f);
        rotulo("DOWNTOWN  ·  E",new Vector3(-1.08f,-.317f,41.616f),0,.132f);

        foreach(float x in new[] {-2.39f,-.52f})
        {
            g.Caja(C.Junta,x,CotaVia+.005f,55.94f+Extension*.5f,1.78f,.042f,26.39f+Extension);
            for(float z=42.25f;z<71.22f+Extension;z+=1.03f)
            {
                float y=NivelDeVia(z);
                g.Caja(C.Madera,x,y+.05f,z,1.66f,.077f,.173f);
                for(int lado=-1;lado<=1;lado+=2)
                    g.Caja(C.Carbon,x+lado*anchoVia*.5f,y+.088f,z,.18f,.035f,.138f);
            }
            foreach(int lado in new[] {-1,1})
            {
                float rail=x+lado*anchoVia*.5f;
                g.Caja(C.AceroClaro,rail,CotaVia+.137f,55.92f+Extension*.5f,.083f,.085f,26.35f+Extension);
                g.Barra(C.AceroClaro,new Vector3(rail,NivelDeVia(FinViaInferior)+.137f,FinViaInferior),
                    new Vector3(rail,NivelDeVia(72.19f+Extension)+.137f,72.19f+Extension),.083f,.085f);
            }
        }

        Anden(g,rotulo,viajero);
        for(float z=45.09f;z<68f+Extension;z+=4.86f)
        {
            g.Caja(C.Carbon,-1.01f,.126f,z,5.58f,.173f,.319f);
            g.Caja(C.Luz,.418f,.008f,z,1.28f,.083f,.215f);
        }

        GaleriaDeTunel(g,rotulo);
        g.Caja(C.Piedra,-2.53f,-1.16f,73.30f+Extension,2.47f,2.03f,.59f,true);
        g.Caja(C.Carbon,-2.41f,-1.08f,72.982f+Extension,1.98f,1.53f,.088f);
        for(int i=0;i<5;i++)
            g.Caja(C.AceroVerde,-3.22f+i*.41f,-1.08f,72.915f+Extension,.099f,1.55f,.071f);
        g.Caja(C.Carbon,.25f,-.185f,69.78f+Extension,1.91f,.275f,.115f);
        rotulo("EXIT  ↑",new Vector3(.25f,-.185f,69.714f+Extension),0,.143f);
        const float apoyoZ=69.79f+Extension, apoyoX=1.182f, remate=-.205f;
        float suelo=NivelDeVia(apoyoZ);
        g.Caja(C.AceroVerde,apoyoX,(remate+suelo)*.5f,apoyoZ,.128f,remate-suelo,.124f,true);
        g.Caja(C.Carbon,apoyoX,suelo+.018f,apoyoZ,.34f,.09f,.38f);
        foreach (float lado in new[] {-1f,1f})
            g.Caja(C.AceroClaro,apoyoX+lado*.103f,suelo+.072f,apoyoZ,.045f,.035f,.055f);
    }

    static void GaleriaDeTunel(GeometriaCalle g,Action<string,Vector3,float,float> rotulo)
    {
        g.Caja(C.Piedra,2.14f,CotaVia+.24f,89.33f,2.98f,.48f,42.69f,true);
        g.Caja(C.AceroVerde,3.54f,-.833f,89.33f,.081f,.079f,42.69f);
        g.Caja(C.Carbon,3.50f,-.946f,89.33f,.078f,.044f,42.69f);
        for(int i=0;i<6;i++)
        {
            float z=70.9f+i*7.12f;
            g.Caja(C.AceroVerde,3.31f,-1.14f,z,.30f,2.46f,.31f);
            g.Caja(C.Carbon,3.44f,-.58f,z-.33f,.19f,.34f,.65f);
            g.Caja(C.Luz,3.327f,-.58f,z-.33f,.061f,.24f,.52f);
        }
        foreach(float z in new[] {77.8f,98.70f})
        {
            g.Caja(C.Piedra,3.55f,-1.24f,z,.21f,2.01f,1.59f);
            g.Caja(C.AceroVerde,3.409f,-1.281f,z,.075f,1.86f,1.30f);
            g.Caja(C.AceroClaro,3.363f,-1.31f,z+.46f,.062f,.129f,.115f);
            g.Caja(C.Freno,3.361f,-1.63f,z,.049f,.12f,1.29f);
        }
        g.Caja(C.Carbon,.22f,-.18f,96.6f,2.45f,.359f,.10f);
        g.Caja(C.AceroVerde,.22f,.11f,96.6f,.082f,.33f,.078f);
        rotulo("EXIT  ↑",new Vector3(.22f,-.178f,96.537f),0,.154f);
    }
    static float NivelDeVia(float z) => z<=FinViaInferior
        ? Mathf.Lerp(CotaVestibulo,CotaVia,Mathf.InverseLerp(37.30f,42.84f,z))
        : Mathf.Lerp(CotaVia,.031f,Mathf.InverseLerp(FinViaInferior,FinRampaSubway,z));

    static void Anden(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,
        Action<Vector3,int,Gesto> viajero)
    {
        const float entrada=42.77f, salida=67.36f, borde=.63f;
        const float fondo=salida-entrada, centro=(entrada+salida)*.5f;

        g.Caja(C.Piedra,2.205f,-2.155f,centro,3.15f,1.095f,fondo,true);
        g.Caja(C.Acera,2.18f,CotaAnden-.052f,centro,3.17f,.104f,fondo+.063f);
        g.Caja(C.Carbon,borde-.013f,CotaAnden-.302f,centro,.038f,.427f,fondo-.12f);
        g.Caja(C.Blanca,borde-.033f,CotaAnden-.327f,centro,.020f,.089f,fondo-.16f);
        g.Caja(C.Freno,borde+.169f,CotaAnden+.014f,centro,.368f,.033f,fondo-.10f);

        for(int i=0;i<59;i++)
        {
            float z=entrada+.24f+i*.414f;
            for(int fila=0;fila<3;fila++)
                g.Prisma(C.Freno,new Vector3(borde+.056f+fila*.109f,CotaAnden+.041f,z),
                    .031f,.020f,6,.022f);
            if(i%3==0)
            {
                g.Caja(C.Junta,2.22f,CotaAnden+.004f,z,2.45f,.008f,.019f);
                g.Caja(C.Junta,3.40f,-.958f,z,.018f,1.21f,.016f);
            }
        }

        for(int escalon=0;escalon<4;escalon++)
        {
            float y=CotaVestibulo+.14f*(escalon+1);
            g.Caja(C.Acera,2.93f,y-.073f,entrada-1.42f+escalon*.39f,1.61f,.146f,.422f,true);
            g.Caja(C.Carbon,2.93f,y+.007f,entrada-1.61f+escalon*.39f,1.56f,.015f,.041f);
        }
        g.Barra(C.AceroVerde,new Vector3(2.13f,CotaVestibulo+.61f,entrada-1.90f),
            new Vector3(2.13f,CotaAnden+.62f,entrada+.17f),.062f,.063f);

        g.Caja(C.Crema,3.628f,-.657f,centro,.453f,1.80f,fondo);
        g.Caja(C.AceroVerde,3.385f,-.426f,centro,.043f,.195f,fondo);
        g.Caja(C.Piedra,3.381f,CotaAnden+.161f,centro,.054f,.321f,fondo);
        for(int fila=0;fila<4;fila++)
            g.Caja(C.Junta,3.394f,CotaAnden+.42f+fila*.275f,centro,.042f,.012f,fondo-.04f);

        for(int i=0;i<4;i++)
        {
            float z=44.96f+i*6.11f;
            g.Caja(C.AceroVerde,1.31f,-.67f,z,.165f,1.86f,.24f);
            g.Caja(C.AceroVerde,1.31f,-1.51f,z,.29f,.184f,.34f);
            g.Caja(C.AceroVerde,1.31f,.18f,z,.33f,.175f,.39f);
            g.Caja(C.Carbon,2.77f,.168f,z-.71f,1.16f,.127f,.27f);
            g.Caja(C.Luz,2.77f,.094f,z-.71f,1.01f,.034f,.19f);
        }

        foreach(float z in new[] {48.03f,60.27f})
        {
            g.Caja(C.Carbon,3.364f,-.773f,z,.07f,.439f,2.18f);
            g.Caja(C.Crema,3.322f,-.773f,z,.029f,.398f,2.121f);
            g.Caja(C.AceroVerde,3.302f,-.773f,z,.018f,.305f,1.977f);
            rotulo("31 STREET",new Vector3(3.285f,-.77f,z),90,.170f);
            for(int lado=-1;lado<=1;lado+=2)
            {
                g.Caja(C.AceroVerde,2.88f,CotaAnden+.20f,z+lado*.62f,.34f,.40f,.082f);
                g.Caja(C.AceroVerde,3.09f,CotaAnden+.38f,z+lado*.62f,.063f,.75f,.077f);
            }
            for(int t=0;t<3;t++)
            {
                g.Caja(C.Madera,2.77f+t*.132f,CotaAnden+.424f,z,.118f,.075f,1.47f);
                g.Caja(C.Madera,3.114f,CotaAnden+.592f+t*.108f,z,.067f,.091f,1.47f);
            }
        }

        CartelDeAnden(g,52.60f,rotulo);
        CartelDeAnden(g,64.68f,rotulo);
        Anuncio(g,50.77f);
        Anuncio(g,57.22f);
        Anuncio(g,63.26f);
        viajero(new Vector3(2.29f,CotaAnden+.004f,46.48f),0,Gesto.MirarVias);
        viajero(new Vector3(2.04f,CotaAnden+.004f,48.69f),1,Gesto.ConsultarHora);
        viajero(new Vector3(2.43f,CotaAnden+.004f,55.70f),2,Gesto.Estirar);
        viajero(new Vector3(2.20f,CotaAnden+.004f,58.33f),3,Gesto.MirarVias);
        viajero(new Vector3(2.17f,CotaAnden+.004f,62.01f),4,Gesto.Esperar);
        g.Prisma(C.AceroVerde,new Vector3(2.99f,CotaAnden+.403f,54.29f),.216f,.80f,10,.201f);
        g.Prisma(C.Carbon,new Vector3(2.99f,CotaAnden+.823f,54.29f),.227f,.08f,10,.224f);
    }

    static void CartelDeAnden(GeometriaCalle g,float z,Action<string,Vector3,float,float> rotulo)
    {
        g.Caja(C.Carbon,2.38f,-.195f,z,1.93f,.34f,.105f);
        g.Caja(C.AceroVerde,2.38f,.135f,z,.12f,.45f,.12f);
        g.Prisma(C.Azul,new Vector3(1.63f,-.197f,z-.059f),.10f,.047f,12,-1,Quaternion.Euler(90,0,0));
        rotulo("E",new Vector3(1.63f,-.197f,z-.093f),0,.112f);
        rotulo("DOWNTOWN",new Vector3(2.52f,-.197f,z-.060f),0,.151f);
    }

    static void Anuncio(GeometriaCalle g,float z)
    {
        g.Caja(C.Carbon,3.365f,-.864f,z,.075f,.741f,.88f);
        g.Caja(C.Crema,3.314f,-.864f,z,.031f,.653f,.784f);
        g.Caja(C.ToldoAzul,3.294f,-.72f,z,.018f,.276f,.689f);
        for(int i=0;i<3;i++)
        {
            float zz=z+(i-1)*.177f;
            g.Caja(i%2==0?C.Freno:C.CristalClaro,3.280f,-.742f+Mathf.Abs(i-1)*.068f,zz,.019f,.161f,.142f);
            g.Caja(C.AceroVerde,3.290f,-.944f-i*.058f,z,.019f,.024f,.592f-i*.094f);
        }
    }
    static void Columna(GeometriaCalle g,float x,float z,bool interior)
    {
        float ancho=interior?.66f:.59f;
        g.Caja(C.AceroVerde,x,2.87f,z,ancho,5.51f,.54f,true);
        g.Caja(C.Piedra,x,.23f,z,ancho+.185f,.39f,.68f,true);
        if(interior && z>115f)
        {
            float suelo=NivelDeVia(z);
            g.Caja(C.Piedra,x,(suelo+.12f)*.5f,z,ancho+.165f,.12f-suelo,.64f,true);
            g.Caja(C.Piedra,x,suelo-.038f,z,ancho+.29f,.285f,.83f);
        }
        for(int lado=-1;lado<=1;lado+=2)
        {
            g.Caja(C.Carbon,x+lado*ancho*.38f,2.95f,z,.071f,5.37f,.66f);
            for(int p=0;p<4;p++)
            {
                float y=1.36f+p*.91f;
                g.Prisma(C.AceroClaro,new Vector3(x+lado*.19f,y,z-.35f),.038f,.04f,6,-1,Quaternion.Euler(90,0,0));
            }
        }
        g.Caja(C.AceroVerde,x,5.60f,z,1.05f,.24f,.87f);
        if (!interior) return;
        g.Caja(C.Carbon,x,.91f,z-.334f,ancho+.055f,1.12f,.046f);
        for(int i=0;i<4;i++) g.Caja(C.Freno,x,.53f+i*.25f,z-.36f,ancho+.07f,.145f,.034f);
        g.Caja(C.Luz,x,2.08f,z-.289f,.29f,.21f,.028f);
    }

    static void Estacion(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,
        Action<Vector3,int,Gesto> viajero)
    {
        const float x=7.95f,z=60.1f, tablero=7.27f;
        g.Caja(C.AceroVerde,5.50f,7.06f,z,5.96f,.30f,16.3f,true);
        g.Caja(C.Acera,5.52f,tablero-.064f,z,5.99f,.128f,16.11f);
        g.Caja(C.Carbon,2.523f,7.14f,z,.141f,.17f,15.95f);
        g.Caja(C.Freno,2.70f,tablero+.023f,z,.33f,.043f,15.8f);
        g.Caja(C.AceroVerde,6.20f,9.37f,z,4.987f,.25f,16.35f);
        g.Caja(C.AceroClaro,6.20f,9.51f,z,5.09f,.09f,16.50f);
        viajero(new Vector3(4.78f,tablero+.004f,55.25f),0,Gesto.MirarVias);
        viajero(new Vector3(5.63f,tablero+.004f,59.68f),1,Gesto.ConsultarHora);
        viajero(new Vector3(5.15f,tablero+.004f,64.16f),2,Gesto.Estirar);
        for(int k=0;k<8;k++)
        {
            float zz=z-7.6f+k*2.18f;
            g.Caja(C.AceroVerde,7.48f,8.29f,zz,.13f,2.14f,.125f);
            g.Caja(C.Vidrio,7.55f,8.31f,zz+1.00f,.041f,1.25f,1.78f);
            if(k<7)
            {
                g.Caja(C.AceroVerde,7.59f,7.68f,zz+1.00f,.075f,.10f,2.05f);
                g.Prisma(C.Freno,new Vector3(2.72f,tablero+.053f,zz+1f),.045f,.021f,6,.037f);
            }
        }
        for(int t=0;t<27;t++)
        {
            float y=.29f+t*.264f,zz=z-18.50f+t*.275f;
            g.Caja(C.Piedra,x,y,zz,1.58f,.144f,.287f);
        }
        g.Caja(C.Piedra,x,tablero-.11f,z-9.60f,1.58f,.27f,3.42f);
        for(int l=-1;l<=1;l+=2)
        {
            g.Barra(C.AceroVerde,new Vector3(x+l*.78f,.38f,z-18.60f),
                new Vector3(x+l*.78f,7.21f,z-11.20f),.13f,.202f);
            g.Barra(C.Carbon,new Vector3(x+l*.80f,1.07f,z-18.60f),
                new Vector3(x+l*.80f,7.99f,z-11.20f),.048f,.048f);
        }
        g.Caja(C.AceroVerde,x+.78f,1.35f,z-18.95f,.094f,2.58f,.093f);
        g.Caja(C.Carbon,x,2.65f,z-18.95f,1.62f,.30f,.065f);
        rotulo("SUBWAY",new Vector3(x,2.65f,z-18.993f),0,.16f);
    }

    internal const float AlturaTrenElevado=1.86f;
    internal const float BaseTrenElevadoY=6.72f*(1-AlturaTrenElevado);

    internal static void Tren(GeometriaCalle g,int vagones=2,bool elevado=false)
    {
        for(int c=0;c<vagones;c++)
        {
            float z=(c-(vagones-1)*.5f)*8.30f;
            g.Caja(C.AceroClaro,0,7.36f,z,1.55f,1.05f,7.93f);
            g.Caja(C.AceroClaro,0,7.96f,z,1.46f,.19f,7.78f);
            g.Caja(C.Azul,0,7.19f,z,1.581f,.24f,7.88f);
            g.Caja(C.Carbon,0,6.82f,z,1.27f,.16f,7.58f);
            if(vagones>1||elevado)
            {
                foreach(float v in new[] {-2.15f,2.14f})
                {
                    float modulo=z+v;
                    g.Caja(C.AceroTren,0,8.094f,modulo,1.03f,.129f,1.36f);
                    for(int i=0;i<8;i++)
                        g.Caja(C.Carbon,0,8.166f,modulo-.56f+i*.155f,.73f,.026f,.061f);
                }
                foreach(float eje in new[] {-2.97f,-1.89f,1.89f,2.97f})
                foreach(float ladoRueda in new[] {-1f,1f})
                    g.Prisma(C.Carbon,new Vector3(ladoRueda*.63f,6.806f,z+eje),.099f,.13f,12,-1,Quaternion.Euler(0,0,90));
            }
            for(int lado=-1;lado<=1;lado+=2)
            {
                for(int v=-1;v<=1;v++)
                {
                    float marco=z+v*2.42f;
                    g.Caja(C.Carbon,lado*.789f,7.64f,marco,.038f,.385f,1.05f);
                    g.Caja(v==0?C.CristalClaro:C.Vidrio,lado*.818f,7.64f,marco,.039f,.326f,.96f);
                    if(vagones>1||elevado)
                    {
                        g.Caja(C.AceroClaro,lado*.844f,7.65f,marco,.027f,.323f,.028f);
                        g.Caja(C.AceroClaro,lado*.795f,7.23f,marco,.028f,.033f,1.99f);
                    }
                }
                foreach(float puerta in new[] {-1.19f,1.19f})
                {
                    float marco=z+puerta;
                    g.Caja(C.Carbon,lado*.806f,7.62f,marco,.046f,.501f,.962f);
                    for(int hoja=-1;hoja<=1;hoja+=2)
                    {
                        float zz=marco+hoja*.237f;
                        g.Caja(C.AceroClaro,lado*.833f,7.619f,zz,.031f,.469f,.444f);
                        g.Caja(C.Vidrio,lado*.854f,7.704f,zz,.022f,.240f,.282f);
                    }
                    g.Caja(C.Piedra,lado*.851f,7.366f,marco,.066f,.041f,.897f);
                }
                for(int extremo=-1;extremo<=1;extremo+=2)
                {
                    float frente=z+extremo*3.996f;
                    g.Caja(C.Vidrio,0,7.53f,frente,1.22f,.39f,.057f);
                    g.Caja(extremo<0?C.Luz:C.Rojo,lado*.55f,7.17f,frente,.195f,.12f,.058f);
                    if(vagones>1||elevado)
                    {
                        g.Caja(C.AceroTren,0,7.00f,frente+extremo*.066f,1.38f,.135f,.16f);
                        g.Caja(C.Carbon,0,7.828f,frente+extremo*.048f,.60f,.091f,.081f);
                        g.Caja(C.Freno,0,7.83f,frente+extremo*.095f,.46f,.051f,.029f);
                    }
                }
            }
        }
        if(vagones>1||elevado) g.Caja(C.Carbon,0,7.10f,0,.81f,.46f,.44f);
    }
    internal static void Lofts(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,Action<float,float,float> arbol)
    {
        const float entrada=29.50f,salida=43.9f;
        for(int lado=-1;lado<=1;lado+=2)
        {
            g.Caja(C.Ladrillo,lado*6.17f,3.8f,36.69f,.37f,7.60f,14.68f,true);
            g.Caja(C.Ladrillo,lado*6.17f,2.49f,53.42f,.38f,4.91f,19.14f,true);
        }
        g.Caja(C.Piedra,0,.099f,36.69f,12.36f,.188f,14.86f,true);
        g.Caja(C.SueloInterior,0,3.03f,36.69f,12.36f,.26f,14.74f,true);
        g.Caja(C.Piedra,0,6.32f,36.69f,12.45f,.34f,14.68f,true);
        g.Caja(C.Ladrillo,0,9.12f,36.69f,12.25f,5.27f,14.62f,true);
        g.Caja(C.Carbon,0,11.82f,36.70f,12.59f,.27f,14.95f);
        AccesoLoft(g,entrada,-3.82f,1.63f,-1);
        AccesoLoft(g,salida,-2.90f,1.85f,1);
        for(int planta=0;planta<2;planta++)
        for(int n=-2;n<=2;n++)
        {
            float x=n*2.33f, y=8.33f+planta*1.93f;
            CristalLoft(g,x,y,entrada-.25f,1.63f,1.35f);
        }
        CristalLoft(g,-3.7f,1.68f,entrada-.26f,2.42f,2.05f);
        CristalLoft(g,.14f,4.53f,entrada-.26f,2.05f,2.29f);
        CristalLoft(g,3.88f,4.53f,entrada-.26f,2.05f,2.29f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            g.Caja(C.Carbon,1.63f+lado*1.41f,2.21f,entrada-.33f,.21f,.31f,.25f);
            g.Caja(C.Luz,1.63f+lado*1.41f,2.21f,entrada-.47f,.12f,.20f,.062f);
        }
        g.Caja(C.AceroVerde,1.63f,3.12f,entrada-.56f,2.93f,.18f,.94f,true);
        g.Caja(C.Carbon,1.63f,2.96f,entrada-1.04f,2.84f,.24f,.07f);
        rotulo("118  ·  LOBBY",new Vector3(1.63f,2.96f,entrada-1.08f),0,.136f);
        g.Caja(C.Carbon,-3.82f,5.96f,entrada-.33f,2.55f,.29f,.07f);
        foreach(float x in new[] {-4.69f,-2.95f})
            g.Caja(C.AceroVerde,x,5.98f,entrada-.267f,.105f,.09f,.16f);
        rotulo("118  ·  LOFT 2A",new Vector3(-3.82f,5.96f,entrada-.38f),0,.157f);
        g.Caja(C.AceroVerde,-7.11f,1.966f,27.72f,.13f,3.82f,.11f);
        g.Caja(C.Carbon,-7.11f,.153f,27.72f,.24f,.186f,.22f);
        g.Caja(C.AceroVerde,-7.11f,3.84f,27.66f,1.34f,.249f,.104f);
        rotulo("W 26 ST",new Vector3(-7.11f,3.854f,27.600f),0,.141f);

        // Planta alta: cocina a la entrada, pasillo con tabiques y salón al patio.
        g.Caja(C.Crema,-1.34f,4.54f,33.23f,.22f,2.78f,6.95f,true);
        g.Caja(C.Crema,-5.61f,4.59f,35.88f,.95f,2.87f,.22f,true);
        g.Caja(C.Crema,-1.60f,4.58f,35.88f,2.70f,2.87f,.22f,true);
        g.Caja(C.Madera,-3.50f,5.81f,35.88f,3.24f,.28f,.22f,true);
        g.Caja(C.Crema,-1.25f,4.60f,38.10f,.22f,2.87f,4.36f,true);
        g.Caja(C.Crema,-5.59f,4.58f,39.82f,.91f,2.87f,.22f,true);
        g.Caja(C.Crema,-1.18f,4.58f,39.82f,1.78f,2.87f,.22f,true);
        g.Caja(C.Madera,-3.17f,5.81f,39.82f,3.21f,.28f,.22f,true);
        for(int i=1;i<=3;i++)
        {
            float z=29.53f+3.68f*i;
            g.Caja(C.Carbon,0,6.13f,z,11.8f,.14f,.22f);
            g.Caja(C.Carbon,-4.13f,5.98f,z,.06f,.23f,.058f);
            g.Caja(C.Luz,-4.13f,5.86f,z,.48f,.085f,.32f,true);
        }
        for(int n=0;n<19;n++)
            g.Caja(C.Junta,(n-9)*.527f,3.164f,36.69f,.013f,.009f,14.37f);

        g.Caja(C.AceroClaro,-5.45f,4.20f,31.31f,.91f,2.04f,.93f,true);
        g.Caja(C.Carbon,-4.98f,4.56f,31.31f,.034f,.036f,.88f);
        g.Caja(C.Carbon,-4.95f,4.30f,31.53f,.058f,.33f,.035f);
        g.Caja(C.ToldoVerde,-5.47f,3.65f,33.79f,.88f,.98f,3.42f,true);
        g.Caja(C.Piedra,-5.45f,4.16f,33.79f,.96f,.09f,3.52f);
        g.Caja(C.Carbon,-5.34f,4.216f,33.24f,.47f,.024f,.62f);
        g.Caja(C.Carbon,-5.008f,3.77f,33.24f,.038f,.49f,.69f);
        g.Caja(C.Luz,-4.98f,3.94f,33.24f,.031f,.033f,.51f);
        g.Caja(C.AceroClaro,-5.43f,4.227f,34.65f,.43f,.045f,.55f);
        g.Barra(C.AceroClaro,new Vector3(-5.71f,4.20f,34.48f),new Vector3(-5.71f,4.45f,34.48f),.039f,.04f);
        g.Barra(C.AceroClaro,new Vector3(-5.71f,4.45f,34.48f),new Vector3(-5.48f,4.42f,34.48f),.039f,.04f);
        g.Caja(C.Madera,-2.20f,3.60f,34.63f,1.15f,.89f,1.11f,true);
        PlantaLoft(g,-2.25f,4.08f,34.63f,.25f);
        CuadroLoft(g,-5.968f,4.77f,37.41f,C.ToldoAzul);
        CuadroLoft(g,-5.968f,4.77f,38.61f,C.Terracota);
        g.Caja(C.ToldoAzul,-5.22f,3.52f,41.76f,1.46f,.68f,2.46f,true);
        g.Caja(C.Azul,-5.77f,3.91f,41.76f,.38f,.76f,2.50f,true);
        g.Caja(C.ToldoAzul,-5.20f,3.82f,40.57f,1.45f,.44f,.24f,true);
        g.Caja(C.ToldoVerde,-3.77f,3.176f,41.82f,3.42f,.016f,2.75f);
        g.Caja(C.Madera,-4.00f,3.63f,41.44f,.82f,.12f,1.04f,true);
        g.Caja(C.Carbon,-4.00f,3.386f,41.44f,.16f,.48f,.52f,true);
        PlantaLoft(g,-1.64f,3.17f,42.57f,.44f);
        g.Caja(C.Madera,-.66f,3.90f,41.36f,1.12f,1.46f,1.69f,true);
        for(int n=1;n<=3;n++) g.Caja(C.AceroClaro,-1.227f,3.33f+.32f*n,41.36f,.047f,.045f,1.55f);

        // Zaguán: baldosas, correo, banco y un macetero que estrecha el paso.
        g.Caja(C.Piedra,1.0f,.197f,36.69f,6.68f,.072f,14.38f);
        for(int n=0;n<24;n++)
            g.Caja(C.Junta,1.0f,.237f,29.7f+n*.60f,6.66f,.010f,.019f);
        g.Caja(C.Estuco,-1.59f,1.54f,36.70f,.20f,2.70f,13.99f,true);
        g.Caja(C.Estuco,4.13f,1.54f,36.70f,.20f,2.70f,13.99f,true);
        g.Caja(C.Madera,3.69f,.48f,32.47f,.68f,.51f,1.99f,true);
        g.Caja(C.AceroVerde,3.87f,1.55f,34.28f,.29f,1.32f,1.86f,true);
        for(int i=0;i<4;i++)
        for(int n=0;n<4;n++)
            g.Caja(n%2==0?C.AceroClaro:C.Carbon,3.711f,1.13f+.27f*i,33.65f+n*.42f,.036f,.20f,.367f);
        g.Caja(C.Madera,-.99f,.79f,37.04f,.85f,1.19f,1.87f,true);
        PlantaLoft(g,-1.02f,1.41f,37.04f,.33f);
        g.Caja(C.Piedra,3.20f,.80f,39.15f,1.58f,1.15f,1.32f,true);
        PlantaLoft(g,3.17f,1.39f,39.15f,.43f);
        g.Caja(C.ToldoVerde,1.62f,.251f,42.16f,2.55f,.017f,2.62f);
        for(int i=0;i<4;i++) g.Caja(C.Luz,1.55f,2.86f,31f+i*3.48f,.53f,.071f,.26f,true);
        g.Caja(C.Piedra,0,.113f,52.60f,12.3f,.152f,17.39f);
        for(int n=0;n<8;n++) g.Caja(C.Junta,0,.192f,45.4f+n*2.0f,11.97f,.007f,.049f);
        ArquitecturaNY.Jardinera(g,4.63f,51.25f,4.6f,2.4f);
        ArquitecturaNY.Jardinera(g,-5.27f,55.55f,4.2f,1.17f);
        ArquitecturaNY.Banco(g,-4.28f,48.85f,-1);
        ArquitecturaNY.Banco(g,4.42f,57.22f,1);
        arbol(4.60f,51.18f,.78f);
        g.Caja(C.AceroVerde,0,4.31f,58.7f,12.3f,.45f,2.54f,true);
        g.Caja(C.Piedra,0,4.58f,58.7f,12.31f,.17f,2.78f);
        g.Caja(C.Carbon,0,4.91f,57.35f,10.94f,.074f,.081f);
        for(int i=-8;i<=8;i++)
            g.Caja(C.Carbon,i*.64f,4.76f,57.35f,.050f,.46f,.058f);
        g.Caja(C.Carbon,0,4.31f,57.35f,2.42f,.29f,.064f);
        rotulo("COURTYARD",new Vector3(0,4.31f,57.309f),0,.158f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            float x=lado*5.31f;
            g.Caja(C.Piedra,x,4.51f,58.4f,1.73f,.22f,4.42f);
            g.Caja(C.AceroVerde,lado*6.05f,2.25f,58.4f,.35f,4.48f,.53f);
        }
        for(int escalon=0;escalon<17;escalon++)
        {
            float z=50.81f+escalon*.397f,y=.35f+escalon*.245f;
            g.Caja(C.Piedra,-5.13f,y,z,1.54f,.20f,.475f);
            g.Caja(C.AceroVerde,-4.40f,y+.46f,z,.053f,.90f,.054f);
        }
        g.Barra(C.AceroVerde,new Vector3(-4.4f,1.27f,50.65f),
            new Vector3(-4.4f,5.18f,57.25f),.074f,.073f);
    }

    static void AccesoLoft(GeometriaCalle g,float z,float ventana,float puerta,int lado)
    {
        const float anchoVentana=2.53f, antepecho=3.45f, dintel=5.65f;
        const float anchoPuerta=2.34f, altoPuerta=2.74f;
        float d0=puerta-anchoPuerta*.5f,d1=puerta+anchoPuerta*.5f;
        float v0=ventana-anchoVentana*.5f,v1=ventana+anchoVentana*.5f;
        Muro(-6.40f,d0,.04f,3.17f);
        Muro(d1,6.39f,.04f,3.17f);
        Muro(d0,d1,altoPuerta,3.17f);
        Muro(-6.40f,v0,3.17f,6.22f);
        Muro(v1,6.39f,3.17f,6.22f);
        Muro(v0,v1,3.17f,antepecho);
        Muro(v0,v1,dintel,6.22f);

        g.Caja(C.Piedra,ventana,antepecho,z,2.74f,.13f,.79f,true);
        g.Caja(C.Piedra,ventana,dintel,z,2.76f,.14f,.61f,true);
        g.Caja(C.Piedra,puerta,.165f,z,2.36f,.13f,.68f,true);
        g.Caja(C.Madera,puerta,altoPuerta,z,2.36f,.13f,.52f,true);
        foreach(int extremo in new[] {-1,1})
        {
            float x=ventana+extremo*(anchoVentana*.5f-.048f);
            g.Caja(C.Carbon,x,4.55f,z,.095f,2.17f,.52f,true);
            float hoja=x+extremo*.09f, exterior=z+lado*.62f;
            foreach(int canto in new[] {-1,1})
            {
                g.Caja(C.Carbon,hoja,4.55f+canto*.976f,exterior,.088f,.081f,.73f,true);
                g.Caja(C.Carbon,hoja,4.55f,exterior+canto*.327f,.083f,2.01f,.082f,true);
            }
            g.Caja(C.AceroVerde,hoja,4.64f,exterior,.053f,.071f,.65f);
            g.Caja(C.AceroVerde,hoja,4.55f,exterior,.036f,1.87f,.035f);
            float jamb=puerta+extremo*(anchoPuerta*.5f-.051f);
            g.Caja(C.Madera,jamb,1.47f,z,.104f,2.55f,.51f,true);
            g.Caja(C.AceroVerde,jamb+extremo*.04f,1.46f,z+lado*.55f,.083f,2.45f,.67f,true);
            g.Caja(C.Luz,hoja-extremo*.05f,4.24f,exterior+lado*.35f,.036f,.14f,.039f);
        }

        void Muro(float x0,float x1,float y0,float y1) =>
            g.Caja(C.Ladrillo,(x0+x1)*.5f,(y0+y1)*.5f,z,x1-x0,y1-y0,.465f,true);
    }

    static void CristalLoft(GeometriaCalle g,float x,float y,float z,float w,float h)
    {
        g.Caja(C.Piedra,x,y-h*.51f,z,w+.14f,.126f,.42f);
        g.Caja(C.Carbon,x,y,z,w,h,.12f);
        g.Caja(C.Vidrio,x,y,z-.084f,w-.16f,h-.14f,.048f);
        g.Caja(C.Carbon,x,y,z-.122f,.064f,h-.09f,.055f);
        g.Caja(C.Carbon,x,y+.31f,z-.122f,w-.09f,.060f,.055f);
    }

    static void PlantaLoft(GeometriaCalle g,float x,float y,float z,float radio)
    {
        g.Prisma(C.Terracota,new Vector3(x,y+radio*.35f,z),radio*.55f,radio*.70f,7,radio*.70f);
        for(int i=0;i<5;i++)
        {
            float a=i*2.40f;
            var origen=new Vector3(x,y+radio*.56f,z);
            var hoja=new Vector3(x+Mathf.Sin(a)*radio*.53f,y+radio*(1.29f+i*.21f),z+Mathf.Cos(a)*radio*.53f);
            g.Barra(C.Hoja,origen,hoja,radio*.15f,radio*.12f);
            g.Prisma(i%2==0?C.Hoja:C.ToldoVerde,hoja,radio*.32f,radio*.34f,6,radio*.16f);
        }
    }

    static void CuadroLoft(GeometriaCalle g,float x,float y,float z,C color)
    {
        g.Caja(C.Madera,x,y,z,.082f,.88f,.98f);
        g.Caja(C.Crema,x+.052f,y,z,.027f,.73f,.83f);
        g.Caja(color,x+.070f,y+.02f,z,.017f,.29f,.56f);
        g.Caja(C.Piedra,x+.081f,y-.15f,z-.08f,.019f,.12f,.38f);
    }

    internal static void Mercado(GeometriaCalle g,Action<string,Vector3,float,float> rotulo,Action<float,float,float> arbol)
    {
        g.Caja(C.Hoja,13.8f,.082f,25.9f,8.8f,.046f,23.0f);
        g.Caja(C.Piedra,11.53f,.11f,25.9f,1.32f,.048f,23.0f);
        for(int i=0;i<4;i++)
        {
            float z=16.95f+i*6.0f;
            ArquitecturaNY.Puesto(g,9.10f,z,i%2==0?C.ToldoVerde:C.ToldoAzul);
            ArquitecturaNY.Jardinera(g,13.35f,z,2.1f,1.3f);
            arbol(16.85f,z-.39f,.77f);
        }
        for(int n=0;n<5;n++)
        {
            float z=16.95f+n*4.32f;
            g.Caja(C.Piedra,18.33f,.175f,z,1.23f,.16f,1.12f);
            g.Caja(C.Madera,18.31f,.281f,z,1.08f,.06f,1.0f);
            g.Caja(C.Carbon,18.33f,.75f,z,.068f,.95f,.068f);
            g.Caja(n%2==0?C.ToldoAzul:C.Rojo,18.33f,1.21f,z,.74f,.058f,.91f);
        }
        ArquitecturaNY.Banco(g,19.65f,32.10f,1);
        ArquitecturaNY.Banco(g,19.65f,25.30f,1);
        ArquitecturaNY.Jardinera(g,20.75f,22.17f,5.1f,1.27f);
        ArquitecturaNY.Jardinera(g,20.75f,31.89f,5.1f,1.27f);
        ArquitecturaNY.Banco(g,11.8f,37.9f,1);
        g.Caja(C.Carbon,8.86f,2.74f,11.15f,3.05f,.40f,.10f);
        foreach(float x in new[] {7.49f,10.23f})
            g.Caja(C.AceroVerde,x,1.43f,11.203f,.11f,2.75f,.14f);
        rotulo("NEIGHBORHOOD MARKET",new Vector3(8.86f,2.74f,11.088f),0,.185f);
        const float puestoZ=35.9f, extremo=7.04f, alturaCuerda=5.04f;
        g.Caja(C.AceroVerde,extremo,2.58f,puestoZ,.118f,4.99f,.116f);
        g.Caja(C.AceroVerde,-extremo,2.58f,puestoZ,.118f,4.99f,.116f);
        for(int i=0;i<16;i++)
        {
            float desde=Mathf.Lerp(-extremo,extremo,i/16f),hasta=Mathf.Lerp(-extremo,extremo,(i+1)/16f);
            float Alt(float x)=>alturaCuerda-.36f*(1f-x*x/(extremo*extremo));
            g.Barra(C.Carbon,new Vector3(desde,Alt(desde),puestoZ),new Vector3(hasta,Alt(hasta),puestoZ),.021f,.020f);
            float x=(desde+hasta)*.5f;
            g.Caja(i%2==0?C.ToldoAzul:C.Crema,x,Alt(x)-.096f,puestoZ,.33f,.19f,.042f);
        }
        ArquitecturaNY.Puesto(g,-8.32f,56.9f,C.Rojo);
        ArquitecturaNY.Jardinera(g,5.59f,64.90f,3.8f,1.11f);
        arbol(5.59f,64.9f,.74f);
        g.Colision(new Vector3(5.49f,1.05f,64.9f),new Vector3(.35f,2.0f,.42f));
        g.Colision(new Vector3(5.09f,2.79f,65.12f),new Vector3(1.55f,1.57f,1.47f));
    }
}
