using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;

internal enum PantallaDeVuelo { Menu, Controles, Resultados, Oculta }

internal sealed class InterfazDeVuelo
{
    static readonly Color Blanco = new Color32(255,244,218,255);
    static readonly Color Laton = new Color32(255,197,107,255);
    static readonly Color Noche = new Color32(24,62,64,255);
    static readonly Vector3 PuntoTablero = new Vector3(0, .055f, 3.36f);

    sealed class Boton
    {
        internal Rect zona;
        internal MeshRenderer fondo, canto;
        internal TextMesh rotulo;
        internal bool principal;
    }

    readonly Transform tablero, hud, modelo, guiaAgarre, mandoIzquierdo, mandoDerecho;
    readonly Mesh dibujoMando;
    readonly MeshRenderer fundidoInicio;
    readonly BocetoDePilotaje[] bocetos=new BocetoDePilotaje[3];
    readonly Material[] tintasBoceto;
    static readonly int TransparenciaMenu=Shader.PropertyToID("_Opacidad");
    float inicioDeLaGuia;
    readonly Transform[] pantallas = new Transform[3];
    readonly Boton[][] acciones = new Boton[3][];
    readonly Material tinta, reposo, activo, escama, barra, laton, blanco, marfil, piedraAltar, bordeAltar;
    readonly Dictionary<Material, Material> materialesResumen = new Dictionary<Material, Material>();
    readonly Dictionary<Material, Material> acabadosExpositor = new Dictionary<Material, Material>();
    readonly Transform[] maquetas, puntosPuntero;
    readonly TextMesh nombreAvion, indiceAvion;
    readonly TextMesh[] valorEstadistica = new TextMesh[2];
    readonly MeshRenderer[] rellenoEstadistica = new MeshRenderer[2];
    const float AnchoIndicador=.99f, IzquierdaIndicador=1.08f;
    const float TamanoPunto = .032f;
    readonly Font fuente;
    readonly ArteDelVuelo arte;
    readonly TextMesh[] resultado;
    readonly TextMesh textoRecords, anuncioRecord;
    readonly Transform cintaRecord;
    readonly Transform[] medallasRecord=new Transform[2];
    readonly TextMesh distancia, puntuacion, cuenta, aviso, finDelVuelo, tituloAgarre, detalleAgarre;
    readonly LineRenderer[] punteros;
    readonly Camera camara;
    readonly VistaQuest vista;
    Boton[] botones;
    PantallaDeVuelo actual;
    int foco;
    float giroExpositor;
    bool focoTeclado;

