using System;
using System.Collections.Generic;
using UnityEngine;
using C = AcabadoCalle;

internal sealed class FachadasDelParque
{
    readonly List<Mesh> mallas=new List<Mesh>();
    internal int Edificios { get; private set; }

    internal FachadasDelParque(Transform mapa,Material[] materiales,LuzDeCalle luces)
    {
        var zonas=new Dictionary<int,List<Bounds>>();
        Transform[] originales=mapa.GetComponentsInChildren<Transform>();
        foreach(Transform original in originales)
        {
            if(!original.name.StartsWith("Edificio_Ciudad",StringComparison.Ordinal) &&
               !original.name.StartsWith("Edificio_Avenida",StringComparison.Ordinal)) continue;
            var renderers=original.GetComponentsInChildren<MeshRenderer>();
            bool visible=false;
            Bounds b=default;
            foreach(var renderer in renderers)
            {
                if(!renderer.enabled||renderer.forceRenderingOff) continue;
                if(visible) b.Encapsulate(renderer.bounds);
                else {b=renderer.bounds;visible=true;}
            }
            if(!visible||b.size.y<7||b.center.z>104f) continue;
            // Conserva el hueco de la avenida en el extremo norte del parque.
            if(b.center.z>86f && b.min.x<7.7f && b.max.x> -7.7f) continue;
            b.center=mapa.InverseTransformPoint(b.center);
            int zona=(b.center.x<0?0:8)+Mathf.FloorToInt((b.center.z+48f)/19.5f);
            if(!zonas.TryGetValue(zona,out var lista)) zonas[zona]=lista=new List<Bounds>();
            lista.Add(b);
            foreach(var renderer in renderers) renderer.enabled=false;
            Edificios++;
        }
        foreach(var grupo in zonas)
        {
            var padre=ArteDelVuelo.Nodo(mapa,"Fachadas renovadas · parque",Vector3.zero);
            var geometria=new GeometriaCalle(padre,materiales.Length,luces);
            for(int i=0;i<grupo.Value.Count;i++)
                Edificio(geometria,grupo.Value[i],grupo.Key*17+i*11);
            Mesh malla=geometria.Terminar(materiales);
            malla.UploadMeshData(true);
            mallas.Add(malla);
        }
        var senales=new GeometriaCalle(ArteDelVuelo.Nodo(mapa,"Anclajes de las señales de acceso",Vector3.zero),materiales.Length);
        foreach(Transform t in originales)
        {
            if(t.name!="Avenida_Cartel" && t.name!="Calle_Cartel") continue;
            Vector3 p=mapa.InverseTransformPoint(t.position);
            Vector3 poste=mapa.InverseTransformPoint(t.parent.TransformPoint(new Vector3(6.95f,t.localPosition.y,89.80f)));
            senales.Barra(C.AceroVerde,poste,p+Vector3.forward*.022f,.075f,.079f);
        }
        mallas.Add(senales.Terminar(materiales));

    }

    internal void Desvincular()
    {
        foreach(Mesh malla in mallas) UnityEngine.Object.Destroy(malla);
    }

