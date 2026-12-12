using UnityEngine;
using C = AcabadoCalle;

internal static class ArquitecturaNY
{
    internal static float[] CebrasPrincipales(float longitud,DistritoNY tipo) => tipo switch
    {
        DistritoNY.Lofts => new[] {5.75f,16.3f,82.65f},
        DistritoNY.Elevado => new[] {5.75f,longitud-5.35f},
        _ => new[] {5.75f,39.2f,49.0f,82.65f}
    };

    internal static void Calles(GeometriaCalle g,float longitud,DistritoNY tipo,LuzDeCalle luzDeCalle)
    {
        bool patioInterior=tipo==DistritoNY.Lofts;
        bool viaHundida=tipo==DistritoNY.Elevado;
        if(!viaHundida)
        {
            if(patioInterior)
            {
                g.Caja(C.Asfalto,0,-.045f,9.15f,12.6f,.154f,18.3f);
                g.Caja(C.Asfalto,0,-.045f,74.62f,12.6f,.154f,26.76f);
            }
            else g.Caja(C.Asfalto,0,-.045f,longitud*.5f,12.6f,.154f,longitud);
        }
        else
        {
            g.Caja(C.Asfalto,0,-.045f,4.50f,12.60f,.154f,9f);
            g.Caja(C.Asfalto,0,-.045f,longitud-3f,12.60f,.154f,6f);
            for(int lado=-1;lado<=1;lado+=2)
            {
                g.Caja(C.Asfalto,lado*5.05f,-.045f,(longitud+3f)*.5f,2.50f,.154f,longitud-15f);
            }
        }
        foreach (int lado in new[] {-1,1})
        {
            g.Caja(C.Asfalto,lado*39.5f,-.046f,longitud*.5f,8.4f,.148f,longitud);
            g.Caja(C.Asfalto,lado*70.0f,-.046f,longitud*.5f,7.4f,.148f,longitud);
            for (int tramo = 0; tramo < Mathf.RoundToInt(longitud/44f); tramo++)
            {
                float centro=22+tramo*44f;
                bool cruzaLoft=patioInterior && tramo==0;
                if(cruzaLoft)
                {
                    Acera(4.6f,18.3f,true);
                    Acera(26.9f,39.4f,true);
                }
                else Acera(centro-17.4f,centro+17.4f,false);

                for (int n=0;n<10;n++)
                {
                    float z=centro-15.5f+n*3.4f;
                    if(cruzaLoft && z>18.3f && z<26.9f) continue;
                    g.Caja(C.Junta,lado*7.53f,.071f,z,2.4f,.006f,.025f);
                }

                void Acera(float desde,float hasta,bool esquina)
                {
                    float medio=(desde+hasta)*.5f, largo=hasta-desde;
                    g.Caja(C.Acera,lado*20.8f,-.026f,medio,29f,.19f,largo);
                    g.Caja(C.Acera,lado*55.0f,-.026f,medio,22.6f,.19f,largo);
                    g.Caja(C.Acera,lado*89.0f,-.031f,medio,30.5f,.19f,largo);
                    g.Caja(C.Bordillo,lado*6.38f,.069f,medio,.23f,.16f,largo-.22f);
                    g.Caja(C.Bordillo,lado*35.2f,.069f,medio,.20f,.16f,largo-.22f);
                    g.Caja(C.Junta,lado*7.61f,.0705f,medio,.032f,.009f,largo-.10f);
                    if(!esquina) return;
                    float z=desde>20?desde+.09f:hasta-.09f;
                    g.Caja(C.Bordillo,lado*20.89f,.068f,z,28.92f,.165f,.215f);
                    g.Caja(C.Bordillo,lado*55.0f,.068f,z,22.50f,.165f,.215f);
                }

                for (int n=0;n<4;n++)
                {
                    float z=centro-13.2f+n*8.6f;
                    if(!viaHundida && !patioInterior)
                    {
                        g.Caja(C.Freno,lado*.118f,.041f,z,.078f,.012f,8.58f);
                        g.Caja(C.Blanca,lado*2.965f,.041f,z,.065f,.012f,4.52f);
                    }
                    g.Caja(C.Blanca,lado*39.48f,.039f,z,.075f,.010f,4.44f);
                }
            }

            // Las calles transversales continúan más allá de ambos bloques.
            int cruces=Mathf.RoundToInt(longitud/44f);
            for (int cruce=0;cruce<=cruces;cruce++)
            {
                bool intermedio=cruce>0&&cruce<cruces;
                float z=intermedio?cruce*44f:cruce==0?2.30f:longitud-2.30f;
                float ancho=intermedio?9.2f:4.6f;
                if(patioInterior && z==44f) continue;
                foreach(var (a,b) in new[] {(6.30f,35.30f),(43.70f,66.30f),(73.70f,116.5f)})
                    g.Caja(C.Asfalto,lado*(a+b)*.5f,-.046f,z,b-a,.148f,ancho);
                for (int n=0;n<6;n++)
                    g.Caja(C.Blanca,lado*(10.42f+n*.57f),.0375f,z,.28f,.009f,Mathf.Min(ancho-.52f,3.8f));
            }

            if(viaHundida)
            {
                Farola(g,lado*6.88f,99.60f,lado,luzDeCalle);
                Farola(g,lado*6.88f,121.47f,lado,luzDeCalle);
                BocaIncendios(g,lado*7.34f,93.08f);
                Sumidero(g,lado*6.13f,105.15f);
            }
            foreach (float z in new[] {11.7f,30.6f,55.6f,77.5f})
                Farola(g,lado*6.88f,z,lado,luzDeCalle);
            foreach (float z in new[] {5.8f,39.2f,49.0f,82.65f})
                BocaIncendios(g,lado*7.34f,z);

            Sumidero(g,lado*6.13f,12.1f);
            Sumidero(g,lado*6.13f,57.0f);
        }

        if(patioInterior) CruceEnT(g);
        foreach(float z in CebrasPrincipales(longitud,tipo))
        {
            int bandas=patioInterior&&z==16.3f?6:8;
            float ancho=bandas==6?.96f:.70f;
            for(int n=-bandas;n<=bandas;n++)
                g.Caja(C.Blanca,n*ancho,.043f,z,.405f,.009f,1.58f);
        }

        if(viaHundida)
        {
            Semaforo(g,-7.12f,longitud-9.82f);
            Semaforo(g,7.12f,longitud-5.22f);
        }
        else if(!patioInterior)
        {
            Semaforo(g,-7.12f,39.1f);
            Semaforo(g,7.12f,49.1f);
        }
        foreach (float z in new[] {22.4f,63.4f})
        {
            if(viaHundida) continue;
            g.Prisma(C.Junta,new Vector3(-1.91f,.036f,z),.33f,.012f,12);
            g.Prisma(C.Asfalto,new Vector3(-1.91f,.045f,z),.242f,.009f,12);
        }
    }

