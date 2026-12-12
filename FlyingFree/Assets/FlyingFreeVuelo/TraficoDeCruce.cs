using UnityEngine;
using C = AcabadoCalle;

internal sealed class TraficoDeCruce
{
    const float Velocidad = 6.1f, Rampa = .68f, Inicio = 14.7f, Frenado = 5.1f;

    internal readonly struct Calle
    {
        internal readonly float Z, Suelo, Adelanto, VelocidadPropia;
        internal readonly int Sentido, Librea;
        internal readonly bool Reparto;

        internal Calle(float z, int sentido, bool reparto = false, float suelo = .034f, float adelanto = .08f, int librea = -1, float velocidadPropia = 0f)
        {
            Z = z;
            Sentido = sentido;
            Reparto = reparto;
            Suelo = suelo;
            Adelanto = adelanto;
            Librea = librea;
            VelocidadPropia = velocidadPropia;
        }
    }

    sealed class Vehiculo
    {
        internal Calle calle;
        internal Transform nodo;
        internal Mesh malla;
        internal Vector3 anterior;
        internal Quaternion giroAnterior;
        internal Circuito circuito;
        internal float relojCircuito, tiempoPrevio, velocidad, esperaPorTrafico;
        internal bool iniciado;
        internal CruceProgramado salida;
    }

    readonly Transform raiz;
    readonly System.Collections.Generic.List<float> pasosCerrados=new();
    readonly Vehiculo[] coches;
    readonly System.Collections.Generic.List<Vehiculo> circulacion = new();

    internal TraficoDeCruce(Transform raiz, Material[] materiales, ModelosDeLaCiudad modelos, float tiempo,
        System.Action<Transform,string,Vector3,float,float> rotulo, params Calle[] cruces)
    {
        this.raiz = raiz;
        coches = new Vehiculo[cruces.Length];
        for (int i = 0; i < cruces.Length; i++)
        {
            Calle calle = cruces[i];
            var inicio = new Vector3(-calle.Sentido * Inicio, calle.Suelo, calle.Z);
            float velocidad=calle.Reparto?calle.Librea switch {0=>3.55f,1=>4.35f,3=>4.30f,_=>Velocidad}:Velocidad;
            if(calle.VelocidadPropia>0) velocidad=calle.VelocidadPropia;
            var coche = new Vehiculo { calle = calle, anterior = inicio, velocidad=velocidad,
                salida = new CruceProgramado(calle.VelocidadPropia>0?82f:55f, Inicio / velocidad + Rampa * .5f, calle.Adelanto) };
            if (calle.Reparto)
            {
                coche.nodo = ArteDelVuelo.Nodo(raiz, "Furgón de reparto", inicio);
                coche.nodo.localRotation = Quaternion.Euler(0, -calle.Sentido * 90f, 0);
                var geometria = new GeometriaCalle(coche.nodo, materiales.Length);
                int librea=calle.Librea >= 0 ? calle.Librea : 0;
                Furgon(geometria,librea,rotulo);
                coche.malla = geometria.Terminar(materiales);
                modelos.FarosDeCamion(coche.nodo);
            }
            else coche.nodo = modelos.Taxi(raiz, inicio, calle.Sentido * 90f, "Taxi en circulación");
            coches[i] = coche;
        }
        Colocar(tiempo);
    }

    internal void Circular(ModelosDeLaCiudad modelos, float oeste, float este, float sur, float norte, float fase, float suelo = .034f)
    {
        var circuito = new Circuito(oeste,este,sur,norte,fase,suelo);
        (Vector3 punto, Quaternion giro) = circuito.Evaluar(0);
        Transform taxi = modelos.Taxi(raiz,punto,giro.eulerAngles.y,"Taxi de la avenida");
        circulacion.Add(new Vehiculo { nodo=taxi, anterior=punto, giroAnterior=giro, circuito=circuito });
    }

