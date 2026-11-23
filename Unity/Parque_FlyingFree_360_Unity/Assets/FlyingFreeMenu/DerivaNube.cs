using UnityEngine;

public sealed class DerivaNube : MonoBehaviour
{
    [SerializeField, Min(0)] float distancia = 1.8f;
    [SerializeField, Min(0)] float frecuencia = .12f;
    Vector3 origen;
    float inicio;

    public void Configurar(float amplitud, float velocidad)
    {
        distancia = amplitud;
        frecuencia = velocidad;
    }

    void Start()
    {
        origen = transform.position;
        inicio = Time.time;
    }

    void Update()
    {
        float t = (Time.time - inicio) * frecuencia;
        transform.position = origen + distancia * new Vector3(Mathf.Sin(t), 0, .19f * Mathf.Sin(t * .7f));
    }
}