    static void CruceEnT(GeometriaCalle g)
    {
        const float z=22.60f;
        g.Caja(C.Asfalto,0,-.045f,z,12.6f,.154f,8.60f);
        foreach(int lado in new[] {-1,1})
        foreach(var (a,b) in new[] {(6.30f,35.30f),(43.70f,66.30f),(73.70f,116.5f)})
            g.Caja(C.Asfalto,lado*(a+b)*.5f,-.046f,z,b-a,.148f,8.60f);
        g.Caja(C.Acera,0,.063f,28.14f,12.62f,.112f,2.48f);
        g.Caja(C.Bordillo,0,.083f,26.995f,12.61f,.158f,.21f);
        for(int x=-5;x<=5;x++)
        {
            g.Caja(C.Junta,x*1.09f,.124f,28.14f,.027f,.009f,2.20f);
        }
        for(int lado=-1;lado<=1;lado+=2)
        {
            for(int i=0;i<8;i++)
                g.Caja(C.Blanca,lado*(2.03f+i*.54f),.042f,15.28f,.51f,.009f,.087f);
            g.Caja(C.Blanca,lado*8.15f,.044f,z,.13f,.010f,7.94f);
            g.Caja(C.Freno,lado*19.5f,.039f,z-.081f,21.5f,.007f,.070f);
            g.Caja(C.Freno,lado*19.5f,.039f,z+.081f,21.5f,.007f,.070f);
            for(int i=0;i<5;i++)
                g.Caja(C.Blanca,lado*7.34f,.040f,z+(i-2)*1.25f,1.55f,.008f,.50f);

            Giro(lado,12.59f);
            Semaforo(g,lado*7.49f,27.77f,true);

        }

        void Giro(int lado,float zz)
        {
            float x=lado*2.03f;
            g.Caja(C.Blanca,x,.047f,zz,.143f,.012f,1.77f);
            g.Caja(C.Blanca,x+lado*.42f,.048f,zz+.844f,.89f,.012f,.167f);
            Vector3 a=new Vector3(x+lado*.79f,.056f,zz+.502f);
            Vector3 b=new Vector3(x+lado*.79f,.056f,zz+1.178f);
            Vector3 c=new Vector3(x+lado*1.46f,.056f,zz+.841f);
            g.TrianguloHorizontal(C.Blanca,a,b,c);
        }
    }

