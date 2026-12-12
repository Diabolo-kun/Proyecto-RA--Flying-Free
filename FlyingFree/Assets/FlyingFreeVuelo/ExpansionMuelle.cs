using UnityEngine;
using C = AcabadoCalle;

internal sealed partial class ExpansionNY
{
    void Muelle(GeometriaCalle g)
    {
        Entrada(g,0,9);
        g.Caja(C.Pavimento,-14f,-.176f,LargoMuelle*.5f,28f,.385f,LargoMuelle,true);
        FrenteCostero(g,new[] {(0f,34f),(5.5f,34f),(11.3f,28.65f),(12f,28f),(14.6f,25.17f),
            (20.5f,18.75f),(31.5f,9.24f),(70.5f,9.24f),(80.5f,11.8f),(93f,17.1f),(104f,22f)},
            .019f,11.3f,14.6f);
        MuellesSecundarios(g);
        for(int i=0;i<37;i++)
        {
            float zz=2.2f+(i*29%101);
            float x=26+(i*13%65);
            if(x<35f&&zz<27f) continue;
            float ancho=1.42f+i%7*.65f;
            g.TrianguloHorizontal(i%7==0?C.Espuma:C.Agua,new Vector3(x,-.234f,zz),
                new Vector3(x+ancho,-.234f,zz+.05f),new Vector3(x+ancho*.58f,-.234f,zz+.19f));
        }

        for(int i=0;i<4;i++)
        {
            float z=14.75f+i*20.8f;
            Nave(g,-14.5f,z,12.25f,19.1f,9.55f+i%2*.48f,true);
            g.Caja(C.Madera,-7.51f,.28f,z-6.64f,.9f,.46f,1.37f);
            g.Caja(C.Madera,-7.70f,.58f,z-6.85f,.73f,.55f,.81f,true);
            for(int j=0;j<3;j++)
            {
                g.Caja(C.Madera,-7.43f,.14f+j*.106f,z+4.83f,1.21f,.081f,1.47f);
                g.Caja(C.Carbon,-7.55f,.087f,z+4.83f,1.04f,.071f,1.27f);
            }
            g.Caja(i%2==0?C.VerdeTaller:C.AceroClaro,-7.69f,.67f,z+4.86f,.75f,.91f,1.2f,true);
            g.Caja(C.Carbon,-7.69f,1.14f,z+4.86f,.78f,.094f,1.23f);
            g.Caja(C.VerdeTaller,-7.83f,3.54f,z+3.12f,1.07f,.136f,2.50f);
            g.Barra(C.Carbon,new Vector3(-8.26f,3.83f,z+2.10f),new Vector3(-7.31f,3.53f,z+2.10f),.055f,.051f);
            g.Barra(C.Carbon,new Vector3(-8.26f,3.83f,z+4.12f),new Vector3(-7.31f,3.53f,z+4.12f),.055f,.051f);
            g.Barra(C.AceroClaro,new Vector3(-8.37f,7.61f,z-8.91f),new Vector3(-8.37f,.30f,z-8.91f),.087f,.087f);
            g.Barra(C.AceroClaro,new Vector3(-8.37f,.36f,z-8.91f),new Vector3(-8.19f,.17f,z-8.91f),.088f,.088f);
        }
        for(int i=0;i<8;i++)
        {
            float z=12+i*11.05f;
            g.Prisma(C.Carbon,new Vector3(7.84f,.25f,z),.18f,.42f,8,.13f);
            g.Prisma(C.Carbon,new Vector3(7.84f,.46f,z),.23f,.12f,8,.19f);
            g.Caja(C.Piedra,7.84f,.058f,z,.48f,.076f,.44f);
            g.Caja(C.Freno,-2.16f,.049f,z,4.33f,.011f,.069f);
            if(i%2==0)
            {
                for(int vuelta=0;vuelta<3;vuelta++)
                for(int tramo=0;tramo<8;tramo++)
                {
                    float a=tramo*Mathf.PI*.25f,b=(tramo+1)*Mathf.PI*.25f,r=.17f+vuelta*.047f, y=.067f+vuelta*.033f;
                    g.Barra(C.Madera,new Vector3(7.43f+Mathf.Cos(a)*r,y,z+.59f+Mathf.Sin(a)*r),
                        new Vector3(7.43f+Mathf.Cos(b)*r,y,z+.59f+Mathf.Sin(b)*r),.035f,.032f);
                }
            }
        }
        Grua(g,21.7f,false);
        Grua(g,47f,true);
        Grua(g,81f,false);
        Contenedor(g,-3.65f,1.10f,25.9f,C.ToldoAzul,true);
        Contenedor(g,4.36f,1.10f,29.3f,C.Oxido,true);
        Contenedor(g,4.36f,3.00f,29.3f,C.VerdeTaller,true);
        Contenedor(g,-5.30f,1.10f,58.4f,C.Oxido,true);
        Contenedor(g,2.78f,1.10f,63.15f,C.ToldoAzul,true);
        Contenedor(g,5.51f,1.10f,76.65f,C.VerdeTaller,true);
        Contenedor(g,-4.58f,1.10f,85.25f,C.ToldoAzul,true);
        Franja(g,0,.059f,44.86f,7.88f,.34f,24);
        Franja(g,0,.059f,71.15f,7.88f,.34f,24);
        Placa(g,"EAST RIVER · PIER 36",-3.25f,4.39f,10.8f,4.66f,.56f,C.VerdeTaller);
        g.Caja(C.Carbon,-5.47f,2.21f,10.80f,.111f,4.42f,.104f);
        g.Caja(C.Piedra,-5.47f,.09f,10.80f,.31f,.18f,.31f);
        g.Barra(C.AceroVerde,new Vector3(-5.47f,3.87f,10.8f),
            new Vector3(-4.81f,4.20f,10.8f),.077f,.084f);

        Vector3 Carga(float t)
        {
            float paso=avanceLocal;
            float ir=Suave(paso,33f,61f);
            float alto=Suave(paso,12f,33f)-Suave(paso,61f,82f);
            return new Vector3(Mathf.Lerp(-4.81f,4.81f,ir),Mathf.Lerp(1.09f,2.66f,alto),47f);
        }
        foreach(float x in new[] {-4.81f,4.81f})
        {
            g.Caja(C.Madera,x,.055f,47f,3.55f,.101f,2.13f);
            g.Caja(C.AceroVerde,x,.090f,45.94f,3.56f,.039f,.12f);
            g.Caja(C.AceroVerde,x,.090f,48.06f,3.56f,.039f,.12f);
        }
        Pieza("Grúa · contenedor suspendido",m=>Contenedor(m,0,0,0,C.Oxido,false),Carga,
            CajaMovil(0,0,0,3.56f,2.00f,2.15f),CajaMovil(0,1.07f,0,2.87f,.21f,1.38f));
        Pieza("Grúa · carro de izado",m=>
        {
            m.Caja(C.Carbon,0,0,0,1.38f,.37f,.85f);
            m.Caja(C.Amarillo,0,-.22f,0,1.19f,.32f,.71f);
        },t=>new Vector3(Carga(t).x,7.53f,47f),
            CajaMovil(0,-.08f,0,1.43f,.64f,.89f));
        Transform aparejo=Pieza("Grúa · aparejo y cables",m=>
        {
            foreach(int lado in new[] {-1,1})
            {
                m.Barra(C.Carbon,new Vector3(lado*.37f,0,.04f),new Vector3(lado*1.12f,-.86f,.52f),.032f,.037f);
                m.Barra(C.Carbon,new Vector3(lado*.37f,0,-.04f),new Vector3(lado*1.12f,-.86f,-.52f),.032f,.037f);
            }
        },t=>new Vector3(Carga(t).x,7.31f,47f),new Bounds[8]);
        Movimiento aparejoMovil=movimientos[movimientos.Count-1];
        Articular(t=>
        {
            float altura=7.31f-Carga(t).y-1.10f;
            aparejo.localScale=new Vector3(1,altura/.86f,1);
            for(int i=0;i<aparejoMovil.cajas.Length;i++)
            {
                float lado=i<4?-1f:1f, alturaDeMuestra=(i%4+.5f)*.25f;
                aparejoMovil.cajas[i]=CajaMovil(lado*Mathf.Lerp(.37f,1.12f,alturaDeMuestra),
                    -altura*alturaDeMuestra,0,.24f,altura*.254f,Mathf.Lerp(.083f,1.08f,alturaDeMuestra));
            }
        });
        carretilla=new CruceProgramado(32f,1.59f,.14f);
        Transform vehiculo=Pieza("Carretilla · cruce de almacenes",Carretilla,
            t=>new Vector3(Mathf.Lerp(-6.0f,5.60f,IdaYVuelta(carretilla.TiempoEnMarcha(t),6.2f)),.03f,72.0f),
            CajaMovil(-.10f,.71f,0,2.25f,.89f,1.25f),CajaMovil(-.10f,1.55f,0,.95f,1.08f,1.18f),
            CajaMovil(.89f,.45f,0,1.18f,.65f,.91f));
        modelos.Persona(vehiculo,new Vector3(-.25f,.74f,0),90f,2,
            "Conductor de la carretilla",ModelosDeLaCiudad.Gesto.Conducir,escala:.69f);

        Vector3 Navegar(float tiempo)
        {
            float a=tiempo*.137f;
            return new Vector3(32+Mathf.Sin(a)*7,Mathf.Sin(a*2f)*.045f-.045f,53+Mathf.Cos(a)*28);
        }
        Transform remolcador=Pieza("Remolcador · East River",Remolcador,Navegar);
        Articular(t=>remolcador.localRotation=Quaternion.LookRotation(Navegar(t+.08f)-Navegar(t)));
        Vector3 AltaMar(float t)
        {
            float a=t*.019f+.62f;
            return new Vector3(113f+Mathf.Sin(a)*34f,-.20f+Mathf.Sin(t*.56f)*.04f,133f+Mathf.Cos(a)*83f);
        }
        Transform carguero=Pieza("Portacontenedores de alta mar",Carguero,AltaMar);
        Articular(t=>carguero.localRotation=Quaternion.LookRotation(AltaMar(t+.13f)-AltaMar(t)));

    }

