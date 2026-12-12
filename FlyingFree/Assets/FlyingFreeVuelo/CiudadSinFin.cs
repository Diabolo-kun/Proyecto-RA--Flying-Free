using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using C = AcabadoCalle;
using Calle = TraficoDeCruce.Calle;

internal sealed class CiudadSinFin
{
    internal const float Enlace = 100f;
    internal const float Longitud = 88f;
    internal const float ExtensionSubway = 44f;
    const float CentroUrbano = 4*Longitud+ExtensionSubway;
    const float FinalAzoteas=CentroUrbano+ExpansionNY.LargoMuelle+ExpansionNY.LargoPatio+ExpansionNY.LargoAzoteas;
    const float FinalTimes=FinalAzoteas+ExpansionNY.LargoTimes;
    internal const float LongitudCiclo=FinalTimes+ExpansionNY.LargoMuseo;
    internal const float InicioDelMuelle=Enlace+CentroUrbano;
    static readonly float[] InicioDelDistrito={0,Longitud,2*Longitud+ExtensionSubway,3*Longitud+ExtensionSubway,
        CentroUrbano,CentroUrbano+ExpansionNY.LargoMuelle,CentroUrbano+ExpansionNY.LargoMuelle+ExpansionNY.LargoPatio,FinalAzoteas,FinalTimes,LongitudCiclo};
    const float Alcance = 250f;

    sealed class Manzana
    {
        internal Transform raiz, trenIzquierdo, trenDerecho, trenInferior;
        internal float previoInferior;
        internal readonly Transform[] vagones=new Transform[4];
        internal readonly Vector3[] anteriorVagon=new Vector3[4];
        internal Mesh malla, mallaTren, mallaTrenInferior;
        internal TraficoDeCruce trafico;
        internal readonly List<PeatonesDeCruce> pasos=new();
        internal readonly List<(SemaforoPeatonal señal,float fase)> pasosLaterales=new();
        internal SemaforosDelCruce semaforos;
        internal ExpansionNY expansion;
        internal float z, longitud, cruceConSemaforo;
    }

    static readonly float[][] Alturas =
    {
        new[] {20.1f, 27.1f, 33.2f, 19.5f},
        new[] {13.7f, 16.4f, 19.0f, 14.5f},
        new[] {15.9f, 19.2f, 17.1f, 14.8f},
        new[] {12.4f, 16.8f, 15.1f, 18.1f}
    };
    static readonly C[][] Fachadas =
    {
        new[] {C.Ladrillo,C.Estuco,C.Piedra,C.Terracota},
        new[] {C.Terracota,C.Ladrillo,C.Estuco,C.Ladrillo},
        new[] {C.Ladrillo,C.Terracota,C.Ladrillo,C.Estuco},
        new[] {C.Estuco,C.Terracota,C.Ladrillo,C.Piedra}
    };

    readonly Transform raiz, mapa;
    readonly Vector3 posicionMapa;
    readonly Material[] acabados;
    readonly Material tinta;
    readonly LuzDeCalle luzDeCalle;
    readonly Font fuente;
    readonly Texture2D ladrillos;
    readonly Queue<Manzana> visibles = new Queue<Manzana>();
    readonly GameObject arbol;
    readonly FondoNY fondo;
    readonly FachadasDelParque parque;
    readonly Material horizonteExpansion;
    readonly ModelosDeLaCiudad modelos;
    readonly TraficoDeCruce traficoParque;
    readonly PeatonesDeCruce pasoParque;
    readonly Material manoPeatonal, marchaPeatonal;
    Material rojoSemaforo, ambarSemaforo, verdeSemaforo;
    readonly Texture2D texturaMano, texturaMarcha;
    float tiempoDeTrenes, posicionDeVuelo;
    float faseExpansion;
    int siguiente;
    internal double Origen { get; private set; }

    static float Fase(double z) => (float)((z-Enlace)%LongitudCiclo);

    static int DistritoEnFase(float fase)
    {
        for(int i=InicioDelDistrito.Length-2;i>0;i--)
            if(fase>=InicioDelDistrito[i]) return i;
        return 0;
    }

    internal static bool MiradorCostero(double z)
    {
        float fase=Fase(z);
        return fase>=CentroUrbano-63f && fase<CentroUrbano+ExpansionNY.LargoMuelle+129f;
    }

    internal static float VistaCostera(double z)
    {
        float fase=Fase(z);
        float entrada=Mathf.InverseLerp(CentroUrbano-12f,CentroUrbano+8f,fase);
        float salida=1f-Mathf.SmoothStep(0f,1f,
            Mathf.InverseLerp(CentroUrbano+ExpansionNY.LargoMuelle-8f,CentroUrbano+ExpansionNY.LargoMuelle+22f,fase));
        return Mathf.SmoothStep(0f,1f,entrada)*salida;
    }

    internal static DistritoNY Distrito(double z) => (DistritoNY)DistritoEnFase(Fase(z));

    internal static float Local(double z)
    {
        float fase=Fase(z);
        return fase-InicioDelDistrito[DistritoEnFase(fase)];
    }

    static double InicioDeManzana(int indice)
    {
        int distritos=InicioDelDistrito.Length-1;
        return Enlace+(indice/distritos)*(double)LongitudCiclo+InicioDelDistrito[indice%distritos];
    }

    internal static bool ZonaCubierta(double z)
    {
        if (z < Enlace) return false;
        float local=Local(z);
        DistritoNY distrito=Distrito(z);
        return (distrito==DistritoNY.Lofts && local>=24 && local<=63)
            || (distrito==DistritoNY.Elevado && local>=4 && local<=81+ExtensionSubway)
            || (distrito==DistritoNY.Avenida && local>=37 && local<=51)
            || ExpansionNY.RestringePajaros(distrito,local);
    }

    static readonly float[] PremiosDelSubway = { 55.8f, 78.6f, 99.8f };

