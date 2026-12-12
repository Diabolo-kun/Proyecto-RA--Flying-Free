using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal enum AcabadoCalle
{
    Asfalto, Acera, Freno, Blanca, Bordillo, Junta, Ladrillo, Terracota, Estuco, Piedra, Carbon,
    Vidrio, CristalClaro, Luz, AceroVerde, AceroClaro, Amarillo, Rojo, Crema, Azul, ToldoAzul,
    ToldoVerde, Madera, SueloInterior, Hoja, Tierra, Ruta,
    Agua, Espuma, LadrilloMuelle, VerdeTaller, Oxido, AceroTren, HojaClara, FlorMalva, VidrioJardin, Pavimento
}

internal sealed class GeometriaCalle
{
    const int LadosCaja = 6;
    static readonly Vector3[] Ejes = {Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back};
    readonly List<Vector3> vertices = new List<Vector3>();
    readonly List<Vector3> normales = new List<Vector3>();
    readonly List<Vector2> uv = new List<Vector2>();
    readonly List<int>[] caras;
    internal Transform Raiz { get; }
    internal LuzDeCalle Luces { get; }
    readonly List<Matrix4x4> hacesDeVentana=new();

    internal GeometriaCalle(Transform raiz, int materiales,LuzDeCalle luces=null)
    {
        Raiz = raiz;
        Luces=luces;
        caras = new List<int>[materiales];
        for (int i = 0; i < caras.Length; i++) caras[i] = new List<int>();
    }

    internal void VentanaIluminada(Vector3 punto, Vector3 fuera,float ancho,float alto)
    {
        if(Luces==null) return;
        hacesDeVentana.Add(Matrix4x4.TRS(punto+fuera*.004f,Quaternion.LookRotation(fuera,Vector3.up),
            new Vector3(ancho,alto,Mathf.Min(4.2f,alto*2.25f))));
    }

    internal void Caja(AcabadoCalle color,float x,float y,float z,float w,float h,float d,bool solida = false) =>
        Volumen(color,new Vector3(x,y,z),new Vector3(w,h,d),Quaternion.identity,solida);

    void Volumen(AcabadoCalle color, Vector3 c,Vector3 s,Quaternion giro,bool solida)
    {
        for (int i = 0; i < LadosCaja; i++)
        {
            Vector3 n = Ejes[i];
            Vector3 lateral = i == 2 || i == 3 ? Vector3.right : Vector3.Cross(Vector3.up,n);
            Vector3 alto = Vector3.Cross(n,lateral);
            Vector3 p = c + giro * (Vector3.Scale(n,s) * .5f);
            Vector3 a = giro * (Vector3.Scale(lateral,s) * .5f);
            Vector3 b = giro * (Vector3.Scale(alto,s) * .5f);
            Cuadrado(color,p-a-b,p+a-b,p+a+b,p-a+b,giro*n,giro*lateral,giro*alto);
        }
        if (!solida) return;
        if(giro==Quaternion.identity) Colision(c,s);
        else
        {
            var soporte=ArteDelVuelo.Nodo(Raiz,"Superficie inclinada",c);
            soporte.localRotation=giro;
            soporte.gameObject.AddComponent<BoxCollider>().size=s;
        }
    }

    internal void Colision(Vector3 centro,Vector3 tamano)
    {
        var colision = Raiz.gameObject.AddComponent<BoxCollider>();
        colision.center = centro;
        colision.size = tamano;
    }

    internal void Barra(AcabadoCalle color, Vector3 desde,Vector3 hasta,float w,float h,bool solida=false)
    {
        Vector3 tramo = hasta - desde;
        Vector3 arriba = Mathf.Abs(tramo.normalized.y) > .975f ? Vector3.forward : Vector3.up;
        Volumen(color,(desde+hasta)*.5f,new Vector3(w,h,tramo.magnitude),Quaternion.LookRotation(tramo,arriba),solida);
    }

