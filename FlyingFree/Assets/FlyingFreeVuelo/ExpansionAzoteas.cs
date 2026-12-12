using UnityEngine;
using C = AcabadoCalle;

internal sealed partial class ExpansionNY
{
    const float Terraza=5.82f;

    void Azoteas(GeometriaCalle g)
    {
        Entrada(g,0,18f);
        Entrada(g,95.3f,LargoAzoteas);
        g.Caja(C.Asfalto,0,-.045f,23.8f,136f,.156f,11.6f);
        foreach (float lado in new[] {-1f,1f})
        {
            g.Caja(C.Freno,lado*29f,.043f,23.8f,49.5f,.014f,.085f);
            for (int i=0;i<13;i++)
                g.Caja(C.Blanca,lado*(7.95f+i*.54f),.044f,23.8f,.28f,.012f,5.90f);
        }
        g.Caja(C.Piedra,0,-.28f,62f,36f,.42f,LargoAzoteas);
        for(int lado=-1;lado<=1;lado+=2)
        {
            Sandstone(g,lado*6.86f,13.34f,2.1f,9.29f,.17f);
            g.Caja(C.Pavimento,lado*27f,-.159f,5.54f,39.6f,.218f,11.10f);
            Sandstone(g,lado*6.86f,76.8f,2.1f,94.4f,.17f);
            Nave(g,lado*13.4f,14.06f,11.45f,8.06f,7.36f,true);
            Nave(g,lado*12.47f,45.21f,8.18f,26.6f,5.57f,lado<0);
            Nave(g,lado*12.47f,79.8f,8.18f,31.9f,5.57f,lado>0);
            g.Caja(C.Pavimento,lado*7.82f,.033f,61.20f,1.08f,.216f,64.9f);
            Nave(g,lado*15.3f,108.7f,17.36f,20.10f,9.3f,lado<0);
        }
        TiendaDeBagels(g);
        for (int lado=-1;lado<=1;lado+=2)
        for (int fila=0;fila<2;fila++)
        for (int i=0;i<5;i++)
        {
            float x=lado*(32.5f+fila*19.2f+(i%2)*2.1f);
            float z=12.8f+i*25f+fila*4.8f;
            float alto=14.75f+(i*9+fila*7+(lado>0?5:1))%17;
            if (i==1) z+=3.8f;
            if (i==4 && fila==1) alto+=8.7f;
            var b=new Bounds(new Vector3(x,alto*.5f,z),new Vector3(15.6f+fila*2f,alto,17.85f));
            FachadasDelParque.Edificio(g,b,i+fila*8+(lado>0?2:0));
        }

        Sandstone(g,0,52.74f,14.58f,46.68f,Terraza);
        Sandstone(g,0,86.38f,14.58f,17.24f,Terraza);
        Sandstone(g,-1.72f,76.8f,11.14f,1.44f,Terraza);
        Sandstone(g,6.53f,76.8f,1.52f,1.44f,Terraza);
        g.Caja(C.Carbon,4.81f,4.34f,76.8f,1.90f,.15f,1.51f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            float x=lado*6.46f;
            g.Caja(C.LadrilloMuelle,x,Terraza+.43f,63.4f,.42f,.86f,63.1f,true);
            g.Caja(C.Piedra,x,Terraza+.88f,63.4f,.54f,.15f,63.1f);
            foreach(float z in new[] {33.6f,46.6f,56.15f,70.65f,83.8f,89.77f})
            {
                if(z==70.65f && lado>0) continue;
                JardineraAlta(g,lado*(z<47?4.25f:5.48f),Terraza,z,2.12f,1.14f,z+(float)lado);
            }
        }
        Placa(g,"HUDSON ROOF GARDEN",0,6.11f,29.29f,5.80f,.58f,C.VerdeTaller);
        foreach(float x in new[] {-2.29f,2.29f})
        {
            g.Caja(C.AceroVerde,x,5.87f,29.45f,.13f,1.06f,.19f);
            g.Caja(C.Luz,x,6.47f,29.4f,.24f,.13f,.23f);
        }
        g.Caja(C.AceroVerde,-2.27f,Terraza+1.09f,30.50f,.12f,2.21f,.14f);
        g.Caja(C.AceroVerde,2.27f,Terraza+1.09f,30.50f,.12f,2.21f,.14f);
        g.Caja(C.Luz,-2.27f,Terraza+2.20f,30.50f,.20f,.148f,.18f);
        g.Caja(C.Luz,2.27f,Terraza+2.20f,30.50f,.20f,.148f,.18f);

        Invernadero(g);
        DepositoDeAgua(g,-8.42f,57.80f,5.72f);
        DepositoDeAgua(g,9.51f,66.1f,5.64f);
        DepositoDeAgua(g,-11.80f,84.86f,5.73f);
        Ventilador(g,-5.24f,35.81f);
        Ventilador(g,-4.51f,82.64f);
        JardineraAlta(g,1.81f,Terraza,79.23f,1.68f,1.10f,4.75f);
        JardineraAlta(g,-1.37f,Terraza,87.29f,1.64f,1.17f,9.13f);
        ArbolEnTina(g,-4.88f,Terraza,47.26f,1.12f);
        ArbolEnTina(g,5.38f,Terraza,48.87f,1.03f);
        ArbolEnTina(g,-4.86f,Terraza,80.03f,1.05f);
        g.Caja(C.AceroVerde,-3.39f,Terraza+.53f,36.78f,1.05f,1.06f,1.21f,true);
        g.Caja(C.VerdeTaller,-3.39f,Terraza+1.10f,36.78f,1.14f,.10f,1.28f);
        g.Caja(C.Madera,-3.92f,Terraza+.43f,91.87f,1.46f,.91f,1.66f,true);
        g.Caja(C.Madera,3.28f,Terraza+.43f,87.13f,1.46f,.91f,1.38f,true);
        for(int i=0;i<5;i++)
        {
            float z=37+i*12.7f;
            g.Caja(C.Carbon,-7.327f,2.77f,z,.11f,.29f,.22f);
            g.Barra(C.Carbon,new Vector3(-7.31f,2.79f,z),new Vector3(-7.66f,2.71f,z),.075f,.079f);
            g.Caja(C.Carbon,-7.66f,2.70f,z,.28f,.12f,.292f);
            g.Caja(C.Luz,-7.66f,2.627f,z,.231f,.034f,.244f);
            luces.FarolaDeCalle(raiz,new Vector3(-7.66f,2.601f,z),new Vector3(-7.77f,.148f,z));
        }

        Pieza("Invernadero · cortina de sombra",m=>
        {
            m.Caja(C.ToldoVerde,0,.20f,0,3.18f,1.15f,.09f);
            m.Caja(C.Amarillo,0,-.37f,0,3.19f,.095f,.13f);
            for(int i=-5;i<=5;i++)
                m.Caja(C.VerdeTaller,i*.28f,.22f,-.062f,.034f,1.07f,.040f);
        },t=>new Vector3(0,Mathf.Lerp(9.54f,7.84f,IdaYVuelta(t+2.7f,14.3f)),64.1f),
            CajaMovil(0,.18f,0,3.20f,1.24f,.13f));
        Pieza("Invernadero · carro de riego",m=>
        {
            m.Barra(C.AceroClaro,new Vector3(-2.87f,0,0),new Vector3(-1.04f,0,0),.09f,.09f);
            m.Caja(C.Carbon,-2.84f,.07f,0,.23f,.23f,.47f);
            for(int i=0;i<6;i++)
            {
                float x=-2.69f+i*.29f;
                m.Caja(C.AceroClaro,x,-.105f,0,.056f,.23f,.068f);
                for(int nivel=1;nivel<4;nivel++)
                    m.Barra(C.Espuma,new Vector3(x-.021f*nivel,-.27f-.24f*nivel,.03f*nivel),
                        new Vector3(x-.037f*nivel,-.355f-.24f*nivel,.046f*nivel),.02f,.017f);
            }
        },t=>new Vector3(0,8.52f,Mathf.Lerp(50.7f,73.5f,IdaYVuelta(t+8,26))),
            CajaMovil(-1.96f,0,0,1.86f,.20f,.14f));
        foreach(float x in new[] {3.70f,5.92f})
        {
            g.Caja(C.VerdeTaller,x,7.37f,76.8f,.19f,3.08f,.18f,true);
            g.Caja(C.Amarillo,x,6.25f,76.80f,.211f,.52f,.21f);
            g.Caja(C.Luz,x,8.94f,76.8f,.19f,.11f,.16f);
        }
        g.Caja(C.VerdeTaller,4.81f,8.94f,76.8f,2.34f,.20f,.20f,true);
        Pieza("Terraza · montacargas con jardinera",m=>
        {
            m.Caja(C.AceroClaro,0,0,0,1.81f,.23f,1.37f);
            m.Caja(C.Carbon,0,-.13f,0,1.58f,.12f,1.30f);
            JardineraAlta(m,0,.12f,0,1.48f,.97f,8.2f,false);
        },t=>new Vector3(4.81f,Mathf.Lerp(4.42f,7.07f,IdaYVuelta(t+3.1f,21f)),76.8f),
            CajaMovil(0,0,0,1.82f,.24f,1.38f),CajaMovil(0,.50f,0,1.49f,.76f,.99f));
        Mariposa(42.15f,-1,0f);
        Mariposa(84.25f,1,1.3f);
        Banderines(g,44.00f);
        Banderines(g,79.62f);
    }

