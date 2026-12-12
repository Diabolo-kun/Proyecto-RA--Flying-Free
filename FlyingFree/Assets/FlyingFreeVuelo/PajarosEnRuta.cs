using UnityEngine;

internal sealed class PajarosEnRuta
{
    sealed class Pajaro
    {
        internal Transform vuelo;
        internal Animator animador;
        internal Vector3 anterior;
        internal double cruce;
        internal int sentido;
        internal float altura;
    }

    readonly Transform raiz;
    readonly Pajaro[] aves = new Pajaro[8];
    double siguiente;
    int numero;

    internal PajarosEnRuta(Transform padre, GameObject modelo, Material plumas, RuntimeAnimatorController aleteo)
    {
        raiz = ArteDelVuelo.Nodo(padre,"Pájaros de la ruta",Vector3.zero);
        for (int i = 0; i < aves.Length; i++)
        {
            var vuelo = ArteDelVuelo.Nodo(raiz,"Pájaro cruzando",Vector3.zero);
            var ejemplar = Object.Instantiate(modelo,vuelo,false);
            ejemplar.transform.localScale *= 1.40f;
            var animador = ejemplar.GetComponentInChildren<Animator>();
            animador.runtimeAnimatorController = aleteo;
            animador.applyRootMotion = false;
            foreach (var renderer in ejemplar.GetComponentsInChildren<Renderer>())
            {
                renderer.sharedMaterial = plumas;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            aves[i] = new Pajaro {vuelo = vuelo, animador = animador};
            vuelo.gameObject.SetActive(false);
        }
    }

    internal void Pausar(bool pausa)
    {
        foreach (var ave in aves) ave.animador.speed=pausa?0f:1f;
    }

    internal void Reiniciar(bool visible)
    {
        Pausar(false);
        siguiente = 329;
        numero = 0;
        raiz.gameObject.SetActive(visible);
        foreach (Pajaro ave in aves) ave.vuelo.gameObject.SetActive(false);
    }

    internal void Reubicar(float metros)
    {
        foreach (Pajaro ave in aves)
        {
            ave.vuelo.localPosition -= Vector3.forward * metros;
            ave.anterior -= Vector3.forward * metros;
        }
    }

    internal void Actualizar(float z, double origen, float tiempo)
    {
        double punto = z + origen;
        foreach (Pajaro ave in aves)
            if (ave.vuelo.gameObject.activeSelf && punto > ave.cruce + 77)
                ave.vuelo.gameObject.SetActive(false);

        if (punto + 63 > siguiente)
        {
            Pajaro libre = System.Array.Find(aves, ave => !ave.vuelo.gameObject.activeSelf);
            if (libre != null)
            {
                libre.cruce = siguiente;
                libre.sentido = numero % 2 == 0 ? 1 : -1;
                libre.altura = (numero==0?3.16f:2.26f) + (numero % 3) * .49f;
                libre.vuelo.localPosition = Mover(libre,punto,origen,tiempo);
                libre.vuelo.localScale = Vector3.one * Visibilidad(libre,punto);
                libre.vuelo.rotation = Quaternion.LookRotation(Vector3.right * libre.sentido + Vector3.forward * .23f);
                libre.vuelo.gameObject.SetActive(true);
                do
                {
                    float intervalo=Mathf.Lerp(78f,34f,Mathf.InverseLerp(320,1040,(float)siguiente));
                    siguiente+=intervalo+(numero++%2==0?0:8f);
                }
                while (CiudadSinFin.ZonaCubierta(siguiente + 3));
            }
        }

        foreach (Pajaro ave in aves)
        {
            if (!ave.vuelo.gameObject.activeSelf) continue;
            ave.anterior = ave.vuelo.localPosition;
            Vector3 ahora = Mover(ave,punto,origen,tiempo);
            Vector3 avance = Vector3.ProjectOnPlane(ahora - ave.anterior,Vector3.up);
            ave.vuelo.localPosition = ahora;
            ave.vuelo.localScale = Vector3.one * Visibilidad(ave,punto);
            if (avance.sqrMagnitude > .00001f)
                ave.vuelo.localRotation = Quaternion.LookRotation(avance);
        }
    }

    static Vector3 Mover(Pajaro ave, double punto, double origen, float tiempo)
    {
        float t = (float)(punto - ave.cruce + 27) / 43f;
        float fuera = Mathf.Max(Mathf.Max(0,-t),Mathf.Max(0,t-1));
        return new Vector3(ave.sentido * Mathf.LerpUnclamped(-8.8f,6.1f,t),
            ave.altura + Mathf.Sin(tiempo * 2.5f + ave.sentido) * .11f + Mathf.SmoothStep(0f,9f,fuera),
            (float)(ave.cruce - origen) + t * 5.1f);
    }

    static float Visibilidad(Pajaro ave,double punto)
    {
        float distancia=(float)(punto-ave.cruce);
        return Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(-63f,-37f,distancia)) *
            Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(76f,40f,distancia));
    }

    internal bool Impacto(Vector3 desde, Vector3 hasta)
    {
        foreach (Pajaro ave in aves)
        {
            float escala=ave.vuelo.localScale.x;
            if (!ave.vuelo.gameObject.activeSelf || escala<.18f || Mathf.Abs(ave.vuelo.localPosition.z-hasta.z)>2.5f) continue;
            Quaternion aLocal=Quaternion.Inverse(ave.vuelo.localRotation);
            Vector3 centro=new Vector3(0,.034f,0)*escala;
            Vector3 proporciones=new Vector3(1f/.17f,1f/.15f,1f/.27f)/escala;
            Vector3 relativo=Vector3.Scale(aLocal*(desde-ave.anterior)-centro,proporciones);
            Vector3 fin=Vector3.Scale(aLocal*(hasta-ave.vuelo.localPosition)-centro,proporciones);
            Vector3 avance=fin-relativo;
            float t=Mathf.Clamp01(-Vector3.Dot(relativo,avance)/Mathf.Max(avance.sqrMagnitude,.000001f));
            if((relativo+avance*t).sqrMagnitude<1f) return true;
        }
        return false;
    }
}
