using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System;

[RequireComponent(typeof(CharacterController))]
public sealed class JugadorParque360 : MonoBehaviour
{
    [SerializeField] Transform vista;
    [SerializeField] float velocidad = 3.5f;
    [SerializeField] float sensibilidad = 2f;
    CharacterController controlador;
    float inclinacion, vertical;
    VistaQuest quest;
    float mostrarGuiaHasta;
    Action volverAlPortal;
    PanelFlyingFree panel;
    MarchaJugador360 marcha;
    TeletransporteParque360 teletransporte;
    Vector3 aparicionLocal;
    bool golpeVehiculoPendiente;

    public void Configurar(Transform camara) => vista = camara;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        aparicionLocal = transform.localPosition;
        marcha = GetComponentInChildren<MarchaJugador360>();
        if (vista)
        {
            quest = vista.gameObject.AddComponent<VistaQuest>();
            panel = new PanelFlyingFree(vista,gameObject.layer);
            teletransporte = new TeletransporteParque360(controlador, vista);
        }
        foreach (var parte in GetComponentsInChildren<Renderer>(true))
            parte.shadowCastingMode=ShadowCastingMode.ShadowsOnly;
    }

    void OnEnable() => mostrarGuiaHasta=Time.unscaledTime+7f;

    void Update()
    {
        if (golpeVehiculoPendiente)
        {
            Reaparecer();
            return;
        }

        bool enQuest=quest && quest.Activa;
        if ((Input.GetKeyDown(KeyCode.Tab) || (enQuest && VistaQuest.VolverPulsado()))
            && (volverAlPortal!=null || Application.CanStreamedLevelBeLoaded(MenuFlyingFree.Nombre)))
        {
            Volver();
            return;
        }
        if (enQuest && Time.unscaledTime<mostrarGuiaHasta) panel.Mostrar(PanelFlyingFree.FilaParque(true));
        else panel?.Ocultar();
        Vector3 direccion= enQuest ? MovimientoQuest() : MovimientoEscritorio();
        if (enQuest && ActualizarTeletransporte())
        {
            vertical = 0;
            return;
        }
        if (!enQuest) teletransporte?.Cancelar();
        if (controlador.isGrounded && vertical<0) vertical=-2;
        vertical-=9.81f*Time.deltaTime;
        float rapidez=enQuest ? Mathf.Min(velocidad,1.9f) : velocidad;
        Mover(direccion*rapidez,Time.deltaTime);
    }

    void OnTriggerEnter(Collider otro)
    {
        var grupo = otro.transform.parent;
        if (otro.isTrigger && otro.attachedRigidbody && grupo && grupo.name == "Séptima Avenida")
            golpeVehiculoPendiente = true;
    }

    void Reaparecer()
    {
        golpeVehiculoPendiente = false;
        teletransporte?.Cancelar();
        vertical = 0;
        controlador.enabled = false;
        transform.localPosition = aparicionLocal;
        controlador.enabled = true;
    }

    void Mover(Vector3 velocidadHorizontal,float delta)
    {
        Vector3 antes=transform.position;
        controlador.Move((velocidadHorizontal+Vector3.up*vertical)*delta);
        if(marcha) marcha.Actualizar(transform.position-antes,delta,controlador);
    }

    public void ConfigurarMarcha(float paso) => velocidad=paso;

    public void EntrarPorPortal(Vector3 posicion, Quaternion rotacion, Action volver)
    {
        teletransporte?.Cancelar();
        volverAlPortal = volver;
        vertical = 0;
        mostrarGuiaHasta = Time.unscaledTime+7f;
        transform.rotation = Quaternion.Euler(0,rotacion.eulerAngles.y,0);
        inclinacion = Mathf.DeltaAngle(0,rotacion.eulerAngles.x);
        quest.Colocar(transform.InverseTransformPoint(posicion),Quaternion.Inverse(transform.rotation)*rotacion);
    }

    Vector3 MovimientoEscritorio()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Capturar(false);
        if (Input.GetMouseButtonDown(0) && (Time.unscaledTime>=mostrarGuiaHasta || !panel.PunteroSobrePanel)) Capturar(true);
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            transform.Rotate(0,Input.GetAxisRaw("Mouse X")*sensibilidad,0);
            inclinacion = Mathf.Clamp(inclinacion-Input.GetAxisRaw("Mouse Y")*sensibilidad,-85,85);
            vista.localRotation = Quaternion.Euler(inclinacion,0,0);
        }

        float x=(Pulsada(KeyCode.D,KeyCode.RightArrow) ? 1 : 0)-(Pulsada(KeyCode.A,KeyCode.LeftArrow) ? 1 : 0);
        float z=(Pulsada(KeyCode.W,KeyCode.UpArrow) ? 1 : 0)-(Pulsada(KeyCode.S,KeyCode.DownArrow) ? 1 : 0);
        return Vector3.ClampMagnitude(transform.right*x+transform.forward*z,1);
    }

    Vector3 MovimientoQuest()
    {
        quest.GirarConPalanca();
        var entrada=VistaQuest.Palanca(XRController.leftHand);
        if (entrada.sqrMagnitude<.04f) return Vector3.zero;
        var frente=Quaternion.Euler(0,vista.eulerAngles.y,0);
        return frente * Vector3.ClampMagnitude(new Vector3(entrada.x,0,entrada.y),1);
    }

    bool ActualizarTeletransporte()
    {
        var mando = XRController.rightHand;
        var gatillo = mando?.TryGetChildControl<ButtonControl>("triggerPressed");
        if (gatillo != null && quest.Rayo(mando, out Ray rayo))
            return teletransporte.Actualizar(rayo, gatillo.isPressed, gatillo.wasPressedThisFrame);

        teletransporte.Cancelar();
        return false;
    }

    static bool Pulsada(KeyCode a,KeyCode b) => Input.GetKey(a) || Input.GetKey(b);
    void OnGUI()
    {
        if (Time.unscaledTime<mostrarGuiaHasta && quest && !quest.Activa)
            panel.Dibujar(PanelFlyingFree.FilaParque(false),null,Volver);
    }

    void Volver()
    {
        Capturar(false);
        if (volverAlPortal!=null) volverAlPortal();
        else if (Application.CanStreamedLevelBeLoaded(MenuFlyingFree.Nombre)) SceneManager.LoadScene(MenuFlyingFree.Nombre);
    }
    static void Capturar(bool capturado)
    {
        Cursor.lockState = capturado ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !capturado;
    }

    void OnDisable()
    {
        golpeVehiculoPendiente = false;
        Capturar(false);
        panel?.Ocultar();
        teletransporte?.Cancelar();
    }

    void OnDestroy()
    {
        panel?.Destruir();
        teletransporte?.Destruir();
    }
}
