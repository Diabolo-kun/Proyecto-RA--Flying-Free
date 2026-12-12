using UnityEngine;
using UnityEngine.Rendering;
using C = AcabadoCalle;

internal sealed class FondoNY
{
    const int Plantillas=4, Radio=6;
    const float Paso=CiudadSinFin.Longitud;
    readonly Transform raiz;
    readonly Material material;
    readonly Mesh[] modelos=new Mesh[Plantillas*2];
    readonly Transform[] agua=new Transform[3];
    readonly Mesh superficieDelRio;
    readonly Transform[] mosaico=new Transform[Radio*2+1];
    readonly MeshFilter[] filtros=new MeshFilter[Radio*2+1];
    long centro=long.MinValue;
    double origenAnterior=double.NaN;

    internal FondoNY(Transform padre, Shader shader, Camera camara, Material[] ciudad)
    {
        raiz=ArteDelVuelo.Nodo(padre,"Horizonte urbano decorativo",Vector3.zero);
        material=new Material(shader) {name="Bruma del horizonte"};
        material.SetColor("_Horizonte",camara.backgroundColor);
        var colores=new Color[ciudad.Length];
        for(int i=0;i<colores.Length;i++) colores[i]=ciudad[i].color;
        colores[(int)C.Asfalto]=new Color(.43f,.51f,.54f);
        colores[(int)C.Acera]=new Color(.62f,.66f,.65f);
        colores[(int)C.Azul]=new Color(.295f,.565f,.642f);
        colores[(int)C.CristalClaro]=new Color(.44f,.67f,.715f);
        colores[(int)C.Carbon]=new Color(.315f,.406f,.426f);
        colores[(int)C.Bordillo]=new Color(.58f,.64f,.60f);
        colores[(int)C.Hoja]=new Color(.385f,.57f,.44f);
        colores[(int)C.Estuco]=new Color(.71f,.65f,.53f);
        colores[(int)C.Ladrillo]=new Color(.65f,.44f,.38f);
        colores[(int)C.Terracota]=new Color(.72f,.55f,.46f);

        Vector3 luz=new Vector3(-.25f,.76f,-.58f).normalized;
        for(int i=0;i<modelos.Length;i++)
        {
            var geo=new GeometriaCalle(raiz,colores.Length);
            DibujarOrillas(geo,i%Plantillas,i<Plantillas);
            modelos[i]=geo.MallaConColor(colores,luz);
        }

        var rio=new GeometriaCalle(ArteDelVuelo.Nodo(raiz,"East River · agua continua",Vector3.zero),ciudad.Length);
        rio.Caja(C.Agua,308.1f,-.354f,0f,599.4f,.235f,654f);
        superficieDelRio=rio.Terminar(ciudad);
        agua[0]=rio.Raiz;
        var acabadoDeAgua=new[] {ciudad[(int)C.Agua]};
        for(int i=1;i<agua.Length;i++)
        {
            agua[i]=ArteDelVuelo.Nodo(raiz,"East River · agua continua",Vector3.zero);
            agua[i].gameObject.AddComponent<MeshFilter>().sharedMesh=superficieDelRio;
            agua[i].gameObject.AddComponent<MeshRenderer>().sharedMaterials=acabadoDeAgua;
        }
        foreach(var planta in agua)
        {
            MeshRenderer renderer=planta.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }

        for(int i=0;i<mosaico.Length;i++)
        {
            Transform nodo=ArteDelVuelo.Nodo(raiz,"Manzanas lejanas",Vector3.zero);
            mosaico[i]=nodo;
            filtros[i]=nodo.gameObject.AddComponent<MeshFilter>();
            var renderer=nodo.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }
    }

    internal void Colocar(float z,double origen)
    {
        long manzana=(long)System.Math.Floor((z+origen-CiudadSinFin.Enlace)/Paso);
        if(centro==manzana && origenAnterior==origen) return;
        centro=manzana;
        origenAnterior=origen;
        double punto=z+origen;
        const float ejeDelAgua=CiudadSinFin.InicioDelMuelle+178f;
        long sector=(long)System.Math.Floor((punto-ejeDelAgua)/CiudadSinFin.LongitudCiclo+.5);
        for(int i=0;i<agua.Length;i++)
        {
            long repeticion=sector+i-1;
            agua[i].gameObject.SetActive(repeticion>=0);
            agua[i].localPosition=new Vector3(0,0,(float)(ejeDelAgua+repeticion*(double)CiudadSinFin.LongitudCiclo-origen));
        }
        for(int i=0;i<mosaico.Length;i++)
        {
            long indice=manzana+i-Radio;
            int plantilla=(int)((indice%Plantillas+Plantillas)%Plantillas);
            double zTramo=CiudadSinFin.Enlace+indice*(double)Paso+Paso*.5;
            if(CiudadSinFin.MiradorCostero(zTramo)) plantilla+=Plantillas;
            filtros[i].sharedMesh=modelos[plantilla];
            mosaico[i].localPosition=new Vector3(0,0,(float)(CiudadSinFin.Enlace+indice*(double)Paso-origen));
        }
    }

    internal void Desvincular()
    {
        Object.Destroy(superficieDelRio);
        foreach(Mesh malla in modelos) Object.Destroy(malla);
        Object.Destroy(material);
    }

