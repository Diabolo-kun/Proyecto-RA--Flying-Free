using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class AvionPilotable
{
    internal static readonly string[] Nombres = {"Cuaderno","Rayo","Brisa"};
    static readonly Vector3[] Rendimiento =
    {
        new Vector3(1f,1f,1f),
        new Vector3(1.17f,.91f,1.04f),
        new Vector3(.86f,1.24f,.94f)
    };
    static readonly Vector3 Maximos = MaximosDelSelector();

    internal readonly Transform Modelo;
    internal readonly PerfilDeColision Papel;
    readonly Vector3 rendimiento;
    internal float Velocidad => rendimiento.x;
    internal float Giro => rendimiento.y;
    internal float Vertical => rendimiento.z;
    internal Vector2 Estadisticas => new Vector2(Velocidad/Maximos.x,Giro/Maximos.y);

    static Vector3 MaximosDelSelector()
    {
        Vector3 maximos=Vector3.zero;
        foreach(Vector3 modelo in Rendimiento) maximos=Vector3.Max(maximos,modelo);
        return maximos;
    }

    internal AvionPilotable(Transform modelo,int indice)
    {
        Modelo=modelo;
        rendimiento=Rendimiento[indice];
        Papel=new PerfilDeColision(modelo);
    }

    internal static Transform Montar(GameObject prefab,Material material,Transform padre,AvionPilotable referencia)
    {
        Transform modelo=Object.Instantiate(prefab,padre,false).transform;
        modelo.localRotation=Quaternion.identity;
        foreach(var renderer in modelo.GetComponentsInChildren<Renderer>())
        {
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            if(material) renderer.sharedMaterial=material;
        }

        var perfil=new PerfilDeColision(modelo);
        float proporcion=referencia.Papel.Largo/perfil.Largo;
        modelo.localScale*=proporcion;
        perfil=new PerfilDeColision(modelo);
        modelo.localPosition+=referencia.Papel.Nariz-perfil.Nariz;
        return modelo;
    }
}

internal sealed class PerfilDeColision
{
    internal readonly Vector3 Nariz,Izquierda,Derecha,Talon,Pliegue;
    internal readonly float Largo;
    readonly Vector3[] puntosDeChoque;
    internal readonly Vector3[] Empunaduras;
    internal readonly Quaternion[] OrientacionesDeAgarre;
    static readonly (int a,int b)[] Bordes={(0,1),(0,2),(1,3),(2,3),(0,4),(3,4)};

