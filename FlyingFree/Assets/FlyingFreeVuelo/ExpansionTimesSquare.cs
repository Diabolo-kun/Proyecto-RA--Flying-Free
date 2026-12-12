using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using C=AcabadoCalle;

internal sealed partial class ExpansionNY
{
    internal const float CruceDeTimes=72.25f;
    const float BordeSeptima=6.30f;
    internal const float PendienteDelPaso=-.95f;
    static float Broadway(float z)=>(CruceDeTimes-z)*.455f;
    readonly List<PanelTimes> panelesTimes=new();
    readonly List<QuadTimes> reflejosTimes=new();
    readonly List<Material> materialEnMovimiento=new();
    static readonly Color[] TintasTimes={
        new(.98f,.15f,.25f),new(.12f,.64f,1f),new(.96f,.56f,.12f),new(.76f,.27f,.92f),
        new(.10f,.81f,.66f),new(1f,.77f,.32f),new(.33f,.49f,1f),new(.98f,.30f,.58f)};
    readonly struct PanelTimes
    {
        internal readonly Vector3 P;
        internal readonly Quaternion Giro;
        internal readonly float W,H;
        internal readonly int Estilo;
        internal readonly float Fase;
        internal readonly Vector2 Segmento;
        internal PanelTimes(Vector3 p,Quaternion giro,float w,float h,int estilo,float fase,Vector2 segmento)
        {P=p; Giro=giro; W=w; H=h; Estilo=estilo; Fase=fase; Segmento=segmento;}
    }
    readonly struct QuadTimes
    {
        internal readonly Vector3 A,B,C,D;
        internal readonly int Estilo;
        internal readonly Vector4 Video;
        internal readonly Vector2 Segmento;
        internal QuadTimes(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int estilo,Vector4 video=default,Vector2 segmento=default)
        {A=a; B=b; C=c; D=d; Estilo=estilo; Video=video; Segmento=segmento;}
    }