    internal static void FachadaCruceLoft(GeometriaCalle g,int lado)
    {
        const float cara=29.50f, profundidad=9.6f;
        float x=lado*8.01f;
        g.Caja(C.Ladrillo,x,5.63f,cara+profundidad*.5f,3.26f,11.26f,profundidad);
        g.Caja(C.Piedra,x,2.28f,cara-.114f,3.66f,.17f,.25f);
        g.Caja(C.Carbon,x,11.16f,cara+profundidad*.5f,3.67f,.18f,profundidad+.31f);
        g.Caja(C.Piedra,x,10.74f,cara-.171f,3.70f,.105f,.34f);
        g.Caja(C.Carbon,x,1.32f,cara-.061f,2.41f,2.13f,.135f);
        g.Caja(C.CristalClaro,x,1.32f,cara-.136f,2.19f,1.94f,.053f);
        g.Caja(C.Carbon,x,1.34f,cara-.181f,.062f,1.95f,.054f);
        for(int i=0;i<3;i++)
            VentanaZ(g,x,4.05f+i*2.45f,cara,-1,1.9f,1.78f,true);
    }
    internal static void FondoDePlaza(GeometriaCalle g,float z,float y,C pared)
    {
        const float x=26.10f, frente=21.95f, largo=15.5f;
        g.Caja(pared,x,y*.5f,z,8.30f,y,largo);
        g.Caja(C.Carbon,x,y+.035f,z,8.53f,.16f,largo+.22f);
        g.Caja(C.Piedra,frente-.035f,3.10f,z,.17f,.22f,largo);
        for(int vano=-2;vano<=2;vano++)
        {
            float zz=z+vano*2.68f;
            Escaparate(g,frente,1,zz,2.66f,vano%2==0,C.ToldoVerde,false);
            for(float planta=4.41f;planta<y-1f;planta+=2.50f)
                VentanaX(g,frente,1,planta,zz,1.87f,1.65f,true,(vano+2)%4==0);
        }
    }