    void TiendaDeBagels(GeometriaCalle g)
    {
        const float entrada=29.50f,salida=95.10f,ancho=14.5f,puertaX=.73f,puertaAncho=2.40f;
        const float centro=(entrada+salida)/2,altoPuerta=3.36f;
        Sandstone(g,0,centro,ancho,salida-entrada,.076f);
        g.Caja(C.Madera,0,4.96f,centro,ancho,.12f,salida-entrada,true);
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.LadrilloMuelle,lado*7.1f,2.72f,centro,.44f,5.42f,salida-entrada,true);
            g.Caja(C.Crema,lado*6.85f,2.31f,centro,.094f,4.52f,salida-entrada);
        }
        foreach(float frente in new[] {entrada,salida})
        {
            float bordeIzquierdo=puertaX-puertaAncho*.5f, bordeDerecho=puertaX+puertaAncho*.5f;
            float vidrioZ=frente+(frente==entrada?-.18f:.18f);
            Ventanal(-7.23f,bordeIzquierdo,frente,vidrioZ);
            Ventanal(bordeDerecho,7.23f,frente,vidrioZ);
            g.Caja(C.LadrilloMuelle,0,4.38f,frente,ancho,2.04f,.36f,true);
            foreach(float borde in new[] {bordeIzquierdo,bordeDerecho})
                g.Caja(C.VerdeTaller,borde,1.70f,vidrioZ,.12f,3.40f,.24f);
            g.Caja(C.Luz,puertaX,3.30f,vidrioZ,puertaAncho,.071f,.17f);
            g.Caja(C.Piedra,puertaX,.075f,vidrioZ,puertaAncho,.13f,.64f);
        }
        Placa(g,"HUDSON BAGELS",puertaX,4.09f,entrada-.225f,5.2f,.64f,C.Carbon);
        Placa(g,"BAKERY · EXIT",puertaX,3.63f,salida-.225f,2.85f,.36f,C.Carbon);
        for(int i=0;i<15;i++)
        {
            float x=(i-7)*.785f;
            g.Caja(i%2==0?C.Crema:C.ToldoVerde,x,3.54f,28.96f,.78f,.105f,1.02f);
        }
        foreach(float lado in new[] {-1f,1f})
        {
            g.Caja(C.VerdeTaller,lado*6.79f,.68f,centro,.092f,1.30f,salida-entrada-.32f);
            g.Caja(C.Piedra,lado*6.73f,1.36f,centro,.14f,.10f,salida-entrada-.40f);
            g.Caja(C.Oxido,lado*6.75f,3.38f,centro,.115f,.18f,salida-entrada-.46f);
            for(int i=0;i<9;i++)
            {
                float p=33.55f+i*6.88f;
                g.Caja(C.Madera,lado*6.73f,2.52f,p,.093f,1.03f,1.47f);
                g.Caja(i%2==0?C.Crema:C.ToldoAzul,lado*6.663f,2.52f,p,.057f,.89f,1.31f);
                for(int n=0;n<3;n++)
                    g.Caja(i%2==0?C.Oxido:C.Crema,lado*6.628f,2.29f+n*.094f,p,.022f,.028f,.52f-n*.06f);
            }
        }
        for(int i=0;i<8;i++)
        {
            Transform lampara=ArteDelVuelo.Nodo(raiz,"Luz cálida de la panadería",new Vector3(0,4.065f,35.55f+i*7.40f));
            lampara.localRotation=Quaternion.Euler(90f,0f,0f);
            Light luz=lampara.gameObject.AddComponent<Light>();
            luz.type=LightType.Spot;
            luz.color=new Color(1f,.81f,.61f);
            luz.intensity=3.35f;
            luz.range=8.4f;
            luz.spotAngle=108f;
            luz.shadows=LightShadows.None;
        }
        Isla(1.71f,50.9f);
        Isla(-1.67f,73.4f);
        for(int i=0;i<8;i++)
        {
            float z=35.55f+i*7.40f;
            g.Caja(C.Carbon,0,4.58f,z,.078f,.70f,.085f);
            g.Caja(C.Oxido,0,4.25f,z,1.16f,.135f,.46f);
            g.Caja(C.Luz,0,4.17f,z,.93f,.055f,.30f);
            if(i%2==0)
            {
                float x=(i%4==0?-1:1)*3.94f;
                g.Caja(C.Madera,x,.59f,z,2.86f,1.10f,4.42f,true);
                g.Caja(C.Crema,x,1.189f,z,3.02f,.13f,4.58f);
                g.Caja(C.Carbon,x,1.24f,z+.89f,1.82f,.12f,1.67f);
                for(int fila=0;fila<3;fila++)
                for(int unidad=0;unidad<4;unidad++)
                    Bagel(x+(fila-1)*.43f,z+.31f+unidad*.366f,1.343f,
                        (fila+unidad)%3==0?C.Oxido:C.Madera);
                g.Caja(C.Vidrio,x,1.52f,z-.91f,1.77f,.56f,1.63f,true);
                g.Caja(C.AceroClaro,x,1.83f,z-.91f,1.85f,.055f,1.70f);
            }
            else
            {
                float lado=i%4==1?1f:-1f;
                g.Caja(C.Carbon,lado*6.66f,.47f,z,.18f,.61f,1.66f);
                for(int lama=0;lama<10;lama++)
                    g.Caja(C.AceroClaro,lado*6.545f,.47f,z+(lama-4.5f)*.143f,.09f,.49f,.035f);
            }
        }
        g.Caja(C.AceroClaro,-5.51f,1.57f,51.25f,2.24f,3.01f,4.20f,true);
        for (int i=0;i<3;i++)
        {
            g.Caja(C.Carbon,-4.40f,2.43f-i*.89f,51.21f,.19f,.60f,3.90f);
            g.Caja(C.Luz,-4.27f,2.47f-i*.89f,52.71f,.06f,.085f,.18f);
        }
        Comedor();
        Mostrador();
        Camarero();
        JardineraAlta(g,-4.49f,.075f,91.74f,1.81f,1.09f,10f);
        JardineraAlta(g,4.31f,.075f,33.80f,1.68f,1.03f,3f);

        void Comedor()
        {
            MesaConClientes(-4.83f,46.6f,1);
            MesaConClientes(4.76f,69.05f,3);
            MesaConClientes(-4.67f,87.6f,0);

            void MesaConClientes(float x,float z,int variante)
            {
                g.Caja(C.Carbon,x,.45f,z,.13f,.80f,.17f);
                g.Caja(C.Madera,x,.94f,z,1.31f,.108f,.86f,true);
                for(int lado=-1;lado<=1;lado+=2)
                {
                    float zz=z+lado*.825f;
                    g.Caja(C.Madera,x,.575f,zz,.48f,.10f,.48f);
                    g.Caja(C.VerdeTaller,x,.83f,zz+lado*.214f,.49f,.54f,.073f);
                    foreach(float pata in new[] {-.176f,.176f})
                    foreach(float fondo in new[] {-.18f,.18f})
                        g.Caja(C.Carbon,x+pata,.303f,zz+fondo,.053f,.48f,.056f);
                    var cliente=modelos.Persona(raiz,new Vector3(x,-.163f,zz+lado*.035f),lado>0?180f:0f,
                        (variante+(lado>0?1:0))%5,"Cliente comiendo un bagel",ModelosDeLaCiudad.Gesto.Comer);
                    Transform mano=cliente.EnMano("Bagel del cliente",0);
                    if(mano)
                    {
                        var pan=new GeometriaCalle(mano,acabados.Length);
                        AroDePan(pan,Vector3.zero,.071f);
                        mallas.Add(pan.Terminar(acabados));
                    }
                }
                g.Prisma(C.Crema,new Vector3(x-.36f,1.008f,z+.14f),.117f,.031f,10);
                g.Prisma(C.Crema,new Vector3(x+.34f,1.008f,z-.15f),.117f,.031f,10);
            }
        }

        void Mostrador()
        {
            const float x=-4.75f,z=35.55f;
            g.Caja(C.Carbon,-3.98f,1.31f,z-1.42f,.42f,.16f,.33f);
            g.Caja(C.AceroVerde,-4.03f,1.45f,z-1.38f,.34f,.18f,.058f);
            g.Caja(C.CristalClaro,-4.03f,1.465f,z-1.417f,.266f,.125f,.026f);
            modelos.Persona(raiz,new Vector3(x-1.09f,.077f,z-1.5f),90f,4,
                "Dependiente de la caja",ModelosDeLaCiudad.Gesto.Cobrar);
        }

        void Camarero()
        {
            const float z=60.4f, velocidad=1.48f, distancia=6.9f;
            camarero=new CruceProgramado(42f,distancia*.5f/velocidad+.14f,.02f);
            var empleado=modelos.Persona(raiz,new Vector3(-3.13f,.078f,z),90f,2,
                "Camarero cruzando con bandeja",ModelosDeLaCiudad.Gesto.Servir,ambiente:false);
            Transform mano=empleado.EnMano("Bandeja de servicio",0);
            Transform bandeja=null;
            if(mano)
            {
                bandeja=ArteDelVuelo.Nodo(mano,"Bandeja y pedido",Vector3.zero);
                var gBandeja=new GeometriaCalle(bandeja,acabados.Length);
                gBandeja.Prisma(C.Madera,Vector3.forward*.10f,.188f,.028f,12);
                gBandeja.Prisma(C.Crema,new Vector3(.064f,.075f,.13f),.051f,.115f,10);
                AroDePan(gBandeja,new Vector3(-.057f,.035f,.09f),.080f);
                mallas.Add(gBandeja.Terminar(acabados));
            }
            float Avance(float t)=>Mathf.Min(distancia,velocidad*CruceProgramado.DistanciaRampa(camarero.TiempoEnMarcha(t),.27f));
            movimientos.Add(new Movimiento {
                nodo=empleado.Raiz,
                anterior=empleado.Raiz.localPosition,
                recorrido=t=>new Vector3(-3.13f+Avance(t),.078f,z),
                cajas=new[]{CajaMovil(0,.84f,0,.40f,1.69f,.39f)},
                orientar=t=>
                {
                    float avance=Avance(t);
                    float marcha=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(0,.28f,avance))*
                        Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(distancia,distancia-.36f,avance));
                    empleado.Animar(t,marcha,avance);
                    if(bandeja) bandeja.rotation=Quaternion.Euler(0,90,0);
                }
            });
        }

        void AroDePan(GeometriaCalle geo,Vector3 p,float radio)
        {
            for(int i=0;i<10;i++)
            {
                float a=i*Mathf.PI*.2f, b=(i+1)*Mathf.PI*.2f;
                Vector3 Aro(float angulo)=>p+new Vector3(Mathf.Cos(angulo),0,Mathf.Sin(angulo))*radio*.68f;
                geo.Barra(i%4==0?C.Madera:C.Oxido,Aro(a),Aro(b),radio*.57f,radio*.47f);
            }
        }

        void Isla(float x,float z)
        {
            g.Caja(C.Madera,x,.59f,z,2.02f,1.10f,1.40f,true);
            g.Caja(C.Crema,x,1.18f,z,2.13f,.14f,1.51f);
            for(int lado=-1;lado<=1;lado+=2)
            {
                g.Caja(C.Oxido,x+lado*.73f,1.92f,z,.09f,1.37f,.12f);
                g.Caja(C.Oxido,x+lado*.73f,1.92f,z+.50f,.09f,1.37f,.12f);
            }
            g.Caja(C.Vidrio,x,1.92f,z+.50f,1.54f,1.27f,.10f,true);
            g.Caja(C.Carbon,x,2.57f,z+.22f,1.64f,.09f,.66f);
            for(int i=0;i<5;i++)
                Bagel(x+(i-2)*.24f,z+.13f,1.38f,i%2==0?C.Oxido:C.Madera);
        }

        void Ventanal(float a,float b,float z,float cara)
        {
            float c=(a+b)*.5f, w=b-a;
            g.Caja(C.LadrilloMuelle,c,.53f,z,w,1.06f,.35f,true);
            g.Caja(C.Vidrio,c,2.19f,cara,w,2.34f,.18f,true);
            g.Caja(C.Crema,c,1.085f,cara,w,.11f,.30f);
            for(int i=0;i<=4;i++)
                g.Caja(C.VerdeTaller,Mathf.Lerp(a,b,i/4f),2.21f,cara,.087f,2.37f,.20f);
        }

        void Bagel(float x,float z,float y,C acabado)
        {
            for(int n=0;n<8;n++)
            {
                Vector3 A(float p) => new Vector3(x+Mathf.Cos(p)*.115f,y,z+Mathf.Sin(p)*.115f);
                g.Barra(acabado,A(n*Mathf.PI/4f),A((n+1)*Mathf.PI/4f),.083f,.076f);
            }
        }
    }

    void Mariposa(float z,float sentido,float desfaseLocal)
    {
        Transform cuerpo=Pieza("Mariposa monarca",m=>
        {
            m.Caja(C.Carbon,0,0,0,.068f,.063f,.37f);
            foreach(float lado in new[] {-1f,1f})
                m.Barra(C.Carbon,new Vector3(0,.026f,.141f),new Vector3(lado*.091f,.091f,.28f),.015f,.014f);
        },t=>
        {
            return new Vector3(sentido*1.46f,7.01f+Mathf.Sin(t*2f+desfaseLocal)*.08f,
                z+Mathf.Cos(t*.72f+desfaseLocal)*1.12f);
        },CajaMovil(0,0,0,.31f,.13f,.34f));
        var alas=new Transform[2];
        for(int i=0;i<alas.Length;i++)
        {
            float lado=i==0?-1:1;
            var ala=ArteDelVuelo.Nodo(cuerpo,"Ala de monarca",new Vector3(lado*.024f,0,0));
            var m=new GeometriaCalle(ala,acabados.Length);
            Poligono(C.Carbon,new Vector3(lado*.29f,0,.255f),new Vector3(lado*.46f,0,.036f),new Vector3(lado*.26f,0,-.175f),0);
            Poligono(C.Oxido,new Vector3(lado*.264f,0,.211f),new Vector3(lado*.374f,0,.029f),new Vector3(lado*.23f,0,-.129f),.010f);
            gPuntos(m,lado);
            mallas.Add(m.Terminar(acabados));
            alas[i]=ala;

            void Poligono(C color,Vector3 a,Vector3 b,Vector3 c,float alto)
            {
                Vector3 d=new Vector3(0,alto,-.086f);
                a.y=b.y=c.y=alto;
                m.Superficie(color,d,a,b,c);
                a.y=b.y=c.y=-alto-.010f;
                d.y=a.y;
                m.Superficie(color,d,c,b,a);
            }
        }
        Articular(t=>
        {
            float aleteo=Mathf.Sin(t*38f+desfaseLocal)*51f;
            cuerpo.localRotation=Quaternion.Euler(0,sentido*54f,Mathf.Sin(t*2f)*9f);
            alas[0].localRotation=Quaternion.Euler(0,0,aleteo);
            alas[1].localRotation=Quaternion.Euler(0,0,-aleteo);
        });

        static void gPuntos(GeometriaCalle m,float lado)
        {
            m.Caja(C.Crema,lado*.282f,.013f,.185f,.042f,.012f,.04f);
            m.Caja(C.Crema,lado*.398f,.013f,.023f,.038f,.012f,.04f);
        }
    }

    void Invernadero(GeometriaCalle g)
    {
        const float antes=46.50f, despues=74.94f, paredX=3.10f, alero=9.16f, pico=10.72f;
        const float largo=despues-antes, centro=(despues+antes)*.5f;
        var cristal=ArteDelVuelo.Nodo(raiz,"Cristales del invernadero",Vector3.zero);
        var vidrio=new GeometriaCalle(cristal,acabados.Length);
        for(int lado=-1;lado<=1;lado+=2)
        {
            float x=lado*paredX;
            g.Caja(C.VerdeTaller,x,Terraza+.22f,centro,.16f,.44f,largo,true);
            g.Caja(C.VerdeTaller,x,alero,centro,.17f,.17f,largo,true);
            g.Caja(C.AceroVerde,x,7.80f,centro,.075f,.079f,largo);
            g.Caja(C.VerdeTaller,lado*2.84f,8.59f,centro,.073f,.073f,largo);
            vidrio.Superficie(C.VidrioJardin,new Vector3(x,Terraza+.36f,antes),new Vector3(x,alero,antes),
                new Vector3(x,alero,despues),new Vector3(x,Terraza+.36f,despues));
            vidrio.Superficie(C.VidrioJardin,new Vector3(0,pico,antes),new Vector3(x,alero,antes),
                new Vector3(x,alero,despues),new Vector3(0,pico,despues));
            g.Colision(new Vector3(x,(Terraza+alero)*.5f,centro),new Vector3(.055f,alero-Terraza,largo));
            for(int k=0;k<=10;k++)
            {
                float z=Mathf.Lerp(antes,despues,k/10f);
                g.Caja(C.VerdeTaller,x,(Terraza+alero)*.50f,z,.125f,alero-Terraza,.13f);
                g.Barra(C.VerdeTaller,new Vector3(x,alero,z),new Vector3(0,pico,z),.13f,.13f);
                if(k%2==0 && k>0 && k<10)
                {
                    float centroMesa=z-.67f;
                    JardineraAlta(g,lado*(k==6?1.98f:2.26f),Terraza+.66f,centroMesa,1.11f,2.12f,k+lado);
                    g.Caja(C.Madera,lado*2.26f,Terraza+.65f,centroMesa,1.14f,.148f,2.17f,true);
                    g.Caja(C.Madera,lado*2.26f,Terraza+.26f,centroMesa,.63f,.56f,1.91f,true);
                }
            }
            foreach(float z in new[] {antes,despues})
            {
                float puerta=lado*1.72f;
                g.Caja(C.VerdeTaller,puerta,7.49f,z,.135f,3.33f,.137f,true);
                g.Caja(C.VerdeTaller,(x+puerta)*.5f,7.43f,z,1.39f,.104f,.105f);
                vidrio.Superficie(C.VidrioJardin,new Vector3(puerta,Terraza+.12f,z),new Vector3(x,Terraza+.12f,z),
                    new Vector3(x,alero,z),new Vector3(puerta,alero,z));
                vidrio.Faceta(C.VidrioJardin,new Vector3(0,pico,z),new Vector3(x,alero,z),new Vector3(0,alero,z));
                g.Colision(new Vector3((x+puerta)*.5f,7.47f,z),new Vector3(1.38f,3.25f,.066f));
                float ext=z==antes?-1:1;
                Vector3 bisagra=new Vector3(puerta,Terraza,z);
                Vector3 borde=bisagra+new Vector3(lado*.46f,0,ext*1.39f);
                foreach(float y in new[] {.09f,.84f,2.79f})
                    g.Barra(C.VerdeTaller,bisagra+Vector3.up*y,borde+Vector3.up*y,.095f,.106f,true);
                g.Barra(C.VerdeTaller,borde+Vector3.up*.085f,borde+Vector3.up*2.82f,.095f,.094f,true);
                vidrio.Superficie(C.VidrioJardin,bisagra+Vector3.up*.88f,borde+Vector3.up*.88f,
                    borde+Vector3.up*2.74f,bisagra+Vector3.up*2.74f);
            }
            for(int i=0;i<6;i++)
            {
                float z=51.2f+i*3.86f;
                float maceta=lado*2.57f;
                g.Prisma(C.Terracota,new Vector3(maceta,8.62f,z),.13f,.23f,7,.191f);
                g.Prisma(C.Tierra,new Vector3(maceta,8.738f,z),.166f,.020f,7);
                g.Barra(C.AceroVerde,new Vector3(lado*2.84f,8.57f,z),new Vector3(maceta,8.53f,z),.045f,.050f);
                Planta(g,maceta,8.75f,z,.18f,.42f,i+lado);
            }
        }
        mallas.Add(vidrio.Terminar(acabados));
        var renderer=cristal.GetComponent<MeshRenderer>();
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        g.Caja(C.VerdeTaller,0,pico,centro,.13f,.14f,largo);
        g.Caja(C.Carbon,0,9.24f,64.12f,3.54f,.20f,.31f);
        foreach(float x in new[] {-1.65f,1.65f})
            g.Caja(C.VerdeTaller,x,8.52f,64.1f,.062f,2.52f,.082f,true);
        foreach(float z in new [] {antes,despues})
        {
            g.Caja(C.VerdeTaller,0,alero,z,6.18f,.16f,.15f,true);
            g.Caja(C.VerdeTaller,0,(pico+alero)*.5f,z,.095f,pico-alero,.093f);
        }
    }

    static void JardineraAlta(GeometriaCalle g,float x,float y,float z,float w,float d,float semilla,bool solida=true)
    {
        g.Caja(C.Madera,x,y+.24f,z,w,.48f,d,solida);
        g.Caja(C.Tierra,x,y+.48f,z,w-.115f,.047f,d-.113f);
        foreach(int lado in new[] {-1,1})
        {
            g.Caja(C.Madera,x+lado*w*.5f,y+.48f,z,.092f,.12f,d+.11f);
            g.Caja(C.Madera,x,y+.48f,z+lado*d*.5f,w,.12f,.09f);
        }
        int n=Mathf.Max(3,Mathf.RoundToInt((w+d)*1.6f));
        for(int i=0;i<n;i++)
        {
            float xx=x+Mathf.Sin((i+semilla)*2.399f)*w*.36f;
            float zz=z+Mathf.Cos((i+semilla)*2.399f)*d*.33f;
            Planta(g,xx,y+.52f,zz,.178f+i%3*.022f,.34f+(i%3)*.14f,semilla+i);
        }
    }

    static void Planta(GeometriaCalle g,float x,float y,float z,float r,float h,float semilla)
    {
        Vector3 suelo=new Vector3(x,y,z);
        for(int i=0;i<4;i++)
        {
            float a=(semilla+i)*2.399f;
            Vector3 rama=new Vector3(Mathf.Sin(a)*r,h*(.45f+i*.155f),Mathf.Cos(a)*r);
            Vector3 hoja=suelo+rama;
            g.Barra(C.Hoja,suelo,hoja,.027f,.026f);
            Vector3 lateral=new Vector3(rama.z*.66f,0,-rama.x*.66f);
            Vector3 punta=hoja+new Vector3(rama.x*.91f,.08f,rama.z*.91f);
            g.Faceta(i%2==0?C.HojaClara:C.Hoja,hoja-lateral,hoja+lateral,punta);
            g.Faceta(i%2==0?C.HojaClara:C.Hoja,hoja+lateral,hoja-lateral,punta);
            if(i==3)
                g.Prisma(semilla%3<1?C.FlorMalva:semilla%3<2?C.Amarillo:C.Crema,hoja+Vector3.up*.05f,.042f,.086f,5,.078f);
        }
    }

    static void ArbolEnTina(GeometriaCalle g,float x,float y,float z,float escala)
    {
        g.Prisma(C.Terracota,new Vector3(x,y+.31f,z),.40f*escala,.60f,9,.51f*escala);
        g.Prisma(C.Tierra,new Vector3(x,y+.62f,z),.46f*escala,.044f,9,.46f*escala);
        var inicio=new Vector3(x,y+.58f,z);
        var centro=new Vector3(x+.04f,y+1.96f*escala,z-.06f);
        g.Barra(C.Madera,inicio,centro,.098f,.10f);
        for(int i=0;i<7;i++)
        {
            float a=i*2.399f;
            var rama=centro+new Vector3(Mathf.Sin(a)*.41f,i*.071f-.21f,Mathf.Cos(a)*.39f)*escala;
            g.Barra(C.Madera,centro-Vector3.up*.27f,rama,.051f,.048f);
            g.Prisma(i%2==0?C.Hoja:C.HojaClara,rama,.32f*escala,.45f*escala,7,.16f*escala);
            if(i%2==0)
                g.Prisma(C.Amarillo,rama+new Vector3(.20f,-.14f,.10f),.095f,.133f,6,.067f);
        }
        g.Colision(new Vector3(x,y+.35f,z),new Vector3(.78f*escala,.68f,.78f*escala));
    }

    static void DepositoDeAgua(GeometriaCalle g,float x,float z,float suelo)
    {
        foreach(int lado in new[] {-1,1})
        foreach(int fondo in new[] {-1,1})
        {
            float a=x+.49f*lado,b=z+.49f*fondo;
            g.Barra(C.Carbon,new Vector3(a+lado*.22f,suelo,b+fondo*.22f),new Vector3(a,suelo+1.4f,b),.082f,.081f);
            g.Barra(C.Carbon,new Vector3(a,suelo+.12f,b),new Vector3(a,suelo+1.26f,b-fondo*.95f),.055f,.056f);
        }
        g.Prisma(C.Madera,new Vector3(x,suelo+2.21f,z),.89f,1.66f,12,.84f);
        g.Prisma(C.Carbon,new Vector3(x,suelo+3.24f,z),.92f,.44f,12,.16f);
        for(int aro=0;aro<3;aro++)
            g.Prisma(C.AceroClaro,new Vector3(x,suelo+1.52f+aro*.58f,z),.902f-aro*.010f,.083f,12);
    }

    void Ventilador(GeometriaCalle g,float x,float z)
    {
        g.Caja(C.AceroClaro,x,Terraza+.43f,z,1.23f,.85f,1.12f,true);
        g.Prisma(C.Carbon,new Vector3(x,Terraza+.903f,z),.48f,.10f,10,.45f);
        Transform rotor=Pieza("Ventilador de cubierta",m=>
        {
            for(int i=0;i<4;i++)
            {
                float a=i*Mathf.PI*.5f;
                m.Barra(C.AceroClaro,Vector3.zero,new Vector3(Mathf.Sin(a)*.40f,0,Mathf.Cos(a)*.40f),.125f,.041f);
            }
        },_=>new Vector3(x,Terraza+.972f,z));
        Articular(t=>rotor.localRotation=Quaternion.Euler(0,t*129f,0));
    }

    void Banderines(GeometriaCalle g,float z)
    {
        float y=9.50f;
        foreach(int lado in new[] {-1,1})
            g.Caja(C.VerdeTaller,lado*6.11f,(Terraza+y)*.5f,z,.077f,y-Terraza,.075f);
        Pieza("Banderines al viento",m=>
        {
            for(int i=0;i<17;i++)
            {
                const float extremo=6.11f;
                float x=Mathf.Lerp(-extremo,extremo,i/17f);
                float siguiente=Mathf.Lerp(-extremo,extremo,(i+1)/17f);
                float Cota(float xx)=>-.64f*(1-(xx/extremo)*(xx/extremo));
                float cota=Cota(x);
                Vector3 a=new Vector3(x,cota,0), b=new Vector3(siguiente,Cota(siguiente),0);
                m.Barra(C.Carbon,a,b,.027f,.027f);
                if(i==16) continue;
                C color=i%3==0?C.Oxido:i%3==1?C.Amarillo:C.AceroVerde;
                var punta=new Vector3(x+.24f,cota-.393f,.146f);
                var lado=a+Vector3.right*.46f;
                m.Faceta(color,lado,a,punta);
                m.Faceta(color,a,lado,punta);
            }
        },_=>new Vector3(0,y,z));

    }
}
