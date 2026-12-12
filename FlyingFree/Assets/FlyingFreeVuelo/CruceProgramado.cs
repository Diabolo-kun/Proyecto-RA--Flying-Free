using UnityEngine;

internal sealed class CruceProgramado
{
    readonly float aviso, hastaCentro, adelanto;
    float comienzo=float.PositiveInfinity;

    internal CruceProgramado(float aviso,float hastaCentro,float adelanto)
    {
        this.aviso=aviso;
        this.hastaCentro=hastaCentro;
        this.adelanto=adelanto;
    }

    internal void Anticipar(float distancia,float velocidad,float tiempo)
    {
        if (tiempo >= comienzo || distancia < 0 || velocidad < 1.6f) return;
        float umbral = Mathf.Min(aviso,velocidad*(hastaCentro+adelanto));
        if (distancia <= umbral) comienzo = tiempo;
    }

    internal void Reiniciar() => comienzo = float.PositiveInfinity;

    internal float TiempoEnMarcha(float tiempo) => Mathf.Max(0,tiempo-comienzo);

    internal static float DistanciaRampa(float tiempo,float rampa) =>
        tiempo<rampa?tiempo*tiempo/(2*rampa):tiempo-rampa*.5f;
}

