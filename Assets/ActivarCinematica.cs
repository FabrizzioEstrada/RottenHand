
using UnityEngine;

public class ActivarCinematica : MonoBehaviour
{
    public ControladorCinematica controlador;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controlador.IniciarCinematica();

            gameObject.SetActive(false);
        }
    }
}
