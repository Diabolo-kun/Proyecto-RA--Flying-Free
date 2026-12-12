using UnityEngine;
using PersonaDelParque = ModelosDeLaCiudad.PersonaDelParque;

internal sealed class PeatonesDeCruce
{
    const float Paso = 1.77f, Rampa = .31f;
    readonly float cebra, borde, adelanto, pendiente, escalaDiagonal;
    readonly Transform raiz;
    readonly CruceProgramado salida;
    readonly SemaforoPeatonal señal;
    internal float Cebra=>cebra;
    readonly PersonaDelParque[] personas;
    readonly Vector3[] anterior;
    float aviso=float.PositiveInfinity;
    readonly float[] desplazamiento, pasoActual;

    internal PeatonesDeCruce(Transform raiz, ModelosDeLaCiudad modelos, int variante,float z,Material rojo,Material verde,Material hierro,float adelanto=.14f,int cantidad=2,float pendiente=0f)
    {
        this.raiz = raiz;
        personas=new PersonaDelParque[cantidad];
        anterior=new Vector3[cantidad];
        desplazamiento=new float[cantidad];
        pasoActual=new float[cantidad];
        cebra=z;
        borde=7.85f;
        this.adelanto=adelanto;
        this.pendiente=pendiente;
        escalaDiagonal=Mathf.Sqrt(1+pendiente*pendiente);
        salida=new CruceProgramado(pendiente==0?48f:70f,borde*escalaDiagonal/Paso+Rampa*.5f,adelanto);
        float poste=borde-1.10f;
        señal=new SemaforoPeatonal(raiz,new Vector3(-poste,0,z-poste*pendiente),
            new Vector3(poste,0,z+poste*pendiente),rojo,verde,hierro);
        for (int i = 0; i < personas.Length; i++)
            personas[i] = modelos.Persona(raiz, Vector3.zero, Mathf.Atan2(1f,pendiente)*Mathf.Rad2Deg+(i==0?0:180), (variante + i) % 5,
                "Peatón del paso de cebra", ambiente: false);
        Mover(0, 0);
        Mover(0, 0);
    }

    internal void Anticipar(float z, float velocidad, float tiempo)
    {
        float distancia=raiz.position.z+cebra-z;
        aviso=velocidad>1.6f && distancia>=0 ? distancia/velocidad-(borde*escalaDiagonal/Paso+Rampa*.5f+adelanto)
            : float.PositiveInfinity;
        salida.Anticipar(distancia,velocidad,tiempo);
    }

    internal bool AvisoDePaso(float tiempo) =>
        salida.TiempoEnMarcha(tiempo)==0 && aviso>=-.08f && aviso<1.10f;

    internal bool PasoAbierto(float tiempo)
    {
        float t=salida.TiempoEnMarcha(tiempo);
        return t>0 && t<borde*2*escalaDiagonal/Paso+Rampa*.5f+.83f;
    }

    internal void Reiniciar()
    {
        salida.Reiniciar();
        aviso=float.PositiveInfinity;
        Mover(0,0);
        Mover(0,0);
    }

    internal void Mover(float tiempo, float ambiente)
    {
        señal.Mostrar(PasoAbierto(tiempo));
        for (int i = 0; i < personas.Length; i++)
        {
            PersonaDelParque persona = personas[i];
            anterior[i] = persona.Raiz.localPosition;
            float t = Mathf.Max(0, salida.TiempoEnMarcha(tiempo) - i * .83f);
            float metros = Mathf.Min(borde * 2, Paso * CruceProgramado.DistanciaRampa(t, Rampa) / escalaDiagonal);
            float x = (i == 0 ? 1 : -1) * (metros - borde);
            float acera = Mathf.InverseLerp(6.11f, 6.70f, Mathf.Abs(x));
            persona.Raiz.localPosition = new Vector3(x, Mathf.Lerp(.04f, .072f, acera), cebra + x*pendiente + (i == 0 ? -.53f : .57f));
            float marcha = Mathf.Clamp01(t / .27f) * Mathf.Clamp01((borde * 2 - metros) / .36f);
            desplazamiento[i] = metros*escalaDiagonal;
            pasoActual[i] = marcha;
            persona.Animar(ambiente, marcha, desplazamiento[i]);
        }
    }

    internal void Animar(float tiempo)
    {
        for (int i = 0; i < personas.Length; i++)
            personas[i].Animar(tiempo, pasoActual[i], desplazamiento[i]);
    }

    internal float Impacto(Vector3 desde, Vector3 avance, float radio)
    {
        Vector3 p = raiz.InverseTransformPoint(desde);
        if (Mathf.Abs(p.z - cebra - p.x*pendiente) > 2.0f+Mathf.Abs(avance.z-avance.x*pendiente) || p.y < -.05f || p.y > 1.91f + radio) return float.PositiveInfinity;
        float primero = float.PositiveInfinity;
        for (int i = 0; i < personas.Length; i++)
        {
            Vector3 inicio = p - anterior[i];
            Vector3 delta = avance - (personas[i].Raiz.localPosition - anterior[i]);
            float largo = delta.magnitude;
            var cuerpo = new Bounds(new Vector3(0, .92f, 0), new Vector3(.35f, 1.81f, .46f));
            cuerpo.Expand(radio * 2);
            if (cuerpo.Contains(inicio)) return 0;
            if (largo > 1e-5f && cuerpo.IntersectRay(new Ray(inicio, delta / largo), out float toque) && toque <= largo)
                primero = Mathf.Min(primero, toque / largo * avance.magnitude);
        }
        return primero;
    }
}

