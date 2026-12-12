using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class LuzDeCalle
{
    readonly struct Foco
    {
        internal readonly Transform Nodo;
        internal readonly Color Color;
        internal readonly float Alcance, Angulo, Potencia;
        internal Foco(Transform nodo,Color color,float alcance,float angulo,float potencia)
        {
            Nodo=nodo; Color=color; Alcance=alcance; Angulo=angulo; Potencia=potencia;
        }
    }

    static readonly Color Ambar=new(1f,.77f,.46f), Blanco=new(1f,.91f,.73f), Rojo=new(1f,.11f,.058f);
    readonly Material vidrio, delantero, trasero, haz, luzDeVentana, proyeccion;
    readonly Texture2D difusion;
    readonly Mesh quad, cono, aperturaVentana;
    readonly Transform iluminacion;
    readonly Light[] calle=new Light[4], vehiculos=new Light[4], pantallas=new Light[2];
    readonly Foco?[] actualesCalle=new Foco?[4], actualesVehiculos=new Foco?[4];
    readonly List<Foco> farolas=new(), faros=new();
    readonly Dictionary<Transform,Mesh> ventanas=new();
    readonly List<Foco> leds=new();
    readonly Foco?[] actualesLed=new Foco?[2], elegidasLed=new Foco?[2];
    readonly int lucesAnteriores;
    float proximaSeleccion;
    Vector3 origenSeleccion;
    readonly Foco?[] elegidasCalle=new Foco?[4], elegidosVehiculos=new Foco?[4];

    internal LuzDeCalle(Transform padre,Material baseMate)
    {
        vidrio=new Material(baseMate) {name="Cristal ámbar de las farolas"};
        delantero=new Material(baseMate) {name="Óptica delantera"};
        trasero=new Material(baseMate) {name="Óptica trasera"};
        haz=new Material(Resources.Load<Shader>("HazDeFarola")) {name="Resplandor en el aire de la farola"};
        luzDeVentana=new Material(haz) {name="Luz difusa de ventanas"};
        luzDeVentana.SetFloat("_Ventana",1f);
        proyeccion=new Material(Shader.Find("Flying Free/Interfaz de vuelo")) {name="Difusión fija del alumbrado"};
        difusion=Difusion();
        proyeccion.mainTexture=difusion;
        proyeccion.renderQueue=2999;
        iluminacion=ArteDelVuelo.Nodo(padre,"Iluminación próxima",Vector3.zero);
        lucesAnteriores=QualitySettings.pixelLightCount;
        QualitySettings.pixelLightCount=Mathf.Max(lucesAnteriores,4);
        CrearLuces(calle);
        CrearLuces(vehiculos);
        CrearLuces(pantallas);

        quad=new Mesh {name="Cara de óptica compartida"};
        quad.vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(.5f,-.5f),new Vector3(.5f,.5f),new Vector3(-.5f,.5f)};
        quad.triangles=new[]{0,2,1,0,3,2};
        quad.RecalculateNormals();
        quad.RecalculateBounds();
        cono=CrearCono();
        aperturaVentana=CrearAperturaVentana();
        Iluminar(0,Vector3.zero);
    }

    void CrearLuces(Light[] luces)
    {
        for(int i=0;i<luces.Length;i++)
        {
            Transform nodo=ArteDelVuelo.Nodo(iluminacion,"Foco reutilizable",Vector3.zero);
            Light luz=luces[i]=nodo.gameObject.AddComponent<Light>();
            luz.type=LightType.Spot;
            luz.shadows=LightShadows.None;
            luz.enabled=false;
            luz.intensity=0f;
        }
    }

    internal void FarolaDeParque(Transform farola)
    {
        Renderer[] piezas=farola.GetComponentsInChildren<MeshRenderer>();
        bool tieneCristal=false;
        Bounds cristal=default;
        foreach(var pieza in piezas)
        {
            if(!pieza.name.StartsWith("Cristal_Farol",System.StringComparison.OrdinalIgnoreCase) && pieza.name!="Faro") continue;
            Material[] ranuras=pieza.sharedMaterials;
            for(int i=0;i<ranuras.Length;i++) ranuras[i]=vidrio;
            pieza.sharedMaterials=ranuras;
            if(!tieneCristal) cristal=pieza.bounds;
            else cristal.Encapsulate(pieza.bounds);
            tieneCristal=true;
        }
        if(!tieneCristal) return;

        Vector3 punto=cristal.center;
        punto.y=cristal.min.y+cristal.size.y*.32f;
        Vector3 suelo=new Vector3(punto.x,farola.position.y+.04f,punto.z);
        ConoDeFarola(farola,punto,suelo,1.58f);
    }

    internal void FarolaDeCalle(Transform padre,Vector3 emisor,Vector3 suelo)
    {
        Placa(padre,"Cristal iluminado",emisor,Quaternion.Euler(90,0,0),new Vector2(.31f,.23f),vidrio);
        ConoDeFarola(padre,padre.TransformPoint(emisor),padre.TransformPoint(suelo),1.85f);
    }

    void ConoDeFarola(Transform padre,Vector3 arriba,Vector3 abajo,float radio)
    {
        Vector3 eje=abajo-arriba;
        float alto=eje.magnitude;
        if(alto<.30f) return;
        var nodo=ArteDelVuelo.Nodo(padre,"Haz suave de farola",Vector3.zero);
        nodo.SetPositionAndRotation(arriba,Quaternion.LookRotation(eje,Vector3.forward));
        Vector3 escala=padre.lossyScale;
        nodo.localScale=new Vector3(radio/escala.x,radio/escala.y,alto/escala.z);
        Renderizar(nodo,cono,haz);
        Placa(padre,"Proyección continua bajo la farola",padre.InverseTransformPoint(abajo),
            Quaternion.Inverse(padre.rotation)*Quaternion.Euler(90f,0f,0f),new Vector2(radio*2.35f,radio*2.20f),proyeccion);
        farolas.Add(new Foco(nodo,Ambar,alto+2.5f,Mathf.Atan2(radio,alto)*Mathf.Rad2Deg*2f+11f,3.8f));
    }

    internal void AgruparVentanas(Transform padre,List<Matrix4x4> matrices)
    {
        var mezcla=new CombineInstance[matrices.Count];
        for(int i=0;i<mezcla.Length;i++)
            mezcla[i]=new CombineInstance {mesh=aperturaVentana,transform=matrices[i]};
        var malla=new Mesh {name="Proyecciones de ventanas",indexFormat=matrices.Count*aperturaVentana.vertexCount>65535
            ? IndexFormat.UInt32 : IndexFormat.UInt16};
        malla.CombineMeshes(mezcla,true,true);
        malla.UploadMeshData(true);
        var conjunto=ArteDelVuelo.Nodo(padre,"Luz tenue de ventanas",Vector3.zero);
        Renderizar(conjunto,malla,luzDeVentana);
        ventanas.Add(padre,malla);
    }

    static Mesh CrearAperturaVentana()
    {
        // En z=0 se conserva el ancho y la altura del cristal. El volumen se abre hacia la calle.
        Vector2[] esquinas={new(-.5f,-.5f),new(.5f,-.5f),new(.5f,.5f),new(-.5f,.5f)};
        var vertices=new List<Vector3>(36);
        var uv=new List<Vector2>(36);
        var triangulos=new List<int>(54);
        for(int lado=0;lado<4;lado++)
        {
            Vector2 a=esquinas[lado],b=esquinas[(lado+1)%4];
            for(int i=0;i<2;i++)
            {
                float inicio=i*.48f,fin=i==0?.48f:1f;
                Cara(Punto(a,inicio),Punto(b,inicio),Punto(b,fin),Punto(a,fin),inicio,fin);
            }
        }
        // El velo frontal ocupa toda la abertura, también cuando se mira de frente al cristal.
        Cara(Punto(esquinas[0],.014f),Punto(esquinas[1],.014f),Punto(esquinas[2],.014f),
            Punto(esquinas[3],.014f),.014f,.014f);

        var malla=new Mesh{name="Apertura rectangular de ventana"};
        malla.SetVertices(vertices);
        malla.SetUVs(0,uv);
        malla.SetTriangles(triangulos,0);
        malla.RecalculateNormals();
        malla.RecalculateBounds();
        return malla;

        Vector3 Punto(Vector2 p,float distancia) =>
            new(p.x*(1+distancia*.82f),p.y*(1+distancia*.48f)-distancia*.52f,distancia);

        void Cara(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float inicio,float fin)
        {
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            uv.Add(new(0,inicio)); uv.Add(new(1,inicio)); uv.Add(new(1,fin)); uv.Add(new(0,fin));
            triangulos.Add(n); triangulos.Add(n+1); triangulos.Add(n+2);
            triangulos.Add(n); triangulos.Add(n+2); triangulos.Add(n+3);
        }
    }

    internal void RetirarVentanas(Transform padre)
    {
        if(ventanas.Remove(padre,out var malla)) UnityEngine.Object.Destroy(malla);
    }

    internal void Pantalla(Transform padre,Vector3 p,Vector3 frente,Color color)
    {
        Transform emisor=ArteDelVuelo.Nodo(padre,"Emisor LED",p);
        emisor.localRotation=Quaternion.LookRotation(frente+Vector3.down*.68f);
        leds.Add(new Foco(emisor,Color.Lerp(color,Color.white,.18f),12.8f,101f,3.8f));
    }

    internal void Faros(Transform padre,bool camion=false)
    {
        float sentido=camion?-1f:1f;
        foreach(float lado in new[] {-1f,1f})
        {
            Vector3 frente=camion?new Vector3(lado*.67f,.832f,-2.228f):new Vector3(lado*.641f,.778f,2.227f);
            Vector3 atras=camion?new Vector3(lado*.752f,.712f,1.91f):new Vector3(lado*.671f,.765f,-2.240f);
            Optica(frente,sentido,true,camion?new Vector2(.214f,.132f):new Vector2(.34f,.137f));
            Optica(atras,-sentido,false,camion?new Vector2(.13f,.23f):new Vector2(.28f,.14f));
        }

        void Optica(Vector3 pos,float direccion,bool frontal,Vector2 tamano)
        {
            Placa(padre,frontal?"Faro delantero encendido":"Piloto trasero encendido",
                pos,Quaternion.Euler(0,direccion>0?180:0,0),tamano,frontal?delantero:trasero);
            var foco=ArteDelVuelo.Nodo(padre,"Proyección del faro",pos+new Vector3(0,0,direccion*.025f));
            foco.localRotation=Quaternion.LookRotation(new Vector3(0,frontal?-.16f:-.23f,direccion));
            faros.Add(new Foco(foco,frontal?Blanco:Rojo,frontal?10.8f:3.40f,frontal?43f:66f,frontal?4.6f:1.75f));
        }
    }

    internal void Iluminar(float noche,Vector3 ojo)
    {
        Emitir(vidrio,new Color(.90f,.64f,.35f),Ambar,.075f+noche*1.52f);
        Emitir(delantero,new Color(1f,.89f,.68f),Blanco,.32f+noche*1.36f);
        Emitir(trasero,new Color(.90f,.13f,.065f),Rojo,.45f+noche*1.65f);
        haz.SetColor("_Color",new Color(1f,.76f,.41f,.009f+noche*.115f));
        luzDeVentana.SetColor("_Color",new Color(1f,.71f,.42f,.003f+noche*.064f));
        proyeccion.SetColor("_Color",new Color(1f,.76f,.47f,noche*.23f));
        if(Time.unscaledTime>=proximaSeleccion || (ojo-origenSeleccion).sqrMagnitude>4f)
        {
            proximaSeleccion=Time.unscaledTime+.15f;
            origenSeleccion=ojo;
            farolas.RemoveAll(f=>!f.Nodo);
            faros.RemoveAll(f=>!f.Nodo);
            leds.RemoveAll(f=>!f.Nodo);
            Seleccionar(elegidasCalle,farolas,34f,ojo);
            Seleccionar(elegidosVehiculos,faros,19f,ojo);
            Seleccionar(elegidasLed,leds,24f,ojo);
        }
        Activar(calle,actualesCalle,elegidasCalle,noche*.95f+.012f);
        Activar(vehiculos,actualesVehiculos,elegidosVehiculos,noche*.93f+.070f);
        Activar(pantallas,actualesLed,elegidasLed,noche*.82f+.032f);
    }

    static void Emitir(Material material,Color baseColor,Color color,float potencia)
    {
        material.color=baseColor;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor",color*potencia);
    }

    static void Seleccionar(Foco?[] elegidos,List<Foco> fuentes,float alcance,Vector3 ojo)
    {
        for(int i=0;i<elegidos.Length;i++)
        {
            Foco? mejor=null;
            float limite=alcance*alcance;
            foreach(var fuente in fuentes)
            {
                if(!fuente.Nodo || !fuente.Nodo.gameObject.activeInHierarchy) continue;
                float d=(fuente.Nodo.position-ojo).sqrMagnitude;
                if(d>=limite) continue;
                bool repetida=false;
                for(int n=0;n<i&&!repetida;n++)
                    repetida=elegidos[n]?.Nodo==fuente.Nodo;
                if(repetida) continue;
                limite=d;
                mejor=fuente;
            }
            elegidos[i]=mejor;
        }
    }

    static void Activar(Light[] luces,Foco?[] actuales,Foco?[] elegidos,float fuerza)
    {
        float dt=Mathf.Clamp(Time.unscaledDeltaTime,.012f,.064f);
        for(int i=0;i<luces.Length;i++)
        {
            var luz=luces[i];
            if(actuales[i]?.Nodo!=elegidos[i]?.Nodo)
            {
                luz.intensity=Mathf.MoveTowards(luz.intensity,0,dt*12f);
                if(luz.intensity<=.02f || !(actuales[i]?.Nodo))
                    actuales[i]=elegidos[i];
            }
            luz.enabled=actuales[i] is Foco f && f.Nodo && f.Nodo.gameObject.activeInHierarchy;
            if(!luz.enabled) { luz.intensity=0; continue; }

            var foco=actuales[i].Value;
            luz.transform.SetPositionAndRotation(foco.Nodo.position,foco.Nodo.rotation);
            luz.color=foco.Color;
            luz.range=foco.Alcance;
            luz.spotAngle=foco.Angulo;
            if(foco.Nodo==elegidos[i]?.Nodo)
                luz.intensity=Mathf.MoveTowards(luz.intensity,foco.Potencia*fuerza,dt*10f);
        }
    }

    static Texture2D Difusion()
    {
        const int tam=64;
        var pixeles=new Color32[tam*tam];
        for(int y=0;y<tam;y++)
        for(int x=0;x<tam;x++)
        {
            Vector2 p=new((x+.5f)*2f/tam-1f,(y+.5f)*2f/tam-1f);
            float a=1f-Mathf.SmoothStep(0,1,p.magnitude);
            pixeles[y*tam+x]=new Color32(255,255,255,(byte)(a*255f));
        }
        var imagen=new Texture2D(tam,tam,TextureFormat.RGBA32,false) {name="Caída suave de la luz",wrapMode=TextureWrapMode.Clamp};
        imagen.SetPixels32(pixeles);
        imagen.Apply(false,true);
        return imagen;
    }

    static Mesh CrearCono()
    {
        const int segmentos=16;
        var puntos=new Vector3[(segmentos+1)*2];
        var uv=new Vector2[puntos.Length];
        var indices=new int[segmentos*6];
        for(int i=0;i<=segmentos;i++)
        {
            float fraccion=(float)i/segmentos,a=fraccion*2f*Mathf.PI;
            Vector3 radio=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
            puntos[2*i]=radio*.068f;
            puntos[2*i+1]=radio+Vector3.forward;
            uv[2*i]=new Vector2(fraccion,0);
            uv[2*i+1]=new Vector2(fraccion,1);
            if(i==segmentos) continue;
            int k=i*6,j=i*2;
            indices[k]=j; indices[k+1]=j+3; indices[k+2]=j+1;
            indices[k+3]=j; indices[k+4]=j+2; indices[k+5]=j+3;
        }
        var malla=new Mesh {name="Volumen suave de luz",vertices=puntos,uv=uv,triangles=indices};
        malla.RecalculateNormals();
        malla.RecalculateBounds();
        return malla;
    }

    Transform Placa(Transform padre,string nombre,Vector3 p,Quaternion giro,Vector2 tam,Material material)
    {
        Transform nodo=ArteDelVuelo.Nodo(padre,nombre,p);
        nodo.localRotation=giro;
        nodo.localScale=new Vector3(tam.x,tam.y,1);
        Renderizar(nodo,quad,material);
        return nodo;
    }

    static void Renderizar(Transform nodo,Mesh malla,Material material)
    {
        nodo.gameObject.AddComponent<MeshFilter>().sharedMesh=malla;
        var r=nodo.gameObject.AddComponent<MeshRenderer>();
        r.sharedMaterial=material;
        r.shadowCastingMode=ShadowCastingMode.Off;
        r.receiveShadows=false;
    }

    internal void Desvincular()
    {
        QualitySettings.pixelLightCount=lucesAnteriores;
        UnityEngine.Object.Destroy(iluminacion.gameObject);
        foreach(var malla in ventanas.Values) UnityEngine.Object.Destroy(malla);
        ventanas.Clear();
        UnityEngine.Object.Destroy(quad);
        UnityEngine.Object.Destroy(cono);
        UnityEngine.Object.Destroy(vidrio);
        UnityEngine.Object.Destroy(delantero);
        UnityEngine.Object.Destroy(trasero);
        UnityEngine.Object.Destroy(haz);
        UnityEngine.Object.Destroy(luzDeVentana);
        UnityEngine.Object.Destroy(aperturaVentana);
        UnityEngine.Object.Destroy(proyeccion);
        UnityEngine.Object.Destroy(difusion);
    }
}
