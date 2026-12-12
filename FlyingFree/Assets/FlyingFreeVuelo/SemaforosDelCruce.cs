using UnityEngine;

internal sealed class SemaforosDelCruce
{
    readonly Transform raiz;
    readonly MeshRenderer[] luces = new MeshRenderer[12];
    readonly MeshRenderer[,] laterales = new MeshRenderer[2,3];
    readonly Material rojo, verde, apagado, amarillo;
    int cruceAnterior=-1;
    int faseAnterior=-1;

    internal SemaforosDelCruce(Transform padre,Material rojo,Material verde,Material apagado,Material amarillo,
        Vector2 postesIzq,Vector2 postesDer,bool cruceEnT)
    {
        this.rojo=rojo; this.verde=verde; this.apagado=apagado; this.amarillo=amarillo;
        raiz=ArteDelVuelo.Nodo(padre,"Semáforos de la avenida",Vector3.zero);
        for(int i=0;i<2;i++)
        {
            float lado=i==0?-1f:1f;
            Vector2 poste=i==0?postesIzq:postesDer;
            float x=poste.x,z=poste.y;
            for(int k=0;k<2;k++)
            {
                float centro=x-lado*(cruceEnT?.48f+k*.89f:1.12f+k*2.22f);
                for(int nivel=0;nivel<3;nivel++)
                    luces[i*6+k*3+nivel]=Lente(new Vector3(centro,5.21f-nivel*.23f,z-.232f),
                        new Vector3(.119f,.119f,.032f));
            }
            float caraLateral=x+lado*.168f;
            Pieza("Señal transversal",new Vector3(x,4.71f,z),
                new Vector3(.28f,.76f,.24f),amarillo);
            Pieza("Visera de señal transversal",new Vector3(x+lado*.143f,4.71f,z),
                new Vector3(.044f,.672f,.204f),apagado);
            for(int k=0;k<3;k++)
                laterales[i,k]=Lente(new Vector3(caraLateral,4.94f-k*.23f,z),
                    new Vector3(.028f,.105f,.105f));
        }
        Actualizar(false,false,false);
    }

    MeshRenderer Lente(Vector3 p,Vector3 size)
    {
        var nodo=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Object.Destroy(nodo.GetComponent<Collider>());
        nodo.name="Lente del semáforo";
        nodo.transform.SetParent(raiz,false);
        nodo.transform.localPosition=p;
        nodo.transform.localScale=size;
        return nodo.GetComponent<MeshRenderer>();
    }

    MeshRenderer Pieza(string nombre,Vector3 p,Vector3 tam,Material material)
    {
        var nodo=GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(nodo.GetComponent<Collider>());
        nodo.name=nombre;
        nodo.transform.SetParent(raiz,false);
        nodo.transform.localPosition=p;
        nodo.transform.localScale=tam;
        var renderer=nodo.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        return renderer;
    }

    internal void Actualizar(bool paso,bool aviso,bool cruzanVehiculos)
    {
        int fase=paso||cruzanVehiculos?0:aviso?1:2;
        int transversal=cruzanVehiculos?2:0;
        if(faseAnterior==fase&&cruceAnterior==transversal) return;
        faseAnterior=fase;
        cruceAnterior=transversal;
        for(int i=0;i<luces.Length;i+=3)
        {
            luces[i].sharedMaterial=fase==0?rojo:apagado;
            luces[i+1].sharedMaterial=fase==1?amarillo:apagado;
            luces[i+2].sharedMaterial=fase==2?verde:apagado;
        }
        for(int i=0;i<2;i++)
        {
            laterales[i,0].sharedMaterial=transversal==0?rojo:apagado;
            laterales[i,1].sharedMaterial=apagado;
            laterales[i,2].sharedMaterial=transversal==2?verde:apagado;
        }
    }
}


internal sealed class SemaforoPeatonal
{
    readonly MeshRenderer[] caras=new MeshRenderer[2];
    readonly MeshRenderer[] pilotos=new MeshRenderer[6];
    static readonly MaterialPropertyBlock colorPiloto=new();
    static readonly int ColorLed=Shader.PropertyToID("_Color"), TexturaLed=Shader.PropertyToID("_MainTex");
    readonly Material rojo, verde;
    bool? estado;