    internal static void SepararFarolas(Transform[] elementos)
    {
        var bases=new List<Vector3>();
        var obstaculos=new List<Bounds>();
        var farolas=new List<(Transform nodo, Bounds forma)>();
        foreach(Transform t in elementos)
        {
            if(!t.name.StartsWith("Arbol",StringComparison.OrdinalIgnoreCase) || t.name.Contains("Sombra")||!t.gameObject.activeInHierarchy)
                continue;
            foreach(var r in t.GetComponentsInChildren<MeshRenderer>())
                if(r.bounds.size.y>.38f && r.bounds.size.y<10f) obstaculos.Add(r.bounds);
        }
        foreach(Transform t in elementos)
        {
            if(!EsFarola(t)) continue;
            var piezas=t.GetComponentsInChildren<MeshRenderer>();
            if(piezas.Length==0) continue;
            Bounds total=piezas[0].bounds;
            foreach(var r in piezas) total.Encapsulate(r.bounds);
            if(total.size.y>2 && total.size.z<2 && total.size.x<2) farolas.Add((t,total));
        }
        for(int i=0;i<farolas.Count;i++)
        {
            var farola=farolas[i];
            Bounds caja=farola.forma;
            caja.Expand(new Vector3(.26f,.06f,.26f));
            Vector3 mejor=Vector3.zero;
            bool encontrada=false;
            for(int j=0;j<=18&&!encontrada;j++)
            {
                float z=j==0?0:((j%2==0?1:-1)*((j+1)/2)*.79f);
                Vector3 corrimiento=new Vector3(0,0,z);
                Bounds candidata=caja;
                candidata.center+=corrimiento;
                if(obstaculos.Exists(a=>a.Intersects(candidata))) continue;
                bool cerca=false;
                for(int n=0;n<farolas.Count&&!cerca;n++)
                {
                    if(n==i) continue;
                    Vector3 p=farolas[n].forma.center-candidata.center;
                    cerca=new Vector2(p.x,p.z).sqrMagnitude<2.8f*2.8f;
                }
                if(cerca) continue;
                encontrada=true;
                mejor=corrimiento;
            }
            if(!encontrada) continue;
            farola.nodo.position+=mejor;
            var forma=farola.forma;
            forma.center+=mejor;
            farolas[i]=(farola.nodo,forma);
            bases.Add(forma.center);
        }
        foreach(Transform t in elementos)
        {
            if(!t.name.StartsWith("Paseante_",StringComparison.Ordinal)||!t.name.EndsWith("_CTRL",StringComparison.Ordinal)) continue;
            Vector3 p=t.position;
            foreach(Vector3 baseFarola in bases)
            {
                if(Vector2.Distance(new Vector2(p.x,p.z),new Vector2(baseFarola.x,baseFarola.z))>=.65f) continue;
                // Acerca al peatón al lado interior del paseo.
                p.x=baseFarola.x-Mathf.Sign(baseFarola.x)*.91f;
            }
            t.position=p;
        }
    }

    internal static bool EsFarola(Transform t) =>
        t.name.StartsWith("Farola",StringComparison.OrdinalIgnoreCase) &&
        (!t.parent || !t.parent.name.StartsWith("Farola",StringComparison.OrdinalIgnoreCase));

