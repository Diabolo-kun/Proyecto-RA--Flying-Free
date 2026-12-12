using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.XR;

[DisallowMultipleComponent]
public sealed class VueloFlyingFree : MonoBehaviour
{
    enum Estado { Menu, Controles, Introduccion, EsperaAgarre, Volando, Pausa, Resultado }

    [SerializeField] Camera camara;
    [SerializeField] Transform avion;
    [SerializeField] Texture2D logoMenu;
    [SerializeField] GameObject avionRayo, avionBrisa;
    [SerializeField] Material acabadoRayo, acabadoBrisa;
    [SerializeField] Shader shaderInterfaz, shaderHorizonte;
    [SerializeField] Material baseMate;
    [SerializeField] Mesh cuerpoGlobo, cuerdaGlobo;
    [SerializeField] Transform mapaOriginal;
    [SerializeField] Material asfalto, acera, pinturaAmarilla, pinturaBlanca, plumas;
    [SerializeField] GameObject arbol, pajaro;
    [SerializeField] RuntimeAnimatorController aleteo;
    [SerializeField] ManoEsqueletica manoIzquierda, manoDerecha;
    [SerializeField] Vector3 inicio = new Vector3(0, 2.35f, 10f);
    [SerializeField] float finDelParque = 83f;
    [SerializeField] Vector4[] objetivos;
    [SerializeField] float velocidadParque = 6.2f, velocidadCiudad = 8.3f;

    static readonly Vector3 OjosEnVuelo = new Vector3(0,.01f,.28f);
    const float RadioAgarre = .215f;
    const float CorteDeInicio = .20f, AbrirPlano = .26f, FinDelFundido = .48f;
    const string RecordDistancia="FlyingFree.Record.Distancia";
    const string RecordPuntos="FlyingFree.Record.Puntos";
    const float VelocidadLateral = 3.35f, VelocidadVertical = 2.10f;
    const float Aceleracion = 2.2f, Frenado = 5.2f;

    sealed class Agarre
    {
        internal Transform anclaje, mano, marca;
        internal ManoEsqueletica esqueleto;
        internal ManoEnAla enAla;
        internal LineRenderer aro, contorno;
        internal bool sujeto;
        internal int lado;
    }

    VistaQuest visor;
    InterfazDeVuelo interfaz;
    GlobosDeVuelo globos;
    PajarosEnRuta pajaros;
    CiudadSinFin ciudad;
    LuzDelVuelo luz;
    GestosDeVuelo gestos;
    Agarre[] agarres;
    AvionPilotable[] aviones;
    int seleccion;
    Material materialAgarre, materialContorno;
    Material[] materialesDeMano;
    Transform rig;
    Estado estado;
    Vector2 mando;
    float velocidad, tiempoVuelo, tiempoAmbiente, tiempoIntro;
    MusicaDeVuelo musica;
    SecuenciaDelParque secuencia;
    Vector3 posicion;
    bool comenzo, pilotajeXR, mirandoConRaton, capturado, planoDeInicioPreparado;
    Vector2 mirada;
    CursorLockMode bloqueoOriginal;
    bool cursorOriginal;
    AvionPilotable Elegido => aviones[seleccion];

