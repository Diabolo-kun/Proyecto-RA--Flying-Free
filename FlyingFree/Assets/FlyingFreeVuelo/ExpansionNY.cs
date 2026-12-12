using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using C = AcabadoCalle;

internal sealed partial class ExpansionNY
{
    internal const float LargoMuelle=104f, LargoPatio=116f, LargoAzoteas=124f, LargoTimes=150f, LargoMuseo=151f;
    readonly Transform raiz;
    readonly Material[] acabados;
    readonly Action<string,Vector3,float,float> rotulo;
    readonly List<Movimiento> movimientos=new List<Movimiento>();
    readonly List<Mesh> mallas=new List<Mesh>();
    readonly float desfase;
    float avanceLocal;
    readonly ModelosDeLaCiudad modelos;
    readonly LuzDeCalle luces;
    readonly List<Material> materialesDelDistrito=new();
    CruceProgramado carretilla,camarero;

    sealed class Movimiento
    {
        internal Transform nodo;
        internal Func<float,Vector3> recorrido;
        internal Action<float> orientar;
        internal Vector3 anterior;
        internal Bounds[] cajas;
    }

    internal ExpansionNY(DistritoNY distrito,GeometriaCalle g,Material[] materiales,
        Material fondo,Action<string,Vector3,float,float> rotulo,int ciclo,ModelosDeLaCiudad modelos,LuzDeCalle luces)
    {
        raiz=g.Raiz;
        this.modelos=modelos;
        this.luces=luces;
        acabados=materiales;
        this.rotulo=rotulo;
        desfase=ciclo*11.74f;
        switch(distrito)
        {
            case DistritoNY.Muelle: Muelle(g); break;
            case DistritoNY.PatioFerroviario: PatioFerroviario(g); break;
            case DistritoNY.Azoteas: Azoteas(g); break;
            case DistritoNY.TimesSquare: TimesSquare(g); break;
            case DistritoNY.Museo: Museo(g); break;
        }
        if(fondo && distrito<=DistritoNY.Azoteas) ConstruirFondo(distrito,fondo);
    }

    internal static float AlturaMaxima(DistritoNY distrito,float z)
    {
        if(distrito==DistritoNY.Muelle) return 7.15f;
        if(distrito==DistritoNY.PatioFerroviario) return 7.90f;
        if(distrito==DistritoNY.TimesSquare) return 9.40f;
        if(distrito==DistritoNY.Museo) return 6.85f;
        return Mathf.Lerp(4.55f,10.45f,
            1f-Mathf.SmoothStep(0,1,Mathf.InverseLerp(82f,LargoAzoteas,z)));
    }

    internal static bool RestringePajaros(DistritoNY distrito,float z) =>
        distrito==DistritoNY.Muelle || distrito==DistritoNY.PatioFerroviario ||
        distrito==DistritoNY.Museo || (distrito==DistritoNY.Azoteas && z>=18 && z<=108);

    internal static Vector2 PosicionDeGlobo(DistritoNY distrito,float z,float x,float y)
    {
        switch(distrito)
        {
            case DistritoNY.Muelle:
                return new Vector2(z>35&&z<55?-2.65f:Mathf.Clamp(x,-1.7f,1.7f),z>35&&z<55?5.52f:2.33f);
            case DistritoNY.PatioFerroviario:
                return new Vector2(z>73&&z<88?0:Mathf.Sign(x)*2.65f,z>73&&z<88?2.45f:4.29f);
            case DistritoNY.TimesSquare:
                return new Vector2(z<41f?Mathf.Clamp(x,-1.65f,2.4f):Mathf.Clamp(x,-2.75f,2.85f),
                    z>54f&&z<108f?Mathf.Lerp(2.40f,4.24f,Mathf.Abs(x)*.24f):2.43f);
            case DistritoNY.Museo:
                if(z>=50f && z<97f) return new Vector2(x<0f?-1.85f:1.75f,2.65f);
                return new Vector2(Mathf.Clamp(x,-1.30f,1.30f),z>=97f&&z<132f?3.04f:2.55f);
            default:
                bool jardin=z>35f&&z<92f;
                return new Vector2(jardin?Mathf.Clamp(x,-1.35f,1.35f):.73f,jardin?7.32f:2.45f);
        }
    }

    internal void Desvincular()
    {
        foreach(Mesh malla in mallas) UnityEngine.Object.Destroy(malla);
        foreach(var material in materialesDelDistrito) UnityEngine.Object.Destroy(material);
    }

    internal void Mover(float tiempo)
    {
        tiempo+=desfase;
        foreach(var material in materialEnMovimiento) material.SetFloat("_Reloj",tiempo);
        AnimarMultitudTimes(tiempo);
        foreach(Movimiento pieza in movimientos)
        {
            pieza.anterior=pieza.nodo.localPosition;
            pieza.nodo.localPosition=pieza.recorrido(tiempo);
            pieza.orientar?.Invoke(tiempo);
        }
    }