    internal InterfazDeVuelo(Camera camara, VistaQuest vista, ArteDelVuelo arte, AvionPilotable[] aviones,Texture2D logoMenu,Material baseMate)
    {
        this.camara = camara;
        this.vista = vista;
        this.arte = arte;
        fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tinta = arte.Plano(Color.white, fuente.material.mainTexture);
        tinta.SetFloat("_SoloAlfa", 1);
        tinta.renderQueue = 3090;
        Font.textureRebuilt += ActualizarAtlas;

        reposo = arte.Plano(new Color32(31,83,81,250));
        reposo.renderQueue = 3040;
        activo = arte.Plano(new Color32(255,223,157,255));
        activo.renderQueue = 3040;
        escama = arte.Plano(new Color32(237,169,82,255));
        escama.renderQueue = 3040;
        marfil = arte.Plano(new Color32(255,242,217,248));
        marfil.renderQueue = 3038;
        barra = arte.Plano(new Color32(129,185,173,255));
        barra.renderQueue = 3050;
        laton = arte.Plano(Laton);
        laton.renderQueue = 3050;
        blanco = arte.Plano(Blanco);

        Material negro=arte.Plano(Color.black);
        negro.SetFloat("_PruebaProfundidad",(float)CompareFunction.Always);
        negro.renderQueue=4990;
        float distanciaFundido=camara.nearClipPlane+.12f;
        fundidoInicio=ArteDelVuelo.Cartela(camara.transform,"Fundido de inicio",
            Vector3.forward*distanciaFundido,Vector2.one*(distanciaFundido*12f),negro);
        fundidoInicio.gameObject.SetActive(false);

        Transform raiz = camara.transform.parent;
        tablero = ArteDelVuelo.Nodo(raiz, "Interfaz espacial", PuntoTablero);
        pantallas[0] = ArteDelVuelo.Nodo(tablero, "Menú de vuelo", Vector3.zero);
        pantallas[1] = ArteDelVuelo.Nodo(tablero, "Guía de pilotaje", Vector3.zero);
        pantallas[2] = ArteDelVuelo.Nodo(tablero, "Resultados", Vector3.zero);

        Transform menu = pantallas[0];
        var marca=arte.Plano(Color.white,logoMenu);
        marca.renderQueue=3040;
        ArteDelVuelo.Cartela(menu,"Logotipo Flying Free",new Vector3(-1.28f,.42f,0),
            new Vector2(1.92f,1.92f),marca);
        acciones[0] = new[]
        {
            CrearBoton(menu, new Vector2(-1.28f,-.66f), new Vector2(1.49f,.31f), "Iniciar vuelo",true),
            CrearBoton(menu, new Vector2(-1.28f,-1.052f), new Vector2(1.25f,.255f), "Cómo pilotar"),
            CrearBoton(menu, new Vector2(.39f,-.51f), new Vector2(.34f,.33f), "‹"),
            CrearBoton(menu, new Vector2(2.03f,-.51f), new Vector2(.34f,.33f), "›")
        };
        Pastilla(menu,new Vector3(1.21f,-.51f,.006f),new Vector2(1.16f,.31f),marfil,.15f);
        nombreAvion = Texto(menu, new Vector3(1.21f,-.49f,-.024f), .145f, Noche, "");
        indiceAvion = Texto(menu, new Vector3(1.21f,-.596f,-.024f), .045f, Noche, "");
        var carril=arte.Plano(new Color32(211,206,182,255));
        carril.renderQueue=3040;
        for(int i=0;i<2;i++)
        {
            float y=-.82f-i*.24f;
            Pastilla(menu,new Vector3(1.21f,y,0),new Vector2(1.99f,.194f),marfil,.091f);
            Texto(menu,new Vector3(.34f,y,-.028f),.069f,Noche,i==0?"Velocidad":"Giro",TextAnchor.MiddleLeft);
            Pastilla(menu,new Vector3(IzquierdaIndicador+AnchoIndicador*.5f,y,-.015f),
                new Vector2(AnchoIndicador,.056f),carril,.027f);
            rellenoEstadistica[i]=Pastilla(menu,new Vector3(0,y,-.019f),Vector2.one,i==0?laton:barra,.027f);
            valorEstadistica[i]=Texto(menu,new Vector3(1.001f,y,-.027f),.058f,Noche,"",TextAnchor.MiddleRight);
        }
        var expositor = ArteDelVuelo.Nodo(menu,"Expositor del avión",new Vector3(1.21f,-.187f,.72f));
        piedraAltar = ArteDelVuelo.Mate(new Color32(31,75,72,255),baseMate);
        bordeAltar = ArteDelVuelo.Mate(new Color32(174,123,59,255),baseMate);
        arte.Forma(expositor,"Plato del expositor",new Vector3(0,-.055f,0),
            new Vector3(1.52f,.14f,1.38f),piedraAltar);
        arte.Forma(expositor,"Filete de latón del expositor",new Vector3(0,-.118f,0),
            new Vector3(1.48f,.039f,1.35f),bordeAltar);
        arte.Forma(expositor,"Pie del expositor",new Vector3(0,-1.06f,0),
            new Vector3(.64f,1.98f,.58f),piedraAltar);
        arte.Forma(expositor,"Base del expositor",new Vector3(0,-2.05f,0),
            new Vector3(1.18f,.22f,1.05f),piedraAltar);
        var anillo = arte.Linea(expositor, "Órbita del avión", laton, .009f, false);
        anillo.widthCurve=AnimationCurve.Constant(0,1,1);
        anillo.widthMultiplier=.009f;
        Circulo(anillo,.67f,0);
        var indicador = ArteDelVuelo.Nodo(expositor, "Avión en exposición", new Vector3(0,.67f,0));
        indicador.localRotation = Quaternion.Euler(-43,-31,-7);
        maquetas = new Transform[aviones.Length];
        for (int i = 0; i < maquetas.Length; i++)
        {
            Transform papel = Object.Instantiate(aviones[i].Modelo, indicador, false);
            papel.localScale *= 1.16f;
            papel.localPosition -= Vector3.forward * (aviones[i].Papel.Nariz.z - aviones[i].Papel.Largo * .5f) * 1.16f;
            foreach(var renderer in papel.GetComponentsInChildren<MeshRenderer>(true))
            {
                var originales=renderer.sharedMaterials;
                for(int n=0;n<originales.Length;n++)
                {
                    var original=originales[n];
                    if(!original||!original.HasProperty("_EmissionColor")) continue;
                    if(!acabadosExpositor.TryGetValue(original,out var acabado))
                    {
                        acabado=new Material(original);
                        acabado.EnableKeyword("_EMISSION");
                        acabado.SetTexture("_EmissionMap",original.mainTexture);
                        acabado.SetColor("_EmissionColor",new Color(.25f,.22f,.17f));
                        acabadosExpositor.Add(original,acabado);
                    }
                    originales[n]=acabado;
                }
                renderer.sharedMaterials=originales;
            }
            maquetas[i] = papel;
        }
        modelo = indicador;
        Transform guia = pantallas[1];
        Sombra(guia,new Vector3(0,.02f,.074f),new Vector2(4.86f,2.50f),.97f);
        Texto(guia,new Vector3(0,.84f,-.01f),.25f,Blanco,"Cómo pilotar");
        Filete(guia,new Vector3(0,.643f,0),new Vector2(3.43f,.009f),laton);
        Texto(guia,new Vector3(0,.515f,-.014f),.076f,Blanco,
            "Acerca las manos a las marcas y mantén pulsados los botones laterales.");
        tintasBoceto=new[] {arte.Plano(new Color32(27,65,68,255)),
            arte.Plano(new Color32(96,118,110,255)),arte.Plano(new Color32(177,92,42,255))};
        foreach(var trazo in tintasBoceto) trazo.renderQueue=3072;

        string[] titulos={"Girar","Subir","Bajar"};
        string[] indicaciones={"Baja la mano del lado al que giras","Inclina ambos mandos hacia arriba","Inclina ambos mandos hacia abajo"};
        for(int i=0;i<bocetos.Length;i++)
        {
            float x=(i-1)*1.24f;
            Transform tarjeta=ArteDelVuelo.Nodo(guia,"Boceto de "+titulos[i],new Vector3(x,-.034f,-.012f));
            Pastilla(tarjeta,new Vector3(0,0,.002f),new Vector2(1.16f,.812f),marfil,.065f);
            Texto(tarjeta,new Vector3(0,.303f,-.021f),.102f,Noche,titulos[i]);
            Filete(tarjeta,new Vector3(0,-.251f,-.018f),new Vector2(.95f,.0035f),tintasBoceto[1]);
            Texto(tarjeta,new Vector3(0,-.321f,-.026f),.053f,Noche,indicaciones[i]);
            bocetos[i]=new BocetoDePilotaje(tarjeta,arte,tintasBoceto[0],tintasBoceto[1],tintasBoceto[2],i);
        }
        Texto(guia,new Vector3(0,-.57f,-.016f),.079f,Blanco,
            "Vuelve a una posición neutra para nivelar. Suelta un agarre para frenar.");
        acciones[1] = new[]
        {
            CrearBoton(guia, new Vector2(-.83f,-.82f), new Vector2(1.48f,.25f), "Volver"),
            CrearBoton(guia, new Vector2(.83f,-.82f), new Vector2(1.48f,.25f), "Iniciar vuelo")
        };

        Transform resumen = pantallas[2];
        Material ribeteResumen=arte.Plano(new Color(.72f,.60f,.42f,.92f));
        ribeteResumen.renderQueue=3000;
        Material tintaResumen=arte.Plano(new Color(.039f,.097f,.116f,.96f));
        tintaResumen.renderQueue=3001;
        Pastilla(resumen,new Vector3(0,.02f,.065f), new Vector2(3.43f,1.87f),ribeteResumen,.115f);
        Pastilla(resumen,new Vector3(0,.02f,.061f), new Vector2(3.405f,1.845f),tintaResumen,.108f);
        Texto(resumen, new Vector3(0,.66f,-.01f), .236f, Blanco, "Resumen de vuelo");
        finDelVuelo = Texto(resumen, new Vector3(0,.40f,-.01f), .091f, Blanco, "");
        Filete(resumen, new Vector3(0,.246f,0), new Vector2(2.60f,.009f), laton);
        string[] metricas = {"Distancia","Globos","Puntos"};
        resultado = new TextMesh[metricas.Length];
        for (int i = 0; i < metricas.Length; i++)
        {
            float x = (i - 1) * 1.05f;
            Texto(resumen, new Vector3(x,.08f,-.01f), .098f, Blanco, metricas[i]);
            resultado[i] = Texto(resumen, new Vector3(x,-.183f,-.01f), .20f, Laton, "0");
        }
        textoRecords = Texto(resumen,new Vector3(0,-.48f,-.016f),.073f,Blanco,"");
        cintaRecord=ArteDelVuelo.Nodo(resumen,"Distinción de récord",new Vector3(0,.94f,-.023f));
        Material oroRecord=arte.Plano(new Color(1f,.77f,.31f)), tintaRecord=arte.Plano(new Color(.07f,.23f,.22f));
        oroRecord.renderQueue=3054;
        tintaRecord.renderQueue=3056;
        Pastilla(cintaRecord,Vector3.zero,new Vector2(2.07f,.201f),oroRecord,.112f);
        Pastilla(cintaRecord,new Vector3(0,0,-.003f),new Vector2(2.035f,.167f),tintaRecord,.096f);
        anuncioRecord=Texto(cintaRecord,new Vector3(0,0,-.014f),.073f,Laton,"");
        for(int i=0;i<2;i++)
        {
            float x=i==0?-1.05f:1.05f;
            var medalla=medallasRecord[i]=ArteDelVuelo.Nodo(resumen,"Marca en la métrica del récord",new Vector3(x,-.345f,-.023f));
            Pastilla(medalla,Vector3.zero,new Vector2(.48f,.119f),oroRecord,.055f);
            Texto(medalla,new Vector3(0,0,-.014f),.052f,new Color(.07f,.23f,.22f),"RÉCORD");
        }
        cintaRecord.gameObject.SetActive(false);
        foreach(var medalla in medallasRecord) medalla.gameObject.SetActive(false);
        acciones[2] = new[]
        {
            CrearBoton(resumen, new Vector2(-.83f,-.73f), new Vector2(1.48f,.25f), "Volver a volar"),
            CrearBoton(resumen, new Vector2(.83f,-.73f), new Vector2(1.48f,.25f), "Menú principal")
        };

        foreach (var renderer in resumen.GetComponentsInChildren<MeshRenderer>(true))
            renderer.sharedMaterial = EnPrimerPlano(renderer.sharedMaterial);

        var materialRayo = EnPrimerPlano(blanco);
        materialRayo.renderQueue = 4450;
        var materialPunto = EnPrimerPlano(arte.Plano(Laton));
        materialPunto.renderQueue = 4451;
        punteros = new[] {
            arte.Linea(raiz, "Rayo izquierdo", materialRayo, .0036f, true),
            arte.Linea(raiz, "Rayo derecho", materialRayo, .0036f, true)
        };
        puntosPuntero = new Transform[punteros.Length];
        for (int i = 0; i < punteros.Length; i++)
            puntosPuntero[i] = ArteDelVuelo.Cartela(raiz, "Punto del mando", Vector3.zero,
                Vector2.one * TamanoPunto, materialPunto).transform;
        foreach (var linea in punteros)
        {
            linea.positionCount = 2;
            linea.widthCurve = AnimationCurve.Constant(0, 1, 1);
            linea.widthMultiplier = .0036f;
            linea.startColor = new Color(1,1,1,.10f);
            linea.endColor = new Color(1,1,1,.74f);
        }

        hud = ArteDelVuelo.Nodo(raiz, "Instrumentos de vuelo", new Vector3(0,.385f,1.64f));
        Sombra(hud, Vector3.zero, new Vector2(1.19f,.142f), .90f);
        Filete(hud, new Vector3(0,-.045f,-.005f), new Vector2(.78f,.002f), laton);
        distancia = Texto(hud, new Vector3(-.32f,.007f,-.012f), .043f, Blanco, "");
        cuenta = Texto(hud, new Vector3(0,.007f,-.012f), .043f, Blanco, "");
        puntuacion = Texto(hud, new Vector3(.32f,.007f,-.012f), .043f, Laton, "");

        Transform ayuda = ArteDelVuelo.Nodo(hud, "Ayuda de agarre", new Vector3(0,-.50f,-.08f));
        Sombra(ayuda, Vector3.zero, new Vector2(1.74f,.219f), .95f);
        aviso = Texto(ayuda, new Vector3(0,.006f,-.014f), .049f, Blanco, "");

        guiaAgarre = ArteDelVuelo.Nodo(raiz, "Guía de agarre XR", Vector3.zero);
        ArteDelVuelo.Cartela(guiaAgarre, "Cartela", Vector3.zero,
            new Vector2(1.05f,.214f), EnPrimerPlano(reposo));
        Filete(guiaAgarre, new Vector3(0,-.105f,-.003f), new Vector2(1.05f,.007f), EnPrimerPlano(laton));
        tituloAgarre = TextoDeAyuda(guiaAgarre, new Vector3(0,.059f,-.009f), .050f, "Agarra el avión");
        var botonLateral = TextoDeAyuda(guiaAgarre, new Vector3(0,-.006f,-.009f), .037f,
            "Mantén pulsado el botón lateral");
        botonLateral.color = Laton;
        detalleAgarre = TextoDeAyuda(guiaAgarre, new Vector3(0,-.061f,-.009f), .034f, "");
        dibujoMando = DibujarMando();
        mandoIzquierdo = ColocarDibujo(guiaAgarre, -.417f);
        mandoDerecho = ColocarDibujo(guiaAgarre, .417f);
        Mostrar(PantallaDeVuelo.Menu);
    }