    internal static double PremioDelSubway(int indice) =>
        Enlace + Longitud + (indice / PremiosDelSubway.Length) * (double)LongitudCiclo
        + PremiosDelSubway[indice % PremiosDelSubway.Length];

    internal static double GuiaDeAzotea(int indice)
    {
        float marca=indice%2==0?13.5f:23.6f;
        return Enlace+InicioDelDistrito[(int)DistritoNY.Azoteas]+(indice/2)*(double)LongitudCiclo+marca;
    }

    internal bool TrenTapaPremio(Vector3 centro)
    {
        foreach (var manzana in visibles)
            if (manzana.trenInferior && Mathf.Abs(manzana.trenInferior.position.z - centro.z) < 4.65f)
                return true;
        return false;
    }

    internal static Vector2 PosicionDeGlobo(double z,float lateral,float altura)
    {
        if (z<Enlace) return new Vector2(lateral,altura);
        float local=Local(z);
        DistritoNY distrito=Distrito(z);
        if(distrito>=DistritoNY.Muelle) return ExpansionNY.PosicionDeGlobo(distrito,local,lateral,altura);
        if(altura>4.55f) return new Vector2(lateral,altura);
        if(distrito==DistritoNY.Lofts && local>28f && local<48f)
        {
            bool plantaBaja=lateral>=0;
            altura=plantaBaja?Mathf.Clamp(altura,1.64f,2.50f):Mathf.Clamp(altura+1.93f,4.05f,4.76f);
            lateral=plantaBaja?1.52f:Mathf.Lerp(-3.82f,-2.90f,Mathf.InverseLerp(30,44,local));
        }
        else if(distrito==DistritoNY.Elevado && local>=23 && local<=68+ExtensionSubway)
        {
            if(altura>=3.03f) return new Vector2(lateral<0?-1.55f:1.55f,8.50f);
            altura=Mathf.Min(altura,local>=43f?-1.03f:-.79f);
            if(local<31.6f) lateral=1.65f;
            else if(local<43f) lateral=Mathf.Lerp(1.55f,-.53f,Mathf.InverseLerp(31.6f,43f,local));
            else lateral=-.53f;

        }
        return new Vector2(lateral,altura);
    }

    internal CiudadSinFin(Transform padre,Transform mapa,Material mezcla,Material asfalto,Material acera,
        Material linea,Material blanca,GameObject arbol,ArteDelVuelo arte,Shader horizonte,Camera camara)
    {
        raiz=ArteDelVuelo.Nodo(padre,"Ciudad continua",Vector3.zero);
        this.mapa=mapa;
        posicionMapa=mapa.position;
        this.arbol=arbol;
        ladrillos=TexturaLadrillo();
        acabados=new[]
        {
            asfalto,acera,linea,blanca,
            Mate(.52f,.52f,.47f),Mate(.40f,.43f,.40f),Mate(.55f,.286f,.235f),Mate(.66f,.38f,.278f),
            Mate(.75f,.63f,.44f),Mate(.62f,.60f,.51f),Mate(.091f,.138f,.151f),
            Mate(.123f,.308f,.375f),Mate(.30f,.49f,.52f),Mate(.91f,.74f,.38f),Mate(.18f,.362f,.312f),
            Mate(.39f,.48f,.49f),Mate(.98f,.669f,.11f),Mate(.71f,.224f,.16f),Mate(.94f,.875f,.71f),
            Mate(.223f,.367f,.483f),Mate(.157f,.40f,.514f),Mate(.244f,.459f,.373f),Mate(.49f,.31f,.205f),
            Mate(.45f,.306f,.212f),Mate(.305f,.547f,.318f),Mate(.283f,.22f,.13f),Mate(.54f,.80f,.63f),
            Mate(.087f,.255f,.417f),Mate(.45f,.70f,.76f),Mate(.72f,.384f,.255f),Mate(.145f,.325f,.293f),
            Mate(.79f,.315f,.185f),Mate(.63f,.68f,.70f),Mate(.50f,.655f,.229f),Mate(.69f,.37f,.66f),
            new Material(Resources.Load<Shader>("VidrioJardin")) {name="Vidrio del invernadero"},
            Mate(.51f,.429f,.340f)
        };
        acabados[(int)C.Ladrillo].mainTexture=ladrillos;
        acabados[(int)C.Terracota].mainTexture=ladrillos;
        acabados[(int)C.LadrilloMuelle].mainTexture=ladrillos;
        acabados[(int)C.Agua].SetFloat("_Glossiness",.49f);
        acabados[(int)C.AceroTren].SetFloat("_Glossiness",.27f);
        acabados[(int)C.Vidrio].SetFloat("_Glossiness",.37f);
        acabados[(int)C.CristalClaro].SetFloat("_Glossiness",.44f);
        Emitir(C.Luz,new Color(.36f,.225f,.092f));
        Emitir(C.Ruta,new Color(.16f,.31f,.192f));
        PrepararLucesDeCruce();
        luzDeCalle=new LuzDeCalle(raiz,mezcla);
        parque=new FachadasDelParque(mapa,acabados,luzDeCalle);
        Arbol(mapa,-3.22f,36.5f,.78f,true);
        Arbol(mapa,3.15f,63.5f,.82f,true);
        var objetosDelParque=mapa.GetComponentsInChildren<Transform>();
        FachadasDelParque.SepararFarolas(objetosDelParque);
        foreach(var t in objetosDelParque)
        {
            if(FachadasDelParque.EsFarola(t)) luzDeCalle.FarolaDeParque(t);
            if(t.name.StartsWith("Obstaculo_Arbol_",System.StringComparison.Ordinal))
                AjustarColisionDelArbol(t);
        }
        modelos=new ModelosDeLaCiudad(mapa,luzDeCalle);
        manoPeatonal=SemaforoPeatonal.MaterialDePaso(arte,false,out texturaMano);
        marchaPeatonal=SemaforoPeatonal.MaterialDePaso(arte,true,out texturaMarcha);
        foreach(var t in objetosDelParque)
            if(t.name=="Señal peatonal"||t.name=="Luz peatonal") t.gameObject.SetActive(false);
        pasoParque=NuevoPaso(mapa,0,90.9f,-1.15f,1);
        traficoParque=new TraficoDeCruce(mapa,acabados,modelos,0,Rotulo,new Calle(81.1f,1,false,.003f));
        traficoParque.Circular(modelos,-39.60f,39.60f,83.62f,86.55f,9f,.008f);

        if(horizonte)
        {
            fondo=new FondoNY(raiz,horizonte,camara,acabados);
            horizonteExpansion=new Material(horizonte) {name="Siluetas de los nuevos barrios"};
            horizonteExpansion.SetColor("_Horizonte",camara.backgroundColor);
        }
        fuente=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tinta=arte.Plano(new Color(.98f,.96f,.86f),fuente.material.mainTexture);
        tinta.SetFloat("_SoloAlfa",1f);
        Font.textureRebuilt+=Atlas;

        Material Mate(float r,float g,float b) => ArteDelVuelo.Mate(new Color(r,g,b),mezcla);
    }

