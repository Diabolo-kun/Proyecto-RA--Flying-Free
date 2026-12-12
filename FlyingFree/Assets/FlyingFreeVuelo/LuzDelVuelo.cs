using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

internal sealed class LuzDelVuelo
{
    const int Ancho=2048, Alto=256;
    internal static readonly Color Bruma=new Color(.79f,.69f,.59f);
    readonly Material cielo, anterior;
    readonly Texture2D edificios, nubes;
    readonly Light sol;
    internal const float DuracionDelDia=150f;
    static readonly Color CieloDiurno=new(.60f,.70f,.80f);
    static readonly Color CieloNocturno=new(.32f,.42f,.66f);
    internal float Noche {get; private set;}

    internal LuzDelVuelo(Camera camara)
    {
        anterior=RenderSettings.skybox;
        cielo=new Material(Resources.Load<Shader>("CieloDeVuelo")) {name="Cielo y skyline de Flying Free"};
        edificios=CrearTextura("Skyline fijo",DibujarCiudad);
        nubes=CrearTextura("Nubes de la ciudad",DibujarNubes);
        var foco=GameObject.Find("Sol_Calido");
        if(foco) sol=foco.GetComponent<Light>();
        cielo.SetTexture("_Ciudad",edificios);
        cielo.SetTexture("_Nubes",nubes);
        RenderSettings.skybox=cielo;
        RenderSettings.ambientMode=AmbientMode.Trilight;
        camara.clearFlags=CameraClearFlags.Skybox;
        camara.backgroundColor=Bruma;
        ActualizarAmbiente(0,0);
    }

    internal void ActualizarAmbiente(float tiempo,float tiempoDeVuelo)
    {
        float hora=Mathf.Repeat(tiempoDeVuelo,DuracionDelDia);
        float Suave(float desde,float hasta)=>Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(desde,hasta,hora));
        Noche=Suave(61f,99f)*(1f-Suave(116f,150f));
        float rosa=Suave(53f,77f)*(1f-Suave(87f,110f));
        float amanecer=Mathf.Max(1f-Suave(0f,34f),Suave(121f,150f));
        float ocre=Mathf.Max(amanecer,rosa*.87f)*(1f-Noche*.70f);
        float inclinacion=Mathf.Lerp(18f,46f,1f-Mathf.Max(rosa,amanecer*.48f));
        float azimut=147f+Mathf.Sin(hora/DuracionDelDia*Mathf.PI*2f)*68f+Noche*88f;
        Quaternion rumbo=Quaternion.Euler(inclinacion,azimut,0);
        cielo.SetFloat("_Ambiente",tiempo);
        cielo.SetFloat("_Noche",Noche);
        cielo.SetFloat("_Crepusculo",ocre);
        cielo.SetFloat("_Rosa",rosa);
        cielo.SetVector("_Sol",-(rumbo*Vector3.forward));
        if(sol)
        {
            sol.transform.rotation=rumbo;
            Color calido=Color.Lerp(new Color(1f,.72f,.45f),new Color(1f,.61f,.54f),rosa);
            sol.color=Color.Lerp(Color.Lerp(new Color(1f,.91f,.77f),calido,ocre),
                new Color(.56f,.67f,1f),Noche);
            sol.intensity=Mathf.Lerp(1.02f,.36f,Noche);
            sol.shadowStrength=Mathf.Lerp(.82f,.40f,Noche);
        }