    internal static void FondoUrbano(GeometriaCalle g,int lado,float x,float z,float y,C pared,float largo)
    {
        const float ancho=15.31f;
        g.Caja(pared,x,y*.5f,z,ancho,y,largo);
        g.Caja(C.Carbon,x,y+.027f,z,ancho+.24f,.17f,largo+.24f);
        g.Caja(C.Carbon,x+lado*3.1f,y+.94f,z+3.05f,2.45f,1.72f,2.98f);
        g.Caja(C.Piedra,x,y-.34f,z,ancho+.30f,.14f,largo+.31f);
        int vanos=Mathf.FloorToInt(largo/2.65f);
        for(int nivel=1;nivel<y/2.75f;nivel++)
        {
            float piso=nivel*2.75f;
            for(int vano=0;vano<vanos;vano++)
                g.Caja(vano%4==0&&nivel%3==0?C.CristalClaro:C.Vidrio,x-lado*7.674f,piso,
                    z+(vano-(vanos-1)*.5f)*2.65f,.064f,1.44f,1.50f);
            for(int col=-2;col<=2;col++)
            for(int frente=-1;frente<=1;frente+=2)
                g.Caja(C.Vidrio,x+col*2.53f,piso,z+frente*(largo*.5f+.026f),1.45f,1.41f,.063f);
        }
    }
    internal static void Fachada(GeometriaCalle g,int lado,float parcela,float longitud,float altura,C pared,
        C tintaToldo,bool loft,bool escaparate,bool incendios,bool deposito,float calle=9.65f)
    {
        const float fondo=15.9f;
        float frente = lado*calle, centro=lado*(calle+fondo*.5f);
        float fondoVisible = centro + lado*(fondo*.5f);
        g.Caja(pared,centro,altura*.5f,parcela,fondo,altura,longitud);
        g.Caja(C.Piedra,centro,.37f,parcela,fondo+.13f,.61f,longitud+.06f);
        g.Caja(C.Piedra,centro,3.36f,parcela,fondo+.23f,.17f,longitud+.14f);
        g.Caja(C.Carbon,centro,altura-.17f,parcela,fondo+.45f,.34f,longitud+.46f);
        g.Caja(C.Piedra,centro,altura-.44f,parcela,fondo+.27f,.10f,longitud+.24f);
        g.Caja(C.Piedra,centro,altura+.02f,parcela,fondo+.54f,.115f,longitud+.53f);
        g.Caja(C.Carbon,centro,altura+.059f,parcela,fondo-.20f,.055f,longitud-.20f);

        int n = Mathf.Max(3,Mathf.FloorToInt(longitud/(loft ? 2.67f : 2.40f)));
        float inter = (longitud-.82f)/n;
        for (int vano=0;vano<n;vano++)
        {
            float z = parcela+(vano-(n-1)*.5f)*inter;
            float ancho = inter*(loft?.79f:.65f);
            float alto = loft?1.99f:1.55f;
            for (int planta=0;4.77f+planta*2.65f < altura-1.10f;planta++)
            {
                float y = 4.77f+planta*2.65f;
                bool encendida = (planta*3+vano*5+(lado>0?4:0)+n)%19 == 3 && planta<7;
                VentanaX(g,frente,lado,y,z,ancho,alto,loft,encendida);
                if (planta<4 && vano%2==0)
                    VentanaX(g,fondoVisible,-lado,y,z,ancho*.80f,alto*.90f,loft,false);
            }

            if (escaparate)
            {
                Escaparate(g,frente,lado,z,inter,vano%3 == 1,tintaToldo,loft);
            }
            else
            {
                VentanaX(g,frente,lado,1.66f,z,ancho*1.07f,2.06f,loft,vano%4==0);
                if (vano==n/2)
                {
                    g.Caja(C.Piedra,frente-lado*.24f,.16f,z,.48f,.20f,1.36f);
                    g.Caja(C.Carbon,frente-lado*.036f,1.28f,z,.082f,2.31f,1.21f);
                    g.Caja(C.Madera,frente-lado*.086f,1.23f,z,.106f,2.13f,1.05f);
                    g.Caja(C.AceroClaro,frente-lado*.151f,1.05f,z-.33f,.024f,.15f,.085f);
                }
            }
        }

        for (int ala=0;ala<2;ala++)
        {
            int direccion = ala==0?-1:1;
            float cara=parcela+direccion*longitud*.5f;
            if (longitud<8) continue;
            for (float x=calle+1.6f;x<calle+fondo-.65f;x+=2.72f)
            for (float y=4.83f;y<altura-1.2f;y+=2.65f)
                VentanaZ(g,lado*x,y,cara,direccion,loft?1.54f:1.21f,loft?1.94f:1.52f,loft);
            g.Caja(C.Piedra,centro,3.33f,cara+direccion*.06f,fondo,.14f,.22f);
        }

        for (int i=0;i<2;i++)
            g.Caja(C.Carbon,centro+lado*(2.5f+i*2.3f),altura+.50f,parcela-3.1f+i*1.0f,1.4f,.85f,1.82f);

        if (deposito) Deposito(g,centro+lado*3.1f,altura+.12f,parcela+longitud*.22f);
        if (incendios) Escalera(g,frente,lado,parcela+longitud*.16f,altura);
    }