    void Awake()
    {
        bloqueoOriginal=Cursor.lockState;
        cursorOriginal=Cursor.visible;
        rig = camara.transform.parent;
        visor = camara.GetComponent<VistaQuest>();
        luz = new LuzDelVuelo(camara);
        var arte = new ArteDelVuelo(shaderInterfaz);
        var cuaderno = new AvionPilotable(avion.GetChild(0), 0);
        aviones = new[] {cuaderno,
            new AvionPilotable(AvionPilotable.Montar(avionRayo, acabadoRayo, avion, cuaderno),1),
            new AvionPilotable(AvionPilotable.Montar(avionBrisa, acabadoBrisa, avion, cuaderno),2)};
        interfaz = new InterfazDeVuelo(camara, visor, arte, aviones,logoMenu,baseMate);
        AplicarSeleccion();
        pajaros = new PajarosEnRuta(transform, pajaro, plumas, aleteo);
        ciudad = new CiudadSinFin(transform, mapaOriginal, baseMate, asfalto, acera, pinturaAmarilla, pinturaBlanca, arbol, arte, shaderHorizonte, camara);
        globos = new GlobosDeVuelo(transform, arte, baseMate, cuerpoGlobo, cuerdaGlobo, objetivos, ciudad);
        musica=new MusicaDeVuelo(gameObject);
        secuencia=new SecuenciaDelParque(mapaOriginal);
        if(shaderHorizonte) camara.farClipPlane=610f;
        gestos = new GestosDeVuelo();

        RenderSettings.fog = true;
        RenderSettings.fogColor = LuzDelVuelo.Bruma;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 99f;
        RenderSettings.fogEndDistance = 244f;

        materialContorno = MaterialDeAgarre(arte, 3970);
        materialAgarre = MaterialDeAgarre(arte, 3971);
        agarres = new Agarre[2];
        materialesDeMano=ManoEnAla.Materiales(manoIzquierda.GetComponent<SkinnedMeshRenderer>().sharedMaterial);
        for (int i = 0; i < agarres.Length; i++)
        {
            int lado = i == 0 ? -1 : 1;
            var anclaje = ArteDelVuelo.Nodo(avion, i == 0 ? "Agarre izquierdo" : "Agarre derecho",
                new Vector3(lado * .14f, .043f, .33f));
            var marca = ArteDelVuelo.Nodo(anclaje, "Indicador visible", new Vector3(0,.016f,0));
            var contorno = arte.Marca(marca, materialContorno, .016f);
            var aro = arte.Marca(marca, materialAgarre, .008f);
            contorno.startColor = contorno.endColor = new Color(.035f,.09f,.11f,.99f);
            interfaz.EtiquetaDeAgarre(marca, i == 0 ? "IZQ" : "DER");
            ManoEsqueletica esqueleto = Instantiate(i == 0 ? manoIzquierda : manoDerecha, anclaje, false);
            esqueleto.GetComponent<SkinnedMeshRenderer>().sharedMaterials=
                new[] {materialesDeMano[0],materialesDeMano[1],materialesDeMano[2]};
            var agarre = new Agarre { anclaje = anclaje, marca = marca, aro = aro, contorno = contorno,
                enAla=new ManoEnAla(anclaje,materialesDeMano,lado),
                mano = esqueleto.transform, esqueleto = esqueleto, lado = lado };
            agarre.enAla.Renderer.enabled=false;
            agarre.mano.gameObject.SetActive(false);
            agarres[i] = agarre;
        }

        MenuPrincipal();
    }

    static Material MaterialDeAgarre(ArteDelVuelo arte, int orden)
    {
        var material = arte.Plano(Color.white);
        material.SetFloat("_PruebaProfundidad", (float)UnityEngine.Rendering.CompareFunction.Always);
        material.renderQueue = orden;
        return material;
    }

    void Update()
    {
        bool volver = Input.GetKeyDown(KeyCode.Escape) || (visor.Activa && VistaQuest.VolverPulsado());
        if (volver)
        {
            if (estado == Estado.Menu) visor.Colocar(Vector3.zero, Quaternion.identity);
            else if (comenzo && (estado == Estado.Volando || estado == Estado.Pausa)) Finalizar(false);
            else MenuPrincipal();
            return;
        }

        float dt = Mathf.Min(Time.deltaTime,.05f);
        if (estado == Estado.Menu || estado == Estado.Controles || estado == Estado.Resultado)
        {
            if(estado!=Estado.Resultado) Ambiente(dt);
            if(estado==Estado.Menu) secuencia.Plegar(tiempoAmbiente);
            Seleccionar(interfaz.Elegir());
            return;
        }
        if (estado == Estado.Introduccion)
        {
            Ambiente(dt);
            ActualizarIntroduccion(dt);
            return;
        }

        pilotajeXR |= visor.Activa;
        if(!pilotajeXR && Input.GetKeyDown(KeyCode.Space) &&
            (estado==Estado.Volando || estado==Estado.Pausa))
        {
            Pausar(estado==Estado.Volando);
            MostrarManosPC();
            return;
        }
        if (!pilotajeXR && estado==Estado.Pausa) return;
        Vector2 entrada = pilotajeXR ? ActualizarAgarres() : ActualizarTeclado();
        if (estado == Estado.Pausa) return;
        Ambiente(dt);
        Simular(entrada,dt);
    }

