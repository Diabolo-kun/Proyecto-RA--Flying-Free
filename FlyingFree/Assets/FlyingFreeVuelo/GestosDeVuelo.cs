using UnityEngine;

public sealed class GestosDeVuelo
{
    Vector2 alturaInicial;
    Quaternion inversaNeutraIzquierda, inversaNeutraDerecha;
    Vector3 ejeDeSubidaIzquierdo, ejeDeSubidaDerecho;
    float alabeoInicial;
    internal const float RespuestaVertical = 21f;

    // Las poses se expresan en el bastidor del piloto y no contienen el movimiento del avión.
    public void Calibrar(Pose izquierda, Pose derecha)
    {
        alturaInicial = new Vector2(izquierda.position.y,derecha.position.y);
        inversaNeutraIzquierda = Quaternion.Inverse(izquierda.rotation);
        inversaNeutraDerecha = Quaternion.Inverse(derecha.rotation);
        ejeDeSubidaIzquierdo = EjeDeSubida(izquierda.rotation);
        ejeDeSubidaDerecho = EjeDeSubida(derecha.rotation);
        alabeoInicial = AnguloEntreManos(izquierda,derecha);
    }

    public Vector2 Leer(Pose izquierda, Pose derecha)
    {
        float alabeo = Mathf.DeltaAngle(alabeoInicial,AnguloEntreManos(izquierda,derecha));
        float inclinacionIzquierda = Inclinacion(izquierda.rotation * inversaNeutraIzquierda,ejeDeSubidaIzquierdo);
        float inclinacionDerecha = Inclinacion(derecha.rotation * inversaNeutraDerecha,ejeDeSubidaDerecho);
        float cabeceo = Eje((inclinacionIzquierda+inclinacionDerecha)*.5f,3.2f,21f);
        Vector2 altura = new Vector2(izquierda.position.y,derecha.position.y)-alturaInicial;
        if(cabeceo*altura.x>0 && cabeceo*altura.y>0)
        {
            float complemento = Mathf.Abs(Eje((altura.x+altura.y)*.5f,.026f,.16f));
            cabeceo = Mathf.Clamp(cabeceo*(1f+.24f*complemento),-1f,1f);
        }
        return new Vector2(Eje(alabeo,4.5f,31f),cabeceo);
    }

    static float AnguloEntreManos(Pose izquierda, Pose derecha)
    {
        Vector3 union = derecha.position-izquierda.position;
        return Mathf.Atan2(-union.y,Mathf.Max(.20f,Vector3.ProjectOnPlane(union,Vector3.up).magnitude))*Mathf.Rad2Deg;
    }

    static Vector3 EjeDeSubida(Quaternion neutro)
    {
        Vector3 lateral = Vector3.Cross(neutro * Vector3.forward,Vector3.up);
        return lateral.sqrMagnitude > .01f ? lateral.normalized : Vector3.left;
    }

    static float Inclinacion(Quaternion giroDesdeNeutro,Vector3 ejeDeSubida)
    {
        // Extrae el giro firmado alrededor del eje de cabeceo, incluso al pasar por la vertical.
        Vector3 vector = new(giroDesdeNeutro.x,giroDesdeNeutro.y,giroDesdeNeutro.z);
        float componente = Vector3.Dot(vector,ejeDeSubida);
        float escalar = giroDesdeNeutro.w;
        if (componente*componente + escalar*escalar < .000001f) return 0f;
        float angulo = 2f * Mathf.Atan2(componente,escalar) * Mathf.Rad2Deg;
        return Mathf.DeltaAngle(0f,angulo);
    }

    static float Eje(float valor,float zonaMuerta,float maximo)
    {
        float t = Mathf.InverseLerp(zonaMuerta,maximo,Mathf.Abs(valor));
        return Mathf.Sign(valor)*t*(.45f+.55f*t);
    }
}