    sealed class Circuito
    {
        readonly float oeste, este, sur, norte, curva, arco, longitud, fase, suelo;

        internal Circuito(float oeste,float este,float sur,float norte,float fase,float suelo)
        {
            this.oeste=oeste; this.este=este; this.sur=sur; this.norte=norte; this.fase=fase; this.suelo=suelo;
            curva=Mathf.Min(3.55f,(este-oeste)*.46f,(norte-sur)*.46f);
            arco=curva*Mathf.PI*.5f;
            longitud=2*(este-oeste+norte-sur-4*curva)+4*arco;
        }

        internal (Vector3,Quaternion) Evaluar(float tiempo)
        {
            float recorrido=Mathf.Repeat(tiempo*3.35f+fase,longitud);
            Vector2 origen=new Vector2(oeste+curva,sur), rumbo=Vector2.right;
            for (int lado=0;lado<4;lado++)
            {
                float recta=(lado%2==0?este-oeste:norte-sur)-2*curva;
                if (recorrido<=recta) return Pose(origen+rumbo*recorrido,rumbo);
                origen+=rumbo*recta;
                recorrido-=recta;
                Vector2 siguiente=new Vector2(-rumbo.y,rumbo.x);
                if (recorrido<=arco)
                {
                    float angulo=recorrido/curva;
                    return Pose(origen+curva*(rumbo*Mathf.Sin(angulo)+siguiente*(1-Mathf.Cos(angulo))),
                        rumbo*Mathf.Cos(angulo)+siguiente*Mathf.Sin(angulo));
                }
                recorrido-=arco;
                origen+=curva*(rumbo+siguiente);
                rumbo=siguiente;
            }
            return Pose(origen,rumbo);
        }

        (Vector3,Quaternion) Pose(Vector2 p,Vector2 rumbo) =>
            (new Vector3(p.x,suelo,p.y),Quaternion.LookRotation(new Vector3(rumbo.x,0,rumbo.y)));
    }

    internal void Anticipar(float z, float velocidad, float tiempo)
    {
        foreach (var coche in coches)
            coche.salida.Anticipar(raiz.position.z + coche.calle.Z - z, velocidad, tiempo);
    }

    internal void Reiniciar()
    {
        foreach (var coche in coches)
        {
            coche.salida.Reiniciar();
            coche.esperaPorTrafico=0;
            coche.tiempoPrevio=0;
            coche.iniciado=false;
        }
        foreach (var coche in circulacion)
        {
            coche.iniciado=false;
            coche.relojCircuito=0;
        }
        Colocar(0);
        Colocar(0);
    }

    internal void AbrirCirculacion() => pasosCerrados.Clear();
    internal void DetenerEnCruce(float z) => pasosCerrados.Add(z);

    internal bool CruzanVehiculos(float z,float tiempo)
    {
        foreach(var coche in coches)
        {
            if(Mathf.Abs(coche.calle.Z-z)>4f) continue;
            float t=coche.salida.TiempoEnMarcha(tiempo)-coche.esperaPorTrafico;
            if(t>0f && t<(Inicio+10f)/coche.velocidad+Rampa*.5f) return true;
        }
        return false;
    }

    internal void Desvincular()
    {
        foreach (var coche in coches)
            if (coche.malla) Object.Destroy(coche.malla);
    }