    internal void Prisma(AcabadoCalle color,Vector3 centro,float radio,float altura,int lados = 8,
        float radioSuperior = -1,Quaternion giro = default)
    {
        if (giro == default) giro = Quaternion.identity;
        if (radioSuperior < 0) radioSuperior = radio;
        Vector3 tapa = centro + giro * new Vector3(0,altura*.5f,0), baseP = centro - giro * new Vector3(0,altura*.5f,0);
        Vector3 arriba = giro*Vector3.up;
        for (int i = 0; i < lados; i++)
        {
            float a = i * (2f*Mathf.PI/lados), b = (i+1) * (2f*Mathf.PI/lados);
            Vector3 u = giro * new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            Vector3 v = giro * new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            Vector3 p = baseP + u*radio, q = baseP + v*radio, r = tapa + v*radioSuperior, s = tapa + u*radioSuperior;
            Vector3 n = Vector3.Cross(p-q,r-q).normalized;
            Cuadrado(color,q,p,s,r,n,(p-q).normalized,arriba);
            Triangulo(color,tapa,r,s,arriba,false);
            Triangulo(color,baseP,p,q,-arriba,false);
        }
    }

    internal void TrianguloHorizontal(AcabadoCalle color,Vector3 a,Vector3 b,Vector3 c) =>
        Triangulo(color,a,b,c,Vector3.up,Vector3.Cross(b-a,c-a).y<0);

    internal void Superficie(AcabadoCalle color,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
    {
        Vector3 u=(b-a).normalized;
        Vector3 n=Vector3.Cross(b-a,c-a).normalized;
        Cuadrado(color,a,b,c,d,n,u,Vector3.Cross(n,u));
    }

    internal void Faceta(AcabadoCalle color,Vector3 a,Vector3 b,Vector3 c) =>
        Triangulo(color,a,b,c,Vector3.Cross(b-a,c-a).normalized,false);
    void Cuadrado(AcabadoCalle color,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n,Vector3 horizontal,Vector3 vertical)
    {
        int indice = vertices.Count;
        Punto(a); Punto(b); Punto(c); Punto(d);
        List<int> t = caras[(int)color];
        t.Add(indice); t.Add(indice+1); t.Add(indice+2);
        t.Add(indice); t.Add(indice+2); t.Add(indice+3);
        void Punto(Vector3 p)
        {
            vertices.Add(p);
            normales.Add(n);
            uv.Add(new Vector2(Vector3.Dot(p,horizontal)/1.44f,Vector3.Dot(p,vertical)/.96f));
        }
    }

    void Triangulo(AcabadoCalle color,Vector3 a,Vector3 b,Vector3 c,Vector3 n,bool invertir)
    {
        int i = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c);
        normales.Add(n); normales.Add(n); normales.Add(n);
        uv.Add(new Vector2(a.x,a.z)); uv.Add(new Vector2(b.x,b.z)); uv.Add(new Vector2(c.x,c.z));
        var t = caras[(int)color];
        t.Add(i); t.Add(i+(invertir?2:1)); t.Add(i+(invertir?1:2));
    }

    internal Mesh MallaConColor(Color[] paleta,Vector3 luz)
    {
        var colores = new Color32[vertices.Count];
        var indices = new List<int>();
        for (int i=0;i<caras.Length;i++)
        {
            Color baseColor = paleta[i];
            foreach(int indice in caras[i])
            {
                float sombra=.82f+Mathf.Max(0,Vector3.Dot(normales[indice],luz))*.20f;
                colores[indice]=(Color32)(baseColor*sombra);
            }
            indices.AddRange(caras[i]);
        }

        var malla=new Mesh {name=Raiz.name,indexFormat=vertices.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
        malla.SetVertices(vertices);
        malla.SetColors(colores);
        malla.SetTriangles(indices,0,true);
        malla.UploadMeshData(true);
        return malla;
    }
    internal Mesh Terminar(Material[] acabados)
    {
        var mesh = new Mesh {name = Raiz.name,indexFormat = vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16};
        mesh.SetVertices(vertices);
        mesh.SetNormals(normales);
        mesh.SetUVs(0,uv);
        var usados = new List<Material>();
        for (int i = 0; i < caras.Length; i++)
        {
            if (caras[i].Count == 0) continue;
            mesh.subMeshCount = usados.Count + 1;
            mesh.SetTriangles(caras[i],usados.Count,false);
            usados.Add(acabados[i]);
        }
        mesh.RecalculateBounds();
        Raiz.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        Raiz.gameObject.AddComponent<MeshRenderer>().sharedMaterials = usados.ToArray();
        if(hacesDeVentana.Count>0) Luces.AgruparVentanas(Raiz,hacesDeVentana);
        return mesh;
    }
}
