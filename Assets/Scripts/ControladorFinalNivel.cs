
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class ControladorFinalNivel : MonoBehaviour
{
    [Header("Cinematica final")]
    public GameObject panelCinematicaFinal;
    public Image imagenCinematicaFinal;
    public Sprite[] imagenes;

    [Header("Elevador")]
    public GameObject textoElevador;
    public GameObject textoObjetivoFinal;

    [Header("Final del nivel")]
    public GameObject panelFinNivel;
    public Image imagenFinNivel;
    public float velocidadTransicion = 1f;
    public float esperaPantallaNegra = 1f;

    [Header("Jugador")]
    public Movimiento2d movimientoJugador;

    private bool cinematicaIniciada = false;
    private bool elevadorDesbloqueado = false;
    private bool jugadorEnElevador = false;
    private bool nivelFinalizado = false;

    private void Start()
    {
        panelCinematicaFinal.SetActive(false);
        panelFinNivel.SetActive(false);
        imagenFinNivel.gameObject.SetActive(false);
        textoElevador.SetActive(false);
        textoObjetivoFinal.SetActive(false);
    }

    private void Update()
    {
        if (elevadorDesbloqueado &&
            jugadorEnElevador &&
            !nivelFinalizado &&
            Time.timeScale > 0f)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                StartCoroutine(FinalizarNivel());
            }
        }
    }

    public void IniciarCinematicaFinal()
    {
        if (cinematicaIniciada || nivelFinalizado)
            return;

        if (imagenes == null || imagenes.Length == 0)
        {
            Debug.LogError("Faltan las imagenes de la cinematica final.");
            return;
        }

        if (movimientoJugador == null)
        {
            Debug.LogError("Falta asignar Movimiento Jugador.");
            return;
        }

        cinematicaIniciada = true;

        StartCoroutine(ReproducirCinematica());
    }

    private void DetenerJugador()
    {
        movimientoJugador.enabled = false;

        Rigidbody2D rb =
            movimientoJugador.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private IEnumerator ReproducirCinematica()
    {
        DetenerJugador();

        Time.timeScale = 0f;

        CanvasGroup grupo =
            panelCinematicaFinal.GetComponent<CanvasGroup>();

        grupo.alpha = 0f;

        imagenCinematicaFinal.enabled = false;

        panelCinematicaFinal.SetActive(true);

        while (grupo.alpha < 1f)
        {
            grupo.alpha = Mathf.MoveTowards(
                grupo.alpha,
                1f,
                Time.unscaledDeltaTime * velocidadTransicion
            );

            yield return null;
        }

        imagenCinematicaFinal.enabled = true;

        for (int i = 0; i < imagenes.Length; i++)
        {
            imagenCinematicaFinal.sprite = imagenes[i];

            yield return null;

            yield return new WaitUntil(() =>
                Keyboard.current != null &&
                !Keyboard.current.spaceKey.isPressed
            );

            yield return new WaitUntil(() =>
                Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame
            );

            yield return new WaitUntil(() =>
                Keyboard.current != null &&
                !Keyboard.current.spaceKey.isPressed
            );
        }

        imagenCinematicaFinal.enabled = false;

        while (grupo.alpha > 0f)
        {
            grupo.alpha = Mathf.MoveTowards(
                grupo.alpha,
                0f,
                Time.unscaledDeltaTime * velocidadTransicion
            );

            yield return null;
        }

        panelCinematicaFinal.SetActive(false);

        while (Keyboard.current != null &&
               Keyboard.current.spaceKey.isPressed)
        {
            yield return null;
        }

        yield return null;

        elevadorDesbloqueado = true;

        textoObjetivoFinal.SetActive(true);
        textoElevador.SetActive(jugadorEnElevador);

        Time.timeScale = 1f;

        movimientoJugador.enabled = true;
    }

    public void EntrarElevador()
    {
        jugadorEnElevador = true;

        if (elevadorDesbloqueado &&
            !nivelFinalizado &&
            textoElevador != null)
        {
            textoElevador.SetActive(true);
        }
    }

    public void SalirElevador()
    {
        jugadorEnElevador = false;

        if (textoElevador != null)
        {
            textoElevador.SetActive(false);
        }
    }

    private IEnumerator FinalizarNivel()
    {
        nivelFinalizado = true;

        DetenerJugador();

        textoElevador.SetActive(false);
        textoObjetivoFinal.SetActive(false);

        Time.timeScale = 0f;

        CanvasGroup grupo =
            panelFinNivel.GetComponent<CanvasGroup>();

        grupo.alpha = 0f;

        imagenFinNivel.gameObject.SetActive(false);

        panelFinNivel.SetActive(true);

        // Oscurecer completamente la pantalla.
        while (grupo.alpha < 1f)
        {
            grupo.alpha = Mathf.MoveTowards(
                grupo.alpha,
                1f,
                Time.unscaledDeltaTime * velocidadTransicion
            );

            yield return null;
        }

        // Mantener la pantalla negra.
        yield return new WaitForSecondsRealtime(
            esperaPantallaNegra
        );

        // Preparar la imagen final.
        Color colorImagen = imagenFinNivel.color;
        colorImagen.a = 0f;
        imagenFinNivel.color = colorImagen;

        imagenFinNivel.gameObject.SetActive(true);

        // Mostrar la imagen suavemente.
        while (colorImagen.a < 1f)
        {
            colorImagen.a = Mathf.MoveTowards(
                colorImagen.a,
                1f,
                Time.unscaledDeltaTime * velocidadTransicion
            );

            imagenFinNivel.color = colorImagen;

            yield return null;
        }

        Debug.Log("Nivel 1 completado.");
    }
}