    void TimesSquare(GeometriaCalle g)
    {
        Entrada(g,0,LargoTimes,huecoDeMarcas:new Vector2(CruceDeTimes-5.8f,CruceDeTimes+5.8f));
        foreach(float z in new[] {20.8f,CruceDeTimes,113f})
        {
            AvenidaTransversal(g,z,11.8f);
            if(z!=CruceDeTimes) Cebra(g,z+5.8f);
            if(z==CruceDeTimes)
            {
                ArquitecturaNY.Semaforo(g,-7.12f,z-5f);
                ArquitecturaNY.Semaforo(g,7.12f,z+5f);
            }
        }
        foreach(float lado in new[] {-1f,1f})
        {
            foreach(var (a,b) in new[] {(0f,14.9f),(26.7f,66.35f),(78.15f,107.1f),(118.9f,LargoTimes)})
            {
                float inicio=a;
                if(a==0f)
                {
                    g.Barra(C.Pavimento,new Vector3(lado*7.58f,.012f,0f),
                        new Vector3(lado*7.58f,-.062f,8f),2.54f,.316f);
                    inicio=8f;
                }
                Sandstone(g,lado*7.58f,(inicio+b)*.5f,2.54f,b-inicio,.096f);
                g.Caja(C.Bordillo,lado*6.37f,.071f,(inicio+b)*.5f,.152f,.149f,b-inicio-.26f);
            }
        }

        // Dos plazas opuestas sobre la traza histórica de Broadway.
        TramoDiagonal(15f,66.30f,1f);
        TramoDiagonal(78.20f,135f,-1f);
        FirmaDeBroadway();
        RedSteps();
        Monumento();
        Fachadas();
        TorreDelCruce();
        RelojYMarquesina();
        AutobusEnLaAcera();
        MobiliarioYMultitud();
        MontarPantallasTimes();

        void TramoDiagonal(float desde,float hasta,float lado)
        {
            foreach(var (a,b) in new[] {(desde,Mathf.Min(hasta,27f)),(Mathf.Max(desde,27f),Mathf.Min(hasta,107.15f)),(Mathf.Max(desde,118.85f),hasta)})
            {
                if(b-a<.06f) continue;
                float Anchura(float z)=>Mathf.Max(8.86f,Mathf.Abs(Broadway(z))+4.38f);
                if(lado<0 && a>=78f && b<=108f)
                    for(float z=a;z<b-.14f;z+=.75f)
                    {
                        float x=lado*Mathf.Max(8.74f,Mathf.Abs(Broadway(z))+1.68f);
                        g.Caja(C.Crema,x,.095f,z,.19f,.021f,.23f);
                    }
                Plano(.084f,lado*8.83f,lado*Anchura(a),lado*Anchura(b),a,b,C.Pavimento);
                for(float z=a+1.2f;z<b-.45f;z+=2.72f)
                {
                    float limite=Anchura(z);
                    if(limite<9.5f) continue;
                    g.Caja(C.Junta,lado*(8.84f+limite)*.5f,.090f,z,limite-8.84f,.012f,.026f);
                }
            }

            // La junta ancha y las tachuelas siguen la diagonal a través de los cruces.
            for(float z=desde;z<hasta;z+=.92f)
            {
                float x=Broadway(z);
                if(Mathf.Abs(x)<8.78f) continue;
                bool cruce=z>=14.9f&&z<=26.7f||z>=107.1f&&z<=118.9f;
                if(cruce) continue;
                g.Caja(C.AceroClaro,x,.094f,z,.16f,.018f,.17f);
                g.Caja(C.Crema,x+lado*3.23f,.096f,z,.27f,.021f,.17f);
            }
        }

        void Plano(float y,float interior,float exteriorA,float exteriorB,float a,float b,C material)
        {
            Vector3 p=new(interior,y,a),q=new(exteriorA,y,a),r=new(exteriorB,y,b),s=new(interior,y,b);
            g.TrianguloHorizontal(material,p,q,r);
            g.TrianguloHorizontal(material,p,r,s);
        }

        void FirmaDeBroadway()
        {
            foreach(var (desde,hasta) in new[] {(11f,14.9f),(26.78f,66.15f),(78.32f,107.0f),(119.04f,138.9f)})
            {
                float lado=desde<70?1f:-1f;
                for(float z=desde;z<hasta;z+=2.55f)
                {
                    float fin=Mathf.Min(z+2.55f,hasta);
                    float a=Broadway(z),b=Broadway(fin);
                    if(lado*a<9.7f||lado*b<9.7f) continue;
                    var p=new Vector3(a+lado*2.9f,.091f,z);
                    var q=new Vector3(b+lado*2.9f,.091f,fin);
                    g.Barra(C.Piedra,p,q,.135f,.017f);
                }
            }
            // Une las dos zonas peatonales, con franjas paralelas y recortadas en el bordillo.
            Vector3 eje=new Vector3(1,0,PendienteDelPaso).normalized;
            Vector3 ancho=new Vector3(-eje.z,0,eje.x)*1.10f;
            for(int i=-9;i<=9;i++)
            {
                Vector3 p=new Vector3(0,.049f,CruceDeTimes)+eje*(i*.87f);
                var franja=new List<Vector3>{p-eje*.23f-ancho,p+eje*.23f-ancho,
                    p+eje*.23f+ancho,p-eje*.23f+ancho};
                franja=Recortar(Recortar(franja,-1f),1f);
                for(int n=1;n+1<franja.Count;n++)
                    g.TrianguloHorizontal(C.Blanca,franja[0],franja[n],franja[n+1]);
            }

            List<Vector3> Recortar(List<Vector3> poligono,float lado)
            {
                const float limite=BordeSeptima-.045f;
                var puntos=new List<Vector3>(5);
                for(int n=0;n<poligono.Count;n++)
                {
                    Vector3 a=poligono[n],b=poligono[(n+1)%poligono.Count];
                    bool dentroA=a.x*lado<=limite,dentroB=b.x*lado<=limite;
                    if(dentroA) puntos.Add(a);
                    if(dentroA!=dentroB) puntos.Add(Vector3.LerpUnclamped(a,b,(limite*lado-a.x)/(b.x-a.x)));
                }
                return puntos;
            }
            foreach(var (x,z,t) in new[] {(8.09f,66.22f,"BROADWAY"),(-8.09f,78.4f,"7 AV"),
                (-8.34f,118.92f,"W 47 ST"),(8.46f,26.83f,"W 42 ST")})
            {
                g.Caja(C.AceroVerde,x,1.66f,z,.095f,3.27f,.10f);
                g.Caja(C.VerdeTaller,x,3.23f,z,1.59f,.265f,.121f);
                rotulo(t,new Vector3(x,3.232f,z-.067f),0,.147f);
            }
        }

        void RedSteps()
        {
            const float x=-11.41f,zInicial=123.6f;
            for(int i=0;i<14;i++)
            {
                float z=zInicial+i*.39f, alto=.131f+i*.244f;
                g.Caja(C.Rojo,x,(alto+.087f)*.5f,z,6.12f,alto-.087f,.404f);
                g.Caja(C.Oxido,x,alto+.014f,z-.173f,6.16f,.026f,.066f);
                if(i%3==0)
                for(int s=-1;s<=1;s+=2)
                    g.Caja(C.AceroClaro,x+s*3.07f,alto+.30f,z,.063f,.61f,.07f);
            }
            foreach(int s in new[] {-1,1})
                g.Barra(C.AceroClaro,new Vector3(x+s*3.07f,.71f,zInicial-.12f),
                    new Vector3(x+s*3.07f,3.93f,zInicial+5.13f),.063f,.068f);
            g.Caja(C.Carbon,x,1.64f,129.35f,6.34f,3.14f,1.32f);
            g.Caja(C.Vidrio,x,1.39f,130.04f,5.91f,1.71f,.14f);
            Placa(g,"TKTS",x,2.53f,128.61f,3.05f,.52f,C.Rojo);
            g.Caja(C.Rojo,x,2.53f,130.08f,3.05f,.52f,.14f);
            rotulo("TKTS",new Vector3(x,2.53f,130.162f),180,.26f);
            for(int i=0;i<15;i++)
            {
                int escalon=2+i/5*3;
                FiguraTimes(g,new Vector3(x+(i%5-2)*.91f,.143f+escalon*.244f,zInicial+escalon*.39f),
                    175f+i%3*13f,i+2,.84f+i%4*.03f,true);
            }
        }

        void Monumento()
        {
            const float x=-8.55f,z=100.25f;
            g.Caja(C.Piedra,x,.293f,z,1.98f,.41f,1.73f);
            g.Caja(C.Piedra,x,.86f,z,1.31f,.76f,1.12f);
            g.Caja(C.AceroVerde,x,1.52f,z,.61f,.63f,.38f);
            g.Barra(C.AceroVerde,new Vector3(x-.15f,1.22f,z),new Vector3(x-.19f,1.76f,z-.04f),.19f,.17f);
            g.Barra(C.AceroVerde,new Vector3(x+.16f,1.22f,z+.03f),new Vector3(x+.11f,1.76f,z+.02f),.19f,.18f);
            g.Prisma(C.AceroVerde,new Vector3(x,2.12f,z-.065f),.151f,.29f,8,.112f);
            g.Caja(C.AceroVerde,x,1.93f,z-.015f,.51f,.31f,.31f);
            g.Barra(C.AceroVerde,new Vector3(x+.27f,1.99f,z),new Vector3(x+.10f,1.69f,z+.19f),.124f,.14f);
            g.Caja(C.Piedra,x,.92f,z+.573f,.74f,.35f,.036f);
            rotulo("DUFFY SQUARE",new Vector3(x,.94f,z+.602f),180,.084f);
        }

        void Fachadas()
        {
            foreach(var (z,ancho,alto,tipo) in new[] {(8f,13.4f,30f,1),(32.4f,10.4f,50f,0),(47.0f,14f,61f,2),
                (61f,9.3f,43f,4),(86f,13.3f,60f,3),(100.2f,14.4f,69f,1),(124.3f,9.7f,41f,0),(141.0f,13.3f,34f,2)})
            for(int lado=-1;lado<=1;lado+=2)
            {
                bool bisel=lado*(CruceDeTimes-z)>0 && z>27f && z<133f;
                float x=lado*Mathf.Max(z<15||z>135?10.12f:10.45f,bisel?Mathf.Abs(Broadway(z))+5.84f:10.12f);
                Vector3 normal=new(-lado,0,bisel?-lado*.455f:0);
                if(z==124.3f && lado<0) x-=2.0f;
                EdificioTimes(g,new Vector3(x,0,z),normal.normalized,ancho,14.5f,alto+(lado>0?6f:0),tipo+(lado>0?3:0));
            }
        }

        void RelojYMarquesina()
        {
            // El reloj escalonado queda detrás de los anuncios, como remate de la silueta de la plaza.
            const float x=-17.32f,z=32.59f;
            g.Caja(C.Piedra,x,53.42f,z,5.75f,9.84f,5.31f);
            g.Caja(C.Piedra,x,58.57f,z,6.12f,.46f,5.53f);
            g.Caja(C.Estuco,x,60.87f,z,4.52f,4.28f,4.54f);
            g.Caja(C.Piedra,x,63.15f,z,4.83f,.36f,4.85f);
            g.Prisma(C.Oxido,new Vector3(x,64.68f,z),2.02f,2.52f,8,1.12f);
            g.Prisma(C.AceroVerde,new Vector3(x,66.20f,z),1.12f,.63f,8,.70f);
            g.Prisma(C.Piedra,new Vector3(x,66.75f,z),.38f,.79f,8,.28f);
            g.Barra(C.AceroClaro,new Vector3(x,66.75f,z),new Vector3(x,70.2f,z),.075f,.075f);
            foreach(float lado in new[] {-1f,1f})
            {
                float cara=z+lado*2.293f;
                Quaternion frente=Quaternion.Euler(90f,0,0);
                g.Prisma(C.Oxido,new Vector3(x,59.68f,cara),1.28f,.14f,24,1.25f,frente);
                g.Prisma(C.Carbon,new Vector3(x,59.68f,cara+lado*.084f),1.075f,.069f,24,1.06f,frente);
                for(int i=0;i<12;i++)
                {
                    float a=i*Mathf.PI/6;
                    g.Caja(C.Luz,x+Mathf.Sin(a)*.87f,59.68f+Mathf.Cos(a)*.87f,cara+lado*.132f,.085f,.124f,.033f);
                }
                g.Barra(C.AceroClaro,new Vector3(x,59.68f,cara+lado*.134f),
                    new Vector3(x-.40f,60.20f,cara+lado*.134f),.051f,.047f);
                g.Barra(C.AceroClaro,new Vector3(x,59.68f,cara+lado*.137f),
                    new Vector3(x+.63f,59.86f,cara+lado*.137f),.045f,.046f);
            }

            // Tres tramos forman una marquesina continua alrededor de la esquina de la plaza.
            Vector3[] arco={new(-10.68f,5.77f,91.55f),new(-9.43f,5.77f,94.47f),
                new(-11.25f,5.77f,96.71f),new(-14.63f,5.77f,97.63f)};
            foreach(Vector3 pie in new[] {arco[0],arco[3]})
            {
                g.Caja(C.Piedra,pie.x,.182f,pie.z,.82f,.185f,.82f);
                g.Barra(C.AceroTren,new Vector3(pie.x,.265f,pie.z),
                    pie-Vector3.up*1.86f,.254f,.25f);
            }
            g.Barra(C.AceroTren,arco[2]+Vector3.up*1.71f,new Vector3(-19.1f,7.77f,96.71f),.26f,.31f);
            for(int i=0;i<3;i++)
            {
                Vector3 p=arco[i],q=arco[i+1],centro=(p+q)*.5f;
                Vector3 normal=Vector3.Cross(q-p,Vector3.up).normalized;
                normal=-normal;
                g.Barra(C.AceroTren,p-normal*.30f,q-normal*.30f,.73f,4.28f);
                g.Barra(C.Crema,p+Vector3.up*2.20f,q+Vector3.up*2.20f,.24f,.13f);
                g.Barra(C.AceroClaro,p-Vector3.up*2.08f,q-Vector3.up*2.08f,.28f,.09f);
                Anuncio(g,centro+normal*.072f,Quaternion.LookRotation(-normal),
                    Vector3.Distance(p,q)+.024f,3.98f,1,null,.13f,
                    new Vector2((2-i)/3f,(3-i)/3f));
            }
        }

        void AutobusEnLaAcera()
        {
            const float x=-4.92f,z=103.64f;
            g.Caja(C.Carbon,x,.46f,z,2.21f,.54f,6.37f,true);
            g.Caja(C.Rojo,x,1.27f,z,2.19f,1.23f,6.29f,true);
            g.Caja(C.Amarillo,x,1.80f,z,2.23f,.16f,6.34f);
            g.Caja(C.Piedra,x,1.93f,z,2.17f,.17f,6.11f,true);
            g.Caja(C.Carbon,x,2.30f,z-2.67f,2.07f,.64f,.18f);
            foreach(float lado in new[] {-1f,1f})
            {
                float borde=x+lado*1.12f;
                g.Caja(C.AceroVerde,borde,2.65f,z,.075f,.071f,6.01f);
                g.Caja(C.AceroVerde,borde,2.22f,z,.063f,.097f,5.97f);
                for(int i=0;i<10;i++)
                {
                    g.Caja(C.AceroVerde,borde,2.40f,z+(i-4.5f)*.65f,.058f,.51f,.058f);
                    if(i>=2&&i<8)
                        g.Caja(C.Vidrio,borde,1.42f,z+(i-4.5f)*.65f,.072f,.49f,.549f);
                }
                foreach(float eje in new[] {-1.90f,1.91f})
                {
                    var giro=Quaternion.Euler(0,0,90);
                    g.Prisma(C.Carbon,new Vector3(borde,.40f,z+eje),.367f,.219f,12,-1,giro);
                    g.Prisma(C.AceroClaro,new Vector3(borde+lado*.123f,.40f,z+eje),.186f,.043f,10,-1,giro);
                }
                g.Caja(C.Luz,x+lado*.73f,.864f,z-3.159f,.30f,.164f,.088f);
                g.Caja(C.Rojo,x+lado*.79f,.849f,z+3.173f,.189f,.168f,.094f);
                rotulo("BROADWAY TOUR",new Vector3(borde+lado*.051f,1.011f,z),lado>0?270:90,.205f);
            }
            g.Caja(C.Vidrio,x,1.449f,z-3.158f,1.94f,.66f,.088f);
            g.Caja(C.AceroClaro,x,1.673f,z-3.22f,.054f,.32f,.043f);
            for(int i=0;i<8;i++)
            {
                float zz=z+(i-3.5f)*.65f;
                float sx=i%2==0?-.63f:.63f;
                g.Caja(C.Carbon,x+sx,2.48f,zz+.16f,.448f,.42f,.075f);
                g.Caja(C.AceroVerde,x+sx,2.47f,zz,.42f,.06f,.37f);
                FiguraTimes(g,new Vector3(x+sx,2.009f,zz),180,i,.71f,true);
            }
        }

        void TorreDelCruce()
        {
            Vector3 fachada=new(11.05f,0,45.10f);
            Vector3 a=new(6.91f,0,33.91f), b=new(16.68f,0,34.98f), d=new(14.98f,0,44.94f), e=new(7.87f,0,45.14f);
            Vector3 techo=Vector3.up*27.2f;
            g.Superficie(C.AceroTren,b,a,a+techo,b+techo);
            g.Superficie(C.AceroTren,d,b,b+techo,d+techo);
            g.Superficie(C.AceroTren,e,d,d+techo,e+techo);
            g.Superficie(C.AceroVerde,a,e,e+techo,a+techo);
            g.TrianguloHorizontal(C.AceroClaro,a+techo,b+techo,d+techo);
            g.TrianguloHorizontal(C.AceroClaro,a+techo,d+techo,e+techo);
            g.Caja(C.Vidrio,11.12f,36.03f,40.08f,6.14f,18.1f,7.83f);
            g.Caja(C.CristalClaro,11.28f,47.41f,39.58f,5.27f,5.01f,7.09f);
            g.Faceta(C.AceroClaro,new Vector3(8.67f,49.92f,43.04f),
                new Vector3(13.91f,49.92f,43.04f),new Vector3(8.67f,54.24f,43.04f));
            g.Faceta(C.AceroClaro,new Vector3(8.67f,54.24f,43.04f),
                new Vector3(13.91f,49.92f,43.04f),new Vector3(8.67f,49.92f,36.08f));
            g.Barra(C.AceroClaro,new Vector3(9.12f,50.02f,40.6f),new Vector3(9.12f,53.79f,40.6f),.125f,.13f);
            g.Prisma(C.CristalClaro,new Vector3(9.12f,53.95f,40.6f),.46f,.68f,10,.23f);
            for(int k=0;k<8;k++)
            {
                float y=4.05f+k*3.12f;
                string[] textos={"TIMES SQ","FREQUENCY","FLYING FREE","NYC LIVE","MIDNIGHT","ON STAGE","NEW YEAR","TIMES"};
                Anuncio(g,fachada+new Vector3(0,y,.04f),Quaternion.Euler(0,180,0),7.37f-(k>5?.62f:0),2.73f,
                    (k*3+1)%TintasTimes.Length,textos[k],.055f);
                if(k<6) Anuncio(g,new Vector3(7.28f,y,40.2f),Quaternion.LookRotation(new Vector3(1,0,-.085f)),6.49f,2.73f,
                    (k*3+2)%TintasTimes.Length,k%2==0?textos[k]:null,.085f);
            }
            for(int i=0;i<17;i++)
            {
                float y=28.28f+i*1.13f;
                g.Caja(C.AceroClaro,11.13f,y,44.02f,6.14f,.041f,.111f);
                g.Caja(C.AceroTren,8.01f,y,40.10f,.13f,.043f,7.84f);
            }
        }
    }

