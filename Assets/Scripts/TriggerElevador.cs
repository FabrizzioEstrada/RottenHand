
using UnityEngine;

public class TriggerElevador : MonoBehaviour
{
    public ControladorFinalNivel controladorFinal;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<Movimiento2d>() != null)
        {
            controladorFinal.EntrarElevador();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<Movimiento2d>() != null)
        {
            controladorFinal.SalirElevador();
        }
    }
}
