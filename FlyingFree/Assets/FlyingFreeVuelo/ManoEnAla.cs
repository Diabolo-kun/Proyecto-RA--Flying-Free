using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class ManoEnAla
{
    readonly struct Seccion
    {
        internal readonly Vector3 Centro;
        internal readonly Vector2 Radio;

        internal Seccion(float x,float y,float z,float ancho,float alto)
        {
            Centro=new Vector3(x,y,z);
            Radio=new Vector2(ancho,alto);
        }
    }

    readonly Mesh malla;
    readonly Transform[] huesos;
    readonly int lado;
    float ultimaPresion=-1f;

    internal ManoEnAla(Transform padre,Material[] materiales,int lado)
    {
        var nodo=ArteDelVuelo.Nodo(padre,"Mano sujetando el papel",Vector3.zero);
        this.lado=lado;
        malla=Modelar(nodo,lado,out huesos);
        var renderer=nodo.gameObject.AddComponent<SkinnedMeshRenderer>();
        renderer.sharedMesh=malla;
        renderer.rootBone=nodo;
        renderer.bones=huesos;
        renderer.quality=SkinQuality.Bone2;
        renderer.localBounds=new Bounds(malla.bounds.center,malla.bounds.size+Vector3.one*.026f);
        renderer.sharedMaterials=new[] {materiales[0],materiales[1],materiales[3]};
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        Renderer=renderer;
    }

    internal SkinnedMeshRenderer Renderer { get; }

    internal void AjustarPresion(float presion)
    {
        if(Mathf.Abs(ultimaPresion-presion)<.025f) return;
        ultimaPresion=presion;
        // Sólo aprietan las yemas bajo el ala. La comisura y el pulgar mantienen el contacto.
        for(int dedo=1;dedo<5;dedo++)
            huesos[2+dedo*3+2].localRotation=Quaternion.AngleAxis(-lado*(2.5f+dedo*.45f)*presion,Vector3.forward);
    }

    internal void Destruir() => Object.Destroy(malla);

    internal static Material[] Materiales(Material basePiel)
    {
        return new[]
        {
            Acabar("Algodón blanco mate",new Color(.86f,.89f,.93f),.13f),
            Acabar("Puño blanco ribeteado",new Color(.77f,.81f,.86f),.13f),
            Acabar("Dedos blancos",new Color(.86f,.89f,.93f),.13f),
            Acabar("Costura gris perla",new Color(.70f,.75f,.82f),.10f),
        };

        Material Acabar(string nombre,Color color,float brillo)
        {
            var material=new Material(basePiel){name=nombre,color=color};
            material.SetFloat("_Glossiness",brillo);
            return material;
        }
    }

    static Mesh Modelar(Transform raiz,int lado,out Transform[] esqueleto)
    {
        const int caras=18;
        var vertices=new List<Vector3>(2000);
        var indices=new List<int>[] {new(),new(),new()};
        var pesos=new List<BoneWeight>(2000);
        var huesos=new List<Transform>(17);
        var muñeca=new Vector3(.075f,-.027f,-.115f);
        var palma=new Vector3(.047f,-.016f,-.030f);
        Hueso("Muñeca",raiz,muñeca);
        Hueso("Palma",huesos[0],palma);

        // La mano se ofrece con la palma hacia el cielo, como al sostener una bandeja.
        // La base del índice queda debajo del canto; el pulgar se abate desde el lado de la muñeca.
        Barrido(0,-1,new(.075f,-.027f,-.115f,.020f,.012f),new(.073f,-.022f,-.096f,.027f,.015f),
            new(.066f,-.016f,-.061f,.035f,.017f),new(.047f,-.015f,-.029f,.039f,.016f),
            new(.019f,-.018f,-.002f,.042f,.014f),new(-.006f,-.024f,.008f,.034f,.0095f),
            new(-.027f,-.025f,.016f,.020f,.005f));
        Barrido(1,-2,new(.075f,-.027f,-.117f,.0205f,.0125f),new(.075f,-.026f,-.113f,.0235f,.0141f),
            new(.074f,-.023f,-.104f,.0275f,.0155f),new(.073f,-.022f,-.097f,.0280f,.0154f));

        Barrido(0,0,new(.072f,-.016f,-.044f,.008f,.008f),
            new(.051f,-.007f,-.042f,.0176f,.0167f),new(.027f,.005f,-.047f,.0167f,.0131f),
            new(.008f,.0123f,-.050f,.014f,.0116f),new(-.011f,.0107f,-.054f,.0132f,.0105f),
            new(-.032f,.0090f,-.058f,.0116f,.0091f),new(-.045f,.0082f,-.057f,.0086f,.0081f),
            new(-.052f,.0086f,-.055f,.0041f,.0052f),new(-.0545f,.0088f,-.054f,.0010f,.0015f));

        float[] anchos={.0099f,.0107f,.0099f,.0083f};
        float[] alcances={.055f,.065f,.057f,.042f};
        for(int dedo=0;dedo<4;dedo++)
        {
            float z=-.031f+dedo*.0205f;
            float ancho=anchos[dedo], alcance=alcances[dedo];
            Barrido(0,dedo+1,new(.022f,-.018f,z-.013f,ancho*.73f,ancho*.76f),
                new(.007f,-.019f,z-.005f,ancho,ancho*.84f),
                new(-.012f,-.020f,z+.003f,ancho*.97f,ancho*.84f),
                new(-alcance*.61f,-.015f,z+.008f,ancho*.85f,ancho*.78f),
                new(-alcance*.84f,-.009f,z+.011f,ancho*.77f,ancho*.76f),
                new(-alcance,-.0074f,z+.013f,ancho*.43f,ancho*.50f),
                new(-alcance-.002f,-.008f,z+.0135f,.0012f,.0013f));
        }

        // Dos pespuntes curvos junto al puño, visibles cuando se mira la mano de cerca.
        for(int i=0;i<2;i++)
        {
            float z=-.099f+i*.005f;
            Barrido(3,-2,new(.092f,-.011f,z,.00029f,.00021f),
                new(.072f,-.0055f,z+.001f,.00061f,.00035f),
                new(.052f,-.012f,z+.002f,.00033f,.00023f));
        }

        Barrido(3,-3,new(.061f,-.0033f,-.062f,.00032f,.00028f),
            new(.055f,.0016f,-.053f,.00054f,.00034f),new(.052f,.004f,-.044f,.00052f,.00029f),
            new(.048f,.0064f,-.036f,.00037f,.00026f),new(.045f,.0041f,-.030f,.00027f,.00019f));

        var mesh=new Mesh{name=lado<0?"Agarre anatómico izquierdo":"Agarre anatómico derecho"};
        mesh.SetVertices(vertices);
        mesh.subMeshCount=indices.Length;
        for(int i=0;i<indices.Length;i++) mesh.SetTriangles(indices[i],i);
        mesh.boneWeights=pesos.ToArray();
        esqueleto=huesos.ToArray();
        var poses=new Matrix4x4[huesos.Count];
        for(int i=0;i<poses.Length;i++) poses[i]=huesos[i].worldToLocalMatrix*raiz.localToWorldMatrix;
        mesh.bindposes=poses;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;

        void Hueso(string nombre,Transform padre,Vector3 punto)
        {
            punto.x*=lado;
            Transform hueso=ArteDelVuelo.Nodo(padre,nombre,Vector3.zero);
            hueso.SetPositionAndRotation(raiz.TransformPoint(punto),raiz.rotation);
            huesos.Add(hueso);
        }

        void Barrido(int material,int dedo,params Seccion[] secciones)
        {
            int primerHueso=huesos.Count;
            if(dedo>=0)
            {
                string nombre=dedo switch {0=>"Pulgar",1=>"Índice",2=>"Medio",3=>"Anular",_=>"Meñique"};
                Hueso(nombre+" · base",huesos[1],secciones[1].Centro);
                Hueso(nombre+" · articulación",huesos[primerHueso],secciones[secciones.Length/2].Centro);
                Hueso(nombre+" · yema",huesos[primerHueso+1],secciones[secciones.Length-3].Centro);
            }
            const int pasos=3;
            int primero=vertices.Count;
            int anillos=(secciones.Length-1)*pasos+1;
            for(int i=0;i<anillos;i++)
            {
                int tramo=Mathf.Min(i/pasos,secciones.Length-2);
                float t=(float)(i-tramo*pasos)/pasos;
                Seccion a=secciones[Mathf.Max(0,tramo-1)], b=secciones[tramo], c=secciones[tramo+1],
                    d=secciones[Mathf.Min(tramo+2,secciones.Length-1)];
                Vector3 origen=Curva(a.Centro,b.Centro,c.Centro,d.Centro,t);
                Vector3 eje=(Curva(a.Centro,b.Centro,c.Centro,d.Centro,t+.009f)-
                    Curva(a.Centro,b.Centro,c.Centro,d.Centro,t-.009f)).normalized;
                Vector3 horizontal=Vector3.Cross(Vector3.up,eje).normalized;
                Vector3 vertical=Vector3.Cross(eje,horizontal);
                Vector2 radio=Vector2.Lerp(b.Radio,c.Radio,Mathf.SmoothStep(0f,1f,t));
                for(int j=0;j<caras;j++)
                {
                    float angulo=j*(2*Mathf.PI/caras);
                    Vector3 p=origen+horizontal*(Mathf.Cos(angulo)*radio.x)+vertical*(Mathf.Sin(angulo)*radio.y);
                    p.x*=lado;
                    vertices.Add(p);
                    float avance=(float)i/(anillos-1);
                    pesos.Add(dedo switch
                    {
                        -3=>Peso(1,1,1),
                        -2=>Peso(0,0,1),
                        -1=>Peso(0,1,Mathf.SmoothStep(0,1,avance*2)),
                        _ when avance<.29f=>Peso(1,primerHueso,Mathf.SmoothStep(0,1,avance/.29f)),
                        _ when avance<.67f=>Peso(primerHueso,primerHueso+1,Mathf.SmoothStep(0,1,(avance-.29f)/.38f)),
                        _=>Peso(primerHueso+1,primerHueso+2,Mathf.SmoothStep(0,1,(avance-.67f)/.33f))
                    });
                }
            }

            List<int> destino=indices[material==3?2:material];
            for(int i=0;i<anillos-1;i++)
            for(int j=0;j<caras;j++)
            {
                int a=primero+i*caras+j, b=primero+i*caras+(j+1)%caras;
                Cara(a,b,a+caras);
                Cara(b,b+caras,a+caras);
            }
            int ultimo=primero+(anillos-1)*caras;
            for(int j=1;j<caras-1;j++)
            {
                Cara(primero,primero+j+1,primero+j);
                Cara(ultimo,ultimo+j,ultimo+j+1);
            }

            void Cara(int a,int b,int c)
            {
                destino.Add(a);
                destino.Add(lado>0?b:c);
                destino.Add(lado>0?c:b);
            }
        }

        static BoneWeight Peso(int a,int b,float mezcla) => mezcla<.5f
            ? new BoneWeight {boneIndex0=a,weight0=1-mezcla,boneIndex1=b,weight1=mezcla}
            : new BoneWeight {boneIndex0=b,weight0=mezcla,boneIndex1=a,weight1=1-mezcla};

        static Vector3 Curva(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t) =>
            b+.5f*t*((c-a)+t*((2*a-5*b+4*c-d)+t*(3*b-a-3*c+d)));
    }
}
