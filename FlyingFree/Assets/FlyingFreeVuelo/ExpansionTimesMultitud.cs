using System.Collections.Generic;
using UnityEngine;
using C=AcabadoCalle;

internal sealed partial class ExpansionNY
{
    sealed class PaseanteTimes
    {
        internal ModelosDeLaCiudad.PersonaDelParque Persona;
        internal Vector2 Centro, Radios;
        internal float Fase, Frecuencia;
        internal Renderer[] Detalles;
        internal MeshRenderer Silueta;
        internal bool Cerca=true;
    }

    readonly List<PaseanteTimes> paseantesTimes=new();
    readonly List<Vector2> ocupacionTimes=new();
    readonly List<Bounds> limitesTimes=new();
    readonly List<(Vector3 Fachada, Quaternion OrientacionInversa, float Semiancho, float Fondo)> edificiosTimes=new();

    bool OcupadoPorFachada(Vector2 planta)
    {
        Vector3 p=new(planta.x,0,planta.y);
        foreach(var edificio in edificiosTimes)
        {
            Vector3 local=edificio.OrientacionInversa*(p-edificio.Fachada);
            if(Mathf.Abs(local.x)<edificio.Semiancho && local.z>-.52f && local.z<edificio.Fondo)
                return true;
        }
        return false;
    }