    void Emitir(C color,Color emision)
    {
        var material=acabados[(int)color];
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor",emision);
    }

    void Atlas(Font atlas)
    {
        if (atlas==fuente) tinta.mainTexture=fuente.material.mainTexture;
    }

    internal void Desvincular()
    {
        Font.textureRebuilt-=Atlas;
        while(visibles.Count>0) Retirar();
        for(int i=4;i<acabados.Length;i++) Object.Destroy(acabados[i]);
        Object.Destroy(tinta);
        Object.Destroy(ladrillos);
        if(horizonteExpansion) Object.Destroy(horizonteExpansion);
        fondo?.Desvincular();
        parque.Desvincular();
        traficoParque.Desvincular();
        modelos.Desvincular();
        luzDeCalle.Desvincular();
        Object.Destroy(manoPeatonal);
        Object.Destroy(marchaPeatonal);
        Object.Destroy(texturaMano);
        Object.Destroy(texturaMarcha);
        Object.Destroy(rojoSemaforo);
        Object.Destroy(ambarSemaforo);
        Object.Destroy(verdeSemaforo);
    }

    internal void Reiniciar(float z)
    {
        while (visibles.Count>0) Retirar();
        siguiente=0;
        tiempoDeTrenes=0;
        posicionDeVuelo=z;
        faseExpansion=Random.Range(0f,17f);
        Origen=0;
        mapa.position=posicionMapa;
        mapa.gameObject.SetActive(true);
        traficoParque.Reiniciar();
        pasoParque.Reiniciar();
        Preparar(z);
    }

    internal void Preparar(float z)
    {
        double punto=z+Origen;
        while(InicioDeManzana(siguiente)<punto+Alcance)
            visibles.Enqueue(Crear(siguiente++));
        while(visibles.Count>0 && visibles.Peek().z+visibles.Peek().longitud < z-Alcance) Retirar();
        if(mapa.gameObject.activeSelf && punto-Alcance>Enlace+8f) mapa.gameObject.SetActive(false);

        fondo?.Colocar(z,Origen);
    }