    void EdificioTimes(GeometriaCalle g,Vector3 p,Vector3 normal,float w,float fondo,float h,int tipo)
    {
        Quaternion giro=Quaternion.LookRotation(-normal);
        edificiosTimes.Add((p,Quaternion.Inverse(giro),w*.5f+.34f,fondo+.34f));
        Vector3 Pos(float x,float y,float z)=>p+giro*new Vector3(x,y,z);
        C fachada=tipo%4==0?C.Ladrillo:tipo%4==1?C.Vidrio:tipo%4==2?C.AceroTren:C.Piedra;
        C nervio=fachada==C.Vidrio?C.AceroVerde:C.Carbon;
        Caja(fachada,0,h*.36f,fondo*.5f,w,h*.72f,fondo);
        Caja(fachada,-.24f,h*.849f,fondo*.51f,w*.81f,h*.265f,fondo*.87f);
        Caja(C.Carbon,-.24f,h*.986f,fondo*.51f,w*.83f,.245f,fondo*.89f);
        Caja(C.AceroClaro,0,h*.722f,fondo*.50f,w+.24f,.128f,fondo+.14f);
        EscaparatesBroadway(g,p,giro,w,tipo);
        for(int piso=0;piso<21;piso++)
        {
            float y=4.19f+piso*2.93f;
            if(y>h*.963f) break;
            float ancho=y>h*.717f?w*.758f:w;
            float cara=y>h*.717f?fondo*.075f:0;
            Caja(nervio,0,y+.87f,cara-.035f,ancho,.058f,.077f);
            for(int i=0;i<5;i++)
            {
                if(y<17.5f && i>0 && i<4) continue;
                float x=(i-2)*ancho*.177f;
                bool encendida=(i*17+piso*13+tipo)%14==3;
                Caja(encendida?C.Luz:(i+piso+tipo)%7==0?C.CristalClaro:C.Vidrio,x,y,cara-.056f,ancho*.137f,1.53f,.101f);
                if(encendida&&y<24f) g.VentanaIluminada(Pos(x,y,cara-.111f),normal,ancho*.137f,1.53f);
            }
        }
        foreach(float costado in new[] {-1f,1f})
        {
            float borde=costado*(w*.5f+.031f);
            for(int nivel=0;nivel<19;nivel++)
            {
                float y=4.64f+nivel*3.04f;
                if(y>h*.716f) break;
                Caja(nervio,borde,y+.99f,fondo*.5f,.069f,.066f,fondo+.052f);
                for(int j=0;j<4;j++)
                {
                    if(y<16f&&j<3&&p.z>=26) continue;
                    float z=fondo*(.158f+j*.225f);
                    Caja((nivel+j+tipo)%8==0?C.Luz:(tipo%2==0?C.Vidrio:C.AceroTren),
                        borde,y,z,.092f,1.76f,2.08f);
                }
            }
        }
        for(int i=0;i<7;i++)
        {
            float x=(i-3)*w*.137f;
            Caja(nervio,x,h*.387f,-.104f,.072f,h*.661f,.12f);
            if(tipo%3==0) Caja(C.AceroClaro,x+h*.004f,h*.402f,-.181f,.062f,h*.69f,.057f);
        }
        string[] nombres={"STAGE DOOR","CABARET NYC","CITY LIGHTS","LATE SHOW","NEW YORK STORIES","NIGHT SHIFT",
            "VELVET","LIVE FROM NY","THE GOOD NIGHT","THEATRE WEEK","BROADWAY","RADIO CITY",
            "MIDNIGHT SHOW","ENCORE","JAZZ CLUB","BRIGHT LIGHTS","UP IN THE AIR","PLAYBILL","FLYING FREE",
            "NEW YORK","AFTER DARK","OPEN LATE","MATINEE","SATURDAY"};
        int manzana=p.z<15?0:p.z<38?1:p.z<51?2:p.z<70?3:p.z<92?4:p.z<115?5:p.z<134?6:7;
        int n=manzana+(p.x<0?0:8);
        Anuncio(g,Pos(0,7.84f,-.48f),giro,w*.92f,6.71f,(n+2)%8,nombres[n],.447f);
        Anuncio(g,Pos(-w*.26f,14.14f,-.40f),giro,w*.45f,5.42f,n%8,nombres[(n+4)%nombres.Length],.376f);
        Anuncio(g,Pos(w*.244f,14.13f,-.43f),giro,w*.46f,5.28f,(n+4)%8,null,.404f);
        if(h>42)
            Anuncio(g,Pos(tipo%2==0?0:w*.10f,23.1f,-.35f),giro,w*(.72f+tipo%3*.07f),7.45f,
                (n+6)%8,nombres[(n+2)%nombres.Length]);
        Anuncio(g,Pos(0,3.79f,-.82f),giro,w*.93f,1.03f,(n+1)%8,nombres[16+(manzana+(p.x<0?0:3))%8]);
        foreach(float costado in new[] {-1f,1f})
        {
            Quaternion esquina=Quaternion.LookRotation(giro*Vector3.left*costado);
            Vector3 frontal=esquina*Vector3.back;
            Vector3 esquinaPos=Pos(costado*w*.5f,8.61f,fondo*.32f)+frontal*.27f;
            Anuncio(g,esquinaPos,esquina,fondo*.58f,7.61f,(n+3)%8,costado<0?nombres[(n+1)%nombres.Length]:null,.22f);
            if(h>=41f)
                Anuncio(g,esquinaPos+Vector3.up*8.59f,esquina,fondo*.54f,8.61f,(n+5)%8,null,.22f);
        }

        void Caja(C color,float x,float y,float z,float ancho,float altura,float d) =>
            g.Barra(color,Pos(x,y,z-d*.5f),Pos(x,y,z+d*.5f),ancho,altura);
    }

