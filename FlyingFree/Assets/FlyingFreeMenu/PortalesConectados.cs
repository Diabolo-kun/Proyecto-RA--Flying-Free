using System.Collections;
using UnityEngine;

public sealed class PortalesConectados : MonoBehaviour
{
    public const int CapaParque = 26;
    [SerializeField] Transform entrada;
    [SerializeField] Camera vistaMenu, vistaParque, vistaVideo;
    [SerializeField] Transform[] arcos;
    [SerializeField] MeshRenderer[] ventanas;
    [SerializeField] Transform avion;
    [SerializeField] JugadorParque360 jugador;
    [SerializeField] VisorFlyingFree360 visor;
    [SerializeField] MenuFlyingFree menu;
    [SerializeField] TextMesh avisoCartel;
    Camera previa;
    Skybox cieloPrevio;
    readonly RenderTexture[] imagenes=new RenderTexture[2], imagenesDerechas=new RenderTexture[2];
    readonly Material[] materialesVentana=new Material[2];
    bool estereo;
    int cruzando=-1;
    Vector3 inicioMenu, inicioJugador, ojosParque;
    Quaternion rotacionEntrada;

    public void Configurar(Transform raiz, Camera menuCam, Camera parqueCam, Camera videoCam, Transform[] portales,
        MeshRenderer[] interiores, Transform avionPapel, TextMesh aviso, MenuFlyingFree opciones)
    {
        entrada=raiz;
        vistaMenu=menuCam;
        vistaParque=parqueCam;
        vistaVideo=videoCam;
        arcos=portales;
        ventanas=interiores;
        avion=avionPapel;
        avisoCartel=aviso;
        jugador=parqueCam.GetComponentInParent<JugadorParque360>(true);
        visor=videoCam.GetComponent<VisorFlyingFree360>();
        menu=opciones;
    }

    void Start()
    {
        inicioMenu=entrada.position;
        inicioJugador=jugador.transform.position;
        ojosParque=vistaParque.transform.position;
        rotacionEntrada=vistaParque.transform.rotation;
        var objeto=new GameObject("Cámara interior del portal",typeof(Camera),typeof(Skybox));
        objeto.transform.SetParent(transform,false);
        previa=objeto.GetComponent<Camera>();
        cieloPrevio=objeto.GetComponent<Skybox>();
        previa.enabled=false;
        previa.stereoTargetEye=StereoTargetEyeMask.None;
    }

    void LateUpdate()
    {
        if(!vistaMenu.enabled || !previa || cruzando>=0) return;
        PrepararVista(0);
        if(visor.Fondo) PrepararVista(1);
    }

    public void Entrar(int indice)
    {
        cruzando=indice;
        StartCoroutine(Atravesar(indice));
    }

