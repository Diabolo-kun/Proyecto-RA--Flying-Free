using UnityEngine;

internal sealed class GlobosDeVuelo
{
    static readonly Color[] Colores = { new Color(.88f,.075f,.15f), new Color(.16f,.66f,.32f), new Color(.99f,.64f,.095f) };
    static readonly int[] Valores = { 100,200,500 };
    const float Radio = .43f;

    sealed class Globo
    {
        internal Transform objeto, modelo;
        internal bool premio;
        internal MeshRenderer latex;
        internal Vector3 centro;
        internal int tipo;
        internal float fase;
    }

    sealed class Rotura
    {
        internal readonly Transform Nodo;
        internal readonly MeshRenderer[] Tiras;
        internal Color Color;
        internal float Comienzo, Fase;

        internal Rotura(Transform padre,Mesh[] mallas,Material material)
        {
            Nodo=ArteDelVuelo.Nodo(padre,"Globo abierto",Vector3.zero);
            Tiras=new MeshRenderer[6];
            for(int i=0;i<Tiras.Length;i++)
            {
                MeshRenderer tira=Superficie(Nodo,mallas[i%2],material);
                tira.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                tira.receiveShadows=false;
                Tiras[i]=tira;
            }
            Nodo.gameObject.SetActive(false);
        }
    }

    readonly Globo[] globos = new Globo[19];
    readonly Transform raiz;
    readonly Mesh[] piezasDeEstallido;
    static readonly Color[] Destellos={new(1f,.84f,.47f),new(1f,.62f,.16f),new(1f,.95f,.71f)};
    const float DuracionEstallido=.235f;
    readonly Rotura[] roturas=new Rotura[3];
    readonly MaterialPropertyBlock colorDeLatex=new();
    static readonly int ColorShader=Shader.PropertyToID("_Color");
    float reloj;
    int turnoDeRotura;
    readonly Material materialDeFragmentos;
    readonly Material cordel;
    readonly AudioClip sonido;
    readonly AudioSource estallido;
    readonly Material[] materiales = new Material[3];
    readonly Vector4[] objetivos;
    readonly CiudadSinFin ciudad;
    System.Random azar;
    int indice, indicePremio, indiceGuia;
    double siguiente;

    internal int Cuenta { get; private set; }
    internal int Puntos { get; private set; }

    internal GlobosDeVuelo(Transform padre, ArteDelVuelo arte, Material baseLit, Mesh cuerpo, Mesh cuerda, Vector4[] objetivos, CiudadSinFin ciudad)
    {
        this.objetivos = objetivos;
        this.ciudad = ciudad;
        raiz = ArteDelVuelo.Nodo(padre, "Globos del recorrido", Vector3.zero);
        for (int i = 0; i < materiales.Length; i++)
        {
            materiales[i] = ArteDelVuelo.Mate(Colores[i], baseLit);
            materiales[i].SetFloat("_Glossiness", .38f);
        }
        cordel = ArteDelVuelo.Mate(new Color(.37f,.32f,.25f),baseLit);
        float escala = .96f / cuerpo.bounds.size.y;
        for (int i = 0; i < globos.Length; i++)
        {
            var globo = ArteDelVuelo.Nodo(raiz, "Globo original", Vector3.zero);
            var modelo = ArteDelVuelo.Nodo(globo, "Modelo Sprint 1", -cuerpo.bounds.center * escala);
            modelo.localScale = Vector3.one * escala;
            MeshRenderer latex = Superficie(modelo,cuerpo,materiales[0]);
            Superficie(modelo,cuerda,cordel);
            globos[i] = new Globo { objeto = globo, modelo = modelo, latex = latex };
            globo.gameObject.SetActive(false);
        }

        materialDeFragmentos=arte.Plano(Color.white);
        piezasDeEstallido=new[] {CrearFragmento(true),CrearFragmento(false)};
        for(int i=0;i<roturas.Length;i++) roturas[i]=new Rotura(raiz,piezasDeEstallido,materialDeFragmentos);
        sonido=CrearEstallido();
        estallido=ArteDelVuelo.Nodo(padre,"Sonido del globo",Vector3.zero).gameObject.AddComponent<AudioSource>();
        estallido.playOnAwake=false;
        estallido.spatialBlend=.82f;
        estallido.minDistance=2.2f;
    }

    static Mesh CrearFragmento(bool destello)
    {
        Vector3[] forma=destello
            ? new[] {new Vector3(0,-.55f,0),new(.072f,.02f,0),new(.047f,.25f,0),new(0,.61f,0),new(-.074f,.07f,0)}
            : new[] {new Vector3(-.25f,-.21f,.01f),new(.19f,-.30f,.036f),new(.27f,.10f,0),
                new(.08f,.30f,-.023f),new(-.29f,.19f,.032f)};
        var malla=new Mesh {name=destello?"Destello de papel":"Trozo de globo",vertices=forma,
            triangles=new[] {0,1,2,0,2,4,4,2,3},colors=new[] {Color.white,Color.white,Color.white,Color.white,Color.white}};
        malla.RecalculateBounds();
        return malla;
    }

