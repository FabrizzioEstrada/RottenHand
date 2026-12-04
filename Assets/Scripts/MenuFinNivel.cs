
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFinNivel : MonoBehaviour
{
    public void IrSegundoNivel()
    {
        if (Application.CanStreamedLevelBeLoaded("Nivel2"))
        {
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
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuInicial");
    }
}
