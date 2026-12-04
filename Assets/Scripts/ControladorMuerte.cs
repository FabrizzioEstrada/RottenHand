
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ControladorMuerte : MonoBehaviour
{
    [Header("Elementos de la pantalla")]
    public GameObject panelMuerte;
    public Image fondoNegro;
    public GameObject imagenEstasMuerto;
    public CanvasGroup grupoImagen;

    [Header("Configuracion")]
    public float velocidadTransicion = 1f;

    [Header("Menu principal")]
    public string nombreEscenaMenu = "MenuPrincipal";

    private bool muerteIniciada = false;

    private void Start()
    {
        panelMuerte.SetActive(false);
        imagenEstasMuerto.SetActive(false);

        fondoNegro.color = Color.black;
        grupoImagen.alpha = 0;
    }

    public void IniciarMuerte()
    {
        if (muerteIniciada)
            return;

        muerteIniciada = true;

        Time.timeScale = 0f;

        panelMuerte.SetActive(true);
        imagenEstasMuerto.SetActive(false);

        StartCoroutine(TransicionMuerte());
    }

    private IEnumerator TransicionMuerte()
    {
        CanvasGroup grupoPanel = panelMuerte.GetComponent<CanvasGroup>();

        grupoPanel.alpha = 0;

        while (grupoPanel.alpha < 1)
        {
            grupoPanel.alpha = Mathf.MoveTowards(
                grupoPanel.alpha,
                1,
                Time.unscaledDeltaTime * velocidadTransicion
            );

            yield return null;
        }

        imagenEstasMuerto.SetActive(true);
        grupoImagen.alpha = 0;

        while (grupoImagen.alpha < 1)
        {
            grupoImagen.alpha = Mathf.MoveTowards(
                grupoImagen.alpha,
                1,
                Time.unscaledDeltaTime * velocidadTransicion
            );

            yield return null;
        }
    }

    public void VolverAJugar()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(nombreEscenaMenu);
    }
}