    void Anuncio(GeometriaCalle g,Vector3 p,Quaternion giro,float w,float h,int estilo,string titulo,float pared=.39f,
        Vector2 segmento=default)
    {
        Vector3 frente=giro*Vector3.back;
        g.Barra(C.Carbon,p-frente*.44f,p-frente*.037f,w+.173f,h+.17f);
        g.Barra(C.AceroClaro,p+giro*new Vector3(-w*.51f,-h*.51f,-.041f),
            p+giro*new Vector3(w*.51f,-h*.51f,-.041f),.065f,.081f);
        float fase=Mathf.Repeat(p.z*.0641f+p.x*.719f+p.y*.0337f,1);
        panelesTimes.Add(new PanelTimes(p,giro,w,h,estilo,fase,segmento));
        if(titulo!=null && (h<1.6f || titulo=="TIMES SQ" || titulo=="NEW YEAR" || titulo=="TIMES"))
            rotulo(titulo,p+giro*new Vector3(0,-h*.065f,-.025f),giro.eulerAngles.y,Mathf.Min(h*.58f,w/(titulo.Length+1f)*1.48f));
        if(p.y>5f && p.y<10f && w>7.5f)
            luces.Pantalla(raiz,p+frente*.24f,frente,TintasTimes[estilo]);
        if(p.y<13.45f)
        {
            Vector3 u=giro*Vector3.right*Mathf.Min(w*.50f,4.7f);
            Vector3 centro=new(p.x,.115f,p.z);
            Vector3 a=centro+frente*.10f,b=centro+frente*(4.4f+h*.19f);
            reflejosTimes.Add(new QuadTimes(a-u,a+u,b+u*.88f,b-u*.88f,estilo));
            Vector3 c=p-frente*pared-Vector3.up*(h*.51f+.12f);
            reflejosTimes.Add(new QuadTimes(c-u,c+u,c+u*.72f-Vector3.up*1.81f,
                c-u*.72f-Vector3.up*1.81f,estilo));
        }
    }

