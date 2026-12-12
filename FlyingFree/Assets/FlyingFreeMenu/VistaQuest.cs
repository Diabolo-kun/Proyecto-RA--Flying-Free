using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;
using UnityEngine.XR.Management;

[DefaultExecutionOrder(-100)]
public sealed class VistaQuest : MonoBehaviour
{
    const float UmbralGiro = .72f;
    const float UmbralCentro = .30f;
    const float GradosPorGiro = 30f;
    Vector3 posicionInicial;
    Quaternion rotacionInicial;
    Vector3 centroSeguimiento;
    Quaternion alineacion;
    bool calibrada;
    bool giroPreparado;

    public bool Activa => XRGeneralSettings.Instance?.Manager?.activeLoader
        ?.GetLoadedSubsystem<XRDisplaySubsystem>()?.running == true;

    void Awake()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    void OnEnable() => Application.onBeforeRender += ActualizarCabeza;
    void OnDisable() => Application.onBeforeRender -= ActualizarCabeza;
    void Update() => ActualizarCabeza();

    void ActualizarCabeza()
    {
        if (!Activa) return;
        var visor = InputSystem.GetDevice<XRHMD>();
        if (visor == null || !visor.isTracked.isPressed) return;
        AplicarPose(visor.centerEyePosition.ReadValue(), visor.centerEyeRotation.ReadValue());
    }

    void AplicarPose(Vector3 posicion, Quaternion rotacion)
    {
        if (!calibrada)
        {
            centroSeguimiento = posicion;
            alineacion = rotacionInicial * Quaternion.Inverse(Quaternion.Euler(0, rotacion.eulerAngles.y, 0));
            calibrada = true;
        }
        transform.SetLocalPositionAndRotation(posicionInicial + alineacion * (posicion - centroSeguimiento),
            alineacion * rotacion);
    }

    public void Colocar(Vector3 posicionLocal, Quaternion rotacionLocal)
    {
        giroPreparado = false;
        posicionInicial = posicionLocal;
        rotacionInicial = rotacionLocal;
        transform.SetLocalPositionAndRotation(posicionLocal, rotacionLocal);
        var visor = InputSystem.GetDevice<XRHMD>();
        calibrada = Activa && visor != null && visor.isTracked.isPressed;
        if (!calibrada) return;
        centroSeguimiento = visor.centerEyePosition.ReadValue();
        alineacion = rotacionLocal * Quaternion.Inverse(visor.centerEyeRotation.ReadValue());
    }

    public void MoverReferencia(Vector3 posicionLocal)
    {
        transform.localPosition += posicionLocal - posicionInicial;
        posicionInicial = posicionLocal;
    }

    public bool Rayo(XRController mando, out Ray rayo)
    {
        rayo = default;
        if (!calibrada || mando == null || !mando.isTracked.isPressed) return false;
        Vector3 posicion = mando.TryGetChildControl<Vector3Control>("pointerPosition")?.ReadValue()
            ?? mando.devicePosition.ReadValue();
        Quaternion rotacion = mando.TryGetChildControl<QuaternionControl>("pointerRotation")?.ReadValue()
            ?? mando.deviceRotation.ReadValue();
        posicion = posicionInicial + alineacion * (posicion - centroSeguimiento);
        Vector3 direccion = alineacion * rotacion * Vector3.forward;
        var raiz = transform.parent;
        rayo = raiz ? new Ray(raiz.TransformPoint(posicion), raiz.TransformDirection(direccion))
            : new Ray(posicion, direccion);
        return true;
    }

    public bool PoseDeAgarre(XRController mando, out Pose pose, out Quaternion rotacionFisica)
    {
        pose = default;
        rotacionFisica = Quaternion.identity;
        if (!Activa || !calibrada || mando == null || !mando.isTracked.isPressed) return false;
        Vector3 posicion = posicionInicial + alineacion * (mando.devicePosition.ReadValue() - centroSeguimiento);
        Quaternion rotacionMando = mando.deviceRotation.ReadValue();
        Quaternion rotacion = mando.TryGetChildControl<QuaternionControl>("pointerRotation")?.ReadValue()
            ?? rotacionMando;
        Transform raiz = transform.parent;
        Quaternion haciaMundo = raiz ? raiz.rotation * alineacion : alineacion;
        pose = new Pose(raiz ? raiz.TransformPoint(posicion) : posicion, haciaMundo * rotacion);
        rotacionFisica = haciaMundo * rotacionMando;
        return true;
    }

    public void GirarConPalanca()
    {
        var mando = XRController.rightHand;
        if (mando == null || !mando.isTracked.isPressed || !calibrada)
        {
            giroPreparado = false;
            return;
        }
        GirarHorizontal(Palanca(mando).x);
    }

    void GirarHorizontal(float entrada)
    {
        float magnitud = Mathf.Abs(entrada);
        if (magnitud < UmbralCentro) giroPreparado = true;
        if (!giroPreparado || magnitud <= UmbralGiro) return;
        giroPreparado = false;

        Vector3 eje = transform.parent ? transform.parent.InverseTransformDirection(Vector3.up) : Vector3.up;
        Quaternion giro = Quaternion.AngleAxis(Mathf.Sign(entrada) * GradosPorGiro, eje);
        Vector3 ojos = transform.localPosition;
        // El centro de giro es la cabeza actual. El visor y los mandos comparten el nuevo rumbo.
        posicionInicial = ojos + giro * (posicionInicial - ojos);
        alineacion = giro * alineacion;
        transform.localRotation = giro * transform.localRotation;
    }

    public static Vector2 Palanca(XRController mando) =>
        mando?.TryGetChildControl<Vector2Control>("thumbstick")?.ReadValue() ?? Vector2.zero;

    public static bool Pulsado(XRController mando, string boton) =>
        mando?.TryGetChildControl<ButtonControl>(boton)?.wasPressedThisFrame == true;

    public static bool VolverPulsado() =>
        Pulsado(XRController.rightHand, "secondaryButton") || Pulsado(XRController.leftHand, "secondaryButton");

    public TextMesh MostrarGuia(string mensaje)
    {
        var objeto = new GameObject("Guía Quest", typeof(TextMesh));
        var texto = objeto.GetComponent<TextMesh>();
        texto.text = mensaje;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.alignment = TextAlignment.Center;
        texto.fontSize = 78;
        texto.characterSize = .035f;
        texto.color = new Color(1, .96f, .83f);
        OrientarGuia(texto);
        return texto;
    }

    public void OrientarGuia(TextMesh texto)
    {
        var rotacion = transform.rotation;
        texto.transform.SetPositionAndRotation(transform.position + rotacion * new Vector3(0, -.53f, 1.55f),
            rotacion);
    }
}
