
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class CinematicaJefe : MonoBehaviour
{
    [Header("Referencias")]
    public Movimiento2d jugador;
    public CanvasGroup canvasCinematica;
    public Image imagenCinematica;
    public GameObject jefeFinal;

    [Header("Imagenes de la cinematica")]
    public Sprite[] imagenes;

    [Header("Transiciones")]
    public float tiempoFundido = 0.5f;

    private bool cinematicaActivada = false;

    private void Start()
    {
        canvasCinematica.alpha = 0;
        canvasCinematica.interactable = false;
        canvasCinematica.blocksRaycasts = false;

        jefeFinal.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (cinematicaActivada)
            return;

        if (collision.CompareTag("Player") ||
            collision.gameObject.name == "Jugador")
        {
            cinematicaActivada = true;

            StartCoroutine(ReproducirCinematica());
        }
    }

    private IEnumerator ReproducirCinematica()
    {
        // Cambiar la musica ambiental.
        if (MusicaFondo.instancia != null)
        {
            MusicaFondo.instancia.ReproducirMusicaJefe();
        }

        jugador.enabled = false;

        if (jugador.rb2D != null)
        {
            jugador.rb2D.linearVelocity = Vector2.zero;
        }

        Time.timeScale = 0f;

        canvasCinematica.alpha = 1f;
        imagenCinematica.color = Color.white;

        for (int i = 0; i < imagenes.Length; i++)
        {
            imagenCinematica.sprite = imagenes[i];

            canvasCinematica.alpha = 1f;

            while (Keyboard.current == null ||
                   Keyboard.current.spaceKey.isPressed)
            {
                yield return null;
            }

            while (Keyboard.current == null ||
                   !Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                yield return null;
            }
        }

        while (Keyboard.current != null &&
               Keyboard.current.spaceKey.isPressed)
        {
            yield return null;
        }

        canvasCinematica.alpha = 0f;

        jefeFinal.SetActive(true);

        Time.timeScale = 1f;

        jugador.enabled = true;

        Debug.Log("Comienza el combate final.");
    }
}
