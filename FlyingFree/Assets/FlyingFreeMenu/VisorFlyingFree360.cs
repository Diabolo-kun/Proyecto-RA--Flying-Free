using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using System;

[RequireComponent(typeof(VideoPlayer),typeof(Camera),typeof(AudioSource))]
[RequireComponent(typeof(VistaQuest))]
public sealed class VisorFlyingFree360 : MonoBehaviour
{
    public const string Nombre = "Visor_360";
    [SerializeField] Material panorama;
    [SerializeField] string archivo="FlyingFree_360_Plegado_7K.mp4";
    [SerializeField] bool integrado;
    VideoPlayer video;
    RenderTexture fotograma, fotogramaInicial;
    Material cielo, cieloInicial;
    bool preparado, terminado, saliendo;
    float yaw, pitch;
    float mensajeHasta;
    string error;
    GUIStyle texto;
    VistaQuest quest;
    PanelFlyingFree panel;
    bool dentro, primerFotograma;
    Action regresar;
    float marcaYaw;
    bool reiniciando;

    public Material Fondo => primerFotograma ? cieloInicial : null;
    public bool ListoParaEntrar => primerFotograma && !reiniciando;
    public bool Fallido => error!=null;

    public void Configurar(Material material,bool dentroDelMenu=false)
    {
        panorama=material;
        integrado=dentroDelMenu;
    }

    void Start()
    {
        quest=GetComponent<VistaQuest>();
        panel=new PanelFlyingFree(transform,PanelFlyingFree.CapaVisor);
        Cursor.lockState=CursorLockMode.None;
        Cursor.visible=true;
        cielo=new Material(panorama);
        fotograma=new RenderTexture(7168,3584,0,RenderTextureFormat.ARGB32)
        {
            filterMode=FilterMode.Bilinear,
            wrapModeU=TextureWrapMode.Repeat,
            wrapModeV=TextureWrapMode.Clamp
        };
        fotograma.Create();
        cielo.mainTexture=fotograma;
        fotogramaInicial=new RenderTexture(fotograma.descriptor)
        {
            name="Primer fotograma del vídeo 360°",
            filterMode=FilterMode.Bilinear,
            wrapModeU=TextureWrapMode.Repeat,
            wrapModeV=TextureWrapMode.Clamp
        };
        fotogramaInicial.Create();
        cieloInicial=new Material(panorama);
        cieloInicial.mainTexture=fotogramaInicial;
        var cam=GetComponent<Camera>();
        cam.clearFlags=CameraClearFlags.Skybox;
        cam.cullingMask|=1<<PanelFlyingFree.CapaVisor;
        gameObject.AddComponent<Skybox>().material=cielo;
        dentro=!integrado;

        video=GetComponent<VideoPlayer>();
        video.source=VideoSource.Url;
        video.url=Application.streamingAssetsPath.TrimEnd('/','\\')+"/"+archivo;
        video.renderMode=VideoRenderMode.RenderTexture;
        video.targetTexture=fotograma;
        video.audioOutputMode=VideoAudioOutputMode.AudioSource;
        video.controlledAudioTrackCount=1;
        video.EnableAudioTrack(0,true);
        video.SetTargetAudioSource(0,GetComponent<AudioSource>());
        GetComponent<AudioSource>().mute=integrado;
        video.prepareCompleted+=Listo;
        video.loopPointReached+=Fin;
        video.errorReceived+=Error;
        video.Prepare();
    }

    void Listo(VideoPlayer p)
    {
        preparado=true;
        mensajeHasta=Time.unscaledTime+4.5f;
        p.Play();
    }
    void Fin(VideoPlayer p) => terminado=true;
    void Error(VideoPlayer p,string mensaje)
    {
        error="No se ha podido abrir el vídeo.";
        Debug.LogError(mensaje,this);
    }