    void MobiliarioYMultitud()
    {
        var grupo=ArteDelVuelo.Nodo(raiz,"Plazas · personas y mobiliario",Vector3.zero);
        var g=new GeometriaCalle(grupo,acabados.Length);
        var pistas=new List<(Vector2 centro,Vector2 radios)>();
        var formas=new Mesh[6];
        var telaLejana=new Material(Shader.Find("Flying Free/Horizonte de Nueva York")) {name="Visitantes lejanos de Broadway"};
        materialesDelDistrito.Add(telaLejana);
        var colores=System.Array.ConvertAll(acabados,m=>m.color);

        Paseo(17.65f,32.6f,1.58f,3.98f,6);
        Paseo(12.08f,52.65f,1.35f,3.07f,5);
        Paseo(-13.62f,102.3f,1.60f,3.59f,6);
        Paseo(-17.51f,125.45f,1.71f,4.38f,6);
        Paseo(-8.04f,51.25f,.53f,6.32f,5);
        Paseo(7.86f,92.10f,.58f,6.79f,5);

        foreach(var (x,z) in new[] {(10.35f,29.3f),(20.3f,40.5f),(9.22f,59.47f),
            (-10.40f,89.2f),(-10.94f,104.7f),(-21.15f,124.25f),(-9.45f,120.03f),(9.35f,98.3f)})
        {
            g.Caja(C.Piedra,x,.293f,z,.74f,.416f,1.98f);
            g.Caja(C.AceroClaro,x,.508f,z,.81f,.059f,2.01f);
            Reservar(x,z,1.23f,2.53f);
        }
        foreach(var (x,z) in new[] {(6.99f,8.85f),(-7.04f,8.85f),(7.13f,28.28f),(-7.1f,38.38f),
            (7.12f,51.8f),(-7.05f,60.9f),(7.13f,65.13f),(-7.11f,81.7f),(7.1f,84.22f),
            (-7.15f,107.1f),(7.10f,120.78f),(-7.10f,134.3f),(7.06f,140.19f)})
        {
            ArquitecturaNY.Farola(g,x,z,x<0?-1:1,luces);
            Reservar(x,z,.64f,.70f);
        }
        Kiosco(-11.58f,93.15f,"PRETZELS",C.Oxido);
        Kiosco(21.3f,29.8f,"TICKETS",C.ToldoVerde);
        Kiosco(-23.56f,128.8f,"HOT DOGS",C.Amarillo);
        Kiosco(-9.35f,82.8f,"PLAYBILLS",C.Crema);
        Reservar(11.25f,40.31f,8.70f,9.95f);
        Reservar(-8.55f,100.25f,2.29f,2.04f);
        Reservar(-11.41f,126.6f,6.56f,8.01f);
        Reservar(-10.68f,91.55f,.80f,.80f);
        Reservar(-14.63f,97.63f,.80f,.80f);
        foreach(var (x,z) in new[] {(8.09f,66.22f),(-8.09f,78.4f),(-8.34f,118.92f),(8.46f,26.83f)})
            Reservar(x,z,.53f,.52f);

        Intérprete(new Vector3(9.38f,.099f,55.55f),-76f,0);
        Intérprete(new Vector3(-9.40f,.100f,96.24f),84f,1);
        Intérprete(new Vector3(-15.53f,.086f,118.98f),118f,2);

        DecorarPlazasBroadway(g,Reservar);

        var azar=new System.Random(10331);
        for(int n=0;n<1800;n++)
        {
            float z=n%2==0?Mathf.Lerp(27.5f,66.08f,(float)azar.NextDouble()):
                Mathf.Lerp(78.8f,136f,(float)azar.NextDouble());
            float lado=z<72?1f:-1f;
            if(z>108.25f&&z<118.85f) continue;
            float ancho=Mathf.Clamp(Mathf.Abs(Broadway(z))+2.90f,10f,25.9f);
            float x=lado*Mathf.Lerp(6.89f,ancho,(float)azar.NextDouble());
            if(!Libre(x,z)) continue;
            if(ocupacionTimes.Count>=160) break;
            ocupacionTimes.Add(new Vector2(x,z));
            float y=Mathf.Abs(x)<=8.846f?.097f:.086f;
            float giro=azar.Next(360);
            if(ocupacionTimes.Count%11==0)
            {
                var persona=modelos.Persona(grupo,new Vector3(x,y,z),lado>0?giro*.13f+67f:giro*.13f+247f,n%5,"Visitante mirando pantallas",
                    ModelosDeLaCiudad.Gesto.ConsultarHora,ambiente:false,escala:.89f+(n%7)*.024f);
                AñadirLOD(new PaseanteTimes{Persona=persona,Centro=new(x,z),Fase=n*.43f},n);
            }
            else FiguraTimes(g,new Vector3(x,y,z),giro,n,.84f+(n%9)*.026f,false);
        }

        // Dos grupos de espectadores dan profundidad a las plazas junto a sus escaparates.
        foreach(var (centro,zBase,columnas,filas) in new[] {(-18.2f,120.4f,6,6),(15.66f,28.75f,5,5)})
        for(int i=0;i<columnas;i++)
        for(int j=0;j<filas;j++)
        {
            float x=centro+(i-(columnas-1)*.5f)*.84f+(float)azar.NextDouble()*.16f;
            float z=zBase+j*.82f+(float)azar.NextDouble()*.20f;
            if(!Libre(x,z)) continue;
            ocupacionTimes.Add(new Vector2(x,z));
            FiguraTimes(g,new Vector3(x,.086f,z),centro<0?245f+azar.Next(62):52f+azar.Next(90),
                i+j*columnas,.84f+azar.Next(9)*.026f,false);
        }

        for(int lado=-1;lado<=1;lado+=2)
        foreach(float z in new[] {16.80f,29.96f,61.99f,81.18f,105.6f,121.83f,138.6f})
        for(int i=0;i<4;i++)
        {
            float x=lado*(6.85f+i%2*.97f),p=z+i/2*.98f;
            if(!Libre(x,p)) continue;
            ocupacionTimes.Add(new Vector2(x,p));
            FiguraTimes(g,new Vector3(x,.097f,p),lado<0?90:270,i+Mathf.RoundToInt(z),.92f,false);
        }
        mallas.Add(g.Terminar(acabados));

        void Paseo(float x,float z,float radioX,float radioZ,int numero)
        {
            Vector2 centro=new(x,z),radios=new(radioX,radioZ);
            pistas.Add((centro,radios));
            float frecuencia=2.58f/(radioZ+radioX);
            for(int i=0;i<numero;i++)
            {
                var modelo=modelos.Persona(grupo,new Vector3(x,.098f,z),0,(i+numero)%5,"Paseante de Broadway",
                    ambiente:false,escala:.87f+(i%5)*.045f);
                AñadirLOD(new PaseanteTimes{Persona=modelo,Centro=centro,Radios=radios,
                    Fase=i*(Mathf.PI*2f/numero),Frecuencia=frecuencia},i+numero);
            }
        }

        void AñadirLOD(PaseanteTimes actor,int estilo)
        {
            actor.Detalles=actor.Persona.Raiz.GetComponentsInChildren<Renderer>(true);
            Transform nodo=ArteDelVuelo.Nodo(actor.Persona.Raiz,"Silueta lejana",Vector3.zero);
            int i=estilo%formas.Length;
            if(!formas[i])
            {
                var boceto=new GeometriaCalle(nodo,acabados.Length);
                FiguraTimes(boceto,Vector3.zero,0,estilo,1,false);
                formas[i]=boceto.MallaConColor(colores,Vector3.up);
                mallas.Add(formas[i]);
            }
            nodo.gameObject.AddComponent<MeshFilter>().sharedMesh=formas[i];
            actor.Silueta=nodo.gameObject.AddComponent<MeshRenderer>();
            actor.Silueta.sharedMaterial=telaLejana;
            actor.Silueta.enabled=false;
            actor.Silueta.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            paseantesTimes.Add(actor);
        }

        void Reservar(float x,float z,float w,float h) =>
            limitesTimes.Add(new Bounds(new Vector3(x,0,z),new Vector3(w,1,h)));

        bool Libre(float x,float z)
        {
            Vector2 p=new(x,z);
            if(OcupadoPorFachada(p)) return false;
            foreach(Bounds caja in limitesTimes)
                if(caja.Contains(new Vector3(x,0,z))) return false;
            foreach(var pista in pistas)
            {
                Vector2 delta=p-pista.centro;
                if(Mathf.Abs(delta.x)<pista.radios.x+.65f&&Mathf.Abs(delta.y)<pista.radios.y+.68f) return false;
            }
            foreach(Vector2 otro in ocupacionTimes)
                if((p-otro).sqrMagnitude<.66f*.66f) return false;
            return true;
        }

        void Kiosco(float x,float z,string nombre,C tela)
        {
            g.Caja(C.AceroVerde,x,.58f,z,1.65f,.97f,1.22f);
            g.Caja(C.Piedra,x,1.07f,z,1.83f,.118f,1.32f);
            foreach(float lado in new[] {-1f,1f})
                g.Caja(C.Carbon,x+lado*.757f,1.54f,z+.50f,.072f,.96f,.09f);
            for(int i=0;i<9;i++)
                g.Caja(i%2==0?tela:C.Crema,x+(i-4)*.231f,2.08f,z,.233f,.118f,1.66f);
            g.Caja(C.Carbon,x,1.93f,z-.855f,1.97f,.241f,.129f);
            rotulo(nombre,new Vector3(x,1.921f,z-.924f),0,.136f);
            for(int i=0;i<5;i++)
                g.Prisma(C.Madera,new Vector3(x+(i-2)*.24f,1.13f,z-.22f),.085f,.078f,8);
            Reservar(x,z,2.45f,2.42f);
        }

        void Intérprete(Vector3 p,float giro,int tipo)
        {
            ArtistaTimes(p,giro,tipo);
            Reservar(p.x,p.z,2.14f,2.26f);
        }
    }