    internal void Anticipar(float z,float velocidad,float tiempo)
    {
        avanceLocal=z-raiz.position.z;
        carretilla?.Anticipar(raiz.position.z+72f-z,velocidad,tiempo+desfase);
        camarero?.Anticipar(raiz.position.z+60.4f-z,velocidad,tiempo+desfase);
    }

    internal float Impacto(Vector3 desde,Vector3 avance,float radio)
    {
        float primero=float.PositiveInfinity;
        Vector3 inicio=raiz.InverseTransformPoint(desde);
        foreach(Movimiento pieza in movimientos)
        {
            if(pieza.cajas.Length==0) continue;
            Vector3 p=inicio-pieza.anterior;
            Vector3 delta=avance-(pieza.nodo.localPosition-pieza.anterior);
            float largo=delta.magnitude;
            foreach(Bounds limite in pieza.cajas)
            {
                if(Mathf.Abs(p.z-limite.center.z)>limite.extents.z+Mathf.Abs(delta.z)+radio ||
                   Mathf.Abs(p.x-limite.center.x)>limite.extents.x+Mathf.Abs(delta.x)+radio ||
                   Mathf.Abs(p.y-limite.center.y)>limite.extents.y+Mathf.Abs(delta.y)+radio) continue;
                Bounds caja=limite;
                caja.Expand(radio*2);
                if(caja.Contains(p)) return 0;
                if(largo>1e-5f && caja.IntersectRay(new Ray(p,delta/largo),out float toque) && toque<=largo)
                    primero=Mathf.Min(primero,toque/largo);
            }
        }
        return primero<float.PositiveInfinity?primero*avance.magnitude:primero;
    }

    Transform Pieza(string nombre,Action<GeometriaCalle> dibujar,Func<float,Vector3> recorrido,params Bounds[] cajas)
    {
        var nodo=ArteDelVuelo.Nodo(raiz,nombre,Vector3.zero);
        var g=new GeometriaCalle(nodo,acabados.Length);
        dibujar(g);
        Mesh malla=g.Terminar(acabados);
        malla.UploadMeshData(true);
        mallas.Add(malla);
        movimientos.Add(new Movimiento {nodo=nodo,recorrido=recorrido,cajas=cajas});
        return nodo;
    }

    void Articular(Action<float> orientar) => movimientos[movimientos.Count-1].orientar=orientar;

    static Bounds CajaMovil(float x,float y,float z,float w,float h,float d) =>
        new Bounds(new Vector3(x,y,z),new Vector3(w,h,d));

    static float Suave(float tiempo,float desde,float hasta) =>
        Mathf.SmoothStep(0,1,Mathf.InverseLerp(desde,hasta,tiempo));

    static float IdaYVuelta(float tiempo,float periodo) =>
        .5f-.5f*Mathf.Cos(Mathf.Repeat(tiempo,periodo)*2*Mathf.PI/periodo);

    static void Entrada(GeometriaCalle g,float desde,float hasta,float ancho=12.60f,Vector2? huecoDeMarcas=null)
    {
        g.Caja(C.Asfalto,0,-.045f,(desde+hasta)*.5f,ancho,.154f,hasta-desde);
        for(float z=desde+2f;z<hasta-1f;z+=4.4f)
        {
            if(huecoDeMarcas is Vector2 hueco && z+1.2f>hueco.x && z-1.2f<hueco.y) continue;
            g.Caja(C.Freno,-.10f,.043f,z,.062f,.014f,2.4f);
            g.Caja(C.Freno,.10f,.043f,z,.062f,.014f,2.4f);
        }
    }

    void Placa(GeometriaCalle g,string texto,float x,float y,float z,float ancho,float alto,C color=C.Carbon)
    {
        g.Caja(color,x,y,z,ancho,alto,.13f);
        rotulo(texto,new Vector3(x,y,z-.078f),0,alto*.50f);
    }

    static void Franja(GeometriaCalle g,float x,float y,float z,float w,float d,int n)
    {
        float banda=w/n;
        for(int i=0;i<n;i++)
            g.Caja(i%2==0?C.Amarillo:C.Carbon,x-w*.5f+(i+.5f)*banda,y,z,banda,.023f,d);
    }

    static void Baranda(GeometriaCalle g,C color,float x,float suelo,float desde,float hasta,bool solida)
    {
        float centro=(desde+hasta)*.5f, largo=hasta-desde;
        g.Caja(color,x,suelo+1.06f,centro,.085f,.085f,largo);
        g.Caja(color,x,suelo+.56f,centro,.056f,.062f,largo);
        for(float z=desde+.16f;z<hasta;z+=2.15f)
            g.Caja(color,x,suelo+.53f,z,.12f,1.10f,.12f);
        if(solida) g.Colision(new Vector3(x,suelo+.56f,centro),new Vector3(.105f,1.10f,largo));
    }