    IEnumerator Atravesar(int indice)
    {
        avisoCartel.text="";
        if (indice==1)
        {
            float hasta=Time.unscaledTime+9f;
            while (!visor.ListoParaEntrar && !visor.Fallido && Time.unscaledTime<hasta)
            {
                avisoCartel.text="Preparando el vídeo…";
                yield return null;
            }
            if (!visor.ListoParaEntrar)
            {
                avisoCartel.text="Vídeo temporalmente no disponible";
                cruzando=-1;
                menu.Reactivar();
                yield break;
            }
            avisoCartel.text="";
        }
        var portal=arcos[indice];
        Vector3 origen=entrada.position;
        var diferencia=vistaMenu.transform.position-origen;
        Vector3 destino=new Vector3(portal.position.x-Mathf.Clamp(diferencia.x,-.4f,.4f),origen.y,portal.position.z+.12f);
        Vector3 lanzamiento=vistaMenu.transform.TransformPoint(new Vector3(.25f,-.33f,.69f));
        Vector3 mano=vistaMenu.transform.TransformPoint(new Vector3(.26f,-.37f,.40f));
        Vector3 finalAvion=portal.TransformPoint(new Vector3(0,-.14f,.53f));
        Vector3 subida=new Vector3(lanzamiento.x,lanzamiento.y+.49f,lanzamiento.z+1.33f);
        Vector3 vuelo=new Vector3(finalAvion.x,finalAvion.y+.12f,finalAvion.z-1.46f);
        PrepararVista(indice);
        avion.gameObject.SetActive(true);

        const float duracion=2.62f;
        float reloj=0;
        bool escritorio=!vistaMenu.GetComponent<VistaQuest>().Activa;
        Quaternion miradaInicial=vistaMenu.transform.localRotation;
        do
        {
            float p=Mathf.Clamp01(reloj/duracion);
            float cuerpo=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.10f,.98f,p));
            float lateral=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.81f,p));
            entrada.position=new Vector3(Mathf.Lerp(origen.x,destino.x,lateral),origen.y,Mathf.Lerp(origen.z,destino.z,cuerpo));
            if (escritorio)
            {
                var rumbo=Quaternion.Euler(0,Mathf.Sign(portal.position.x)*9f*Mathf.Sin(p*Mathf.PI),0);
                vistaMenu.transform.localRotation=Quaternion.Slerp(miradaInicial,rumbo,Mathf.SmoothStep(0,1,p*2.5f));
            }
            float t=Mathf.Clamp01((reloj-.12f)/1.66f);
            Vector3 punto=Curva(lanzamiento,subida,vuelo,finalAvion,t);
            Vector3 frente=Curva(lanzamiento,subida,vuelo,finalAvion,t+.012f)-punto;
            if (reloj<.12f) punto=Vector3.Lerp(mano,lanzamiento,Mathf.SmoothStep(0,1,reloj/.12f));
            avion.SetPositionAndRotation(punto,Quaternion.LookRotation(frente)*
                Quaternion.Euler(0,0,Mathf.Sin(t*Mathf.PI*2)*27f*(1-t)));
            if (t>=1) avion.gameObject.SetActive(false);

            DibujarInterior(indice);
            if (vistaMenu.transform.position.z>=portal.position.z-.15f && cuerpo>.9f) break;
            if (reloj>=duracion+.08f) break;
            yield return null;
            reloj+=Mathf.Min(Time.unscaledDeltaTime,.06f);
        } while (true);

        Pose salida=Destino(indice);
        ventanas[indice].enabled=false;
        avion.gameObject.SetActive(false);
        Habilitar(vistaMenu,false);
        if (indice==0)
        {
            jugador.transform.position=inicioJugador;
            jugador.gameObject.SetActive(true);
            jugador.EntrarPorPortal(salida.position,salida.rotation,Regresar);
            Habilitar(vistaParque,true);
        }
        else
        {
            visor.EntrarPorPortal(salida.rotation,Regresar);
            Habilitar(vistaVideo,true);
        }
    }

    static Vector3 Curva(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t)
    {
        float u=1-t;
        return u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
    }

    Pose Destino(int indice)
    {
        var ojos=vistaMenu.transform;
        if (indice==1) return new Pose(Vector3.zero,ojos.rotation);
        var portal=arcos[0];
        Vector3 relativo=portal.InverseTransformPoint(ojos.position);
        Vector3 posicion=ojosParque+rotacionEntrada*new Vector3(relativo.x,ojos.position.y-1.62f,relativo.z);
        return new Pose(posicion,rotacionEntrada*Quaternion.Inverse(portal.rotation)*ojos.rotation);
    }

    void PrepararVista(int indice)
    {
        estereo=vistaMenu.stereoEnabled && vistaMenu.GetComponent<VistaQuest>().Activa;
        if (!imagenes[indice])
        {
            int alto=Mathf.Clamp(Mathf.CeilToInt(1536f/Mathf.Max(.7f,vistaMenu.aspect)),720,1536);
            imagenes[indice]=new RenderTexture(1536,alto,24) {name="Destino del portal "+indice,filterMode=FilterMode.Bilinear};
            imagenes[indice].Create();
            materialesVentana[indice]=new Material(ventanas[indice].sharedMaterial);
            materialesVentana[indice].mainTexture=imagenes[indice];
        }
        if (estereo && !imagenesDerechas[indice])
        {
            imagenesDerechas[indice]=new RenderTexture(imagenes[indice].width,imagenes[indice].height,24) {name="Destino del portal · ojo derecho "+indice,filterMode=FilterMode.Bilinear};
            imagenesDerechas[indice].Create();
            materialesVentana[indice].SetTexture("_VistaDerecha",imagenesDerechas[indice]);
        }
        previa.aspect=vistaMenu.aspect;
        previa.fieldOfView=vistaMenu.fieldOfView;
        previa.nearClipPlane=vistaMenu.nearClipPlane;
        previa.farClipPlane=vistaParque.farClipPlane;
        previa.cullingMask=indice==0 ? 1<<CapaParque : 0;
        previa.backgroundColor=vistaParque.backgroundColor;
        previa.clearFlags=indice==0 ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
        cieloPrevio.material=indice==1 ? visor.Fondo : null;
        ventanas[indice].sharedMaterial=materialesVentana[indice];
        DibujarInterior(indice);
        arcos[indice].Find("Destino").GetComponent<Renderer>().enabled=false;
        ventanas[indice].enabled=true;
    }

    void DibujarInterior(int indice)
    {
        Pose pose=Destino(indice);
        if (estereo)
        {
            DibujarOjo(pose,Camera.StereoscopicEye.Left,imagenes[indice]);
            DibujarOjo(pose,Camera.StereoscopicEye.Right,imagenesDerechas[indice]);
            return;
        }
        previa.transform.SetPositionAndRotation(pose.position,pose.rotation);
        previa.targetTexture=imagenes[indice];
        previa.projectionMatrix=vistaMenu.projectionMatrix;
        previa.Render();
    }

    void DibujarOjo(Pose pose, Camera.StereoscopicEye ojo, RenderTexture textura)
    {
        Matrix4x4 espacio=vistaMenu.GetStereoViewMatrix(ojo).inverse;
        var cabeza=vistaMenu.transform;
        Quaternion desplazamiento=pose.rotation*Quaternion.Inverse(cabeza.rotation);
        Vector3 posicion=pose.position;
        var orientacion=pose.rotation;
        Vector3 separacion=(Vector3)espacio.GetColumn(3)-cabeza.position;
        if(separacion.sqrMagnitude<.04f)
        {
            posicion+=desplazamiento*separacion;
            orientacion=desplazamiento*Quaternion.LookRotation(-espacio.GetColumn(2),espacio.GetColumn(1));
        }
        previa.transform.SetPositionAndRotation(posicion,orientacion);
        previa.targetTexture=textura;
        previa.projectionMatrix=vistaMenu.GetStereoProjectionMatrix(ojo);
        previa.Render();
    }

    void Regresar()
    {
        cruzando=-1;
        foreach(var arco in arcos) arco.Find("Destino").GetComponent<Renderer>().enabled=true;
        Habilitar(vistaVideo,false);
        Habilitar(vistaParque,false);
        jugador.gameObject.SetActive(false);
        entrada.position=inicioMenu;
        vistaMenu.GetComponent<VistaQuest>().Colocar(new Vector3(0,1.62f,0),Quaternion.identity);
        Habilitar(vistaMenu,true);
        menu.Reactivar();
    }

    static void Habilitar(Camera camara, bool activa)
    {
        camara.enabled=activa;
        camara.GetComponent<AudioListener>().enabled=activa;
    }

    void OnDestroy()
    {
        for(int i=0;i<imagenes.Length;i++)
        {
            if (imagenes[i]) {imagenes[i].Release(); Destroy(imagenes[i]);}
            if (imagenesDerechas[i]) {imagenesDerechas[i].Release(); Destroy(imagenesDerechas[i]);}
            if (materialesVentana[i]) Destroy(materialesVentana[i]);
        }
    }
}
