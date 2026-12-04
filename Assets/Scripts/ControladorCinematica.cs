
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class ControladorCinematica : MonoBehaviour
{
    public GameObject panelNegro;
    public Image imagenCinematica;
    public Sprite[] imagenes;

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

        // Forzar el color negro del fondo
        fondoNegro.color = Color.black;

        // Mantener el Sprite del fondo para que se dibuje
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
        cinematicaActiva = true;
        imagenActual = 0;

        grupoNegro.alpha = 0;
        fondoNegro.color = Color.black;

        panelNegro.SetActive(true);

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

        // Avanzar imágenes con ESPACIO
        while (true)
        {
            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                imagenActual++;

                if (imagenActual >= imagenes.Length)
                    break;

                imagenCinematica.sprite = imagenes[imagenActual];
            }

            yield return null;
        }

        imagenCinematica.enabled = false;

        // Recuperar el escenario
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

        Time.timeScale = 1;

        cinematicaActiva = false;
        finalizada = true;
    }
}