    internal PerfilDeColision(Transform modelo)
    {
        List<Vector3> vertices=new List<Vector3>();
        List<int> triangulos=new List<int>();
        Transform padre=modelo.parent;
        foreach(var filtro in modelo.GetComponentsInChildren<MeshFilter>(true))
        {
            Mesh mesh=filtro.sharedMesh;
            if(!mesh || !mesh.isReadable) continue;
            Matrix4x4 matriz=padre.worldToLocalMatrix*filtro.transform.localToWorldMatrix;
            int inicio=vertices.Count;
            foreach (int i in mesh.triangles) triangulos.Add(inicio+i);
            foreach(Vector3 vertice in mesh.vertices) vertices.Add(matriz.MultiplyPoint3x4(vertice));
        }

        if(vertices.Count==0)
            vertices.AddRange(new[] {new Vector3(0,.026f,.73f),new Vector3(-.44f,0,-.52f),
                new Vector3(.44f,0,-.52f),new Vector3(0,-.089f,-.51f),new Vector3(0,-.078f,-.26f)});

        Nariz=Extremo(Vector3.forward);
        Izquierda=Extremo(Vector3.left);
        Derecha=Extremo(Vector3.right);
        Pliegue=Extremo(Vector3.down);
        float zTrasero=Extremo(Vector3.back).z;
        Largo=Mathf.Max(.08f,Nariz.z-zTrasero);
        Talon=new Vector3((Izquierda.x+Derecha.x)*.5f,(Izquierda.y+Derecha.y)*.5f,zTrasero);
        Vector3 alasIzq=Vector3.Lerp(Talon,Izquierda,.60f);
        Vector3 alasDer=Vector3.Lerp(Talon,Derecha,.60f);
        Vector3 quilla=Vector3.Lerp((Nariz+Talon)*.5f,Pliegue,.72f);
        puntosDeChoque=new[] {Nariz,alasIzq,alasDer,Talon,quilla,(alasIzq+Nariz)*.5f,(alasDer+Nariz)*.5f,
            (alasIzq+Talon)*.5f,(alasDer+Talon)*.5f,(Nariz+Talon)*.5f};
        float zAgarre=Nariz.z-Largo*.415f;
        Empunaduras=new Vector3[2];
        OrientacionesDeAgarre=new Quaternion[2];
        for (int i=0;i<2;i++)
        {
            int lado=i==0?-1:1;
            Vector3 ala=i==0?Izquierda:Derecha;
            Vector3 atras=BordeDelPapel(zAgarre-.04f,lado,ala);
            Vector3 delante=BordeDelPapel(zAgarre+.04f,lado,ala);
            Vector3 borde=BordeDelPapel(zAgarre,lado,ala);
            Vector3 tangente=(delante-atras).normalized;
            Vector3 dentro=Vector3.Cross(tangente,Vector3.up).normalized*lado;
            Vector3 interior=borde+dentro*.053f;
            float altura=AlturaDelAla(interior,borde.y);
            Vector3 arriba=Vector3.Cross(tangente,dentro+Vector3.up*((altura-borde.y)/.053f))*(-lado);
            Empunaduras[i]=borde;
            OrientacionesDeAgarre[i]=Quaternion.LookRotation(tangente,arriba);
        }

        float AlturaDelAla(Vector3 muestra,float referencia)
        {
            float altura=float.NegativeInfinity;
            for(int i=0;i<triangulos.Count;i+=3)
            {
                Vector3 a=vertices[triangulos[i]],b=vertices[triangulos[i+1]],c=vertices[triangulos[i+2]];
                Vector3 ab=b-a,ac=c-a;
                float det=ab.x*ac.z-ab.z*ac.x;
                if(Mathf.Abs(det)<.000001f) continue;
                float u=((muestra.x-a.x)*ac.z-(muestra.z-a.z)*ac.x)/det;
                float v=(ab.x*(muestra.z-a.z)-ab.z*(muestra.x-a.x))/det;
                if(u<0 || v<0 || u+v>1) continue;
                float candidato=a.y+u*ab.y+v*ac.y;
                if(Mathf.Abs(candidato-referencia)<.037f) altura=Mathf.Max(altura,candidato);
            }
            return float.IsNegativeInfinity(altura)?referencia:altura;
        }

        Vector3 BordeDelPapel(float z,int lado,Vector3 ala)
        {
            Vector3 borde=Vector3.Lerp(Nariz,ala,Mathf.InverseLerp(Nariz.z,ala.z,z));
            float limite=float.NegativeInfinity;
            for (int i=0;i<triangulos.Count;i+=3)
            {
                Cruzar(vertices[triangulos[i]],vertices[triangulos[i+1]]);
                Cruzar(vertices[triangulos[i+1]],vertices[triangulos[i+2]]);
                Cruzar(vertices[triangulos[i+2]],vertices[triangulos[i]]);
            }
            return borde;

            void Cruzar(Vector3 a,Vector3 b)
            {
                if ((a.z-z)*(b.z-z)>0 || Mathf.Abs(b.z-a.z)<.00001f) return;
                Vector3 p=Vector3.LerpUnclamped(a,b,(z-a.z)/(b.z-a.z));
                if (p.x*lado<limite-.001f || (p.x*lado<limite && p.y<borde.y)) return;
                limite=Mathf.Max(limite,p.x*lado);
                borde=p;
            }
        }

        Vector3 Extremo(Vector3 eje)
        {
            Vector3 elegido=vertices[0];
            float limite=Vector3.Dot(elegido,eje);
            foreach(Vector3 v in vertices)
            {
                float punto=Vector3.Dot(v,eje);
                if(punto<=limite) continue;
                limite=punto;
                elegido=v;
            }
            return elegido;
        }
    }

    internal bool Barrer(Vector3 inicio,Vector3 avance,Quaternion orientacion,Quaternion siguiente,
        CiudadSinFin ciudad,out float distancia)
    {
        const float espesor=.012f;
        float recorrido=avance.magnitude;
        float primero=float.PositiveInfinity;

        if(recorrido>.00001f)
        {
            Quaternion centro=Quaternion.Slerp(orientacion,siguiente,.5f);
            Vector3 hacia=avance/recorrido;
            foreach(var (a,b) in Bordes)
            {
                Vector3 p=inicio+centro*puntosDeChoque[a], q=inicio+centro*puntosDeChoque[b];
                if(Physics.CapsuleCast(p,q,espesor,hacia,out RaycastHit golpe,recorrido,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                    primero=Mathf.Min(primero,golpe.distance);
            }
        }

        foreach(Vector3 punto in puntosDeChoque)
        {
            Vector3 previo=inicio+orientacion*punto;
            Vector3 delta=avance+siguiente*punto-orientacion*punto;
            float longitud=delta.magnitude;
            if(longitud<=.00001f) continue;
            if(Physics.SphereCast(previo,espesor,delta/longitud,out RaycastHit golpe,longitud,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                primero=Mathf.Min(primero,golpe.distance/longitud*recorrido);
            if(ciudad.ImpactoTren(previo,delta,espesor,out float tren))
                primero=Mathf.Min(primero,tren/longitud*recorrido);
            float trafico=ciudad.ImpactoTrafico(previo,delta,espesor);
            if(trafico<float.PositiveInfinity)
                primero=Mathf.Min(primero,trafico/longitud*recorrido);
            float movil=ciudad.ImpactoExpansion(previo,delta,espesor);
            if(movil<float.PositiveInfinity)
                primero=Mathf.Min(primero,movil/longitud*recorrido);
        }

        distancia=primero;
        return distancia<float.PositiveInfinity;
    }
}