    void AnimarMultitudTimes(float tiempo)
    {
        if(paseantesTimes.Count==0) return;
        foreach(PaseanteTimes actor in paseantesTimes)
        {
            float visibilidad=Mathf.Abs(actor.Centro.y-avanceLocal);
            bool animar=visibilidad<(actor.Cerca?29f:25f);
            if(animar!=actor.Cerca)
            {
                actor.Cerca=animar;
                foreach(var renderer in actor.Detalles) renderer.forceRenderingOff=!animar;
                actor.Silueta.enabled=!animar;
            }
            if(actor.Radios.x>.01f)
            {
                // Toda la fila altera el paso a la vez. Conserva la separación también en los giros.
                float fase=actor.Fase+(tiempo+.18f*Mathf.Sin(tiempo*.82f))*actor.Frecuencia;
                Vector3 p=new(actor.Centro.x+actor.Radios.x*Mathf.Cos(fase),
                    Mathf.Abs(actor.Centro.x)>9.7f?.096f:.098f,
                    actor.Centro.y+actor.Radios.y*Mathf.Sin(fase));
                Vector3 rumbo=new(-actor.Radios.x*Mathf.Sin(fase),0,actor.Radios.y*Mathf.Cos(fase));
                actor.Persona.Raiz.SetLocalPositionAndRotation(p,Quaternion.LookRotation(rumbo));
                if(animar)
                {
                    float velocidad=rumbo.magnitude*actor.Frecuencia;
                    actor.Persona.Animar(tiempo,Mathf.Clamp01(velocidad*.69f),tiempo*(actor.Radios.x+actor.Radios.y)*actor.Frecuencia*.5f);
                }
                else actor.Silueta.transform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(tiempo*7+actor.Fase)*2.5f);
            }
            else if(animar) actor.Persona.Animar(tiempo);
        }
    }

    static void FiguraTimes(GeometriaCalle g,Vector3 piso,float giro,int variante,float s,bool sentada)
    {
        Quaternion rotacion=Quaternion.Euler(0,giro,0);
        Vector3 Pos(float x,float y,float z)=>piso+rotacion*new Vector3(x,y,z)*s;
        C[] ropa={C.Oxido,C.AceroVerde,C.ToldoAzul,C.Crema,C.Terracota,C.Azul,C.ToldoVerde,C.LadrilloMuelle,C.Carbon};
        C chaqueta=ropa[variante%ropa.Length], piel=variante%3==0?C.Madera:variante%3==1?C.Estuco:C.Pavimento;
        C pantalon=variante%4==0?C.AceroClaro:C.Carbon;
        float alto=sentada?.69f:.81f;
        Caja(chaqueta,0,alto+.31f,0,.37f,.54f,.25f);
        Caja(pantalon,0,alto+.05f,0,.305f,.20f,.22f);
        g.Prisma(piel,Pos(0,alto+.72f,.015f),.139f*s,.285f*s,7,.126f*s);
        g.Prisma(C.Carbon,Pos(0,alto+.838f,.024f),.142f*s,.082f*s,7,.104f*s);
        if(variante%4==0)
            Caja(C.AceroTren,0,alto+.818f,.109f,.302f,.035f,.142f);
        foreach(int lado in new[] {-1,1})
        {
            float flexion=sentada?.28f:.032f*(variante%3);
            g.Barra(pantalon,Pos(lado*.091f,alto+.08f,0),Pos(lado*.11f,alto*.52f,flexion),.126f*s,.13f*s);
            g.Barra(pantalon,Pos(lado*.11f,alto*.52f,flexion),Pos(lado*.105f,.084f,flexion-.024f),.107f*s,.104f*s);
            Caja(C.Carbon,lado*.105f,.054f,flexion+.032f,.13f,.106f,.247f);
            g.Barra(chaqueta,Pos(lado*.176f,alto+.53f,0),Pos(lado*.252f,alto+.26f,.068f),.102f*s,.117f*s);
            g.Barra(piel,Pos(lado*.252f,alto+.259f,.068f),Pos(lado*.241f,alto+.042f,sentada?.28f:.072f),.085f*s,.094f*s);
        }
        if(variante%5==1) Caja(C.VerdeTaller,0,alto+.31f,-.176f,.29f,.387f,.104f);

        void Caja(C color,float x,float y,float z,float w,float h,float d) =>
            g.Barra(color,Pos(x,y,z-d*.5f),Pos(x,y,z+d*.5f),w*s,h*s);
    }
}