    internal SemaforoPeatonal(Transform padre,Vector3 primero,Vector3 segundo,
        Material rojo,Material verde,Material hierro)
    {
        this.rojo=rojo;
        this.verde=verde;
        Transform raiz=ArteDelVuelo.Nodo(padre,"Semáforo del paso de cebra",(primero+segundo)*.5f);
        for(int i=0;i<2;i++)
        {
            Vector3 punto=(i==0?primero:segundo)-raiz.localPosition;
            var poste=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(poste.GetComponent<Collider>());
            poste.name="Poste peatonal";
            poste.transform.SetParent(raiz,false);
            poste.transform.localPosition=punto+Vector3.up*1.12f;
            poste.transform.localScale=new Vector3(.093f,2.24f,.093f);
            poste.GetComponent<MeshRenderer>().sharedMaterial=hierro;
            var caja=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(caja.GetComponent<Collider>());
            caja.name="Caja de señal peatonal";
            caja.transform.SetParent(raiz,false);
            Vector3 frente=Vector3.ProjectOnPlane((segundo-primero)*(i==0?1f:-1f),Vector3.up).normalized;
            Quaternion orientacion=Quaternion.LookRotation(frente);
            Vector3 centro=punto+Vector3.up*2.35f;
            caja.transform.SetLocalPositionAndRotation(centro,orientacion);
            caja.transform.localScale=new Vector3(.44f,.53f,.24f);
            caja.GetComponent<MeshRenderer>().sharedMaterial=hierro;
            caras[i]=Poner("Pantalla hacia el cruce",centro+frente*.123f,frente,new(.328f,.38f));

            // Un indicador estrecho en los cantos deja leer el estado desde el avión, sin duplicar la señal.
            for(int j=0;j<3;j++)
            {
                Vector3 fuera=orientacion*Vector3.right*(j==0?-1f:1f);
                if(j==2) fuera=-frente;
                float profundidad=j==2?.123f:.224f;
                Vector3 posicion=centro+fuera*profundidad-Vector3.up*.181f;
                pilotos[i*3+j]=Poner("Indicador lateral del estado",posicion,fuera,new(j==2?.23f:.127f,.043f));
            }

            MeshRenderer Poner(string nombre,Vector3 posicion,Vector3 fuera,Vector2 tamaño)
            {
                var m=ArteDelVuelo.Cartela(raiz,nombre,posicion,tamaño,rojo);
                m.transform.localRotation=Quaternion.LookRotation(-fuera);
                return m;
            }
        }
        Mostrar(false);
    }

    internal void Mostrar(bool paso)
    {
        if(estado==paso) return;
        estado=paso;
        foreach(var cara in caras) cara.sharedMaterial=paso?verde:rojo;
        colorPiloto.SetTexture(TexturaLed,Texture2D.whiteTexture);
        colorPiloto.SetColor(ColorLed,paso?new Color(.31f,1f,.57f):new Color(1f,.31f,.105f));
        foreach(var piloto in pilotos) piloto.SetPropertyBlock(colorPiloto);
    }

    internal static Material MaterialDePaso(ArteDelVuelo arte,bool caminar,out Texture2D textura)
    {
        const int tam=80;
        var pixels=new Color32[tam*tam];
        var apagado=new Color32(14,24,27,255);
        var encendido=caminar?new Color32(117,255,177,255):new Color32(255,111,57,255);
        for(int y=0;y<tam;y++)
        for(int x=0;x<tam;x++)
        {
            Vector2 p=new((x+.5f)*32/tam,(y+.5f)*32/tam);
            float borde=caminar?
                Mathf.Min((p-new Vector2(18,25)).magnitude-2.52f,
                    Linea(17,21,14,13,1.9f),Linea(16,21,10,15,1.15f),Linea(17,20,23,17,1.30f),
                    Linea(14,13,8,4,1.37f),Linea(15,13,22,6,1.41f)):
                Mathf.Min(Linea(16.7f,7.40f,17.1f,16.0f,5.25f),Linea(8.7f,15.2f,13.55f,9.3f,1.75f),
                    Linea(12.05f,15.1f,12.05f,24.45f,1.31f),Linea(15.65f,15.1f,15.65f,27.15f,1.32f),
                    Linea(19.25f,15.1f,19.25f,25.85f,1.32f),Linea(22.65f,14.4f,22.65f,22.00f,1.25f));
            pixels[y*tam+x]=Color32.Lerp(apagado,encendido,Mathf.Clamp01(.5f-borde/.5f));

            float Linea(float ax,float ay,float bx,float by,float radio)
            {
                Vector2 a=new(ax,ay), d=new(bx-ax,by-ay);
                float t=Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);
                return (p-a-d*t).magnitude-radio;
            }
        }
        textura=new Texture2D(tam,tam,TextureFormat.RGBA32,false) {
            name=caminar?"Silueta en marcha":"Mano de espera", wrapMode=TextureWrapMode.Clamp };
        textura.SetPixels32(pixels);
        textura.Apply(false,true);
        return arte.Plano(Color.white,textura);
    }
}
