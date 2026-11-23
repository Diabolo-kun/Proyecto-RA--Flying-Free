using System;
using UnityEngine;

public sealed class MarchaJugador360 : MonoBehaviour
{
    [Serializable]
    sealed class Pierna
    {
        public Transform muslo, rodilla, tobillo;
        [NonSerialized] public float superior, inferior;
        [NonSerialized] public Vector3 reposo;
        [NonSerialized] public Quaternion pie;
        [NonSerialized] public Quaternion giroMuslo,giroRodilla;
    }

    [SerializeField] Transform cadera, pecho;
    [SerializeField] Transform[] hombros, codos;
    [SerializeField] Pierna[] piernas;
    Vector3 alturaInicial;
    Quaternion giroCadera, giroPecho;
    Quaternion[] girosHombro, girosCodo;
    readonly RaycastHit[] contactos = new RaycastHit[12];
    float fase, peso;

    public void Configurar(Transform pelvis, Transform torso, Transform[] brazos, Transform[] antebrazos,
        Transform[] muslos, Transform[] rodillas, Transform[] tobillos)
    {
        cadera=pelvis;
        pecho=torso;
        hombros=brazos;
        codos=antebrazos;
        piernas=new Pierna[2];
        for(int i=0;i<piernas.Length;i++)
            piernas[i]=new Pierna {muslo=muslos[i],rodilla=rodillas[i],tobillo=tobillos[i]};
    }

    void Awake()
    {
        alturaInicial=cadera.localPosition;
        giroCadera=cadera.localRotation;
        giroPecho=pecho.localRotation;
        girosHombro=new Quaternion[2];
        girosCodo=new Quaternion[2];
        for(int i=0;i<piernas.Length;i++)
        {
            var pierna=piernas[i];
            pierna.superior=Vector3.Distance(pierna.muslo.position,pierna.rodilla.position);
            pierna.inferior=Vector3.Distance(pierna.rodilla.position,pierna.tobillo.position);
            pierna.reposo=transform.InverseTransformPoint(pierna.tobillo.position);
            pierna.pie=Quaternion.Inverse(transform.rotation)*pierna.tobillo.rotation;
            pierna.giroMuslo=pierna.muslo.localRotation;
            pierna.giroRodilla=pierna.rodilla.localRotation;
            girosHombro[i]=hombros[i].localRotation;
            girosCodo[i]=codos[i].localRotation;
        }
    }

    public void Actualizar(Vector3 recorrido, float dt, CharacterController cuerpo)
    {
        if(dt<=0) return;
        recorrido.y=0;
        float distancia=recorrido.magnitude;
        float rapidez=distancia/dt;
        float objetivo=Mathf.Clamp01(rapidez/1.05f);
        peso=Mathf.MoveTowards(peso,objetivo,dt*(objetivo>peso ? 5.5f : 4.7f));

        if(rapidez>.08f)
        {
            var rumbo=Quaternion.LookRotation(recorrido.normalized,Vector3.up);
            transform.rotation=Quaternion.Slerp(transform.rotation,rumbo,1-Mathf.Exp(-13f*dt));
        }
        else if(peso<.01f)
        {
            fase=0;
            transform.localRotation=Quaternion.Slerp(transform.localRotation,Quaternion.identity,1-Mathf.Exp(-7f*dt));
        }

        const float periodoEnMetros=.69f;
        fase=Mathf.Repeat(fase+Mathf.Min(distancia,.15f)/periodoEnMetros,1);
        float ritmo=fase*2*Mathf.PI;
        float transferencia=Mathf.Cos(ritmo);
        float flexion=(.044f+.014f*Mathf.Sin(ritmo*2))*peso;
        cadera.localPosition=alturaInicial+new Vector3(.012f*transferencia*peso,-flexion,0);
        cadera.localRotation=giroCadera*Quaternion.Euler(0,7*transferencia*peso,-3*transferencia*peso);
        pecho.localRotation=giroPecho*Quaternion.Euler(6*peso,-12*transferencia*peso,2*transferencia*peso);
        for(int i=0;i<piernas.Length;i++)
        {
            float ciclo=Mathf.Repeat(fase+i*.5f,1);
            ColocarPie(piernas[i],ciclo,periodoEnMetros,cuerpo);
            float balance=Mathf.Cos(ciclo*2*Mathf.PI);
            hombros[i].localRotation=girosHombro[i];
            codos[i].localRotation=girosCodo[i];
            hombros[i].rotation=Quaternion.AngleAxis(-31*balance*peso,transform.right)*hombros[i].rotation;
            codos[i].rotation=Quaternion.AngleAxis((-8-9*Mathf.Max(0,balance))*peso,transform.right)*codos[i].rotation;
        }
    }

    void ColocarPie(Pierna pierna, float fasePie, float ciclo, CharacterController cuerpo)
    {
        pierna.muslo.localRotation=pierna.giroMuslo;
        pierna.rodilla.localRotation=pierna.giroRodilla;
        const float apoyo=.61f;
        bool enSuelo=fasePie<apoyo;
        float vuelo=Mathf.Clamp01((fasePie-apoyo)/(1-apoyo));
        float z=enSuelo ? 1-2*fasePie/apoyo : -1+2*Mathf.SmoothStep(0,1,vuelo);
        float y=enSuelo ? 0 : .105f*Mathf.Sin(vuelo*Mathf.PI);
        float angulo=enSuelo ? 0 : 19*Mathf.Sin(vuelo*2*Mathf.PI);
        var piso=transform.TransformPoint(new Vector3(pierna.reposo.x,0,pierna.reposo.z+z*ciclo*apoyo*.5f*peso));
        int cantidad=Physics.RaycastNonAlloc(piso+Vector3.up*.16f,Vector3.down,contactos,.38f,
            1<<cuerpo.gameObject.layer,QueryTriggerInteraction.Ignore);
        float suelo=piso.y;
        float cerca=float.PositiveInfinity;
        for(int i=0;i<cantidad;i++)
        {
            var toque=contactos[i];
            if (toque.collider==cuerpo || toque.normal.y<.55f || toque.distance>=cerca) continue;
            cerca=toque.distance;
            suelo=toque.point.y;
        }
        var destino=new Vector3(piso.x,suelo+pierna.reposo.y+y*peso,piso.z);
        Vector3 desde=pierna.muslo.position;
        Vector3 hacia=destino-desde;
        float alcance=Mathf.Clamp(hacia.magnitude,Mathf.Abs(pierna.superior-pierna.inferior)+.003f,
            pierna.superior+pierna.inferior-.003f);
        Vector3 linea=hacia.normalized;
        Vector3 frente=Vector3.ProjectOnPlane(transform.forward,linea).normalized;
        float avance=(alcance*alcance+pierna.superior*pierna.superior-pierna.inferior*pierna.inferior)/(2*alcance);
        float doblez=Mathf.Sqrt(Mathf.Max(0,pierna.superior*pierna.superior-avance*avance));
        var rodilla=desde+linea*avance+frente*doblez;
        var tobillo=desde+linea*alcance;
        Orientar(pierna.muslo,pierna.rodilla,rodilla);
        Orientar(pierna.rodilla,pierna.tobillo,tobillo);
        pierna.tobillo.rotation=transform.rotation*Quaternion.AngleAxis(angulo*peso,Vector3.right)*pierna.pie;
    }

    static void Orientar(Transform articulacion,Transform siguiente,Vector3 objetivo) =>
        articulacion.rotation=Quaternion.FromToRotation(siguiente.position-articulacion.position,objetivo-articulacion.position)*articulacion.rotation;
}