    static void Escaparate(GeometriaCalle g,float frente,int lado,float z,float ancho,bool puerta,C toldo,bool loft)
    {
        g.Caja(C.Carbon,frente-lado*.082f,1.60f,z,.20f,2.51f,ancho*.90f);
        g.Caja(puerta ? C.Vidrio : C.CristalClaro,frente-lado*.191f,1.65f,z,.040f,2.22f,ancho*.78f);
        g.Caja(C.Madera,frente-lado*.225f,.56f,z,.084f,.43f,ancho*.82f);
        for (int linea=-1;linea<=1;linea++)
            g.Caja(C.Carbon,frente-lado*.230f,1.69f,z+linea*ancho*.41f,.105f,2.19f,.069f);
        g.Caja(C.Carbon,frente-lado*.236f,2.24f,z,.072f,.071f,ancho*.86f);
        g.Caja(C.Luz,frente-lado*.222f,2.55f,z,.016f,.17f,ancho*.65f);
        if (loft || puerta) return;
        for (int f=0;f<7;f++)
        {
            float zz=z+(f-3)*ancho*.124f;
            g.Barra(f%2==0?toldo:C.Crema,new Vector3(frente-lado*.24f,2.97f,zz),
                new Vector3(frente-lado*1.16f,2.735f,zz),ancho*.128f,.075f);
            g.Caja(f%2==0?toldo:C.Crema,frente-lado*1.16f,2.683f,zz,.07f,.13f,ancho*.128f);
        }
    }

    static void VentanaX(GeometriaCalle g,float x,int lado,float y,float z,float a,float h,bool loft,bool calida)
    {
        g.Caja(C.Carbon,x-lado*.04f,y,z,.105f,h+.065f,a+.06f);
        g.Caja(calida?C.Luz:C.Vidrio,x-lado*.101f,y,z,.052f,h-.09f,a-.095f);
        if(calida)
            g.VentanaIluminada(new Vector3(x-lado*.141f,y,z),Vector3.left*lado,a,h);
        g.Caja(C.Piedra,x-lado*.112f,y-h*.51f,z,.225f,.11f,a+.24f);
        if (loft) g.Caja(C.Piedra,x-lado*.063f,y+h*.518f,z,.145f,.12f,a+.21f);
        g.Caja(C.Carbon,x-lado*.135f,y,z,.075f,h,.054f);
        if (loft)
        {
            g.Caja(C.Carbon,x-lado*.135f,y+.20f,z,.075f,.064f,a);
            g.Caja(C.Carbon,x-lado*.135f,y-.41f,z,.073f,.048f,a);
        }
    }

    static void VentanaZ(GeometriaCalle g,float x,float y,float z,int lado,float a,float h,bool loft)
    {
        g.Caja(C.Carbon,x,y,z+lado*.032f,a+.10f,h+.05f,.091f);
        g.Caja(C.Vidrio,x,y,z+lado*.085f,a-.08f,h-.08f,.041f);
        g.Caja(C.Piedra,x,y-h*.51f,z+lado*.107f,a+.20f,.11f,.22f);
        g.Caja(C.Carbon,x,y,z+lado*.118f,.052f,h,.043f);
        if (loft) g.Caja(C.Carbon,x,y+.18f,z+lado*.119f,a,.065f,.042f);
    }

    static void Escalera(GeometriaCalle g,float frente,int lado,float z,float altura)
    {
        float x = frente-lado*.85f;
        for (int piso=0;piso<4;piso++)
        {
            float y=4.02f+piso*2.65f;
            if (y+1.05f>altura) break;
            g.Caja(C.Carbon,x,y,z,1.30f,.11f,3.05f);
            g.Caja(C.Carbon,x-lado*.64f,y+.77f,z,.062f,.068f,3.11f);
            for (int n=0;n<7;n++)
                g.Caja(C.Carbon,x-lado*.64f,y+.38f,z-1.48f+n*.49f,.043f,.76f,.043f);
            for (int extremo=-1;extremo<=1;extremo+=2)
            {
                g.Caja(C.Carbon,x,y+.77f,z+extremo*1.50f,1.26f,.052f,.052f);
                g.Barra(C.Carbon,new Vector3(frente-lado*.02f,y-.70f,z+extremo*1.19f),
                    new Vector3(x-lado*.57f,y-.07f,z+extremo*1.19f),.069f,.069f);
            }
            if (y+3.46f>altura || piso==3) continue;
            int rumbo=piso%2==0?1:-1;
            Vector3 a=new Vector3(x-lado*.40f,y+.10f,z-rumbo*1.40f);
            Vector3 b=new Vector3(x-lado*.40f,y+2.67f,z+rumbo*1.40f);
            g.Barra(C.Carbon,a,b,.30f,.074f);
            g.Barra(C.Carbon,a+Vector3.up*.71f,b+Vector3.up*.71f,.047f,.047f);
            for(int paso=0;paso<9;paso++)
            {
                Vector3 p=Vector3.Lerp(a,b,paso/9f);
                g.Caja(C.Carbon,p.x,p.y,p.z,.49f,.043f,.19f);
            }
        }
        for (int r=0;r<2;r++)
            g.Caja(C.Carbon,x-lado*.55f,2.42f,z-.38f+r*.49f,.069f,3.12f,.064f);
        for (int r=0;r<8;r++)
            g.Caja(C.Carbon,x-lado*.55f,1.08f+r*.385f,z-.135f,.062f,.045f,.55f);
    }

