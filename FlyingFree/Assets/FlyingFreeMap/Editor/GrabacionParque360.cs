using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GrabacionParque360
{
    const string Raiz = "Assets/FlyingFreeMap";
    const string Escena = Raiz+"/Parque_360.unity";
    const string Preset = Raiz+"/Recorder_360_Mono_4096x2048.asset";

    [InitializeOnLoadMethod]
    static void AlAbrirUnity() => EditorApplication.delayCall+=CargarSiVacio;

    static void CargarSiVacio()
    {
        var preset=AssetDatabase.LoadAssetAtPath<RecorderControllerSettingsPreset>(Preset);
        if (!preset || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var actual=RecorderControllerSettings.GetGlobalSettings();
        if (!actual.RecorderSettings.Any()) preset.ApplyTo(actual);
    }

    [MenuItem("Flying Free/Abrir Recorder 360")]
    static void Abrir()
    {
        var preset=AssetDatabase.LoadAssetAtPath<RecorderControllerSettingsPreset>(Preset);
        if (!preset) throw new InvalidOperationException("No se encuentra la configuración 360 del parque");
        var ventana=EditorWindow.GetWindow<RecorderWindow>();
        ventana.ApplyPreset(preset);
        ventana.Show();
    }

    static MovieRecorderSettings Pelicula(string salida)
    {
        var ajuste=ScriptableObject.CreateInstance<MovieRecorderSettings>();
        ajuste.name="Parque 360º · mono 4096 × 2048";
        ajuste.Enabled=true;
        ajuste.EncoderSettings=new CoreEncoderSettings
        {
            EncodingQuality=CoreEncoderSettings.VideoEncodingQuality.High,
            Codec=CoreEncoderSettings.OutputCodec.MP4
        };
        ajuste.CaptureAudio=false;
        ajuste.ImageInputSettings=new Camera360InputSettings
        {
            Source=ImageSource.MainCamera,
            RenderStereo=false,
            OutputWidth=4096,
            OutputHeight=2048,
            MapSize=4096
        };
        ajuste.OutputFile=salida;
        return ajuste;
    }

    static RecorderControllerSettings Configurar(string salida)
    {
        var configuracion = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        configuracion.name="Flying Free · captura 360";
        configuracion.SetRecordModeToManual();
        configuracion.FrameRatePlayback=FrameRatePlayback.Constant;
        configuracion.FrameRate=24f;
        configuracion.CapFrameRate=true;
        configuracion.AddRecorderSettings(Pelicula(salida));
        return configuracion;
    }

    public static void PrepararEntrega()
    {
        var escena=EditorSceneManager.OpenScene(Escena);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Escena,true)};
        PlayerSettings.productName="Flying Free - Parque 360";
        var settings=Configurar("Recordings/FlyingFree_360_<Take>");
        if (AssetDatabase.LoadMainAssetAtPath(Preset)) AssetDatabase.DeleteAsset(Preset);
        RecorderControllerSettingsPreset.SaveAtPath(settings,Preset);
        var global=RecorderControllerSettings.GetGlobalSettings();
        AssetDatabase.LoadAssetAtPath<RecorderControllerSettingsPreset>(Preset).ApplyTo(global);
        var pelicula=global.RecorderSettings.OfType<MovieRecorderSettings>().Single();
        var camara360=pelicula.ImageInputSettings as Camera360InputSettings;
        if (camara360==null || camara360.Source!=ImageSource.MainCamera || camara360.RenderStereo ||
            camara360.OutputWidth!=4096 || camara360.OutputHeight!=2048 || camara360.MapSize!=4096 ||
            ((CoreEncoderSettings)pelicula.EncoderSettings).Codec!=CoreEncoderSettings.OutputCodec.MP4)
            throw new InvalidOperationException("El preset guardado no conserva la configuración del PDF");
        AssetDatabase.SaveAssets();

        var camara=Camera.main;
        if (!camara || UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length!=1)
            throw new InvalidOperationException("La escena no tiene una cámara principal única");
        var jugador=camara.GetComponentInParent<CharacterController>();
        if (!jugador || !jugador.GetComponent<JugadorParque360>() || Mathf.Abs(jugador.transform.position.z-30)>.01f)
            throw new InvalidOperationException("Falta el jugador en el centro del parque");
        var anim=GameObject.Find("Parque y avenida").GetComponent<Animation>();
        if (!anim || !anim.clip || anim.clip.length<39) throw new InvalidOperationException("Falta la animación ambiental");
        foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r=>r.enabled))
            if (r.GetComponent<MeshFilter>()?.sharedMesh==null || r.sharedMaterials.Any(m=>!m || !m.shader))
                throw new InvalidOperationException("Faltan recursos en " + r.name);

        var pradera=GameObject.Find("Terreno_Cesped_Unificado");
        if (!pradera.GetComponent<MeshCollider>())
        {
            pradera.AddComponent<MeshCollider>().sharedMesh=pradera.GetComponent<MeshFilter>().sharedMesh;
            EditorSceneManager.SaveScene(escena);
        }
        Physics.SyncTransforms();
        ProbarSuelo(0,30,"Superficie continua de los paseos");
        ProbarSuelo(-15.5f,-8.5f,"Superficie continua de los paseos");
        ProbarSuelo(-6,15,"Terreno_Cesped_Unificado");
        ProbarSuelo(0,104,"Calzada continua");
        ProbarSuelo(8.5f,104,"Acera hasta los edificios");
        ProbarSuelo(0,83,"Carreteras_Pintura_Integrada");

        var carpeta=Environment.GetEnvironmentVariable("FF_MAP_CHECK");
        if (!string.IsNullOrEmpty(carpeta)) GuardarVista(camara,Path.Combine(carpeta,"Vista_Mapa_Unity.png"));
        Debug.Log("MAPA360_RECARGADO | preset Recorder 4096×2048 mono | cámara principal | colliders de parque, picnic, calle y acera");
    }

    static void ProbarSuelo(float x,float z,string esperado)
    {
        var hit=Physics.RaycastAll(new Vector3(x,3,z),Vector3.down,5).OrderBy(h=>h.distance)
            .FirstOrDefault(h=>!(h.collider is CharacterController));
        if (!hit.collider || hit.collider.name!=esperado)
            throw new InvalidOperationException($"Collider en ({x}, {z}) | esperado {esperado} | encontrado {hit.collider?.name}");
        Debug.Log($"PRUEBA_SUELO360 | {hit.collider.name} | {hit.point:F3}");
    }

    static void GuardarVista(Camera c,string salida)
    {
        var anterior=RenderTexture.active;
        var target=new RenderTexture(1280,720,24);
        var captura=new Texture2D(1280,720,TextureFormat.RGB24,false);
        try
        {
            c.targetTexture=target;
            c.Render();
            RenderTexture.active=target;
            captura.ReadPixels(new Rect(0,0,1280,720),0,0);
            File.WriteAllBytes(salida,captura.EncodeToPNG());
        }
        finally
        {
            c.targetTexture=null;
            RenderTexture.active=anterior;
            UnityEngine.Object.DestroyImmediate(captura);
            UnityEngine.Object.DestroyImmediate(target);
        }
    }
}