    internal void MostrarAvion(int indice, AvionPilotable avion)
    {
        nombreAvion.text = AvionPilotable.Nombres[indice];
        Vector2 estadisticas=avion.Estadisticas;
        for(int i=0;i<2;i++)
        {
            float ancho=AnchoIndicador*estadisticas[i];
            Transform relleno=rellenoEstadistica[i].transform;
            relleno.localPosition=new Vector3(IzquierdaIndicador+ancho*.5f,relleno.localPosition.y,relleno.localPosition.z);
            relleno.localScale=new Vector3(ancho,.056f,1);
            FormaPastilla(rellenoEstadistica[i],new Vector2(ancho,.056f),.027f);
            valorEstadistica[i].text=$"{Mathf.RoundToInt(estadisticas[i]*100)}%";
        }
        indiceAvion.text = $"{indice + 1}  /  {maquetas.Length}";
        for (int i = 0; i < maquetas.Length; i++) maquetas[i].gameObject.SetActive(i == indice);
        giroExpositor = -24f;
    }

    void Sombra(Transform raiz, Vector3 p, Vector2 tamano, float alfa)
    {
        var material = arte.Plano(new Color(Noche.r,Noche.g,Noche.b,alfa));
        material.SetFloat("_BordeSuave", 1);
        ArteDelVuelo.Cartela(raiz, "Degradado", p, tamano, material);
    }