    static void Deposito(GeometriaCalle g,float x,float y,float z)
    {
        for(int lado=-1;lado<=1;lado+=2)
        for(int esquina=-1;esquina<=1;esquina+=2)
            g.Caja(C.Carbon,x+lado*.74f,y+.66f,z+esquina*.74f,.098f,1.32f,.098f);
        g.Prisma(C.Madera,new Vector3(x,y+2.18f,z),1.17f,1.86f,12);
        for(int n=0;n<4;n++)
            g.Prisma(C.Carbon,new Vector3(x,y+1.40f+n*.47f,z),1.190f,.044f,12);
        g.Prisma(C.Carbon,new Vector3(x,y+3.27f,z),1.24f,.39f,12,.21f);
    }

    internal static void Jardinera(GeometriaCalle g,float x,float z,float largo,float ancho)
    {
        g.Caja(C.Carbon,x,.135f,z,ancho-.11f,.125f,largo-.10f);
        g.Caja(C.Piedra,x,.298f,z,ancho,.32f,largo);
        g.Caja(C.Madera,x,.465f,z,ancho+.09f,.086f,largo+.07f);
        g.Caja(C.Tierra,x,.513f,z,ancho-.22f,.025f,largo-.20f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            g.Caja(C.AceroVerde,x+lado*ancho*.5f,.305f,z,.025f,.062f,largo-.10f);
            for(int i=1;i<Mathf.CeilToInt(largo/.24f);i++)
            {
                float zz=z-largo*.5f+i*.24f;
                g.Caja(C.Junta,x+lado*ancho*.501f,.31f,zz,.025f,.25f,.025f);
            }
        }
        for(int i=0;i<Mathf.Max(5,Mathf.CeilToInt(largo*3.1f));i++)
        {
            float zz=z+Mathf.Repeat(i*.386f,largo-.27f)-(largo-.27f)*.5f;
            float xx=x+Mathf.Sin(i*2.54f)*ancho*.25f;
            float tallo=.22f+.055f*(i%4);
            var raiz=new Vector3(xx,.52f,zz);
            var punta=raiz+new Vector3(.04f*Mathf.Cos(i),tallo,.04f*Mathf.Sin(i));
            g.Barra(C.Hoja,raiz,punta,.024f,.025f);
            for(int l=-1;l<=1;l+=2)
            {
                var n=Vector3.Lerp(raiz,punta,.40f+(l>0?.19f:0));
                var p=n+new Vector3(l*.134f,.064f,.023f*l);
                g.Faceta(i%2==0?C.Hoja:C.HojaClara,n+Vector3.forward*.05f,p,n-Vector3.forward*.033f);
                g.Faceta(C.Hoja,n-Vector3.forward*.033f,p,n+Vector3.forward*.05f);
            }
            if(i%4==3) continue;
            C color=i%3==0?C.FlorMalva:i%3==1?C.Crema:C.Oxido;
            for(int k=0;k<5;k++)
            {
                float a=k*2f*Mathf.PI/5f;
                g.Prisma(color,punta+new Vector3(Mathf.Cos(a)*.045f,.021f,Mathf.Sin(a)*.045f),.048f,.025f,5,.029f);
            }
            g.Prisma(C.Amarillo,punta+Vector3.up*.034f,.028f,.018f,6);
        }
    }