    internal static void BordeDelMercado(GeometriaCalle g,float largo)
    {
        // La última calle gira y pasa a ser un paseo junto al agua.
        const float comienzo=33.95f, extremo=116.95f;
        g.Caja(C.Piedra,(comienzo+extremo)*.5f,-.435f,largo-.20f,extremo-comienzo,1.07f,.38f);
        g.Caja(C.Bordillo,(comienzo+extremo)*.5f,.116f,largo-.28f,extremo-comienzo,.137f,.54f);
        g.Caja(C.Pavimento,(comienzo+extremo)*.5f,-.071f,largo-1.65f,extremo-comienzo,.24f,3.08f);
        foreach(float ritmo in new[] {.51f,1.04f})
            g.Barra(C.AceroVerde,new Vector3(comienzo,ritmo,largo-.42f),new Vector3(extremo,ritmo,largo-.42f),.078f,.070f);
        for(float x=comienzo+.28f;x<extremo;x+=2.83f)
            g.Caja(C.AceroVerde,x,.52f,largo-.42f,.11f,1.04f,.14f);
    }

    static void FrenteCostero(GeometriaCalle g,(float z,float x)[] perfil,float y,
        float inicioApertura=float.PositiveInfinity,float finalApertura=float.NegativeInfinity)
    {
        for(int i=1;i<perfil.Length;i++)
        {
            var a=perfil[i-1];
            var b=perfil[i];
            Vector3 p=new(a.x,y,a.z),q=new(b.x,y,b.z);
            Vector3 izquierdaA=new(-.03f,y,a.z),izquierdaB=new(-.03f,y,b.z);
            g.TrianguloHorizontal(C.Pavimento,izquierdaA,p,q);
            g.TrianguloHorizontal(C.Pavimento,izquierdaA,q,izquierdaB);
            g.Superficie(C.Piedra,q,q+Vector3.down*1.67f,p+Vector3.down*1.67f,p);

            Vector3 rumbo=(q-p).normalized;
            Vector3 tierra=Vector3.Cross(rumbo,Vector3.up);
            if(a.z>=inicioApertura && b.z<=finalApertura) continue;
            Vector3 bordeA=p+tierra*.17f,bordeB=q+tierra*.17f;
            g.Barra(C.Bordillo,bordeA+Vector3.up*.067f,bordeB+Vector3.up*.067f,.38f,.154f);
            g.Barra(C.Junta,p-Vector3.up*.58f,q-Vector3.up*.58f,.078f,.095f);
            foreach(float alto in new[] {.53f,1.055f})
                g.Barra(C.AceroVerde,bordeA+tierra*.23f+Vector3.up*alto,
                    bordeB+tierra*.23f+Vector3.up*alto,.068f,.081f);
            for(float d=.28f;d<Vector3.Distance(p,q);d+=2.30f)
            {
                Vector3 n=p+rumbo*d;
                Vector3 bar=n+tierra*.40f;
                g.Caja(C.VerdeTaller,bar.x,y+.548f,bar.z,.106f,1.10f,.112f);
                g.Caja(C.AceroVerde,bar.x,y+.068f,bar.z,.21f,.10f,.19f);
                if(Mathf.RoundToInt((d-.28f)/2.30f)%2==0)
                {
                    Vector3 junta=n+tierra*1.12f+Vector3.up*.004f;
                    g.Barra(C.Junta,junta+tierra*.94f,junta-tierra*.48f,.029f,.008f);
                    Vector3 boya=n-tierra*.078f;
                    g.Barra(C.Madera,boya+Vector3.down*1.12f,boya+Vector3.up*.24f,.27f,.25f);
                    Vector3 espuma=n-tierra*.32f-Vector3.up*(y+.233f);
                    g.TrianguloHorizontal(C.Espuma,espuma,espuma+rumbo*.99f-tierra*.29f,
                        espuma+rumbo*1.63f-tierra*.13f);
                }
            }
        }
    }