    static void Circulo(LineRenderer linea, float radio, float y)
    {
        linea.positionCount = 48;
        linea.loop = true;
        for (int n = 0; n < linea.positionCount; n++)
        {
            float theta = n * Mathf.PI * 2f / linea.positionCount;
            linea.SetPosition(n, new Vector3(Mathf.Cos(theta) * radio,y,Mathf.Sin(theta) * radio));
        }
    }

    MeshRenderer Filete(Transform padre, Vector3 p, Vector2 size, Material material) =>
        ArteDelVuelo.Cartela(padre, "Línea", p, size, material);

    MeshRenderer Pastilla(Transform padre,Vector3 p,Vector2 size,Material material,float radio)
    {
        var renderer=ArteDelVuelo.Cartela(padre,"Pastilla",p,size,material);
        FormaPastilla(renderer,size,radio);
        return renderer;
    }

    static void FormaPastilla(MeshRenderer renderer,Vector2 size,float radio)
    {
        var forma=new MaterialPropertyBlock();
        forma.SetVector("_Pastilla",new Vector4(size.x,size.y,radio,0));
        renderer.SetPropertyBlock(forma);
    }

    Boton CrearBoton(Transform raiz, Vector2 c, Vector2 size, string nombre,bool principal=false)
    {
        var p = new Vector3(c.x,c.y,-.020f);
        return new Boton {
            zona = new Rect(c - size * .5f, size),
            fondo = Pastilla(raiz,p,size,reposo,size.y*.47f),
            canto = Pastilla(raiz,p+new Vector3(0,-.012f,.026f),size+Vector2.one*.027f,marfil,size.y*.49f),
            rotulo = Texto(raiz, p + new Vector3(0,.003f,-.009f), size.x<.5f?.188f:.104f, Blanco, nombre),
            principal=principal
        };
    }

