
using UnityEngine;
using UnityEngine.InputSystem;

public class MunicionRecolectable : MonoBehaviour
{
    public int cantidad = 1;
    public float distanciaInteraccion = 2.5f;

    private GameObject jugador;

    private void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player");

        if (jugador == null)
        {
            jugador = GameObject.Find("Jugador");
        }
    }

    private void Update()
    {
        if (jugador == null || Time.timeScale == 0f)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            jugador.transform.position
        );

        if (distancia <= distanciaInteraccion)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                Recoger();
            }
        }
    }

    private void Recoger()
    {
        ControladorMunicion controlador =
            jugador.GetComponent<ControladorMunicion>();

        if (controlador != null)
        {
            controlador.AgregarReserva(cantidad);

            Destroy(gameObject);
        }
    }
}