    internal void Colocar(float tiempo)
    {
        foreach (var coche in coches)
        {
            coche.anterior = coche.nodo.localPosition;
            coche.giroAnterior = coche.nodo.localRotation;
            Calle calle = coche.calle;
            float dt = Intervalo(coche,tiempo);
            float marcha = coche.salida.TiempoEnMarcha(tiempo)-coche.esperaPorTrafico;
            float metros = coche.velocidad * CruceProgramado.DistanciaRampa(marcha, Rampa);
            float salida = Inicio + 26.0f;
            if (metros > salida)
            {
                float t = Mathf.Clamp01((metros - salida) / (Frenado * 2f));
                metros = salida + Frenado * (2f * t - t * t);
            }
            float x = calle.Sentido * (metros - Inicio);
            float altura = calle.Suelo > .1f
                ? Mathf.Lerp(calle.Suelo, .034f, Mathf.InverseLerp(6.25f, 8.80f, Mathf.Abs(x))) : calle.Suelo;
            var destino = new Vector3(x, altura, calle.Z);
            if (marcha > 0 && (destino-coche.anterior).sqrMagnitude > .000001f &&
                (Ocupado(coche,destino,coche.giroAnterior)||TaxiConPreferencia(coche,destino)))
            {
                coche.esperaPorTrafico+=dt;
                continue;
            }
            coche.nodo.localPosition = destino;
        }
        foreach (var coche in circulacion)
        {
            coche.anterior=coche.nodo.localPosition;
            coche.giroAnterior=coche.nodo.localRotation;
            float dt=Intervalo(coche,tiempo);
            Vector3 rumbo=coche.nodo.localRotation*Vector3.forward;
            float z=coche.anterior.z;
            bool detener=false;
            if(Mathf.Abs(coche.anterior.x)<6.2f)
                foreach(float paso in pasosCerrados)
                {
                    float d=(paso-z)*Mathf.Sign(rumbo.z);
                    if(Mathf.Abs(rumbo.z)>.75f && d>2.65f && d<3.65f) { detener=true; break; }
                }
            (Vector3 posicion, Quaternion giro)=coche.circuito.Evaluar(coche.relojCircuito+dt);
            if (detener || Ocupado(coche,posicion,giro)) continue;
            coche.relojCircuito+=dt;
            coche.nodo.SetLocalPositionAndRotation(posicion,giro);
        }
    }

    static float Intervalo(Vehiculo coche,float tiempo)
    {
        float dt=coche.iniciado?Mathf.Max(0,tiempo-coche.tiempoPrevio):0;
        coche.tiempoPrevio=tiempo;
        coche.iniciado=true;
        return dt;
    }

    bool Ocupado(Vehiculo coche,Vector3 destino,Quaternion giro)
    {
        foreach (var otro in coches)
            if (otro!=coche && otro?.nodo && Solapan(coche,destino,giro,otro)) return true;
        foreach (var otro in circulacion)
            if (otro!=coche && Solapan(coche,destino,giro,otro)) return true;
        return false;
    }

    bool TaxiConPreferencia(Vehiculo coche,Vector3 destino)
    {
        foreach(var taxi in circulacion)
        {
            if((taxi.nodo.localPosition-destino).sqrMagnitude>144f) continue;
            bool ocupadoAntes=false,ocuparia=false;
            for(int i=1;i<=7;i++)
            {
                (Vector3 p,Quaternion giro)=taxi.circuito.Evaluar(taxi.relojCircuito+i*.37f);
                ocupadoAntes|=Solapan(coche,coche.anterior,coche.giroAnterior,taxi,p,giro);
                ocuparia|=Solapan(coche,destino,coche.giroAnterior,taxi,p,giro);
            }
            if(ocuparia&&!ocupadoAntes) return true;
        }
        return false;
    }

    static bool Solapan(Vehiculo coche,Vector3 destino,Quaternion giro,Vehiculo otro) =>
        Solapan(coche,destino,giro,otro,otro.nodo.localPosition,otro.nodo.localRotation);