    void MuellesSecundarios(GeometriaCalle g)
    {
        // Mirador al entrar y explanada de aduanas antes del patio ferroviario.
        g.Caja(C.Pavimento,17.98f,-.072f,3.12f,29.3f,.258f,6.20f);
        g.Caja(C.Bordillo,18.16f,.093f,6.16f,28.2f,.115f,.245f);
        g.Caja(C.Piedra,24.21f,-.020f,12.95f,8.48f,.152f,3.37f);
        g.Caja(C.Madera,24.33f,.068f,12.95f,8.31f,.056f,3.22f);
        for(int i=0;i<9;i++)
        {
            float x=20.53f+i*.88f;
            g.Caja(C.Junta,x,.097f,12.95f,.022f,.005f,3.21f);
            if(i%4==0)
            {
                g.Caja(C.Madera,x,-.50f,14.48f,.21f,1.22f,.22f);
                g.Caja(C.Madera,x,-.50f,11.42f,.21f,1.22f,.22f);
            }
        }
        g.Barra(C.AceroVerde,new Vector3(23.23f,1.03f,14.53f),new Vector3(28.42f,1.03f,14.53f),.078f,.092f);
        g.Barra(C.AceroVerde,new Vector3(28.42f,1.03f,14.53f),new Vector3(28.42f,1.03f,11.41f),.078f,.092f);
        foreach(float zz in new[] {11.43f,13.01f,14.53f})
            g.Caja(C.AceroVerde,28.40f,.546f,zz,.11f,.99f,.11f);
        foreach(float xx in new[] {23.24f,24.92f,26.67f})
            g.Caja(C.AceroVerde,xx,.546f,14.53f,.11f,.99f,.11f);
        for(int i=0;i<3;i++)
        {
            float x=13.35f+i*5.48f;
            g.Caja(C.Piedra,x,.171f,3.42f,2.32f,.326f,1.43f);
            g.Caja(C.Tierra,x,.348f,3.42f,2.10f,.032f,1.24f);
            for(int j=0;j<4;j++) g.Prisma(j%2==0?C.Hoja:C.HojaClara,
                new Vector3(x+(j-1.5f)*.43f,.49f,3.42f),.32f,.38f,8,.28f);
            g.Caja(C.Madera,x,.53f,4.48f,1.66f,.107f,.49f);
            g.Caja(C.Carbon,x-.62f,.283f,4.48f,.093f,.47f,.39f);
            g.Caja(C.Carbon,x+.62f,.283f,4.48f,.093f,.47f,.39f);
            modelos.Persona(raiz,new Vector3(x+1.8f,.056f,2.44f),99f+i*15f,i%5,
                "Visitante del paseo marítimo",ModelosDeLaCiudad.Gesto.MirarVias);
        }
        for(int i=0;i<4;i++)
        {
            float z=13+24.8f*i;
            ArquitecturaNY.Farola(g,i==0?13.16f:7.67f,z,1,luces);
        }
        Nave(g,-15.88f,96.0f,14.18f,13.3f,9.25f,true);
        TallerDelMuelle(11.9f,95.3f);
        g.Caja(C.Pavimento,-.55f,-.092f,98.78f,15.98f,.244f,10.36f);
        for(int i=0;i<6;i++)
            g.Caja(C.Junta,-.55f,.035f,94.25f+i*1.84f,15.82f,.007f,.028f);
        foreach(float x in new[] {8.06f,14.35f})
        {
            g.Caja(C.AceroVerde,x,1.64f,103.12f,.135f,3.26f,.148f);
            g.Caja(C.Piedra,x,.105f,103.12f,.44f,.212f,.46f);
        }
        g.Caja(C.AceroVerde,11.21f,3.19f,103.12f,6.46f,.15f,.161f);
        Placa(g,"PIER 36 · SERVICE QUAY",11.21f,3.14f,103.00f,5.75f,.36f,C.Carbon);
        for(int i=0;i<5;i++)
        {
            float x=8.86f+i*1.17f;
            g.Caja(C.Amarillo,x,.51f,87.6f,.103f,.97f,.11f);
            g.Caja(C.Carbon,x,.10f,87.6f,.27f,.16f,.25f);
        }
        g.Caja(C.Madera,18.3f,-.102f,101f,5.1f,.347f,4.0f);
        foreach(float x in new[] {16.03f,20.54f})
        foreach(float z in new[] {99.2f,102.8f})
            g.Barra(C.Madera,new Vector3(x,-1.23f,z),new Vector3(x,.23f,z),.23f,.23f);

        void TallerDelMuelle(float x,float z)
        {
            g.Caja(C.LadrilloMuelle,x,1.38f,z,4.76f,2.71f,7.55f);
            g.Caja(C.Carbon,x,2.80f,z,5.15f,.158f,8.0f);
            g.Caja(C.Piedra,x,.17f,z,4.88f,.28f,7.71f);
            for(int j=0;j<3;j++)
            {
                float zz=z+(j-1)*2.12f;
                g.Caja(C.Carbon,x-2.396f,1.67f,zz,.07f,1.18f,1.66f);
                g.Caja(j==1?C.Luz:C.Vidrio,x-2.44f,1.67f,zz,.055f,1.04f,1.49f);
                g.Caja(C.AceroVerde,x-2.48f,1.67f,zz,.068f,1.04f,.079f);
            }
            g.VentanaIluminada(new Vector3(x-2.48f,1.67f,z),Vector3.left,1.49f,1.04f);
            g.Caja(C.AceroVerde,x+1.20f,1f,z-3.79f,.99f,1.95f,.102f);
        }
    }

