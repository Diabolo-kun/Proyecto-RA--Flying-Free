using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class ModelosDeLaCiudad
{
    internal enum Gesto { Esperar, MirarVias, ConsultarHora, Estirar, Conducir, Comer, Cobrar, Servir }

    readonly Transform taxi, nube;
    readonly LuzDeCalle luces;
    readonly Transform[] personas = new Transform[5];
    readonly Mesh mallaTaxi, mallaNube;
    readonly Material[] acabadosTaxi, acabadosNube;
    readonly List<PersonaDelParque> paseosParque = new List<PersonaDelParque>();
    readonly List<(Transform nodo, Vector3 origen, Vector3 escala, Transform[] alas)> vida = new();
    readonly List<PersonaDelParque> paseantes = new List<PersonaDelParque>();
    readonly List<(Transform nodo, Vector3 origen, float fase)> nubes = new List<(Transform, Vector3, float)>();

    internal ModelosDeLaCiudad(Transform mapa,LuzDeCalle luces)
    {
        this.luces=luces;
        if (mapa.TryGetComponent(out Animation legado))
        {
            legado.Stop();
            legado.enabled = false;
        }
        var taxisParque = new List<Transform>();
        foreach (Transform objeto in mapa.GetComponentsInChildren<Transform>(true))
        {
            if (objeto.name == "Taxi frente al parque") taxi = objeto;
            else if (objeto.name.StartsWith("Taxi ") || objeto.name.StartsWith("Sedán ")) taxisParque.Add(objeto);
            if (objeto.name.StartsWith("Ave_Vuelo_") || objeto.name.StartsWith("Pez del estanque "))
            {
                bool ave = objeto.name.StartsWith("Ave");
                var alas = new List<Transform>();
                foreach (Transform hijo in objeto)
                    if (hijo.name.StartsWith(ave ? "Ala_Ave_" : "Cola del pez")) alas.Add(hijo);
                Vector3 escala = ave ? new Vector3(4.0f,.20f,3.8f) : new Vector3(.66f,.015f,.58f);
                Vector3 origen=objeto.localPosition;
                if(ave && objeto.position.z<22f)
                    origen+=objeto.parent.InverseTransformVector(new Vector3(0,1.7f,1.3f));
                vida.Add((objeto,origen,escala,alas.ToArray()));
            }
            if (objeto.name == "Nube ligera 1") nube = objeto;
            if (objeto.name.StartsWith("Nube ligera ") || objeto.name.StartsWith("Nube_Cielo_"))
                RegistrarNube(objeto, nubes.Count * 1.67f);
            for (int i = 0; i < personas.Length; i++)
            {
                if (objeto.name != $"Paseante_{i + 1:00}_CTRL") continue;
                personas[i] = objeto;
                paseosParque.Add(new PersonaDelParque(objeto, i, Gesto.Esperar));
                if (objeto.TryGetComponent(out Collider colision)) colision.enabled = false;
            }
        }
        mallaTaxi = Combinar(taxi, out acabadosTaxi);
        if (taxi) taxi.gameObject.SetActive(false);
        foreach (Transform coche in taxisParque) coche.gameObject.SetActive(false);
        mallaNube = Combinar(nube, out Material[] materialesNube);
        acabadosNube = new Material[materialesNube.Length];
        for(int i=0;i<acabadosNube.Length;i++)
        {
            var material=new Material(materialesNube[i]) { name="Nube cálida low poly" };
            if(material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor",new Color(.115f,.094f,.085f));
            }
            acabadosNube[i]=material;
        }
    }

    internal void FarosDeCamion(Transform nodo) => luces.Faros(nodo,true);

    internal Transform Taxi(Transform padre, Vector3 posicion, float giro, string nombre)
    {
        Transform nodo = ArteDelVuelo.Nodo(padre, nombre, posicion);
        nodo.localRotation = Quaternion.Euler(0, giro, 0);
        if (mallaTaxi) Dibujar(nodo, mallaTaxi, acabadosTaxi);
        else CopiarVisual(taxi, nodo);
        luces.Faros(nodo);
        return nodo;
    }

    internal PersonaDelParque Persona(Transform padre, Vector3 punto, float giro, int variante,
        string nombre, Gesto gesto = Gesto.Esperar, bool ambiente = true, float escala = 1f)
    {
        Transform original = personas[variante % personas.Length];
        Transform nodo = ArteDelVuelo.Nodo(padre, nombre, punto);
        nodo.localRotation = Quaternion.Euler(0, giro, 0);
        nodo.localScale = Vector3.one * escala;
        CopiarVisual(original, nodo);
        var persona = new PersonaDelParque(nodo, variante, gesto);
        if (ambiente) paseantes.Add(persona);
        persona.Animar(0);
        return persona;
    }

    internal void Nubes(Transform padre, float largo, int semilla, bool avenida)
    {
        for (int i = 0; i < 3; i++)
        {
            float lado = i % 2 == semilla % 2 ? -1 : 1;
            float fase = semilla * 2.43f + i * 1.82f;
            float lateral = i == 1 ? 2f * Mathf.Cos(fase) : lado * (24f + i * 5f + 4f * Mathf.Cos(fase));
            float altura = i == 1 ? 24f : avenida ? 42f : 33f;
            Vector3 lugar = new Vector3(lateral, altura + 1.65f * Mathf.Sin(fase), largo * (.18f + i * .27f));
            var nodo = ArteDelVuelo.Nodo(padre, "Nube del parque", lugar);
            nodo.localRotation = Quaternion.Euler(0, fase * 48f, 0);
            nodo.localScale = Vector3.one * (.82f + .30f * Mathf.Sin(fase * 1.21f));
            if (mallaNube)
            {
                Vector3 tam = mallaNube.bounds.size;
                Vector3 escala = new Vector3(11.55f / tam.x, 4.52f / tam.y, 9.40f / tam.z);
                for (int l = 0; l < 2; l++)
                {
                    Vector3 corazon = l == 0 ? new Vector3(-1.6f,0,.2f) : new Vector3(2.5f,-.32f,-.75f);
                    Vector3 proporcion = escala * (l == 0 ? .86f : .63f);
                    var forma = ArteDelVuelo.Nodo(nodo,"Lóbulo low poly",
                        corazon - Vector3.Scale(mallaNube.bounds.center,proporcion));
                    forma.localScale = proporcion;
                    Dibujar(forma,mallaNube,acabadosNube).shadowCastingMode = ShadowCastingMode.Off;
                }
            }
            else
            {
                CopiarVisual(nube, nodo);
                foreach (var renderer in nodo.GetComponentsInChildren<MeshRenderer>())
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
            RegistrarNube(nodo, fase);
        }
    }

    void RegistrarNube(Transform nube, float fase) => nubes.Add((nube, nube.localPosition, fase));

    internal void Animar(float tiempo)
    {
        foreach (var persona in paseosParque)
            if (persona.Raiz.gameObject.activeInHierarchy) persona.Pasear(tiempo);

        for (int i = 0; i < vida.Count; i++)
        {
            var animal = vida[i];
            if (!animal.nodo.gameObject.activeInHierarchy) continue;
            bool vuela = animal.alas.Length > 1;
            float fase = tiempo * (vuela ? .21f : .67f) + i * 1.4f;
            animal.nodo.localPosition = animal.origen + Vector3.Scale(animal.escala,
                new Vector3(Mathf.Sin(fase),Mathf.Sin(fase*2f),Mathf.Cos(fase)));
            animal.nodo.localRotation = Quaternion.LookRotation(new Vector3(
                animal.escala.x*Mathf.Cos(fase),0,-animal.escala.z*Mathf.Sin(fase)));
            for (int j = 0; j < animal.alas.Length; j++)
            {
                float aleteo = Mathf.Sin(tiempo * (vuela ? 9f : 7f) + i) * (vuela ? 27f : 13f);
                animal.alas[j].localRotation = vuela ? Quaternion.Euler(0,0,(j==0?1:-1)*aleteo)
                    : Quaternion.Euler(0,aleteo,0);
            }
        }

        for (int i = paseantes.Count - 1; i >= 0; i--)
            if (!paseantes[i].Raiz) paseantes.RemoveAt(i);
            else if (paseantes[i].Raiz.gameObject.activeInHierarchy) paseantes[i].Animar(tiempo);

        for (int i = nubes.Count - 1; i >= 0; i--)
        {
            var nube = nubes[i];
            if (!nube.nodo) nubes.RemoveAt(i);
            else nube.nodo.localPosition = nube.origen +
                new Vector3((Mathf.Sin(tiempo * .085f + nube.fase) - Mathf.Sin(nube.fase)) * 2.1f,
                    Mathf.Sin(tiempo * .10f + nube.fase) * .17f,
                    (Mathf.Cos(tiempo * .067f + nube.fase) - Mathf.Cos(nube.fase)) * 1.35f);
        }
    }

    internal void Desvincular()
    {
        if (mallaTaxi) Object.Destroy(mallaTaxi);
        if (mallaNube) Object.Destroy(mallaNube);
        foreach (var acabado in acabadosNube) Object.Destroy(acabado);
    }

    static MeshRenderer Dibujar(Transform nodo, Mesh malla, Material[] materiales)
    {
        nodo.gameObject.AddComponent<MeshFilter>().sharedMesh = malla;
        var renderer = nodo.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = materiales;
        return renderer;
    }

    static void CopiarVisual(Transform origen, Transform destino)
    {
        if (!origen) return;
        if (origen.TryGetComponent(out MeshFilter filtro) && origen.TryGetComponent(out MeshRenderer renderer))
            Dibujar(destino, filtro.sharedMesh, renderer.sharedMaterials);
        foreach (Transform hijo in origen)
        {
            if (!hijo.gameObject.activeSelf) continue;
            var nodo = ArteDelVuelo.Nodo(destino, hijo.name, hijo.localPosition);
            nodo.localRotation = hijo.localRotation;
            nodo.localScale = hijo.localScale;
            CopiarVisual(hijo, nodo);
        }
    }

    static Mesh Combinar(Transform origen, out Material[] materiales)
    {
        materiales = System.Array.Empty<Material>();
        if (!origen) return null;
        var grupos = new Dictionary<Material, List<CombineInstance>>();
        foreach (var renderer in origen.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (!renderer.enabled || !renderer.TryGetComponent(out MeshFilter filtro)) continue;
            Mesh malla = filtro.sharedMesh;
            if (!malla || !malla.isReadable) return null;
            Material[] acabados = renderer.sharedMaterials;
            for (int i = 0; i < Mathf.Min(acabados.Length, malla.subMeshCount); i++)
            {
                if (!acabados[i]) continue;
                if (!grupos.TryGetValue(acabados[i], out var piezas))
                    grupos.Add(acabados[i], piezas = new List<CombineInstance>());
                piezas.Add(new CombineInstance { mesh = malla, subMeshIndex = i,
                    transform = origen.worldToLocalMatrix * renderer.localToWorldMatrix });
            }
        }
        if (grupos.Count == 0) return null;
        materiales = new Material[grupos.Count];
        var capas = new CombineInstance[grupos.Count];
        int capa = 0;
        foreach (var grupo in grupos)
        {
            var malla = new Mesh { indexFormat = IndexFormat.UInt32 };
            malla.CombineMeshes(grupo.Value.ToArray(), true, true);
            capas[capa] = new CombineInstance { mesh = malla };
            materiales[capa++] = grupo.Key;
        }
        var resultado = new Mesh { name = origen.name + " · malla compartida", indexFormat = IndexFormat.UInt32 };
        resultado.CombineMeshes(capas, false, false);
        foreach (var parte in capas) Object.Destroy(parte.mesh);
        return resultado;
    }

    internal sealed class PersonaDelParque
    {
        readonly Transform torso, cabeza;
        readonly Transform[] caderas = new Transform[2], rodillas = new Transform[2], tobillos = new Transform[2],
            hombros = new Transform[2], codos = new Transform[2];
        readonly Vector3 origenTorso, origenPaseo;
        readonly Vector3 ejePaseo;
        readonly float fase;
        float metrosPaseo, ultimoTiempo=-1f;
        readonly Gesto gesto;

        internal Transform Raiz { get; }

        internal Transform EnMano(string nombre,int mano)
        {
            Transform codo=codos[mano];
            return codo?ArteDelVuelo.Nodo(codo,nombre,new Vector3(0,-.254f,.01f)):null;
        }

        internal PersonaDelParque(Transform raiz, int variante, Gesto gesto)
        {
            Raiz = raiz;
            origenPaseo = raiz.localPosition;
            ejePaseo = raiz.localRotation * Vector3.forward;
            this.gesto = gesto;
            fase = variante * 1.82f;
            foreach (Transform hueso in raiz.GetComponentsInChildren<Transform>(true))
            {
                string nombre = hueso.name;
                if (nombre.EndsWith("_Cuerpo")) torso = hueso;
                if (nombre.EndsWith("_Cabeza")) cabeza = hueso;
                for (int i = 0; i < 2; i++)
                {
                    string lado = i == 0 ? "_1" : "__1";
                    if (nombre.EndsWith("_Muslo" + lado)) caderas[i] = hueso;
                    if (nombre.EndsWith("_Rodilla" + lado)) rodillas[i] = hueso;
                    if (nombre.EndsWith("_Tobillo" + lado)) tobillos[i] = hueso;
                    if (nombre.EndsWith("_Brazo" + lado)) hombros[i] = hueso;
                    if (nombre.EndsWith("_Codo" + lado)) codos[i] = hueso;
                }
            }
            if (torso) origenTorso = torso.localPosition;
        }

        internal void Pasear(float tiempo)
        {
            float fasePaseo = tiempo * .205f + fase;
            float largo = Mathf.Abs(ejePaseo.x) > .5f ? 3.4f : 5.35f;
            Vector3 lateral = Vector3.Cross(Vector3.up,ejePaseo) * .32f;
            Vector3 siguiente = origenPaseo + ejePaseo * (Mathf.Sin(fasePaseo) * largo)
                + lateral * Mathf.Cos(fasePaseo);
            if(ultimoTiempo>=0 && tiempo-ultimoTiempo<.4f)
                metrosPaseo+=Vector3.Distance(Raiz.localPosition,siguiente);
            ultimoTiempo=tiempo;
            Raiz.localPosition=siguiente;
            Vector3 paso = ejePaseo * (Mathf.Cos(fasePaseo) * largo) - lateral * Mathf.Sin(fasePaseo);
            Raiz.localRotation = Quaternion.LookRotation(paso);
            Animar(tiempo,Mathf.Lerp(.22f,1f,Mathf.Abs(Mathf.Cos(fasePaseo))),metrosPaseo);
        }

        internal void Animar(float tiempo, float marcha = 0f, float metros = 0f)
        {
            float aire = Mathf.Sin(tiempo * 2.6f + fase);
            float peso = Mathf.Sin(tiempo * .89f + fase);
            float gestoCiclico = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.25f,.76f,
                Mathf.Sin(tiempo * .57f + fase)));
            float mirarHora = gesto == Gesto.ConsultarHora ? gestoCiclico : 0f;
            float estirar = gesto == Gesto.Estirar ? gestoCiclico : 0f;
            bool conduce = gesto == Gesto.Conducir;
            bool sentado = conduce || gesto==Gesto.Comer;
            float bocado=gesto==Gesto.Comer?gestoCiclico:0f;
            float atender=gesto==Gesto.Cobrar?gestoCiclico:0f;
            bool bandeja=gesto==Gesto.Servir;
            const float ciclo=.82f;
            float paso = metros/ciclo*2f*Mathf.PI;
            if (torso)
            {
                torso.localPosition = origenTorso + new Vector3(peso * .028f,
                    .018f * aire - .026f * marcha * Mathf.Abs(Mathf.Cos(paso)), 0);
                torso.localRotation = Quaternion.Euler(conduce ? 6f : marcha * 4f, peso * 7f, peso * 3.5f);
            }
            Rotar(cabeza, 2f + aire * 2f + mirarHora * 29f + bocado*12f+atender*18f,
                peso * (gesto == Gesto.MirarVias ? 25f : 13f) - mirarHora * 12f, -peso * 2f);
            for (int i = 0; i < 2; i++)
            {
                float signo = i == 0 ? -1 : 1;
                float apoyo = marcha * signo * Mathf.Sin(paso);
                float flexion = marcha * Mathf.Max(0, signo * Mathf.Cos(paso)) * 29f;
                Rotar(caderas[i], sentado ? -76f : apoyo * 26f - 3f, 0, 0);
                Rotar(rodillas[i], sentado ? 84f : 5f + flexion, 0, 0);
                Rotar(tobillos[i], sentado ? -8f : -2f - flexion * .42f, 0, 0);
                if(!conduce && marcha>.035f) Plantar(i,Mathf.Repeat(metros/ciclo+i*.5f,1f),marcha,ciclo);
                float comer=i==0&&gesto==Gesto.Comer ? 1f : 0f;
                bool sostiene=bandeja && i==0;
                Rotar(hombros[i], sostiene ? -14f : conduce ? -32f :
                    -5f-apoyo*21f-(i==0?mirarHora*25f:estirar*34f)-comer*(20f+bocado*19f)-atender*25f,
                    i==0?mirarHora*16f+comer*14f:0,signo*(6f+aire*1.2f));
                Rotar(codos[i], sostiene ? -76f : conduce ? -36f :
                    -9f-Mathf.Max(0,apoyo)*13f-(i==0?mirarHora*78f:estirar*25f)-comer*(25f+bocado*75f)-atender*56f,0,0);
            }
        }

        void Plantar(int i,float fasePaso,float marcha,float ciclo)
        {
            Transform arriba=caderas[i], medio=rodillas[i], pie=tobillos[i];
            if(!arriba || !medio || !pie) return;
            Vector3 inicio=arriba.localPosition;
            float a=medio.localPosition.magnitude,b=pie.localPosition.magnitude;
            const float apoyo=.61f;
            float mitad=ciclo*apoyo*.5f;
            float giro=Mathf.InverseLerp(apoyo,1f,fasePaso);
            float z=fasePaso<=apoyo?mitad-fasePaso*ciclo:Mathf.Lerp(-mitad,mitad,Mathf.SmoothStep(0,1,giro));
            float elevacion=Mathf.Sin(giro*Mathf.PI)*.088f*marcha;
            Vector3 meta=inicio+new Vector3(0,-a-b+.038f+elevacion,z*marcha);
            Vector3 rumbo=(meta-inicio).normalized;
            float d=Mathf.Clamp(Vector3.Distance(meta,inicio),.06f,a+b-.004f);
            float avance=(a*a+d*d-b*b)/(2f*d);
            Vector3 rodilla=inicio+rumbo*avance+Vector3.ProjectOnPlane(Vector3.forward,rumbo).normalized*
                Mathf.Sqrt(Mathf.Max(0,a*a-avance*avance));
            arriba.localRotation=Quaternion.FromToRotation(medio.localPosition,rodilla-inicio);
            medio.localRotation=Quaternion.Inverse(arriba.localRotation)*
                Quaternion.FromToRotation(pie.localPosition,meta-rodilla);
            pie.localRotation=Quaternion.Inverse(arriba.localRotation*medio.localRotation)*Quaternion.Euler(-giro*13f,0,0);
        }

        static void Rotar(Transform hueso, float x, float y, float z)
        {
            if (hueso) hueso.localRotation = Quaternion.Euler(x, y, z);
        }
    }
}