    static bool Solapan(Vehiculo coche,Vector3 destino,Quaternion giro,Vehiculo otro,Vector3 puntoOtro,Quaternion giroOtro)
    {
        Vector3 distancia=puntoOtro-destino;
        if (distancia.sqrMagnitude>25f) return false;
        Vector3 a=giro*Vector3.right,b=giro*Vector3.forward;
        Vector3 c=giroOtro*Vector3.right,d=giroOtro*Vector3.forward;
        float largoA=coche.calle.Reparto?2.31f:2.17f,largoB=otro.calle.Reparto?2.31f:2.17f;
        const float semiancho=1.02f;
        return Cruza(a) && Cruza(b) && Cruza(c) && Cruza(d);

        bool Cruza(Vector3 eje)
        {
            float radio=semiancho*(Mathf.Abs(Vector3.Dot(a,eje))+Mathf.Abs(Vector3.Dot(c,eje)))+
                largoA*Mathf.Abs(Vector3.Dot(b,eje))+largoB*Mathf.Abs(Vector3.Dot(d,eje));
            return Mathf.Abs(Vector3.Dot(distancia,eje))<radio;
        }
    }

    internal float Impacto(Vector3 desde, Vector3 avance, float radio)
    {
        Vector3 p = raiz.InverseTransformPoint(desde);
        float golpe = float.PositiveInfinity;
        foreach (var coche in coches) Probar(coche);
        foreach (var coche in circulacion) Probar(coche);
        return golpe;

        void Probar(Vehiculo coche)
        {
            Vector3 llegada=coche.nodo.localPosition;
            float margen=2.40f+radio;
            if (p.z+Mathf.Abs(avance.z)+margen<Mathf.Min(llegada.z,coche.anterior.z) ||
                p.z-Mathf.Abs(avance.z)-margen>Mathf.Max(llegada.z,coche.anterior.z) ||
                p.x+Mathf.Abs(avance.x)+margen<Mathf.Min(llegada.x,coche.anterior.x) ||
                p.x-Mathf.Abs(avance.x)-margen>Mathf.Max(llegada.x,coche.anterior.x)) return;
            Quaternion inverso=Quaternion.Inverse(coche.giroAnterior);
            Vector3 inicio = inverso * (p - coche.anterior);
            Vector3 relativo = inverso * (avance - (coche.nodo.localPosition - coche.anterior));
            float alcance = relativo.magnitude;

            if (coche.calle.Reparto)
            {
                Toque(new Bounds(new Vector3(0,1.33f,.54f),new Vector3(1.83f,1.94f,2.50f)));
                Toque(new Bounds(new Vector3(0,.79f,-1.29f),new Vector3(1.72f,.81f,1.67f)));
                Toque(new Bounds(new Vector3(0,1.48f,-1.10f),new Vector3(1.65f,.68f,1.25f)));
                Toque(new Bounds(new Vector3(0,1.83f,-1.07f),new Vector3(1.74f,.088f,1.37f)));
            }
            else
            {
                Toque(new Bounds(new Vector3(0, .66f, 0), new Vector3(1.92f, .85f, 4.46f)));
                Toque(new Bounds(new Vector3(0, 1.39f, -.20f), new Vector3(1.60f, 1.09f, 2.62f)));
            }

            void Toque(Bounds caja)
            {
                caja.Expand(radio * 2f);
                if (caja.Contains(inicio)) golpe = 0;
                else if (alcance > .00001f && caja.IntersectRay(new Ray(inicio, relativo / alcance), out float toque) &&
                    toque <= alcance) golpe = Mathf.Min(golpe, toque / alcance * avance.magnitude);
            }
        }
    }