    internal static float AlturaMaxima(double z)
    {
        if(z<Enlace) return 4.55f;
        float fase=Fase(z);
        if(fase>=CentroUrbano)
            return ExpansionNY.AlturaMaxima(Distrito(z),Local(z));
        float entra=Mathf.SmoothStep(0,1,Mathf.InverseLerp(57f,87f,fase));
        float sale=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(172f+ExtensionSubway,193f+ExtensionSubway,fase));
        float loft=Mathf.SmoothStep(0,1,Mathf.InverseLerp(180f+ExtensionSubway,200f+ExtensionSubway,fase))*
            (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(224f+ExtensionSubway,236f+ExtensionSubway,fase)));
        return Mathf.Max(Mathf.Lerp(4.55f,9.05f,entra*sale),Mathf.Lerp(4.55f,5.85f,loft));
    }

    internal static float AlturaMinima(double z)
    {
        if(z<Enlace || Distrito(z)!=DistritoNY.Elevado) return 1.55f;
        float local=Local(z);
        float entra=Mathf.SmoothStep(0,1,Mathf.InverseLerp(8,25,local));
        float sale=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(68+ExtensionSubway,86+ExtensionSubway,local));
        float profundidad=Mathf.SmoothStep(0,1,Mathf.InverseLerp(37,44,local))*
            (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(65+ExtensionSubway,72+ExtensionSubway,local)));
        return Mathf.Lerp(1.55f,Mathf.Lerp(-1.23f,-1.61f,profundidad),entra*sale);
    }

    internal void Iluminar(float noche,Vector3 ojo)
    {
        luzDeCalle.Iluminar(noche,ojo);
        acabados[(int)C.Luz].SetColor("_EmissionColor",new Color(.36f,.225f,.092f)*(1+noche*.98f));
    }

    internal void AnimarAmbiente(float tiempo)
    {
        modelos.Animar(tiempo);
        if(mapa.gameObject.activeSelf) pasoParque.Animar(tiempo);
        foreach(var manzana in visibles)
            foreach(var paso in manzana.pasos) paso.Animar(tiempo);
    }

    internal void MoverTrenes(float tiempo)
    {
        tiempoDeTrenes=tiempo;
        if(mapa.gameObject.activeSelf)
        {
            traficoParque.AbrirCirculacion();
            ActualizarPaso(pasoParque,traficoParque,tiempo);
            traficoParque.Colocar(tiempo);
        }
        foreach(var manzana in visibles)
        {
            if(manzana.trenIzquierdo) ColocarTrenes(manzana);
            manzana.trafico?.AbrirCirculacion();
            bool abierto=false, aviso=false;
            foreach(var paso in manzana.pasos)
            {
                ActualizarPaso(paso,manzana.trafico,tiempo);
                if(Mathf.Abs(paso.Cebra-manzana.cruceConSemaforo)>8f) continue;
                abierto|=paso.PasoAbierto(tiempo);
                aviso|=paso.AvisoDePaso(tiempo);
            }
            if(manzana.semaforos!=null)
            {
                bool vehiculos=manzana.trafico.CruzanVehiculos(manzana.cruceConSemaforo,tiempo);
                manzana.semaforos.Actualizar(abierto,aviso,vehiculos);
                if(vehiculos) manzana.trafico.DetenerEnCruce(manzana.cruceConSemaforo);
            }
            foreach(var (señal,fase) in manzana.pasosLaterales)
                señal.Mostrar(Mathf.Repeat(tiempo+fase,30f)>19f);
            manzana.trafico?.Colocar(tiempo);
            manzana.expansion?.Mover(tiempo+faseExpansion);
        }
    }

    static void ActualizarPaso(PeatonesDeCruce paso,TraficoDeCruce trafico,float tiempo)
    {
        if(paso.PasoAbierto(tiempo)||paso.AvisoDePaso(tiempo)) trafico?.DetenerEnCruce(paso.Cebra);
        paso.Mover(tiempo,tiempo);
    }

    internal void AnticiparCruces(float z,float velocidad,float tiempo)
    {
        posicionDeVuelo=z;
        if(mapa.gameObject.activeSelf)
        {
            traficoParque.Anticipar(z,velocidad,tiempo);
            pasoParque.Anticipar(z,velocidad,tiempo);
        }
        foreach(var manzana in visibles)
        {
            manzana.trafico?.Anticipar(z,velocidad,tiempo);
            foreach(var paso in manzana.pasos) paso.Anticipar(z,velocidad,tiempo);
            manzana.expansion?.Anticipar(z,velocidad,tiempo+faseExpansion);
        }
    }

    internal float ImpactoTrafico(Vector3 anterior,Vector3 avance,float radio)
    {
        float distancia=mapa.gameObject.activeSelf
            ? Mathf.Min(traficoParque.Impacto(anterior,avance,radio),pasoParque.Impacto(anterior,avance,radio)) : float.PositiveInfinity;
        foreach(var manzana in visibles)
        {
            if (anterior.z < manzana.z - 4f || anterior.z > manzana.z + manzana.longitud + 4f) continue;
            if (manzana.trafico != null) distancia=Mathf.Min(distancia,manzana.trafico.Impacto(anterior,avance,radio));
            foreach(var paso in manzana.pasos) distancia=Mathf.Min(distancia,paso.Impacto(anterior,avance,radio));
        }
        return distancia;
    }

    internal float ImpactoExpansion(Vector3 anterior,Vector3 avance,float radio)
    {
        foreach(var manzana in visibles)
            if(manzana.expansion!=null && anterior.z>=manzana.z-2f && anterior.z<manzana.z+manzana.longitud+2f)
                return manzana.expansion.Impacto(anterior,avance,radio);
        return float.PositiveInfinity;
    }

    void ColocarTrenes(Manzana manzana)
    {
        manzana.previoInferior=manzana.trenInferior.localPosition.z;
        for(int i=0;i<manzana.vagones.Length;i++)
        {
            Transform vagon=manzana.vagones[i];
            manzana.anteriorVagon[i]=vagon.position;
            bool izquierdo=i<2;
            float fase=tiempoDeTrenes*(izquierdo?.161f:.173f)+(izquierdo?0f:Mathf.PI*.88f);
            float ciclo=.5f+.5f*Mathf.Cos(fase);
            float metros=Mathf.Lerp(18.4f,RecorridosNY.ComienzoCurva+46.8f,ciclo)+(i%2==0?-4.21f:4.21f);
            var (p,rumbo)=RecorridosNY.ViaElevada(metros,izquierdo?-1.56f:1.56f);
            vagon.SetLocalPositionAndRotation(p+Vector3.up*RecorridosNY.BaseTrenElevadoY,Quaternion.LookRotation(rumbo));
        }
        float progreso=posicionDeVuelo-manzana.z;
        // Cruza la vía entre los premios. La posición depende del avance real, incluso al cambiar de avión.
        float aproximacion=Mathf.InverseLerp(29f,90f,progreso);
        float tramo=Mathf.SmoothStep(0f,1f,aproximacion);
        manzana.trenInferior.localPosition=new Vector3(-2.39f,RecorridosNY.DesnivelTrenInferior,
            Mathf.Lerp(109.8f,48.65f,tramo));
    }

    internal bool ImpactoTren(Vector3 anterior,Vector3 avance,float radio,out float distancia)
    {
        distancia=float.PositiveInfinity;
        bool tocaArriba=EnRango(6.73f,RecorridosNY.BaseTrenElevadoY+8.07f*RecorridosNY.AlturaTrenElevado);
        bool tocaAbajo=EnRango(6.73f*RecorridosNY.EscalaTrenInferior+RecorridosNY.DesnivelTrenInferior,
            8.07f*RecorridosNY.EscalaTrenInferior+RecorridosNY.DesnivelTrenInferior);
        if(!tocaArriba&&!tocaAbajo) return false;

        foreach(var manzana in visibles)
        {
            if(!manzana.trenIzquierdo || anterior.z<manzana.z-2f || anterior.z>manzana.z+manzana.longitud+2f) continue;
            if(tocaArriba)
            {
                for(int i=0;i<manzana.vagones.Length;i++)
                {
                    Transform vagon=manzana.vagones[i];
                    Vector3 origen=manzana.anteriorVagon[i];
                    if((vagon.position-anterior).sqrMagnitude>115f && (origen-anterior).sqrMagnitude>115f) continue;
                    Vector3 centro=origen+Vector3.up*(7.40f*vagon.localScale.y);
                    Quaternion ajusta=Quaternion.Inverse(vagon.rotation);
                    distancia=Mathf.Min(distancia,ImpactoCaja(ajusta*(anterior-centro),
                        ajusta*(avance-(vagon.position-origen)),new Vector3(1.68f*vagon.localScale.x,1.34f*vagon.localScale.y,7.93f)));
                }
            }
            if(tocaAbajo) distancia=Mathf.Min(distancia,Impacto(manzana.trenInferior,manzana.previoInferior,8.04f));
        }
        return distancia<float.PositiveInfinity;

        bool EnRango(float suelo,float techo) =>
            Mathf.Max(anterior.y,anterior.y+avance.y)+radio>=suelo &&
            Mathf.Min(anterior.y,anterior.y+avance.y)-radio<=techo;

        float Impacto(Transform tren,float previo,float longitud)
        {
            Vector3 punto=tren.position;
            float delta=tren.localPosition.z-previo;
            punto.z-=delta;
            Vector3 relativo=avance-Vector3.forward*delta;
            float escala=tren.localScale.y;
            return ImpactoCaja(anterior-punto-new Vector3(0,7.40f*escala,0),relativo,
                new Vector3(1.74f*tren.localScale.x,1.34f*escala,longitud));
        }

        float ImpactoCaja(Vector3 inicio,Vector3 relativo,Vector3 tamaño)
        {
            var cuerpo=new Bounds(Vector3.zero,tamaño);
            cuerpo.Expand(radio*2);
            if(cuerpo.Contains(inicio)) return 0;
            float alcance=relativo.magnitude;
            if(alcance<=.00001f || !cuerpo.IntersectRay(new Ray(inicio,relativo/alcance),out float toque) ||
                toque>alcance) return float.PositiveInfinity;
            return toque/alcance*avance.magnitude;
        }
    }

    internal float DesplazarOrigen(float z)
    {
        if(z<768f) return 0f;
        float delta=Mathf.Floor(z/Longitud)*Longitud;
        Origen+=delta;
        posicionDeVuelo-=delta;
        var desplazamiento=Vector3.forward*delta;
        mapa.position-=desplazamiento;
        foreach(Manzana manzana in visibles)
        {
            manzana.z-=delta;
            manzana.raiz.position-=desplazamiento;
            if(manzana.trenIzquierdo)
                for(int i=0;i<manzana.anteriorVagon.Length;i++) manzana.anteriorVagon[i]-=desplazamiento;
        }
        return delta;
    }

    void Retirar()
    {
        var manzana=visibles.Dequeue();
        if(manzana.raiz)
        {
            luzDeCalle.RetirarVentanas(manzana.raiz);
            manzana.raiz.gameObject.SetActive(false);
            Object.Destroy(manzana.raiz.gameObject);
        }
        Object.Destroy(manzana.malla);
        manzana.trafico?.Desvincular();
        manzana.expansion?.Desvincular();
        if(manzana.mallaTren) Object.Destroy(manzana.mallaTren);
        if(manzana.mallaTrenInferior) Object.Destroy(manzana.mallaTrenInferior);
    }

    static void SueloDeManzana(GeometriaCalle g,DistritoNY distrito,float longitud)
    {
        const float alcance=117f, altura=-.016f;
        void Base(float izquierda,float derecha,float inicio,float fin) =>
            g.Caja(C.Asfalto,(izquierda+derecha)*.5f,altura-.17f,(inicio+fin)*.5f,
                derecha-izquierda,.34f,fin-inicio);
        if(distrito==DistritoNY.Muelle || distrito==DistritoNY.PatioFerroviario)
        {
            Base(-alcance,0,0,longitud);
            return;
        }
        if(distrito!=DistritoNY.Elevado)
        {
            Base(-alcance,alcance,0,longitud);
            return;
        }
        // El terreno queda abierto entre los muros de la boca y la rampa de retorno.
        const float borde=3.79f;
        Base(-alcance,-borde,0,longitud);
        Base(borde,alcance,0,longitud);
        Base(-borde,borde,0,8.98f);
        Base(-borde,borde,RecorridosNY.FinRampaSubway,longitud);
    }

    Manzana Crear(int indice)
    {
        string[] nombres={"Séptima Avenida","Subway elevado","Lofts y patio","Mercado y plazas",
            "Muelles del East River","Patio ferroviario","Invernaderos de las azoteas","Times Square","Museo de Arte Moderno"};
        float z=(float)(InicioDeManzana(indice)-Origen);
        int distritos=InicioDelDistrito.Length-1;
        int tipo=indice%distritos, ciclo=indice/distritos;
        var distrito=(DistritoNY)tipo;
        var nodo=ArteDelVuelo.Nodo(raiz,nombres[tipo]+" · "+(ciclo+1),new Vector3(0,0,z));
        var geo=new GeometriaCalle(nodo,acabados.Length,luzDeCalle);
        float longitud=InicioDelDistrito[tipo+1]-InicioDelDistrito[tipo];
        var tramo=new Manzana {raiz=nodo,z=z,longitud=longitud};
        void Inscripcion(string contenido,Vector3 p,float giro,float alto) => Rotulo(nodo,contenido,p,giro,alto);
        modelos.Nubes(nodo,longitud,indice,distrito==DistritoNY.Avenida);
        SueloDeManzana(geo,distrito,longitud);
        if(distrito>=DistritoNY.Muelle)
        {
            tramo.expansion=new ExpansionNY(distrito,geo,acabados,horizonteExpansion,Inscripcion,ciclo,modelos,luzDeCalle);
            tramo.expansion.Mover(tiempoDeTrenes+faseExpansion);
            tramo.expansion.Mover(tiempoDeTrenes+faseExpansion);
            if(distrito==DistritoNY.Azoteas)
                for(int lado=-1;lado<=1;lado+=2) AñadirPasoLateral(tramo,lado*11.05f,23.8f,3.55f);
            if(distrito==DistritoNY.TimesSquare)
            {
                tramo.cruceConSemaforo=ExpansionNY.CruceDeTimes;
                tramo.trafico=new TraficoDeCruce(nodo,acabados,modelos,tiempoDeTrenes,Rotulo,
                    new Calle(ExpansionNY.CruceDeTimes,-1,adelanto:-3.65f),new Calle(112.6f,1));
                tramo.trafico.Circular(modelos,3.35f,31.8f,21.5f,114.65f,32f+ciclo*5f);
                tramo.pasos.Add(NuevoPaso(nodo,indice,26.6f,-.95f));
                tramo.pasos.Add(NuevoPaso(nodo,indice,ExpansionNY.CruceDeTimes,-.85f,pendiente:ExpansionNY.PendienteDelPaso));
                tramo.pasos.Add(NuevoPaso(nodo,indice,118.4f,-.95f));
                tramo.semaforos=new SemaforosDelCruce(nodo,rojoSemaforo,verdeSemaforo,acabados[(int)C.Carbon],
                    ambarSemaforo,new Vector2(-7.12f,ExpansionNY.CruceDeTimes-5.0f),
                    new Vector2(7.12f,ExpansionNY.CruceDeTimes+5.0f),false);
            }
            if(distrito==DistritoNY.Museo)
            {
                tramo.pasos.Add(NuevoPaso(nodo,indice,13.85f,-1.7f));
                tramo.pasos.Add(NuevoPaso(nodo,indice,ExpansionNY.LargoMuseo-3.1f,-1.6f));
            }
            tramo.malla=geo.Terminar(acabados);
            return tramo;
        }
        ArquitecturaNY.Calles(geo,longitud,distrito,luzDeCalle);
        Manzanas(geo,distrito,ciclo);
        if(distrito==DistritoNY.Mercado) ExpansionNY.BordeDelMercado(geo,longitud);
        void Plantar(float x,float zz,float escala) => Arbol(nodo,x,zz,escala);
        void PersonaDeAnden(Vector3 p,int variacion,ModelosDeLaCiudad.Gesto gesto) =>
            modelos.Persona(nodo,p,-90f,(ciclo+variacion)%5,"Viajero del andén",gesto);
        switch(distrito)
        {
            case DistritoNY.Avenida:
                RecorridosNY.Puente(geo,Inscripcion);
                break;
            case DistritoNY.Elevado:
                RecorridosNY.Subway(geo,Inscripcion,PersonaDeAnden);
                tramo.trenIzquierdo=ArteDelVuelo.Nodo(nodo,"Subway · vía izquierda",Vector3.zero);
                tramo.trenDerecho=ArteDelVuelo.Nodo(nodo,"Subway · vía derecha",Vector3.zero);
                var primerVagon=tramo.vagones[0]=ArteDelVuelo.Nodo(tramo.trenIzquierdo,"Primer vagón",Vector3.zero);
                var tren=new GeometriaCalle(primerVagon,acabados.Length);
                RecorridosNY.Tren(tren,1,true);
                tramo.mallaTren=tren.Terminar(acabados);
                for(int i=0;i<4;i++)
                {
                    var vagon=i==0?primerVagon:ArteDelVuelo.Nodo(i<2?tramo.trenIzquierdo:tramo.trenDerecho,"Vagón articulado",Vector3.zero);
                    tramo.vagones[i]=vagon;
                    vagon.localScale=new Vector3(1.17f,RecorridosNY.AlturaTrenElevado,1);
                    if(i==0) continue;
                    vagon.gameObject.AddComponent<MeshFilter>().sharedMesh=tramo.mallaTren;
                    vagon.gameObject.AddComponent<MeshRenderer>().sharedMaterials=primerVagon.GetComponent<MeshRenderer>().sharedMaterials;
                }
                tramo.trenInferior=ArteDelVuelo.Nodo(nodo,"Subway · tren subterráneo",Vector3.zero);
                tramo.trenInferior.localScale=new Vector3(1,RecorridosNY.EscalaTrenInferior,1);
                var trenInferior=new GeometriaCalle(tramo.trenInferior,acabados.Length);
                RecorridosNY.Tren(trenInferior,1);
                tramo.mallaTrenInferior=trenInferior.Terminar(acabados);
                ColocarTrenes(tramo);
                ColocarTrenes(tramo);
                break;
            case DistritoNY.Lofts:
                RecorridosNY.Lofts(geo,Inscripcion,Plantar);
                break;
            case DistritoNY.Mercado:
                RecorridosNY.Mercado(geo,Inscripcion,Plantar);
                break;
        }
        Calle[] cruces = distrito switch
        {
            DistritoNY.Avenida when ciclo==0 => new[] { new Calle(42.55f,1,true,adelanto:-3.35f,librea:0,velocidadPropia:2.45f) },
            DistritoNY.Avenida => new[] { new Calle(1.43f,-1), new Calle(42.55f,1,true,librea:0), new Calle(85.65f,-1,true,librea:3) },
            DistritoNY.Elevado => new[] { new Calle(88f,1,false,.464f), new Calle(129.65f,-1,adelanto:-1.25f,velocidadPropia:3.10f) },
            DistritoNY.Lofts when ciclo==0 => new[] { new Calle(22.60f,1,true,adelanto:-.95f,librea:1), new Calle(85.65f,-1,true,adelanto:-.42f,librea:3) },
            DistritoNY.Lofts => new[] { new Calle(22.60f,1,true,librea:1), new Calle(85.65f,-1) },
            _ => new[] { new Calle(42.55f,-1,true,librea:2), new Calle(85.65f,1,true,librea:4) }
        };
        tramo.trafico=new TraficoDeCruce(nodo,acabados,modelos,tiempoDeTrenes,Rotulo,cruces);
        if(distrito==DistritoNY.Avenida || distrito==DistritoNY.Mercado)
        {
            tramo.trafico.Circular(modelos,4.35f,39.7f,3.54f,45.30f,58f+ciclo*7f);
            if(distrito==DistritoNY.Mercado||ciclo>0)
            {
                tramo.trafico.Circular(modelos,-39.7f,-4.35f,44.82f,85.63f,20f+ciclo*13f);
                tramo.trafico.Circular(modelos,-39.1f,-4.52f,3.46f,45.05f,27f+ciclo*11f);
            }
        }
        if(distrito==DistritoNY.Elevado)
            tramo.trafico.Circular(modelos,5.08f,39.8f,89.95f,130.3f,56f+ciclo*6f);

        tramo.trafico.Colocar(tiempoDeTrenes);
        tramo.trafico.Colocar(tiempoDeTrenes);
        bool pasoPeatonal=distrito==DistritoNY.Avenida||distrito==DistritoNY.Mercado;
        bool cruceEnT=distrito==DistritoNY.Lofts;
        tramo.cruceConSemaforo=pasoPeatonal?42.55f:cruceEnT?22.60f:129.65f;
        Vector2 posteIzq,posteDer;
        if(cruceEnT)
        {
            posteIzq=new Vector2(-7.49f,27.77f);
            posteDer=new Vector2(7.49f,27.77f);
        }
        else
        {
            posteIzq=new Vector2(-7.12f,pasoPeatonal?39.1f:longitud-9.82f);
            posteDer=new Vector2(7.12f,pasoPeatonal?49.1f:longitud-5.22f);
        }
        tramo.semaforos=new SemaforosDelCruce(nodo,rojoSemaforo,verdeSemaforo,
            acabados[(int)C.Carbon],ambarSemaforo,posteIzq,posteDer,cruceEnT);
        foreach(float zz in ArquitecturaNY.CebrasPrincipales(longitud,distrito))
        {
            // La aproximación a la boca comparte calle con la cebra del tramo anterior.
            if(distrito==DistritoNY.Elevado&&zz<10f || distrito==DistritoNY.Avenida&&zz>longitud-8f) continue;
            if(distrito==DistritoNY.Avenida&&ciclo==0&&zz!=49f) continue;

            bool primerTramo=ciclo==0&&distrito<=DistritoNY.Elevado;
            float adelanto=distrito==DistritoNY.Elevado?-2f:primerTramo?-1.35f:.14f;
            tramo.pasos.Add(NuevoPaso(nodo,indice,zz,adelanto,primerTramo?1:2));
        }
        int calles=Mathf.RoundToInt(longitud/44f);
        for(int cruce=0;cruce<=calles;cruce++)
        {
            bool interior=cruce>0&&cruce<calles;
            float pasoZ=interior?cruce*44f:cruce==0?2.3f:longitud-2.3f;
            if(cruceEnT&&pasoZ==44f) continue;
            for(int lado=-1;lado<=1;lado+=2)
                AñadirPasoLateral(tramo,lado*11.90f,pasoZ,interior?5.15f:2.6f);
        }
        if(pasoPeatonal)
        {
            Esperar(-7.86f,38.32f,90,0);
            Esperar(-8.51f,38.62f,65,1);
            Esperar(7.63f,50.48f,-90,2);
            Esperar(8.35f,50.12f,-65,3);

        }
        tramo.malla=geo.Terminar(acabados);
        return tramo;

        void Esperar(float x,float zz,float giro,int variante) =>
            modelos.Persona(nodo,new Vector3(x,.073f,zz),giro,(indice+variante)%5,
                "Peatón en la acera",variante==1?ModelosDeLaCiudad.Gesto.ConsultarHora:ModelosDeLaCiudad.Gesto.Esperar);
    }

    void PrepararLucesDeCruce()
    {
        rojoSemaforo=Lente(C.Rojo,new Color(1f,.10f,.047f));
        ambarSemaforo=Lente(C.Amarillo,new Color(1f,.52f,.055f));
        verdeSemaforo=Lente(C.Hoja,new Color(.18f,.96f,.55f));

        Material Lente(C baseColor,Color color)
        {
            var material=new Material(acabados[(int)baseColor]) {name="Óptica activa del cruce"};
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor",color*.64f);
            return material;
        }
    }

    PeatonesDeCruce NuevoPaso(Transform padre,int variante,float z,float adelanto=.14f,int personas=2,float pendiente=0f) =>
        new PeatonesDeCruce(padre,modelos,variante,z,manoPeatonal,marchaPeatonal,acabados[(int)C.Carbon],adelanto,personas,pendiente);

    void AñadirPasoLateral(Manzana tramo,float x,float z,float margen)
    {
        var señal=new SemaforoPeatonal(tramo.raiz,new Vector3(x,0,z-margen),new Vector3(x,0,z+margen),
            manoPeatonal,marchaPeatonal,acabados[(int)C.Carbon]);
        tramo.pasosLaterales.Add((señal,z*.17f+tramo.z*.05f));
    }

    void Manzanas(GeometriaCalle g,DistritoNY tipo,int ciclo)
    {
        int perfil=(int)tipo;
        bool cruceEnT=tipo==DistritoNY.Lofts;
        float[] centros=tipo switch
        {
            DistritoNY.Lofts => new[] {11.02f,34.60f,57.64f,74.55f},
            DistritoNY.Elevado => new[] {13.35f,30.52f,57.64f,74.55f,101.64f,118.55f},
            _ => new[] {13.35f,30.52f,57.64f,74.55f}
        };
        for(int lado=-1;lado<=1;lado+=2)
        {
            for(int i=0;i<centros.Length;i++)
            {
                bool plaza=tipo==DistritoNY.Mercado && lado>0 && i<2;
                int modelo=(i+(lado>0?1:0))%4;
                bool loft=tipo==DistritoNY.Lofts || perfil==1 && i%3==0;
                float altura=Alturas[perfil][modelo]+(ciclo%3==2&&modelo==1?2.65f:0);
                float largo=cruceEnT&&i<2?(i==0?12.23f:10.20f):(i%2==0?16.23f:16.55f);
                bool finalDeLaVia=tipo==DistritoNY.Elevado && lado<0 && i==centros.Length-1;
                float eje=finalDeLaVia?centros[i]-1.60f:centros[i];
                if(finalDeLaVia) largo-=3.7f;
                if (!plaza)
                    ArquitecturaNY.Fachada(g,lado,eje,largo,altura,Fachadas[perfil][modelo],
                        modelo%2==0?C.ToldoVerde:C.ToldoAzul,loft,i!=3 || loft,loft||i==1,i%2==0);
                else
                    ArquitecturaNY.FondoDePlaza(g,centros[i],14.20f+i*2.7f,i==0?C.Ladrillo:C.Estuco);

                // Dos líneas de fondo cierran las vistas de las calles transversales.
                float x=lado*(49.84f+(i%2)*2.1f);
                float y=altura+(modelo%2==0?5.3f:10.45f);
                C pared=Fachadas[perfil][(modelo+2+ciclo%3)%4];
                ArquitecturaNY.FondoUrbano(g,lado,x,centros[i],y,pared,largo-.20f);
                if (i%2==0)
                {
                    float alturaFondo=19.5f+perfil*3.3f+(i==2?7.2f:0f)+(lado>0?5.4f:0f);
                    float centroFondo=cruceEnT&&i==0?centros[i]:centros[i]+8.2f;
                    ArquitecturaNY.FondoUrbano(g,lado,lado*(84f+i*2.9f),centroFondo,
                        alturaFondo,Fachadas[perfil][(modelo+3)%4],cruceEnT&&i==0?12.20f:28.7f);
                }
            }

            if(cruceEnT) ArquitecturaNY.FachadaCruceLoft(g,lado);
            if(tipo==DistritoNY.Elevado)
            {
                ArquitecturaNY.Jardinera(g,lado*7.31f,106.28f,1.58f,.94f);
                Arbol(g.Raiz,lado*7.28f,106.28f,.57f);
                ArquitecturaNY.Banco(g,lado*7.93f,119.35f,lado);
            }

            foreach(float z in new[] {18.7f,57.25f,72.25f})
            {
                if(tipo==DistritoNY.Elevado && lado>0 && z>38 || cruceEnT && z<26.9f) continue;
                ArquitecturaNY.Jardinera(g,lado*7.31f,z,1.86f,.91f);
                if(z==18.7f || z==72.25f) Arbol(g.Raiz,lado*7.30f,z,.59f);
                if(z==57.25f) ArquitecturaNY.Banco(g,lado*7.83f,z-1.6f,lado);
            }


        }
        if(tipo==DistritoNY.Avenida)
        {
            Marquesina(g,-8.66f,14.4f,"DELI & COFFEE",C.ToldoVerde);
            Marquesina(g,8.66f,54.45f,"PARKSIDE BOOKS",C.ToldoAzul);
        }
        if(tipo==DistritoNY.Lofts)
            Marquesina(g,8.66f,12.25f,"PRINT STUDIO",C.AceroVerde);

    }

    void Marquesina(GeometriaCalle g,float x,float z,string texto,C color)
    {
        float lado=Mathf.Sign(x);
        const float alto=3.04f;
        g.Caja(C.AceroVerde,lado*9.161f,alto,z,1.10f,.095f,.13f);
        g.Caja(C.Carbon,lado*8.675f,alto,z,.172f,.39f,1.47f);
        g.Caja(color,lado*8.576f,alto,z,.035f,.312f,1.36f);
        Rotulo(g.Raiz,texto,new Vector3(lado*8.550f,alto,z),90*lado,.13f);
    }

    void Rotulo(Transform donde,string frase,Vector3 pos,float giro,float alto)
    {
        var nodo=ArteDelVuelo.Nodo(donde,frase,pos);
        nodo.localRotation=Quaternion.Euler(0,giro,0);
        var texto=nodo.gameObject.AddComponent<TextMesh>();
        texto.font=fuente;
        texto.fontSize=88;
        texto.characterSize=alto*.11364f;
        texto.anchor=TextAnchor.MiddleCenter;
        texto.alignment=TextAlignment.Center;
        texto.fontStyle=FontStyle.Bold;
        texto.text=frase;
        var renderer=nodo.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=tinta;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
    }

    void Arbol(Transform padre,float x,float z,float escala,bool obstaculo=false)
    {
        if(!arbol) return;
        var ejemplar=Object.Instantiate(arbol,padre,false);
        ejemplar.transform.localPosition=new Vector3(x,.08f,z);
        ejemplar.transform.localScale*=escala;
        ejemplar.transform.localRotation=Quaternion.Euler(0,x<0?23f:174f,0);
        if(obstaculo) AjustarColisionDelArbol(ejemplar.transform);
    }

    static void AjustarColisionDelArbol(Transform arbol)
    {
        bool sustituido=false;
        foreach (MeshFilter pieza in arbol.GetComponentsInChildren<MeshFilter>())
        {
            if (!pieza.sharedMesh || !pieza.sharedMesh.isReadable ||
                !pieza.TryGetComponent(out MeshRenderer visible) || !visible.enabled || visible.forceRenderingOff ||
                pieza.name.Contains("Sombra",System.StringComparison.OrdinalIgnoreCase)) continue;
            if(!pieza.TryGetComponent(out MeshCollider exacto))
                exacto=pieza.gameObject.AddComponent<MeshCollider>();
            exacto.sharedMesh=pieza.sharedMesh;
            exacto.enabled=true;
            sustituido=true;
        }
        if(!sustituido) return;
        foreach (Collider aproximado in arbol.GetComponentsInChildren<Collider>())
            if(aproximado is not MeshCollider) aproximado.enabled=false;
    }

    static Texture2D TexturaLadrillo()
    {
        const int tam=64;
        var text=new Texture2D(tam,tam,TextureFormat.RGBA32,true)
            {name="Aparejo de ladrillo",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4};
        var colores=new Color32[tam*tam];
        for(int y=0;y<tam;y++)
        for(int x=0;x<tam;x++)
        {
            int fila=y/8, xx=(x+fila%2*8)%tam, n=xx/16;
            int baseLuz=239+(fila*11+n*17)%12;
            bool junta=y%8==0 || xx%16==0;
            byte gris=(byte)(junta?197:baseLuz-(y%8==7?13:0));
            colores[y*tam+x]=new Color32(gris,gris,gris,255);
        }
        text.SetPixels32(colores);
        text.Apply(true,true);
        return text;
    }
}