    static void Contenedor(GeometriaCalle g,float x,float y,float z,C color,bool solido)
    {
        g.Caja(color,x,y,z,3.54f,1.98f,2.10f,solido);
        foreach(int lado in new[] {-1,1})
        {
            float frente=z+lado*1.060f;
            g.Caja(color,x,y+.94f,frente,3.57f,.101f,.116f);
            g.Caja(color,x,y-.95f,frente,3.57f,.091f,.116f);
            for(int i=-7;i<=7;i++)
                g.Caja(color,x+i*.219f,y,frente,.073f,1.79f,.081f);
            float extremo=x+lado*1.786f;
            g.Caja(C.Carbon,extremo,y,z,.030f,1.82f,.056f);
            foreach(float zz in new[] {z-.65f,z+.65f})
            {
                g.Caja(C.AceroClaro,extremo+lado*.032f,y,zz,.048f,1.65f,.043f);
                g.Caja(C.AceroClaro,extremo,y-.30f,zz+.14f,.041f,.062f,.23f);
            }
        }
    }

    static void Grua(GeometriaCalle g,float z,bool operativa)
    {
        foreach(int lado in new[] {-1,1})
        {
            float x=lado*7.28f;
            for(int pie=-1;pie<=1;pie+=2)
            {
                float zz=z+pie*1.34f;
                g.Caja(C.Amarillo,x,.43f,zz,1.09f,.76f,.91f,true);
                g.Barra(C.VerdeTaller,new Vector3(x,.79f,zz),new Vector3(x*.92f,7.87f,z+pie*.76f),.50f,.46f,true);
                for(int tornillo=-1;tornillo<=1;tornillo+=2)
                    g.Caja(C.Carbon,x+tornillo*.37f,.82f,zz,.12f,.098f,.13f);
            }
            g.Barra(C.AceroVerde,new Vector3(x,1.46f,z-1.1f),new Vector3(x*.94f,5.0f,z+.89f),.18f,.19f);
            g.Barra(C.AceroVerde,new Vector3(x,1.46f,z+1.1f),new Vector3(x*.94f,5.0f,z-.89f),.18f,.19f);
            g.Barra(C.AceroVerde,new Vector3(x*.95f,5.17f,z),new Vector3(x*.71f,7.62f,z),.24f,.27f);
            g.Caja(C.Carbon,x*.91f,6.96f,z-.47f,.15f,.23f,.16f);
            g.Caja(C.Luz,x*.91f,6.96f,z-.57f,.12f,.16f,.045f);
        }
        g.Caja(C.VerdeTaller,0,7.86f,z,14.45f,.59f,1.66f,true);
        g.Caja(C.AceroClaro,0,8.19f,z,13.60f,.10f,.08f);
        for(int i=-7;i<=7;i++)
        {
            float x=i*.87f;
            g.Barra(C.AceroVerde,new Vector3(x-.43f,7.98f,z-.87f),new Vector3(x+.43f,8.98f,z-.87f),.085f,.087f);
            g.Caja(C.VerdeTaller,x,8.52f,z-.87f,.074f,1.01f,.077f);
        }
        g.Caja(C.AceroVerde,0,8.99f,z-.87f,13.0f,.090f,.090f);
        if(!operativa)
        {
            float x=z<30?-3.2f:3.85f;
            g.Caja(C.Carbon,x,7.48f,z,.85f,.44f,.67f);
            g.Caja(C.Carbon,x,6.99f,z,.047f,.64f,.048f);
            g.Caja(C.Amarillo,x,6.66f,z,.29f,.19f,.28f);
        }
    }

