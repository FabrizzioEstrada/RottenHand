
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class ControladorCinematica : MonoBehaviour
{
    [Header("Elementos de la cinematica")]
    public GameObject panelNegro;
    public Image imagenCinematica;
    public Sprite[] imagenes;

    [Header("Jugador")]
    public Movimiento2d movimientoJugador;

    [Header("Configuracion")]
    public float velocidadOscurecer = 1f;

    private int imagenActual = 0;
    private bool cinematicaActiva = false;
    private bool finalizada = false;

    private CanvasGroup grupoNegro;
    private Image fondoNegro;

    void Start()
    {
        grupoNegro = panelNegro.GetComponent<CanvasGroup>();
        fondoNegro = panelNegro.GetComponent<Image>();

        fondoNegro.color = Color.black;
        fondoNegro.enabled = true;

        grupoNegro.alpha = 0;

        imagenCinematica.enabled = false;

        panelNegro.SetActive(false);
    }

    public void IniciarCinematica()
    {
        if (cinematicaActiva || finalizada) return;

        StartCoroutine(ReproducirCinematica());
    }

    IEnumerator ReproducirCinematica()
    {
        if (imagenes == null || imagenes.Length == 0)
        {
            Debug.LogError("No hay imagenes asignadas a la cinematica.");
            yield break;
        }

        cinematicaActiva = true;
        imagenActual = 0;

        // Desactivar el movimiento del jugador
        if (movimientoJugador != null)
        {
            movimientoJugador.enabled = false;
        }

        grupoNegro.alpha = 0;
        fondoNegro.color = Color.black;

        panelNegro.SetActive(true);

        // Detener el tiempo del juego
        Time.timeScale = 0;

        // Oscurecer la pantalla
        while (grupoNegro.alpha < 1)
        {
            grupoNegro.alpha = Mathf.MoveTowards(
                grupoNegro.alpha,
                1,
                Time.unscaledDeltaTime * velocidadOscurecer
            );

            yield return null;
        }

        // Mostrar primera imagen
        imagenCinematica.sprite = imagenes[imagenActual];
        imagenCinematica.enabled = true;

        // Pasar imagenes con ESPACIO
        while (true)
        {
            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                imagenActual++;

                if (imagenActual >= imagenes.Length)
                {
                    break;
                }

                imagenCinematica.sprite = imagenes[imagenActual];
            }

            yield return null;
        }

        // Ocultar las imagenes
        imagenCinematica.enabled = false;

        // Quitar el oscurecimiento
        while (grupoNegro.alpha > 0)
        {
            grupoNegro.alpha = Mathf.MoveTowards(
                grupoNegro.alpha,
                0,
                Time.unscaledDeltaTime * velocidadOscurecer
            );

            yield return null;
        }

        panelNegro.SetActive(false);

        // Esperar hasta que el jugador suelte ESPACIO
        while (Keyboard.current != null &&
               Keyboard.current.spaceKey.isPressed)
        {
            yield return null;
        }

        // Esperar un frame adicional
        yield return null;

        // Recuperar el tiempo del juego
        Time.timeScale = 1;

        // Devolver el movimiento al jugador
        if (movimientoJugador != null)
        {
            movimientoJugador.enabled = true;
        }

        cinematicaActiva = false;
        finalizada = true;
    }
}