    void Ambiente(float dt)
    {
        tiempoAmbiente+=dt;
        ciudad.AnimarAmbiente(tiempoAmbiente);
        ActualizarHora(tiempoVuelo);
    }

    void ActualizarHora(float reloj)
    {
        luz.ActualizarAmbiente(tiempoAmbiente,reloj);
        ciudad.Iluminar(luz.Noche,camara.transform.position);
    }

    void Pausar(bool pausa)
    {
        if (pausa)
        {
            estado=Estado.Pausa;
            interfaz.Aviso(pilotajeXR?"Agarra el avión para reanudar":"Pulsa Espacio para reanudar");
        }
        else
        {
            estado=Estado.Volando;
            interfaz.Aviso("");
        }
        musica.Pausar(pausa);
        pajaros.Pausar(pausa);
        globos.Pausar(pausa);
    }

    void LateUpdate()
    {
        MirarConRaton();
        luz.ActualizarCosta(rig.position.z+ciudad.Origen);
        if (estado == Estado.EsperaAgarre || estado == Estado.Pausa) PresentarMarcas();
        if (!pilotajeXR || (estado != Estado.EsperaAgarre && estado != Estado.Volando && estado != Estado.Pausa)) return;
        PresentarMano(XRController.leftHand, agarres[0]);
        PresentarMano(XRController.rightHand, agarres[1]);
    }

    void MirarConRaton()
    {
        if(visor.Activa)
        {
            if(capturado) CapturarRaton(false);
            mirandoConRaton=false;
            return;
        }
        if(estado==Estado.Introduccion)
        {
            if(capturado) CapturarRaton(false);
            mirandoConRaton=false;
            return;
        }
        var raton=Mouse.current;
        bool enVuelo=estado==Estado.EsperaAgarre ||
            estado==Estado.Volando || estado==Estado.Pausa;
        bool directo=enVuelo || (estado==Estado.Menu && raton?.rightButton.isPressed==true);
        bool mirar=Application.isFocused && directo;
        if(!mirar)
        {
            if(capturado) CapturarRaton(false);
            if(mirandoConRaton && estado==Estado.Menu) camara.transform.localRotation=Quaternion.identity;
            if(!enVuelo) mirada=Vector2.zero;
            mirandoConRaton=false;
            return;
        }

        bool conservar=mirandoConRaton;
        if(!capturado) CapturarRaton(true);
        mirandoConRaton=true;
        if(raton!=null && conservar) GirarCabeza(raton.delta.ReadValue());
        else GirarCabeza(Vector2.zero);
    }

    void GirarCabeza(Vector2 pixeles)
    {
        mirada.x=Mathf.Repeat(mirada.x+pixeles.x*.14f+180f,360f)-180f;
        mirada.y=Mathf.Clamp(mirada.y-pixeles.y*.14f,-82f,82f);
        camara.transform.localRotation=Quaternion.Euler(mirada.y,mirada.x,0f);
    }

    void CapturarRaton(bool capturar)
    {
        capturado=capturar;
        Cursor.lockState=capturar?CursorLockMode.Locked:bloqueoOriginal;
        Cursor.visible=!capturar && cursorOriginal;
    }

    void PresentarMarcas()
    {
        bool visibles = true;
        foreach (Agarre agarre in agarres)
        {
            if (!agarre.marca.gameObject.activeSelf) continue;
            agarre.marca.rotation = camara.transform.rotation;
            Vector3 punto = camara.WorldToViewportPoint(agarre.marca.position);
            visibles &= punto.z > 0 && punto.x > .10f && punto.x < .90f && punto.y > .08f && punto.y < .86f;
        }
        if (pilotajeXR) interfaz.GuiarAgarre(agarres[0].sujeto, agarres[1].sujeto, comenzo, visibles);
    }

