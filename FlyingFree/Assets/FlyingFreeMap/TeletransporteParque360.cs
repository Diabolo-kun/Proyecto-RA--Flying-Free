using System;
using UnityEngine;
using UnityEngine.Rendering;

sealed class TeletransporteParque360
{
    const int Tramos = 32;
    const int SegmentosAnillo = 32;
    const float DuracionArco = 1.25f;
    const float VelocidadArco = 8f;
    const float AlturaSobreSuelo = .045f;
    static readonly Color Valido = new Color(.35f, .96f, .83f);
    static readonly Color Bloqueado = new Color(1f, .48f, .38f);

    readonly CharacterController controlador;
    readonly Transform vista;
    readonly int capa;
    readonly int mascara;
    readonly Vector3[] puntos = new Vector3[Tramos + 1];
    readonly Collider[] obstaculos = new Collider[12];
    Renderer estanque;
    LineRenderer arco, anillo;
    Material material;
    bool apuntando;

    public TeletransporteParque360(CharacterController controlador, Transform vista)
    {
        this.controlador = controlador;
        this.vista = vista;
        capa = controlador.gameObject.layer;
        mascara = 1 << capa;
    }

    public bool Actualizar(Ray rayo, bool gatilloPresionado, bool acabaDePulsar)
    {
        if (acabaDePulsar && gatilloPresionado) apuntando = true;
        if (!apuntando) return false;

        if (!estanque)
            estanque = GameObject.Find("Agua_Tranquila")?.GetComponent<Renderer>();
        int cantidad = Trazar(rayo, out RaycastHit contacto);
        bool valido = BuscarDestino(contacto, out Vector3 desplazamiento);
        if (gatilloPresionado)
        {
            Dibujar(cantidad, valido, contacto);
            return false;
        }

        Cancelar();
        if (!valido) return false;

        controlador.enabled = false;
        controlador.transform.position += desplazamiento;
        controlador.enabled = true;
        return true;
    }

    int Trazar(Ray rayo, out RaycastHit contacto)
    {
        puntos[0] = rayo.GetPoint(.07f);
        for (int i = 1; i <= Tramos; i++)
        {
            float tiempo = i * (DuracionArco / Tramos);
            Vector3 punto = puntos[0] + rayo.direction * (VelocidadArco * tiempo)
                + Vector3.down * (4.905f * tiempo * tiempo);
            Vector3 tramo = punto - puntos[i - 1];
            if (Physics.Raycast(puntos[i - 1], tramo.normalized, out contacto, tramo.magnitude,
                mascara, QueryTriggerInteraction.Ignore))
            {
                puntos[i] = contacto.point;
                return i + 1;
            }
            puntos[i] = punto;
        }
        contacto = default;
        return puntos.Length;
    }

    bool BuscarDestino(RaycastHit contacto, out Vector3 desplazamiento)
    {
        desplazamiento = default;
        if (!contacto.collider || !EsSuelo(contacto.collider.name) ||
            Vector3.Angle(contacto.normal, Vector3.up) > Mathf.Min(controlador.slopeLimit, 40f))
            return false;

        Bounds cuerpo = controlador.bounds;
        float radio = Mathf.Max(cuerpo.extents.x, cuerpo.extents.z);
        Vector3 suelo = contacto.point;
        if (estanque)
        {
            Bounds agua = estanque.bounds;
            if (suelo.x >= agua.min.x - radio && suelo.x <= agua.max.x + radio &&
                suelo.z >= agua.min.z - radio && suelo.z <= agua.max.z + radio)
                return false;
        }

        Vector3 pies = new Vector3(cuerpo.center.x, cuerpo.min.y, cuerpo.center.z);
        desplazamiento = suelo + Vector3.up * AlturaSobreSuelo - pies;
        Vector3 centroInferior = suelo + Vector3.up * (AlturaSobreSuelo + radio);
        Vector3 centroSuperior = centroInferior + Vector3.up * Mathf.Max(0, cuerpo.size.y - 2 * radio);
        // El visor puede quedar desplazado respecto a la cápsula al inclinarse físicamente.
        return Libre(centroInferior, centroSuperior, radio)
            && Libre(centroSuperior, vista.position + desplazamiento, .15f);
    }

    bool Libre(Vector3 inicio, Vector3 fin, float radio)
    {
        int cantidad = Physics.OverlapCapsuleNonAlloc(inicio, fin, radio, obstaculos, mascara,
            QueryTriggerInteraction.Ignore);
        if (cantidad == obstaculos.Length) return false;
        for (int i = 0; i < cantidad; i++)
            if (obstaculos[i] != controlador) return false;
        return true;
    }

    static bool EsSuelo(string nombre) =>
        nombre == "Superficie continua de los paseos" || nombre == "Terreno_Cesped_Unificado"
        || nombre == "Acera hasta los edificios" || nombre.StartsWith("Acera_Parque", StringComparison.Ordinal)
        || nombre.StartsWith("Acera_Manzana", StringComparison.Ordinal);

    void Dibujar(int cantidad, bool valido, RaycastHit contacto)
    {
        if (!arco)
        {
            material = new Material(Shader.Find("Unlit/Color"));
            arco = CrearLinea("Arco de teletransporte", .022f);
            arco.numCapVertices = 4;
            anillo = CrearLinea("Destino de teletransporte", .038f);
            anillo.loop = true;
            anillo.positionCount = SegmentosAnillo;
        }

        material.color = valido ? Valido : Bloqueado;
        arco.enabled = true;
        arco.positionCount = cantidad;
        for (int i = 0; i < cantidad; i++) arco.SetPosition(i, puntos[i]);
        anillo.enabled = valido;
        if (!valido) return;

        Vector3 centro = contacto.point + contacto.normal * .024f;
        Quaternion plano = Quaternion.FromToRotation(Vector3.up, contacto.normal);
        for (int i = 0; i < SegmentosAnillo; i++)
        {
            float angulo = i * (2f * Mathf.PI / SegmentosAnillo);
            anillo.SetPosition(i, centro + plano * new Vector3(Mathf.Cos(angulo), 0, Mathf.Sin(angulo)) * .31f);
        }
    }

    LineRenderer CrearLinea(string nombre, float ancho)
    {
        var objeto = new GameObject(nombre);
        objeto.layer = capa;
        objeto.transform.SetParent(controlador.transform, false);
        var linea = objeto.AddComponent<LineRenderer>();
        linea.sharedMaterial = material;
        linea.widthMultiplier = ancho;
        linea.shadowCastingMode = ShadowCastingMode.Off;
        linea.receiveShadows = false;
        return linea;
    }

    public void Cancelar()
    {
        if (!apuntando) return;
        apuntando = false;
        if (arco) arco.enabled = false;
        if (anillo) anillo.enabled = false;
    }

    public void Destruir()
    {
        if (material) UnityEngine.Object.Destroy(material);
    }
}