        Color rosaBruma=Color.Lerp(Bruma,new Color(.83f,.54f,.56f),rosa*.9f);
        RenderSettings.ambientSkyColor=Color.Lerp(Color.Lerp(CieloDiurno,new Color(.68f,.57f,.69f),rosa*.45f),CieloNocturno,Noche);
        RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.49f,.47f,.44f),new Color(.23f,.29f,.42f),Noche);
        RenderSettings.ambientGroundColor=Color.Lerp(new Color(.35f,.31f,.29f),new Color(.19f,.22f,.33f),Noche);
        RenderSettings.fogColor=Color.Lerp(Color.Lerp(new Color(.72f,.80f,.85f),rosaBruma,ocre),new Color(.08f,.13f,.23f),Noche);
        Shader.SetGlobalFloat("_NocheUrbana",Noche);
        Shader.SetGlobalColor("_BrumaUrbana",RenderSettings.fogColor);
    }

    internal void ActualizarCosta(double z) => cielo.SetFloat("_Costa",CiudadSinFin.VistaCostera(z));

    internal void Desvincular()
    {
        RenderSettings.skybox=anterior;
        Shader.SetGlobalFloat("_NocheUrbana",0);
        Object.Destroy(edificios);
        Object.Destroy(nubes);
        Object.Destroy(cielo);
    }

    static Texture2D CrearTextura(string nombre,Action<Color32[]> pintar)
    {
        var pixeles=new Color32[Ancho*Alto];
        pintar(pixeles);
        var textura=new Texture2D(Ancho,Alto,TextureFormat.RGBA32,false)
        {
            name=nombre, wrapModeU=TextureWrapMode.Repeat, wrapModeV=TextureWrapMode.Clamp,
            filterMode=FilterMode.Bilinear
        };
        textura.SetPixels32(pixeles);
        textura.Apply(false,true);
        return textura;
    }

    static void DibujarCiudad(Color32[] imagen)
    {
        var azar=new System.Random(814);
        for(int capa=0;capa<3;capa++)
        {
            Color32[] bases={new Color32(185,157,151,255),new Color32(153,138,143,255),new Color32(116,124,134,255)};
            for(int x=-18;x<Ancho+18;)
            {
                int w=azar.Next(12,46);
                int y=azar.Next(40,79)-capa*5;
                if(capa==1 && azar.NextDouble()<.19) y+=azar.Next(19,38);
                if(capa==0 && azar.NextDouble()<.23) y+=azar.Next(9,43);
                Torre(imagen,x,w,y,bases[capa],azar.Next(3),capa<2);
                x+=w-azar.Next(2,7);
            }
            if(capa==1)
            {
                Torre(imagen,1114,31,118,new Color32(139,134,143,255),0,true);
                Torre(imagen,753,41,108,new Color32(145,137,142,255),1,true);
                Torre(imagen,1332,27,105,new Color32(151,133,141,255),0,true);
                Torre(imagen,246,30,112,new Color32(151,138,147,255),0,true);
            }
        }
    }

    static void Torre(Color32[] imagen,int x,int w,int y,Color32 tono,int tipo,bool ventanas)
    {
        Rectangulo(imagen,x,0,w,y,tono);
        Color32 lateral=Mezcla(tono,.91f);
        Rectangulo(imagen,x+w*3/4,0,w-w*3/4,y,lateral);
        int corona=tipo==0?Mathf.Max(6,w/3):tipo==1?4:2;
        Rectangulo(imagen,x+w/6,y,2*w/3,corona,tono);
        if(tipo==0)
        {
            Rectangulo(imagen,x+w/3,y+corona,w/3,corona*2/3,lateral);
            Rectangulo(imagen,x+w/2,y+corona+corona*2/3,1,corona*2,tono);
        }
        if(!ventanas) return;
        Color32 detalle=Mezcla(tono,.85f);
        for(int dx=3;dx<w-3;dx+=5)
        for(int dy=18;dy<y-5;dy+=7)
            Rectangulo(imagen,x+dx,dy,2,2,detalle);
    }

    static Color32 Mezcla(Color32 c,float intensidad) =>
        new Color32((byte)(c.r*intensidad),(byte)(c.g*intensidad),(byte)(c.b*intensidad),c.a);

    static void Rectangulo(Color32[] imagen,int x,int y,int w,int h,Color32 color)
    {
        for(int ddy=y;ddy<y+h;ddy++)
        for(int ddx=x;ddx<x+w;ddx++)
            imagen[ddy*Ancho+((ddx+Ancho)%Ancho)]=color;
    }

    static void DibujarNubes(Color32[] imagen)
    {
        Array.Fill(imagen,new Color32(221,216,207,0));
        var azar=new System.Random(317);
        for(int i=0;i<24;i++)
        {
            int x=i*86+azar.Next(-25,32), y=azar.Next(109,214), radio=azar.Next(12,31);
            for (int l=0;l<3;l++)
            {
                float xx=x+(l-1)*radio*.51f, yy=y+(l==1?3f:-2f)+azar.Next(-3,4);
                float rx=radio*(.52f+(float)azar.NextDouble()*.32f), ry=rx*azar.Next(32,61)/100f;
                const int lados=13;
                var puntos=new Vector2[lados];
                for(int k=0;k<lados;k++)
                {
                    float angulo=k*2f*Mathf.PI/lados;
                    float r=azar.Next(79,106)*.01f;
                    puntos[k]=new Vector2(xx+Mathf.Cos(angulo)*rx*r,yy+Mathf.Sin(angulo)*ry*r);
                }
                for(int k=0;k<lados;k++) Faceta(new Vector2(xx,yy),puntos[k],puntos[(k+1)%lados],k);
            }
        }

        void Faceta(Vector2 a,Vector2 b,Vector2 c,int k)
        {
            int izq=Mathf.FloorToInt(Mathf.Min(a.x,b.x,c.x)), der=Mathf.CeilToInt(Mathf.Max(a.x,b.x,c.x));
            int abajo=Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.y,b.y,c.y)),0,Alto-1);
            int arriba=Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.y,b.y,c.y)),0,Alto-1);
            float luz=Mathf.Clamp01(.48f+.48f*Mathf.Sin((k+.5f)*2f*Mathf.PI/13f)+.10f*azar.Next(-1,2));
            var color=new Color32((byte)Mathf.Lerp(207,249,luz),(byte)Mathf.Lerp(200,241,luz),
                (byte)Mathf.Lerp(196,228,luz),178);
            for(int x=izq;x<=der;x++) for(int y=abajo;y<=arriba;y++)
            {
                Vector2 p=new Vector2(x+.5f,y+.5f);
                if(Cruz(b-a,p-a)<0 || Cruz(c-b,p-b)<0 || Cruz(a-c,p-c)<0) continue;
                imagen[y*Ancho+(x+Ancho)%Ancho]=color;
            }
        }

        static float Cruz(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
    }
}