    internal static void Banco(GeometriaCalle g,float x,float z,int lado)
    {
        for(int i=-1;i<=1;i+=2)
        {
            g.Caja(C.Carbon,x,.26f,z+i*.70f,.49f,.37f,.062f);
            g.Caja(C.Carbon,x+lado*.22f,.58f,z+i*.70f,.061f,.65f,.067f);
        }
        for(int i=0;i<3;i++)
        {
            g.Caja(C.Madera,x+i*.127f-.126f,.45f,z,.114f,.07f,1.69f);
            g.Caja(C.Madera,x+lado*.247f,.63f+i*.12f,z,.071f,.10f,1.69f);
        }
    }

    internal static void Puesto(GeometriaCalle g,float x,float z,C toldo)
    {
        g.Caja(C.Madera,x,.55f,z,1.42f,.92f,2.30f,true);
        g.Caja(C.Crema,x,1.03f,z,1.61f,.11f,2.43f);
        for(int a=-1;a<=1;a+=2)
        for(int b=-1;b<=1;b+=2)
            g.Caja(C.Carbon,x+a*.64f,1.66f,z+b*1.06f,.068f,1.23f,.067f);
        for(int n=0;n<8;n++)
            g.Caja(n%2==0?toldo:C.Crema,x,2.27f,z+(n-3.5f)*.345f,1.83f,.135f,.347f);
        g.Colision(new Vector3(x,2.27f,z),new Vector3(1.83f,.135f,2.76f));
        for(int n=0;n<4;n++)
            g.Caja(n%2==0?C.Rojo:C.Hoja,x+(n%2==0?.23f:-.25f),1.13f,z+(n-1.5f)*.44f,.24f,.15f,.35f);
    }

    static void Sumidero(GeometriaCalle g,float x,float z)
    {
        g.Caja(C.Carbon,x,.037f,z,.23f,.010f,.65f);
        for(int n=0;n<7;n++)
            g.Caja(C.AceroClaro,x,.046f,z+(n-3)*.081f,.192f,.011f,.023f);
    }

    internal static void BocaIncendios(GeometriaCalle g,float x,float z)
    {
        g.Prisma(C.Rojo,new Vector3(x,.37f,z),.120f,.55f,8);
        g.Prisma(C.Rojo,new Vector3(x,.665f,z),.147f,.10f,8,.077f);
        g.Prisma(C.Rojo,new Vector3(x,.42f,z),.091f,.345f,8,-1,Quaternion.Euler(0,0,90));
        g.Prisma(C.Carbon,new Vector3(x,.14f,z),.147f,.075f,8);
    }

    internal static void Farola(GeometriaCalle g,float x,float z,int lado,LuzDeCalle luzDeCalle)
    {
        g.Prisma(C.Carbon,new Vector3(x,2.11f,z),.057f,4.0f,6,.037f);
        g.Caja(C.Carbon,x,.207f,z,.23f,.295f,.25f);
        g.Barra(C.Carbon,new Vector3(x,4.02f,z),new Vector3(x-lado*.88f,4.21f,z),.078f,.072f);
        g.Caja(C.Carbon,x-lado*1.02f,4.21f,z,.38f,.092f,.26f);
        g.Caja(C.Luz,x-lado*1.02f,4.152f,z,.30f,.035f,.20f);
        luzDeCalle.FarolaDeCalle(g.Raiz,new Vector3(x-lado*1.02f,4.128f,z),new Vector3(x-lado*1.31f,.053f,z));
    }

    internal static void Semaforo(GeometriaCalle g,float x,float z,bool brazoCorto=false)
    {
        int lado=x>0?1:-1;
        g.Caja(C.AceroClaro,x,2.72f,z,.103f,5.30f,.105f);
        g.Barra(C.AceroClaro,new Vector3(x,5.18f,z),new Vector3(x-lado*(brazoCorto?1.50f:3.45f),5.39f,z),.078f,.106f);
        for (int n=0;n<2;n++)
        {
            float a=x-lado*(brazoCorto?.48f+n*.89f:1.12f+n*2.22f);
            g.Caja(C.Amarillo,a,4.96f,z,.29f,.76f,.24f);
            for(int luz=0;luz<3;luz++)
            {
                float y=5.21f-luz*.23f;
                g.Caja(C.Carbon,a,y,z-.15f,.236f,.171f,.081f);
                g.Prisma(C.Carbon,new Vector3(a,y,z-.201f),.059f,.01f,8,-1,Quaternion.Euler(90,0,0));
            }
        }
    }
}