    static void Sandstone(GeometriaCalle g,float x,float z,float w,float d,float y)
    {
        g.Caja(C.Pavimento,x,y-.17f,z,w,.34f,d,true);
        for(float marca=z-d*.5f+2.7f;marca<z+d*.5f;marca+=2.7f)
            g.Caja(C.Junta,x,y+.004f,marca,w-.07f,.009f,.024f);
        for(float marca=x-w*.5f+2.7f;marca<x+w*.5f;marca+=2.7f)
            g.Caja(C.Junta,marca,y+.005f,z,.025f,.010f,d-.066f);
    }

    void ConstruirFondo(DistritoNY distrito,Material material)
    {
        var nodo=ArteDelVuelo.Nodo(raiz,"Fondo de siluetas",Vector3.zero);
        var fondo=new GeometriaCalle(nodo,acabados.Length);
        Color[] colores=Array.ConvertAll(acabados,m=>m.color);
        colores[(int)C.Vidrio]=new Color(.39f,.50f,.56f);
        colores[(int)C.AceroClaro]=new Color(.57f,.60f,.61f);
        colores[(int)C.AceroVerde]=new Color(.34f,.45f,.48f);
        colores[(int)C.VerdeTaller]=new Color(.39f,.49f,.51f);
        colores[(int)C.Piedra]=new Color(.62f,.60f,.53f);
        colores[(int)C.LadrilloMuelle]=new Color(.60f,.49f,.44f);
        colores[(int)C.Carbon]=new Color(.31f,.41f,.46f);
        bool muelle=distrito==DistritoNY.Muelle;
        if(muelle)
        {
            PuenteEastRiver(fondo);
            for(int i=0;i<6;i++)
                Silueta(fondo,-29.3f-i%2*4.6f,12+12.6f*i,12+i*11%13,9.3f,8.6f,i%3);
        }
        else
        {
            bool azoteas=distrito==DistritoNY.Azoteas;
            for(int fila=0;fila<2;fila++)
            for(int i=0;i<(azoteas?16:9);i++)
            {
                if(!azoteas && i%2==0) continue;
                float z=30+i*9.5f+fila*2.5f;
                float x=(i%2==0?1:-1)*((azoteas?75f:29f)+fila*25f+(i%3)*3.9f);
                float alto=8+(i*19+fila*11)%21+fila*7f;
                Silueta(fondo,x,z,alto,7.8f+(i%5)*1.3f,8.75f,i%3,fila==0);
            }
            float xt=azoteas?69f:-31f;
            Silueta(fondo,xt,99f,48,9.5f,8.6f,1,true);
            fondo.Caja(C.AceroClaro,xt,51f,99f,.36f,7.2f,.37f);
            Silueta(fondo,azoteas?-67f:-23f,108f,35,10,9,2,true);
        }
        Mesh malla=fondo.MallaConColor(colores,new Vector3(-.25f,.76f,-.58f).normalized);
        nodo.gameObject.AddComponent<MeshFilter>().sharedMesh=malla;
        var renderer=nodo.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        mallas.Add(malla);
    }

    static void Silueta(GeometriaCalle g,float x,float z,float alto,float w,float d,int tipo,bool ventanas=false)
    {
        C fachada=tipo==0?C.LadrilloMuelle:tipo==1?C.Vidrio:C.Piedra;
        g.Caja(fachada,x,alto*.43f,z,w,alto*.86f,d);
        g.Caja(fachada,x,alto*.913f,z,w*.76f,alto*.15f,d*.77f);
        g.Caja(tipo==1?C.AceroClaro:C.Carbon,x,alto*.994f,z,w*.55f,1.06f,d*.53f);
        if(tipo==1)
        {
            g.Caja(C.AceroClaro,x-w*.30f,alto*.433f,z-d*.502f,w*.045f,alto*.85f,.045f);
            g.Caja(C.AceroClaro,x+w*.29f,alto*.433f,z-d*.502f,w*.045f,alto*.85f,.045f);
        }
        else if(ventanas)
        {
            float cara=x-Mathf.Sign(x)*(w*.5f+.026f);
            for(float y=4.2f;y<alto*.82f;y+=4.4f)
            for(int i=-1;i<=1;i++)
            {
                g.Caja(C.Vidrio,cara,y,z+i*d*.225f,.057f,1.19f,1.11f);
                g.Caja(C.Vidrio,x+i*w*.24f,y,z-d*.5f-.031f,1.13f,1.21f,.057f);
            }
        }
    }
}