    static void DibujarOrillas(GeometriaCalle g,int variante,bool ladoEste)
    {
        // La acera toca el último bloque detallado. Las calles perpendiculares mantienen su eje.
        g.Caja(C.Asfalto,-277,-.220f,44,352,.18f,Paso);
        if(ladoEste)
        {
            g.Caja(C.Asfalto,142,-.221f,44,83,.18f,Paso);
            g.Caja(C.Asfalto,367,-.28f,44,138,.18f,Paso);
            g.Caja(C.Azul,239,-.425f,44,117,.18f,Paso);
            g.Caja(C.Acera,292,-.14f,44,5.6f,.37f,Paso);
            g.Caja(C.Piedra,182.2f,-.17f,44,2.7f,.63f,Paso);
            g.Caja(C.Acera,177.7f,-.073f,44,7.2f,.25f,Paso);
            g.Caja(C.Hoja,179.75f,.07f,44,2.19f,.069f,Paso);
            g.Caja(C.Madera,193.9f,-.057f,variante%2==0?25f:66f,24.7f,.25f,8.5f);
            g.Caja(C.AceroClaro,206.17f,.52f,variante%2==0?25f:66f,.11f,.86f,8.4f);
            g.Caja(C.CristalClaro,219f+variante*4f,-.328f,22f,12.8f,.012f,1.39f);
            g.Caja(C.CristalClaro,249f-variante*3f,-.329f,61f,14.4f,.013f,1.04f);
        }

        C[] fachadas={C.Ladrillo,C.Estuco,C.Terracota,C.Piedra};
        for(int fila=0;fila<7;fila++)
        {
            float x=-114.5f-fila*32.5f;
            for(int bloque=0;bloque<2;bloque++)
            {
                float z=22f+bloque*44f;
                Patio(g,x,z);
                int lote=variante*13+fila*31+bloque*17;
                float alto=14+(lote%7)*3.1f+fila*2.0f;
                Vivienda(g,x-4f,z-8.6f,19.5f,15.4f,alto,fachadas[lote%4],fila<2);
                Vivienda(g,x+3.9f,z+7.7f,21.0f,14.2f,alto*.72f+3.8f,fachadas[(lote+1)%4],fila<2);
                if(fila>=2 && lote%3==0)
                    Torre(g,x-6.5f,z-5.0f,alto*.60f+16f,lote);
            }
        }

        if(!ladoEste) return;
        for(int bloque=0;bloque<2;bloque++)
        {
            float z=22f+bloque*44f;
            Patio(g,121f,z);
            Patio(g,155f,z);
            int lote=(variante*11+bloque*3);
            Vivienda(g,117f,z-8.4f,20.2f,14.5f,21f+lote%5*2.45f,fachadas[lote%4],true);
            Vivienda(g,125.5f,z+7.2f,19.1f,14.2f,13.4f+lote%4*3.4f,fachadas[(lote+1)%4],true);
            Vivienda(g,150.5f,z-8.6f,17.4f,14.6f,22.0f+lote%6*2.55f,fachadas[(lote+2)%4],true);
            Vivienda(g,161.0f,z+8.05f,17.4f,14.2f,12.8f+lote%5*1.6f,fachadas[lote%4],false);
            Vivienda(g,314f,z-6.6f,21.1f,23.5f,24f+lote%5*5.2f,fachadas[(lote+3)%4],false);
            Vivienda(g,354f,z+3.1f,26.8f,23.5f,27f+lote%5*5.7f,fachadas[(lote+1)%4],false);
            Torre(g,353f,z,30f+lote%6*5.3f,lote+2);
            if(lote%3!=1) Torre(g,390f,z+6.6f,46f+lote%5*6.8f,lote);
        }
    }

    static void Patio(GeometriaCalle g,float x,float z)
    {
        g.Caja(C.Acera,x,-.093f,z,28.5f,.14f,34.8f);
        g.Caja(C.Bordillo,x,.032f,z+15.2f,24.9f,.11f,.23f);
        g.Caja(C.Hoja,x-3.1f,-.004f,z+1.6f,13.1f,.075f,6.52f);
    }

    static void Vivienda(GeometriaCalle g,float x,float z,float ancho,float fondo,float alto,C pared,bool ventanas)
    {
        g.Caja(pared,x,alto*.5f,z,ancho,alto,fondo);
        g.Caja(C.Carbon,x,alto+.11f,z,ancho+.61f,.31f,fondo+.45f);
        g.Caja(C.Estuco,x-ancho*.23f,alto+.69f,z+fondo*.18f,2.6f,1.21f,3.8f);
        if(!ventanas) return;
        float cara=x+Mathf.Sign(-x)*(ancho*.5f+.045f);
        for(float y=4.2f;y<alto-1.6f;y+=3.35f)
        for(int i=-2;i<=2;i++)
        {
            g.Caja(C.Vidrio,cara,y,z+i*2.47f,.091f,1.53f,1.35f);
            g.Caja(C.Vidrio,x+i*ancho*.14f,y,z-fondo*.5f-.045f,1.55f,1.53f,.091f);
        }
    }

    static void Torre(GeometriaCalle g,float x,float z,float alto,int lote)
    {
        float ancho=13.9f+lote%4;
        C pared=lote%2==0?C.Piedra:C.Vidrio;
        g.Caja(pared,x,alto*.45f,z,ancho,alto*.90f,12.7f);
        g.Caja(pared,x,alto*.941f,z,ancho*.67f,alto*.095f,8.31f);
        g.Caja(C.Carbon,x,alto*.996f,z,ancho*.46f,.47f,5.57f);
        if(lote%3==0) g.Caja(C.AceroClaro,x,alto+2.35f,z,.30f,4.68f,.30f);
    }
}
