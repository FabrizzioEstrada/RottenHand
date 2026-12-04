
using UnityEngine;

public class PuntoCinematicaFinal : MonoBehaviour
{
    public ControladorFinalNivel controladorFinal;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<Movimiento2d>() != null)
        {
            controladorFinal.IniciarCinematicaFinal();
        }
    }
}
