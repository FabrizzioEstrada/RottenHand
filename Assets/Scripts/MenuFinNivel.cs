
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFinNivel : MonoBehaviour
{
    public ControladorInventario inventarioJugador;

    public void IrSegundoNivel()
    {
        if (Application.CanStreamedLevelBeLoaded("Nivel2"))
        {
            if (inventarioJugador == null)
            {
                Debug.LogError("Falta asignar el inventario del jugador.");
                return;
            }

            inventarioJugador.GuardarInventario();

            Time.timeScale = 1f;

            SceneManager.LoadScene("Nivel2");
        }
        else
        {
            Debug.Log("El Nivel 2 aun no esta disponible.");
        }
    }

    public void IrMenuPrincipal()
    {
        DatosPartida.Reiniciar();

        Time.timeScale = 1f;

        SceneManager.LoadScene("MenuInicial");
    }
}