    void MontarPantallasTimes()
    {
        Shader shader=Resources.Load<Shader>("PantallaTimes");
        if(!shader) return;
        Texture2D carteles=Resources.Load<Texture2D>("CartelesDeBroadway");
        Texture2D estrenos=Resources.Load<Texture2D>("CartelesDeBroadwayNoche");
        for(int estilo=0;estilo<TintasTimes.Length;estilo++)
        {
            var pantallas=new List<QuadTimes>();
            foreach(PanelTimes panel in panelesTimes)
            {
                if(panel.Estilo!=estilo) continue;
                Vector3 u=panel.Giro*Vector3.right*panel.W*.5f,v=Vector3.up*panel.H*.5f,p=panel.P;
                bool curvo=panel.Segmento.y>0;
                bool marquesina=panel.H<1.6f;
                bool icono=panel.P.x>6.8f&&panel.P.x<12.5f&&panel.P.z>39f&&panel.P.z<46f&&panel.H==2.73f;
                float modo=curvo?2:marquesina?1:icono?3:0;
                var datos=new Vector4(curvo?0:panel.Fase,panel.W/panel.H,modo,0);
                Vector2 segmento=curvo?panel.Segmento:Vector2.up;
                pantallas.Add(new QuadTimes(p-u-v,p+u-v,p+u+v,p-u+v,estilo,datos,segmento));
            }
            CrearGrupo(pantallas,"Paneles LED sincronizados",false,estilo);
            CrearGrupo(reflejosTimes.FindAll(q=>q.Estilo==estilo),"Luz de pantallas sobre la plaza",true,estilo);
        }

        void CrearGrupo(List<QuadTimes> quads,string nombre,bool luz,int estilo)
        {
            if(quads.Count==0) return;
            var vertices=new Vector3[quads.Count*4];
            var uv=new Vector2[vertices.Length];
            var datos=new List<Vector4>(vertices.Length);
            var indices=new int[quads.Count*6];
            for(int i=0;i<quads.Count;i++)
            {
                int j=i*4,k=i*6;
                QuadTimes q=quads[i];
                vertices[j]=q.A; vertices[j+1]=q.B; vertices[j+2]=q.C; vertices[j+3]=q.D;
                uv[j]=new Vector2(q.Segmento.x,0); uv[j+1]=new Vector2(q.Segmento.y,0);
                uv[j+2]=new Vector2(q.Segmento.y,1); uv[j+3]=new Vector2(q.Segmento.x,1);
                if(luz) {uv[j]=Vector2.zero; uv[j+1]=Vector2.right; uv[j+2]=Vector2.one; uv[j+3]=Vector2.up;}
                for(int n=0;n<4;n++) datos.Add(q.Video);
                indices[k]=j; indices[k+1]=j+1; indices[k+2]=j+2;
                indices[k+3]=j; indices[k+4]=j+2; indices[k+5]=j+3;
            }
            var malla=new Mesh {name=nombre,vertices=vertices,triangles=indices,uv=uv};
            malla.SetUVs(1,datos);
            malla.RecalculateBounds();
            malla.UploadMeshData(true);
            mallas.Add(malla);
            var nodo=ArteDelVuelo.Nodo(raiz,nombre,Vector3.zero);
            nodo.gameObject.AddComponent<MeshFilter>().sharedMesh=malla;
            Material material=new(shader){name=nombre,renderQueue=luz?2998:2994};
            material.SetColor("_Tinta",TintasTimes[estilo]);
            material.SetFloat("_Estilo",estilo);
            if(carteles) material.SetTexture("_Carteles",carteles);
            if(estrenos) material.SetTexture("_Estrenos",estrenos);
            material.SetFloat("_Proyeccion",luz?1f:0f);
            materialesDelDistrito.Add(material);
            materialEnMovimiento.Add(material);
            var renderer=nodo.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
    }
}
