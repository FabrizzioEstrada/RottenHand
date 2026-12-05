
using UnityEngine;

public class SonidosJugador : MonoBehaviour
{
    [Header("Componente de audio")]
    public AudioSource audioSource;

    [Header("Efectos de sonido")]
    public AudioClip sonidoPuno;
    public AudioClip sonidoCuchillo;
    public AudioClip sonidoPistola;

    [Header("Volumen")]
    [Range(0f, 1f)]
    public float volumen = 1f;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void SonidoPuno()
    {
        Reproducir(sonidoPuno);
    }

    public void SonidoCuchillo()
    {
        Reproducir(sonidoCuchillo);
    }

    public void SonidoPistola()
    {
        Reproducir(sonidoPistola);
    }

    private void Reproducir(AudioClip sonido)
    {
        if (audioSource != null && sonido != null)
        {
            audioSource.PlayOneShot(sonido, volumen);
        }
    }
}
