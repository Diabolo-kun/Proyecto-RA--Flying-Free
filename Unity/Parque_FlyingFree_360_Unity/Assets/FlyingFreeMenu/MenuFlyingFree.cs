using UnityEngine;
using UnityEngine.InputSystem.XR;

[RequireComponent(typeof(VistaQuest))]
public sealed class MenuFlyingFree : MonoBehaviour
{
    public const string Nombre = "Menu_Principal";
    [SerializeField] Camera vista;
    [SerializeField] Transform[] tarjetas;
    [SerializeField] Renderer[] marcos;
    [SerializeField] Material materialPuntero;
    [SerializeField] PortalesConectados recorrido;
    [SerializeField] Renderer cartel;
    [SerializeField] Material instruccionesQuest;
    int seleccionado = -1;
    bool cambiando;
    Vector3 ratonAnterior;
    float rumbo, elevacion;
    MaterialPropertyBlock color;
    VistaQuest quest;
    LineRenderer linea;
    Material instruccionesPC;

    public void Configurar(Camera camara, Transform[] botones, Renderer[] bordes, Material puntero, PortalesConectados ruta)
    {
        vista=camara;
        tarjetas=botones;
        marcos=bordes;
        materialPuntero=puntero;
        recorrido=ruta;
    }

    public void ConfigurarCartel(Renderer señal, Material versionQuest)
    {
        cartel=señal;
        instruccionesQuest=versionQuest;
    }

    void Start()
    {
        color=new MaterialPropertyBlock();
        quest=GetComponent<VistaQuest>();
        instruccionesPC=cartel.sharedMaterial;
        Cursor.lockState=CursorLockMode.None;
        Cursor.visible=true;
        ratonAnterior=Input.mousePosition;
    }

    void Update()
    {
        if (cambiando) return;
        bool enQuest=quest.Activa;
        Material cara=enQuest ? instruccionesQuest : instruccionesPC;
        if (cartel.sharedMaterial!=cara) cartel.sharedMaterial=cara;
        if (enQuest)
        {
            quest.GirarConPalanca();
            SeleccionarConMando();
        }
        else
        {
            if (linea) linea.enabled=false;
            SeleccionarConRaton();
        }
        float suavidad=1-Mathf.Exp(-Time.unscaledDeltaTime*15f);
        for (int i=0;i<tarjetas.Length;i++)
        {
            var activa=i==seleccionado;
            float escala=activa ? 1.045f : 1;
            tarjetas[i].localScale=Vector3.Lerp(tarjetas[i].localScale,Vector3.one*escala,suavidad);
            color.SetColor("_Color",activa ? new Color(1,.91f,.65f,.84f) : new Color(.76f,.92f,1,.24f));
            marcos[i].SetPropertyBlock(color);
        }
    }

    void SeleccionarConRaton()
    {
        if (Input.GetMouseButton(1))
        {
            rumbo += Input.GetAxisRaw("Mouse X") * 3f;
            elevacion = Mathf.Clamp(elevacion - Input.GetAxisRaw("Mouse Y") * 3f,-80,80);
            vista.transform.rotation = Quaternion.Euler(elevacion,rumbo,0);
        }
        var raton=Input.mousePosition;
        int puntero = Indice(vista.ScreenPointToRay(raton));
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) seleccionado=0;
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) seleccionado=1;
        else if (Input.GetKeyDown(KeyCode.Tab)) seleccionado=seleccionado==0 ? 1 : 0;
        else if ((raton-ratonAnterior).sqrMagnitude>.04f) seleccionado=puntero;
        ratonAnterior=raton;

        if (Input.GetMouseButtonDown(0) && puntero>=0) Abrir(puntero);
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            int objetivo=seleccionado>=0 ? seleccionado : Indice(new Ray(vista.transform.position,vista.transform.forward));
            if (objetivo>=0) Abrir(objetivo);
            else seleccionado=0;
        }
    }

    void SeleccionarConMando()
    {
        var derecho=XRController.rightHand;
        var izquierdo=XRController.leftHand;
        bool sigueDerecho=quest.Rayo(derecho,out Ray rayoDerecho);
        bool sigueIzquierdo=quest.Rayo(izquierdo,out Ray rayoIzquierdo);
        int derecha=Indice(rayoDerecho,out float distanciaDerecha);
        int izquierda=Indice(rayoIzquierdo,out float distanciaIzquierda);
        bool usarDerecho=sigueDerecho && (derecha>=0 || izquierda<0 || !sigueIzquierdo);
        seleccionado=usarDerecho ? derecha : izquierda;

        if (sigueDerecho || sigueIzquierdo)
        {
            if (!linea)
            {
                var puntero=new GameObject("Puntero Quest",typeof(LineRenderer));
                puntero.transform.SetParent(transform,false);
                linea=puntero.GetComponent<LineRenderer>();
                linea.sharedMaterial=materialPuntero;
                linea.startWidth=.009f;
                linea.endWidth=.004f;
            }
            var rayo=usarDerecho ? rayoDerecho : rayoIzquierdo;
            linea.enabled=true;
            linea.SetPosition(0,rayo.GetPoint(.06f));
            linea.SetPosition(1,rayo.GetPoint(usarDerecho ? distanciaDerecha : distanciaIzquierda));
        }
        else if (linea) linea.enabled=false;

        if (derecha>=0 && VistaQuest.Pulsado(derecho,"triggerPressed")) Abrir(derecha);
        if (izquierda>=0 && VistaQuest.Pulsado(izquierdo,"triggerPressed")) Abrir(izquierda);
    }

    int Indice(Ray rayo) => Indice(rayo,out _);

    int Indice(Ray rayo,out float distancia)
    {
        distancia=5.5f;
        if (!Physics.Raycast(rayo,out var contacto,15,1<<tarjetas[0].gameObject.layer,QueryTriggerInteraction.Ignore)) return -1;
        var local = contacto.transform.InverseTransformPoint(contacto.point);
        if (local.y > .30f && new Vector2(local.x,local.y-.30f).sqrMagnitude > .80f*.80f) return -1;
        distancia=contacto.distance;
        for(int i=0;i<tarjetas.Length;i++)
            if(contacto.transform==tarjetas[i] || contacto.transform.IsChildOf(tarjetas[i])) return i;
        return -1;
    }

    public void Abrir(int indice)
    {
        if (cambiando || indice<0 || indice>=tarjetas.Length) return;
        cambiando=true;
        if (linea) linea.enabled=false;
        color.SetColor("_Color",new Color(1,.9f,.67f,1));
        marcos[indice].SetPropertyBlock(color);
        recorrido.Entrar(indice);
    }

    public void Reactivar()
    {
        rumbo=elevacion=0;
        seleccionado=-1;
        cambiando=false;
    }
}