    void Seleccionar(int boton)
    {
        if (boton < 0) return;
        if (estado == Estado.Menu && boton >= 2)
        {
            seleccion = (seleccion + (boton == 2 ? aviones.Length - 1 : 1)) % aviones.Length;
            AplicarSeleccion();
            return;
        }
        if (estado == Estado.Menu && boton == 1)
        {
            estado = Estado.Controles;
            interfaz.Mostrar(PantallaDeVuelo.Controles);
            return;
        }

        if ((estado == Estado.Controles && boton == 0) || (estado == Estado.Resultado && boton == 1))
            MenuPrincipal();
        else
            IniciarIntroduccion();
    }

    void AplicarSeleccion()
    {
        for (int i = 0; i < aviones.Length; i++)
            aviones[i].Modelo.gameObject.SetActive(i == seleccion);
        interfaz.MostrarAvion(seleccion,Elegido);
    }

    void MenuPrincipal()
    {
        estado = Estado.Menu;
        interfaz.FundidoDeInicio(0f);
        tiempoVuelo=0f;
        comenzo = false;
        musica.Menu();
        secuencia.Plegar(tiempoAmbiente);
        rig.SetPositionAndRotation(inicio+(secuencia.Disponible?SecuenciaDelParque.DesplazamientoMenu:Vector3.zero),
            Quaternion.identity);
        visor.Colocar(Vector3.zero, Quaternion.identity);
        ciudad.Reiniciar(inicio.z);
        globos.Mostrar(false);
        pajaros.Reiniciar(false);
        avion.gameObject.SetActive(false);
        interfaz.Mostrar(PantallaDeVuelo.Menu);
    }

    void IniciarIntroduccion()
    {
        if(!secuencia.Disponible)
        {
            PrepararVuelo();
            return;
        }
        estado=Estado.Introduccion;
        tiempoIntro=0f;
        planoDeInicioPreparado=false;
    }

    void ActualizarIntroduccion(float dt)
    {
        tiempoIntro+=dt;
        if(!planoDeInicioPreparado && tiempoIntro>=CorteDeInicio)
        {
            interfaz.FundidoDeInicio(1f);
            PrepararVuelo();
            estado=Estado.Introduccion;
            planoDeInicioPreparado=true;
            mirada=Vector2.zero;
            if(!visor.Activa) camara.transform.localRotation=Quaternion.identity;
            secuencia.PrepararLanzamiento(inicio,avion,Elegido.Papel);
            foreach(var agarre in agarres) MostrarMarca(agarre,false);
            globos.Mostrar(false);
            interfaz.VerHud(false);
        }

        float opacidad=tiempoIntro<AbrirPlano
            ? Mathf.SmoothStep(0f,1f,Mathf.Clamp01(tiempoIntro/CorteDeInicio))
            : 1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(AbrirPlano,FinDelFundido,tiempoIntro));
        interfaz.FundidoDeInicio(opacidad);
        if(!planoDeInicioPreparado) return;