    internal static void Edificio(GeometriaCalle g,Bounds b,int variante)
    {
        float suelo=Mathf.Min(.04f,b.min.y), x=b.center.x,z=b.center.z;
        float w=b.size.x*.925f,d=b.size.z*.927f,h=b.size.y-1.10f;
        C pared=variante%5==2?C.Estuco:variante%5==4?C.Piedra:variante%3==0?C.LadrilloMuelle:C.Ladrillo;
        bool escalon=variante%3==0&&h>28f;
        float fachada=escalon?h*.80f:h;
        g.Caja(pared,x,suelo+fachada*.5f,z,w,fachada,d);
        g.Caja(C.Piedra,x,suelo+.25f,z,w+.10f,.5f,d+.10f);
        g.Caja(C.Piedra,x,suelo+3.33f,z,w+.22f,.19f,d+.22f);
        g.Caja(C.Piedra,x,suelo+fachada-.05f,z,w+.40f,.35f,d+.40f);
        g.Caja(C.Carbon,x,suelo+fachada+.24f,z,w+.32f,.22f,d+.32f);
        if(escalon)
        {
            g.Caja(pared,x,suelo+(h+fachada)*.5f,z,w*.76f,h-fachada,d*.78f);
            g.Caja(C.Piedra,x,suelo+h,z,w*.80f,.24f,d*.83f);
        }
        float hueco=(variante%3==1?1.77f:1.55f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            Fachada(false,lado,w,d,fachada,0);
            Fachada(true,lado,d,w,fachada,0);
            if(escalon)
            {
                Fachada(false,lado,w*.76f,d*.78f,h-fachada,fachada);
                Fachada(true,lado,d*.78f,w*.76f,h-fachada,fachada);
            }
        }
        if(variante%4==0)
        {
            float yy=suelo+h, xx=x+w*.20f, zz=z-d*.19f;
            foreach(float a in new[] {-.36f,.36f})
            foreach(float c in new[] {-.36f,.36f})
                g.Barra(C.Carbon,new Vector3(xx+a,yy-.06f,zz+c),
                    new Vector3(xx+a*.80f,yy+.82f,zz+c*.80f),.078f,.080f);
            g.Prisma(C.Madera,new Vector3(xx,yy+1.24f,zz),.58f,1.08f,10,.54f);
            g.Prisma(C.Carbon,new Vector3(xx,yy+1.88f,zz),.60f,.27f,10,.29f);
        }

        void Fachada(bool lateral,int lado,float ancho,float fondo,float alto,float baseY)
        {
            float cara=lado*fondo*.50f;
            void Panel(C color,float u,float y,float salida,float a,float v,float profundo)
            {
                if(lateral) g.Caja(color,x+cara+salida*lado,suelo+baseY+y,z+u,profundo,v,a);
                else g.Caja(color,x+u,suelo+baseY+y,z+cara+salida*lado,a,v,profundo);
            }
            void Plano(C color,float u,float y,float salida,float wPlano,float hPlano)
            {
                Vector3 Punto(float dx,float dy)=>lateral
                    ?new Vector3(x+cara+salida*lado,suelo+baseY+y+dy,z+u+dx)
                    :new Vector3(x+u+dx,suelo+baseY+y+dy,z+cara+salida*lado);
                Vector3 a=Punto(-wPlano*.5f,-hPlano*.5f), b=Punto(wPlano*.5f,-hPlano*.5f);
                Vector3 c=Punto(wPlano*.5f,hPlano*.5f), d=Punto(-wPlano*.5f,hPlano*.5f);
                if(lateral?lado>0:lado<0) g.Superficie(color,d,c,b,a);
                else g.Superficie(color,a,b,c,d);
            }
            if(baseY==0)
            {
                for(int n=-1;n<=1;n++)
                {
                    float u=n*ancho*.278f;
                    Panel(C.Piedra,u,1.61f,.042f,ancho*.275f,2.52f,.11f);
                    Panel(C.Carbon,u,1.61f,.109f,ancho*.243f,2.32f,.062f);
                    Panel(n==0?C.Vidrio:C.CristalClaro,u,1.74f,.154f,ancho*.218f,1.91f,.037f);
                    Panel(C.AceroVerde,u,1.74f,.183f,.063f,1.93f,.042f);
                }
                if(variante%3!=1)
                    for(int i=0;i<7;i++)
                        Panel(i%2==0?C.ToldoVerde:C.Crema,(i-3)*ancho*.107f,2.98f,.324f,ancho*.108f,.117f,.54f);
            }
            float primerNivel=baseY==0?4.69f:1.53f;
            for(float y=primerNivel;y<alto-1.24f;y+=2.63f)
            {
                bool cornisa=(Mathf.RoundToInt((y-primerNivel)/2.63f)%4)==3;
                if(cornisa) Panel(C.Piedra,0,y+.99f,.064f,ancho,.136f,.156f);
                for(int n=-1;n<=1;n++)
                {
                    float u=n*ancho*.277f;
                    float a=Mathf.Min(ancho*.222f,hueco);
                    Plano(C.Carbon,u,y,.026f,a,1.57f);
                    bool calida=(n+variante+Mathf.RoundToInt(y))%9==0;
                    Plano(calida?C.Luz:C.Vidrio,u,y+.017f,.048f,a-.144f,1.40f);
                    if(calida)
                    {
                        Vector3 fuera=lateral?Vector3.right*lado:Vector3.forward*lado;
                        Vector3 punto=new Vector3(x,suelo+baseY+y,z)+fuera*(fondo*.50f+.082f)
                            +(lateral?Vector3.forward:Vector3.right)*u;
                        g.VentanaIluminada(punto,fuera,a-.144f,1.40f);
                    }
                    if(y+baseY<12f) Panel(C.Piedra,u,y-.83f,.097f,a+.20f,.105f,.187f);
                    else Plano(C.Piedra,u,y-.83f,.056f,a+.20f,.105f);
                    Plano(C.AceroVerde,u,y+.034f,.071f,.044f,1.40f);
                }
            }
            foreach(float u in new[] {-ancho*.457f,ancho*.457f})
                Panel(variante%4==0?C.Piedra:pared,u,alto*.50f,.036f,.16f,alto-.43f,.12f);
        }
    }
}
