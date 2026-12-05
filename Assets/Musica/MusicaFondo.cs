
using UnityEngine;

public class MusicaFondo : MonoBehaviour
{
    public static MusicaFondo instancia;

    [Header("Componente de audio")]
    public AudioSource audioSource;

    [Header("Canciones")]
    public AudioClip musicaAmbiental;
    public AudioClip musicaJefeFinal;

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;

        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void ReproducirMusicaAmbiental()
    {
        CambiarMusica(musicaAmbiental);
    }

    public void ReproducirMusicaJefe()
    {
        CambiarMusica(musicaJefeFinal);
    }

    private void CambiarMusica(AudioClip nuevaMusica)
    {
        if (audioSource == null || nuevaMusica == null)
            return;

        if (audioSource.clip == nuevaMusica &&
            audioSource.isPlaying)
            return;

        audioSource.Stop();

        audioSource.clip = nuevaMusica;
        audioSource.loop = true;

        audioSource.Play();
    }

    public void DetenerMusica()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