    static void Carretilla(GeometriaCalle g)
    {
        g.Caja(C.Amarillo,-.10f,.67f,0,2.08f,.69f,1.16f);
        g.Caja(C.Carbon,-.12f,2.06f,0,.99f,.105f,1.18f);
        g.Caja(C.Carbon,-.27f,1.17f,0,.42f,.29f,.52f);
        foreach(int lado in new[] {-1,1})
        {
            g.Caja(C.Carbon,-.56f,1.52f,lado*.52f,.09f,1.04f,.085f);
            g.Caja(C.Carbon,.35f,1.52f,lado*.52f,.09f,1.04f,.085f);
            foreach(float eje in new[] {-.77f,.64f})
                g.Prisma(C.Carbon,new Vector3(eje,.30f,lado*.59f),.27f,.15f,8,-1,Quaternion.Euler(90,0,0));
            g.Caja(C.AceroClaro,1.22f,.33f,lado*.37f,1.07f,.079f,.12f);
        }
        g.Caja(C.AceroClaro,.85f,.72f,0,.13f,.82f,.90f);
        g.Caja(C.Luz,.24f,2.17f,0,.15f,.14f,.16f);
    }

    static void Remolcador(GeometriaCalle g)
    {
        g.Caja(C.Carbon,0,.20f,-.55f,3.34f,.93f,6.01f);
        g.Caja(C.Oxido,0,.59f,-.56f,3.43f,.27f,6.03f);
        g.Caja(C.Madera,0,.738f,-.56f,3.30f,.082f,6.01f);
        Vector3 a=new Vector3(-1.69f,.732f,2.42f),b=new Vector3(1.69f,.732f,2.42f);
        Vector3 punta=new Vector3(0,.733f,4.21f),quilla=new Vector3(0,.018f,4.10f);
        g.TrianguloHorizontal(C.Madera,a,b,punta);
        g.Superficie(C.Carbon,a,a-Vector3.up*.71f,quilla,punta);
        g.Superficie(C.Carbon,punta,quilla,b-Vector3.up*.71f,b);
        g.Barra(C.Oxido,a+Vector3.up*.046f,punta+Vector3.up*.046f,.06f,.117f);
        g.Barra(C.Oxido,b+Vector3.up*.046f,punta+Vector3.up*.046f,.06f,.117f);
        g.Caja(C.Crema,0,1.42f,.39f,1.93f,1.35f,1.96f);
        g.Caja(C.Vidrio,0,2.00f,.41f,2.02f,.39f,2.04f);
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.Crema,lado*.99f,2.00f,.41f,.036f,.38f,.08f);
            g.Barra(C.AceroClaro,new Vector3(lado*1.55f,1.15f,-3.04f),new Vector3(lado*1.55f,1.15f,-1.27f),.048f,.046f);
            for(int i=0;i<4;i++)
                g.Caja(C.AceroClaro,lado*1.55f,.94f,-3f+i*.54f,.045f,.41f,.053f);
            g.Prisma(C.Carbon,new Vector3(lado*1.75f,.52f,-1.46f),.24f,.112f,10,-1,Quaternion.Euler(0,0,90));
        }
        g.Caja(C.VerdeTaller,0,2.28f,.41f,2.25f,.19f,2.24f);
        g.Caja(C.Crema,.67f,1.15f,-1.08f,.59f,.86f,.62f);
        g.Prisma(C.Carbon,new Vector3(.67f,2.01f,-1.10f),.19f,1.23f,10,.149f);
        g.Caja(C.AceroClaro,0,2.69f,.38f,.085f,.73f,.09f);
        g.Caja(C.AceroClaro,0,2.92f,.38f,.66f,.044f,.058f);
        g.Caja(C.Rojo,-.334f,2.92f,.38f,.075f,.072f,.071f);
        g.Caja(C.Hoja,.334f,2.92f,.38f,.075f,.072f,.071f);
        g.Caja(C.AceroVerde,-.30f,.88f,-2.31f,1.12f,.27f,.65f);
        g.Prisma(C.Madera,new Vector3(-.27f,1.10f,-2.27f),.24f,.33f,10);
        g.Caja(C.AceroClaro,0,.82f,3.12f,.19f,.14f,.22f);
        for(int i=0;i<9;i++)
        {
            float z=-4.05f-i*.73f;
            g.TrianguloHorizontal(C.Espuma,new Vector3(-1.37f-i*.13f,-.137f,z),new Vector3(-.55f-i*.17f,-.137f,z-.17f),
                new Vector3(1.40f+i*.21f,-.137f,z-.39f));
        }
    }

    static void Carguero(GeometriaCalle g)
    {
        const float manga=11.7f;
        g.Caja(C.Carbon,0,1.35f,-2.8f,manga,3.98f,29.3f);
        g.Caja(C.Oxido,0,.26f,-2.81f,manga+.072f,.72f,29.4f);
        g.Caja(C.Piedra,0,3.39f,-2.78f,manga-.12f,.18f,29.25f);
        Vector3 izq=new Vector3(-manga*.5f,3.47f,11.86f),der=new Vector3(manga*.5f,3.47f,11.86f);
        Vector3 punta=new Vector3(0,3.54f,22.64f),sima=new Vector3(0,.35f,22.65f);
        g.TrianguloHorizontal(C.Piedra,izq,der,punta);
        Vector3 proaIzquierda=izq-Vector3.up*3.12f, proaDerecha=der-Vector3.up*3.12f;
        g.Superficie(C.Carbon,izq,proaIzquierda,sima,punta);
        g.Superficie(C.Carbon,punta,sima,proaDerecha,der);
        foreach (float lado in new[] {-1f,1f})
        {
            Vector3 p=new Vector3(lado*(manga*.5f+.027f),.63f,11.838f);
            g.Barra(C.Oxido,p,new Vector3(0,.63f,22.69f),.043f,.33f);
        }
        g.Barra(C.Crema,izq+Vector3.up*.39f,punta+Vector3.up*.39f,.093f,.091f);
        g.Barra(C.Crema,der+Vector3.up*.39f,punta+Vector3.up*.39f,.093f,.091f);
        C[] carga={C.Oxido,C.ToldoAzul,C.Amarillo,C.VerdeTaller,C.LadrilloMuelle,C.AceroClaro};
        for(int i=0;i<8;i++)
        for(int j=0;j<3;j++)
        {
            float x=(j-1)*3.58f,z=-11.2f+i*2.34f;
            int alto=1+(i*3+j*5)%3;
            for(int nivel=0;nivel<alto;nivel++)
                Contenedor(g,x,4.43f+nivel*1.98f,z,carga[(i+j*3+nivel)%carga.Length],false);
        }
        g.Caja(C.Crema,0,6.35f,-14.55f,8.7f,5.63f,4.1f);
        g.Caja(C.Vidrio,0,8.95f,-14.44f,9.12f,1.06f,4.28f);
        g.Caja(C.AceroClaro,0,9.63f,-14.45f,9.44f,.26f,4.51f);
        g.Caja(C.Carbon,2.9f,10.01f,-16.01f,1.55f,2.34f,1.85f);
        g.Caja(C.Oxido,2.9f,10.84f,-16.01f,1.58f,.39f,1.87f);
        Vector3 radar=new Vector3(-1.3f,11.38f,-14.04f);
        g.Caja(C.AceroClaro,radar.x,10.48f,radar.z,.35f,1.58f,.39f);
        g.Caja(C.Crema,radar.x,radar.y,radar.z,1.78f,.228f,.34f);
        g.Caja(C.ToldoAzul,radar.x,radar.y,radar.z+.178f,1.37f,.087f,.028f);
        g.Barra(C.AceroClaro,new Vector3(1.48f,9.73f,-13.52f),new Vector3(1.56f,11.86f,-13.52f),.055f,.055f);
        g.Barra(C.AceroClaro,new Vector3(2.07f,9.73f,-13.87f),new Vector3(2.27f,12.42f,-13.88f),.049f,.049f);
        for(int i=0;i<12;i++)
        {
            float z=-18.1f-i*2.77f;
            foreach(float lado in new[] {-1f,1f})
                g.TrianguloHorizontal(C.Espuma,new Vector3(lado*(1f+i*.67f),-.021f,z),
                    new Vector3(lado*(2.5f+i*.69f),-.021f,z-.72f),
                    new Vector3(lado*(1.15f+i*.72f),-.021f,z-1.10f));
        }
    }

    static void PuenteEastRiver(GeometriaCalle g)
    {
        Vector3 a=new Vector3(19.8f,13.1f,123.4f), b=new Vector3(231f,13.1f,206f);
        Vector3 eje=(b-a).normalized;
        Vector3 lado=new Vector3(-eje.z,0,eje.x)*2.65f;
        Vector3[] pie={a,a+(b-a)*.22f,a+(b-a)*.70f,b};
        g.Barra(C.AceroVerde,a,b,5.27f,.72f);
        g.Barra(C.Asfalto,a+Vector3.up*.414f,b+Vector3.up*.414f,5.27f,.12f);
        Vector3[] accesoOeste={
            new(-82f,.47f,90.4f),new(-64f,2.55f,95.3f),new(-45.2f,5.56f,101f),
            new(-24.4f,9.12f,108.7f),new(-4.4f,12.58f,116.8f),a};
        Vector3[] accesoEste={b,new(249f,12.65f,213f),new(268f,9.57f,221.3f),
            new(288f,5.96f,228.7f),new(305f,2.28f,234.7f),new(321f,.47f,240f)};
        Acceso(accesoOeste);
        Acceso(accesoEste);
        g.Caja(C.Piedra,a.x,.54f,a.z,7.36f,1.42f,7.18f);
        g.Caja(C.AceroVerde,a.x,5.92f,a.z,2.69f,12.42f,2.59f);
        g.Caja(C.AceroVerde,a.x,12.58f,a.z,5.11f,.68f,3.98f);
        g.Caja(C.Piedra,b.x,.19f,b.z,8.35f,1.22f,8.75f);
        g.Caja(C.AceroVerde,b.x,6.17f,b.z,2.55f,13.10f,2.47f);
        g.Caja(C.AceroVerde,b.x,12.57f,b.z,5.06f,.61f,3.9f);
        g.Caja(C.Piedra,278f,-.41f,225.9f,122f,1.04f,107f);
        g.Caja(C.Bordillo,217.2f,.020f,225.9f,.70f,.19f,107f);
        g.Caja(C.Asfalto,289.0f,.073f,240.2f,81.4f,.12f,10.15f);
        g.Caja(C.Acera,287.3f,.164f,234.60f,81.8f,.14f,1.30f);
        g.Caja(C.Acera,287.3f,.164f,245.80f,81.8f,.14f,1.30f);
        for(int i=0;i<8;i++)
        {
            float x=237+i*9.3f;
            float ancho=7.8f+i%3*1.9f;
            Silueta(g,x,253f+i%2*4.3f,15f+i*7%22,ancho,12.4f,i%3,true);
            if(i%2==0) Silueta(g,x+1.6f,182f+i*.41f,12f+i*3f,ancho,10f,(i+1)%3,false);
        }

        void Acceso(Vector3[] tramos)
        {
            for(int i=1;i<tramos.Length;i++)
            {
                Vector3 p=tramos[i-1],q=tramos[i];
                Vector3 direccion=(q-p).normalized;
                Vector3 lateral=Vector3.Cross(direccion,Vector3.up)*2.59f;
                g.Barra(C.AceroVerde,p,q,5.30f,.74f);
                g.Barra(C.Asfalto,p+Vector3.up*.414f,q+Vector3.up*.414f,5.20f,.12f);
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 pp=p+lateral*s,qq=q+lateral*s;
                    g.Barra(C.AceroClaro,pp+Vector3.up*.91f,qq+Vector3.up*.91f,.087f,.093f);
                    for(int n=0;n<6;n++)
                    {
                        Vector3 poste=Vector3.Lerp(pp,qq,(n+.15f)/6f);
                        g.Barra(C.AceroVerde,poste+Vector3.up*.39f,poste+Vector3.up*.96f,.079f,.081f);
                    }
                }
                if(i==1 || i==tramos.Length-1) continue;
                Vector3 soporte=Vector3.Lerp(p,q,.53f);
                if(Mathf.Abs(soporte.x)<7f) continue;
                g.Caja(C.Piedra,soporte.x,-.075f,soporte.z,4.27f,.84f,4.12f);
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 pier=soporte+lateral*s*.61f;
                    g.Caja(C.AceroVerde,pier.x,(soporte.y-.57f)*.5f,pier.z,1.08f,soporte.y-.31f,1.10f);
                }
                g.Barra(C.AceroVerde,soporte-lateral*.93f-Vector3.up*.49f,
                    soporte+lateral*.93f-Vector3.up*.49f,.755f,.68f);
            }
        }
        foreach(int costado in new[] {-1,1})
        {
            g.Barra(C.AceroClaro,a+lado*costado+Vector3.up,b+lado*costado+Vector3.up,.11f,.13f);
            for(int poste=0;poste<=44;poste++)
            {
                Vector3 p=Vector3.Lerp(a,b,poste/44f)+lado*costado;
                g.Barra(C.AceroClaro,p+Vector3.up*.42f,p+Vector3.up*.98f,.078f,.080f);
            }
            for(int i=0;i<27;i++)
            {
                Vector3 p=a+lado*costado+(b-a)*(i/27f);
                g.Barra(C.VerdeTaller,p-Vector3.up*.54f,p+eje*3.96f+Vector3.up*.45f,.14f,.13f);
            }
        }
        for(int i=1;i<=2;i++)
        {
            Vector3 p=pie[i];
            foreach(int costado in new[] {-1,1})
            {
                Vector3 q=p+lado*costado;
                g.Caja(C.Piedra,q.x,1.22f,q.z,3.11f,2.81f,3.55f);
                g.Caja(C.AceroVerde,q.x,14.26f,q.z,1.38f,24.30f,1.40f);
                g.Caja(C.Piedra,q.x,26.50f,q.z,1.76f,.51f,1.77f);
                g.Prisma(C.AceroClaro,new Vector3(q.x,26.98f,q.z),.66f,.48f,4,.34f);
            }
            for(int alto=0;alto<3;alto++)
                g.Barra(C.AceroVerde,p-lado+Vector3.up*(6.36f+alto*3.67f),
                    p+lado+Vector3.up*(6.36f+alto*3.67f),.82f,.78f);
        }
        foreach(int extremo in new[] {0,3})
        foreach(float signo in new[] {-1f,1f})
        {
            Vector3 punto=pie[extremo]+lado*signo;
            g.Caja(C.Piedra,punto.x,a.y+.56f,punto.z,.72f,.96f,.76f);
        }
        for(int tramo=0;tramo<3;tramo++)
        for(int s=-1;s<=1;s+=2)
        {
            Vector3 Cable(float t)
            {
                float izquierda=tramo==0?0:14.05f, derecha=tramo==2?0:14.05f;
                float curva=tramo==1?9.8f:3.85f;
                return Vector3.Lerp(pie[tramo],pie[tramo+1],t)+lado*s+
                       Vector3.up*(Mathf.Lerp(izquierda,derecha,t)-curva*t*(1-t)*4f+.73f);
            }
            for(int i=0;i<9;i++)
            {
                Vector3 p=Cable(i/9f), q=Cable((i+1)/9f);
                g.Barra(C.AceroClaro,p,q,.135f,.14f);
                if(i==0) continue;
                var vertical=new Vector3(p.x,a.y+.40f,p.z);
                if(p.y>vertical.y+.17f) g.Barra(C.AceroClaro,vertical,p,.047f,.048f);
            }
        }
    }

    void Nave(GeometriaCalle g,float x,float z,float w,float d,float h,bool arco)
    {
        bool izquierda=x<0;
        float s=izquierda?1:-1;
        float cara=x+s*w*.5f;
        g.Caja(C.LadrilloMuelle,x,h*.50f,z,w,h,d,true);
        g.Caja(C.Carbon,x,h+.13f,z,w+.45f,.27f,d+.42f);
        g.Caja(C.Piedra,x,.30f,z,w+.11f,.60f,d+.10f);
        g.Caja(C.Piedra,cara+s*.027f,4.76f,z,.135f,.15f,d-.52f);
        for(int i=-2;i<=2;i++)
        {
            float zz=z+i*d*.168f;
            VentanaIndustrial(zz,6.12f,true);
            if(i%2==0) VentanaIndustrial(zz,2.16f,false);
        }
        foreach(float zz in new[] {z-d*.171f,z+d*.171f})
        {
            g.Caja(C.Carbon,cara+s*.04f,1.55f,zz,.14f,3.10f,2.55f);
            g.Caja(C.VerdeTaller,cara+s*.13f,1.52f,zz,.108f,2.92f,2.37f);
            for(int i=0;i<10;i++)
                g.Caja(C.AceroVerde,cara+s*.19f,.18f+i*.278f,zz,.028f,.073f,2.32f);
            g.Caja(C.Carbon,cara+s*.38f,3.22f,zz,.70f,.13f,2.69f);
            g.Caja(C.Luz,cara+s*.53f,3.13f,zz,.35f,.08f,.33f);
            luces.FarolaDeCalle(g.Raiz,new Vector3(cara+s*.53f,3.09f,zz),new Vector3(cara+s*.91f,.115f,zz));
        }

        void VentanaIndustrial(float zz,float y,bool alta)
        {
            g.Caja(C.Carbon,cara+s*.045f,y,zz,.113f,2.36f,2.22f);
            g.Caja(C.Vidrio,cara+s*.111f,y,zz,.050f,2.23f,2.08f);
            g.Caja(C.CristalClaro,cara+s*.142f,y+.39f,zz-.54f,.020f,.83f,.91f);
            g.Caja(C.Carbon,cara+s*.165f,y,zz,.065f,2.26f,.052f);
            g.Caja(C.Carbon,cara+s*.165f,y+.08f,zz,.065f,.052f,2.13f);
            g.Caja(C.Piedra,cara+s*.10f,y-1.19f,zz,.29f,.14f,2.37f);
            if(!arco||!alta) return;
            Vector3 centro=new Vector3(cara+s*.16f,y+1.16f,zz);
            for(int i=0;i<6;i++)
            {
                float a=i*Mathf.PI/6, b=(i+1)*Mathf.PI/6;
                Vector3 p=centro+new Vector3(0,Mathf.Sin(a)*.59f,Mathf.Cos(a)*1.12f);
                Vector3 q=centro+new Vector3(0,Mathf.Sin(b)*.59f,Mathf.Cos(b)*1.12f);
                g.Barra(C.Piedra,p,q,.095f,.125f);
                if(izquierda) g.Faceta(C.Vidrio,centro,q,p);
                else g.Faceta(C.Vidrio,centro,p,q);
            }
        }
    }
}