    internal void Mostrar(PantallaDeVuelo siguiente)
    {
        actual = siguiente;
        if(siguiente==PantallaDeVuelo.Controles) inicioDeLaGuia=Time.unscaledTime;
        OcultarAyudaXR();
        bool visible = siguiente != PantallaDeVuelo.Oculta;
        for (int i = 0; i < pantallas.Length; i++) pantallas[i].gameObject.SetActive(i == (int)siguiente);
        hud.gameObject.SetActive(!visible);
        bool resumen = siguiente == PantallaDeVuelo.Resultados;
        for (int i = 0; i < punteros.Length; i++)
        {
            punteros[i].enabled = false;
            puntosPuntero[i].gameObject.SetActive(false);
        }
        if (!visible) return;

        if (resumen)
            tablero.SetPositionAndRotation(camara.transform.TransformPoint(PuntoTablero), camara.transform.rotation);
        else
            tablero.SetLocalPositionAndRotation(PuntoTablero, Quaternion.identity);

        botones = acciones[(int)siguiente];
        foco = 0;
        focoTeclado = !vista.Activa;
        Resaltar(focoTeclado ? foco : -1);
    }

    internal void FundidoDeInicio(float opacidad)
    {
        fundidoInicio.sharedMaterial.SetFloat(TransparenciaMenu,opacidad);
        fundidoInicio.gameObject.SetActive(opacidad>0f);
    }

