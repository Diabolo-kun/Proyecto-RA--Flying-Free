using UnityEngine;
using UnityEngine.Rendering;

internal sealed class ArteDelVuelo
{
    readonly Shader interfaz;
    readonly Mesh facetado;

    internal ArteDelVuelo(Shader interfaz)
    {
        this.interfaz = interfaz;
        facetado = Elipsoide();
    }

    internal Material Plano(Color color, Texture textura = null)
    {
        var material = new Material(interfaz) { color = color };
        if (textura) material.mainTexture = textura;
        return material;
    }

    internal static Material Mate(Color color, Material baseLit)
    {
        var material = new Material(baseLit) { color = color };
        material.mainTexture = null;
        material.SetFloat("_Glossiness", .24f);
        return material;
    }

    internal static Transform Nodo(Transform padre, string nombre, Vector3 posicion)
    {
        var nodo = new GameObject(nombre).transform;
        nodo.SetParent(padre, false);
        nodo.localPosition = posicion;
        return nodo;
    }

    internal Transform Forma(Transform padre, string nombre, Vector3 posicion, Vector3 escala, Material material)
    {
        var objeto = Nodo(padre, nombre, posicion);
        objeto.localScale = escala;
        objeto.gameObject.AddComponent<MeshFilter>().sharedMesh = facetado;
        var renderer = objeto.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        return objeto;
    }

    internal static MeshRenderer Cartela(Transform padre, string nombre, Vector3 posicion, Vector2 escala, Material material)
    {
        var objeto = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.Destroy(objeto.GetComponent<Collider>());
        objeto.name = nombre;
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = new Vector3(escala.x, escala.y, 1);
        var renderer = objeto.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        return renderer;
    }

    internal LineRenderer Linea(Transform padre, string nombre, Material material, float ancho, bool global)
    {
        var linea = Nodo(padre, nombre, Vector3.zero).gameObject.AddComponent<LineRenderer>();
        linea.sharedMaterial = material;
        linea.useWorldSpace = global;
        linea.startWidth = linea.endWidth = ancho;
        linea.shadowCastingMode = ShadowCastingMode.Off;
        linea.receiveShadows = false;
        linea.numCornerVertices = 2;
        return linea;
    }

    internal LineRenderer Marca(Transform padre, Material material, float ancho)
    {
        const float radio = .037f;
        var aro = Linea(padre, "Marca de agarre", material, ancho, false);
        aro.widthCurve = AnimationCurve.Constant(0, 1, 1);
        aro.widthMultiplier = ancho;
        aro.loop = true;
        aro.positionCount = 32;
        for (int i = 0; i < aro.positionCount; i++)
        {
            float a = 2 * Mathf.PI * i / aro.positionCount;
            aro.SetPosition(i, new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0) * radio);
        }
        return aro;
    }

    static Mesh Elipsoide()
    {
        const int segmentos = 12, anillos = 7;
        var vertices = new System.Collections.Generic.List<Vector3>();
        var indices = new System.Collections.Generic.List<int>();
        for (int h = 0; h < anillos; h++)
        for (int j = 0; j < segmentos; j++)
        {
            Vector3 a = Punto(h, j), b = Punto(h, j + 1);
            Vector3 c = Punto(h + 1, j + 1), d = Punto(h + 1, j);
            if (h > 0) Triangulo(a, b, d);
            if (h < anillos - 1) Triangulo(b, c, d);
        }

        Vector3 Punto(int h, int j)
        {
            float lat = -Mathf.PI / 2f + h * Mathf.PI / anillos;
            float lon = (j + (h % 2) * .35f) * (2f * Mathf.PI / segmentos);
            return .5f * new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
        }

        void Triangulo(Vector3 a, Vector3 b, Vector3 c)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), a + b + c) < 0) (b, c) = (c, b);
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
        }

        var mesh = new Mesh { name = "Elipsoide facetado" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(indices, 0);
        mesh.RecalculateNormals();
        return mesh;
    }
}