    static void Furgon(GeometriaCalle g,int librea,System.Action<Transform,string,Vector3,float,float> rotulo)
    {
        C color=librea switch {0=>C.Rojo,1=>C.CristalClaro,2=>C.ToldoVerde,3=>C.Amarillo,_=>C.Carbon};
        C acento=librea switch {0=>C.Crema,1=>C.Azul,2=>C.Amarillo,3=>C.Rojo,_=>C.Amarillo};
        string marca=librea switch {0=>"Coke",1=>"HUDSON FROZEN",2=>"MERCADONA",3=>"DHL",_=>"ESTRELLA GALICIA"};
        string detalle=librea switch {0=>"ICE COLD",1=>"REFRIGERATED",2=>"FRESH DELIVERY",3=>"EXPRESS LOGISTICS",_=>"CERVEZA"};
        bool blanco=librea!=3;
        float alto=librea==4?.165f:.205f;
        g.Caja(color,0,1.34f,.54f,1.84f,1.87f,2.52f);
        g.Caja(C.AceroClaro,0,2.28f,.54f,1.86f,.057f,2.55f);
        g.Caja(C.Carbon,0,.402f,.54f,1.86f,.085f,2.55f);
        g.Caja(C.AceroClaro,0,.383f,-.89f,1.25f,.19f,1.18f);
        g.Caja(color,0,.791f,-1.30f,1.74f,.79f,1.68f);
        g.Caja(color,0,1.818f,-1.11f,1.75f,.071f,1.36f);
        g.Caja(C.Carbon,0,.837f,-2.16f,1.02f,.266f,.081f);
        for(int i=0;i<5;i++)
            g.Caja(C.AceroClaro,0,.737f+i*.045f,-2.209f,.84f,.012f,.026f);
        if(librea==1)
        {
            g.Caja(C.Crema,0,2.04f,-.772f,1.13f,.365f,.28f);
            g.Caja(C.Carbon,0,2.04f,-.929f,.75f,.221f,.042f);
            for(int i=0;i<5;i++)
                g.Caja(C.AceroClaro,0,1.965f+i*.037f,-.955f,.69f,.011f,.027f);
        }
        foreach(float lado in new[] {-1f,1f})
        {
            float x=lado*.925f;
            if(librea!=0) g.Caja(acento,x,.78f,.54f,.023f,.23f,2.51f);
            g.Caja(acento,x,1.86f,.54f,.021f,.043f,2.48f);
            DecorarCaja(g,librea,x+lado*.022f);
            if(!blanco || librea==1) g.Caja(C.Carbon,x+lado*.013f,1.52f,.59f,.026f,.43f,2.07f);
            rotulo?.Invoke(g.Raiz,marca,new Vector3(x+lado*.039f,1.57f,.57f),-lado*90f,alto);
            rotulo?.Invoke(g.Raiz,detalle,new Vector3(x+lado*.039f,1.38f,.58f),-lado*90f,.078f);
            g.Caja(C.AceroClaro,x,2.14f,.54f,.038f,.033f,2.48f);
            g.Caja(C.AceroClaro,lado*.892f,1.093f,-1.34f,.026f,.036f,.19f);
            g.Caja(color,lado*.833f,1.48f,-1.743f,.075f,.67f,.103f);
            g.Caja(color,lado*.833f,1.48f,-.574f,.076f,.67f,.142f);
            g.Caja(color,lado*.836f,1.49f,-1.10f,.076f,.63f,.083f);
            g.Caja(C.Carbon,lado*.926f,.493f,-.79f,.14f,.104f,.43f);
            for(int i=0;i<3;i++)
                g.Caja(C.AceroClaro,lado*.935f,.551f,-.927f+i*.119f,.13f,.016f,.035f);
            g.Caja(C.Luz,lado*.67f,.832f,-2.189f,.244f,.16f,.064f);
            g.Caja(C.AceroClaro,lado*.23f,1.14f,-2.137f,.38f,.025f,.055f);
            g.Caja(C.Rojo,lado*.752f,.712f,1.831f,.174f,.298f,.064f);
            g.Caja(C.Crema,lado*.35f,.48f,1.875f,.30f,.065f,.029f);
            g.Caja(C.AceroClaro,lado*.64f,1.30f,1.831f,.071f,1.38f,.065f);
            for(int i=0;i<3;i++)
                g.Caja(C.Piedra,lado*.621f,.78f+i*.52f,1.871f,.204f,.055f,.030f);
        }
        g.Caja(C.Vidrio,0,1.48f,-1.10f,1.65f,.68f,1.25f);
        g.Caja(C.Carbon,0,1.51f,-1.738f,.049f,.599f,.037f);
        g.Caja(C.AceroClaro,0,1.177f,-1.752f,1.63f,.038f,.032f);
        g.Caja(C.AceroClaro,0,.756f,-2.253f,.397f,.145f,.037f);
        g.Caja(C.Carbon,0,.756f,-2.274f,.316f,.081f,.019f);

        g.Caja(C.Carbon,0,.49f,-2.14f,1.72f,.16f,.14f);
        g.Caja(C.Carbon,0,.52f,1.84f,1.79f,.15f,.14f);
        g.Caja(C.AceroClaro,0,.90f,-2.13f,.64f,.17f,.08f);
        g.Caja(C.Junta,0,1.34f,1.805f,.065f,1.56f,.025f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            g.Caja(C.Luz,lado*.62f,.85f,-2.14f,.34f,.18f,.077f);
            g.Caja(C.Rojo,lado*.76f,.85f,1.81f,.15f,.38f,.072f);
            g.Caja(C.Carbon,lado*.895f,1.48f,-.89f,.13f,.16f,.23f);
            foreach(float eje in new[] {-1.34f,1.25f})
            {
                var giro=Quaternion.Euler(0,0,90);
                g.Prisma(C.Carbon,new Vector3(lado*.875f,.313f,eje),.313f,.151f,12,-1,giro);
                g.Prisma(C.AceroClaro,new Vector3(lado*.952f,.313f,eje),.148f,.046f,10,-1,giro);
                g.Prisma(C.Junta,new Vector3(lado*.982f,.313f,eje),.092f,.023f,8,-1,giro);
                g.Prisma(C.AceroClaro,new Vector3(lado*.997f,.313f,eje),.040f,.026f,8,-1,giro);
            }
        }
    }
    static void DecorarCaja(GeometriaCalle g,int librea,float x)
    {
        void Trazo(C material,float y1,float z1,float y2,float z2,float ancho=.036f)
        {
            g.Barra(material,new Vector3(x,y1,z1),new Vector3(x,y2,z2),ancho,ancho);
        }
        switch(librea)
        {
            case 0:
                const int trozos=16;
                for(int i=0;i<trozos;i++)
                {
                    float t=(float)i/trozos, siguiente=(float)(i+1)/trozos;
                    float Y(float fraccion)=>.92f+Mathf.Sin(fraccion*Mathf.PI*2f)*.13f-fraccion*.06f;
                    Trazo(C.Crema,Y(t),-.65f+t*2.39f,Y(siguiente),-.65f+siguiente*2.39f,.061f);
                }
                break;
            case 1:
                foreach(float z in new[] {-.36f,1.45f})
                for(int i=0;i<3;i++)
                {
                    float a=Mathf.PI*i/3f;
                    float dy=Mathf.Sin(a)*.12f, dz=Mathf.Cos(a)*.12f;
                    Trazo(C.Crema,1.97f-dy,z-dz,1.97f+dy,z+dz);
                }
                break;
            case 2:
                Trazo(C.Crema,.97f,-.65f,.97f,1.73f,.13f);
                Trazo(C.Amarillo,.94f,-.65f,.94f,1.73f,.045f);
                g.Caja(C.Crema,x,1.96f,.55f,.038f,.20f,.30f);
                g.Caja(C.Rojo,x,1.97f,.55f,.058f,.102f,.172f);
                break;
            case 3:
                for(int i=0;i<3;i++)
                {
                    float y=.87f+i*.092f;
                    Trazo(C.Rojo,y,-.63f,y,1.72f,.047f);
                }
                break;
            default:
                for(int salto=0;salto<5;salto++)
                {
                    float a=salto*Mathf.PI*.4f, b=(salto+2)*Mathf.PI*.4f;
                    Trazo(C.Amarillo,1.97f+Mathf.Cos(a)*.126f,.55f+Mathf.Sin(a)*.126f,
                        1.97f+Mathf.Cos(b)*.126f,.55f+Mathf.Sin(b)*.126f,.029f);
                }
                break;
        }
    }
}