    void AnimarRoturas()
    {
        foreach(var rotura in roturas)
        {
            if(!rotura.Nodo.gameObject.activeSelf) continue;
            float edad=reloj-rotura.Comienzo;
            if(edad>=DuracionEstallido) {rotura.Nodo.gameObject.SetActive(false); continue;}

            float t=Mathf.Clamp01(edad/DuracionEstallido);
            float apertura=1f-Mathf.Pow(1f-t,2.4f);
            float alfa=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.46f,1,t));
            for(int i=0;i<rotura.Tiras.Length;i++)
            {
                bool destello=i%2==0;
                float angulo=i*Mathf.PI/3+rotura.Fase+(i%3-1)*.14f;
                Vector3 radial=new(Mathf.Cos(angulo),Mathf.Sin(angulo),0);
                float profundidad=i%3*.081f-.11f;
                Vector3 pos=radial*(.115f+apertura*(destello?.47f:.62f))+
                    new Vector3(0,destello?0:-.14f*t*t,profundidad*apertura);
                Transform pieza=rotura.Tiras[i].transform;
                Quaternion giro=destello
                    ? Quaternion.Euler(0,0,angulo*Mathf.Rad2Deg-90f)
                    : Quaternion.Euler(16+i*21+185*t,i*17+138*t,angulo*Mathf.Rad2Deg-52f-100*t);
                pieza.SetLocalPositionAndRotation(pos,giro);
                float tamano=destello
                    ? Mathf.Lerp(.25f,.46f,Mathf.Min(1,t*5.8f))*(1f-.62f*t)
                    : (.21f+i%3*.035f)*(1f-.31f*t);
                pieza.localScale=Vector3.one*tamano;
                Color color=destello?Destellos[i/2]:Color.Lerp(rotura.Color,Color.white,i%3*.096f);
                color.a=destello?alfa*(1f-.33f*t):alfa;
                colorDeLatex.SetColor(ColorShader,color);
                rotura.Tiras[i].SetPropertyBlock(colorDeLatex);
            }
        }
    }

    static MeshRenderer Superficie(Transform raiz, Mesh malla, Material material)
    {
        var nodo = ArteDelVuelo.Nodo(raiz,malla.name,Vector3.zero);
        nodo.gameObject.AddComponent<MeshFilter>().sharedMesh = malla;
        var renderer = nodo.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = new[] {material};
        if (malla.subMeshCount > 1)
        {
            var materiales = new Material[malla.subMeshCount];
            for (int i = 0; i < materiales.Length; i++) materiales[i] = material;
            renderer.sharedMaterials = materiales;
        }
        return renderer;
    }

    internal void Desvincular()
    {
        foreach(var malla in piezasDeEstallido) Object.Destroy(malla);
        Object.Destroy(materialDeFragmentos);
        Object.Destroy(sonido);
        Object.Destroy(cordel);
        foreach (var material in materiales) Object.Destroy(material);
    }

    internal void Mostrar(bool visible) => raiz.gameObject.SetActive(visible);

    internal void Pausar(bool pausa)
    {
        if(pausa) estallido.Pause();
        else estallido.UnPause();
    }

    internal void Reiniciar()
    {
        Cuenta = Puntos = indice = indicePremio = indiceGuia = turnoDeRotura = 0;
        reloj=0;
        foreach(var rotura in roturas) rotura.Nodo.gameObject.SetActive(false);
        siguiente = objetivos.Length > 0 ? objetivos[0].z : 29;
        azar = new System.Random(2719);
        foreach (Globo globo in globos) globo.objeto.gameObject.SetActive(false);
        estallido.Stop();
    }

    internal void Reubicar(float desplazamiento)
    {
        Vector3 delta = Vector3.forward * desplazamiento;
        foreach (Globo globo in globos)
        {
            globo.centro -= delta;
            globo.objeto.localPosition -= delta;
        }
        foreach(var rotura in roturas) rotura.Nodo.localPosition-=delta;
    }

    internal void Animar(float tiempo, float zVista, double origen)
    {
        reloj=tiempo;
        AnimarRoturas();
        foreach (Globo globo in globos)
            if (globo.objeto.gameObject.activeSelf && globo.centro.z < zVista - 75f)
                globo.objeto.gameObject.SetActive(false);

        while (true)
        {
            double premio = CiudadSinFin.PremioDelSubway(indicePremio);
            double guia = CiudadSinFin.GuiaDeAzotea(indiceGuia);
            double zAbsoluta = System.Math.Min(siguiente,System.Math.Min(premio,guia));
            if (zAbsoluta - origen >= zVista + 174f) break;
            Globo libre = System.Array.Find(globos, globo => !globo.objeto.gameObject.activeSelf);
            if (libre == null) break;

            Vector4 candidato;
            bool esGuia = guia == zAbsoluta;
            libre.premio = premio == zAbsoluta;
            if (libre.premio)
            {
                candidato = new Vector4(-2.39f, -1.02f, 0, 2);
                indicePremio++;
            }
            else if (esGuia)
            {
                candidato = new Vector4(0,indiceGuia%2==0?4.7f:6.87f,0,1);
                indiceGuia++;
            }
            else if (indice < objetivos.Length)
            {
                candidato = objetivos[indice++];
                siguiente = indice < objetivos.Length ? objetivos[indice].z : candidato.z + 27f;
            }
            else
            {
                float altura = 1.87f + (float)azar.NextDouble() * 1.31f;
                float lateral = (float)azar.NextDouble() * 4.35f - 2.175f;
                int rareza = azar.Next(100);
                candidato = new Vector4(lateral,altura,0,rareza < 61 ? 0 : rareza < 90 ? 1 : 2);
                siguiente += azar.Next(22,42);
            }
            if (zAbsoluta - origen < zVista - 75f) continue;
            libre.tipo = Mathf.Clamp(Mathf.RoundToInt(candidato.w),0,2);
            Vector2 posicion = (libre.premio || esGuia) ? new Vector2(candidato.x, candidato.y)
                : CiudadSinFin.PosicionDeGlobo(zAbsoluta,candidato.x,candidato.y);
            libre.centro = new Vector3(posicion.x,posicion.y,(float)(zAbsoluta - origen));
            libre.fase = (float)azar.NextDouble() * 5.2f;
            libre.objeto.localScale = Vector3.one * (libre.tipo == 2 ? .82f : 1f);
            var mats = libre.latex.sharedMaterials;
            for (int i = 0; i < mats.Length; i++) mats[i] = materiales[libre.tipo];
            libre.latex.sharedMaterials = mats;
            libre.objeto.name = libre.premio ? "Globo dorado · vía izquierda" : (esGuia ? "Globo de ascenso" : "Globo original");
            libre.objeto.gameObject.SetActive(true);
        }

        foreach (Globo globo in globos)
        {
            if (!globo.objeto.gameObject.activeSelf) continue;
            float fase = tiempo * (globo.tipo == 2 ? 1.85f : 1.11f) + globo.fase;
            bool visible = !globo.premio || !ciudad.TrenTapaPremio(globo.centro);
            if (globo.modelo.gameObject.activeSelf != visible) globo.modelo.gameObject.SetActive(visible);
            float lateral = globo.premio ? .11f : globo.tipo == 0 ? .09f : globo.tipo == 1 ? .28f : .45f;
            globo.objeto.localPosition = globo.centro + new Vector3(Mathf.Sin(fase) * lateral,.103f * Mathf.Cos(fase + .4f),0);
            globo.objeto.localRotation = Quaternion.Euler(2f,0,Mathf.Cos(fase) * 7f);
        }
    }

    internal void Detectar(Vector3 desde, Vector3 hasta)
    {
        Vector3 avance = hasta - desde;
        if (avance.sqrMagnitude < .000001f) return;
        foreach (Globo globo in globos)
        {
            if (!globo.objeto.gameObject.activeSelf || !globo.modelo.gameObject.activeSelf) continue;
            Vector3 centro = globo.objeto.position;
            if (centro.z < desde.z - 1 || centro.z > hasta.z + 1) continue;
            float t = Mathf.Clamp01(Vector3.Dot(centro - desde,avance) / avance.sqrMagnitude);
            float radio = Radio * (globo.tipo == 2 ? .82f : 1f) + .25f;
            if ((centro - (desde + avance * t)).sqrMagnitude > radio * radio) continue;
            globo.objeto.gameObject.SetActive(false);
            Cuenta++;
            Puntos += Valores[globo.tipo];
            Rotura rotura=roturas[turnoDeRotura++%roturas.Length];
            rotura.Nodo.position=centro;
            rotura.Nodo.localScale=globo.objeto.localScale;
            rotura.Comienzo=reloj;
            rotura.Color=Colores[globo.tipo];
            rotura.Fase=.45f+globo.fase*.24f;
            Vector3 direccion=Vector3.ProjectOnPlane(avance,Vector3.up);
            if(direccion.sqrMagnitude>.0001f) rotura.Nodo.rotation=Quaternion.LookRotation(direccion);
            rotura.Nodo.gameObject.SetActive(true);
            AnimarRoturas();
            estallido.transform.position=centro;
            estallido.PlayOneShot(sonido,.36f);
        }
    }

    static AudioClip CrearEstallido()
    {
        const int frecuencia = 44100;
        float[] datos = new float[5200];
        var aleatorio = new System.Random(186);
        float anterior = 0;
        for (int i = 0; i < datos.Length; i++)
        {
            float t = i / (float)frecuencia;
            float ruido = (float)aleatorio.NextDouble() * 2f - 1f;
            float golpe = Mathf.Sin(2 * Mathf.PI * (120f * t - 250f * t * t)) * Mathf.Exp(-49f * t) * .53f;
            datos[i] = Mathf.Clamp((ruido - .46f * anterior) * Mathf.Exp(-75f * t) * .38f + golpe,-1,1);
            anterior = ruido;
        }
        var audio = AudioClip.Create("Estallido de globo",datos.Length,1,frecuencia,false);
        audio.SetData(datos,0);
        return audio;
    }
}
