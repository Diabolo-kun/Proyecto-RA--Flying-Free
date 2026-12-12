using UnityEngine;

internal sealed class SecuenciaDelParque
{
    readonly Transform escena, mano;
    readonly Transform[] utileria;
    Vector3 agarreEnCabina, cabinaInicial, cabinaAlSoltar;
    bool suelto;
    readonly AnimationClip clip;
    readonly Vector3 origen;
    readonly Quaternion giroDelPicnic;
    const float DesdePlegado=4.8f, HastaPlegado=10.72f;
    static readonly Vector3 LugarPicnic=new(-.42f,0,12.85f);
    internal static readonly Vector3 DesplazamientoMenu=new(0,0,-9.50f);
    const float PoseDeEspera=16.65f, FotogramaDeSuelta=16.99f, HastaLanzamiento=17.85f;
    const float PrepararGesto=1.70f, Entrega=1.67f;
    internal const float Suelta=2.22f;
    internal float Duracion=>Suelta+Entrega;
    internal bool Disponible=>escena && clip && mano;

    internal SecuenciaDelParque(Transform mapa)
    {
        clip=Resources.Load<AnimationClip>("PlegarYLanzar");
        if(!clip) return;
        Transform picnic=null;
        foreach(Transform nodo in mapa.GetComponentsInChildren<Transform>(true))
            if(nodo.name=="_Picnic"&&nodo.Find("Nino_Escena_Lanzamiento_CTRL")) { picnic=nodo; break; }
        if(!picnic) return;
        escena=new GameObject("Plegado y lanzamiento originales").transform;
        escena.SetParent(mapa,false);
        escena.SetPositionAndRotation(picnic.position,picnic.rotation);
        Vector3 escala=mapa.lossyScale;
        Vector3 escalaPicnic=picnic.lossyScale;
        escena.localScale=new Vector3(escalaPicnic.x/escala.x,escalaPicnic.y/escala.y,escalaPicnic.z/escala.z);
        foreach(string nombre in new[] {"Nino_Escena_Lanzamiento_CTRL","Nino_Geometria_SKIN","Mesa_Principal_Nino"})
        {
            Transform pieza=picnic.Find(nombre);
            if(pieza) pieza.SetParent(escena,true);
        }
        Transform origenDeLasMallas=picnic.parent.parent.Find("Superficies_Animadas");
        if(origenDeLasMallas)
        {
            Transform mallas=ArteDelVuelo.Nodo(origenDeLasMallas,"Superficies",Vector3.zero);
            mallas.SetParent(escena,true);
            foreach(string nombre in new[] {"Nino_head2","Hoja_Con_Pliegues"})
            {
                Transform pieza=origenDeLasMallas.Find(nombre);
                if(!pieza) continue;
                pieza.SetParent(mallas,false);
                pieza.gameObject.SetActive(true);
                if(pieza.TryGetComponent<SkinnedMeshRenderer>(out var renderer))
                {
                    renderer.enabled=true;
                    renderer.updateWhenOffscreen=true;
                    renderer.forceMatrixRecalculationPerRender=true;
                }
            }
        }
        var objetos=escena.GetComponentsInChildren<Transform>(true);
        var props=new System.Collections.Generic.List<Transform>();
        foreach(var objeto in objetos)
        {
            if(objeto.name=="Nino_Mano_D_JNT") mano=objeto;
            if(objeto.name=="Hoja_Con_Pliegues"||objeto.name=="Nino_Avion_Avion_Papel") props.Add(objeto);
        }
        utileria=props.ToArray();
        origen=escena.localPosition;
        giroDelPicnic=escena.localRotation;
        Ocultar();
    }

    internal void Plegar(float tiempo)
    {
        if(!Disponible) return;
        escena.SetLocalPositionAndRotation(origen+LugarPicnic,giroDelPicnic);
        escena.gameObject.SetActive(true);
        foreach(var prop in utileria)
            if(!prop.gameObject.activeSelf) prop.gameObject.SetActive(true);
        float fotogramaDePlegado=Mathf.Lerp(DesdePlegado,HastaPlegado,Mathf.PingPong(tiempo*.105f,1f));
        clip.SampleAnimation(escena.gameObject,fotogramaDePlegado);
    }

    internal void PrepararLanzamiento(Vector3 inicio,Transform avion,PerfilDeColision perfil)
    {
        cabinaInicial=inicio;
        suelto=false;
        Vector3 alaIzquierda=perfil.Empunaduras[0];
        float amplitud=Mathf.InverseLerp(.20f,.43f,Mathf.Abs(alaIzquierda.x));
        // En alas estrechas el dedo pinza más atrás para dejar la cara fuera del paso.
        Vector3 puntoDeAgarre=Vector3.Lerp(perfil.Izquierda,alaIzquierda,Mathf.Lerp(.54f,.80f,amplitud));
        puntoDeAgarre.y+=.016f;
        agarreEnCabina=avion.localPosition+puntoDeAgarre;
        escena.SetLocalPositionAndRotation(origen+LugarPicnic,giroDelPicnic);
        escena.Rotate(Vector3.up,45f,Space.World);
        escena.gameObject.SetActive(true);

        clip.SampleAnimation(escena.gameObject,PoseDeEspera);
        foreach(var prop in utileria) prop.gameObject.SetActive(false);
        Vector3 manoEnEspera=PuntoDeLaMano();
        Vector3 anclaje=inicio+agarreEnCabina-Vector3.forward*6.70f;
        // Alinea al niño con el avión sobre el paseo y conserva los pies a nivel del suelo.
        escena.position+=new Vector3(anclaje.x-manoEnEspera.x,0f,anclaje.z-manoEnEspera.z);
    }

    Vector3 PuntoDeLaMano() => mano.position+new Vector3(-.026f,.047f,.044f);

    internal Vector3 Lanzar(float tiempo)
    {
        float gesto=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(PrepararGesto,Suelta,tiempo));
        float vuelo=Mathf.Clamp01((tiempo-Suelta)/Entrega);
        float animacion=tiempo<Suelta ? Mathf.Lerp(PoseDeEspera,FotogramaDeSuelta,gesto) :
            Mathf.Lerp(FotogramaDeSuelta,HastaLanzamiento,vuelo);

        if(!suelto)
        {
            clip.SampleAnimation(escena.gameObject,Mathf.Min(animacion,FotogramaDeSuelta));
            cabinaAlSoltar=PuntoDeLaMano()-agarreEnCabina;
            if(tiempo<Suelta) return cabinaAlSoltar;
            suelto=true;
        }

        clip.SampleAnimation(escena.gameObject,animacion);
        float salida=Mathf.SmoothStep(0f,1f,vuelo);
        return Vector3.Lerp(cabinaAlSoltar,cabinaInicial,salida);
    }

    internal void DejarEnParque()
    {
        if (!Disponible) return;
        clip.SampleAnimation(escena.gameObject,HastaLanzamiento);
        foreach(var prop in utileria) prop.gameObject.SetActive(false);
    }

    internal void Ocultar()
    {
        if(escena) escena.gameObject.SetActive(false);
    }
}
