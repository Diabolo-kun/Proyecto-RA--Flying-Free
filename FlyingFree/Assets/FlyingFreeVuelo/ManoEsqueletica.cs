using UnityEngine;

[DisallowMultipleComponent]
public sealed class ManoEsqueletica : MonoBehaviour
{
    [SerializeField] Transform[] articulaciones;
    [SerializeField] Quaternion[] reposo;
    [SerializeField] float[] angulosDeCierre;

    float ultimoCierre = -1f;

    public void Cerrar(float presion)
    {
        float cierre = Mathf.Clamp01(presion);
        if (Mathf.Approximately(cierre, ultimoCierre)) return;

        ultimoCierre = cierre;
        for (int i = 0; i < articulaciones.Length; i++)
            articulaciones[i].localRotation = reposo[i] * Quaternion.AngleAxis(angulosDeCierre[i] * cierre, Vector3.right);
    }
}