        float tiempoPlano=Mathf.Max(0f,tiempoIntro-AbrirPlano);
        rig.position=secuencia.Lanzar(tiempoPlano);
        if(tiempoPlano>=secuencia.Duracion) TerminarIntroduccion();
    }

    void TerminarIntroduccion()
    {
        estado=Estado.EsperaAgarre;
        interfaz.Mostrar(PantallaDeVuelo.Oculta);
        secuencia.DejarEnParque();
        interfaz.FundidoDeInicio(0f);
        foreach(var agarre in agarres) MostrarMarca(agarre,true);
        globos.Mostrar(true);
        interfaz.VerHud(true);
    }

    void PrepararVuelo()
    {
        estado = Estado.EsperaAgarre;
        secuencia.Ocultar();
        musica.Intento();
        comenzo = false;
        pilotajeXR = visor.Activa;
        tiempoVuelo = velocidad = 0;
        mando = Vector2.zero;
        posicion = inicio;
        rig.SetPositionAndRotation(posicion,Quaternion.identity);
        visor.MoverReferencia(OjosEnVuelo);
        ciudad.Reiniciar(posicion.z);
        avion.localRotation = Quaternion.identity;
        avion.gameObject.SetActive(true);
        for (int i = 0; i < agarres.Length; i++)
            agarres[i].anclaje.SetLocalPositionAndRotation(Elegido.Papel.Empunaduras[i],Elegido.Papel.OrientacionesDeAgarre[i]);
        foreach (Agarre agarre in agarres)
        {
            agarre.sujeto = false;
            agarre.enAla.Renderer.enabled=false;
            agarre.mano.gameObject.SetActive(false);
            MostrarMarca(agarre, true);
        }
        globos.Reiniciar();
        globos.Mostrar(true);
        globos.Animar(0,posicion.z,ciudad.Origen);
        pajaros.Reiniciar(true);
        pajaros.Actualizar(posicion.z,ciudad.Origen,0);
        interfaz.Mostrar(PantallaDeVuelo.Oculta);
        interfaz.Medir(0, 0, 0);
        PresentarMarcas();
    }

    Vector2 ActualizarAgarres()
    {
        bool izquierda = LeerMando(XRController.leftHand, agarres[0], out Pose poseIzquierda);
        bool derecha = LeerMando(XRController.rightHand, agarres[1], out Pose poseDerecha);
        if (!izquierda || !derecha)
        {
            if(estado==Estado.Volando) Pausar(true);
            else if(estado==Estado.EsperaAgarre) interfaz.Aviso("");
            return Vector2.zero;
        }

        return PilotarConAgarre(PoseEnCabina(poseIzquierda), PoseEnCabina(poseDerecha));
    }

    Pose PoseEnCabina(Pose pose) => new Pose(rig.InverseTransformPoint(pose.position),
        Quaternion.Inverse(rig.rotation) * pose.rotation);

    Vector2 PilotarConAgarre(Pose poseIzquierda, Pose poseDerecha)
    {
        if (estado == Estado.EsperaAgarre || estado == Estado.Pausa)
        {
            bool reanudar = estado == Estado.Pausa;
            gestos.Calibrar(poseIzquierda, poseDerecha);
            if(reanudar) Pausar(false);
            else estado=Estado.Volando;
            comenzo = true;
            interfaz.Aviso("");
            interfaz.OcultarAyudaXR();
        }
        return gestos.Leer(poseIzquierda, poseDerecha);
    }

    bool LeerMando(XRController mandoXR, Agarre agarre, out Pose pose)
    {
        bool hayPose = visor.PoseDeAgarre(mandoXR, out pose, out Quaternion muñeca);
        if (hayPose) pose.rotation = muñeca;
        bool pulsado = hayPose && (mandoXR.TryGetChildControl<ButtonControl>("gripPressed")?.isPressed
            ?? (mandoXR.TryGetChildControl<AxisControl>("grip")?.ReadValue() > .56f));
        bool cerca = hayPose && Vector3.Distance(pose.position, agarre.anclaje.position) <= RadioAgarre;
        bool sujeto = pulsado && (agarre.sujeto || cerca);
        if (sujeto && !agarre.sujeto && mandoXR is XRControllerWithRumble haptico)
            haptico.SendImpulse(.30f, .075f);
        agarre.sujeto = sujeto;
        MostrarMarca(agarre, !sujeto, cerca);
        return sujeto;
    }

    static void MostrarMarca(Agarre agarre, bool visible, bool cerca = false)
    {
        agarre.marca.gameObject.SetActive(visible);
        if (!visible) return;

        agarre.aro.startColor = agarre.aro.endColor = cerca ? Color.white : new Color(.98f,.90f,.71f,1);
        agarre.aro.widthMultiplier = cerca ? .011f : .008f;
        agarre.contorno.widthMultiplier = cerca ? .019f : .016f;
    }

    void PresentarMano(XRController mandoXR, Agarre agarre)
    {
        bool visible = visor.PoseDeAgarre(mandoXR, out Pose pose, out Quaternion rotacionFisica);
        agarre.enAla.Renderer.enabled=agarre.sujeto&&visible;
        if(visible&&agarre.sujeto) agarre.enAla.AjustarPresion(PresionDeLaMano(mandoXR));
        agarre.mano.gameObject.SetActive(visible&&!agarre.sujeto);
        if (!visible||agarre.sujeto) return;

        Quaternion orientacion = rotacionFisica * Quaternion.Euler(-8f, -agarre.lado * 8f, agarre.lado * 24f);
        agarre.mano.SetPositionAndRotation(pose.position, orientacion);
        agarre.esqueleto.Cerrar(PresionDeLaMano(mandoXR));
    }

    static float PresionDeLaMano(XRController mando)
    {
        float gatillo = mando.TryGetChildControl<AxisControl>("trigger")?.ReadValue()
            ?? (mando.TryGetChildControl<ButtonControl>("triggerPressed")?.isPressed == true ? 1f : 0f);
        float lateral = mando.TryGetChildControl<AxisControl>("grip")?.ReadValue()
            ?? (mando.TryGetChildControl<ButtonControl>("gripPressed")?.isPressed == true ? 1f : 0f);
        return Mathf.Max(gatillo,lateral);
    }

    Vector2 ActualizarTeclado()
    {
        if (estado == Estado.EsperaAgarre && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            estado=Estado.Volando;
            comenzo=true;
        }
        MostrarManosPC();
        if (estado == Estado.EsperaAgarre)
        {
            interfaz.Aviso(comenzo ? "Pulsa Espacio para reanudar" : "Pulsa Espacio para agarrar y despegar");
            return Vector2.zero;
        }
        interfaz.Aviso(tiempoVuelo < 3f ? "WASD o flechas para pilotar" : "");
        return new Vector2((Pulsada(KeyCode.D, KeyCode.RightArrow) ? 1 : 0) - (Pulsada(KeyCode.A, KeyCode.LeftArrow) ? 1 : 0),
            (Pulsada(KeyCode.W, KeyCode.UpArrow) ? 1 : 0) - (Pulsada(KeyCode.S, KeyCode.DownArrow) ? 1 : 0));
    }

    void MostrarManosPC()
    {
        foreach(Agarre agarre in agarres)
        {
            agarre.mano.gameObject.SetActive(false);
            agarre.enAla.Renderer.enabled=estado==Estado.Volando;
            if(estado==Estado.Volando) agarre.enAla.AjustarPresion(.45f);
            MostrarMarca(agarre,estado==Estado.EsperaAgarre);
        }
    }

    static bool Pulsada(KeyCode a, KeyCode b) => Input.GetKey(a) || Input.GetKey(b);

    void Simular(Vector2 entrada, float dt)
    {
        if (dt <= 0 || estado == Estado.Pausa) return;
        Vector3 anterior = posicion;
        bool volando = estado == Estado.Volando;
        float avenida = Mathf.SmoothStep(0,1,Mathf.InverseLerp(finDelParque - 9f,finDelParque + 13f,(float)(anterior.z + ciudad.Origen)));
        float crucero = Mathf.Lerp(velocidadParque, velocidadCiudad, avenida) * Elegido.Velocidad;
        float objetivo = volando ? crucero : 0;
        velocidad = Mathf.MoveTowards(velocidad, objetivo, (velocidad > objetivo ? Frenado : Aceleracion) * dt);
        mando.x = Mathf.Lerp(mando.x,entrada.x,1f-Mathf.Exp(-dt*(volando?9f:17f)));
        mando.y = Mathf.Lerp(mando.y,entrada.y,1f-Mathf.Exp(-dt*GestosDeVuelo.RespuestaVertical));
        if (volando)
        {
            float ancho = Mathf.Lerp(2.64f, 5.25f, avenida);
            posicion.x = Mathf.Clamp(posicion.x + mando.x * VelocidadLateral * Elegido.Giro * dt, -ancho, ancho);
            double zAbsoluta=anterior.z+ciudad.Origen;
            posicion.y = Mathf.Clamp(posicion.y + mando.y * VelocidadVertical * Elegido.Vertical * dt,
                CiudadSinFin.AlturaMinima(zAbsoluta),CiudadSinFin.AlturaMaxima(zAbsoluta));
        }
        posicion.z = anterior.z + velocidad * dt;
        if (volando || velocidad > .05f)
        {
            tiempoVuelo += dt;
            ciudad.AnticiparCruces(posicion.z,volando?velocidad:0,tiempoVuelo);
            ciudad.MoverTrenes(tiempoVuelo);
            globos.Animar(tiempoVuelo,posicion.z,ciudad.Origen);
            pajaros.Actualizar(posicion.z,ciudad.Origen,tiempoVuelo);
        }

        Quaternion giroActual = avion.localRotation;
        Quaternion giroNuevo = Quaternion.Euler(-mando.y * 10f, mando.x * 4f, -mando.x * 17f);
        Vector3 narizAnterior = avion.localPosition + giroActual * aviones[0].Papel.Nariz;
        Vector3 narizNueva = avion.localPosition + giroNuevo * aviones[0].Papel.Nariz;
        Vector3 desplazamiento = posicion - anterior;
        bool choque = false;
        if ((volando || velocidad > .05f) && aviones[0].Papel.Barrer(anterior + avion.localPosition,
                desplazamiento, giroActual, giroNuevo, ciudad, out float impacto))
        {
            choque = true;
            posicion = anterior + desplazamiento.normalized * Mathf.Max(0f,impacto - .025f);
        }

        if (!choque && desplazamiento.sqrMagnitude > .000001f)
            choque = pajaros.Impacto(anterior + narizAnterior,posicion + narizNueva);
        if (!choque) globos.Detectar(anterior + narizAnterior,posicion + narizNueva);

        float saltoOrigen = ciudad.DesplazarOrigen(posicion.z);
        if (saltoOrigen > 0)
        {
            posicion.z -= saltoOrigen;
            globos.Reubicar(saltoOrigen);
            pajaros.Reubicar(saltoOrigen);
            Physics.SyncTransforms();
        }
        ciudad.Preparar(posicion.z);
        rig.position = posicion;
        avion.localRotation = giroNuevo;
        interfaz.Medir(Metros(),globos.Cuenta,globos.Puntos);
        if (choque) Finalizar(true);
    }

    int Metros() => (int)System.Math.Max(0,System.Math.Min(int.MaxValue,
        System.Math.Round(posicion.z+ciudad.Origen-inicio.z)));

    void Finalizar(bool choque)
    {
        estado = Estado.Resultado;
        velocidad = 0;
        avion.gameObject.SetActive(false);
        int distancia=Metros(), puntos=globos.Puntos;
        int mejorDistancia=PlayerPrefs.GetInt(RecordDistancia), mejorPuntos=PlayerPrefs.GetInt(RecordPuntos);
        bool recordDistancia=distancia>mejorDistancia, recordPuntos=puntos>mejorPuntos;
        if(recordDistancia) PlayerPrefs.SetInt(RecordDistancia,distancia);
        if(recordPuntos) PlayerPrefs.SetInt(RecordPuntos,puntos);
        if(recordDistancia||recordPuntos) PlayerPrefs.Save();
        interfaz.MostrarResultado(choque);
        interfaz.MostrarRecords(Mathf.Max(mejorDistancia,distancia),Mathf.Max(mejorPuntos,puntos),
            recordDistancia,recordPuntos);
        musica.Pausar(true);
        pajaros.Pausar(true);
        globos.Pausar(true);
    }

    void OnDestroy()
    {
        if(capturado) CapturarRaton(false);
        luz?.Desvincular();
        interfaz?.Desvincular();
        ciudad?.Desvincular();
        globos?.Desvincular();
        if(agarres!=null)
            foreach(Agarre agarre in agarres) agarre?.enAla.Destruir();
        if(materialesDeMano!=null)
            foreach(Material material in materialesDeMano) Destroy(material);
        if (materialAgarre) Destroy(materialAgarre);
        if (materialContorno) Destroy(materialContorno);
    }
}