    internal void VerHud(bool visible) => hud.gameObject.SetActive(visible);

    internal void Medir(int metros, int globos, int puntos)
    {
        distancia.text = metros.ToString("N0") + " m";
        cuenta.text = globos + (globos == 1 ? " globo" : " globos");
        puntuacion.text = puntos.ToString("N0") + " pts";
        resultado[0].text = distancia.text;
        resultado[1].text = globos.ToString("N0");
        resultado[2].text = puntos.ToString("N0");
    }

    internal void Aviso(string texto)
    {
        aviso.text = texto;
        aviso.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(texto));
    }

    internal void EtiquetaDeAgarre(Transform padre, string lado)
    {
        var baseEtiqueta = new Vector3(0,.069f,0);
        ArteDelVuelo.Cartela(padre, "Fondo de etiqueta", baseEtiqueta,
            new Vector2(.102f,.035f), EnPrimerPlano(reposo));
        TextoDeAyuda(padre, baseEtiqueta + new Vector3(0,0,-.004f), .029f, lado);
    }

    TextMesh TextoDeAyuda(Transform padre,Vector3 punto,float tamano,string valor)
    {
        var texto = Texto(padre,punto,tamano,Blanco,valor);
        texto.GetComponent<MeshRenderer>().sharedMaterial = EnPrimerPlano(tinta);
        return texto;
    }

    Transform ColocarDibujo(Transform raiz, float x)
    {
        bool izquierda = x < 0;
        var dibujo = ArteDelVuelo.Nodo(raiz, izquierda ? "Mando izquierdo · botón lateral" : "Mando derecho · botón lateral",
            new Vector3(x,.002f,-.015f));
        dibujo.localScale = new Vector3(izquierda ? .169f : -.169f,.169f,1);
        dibujo.gameObject.AddComponent<MeshFilter>().sharedMesh = dibujoMando;
        var renderer = dibujo.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = EnPrimerPlano(blanco);
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return dibujo;
    }

    static Mesh DibujarMando()
    {
        var puntos = new List<Vector3>();
        var caras = new List<int>();
        var colores = new List<Color>();
        var carcasa = new Color(.90f,.93f,.91f);
        var sombra = new Color(.60f,.70f,.70f);
        var cara = new Color(.23f,.31f,.34f);
        var stick = new Color(.47f,.58f,.60f);
        var agarre = new Color(1f,.72f,.28f);

        Poligono(sombra, new(-.34f,.26f), new(.21f,.31f), new(.27f,.10f), new(.18f,-.42f),
            new(.05f,-.51f), new(-.13f,-.52f), new(-.26f,-.45f), new(-.33f,-.33f));
        Poligono(carcasa, new(-.32f,.22f), new(.10f,.26f), new(.13f,-.37f), new(.045f,-.457f),
            new(-.13f,-.477f), new(-.244f,-.402f), new(-.285f,-.29f));
        Elipse(carcasa,new Vector2(-.045f,.265f),new Vector2(.354f,.248f),32);
        Elipse(Noche,new Vector2(-.051f,.337f),new Vector2(.336f,.166f),32);
        Elipse(cara,new Vector2(-.048f,.360f),new Vector2(.317f,.143f),32);
        Elipse(Noche,new Vector2(-.171f,.382f),new Vector2(.105f,.086f),22);
        Elipse(stick,new Vector2(-.168f,.398f),new Vector2(.082f,.063f),20);
        Elipse(Blanco,new Vector2(.041f,.341f),new Vector2(.042f,.032f),14);
        Elipse(Blanco,new Vector2(.138f,.405f),new Vector2(.041f,.031f),14);

        // El botón de agarre va en el costado interior del mango, debajo de los botones de la cara.
        Poligono(Noche,new(.149f,.107f),new(.248f,.116f),new(.336f,.077f),new(.378f,-.006f),
            new(.342f,-.193f),new(.286f,-.258f),new(.191f,-.264f),new(.125f,-.194f),new(.118f,-.125f));
        Poligono(agarre,new(.175f,.071f),new(.242f,.080f),new(.309f,.050f),new(.336f,-.012f),
            new(.309f,-.177f),new(.269f,-.218f),new(.208f,-.223f),new(.163f,-.172f),new(.152f,-.117f));
        Poligono(Laton,new(.183f,.033f),new(.235f,.050f),new(.282f,.028f),new(.265f,-.126f),
            new(.230f,-.166f),new(.177f,-.139f));

        var malla = new Mesh {name = "Dibujo Touch Plus · agarre lateral"};
        malla.SetVertices(puntos);
        malla.SetColors(colores);
        malla.SetTriangles(caras,0,true);
        malla.UploadMeshData(true);
        return malla;

        void Poligono(Color color,params Vector2[] vertices)
        {
            int inicio = puntos.Count;
            foreach (Vector2 punto in vertices)
            {
                puntos.Add(punto);
                colores.Add(color);
            }
            for (int i=1;i<vertices.Length-1;i++)
            {
                caras.Add(inicio);
                caras.Add(inicio+i);
                caras.Add(inicio+i+1);
            }
        }

        void Elipse(Color color,Vector2 centro,Vector2 radio,int lados)
        {
            var borde = new Vector2[lados];
            for (int i=0;i<lados;i++)
            {
                float a = i * (2 * Mathf.PI / lados);
                borde[i] = centro + new Vector2(radio.x * Mathf.Cos(a),radio.y * Mathf.Sin(a));
            }
            Poligono(color,borde);
        }
    }
    internal void GuiarAgarre(bool izquierda,bool derecha,bool reanudar,bool marcasVisibles)
    {
        tituloAgarre.text = reanudar ? "Vuelve a agarrar el avión" : "Agarra el avión";
        detalleAgarre.text = !marcasVisibles ? "Busca los aros en los lados de la punta"
            : izquierda ? "Falta la mano derecha" : derecha ? "Falta la mano izquierda"
            : "Pon una mano en cada aro";
        mandoIzquierdo.gameObject.SetActive(!izquierda);
        mandoDerecho.gameObject.SetActive(!derecha);
        guiaAgarre.gameObject.SetActive(true);
        ColocarAyudaXR();
    }

    void ColocarAyudaXR()
    {
        if (!guiaAgarre.gameObject.activeSelf) return;
        guiaAgarre.SetPositionAndRotation(camara.transform.TransformPoint(new Vector3(0,-.20f,1.25f)),
            camara.transform.rotation);
    }

    internal void OcultarAyudaXR() => guiaAgarre.gameObject.SetActive(false);

    internal void MostrarRecords(int distancia,int puntos,bool nuevaDistancia,bool nuevosPuntos)
    {
        cintaRecord.gameObject.SetActive(nuevaDistancia||nuevosPuntos);
        medallasRecord[0].gameObject.SetActive(nuevaDistancia);
        medallasRecord[1].gameObject.SetActive(nuevosPuntos);
        anuncioRecord.text=nuevaDistancia&&nuevosPuntos?"¡Dos nuevos récords!"
            :nuevaDistancia?"¡Nuevo récord de distancia!":"¡Nuevo récord de puntos!";
        textoRecords.text=$"Tus mejores marcas   ·   {distancia:N0} m  /  {puntos:N0} pts";
    }

    internal void MostrarResultado(bool choque)
    {
        finDelVuelo.text = choque ? "Has chocado con un obstáculo" : "Vuelo terminado";
        Mostrar(PantallaDeVuelo.Resultados);
    }

    internal int Elegir()
    {
        if (actual == PantallaDeVuelo.Oculta) return -1;
        if (actual == PantallaDeVuelo.Menu)
        {
            float t = Time.unscaledTime;
            modelo.localPosition = new Vector3(0,.67f + Mathf.Sin(t * 1.65f) * .045f,0);
            giroExpositor = Mathf.Lerp(giroExpositor,0,1f-Mathf.Exp(-Time.unscaledDeltaTime*8f));
            modelo.localRotation = Quaternion.Euler(-43,-31f + Mathf.Sin(t * .81f) * 9f + giroExpositor,-7);
        }

        if(actual==PantallaDeVuelo.Controles)
            foreach(var boceto in bocetos) boceto.Animar(Time.unscaledTime-inicioDeLaGuia);

        if (vista.Activa)
        {
            int izq = Apuntar(XRController.leftHand, 0);
            int der = Apuntar(XRController.rightHand, 1);
            Resaltar(der >= 0 ? der : izq);
            if (der >= 0 && VistaQuest.Pulsado(XRController.rightHand, "triggerPressed")) return der;
            if (izq >= 0 && VistaQuest.Pulsado(XRController.leftHand, "triggerPressed")) return izq;
            return -1;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            foco = (foco + botones.Length - 1) % botones.Length;
            focoTeclado = true;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            foco = (foco + 1) % botones.Length;
            focoTeclado = true;
        }
        int puntero = BotonBajoRayo(camara.ScreenPointToRay(Input.mousePosition), out _);
        if (puntero >= 0 && Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > .5f) focoTeclado = false;
        Resaltar(focoTeclado ? foco : puntero);
        if (Input.GetMouseButtonDown(0) && puntero >= 0) return puntero;
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) return focoTeclado || puntero < 0 ? foco : puntero;
        return -1;
    }

    int Apuntar(XRController mando, int indice)
    {
        LineRenderer linea = punteros[indice];
        Transform punto = puntosPuntero[indice];
        if (!vista.Rayo(mando, out Ray rayo))
        {
            linea.enabled = false;
            punto.gameObject.SetActive(false);
            return -1;
        }
        int boton = BotonBajoRayo(rayo, out float alcance);
        linea.enabled = true;
        linea.SetPosition(0, rayo.origin);
        bool sobreInterfaz = alcance > .08f && alcance <= 6f;
        Vector3 objetivo = rayo.GetPoint(sobreInterfaz ? alcance : 1.25f);
        linea.SetPosition(1, objetivo);
        punto.gameObject.SetActive(true);
        punto.SetPositionAndRotation(objetivo,camara.transform.rotation);
        float tam = TamanoPunto * (boton >= 0 ? 1f : .63f);
        punto.localScale = new Vector3(tam,tam,1);
        return boton;
    }

    int BotonBajoRayo(Ray rayo, out float alcance)
    {
        var plano = new Plane(tablero.forward, tablero.TransformPoint(new Vector3(0,0,-.02f)));
        if (!plano.Raycast(rayo, out alcance) || alcance > 6f) return -1;
        Vector3 p = tablero.InverseTransformPoint(rayo.GetPoint(alcance));
        for (int i = 0; i < botones.Length; i++)
            if (botones[i].zona.Contains(new Vector2(p.x,p.y))) return i;
        return -1;
    }

    void Resaltar(int boton)
    {
        for (int i = 0; i < botones.Length; i++)
        {
            bool seleccionado = i == boton;
            Material fondo = seleccionado ? activo : botones[i].principal ? escama : reposo;
            botones[i].fondo.sharedMaterial = actual == PantallaDeVuelo.Resultados ? EnPrimerPlano(fondo) : fondo;
            botones[i].canto.sharedMaterial = actual == PantallaDeVuelo.Resultados ? EnPrimerPlano(marfil) : marfil;
            botones[i].rotulo.color = seleccionado||botones[i].principal ? Noche : Blanco;
        }
    }

    Material EnPrimerPlano(Material original)
    {
        if (materialesResumen.TryGetValue(original, out Material material)) return material;
        material = new Material(original) { renderQueue = original.renderQueue + 950 };
        material.SetFloat("_PruebaProfundidad", (float)CompareFunction.Always);
        materialesResumen.Add(original, material);
        return material;
    }

    void ActualizarAtlas(Font actualizado)
    {
        if (actualizado != fuente) return;
        tinta.mainTexture = fuente.material.mainTexture;
        if (materialesResumen.TryGetValue(tinta, out Material material)) material.mainTexture = tinta.mainTexture;
    }

    internal void Desvincular()
    {
        Font.textureRebuilt -= ActualizarAtlas;
        Object.Destroy(dibujoMando);
        foreach(var tinte in tintasBoceto) Object.Destroy(tinte);
        Object.Destroy(piedraAltar);
        Object.Destroy(bordeAltar);
        foreach (Material material in materialesResumen.Values) Object.Destroy(material);
        foreach (Material material in acabadosExpositor.Values) Object.Destroy(material);
        Object.Destroy(fundidoInicio.sharedMaterial);
    }

    TextMesh Texto(Transform padre, Vector3 p, float tamano, Color color, string valor, TextAnchor ancla = TextAnchor.MiddleCenter)
    {
        var texto = ArteDelVuelo.Nodo(padre, "Texto", p).gameObject.AddComponent<TextMesh>();
        texto.font = fuente;
        texto.GetComponent<MeshRenderer>().sharedMaterial = tinta;
        texto.fontSize = 92;
        texto.characterSize = tamano * .1087f;
        texto.anchor = ancla;
        texto.alignment = ancla == TextAnchor.MiddleLeft ? TextAlignment.Left :
            ancla == TextAnchor.MiddleRight ? TextAlignment.Right : TextAlignment.Center;
        texto.fontStyle = FontStyle.Bold;
        texto.color = color;
        texto.text = valor;
        return texto;
    }
}