    void Update()
    {
        if (!dentro)
        {
            if (preparado && video.frame>=0 && (!primerFotograma || reiniciando))
            {
                video.Pause();
                if(!primerFotograma) Graphics.Blit(fotograma,fotogramaInicial);
                primerFotograma=true;
                reiniciando=false;
            }
            return;
        }
        if (!primerFotograma && preparado && video.frame>=0)
        {
            Graphics.Blit(fotograma,fotogramaInicial);
            primerFotograma=true;
        }
        if(preparado && video.frame>=0) reiniciando=false;
        bool enQuest=quest.Activa;
        if ((enQuest && VistaQuest.VolverPulsado()) || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab)) Volver();
        if (saliendo || !dentro) return;
        bool pausaQuest = enQuest && (VistaQuest.Pulsado(XRController.rightHand,"primaryButton")
            || VistaQuest.Pulsado(XRController.leftHand,"primaryButton"));
        if (preparado && (pausaQuest || Input.GetKeyDown(KeyCode.Space)))
            CambiarReproduccion();
        if (enQuest)
        {
            quest.GirarConPalanca();
            if (MostrarControles) panel.Mostrar(PanelFlyingFree.FilaVideo(true,!video.isPlaying,terminado));
            else panel.Ocultar();
            return;
        }
        panel.Ocultar();
        if ((Input.GetMouseButton(0) || Input.GetMouseButton(1)) && (!MostrarControles || !panel.PunteroSobrePanel))
        {
            yaw+=Input.GetAxisRaw("Mouse X")*3f;
            pitch-=Input.GetAxisRaw("Mouse Y")*3f;
        }
        float paso=Time.unscaledDeltaTime*88;
        yaw+=(Input.GetKey(KeyCode.RightArrow) ? paso : 0)-(Input.GetKey(KeyCode.LeftArrow) ? paso : 0);
        pitch+=(Input.GetKey(KeyCode.DownArrow) ? paso : 0)-(Input.GetKey(KeyCode.UpArrow) ? paso : 0);
        pitch=Mathf.Clamp(pitch,-89,89);
        transform.rotation=Quaternion.Euler(pitch,yaw+marcaYaw,0);
    }

    bool MostrarControles => preparado && error==null && (terminado || !video.isPlaying || Time.unscaledTime<mensajeHasta);

    void CambiarReproduccion()
    {
        if (reiniciando) return;
        if (terminado) Reiniciar();
        else if (video.isPlaying) video.Pause();
        else video.Play();
    }

    void Reiniciar()
    {
        terminado=false;
        preparado=false;
        reiniciando=true;
        video.Stop();
        if(primerFotograma) Graphics.Blit(fotogramaInicial,fotograma);
        video.Prepare();
    }

    void OnGUI()
    {
        if (!dentro || saliendo || (quest && quest.Activa)) return;
        if (MostrarControles)
        {
            panel.Dibujar(PanelFlyingFree.FilaVideo(false,!video.isPlaying,terminado),CambiarReproduccion,Volver);
            return;
        }
        string mensaje=error ?? (!preparado ? "Cargando vídeo 360°…" : null);
        if (mensaje==null) return;
        texto ??= new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter,fontSize=16,normal={textColor=Color.white} };
        float ancho=Mathf.Min(Screen.width-32,590);
        Rect r=new Rect((Screen.width-ancho)*.5f,Screen.height-65,ancho,42);
        var viejo=GUI.color;
        GUI.color=new Color(.035f,.085f,.12f,.88f);
        GUI.DrawTexture(r,Texture2D.whiteTexture);
        GUI.color=viejo;
        GUI.Label(r,mensaje,texto);
    }

    void Volver()
    {
        if (saliendo) return;
        if (integrado)
        {
            dentro=false;
            GetComponent<AudioSource>().mute=true;
            Reiniciar();
            panel.Ocultar();
            regresar();
            return;
        }
        saliendo=true;
        if (video) video.Stop();
        SceneManager.LoadSceneAsync(MenuFlyingFree.Nombre);
    }

    public void EntrarPorPortal(Quaternion orientacion, Action volver)
    {
        regresar=volver;
        dentro=true;
        GetComponent<AudioSource>().mute=false;
        marcaYaw=orientacion.eulerAngles.y;
        yaw=0;
        pitch=Mathf.DeltaAngle(0,orientacion.eulerAngles.x);
        quest.Colocar(transform.localPosition,orientacion);
        mensajeHasta=Time.unscaledTime+4.5f;
        video.Play();
    }

    void OnDestroy()
    {
        panel?.Destruir();
        if (video)
        {
            video.prepareCompleted-=Listo;
            video.loopPointReached-=Fin;
            video.errorReceived-=Error;
            video.targetTexture=null;
        }
        if (fotograma) { fotograma.Release(); Destroy(fotograma); }
        if (fotogramaInicial) { fotogramaInicial.Release(); Destroy(fotogramaInicial); }
        if (cielo) Destroy(cielo);
        if (cieloInicial) Destroy(cieloInicial);
    }
}
