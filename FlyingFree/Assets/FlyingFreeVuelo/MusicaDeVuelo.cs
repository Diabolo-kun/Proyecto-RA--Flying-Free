using UnityEngine;

internal sealed class MusicaDeVuelo
{
    readonly AudioSource fuente;
    readonly AudioClip menu;
    readonly AudioClip[] temas;
    readonly int[] orden;
    int siguiente, ultimo = -1;

    internal MusicaDeVuelo(GameObject padre)
    {
        fuente=padre.AddComponent<AudioSource>();
        fuente.playOnAwake=false;
        fuente.loop=true;
        fuente.volume=.30f;
        menu=Resources.Load<AudioClip>("Musica/Menu_Papel_y_parque");
        temas=new[] {
            Resources.Load<AudioClip>("Musica/Vuelo_Avenida"),
            Resources.Load<AudioClip>("Musica/Vuelo_Entre_tejados"),
            Resources.Load<AudioClip>("Musica/Vuelo_La_ribera")
        };
        orden=new int[temas.Length];
        siguiente=orden.Length;
    }

    internal void Menu()
    {
        if(fuente.clip!=menu || !fuente.isPlaying) Reproducir(menu,.32f);
    }

    internal void Intento()
    {
        if(siguiente>=orden.Length)
        {
            for(int i=0;i<orden.Length;i++) orden[i]=i;
            for(int i=orden.Length-1;i>0;i--)
            {
                int j=Random.Range(0,i+1);
                (orden[i],orden[j])=(orden[j],orden[i]);
            }
            if(orden.Length>1 && orden[0]==ultimo) (orden[0],orden[1])=(orden[1],orden[0]);
            siguiente=0;
        }
        ultimo=orden[siguiente++];
        Reproducir(temas[ultimo],.27f);
    }

    internal void Pausar(bool pausa)
    {
        if(pausa) fuente.Pause();
        else fuente.UnPause();
    }

    void Reproducir(AudioClip clip,float volumen)
    {
        fuente.Stop();
        fuente.clip=clip;
        fuente.volume=volumen;
        if(clip) fuente.Play();
    }
}
