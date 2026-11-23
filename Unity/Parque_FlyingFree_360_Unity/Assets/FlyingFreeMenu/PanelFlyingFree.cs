using System;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class PanelFlyingFree
{
    public const int CapaVisor = 27;
    static Texture2D atlas;
    readonly Transform vista;
    readonly int capa;
    Transform cartel;
    Material material;
    int filaVisible=-1;

    public PanelFlyingFree(Transform camara, int capaCartel)
    {
        vista=camara;
        capa=capaCartel;
        if (!atlas) atlas=Resources.Load<Texture2D>("Controles_FlyingFree");
    }

    public static int FilaVideo(bool quest, bool pausado, bool terminado) =>
        (quest ? 3 : 0)+(terminado ? 2 : pausado ? 1 : 0);

    public static int FilaParque(bool quest) => quest ? 7 : 6;

    static Rect Layout()
    {
        float ancho=Mathf.Min(Screen.width*.94f,920);
        float alto=ancho/8f;
        return new Rect((Screen.width-ancho)*.5f,Screen.height-alto-26,ancho,alto);
    }

    static Rect UV(int fila) => new Rect(0,1-(fila+1)/8f,1,1/8f);

    public bool PunteroSobrePanel => Layout().Contains(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y));

    public void Dibujar(int fila, Action primeraAccion, Action volver)
    {
        if (!atlas) return;
        Rect r=Layout();
        GUI.DrawTextureWithTexCoords(r,atlas,UV(fila),true);
        float escala=r.width/960f;
        if (primeraAccion!=null && GUI.Button(new Rect(r.x+331*escala,r.y+22*escala,289*escala,72*escala),GUIContent.none,GUIStyle.none))
            primeraAccion();
        if (GUI.Button(new Rect(r.x+640*escala,r.y+22*escala,289*escala,72*escala),GUIContent.none,GUIStyle.none))
            volver();
    }

    public void Mostrar(int fila)
    {
        if (!atlas || filaVisible==fila) return;
        filaVisible=fila;
        if (!cartel)
        {
            var objeto=GameObject.CreatePrimitive(PrimitiveType.Quad);
            objeto.name="Controles de Flying Free · Quest";
            objeto.layer=capa;
            var collider=objeto.GetComponent<Collider>();
            collider.enabled=false;
            UnityEngine.Object.Destroy(collider);
            cartel=objeto.transform;
            cartel.localScale=new Vector3(1.63f,.204f,1);
            material=new Material(Shader.Find("Unlit/Transparent")) {mainTexture=atlas};
            var renderer=objeto.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        Rect uv=UV(fila);
        material.mainTextureScale=uv.size;
        material.mainTextureOffset=uv.position;
        cartel.SetPositionAndRotation(vista.TransformPoint(new Vector3(0,-.50f,1.63f)),vista.rotation);
        cartel.gameObject.SetActive(true);
    }

    public void Ocultar()
    {
        filaVisible=-1;
        if (cartel) cartel.gameObject.SetActive(false);
    }

    public void Destruir()
    {
        if (cartel) UnityEngine.Object.Destroy(cartel.gameObject);
        if (material) UnityEngine.Object.Destroy(material);
    }
}
