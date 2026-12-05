
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ControladorMunicion : MonoBehaviour
{
    [Header("Configuracion inicial")]
    public int balasMaximas = 30;
    public int balasActuales = 30;
    public int cartuchos = 2;

    [Header("Interfaz")]
    public TMP_Text contadorMunicion;

    [Header("Inventario")]
    public ControladorInventario inventario;

    private void Start()
    {
        if (inventario == null)
        {
            inventario = GetComponent<ControladorInventario>();
        }

        ActualizarContador();
    }

    private void Update()
    {
        ActualizarContador();

        if (Time.timeScale == 0f)
            return;

        if (inventario == null)
            return;

        if (inventario.armaActual != "Pistola")
            return;

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestaurarContador();
        }
    }

    public bool ConsumirUnidad()
    {
        if (balasActuales <= 0)
            return false;

        balasActuales--;

        ActualizarContador();

        return true;
    }

    public void RestaurarContador()
    {
        if (cartuchos <= 0)
            return;

        if (balasActuales >= balasMaximas)
            return;

        cartuchos--;
        balasActuales = balasMaximas;

        ActualizarContador();
    }

    public void AgregarReserva(int cantidad)
    {
        cartuchos += Mathf.Max(0, cantidad);

        ActualizarContador();
    }

    public void ActualizarContador()
    {
        if (contadorMunicion == null || inventario == null)
            return;

        contadorMunicion.text =
            balasActuales + "/" + cartuchos;

        contadorMunicion.enabled =
            inventario.armaActual == "Pistola";
    }
}
