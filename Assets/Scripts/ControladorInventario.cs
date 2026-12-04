
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ControladorInventario : MonoBehaviour
{
    [Header("Interfaz")]
    public Image casillaArmaUI;

    [Header("Imagenes")]
    public Sprite imagenPuno;
    public Sprite imagenCuchillo;
    public Sprite imagenBotiquin;

    [Header("Objetos recogidos")]
    public bool tieneCuchillo = false;
    public int cantidadBotiquines = 0;

    [Header("Objeto seleccionado")]
    public string armaActual = "Puno";

    private void Start()
    {
        tieneCuchillo = false;
        cantidadBotiquines = 0;

        EquiparSlotRapido(0);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            EquiparSlotRapido(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            EquiparSlotRapido(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            EquiparSlotRapido(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            EquiparSlotRapido(3);
    }

    public void EquiparSlotRapido(int indice)
    {
        if (casillaArmaUI == null)
            return;

        switch (indice)
        {
            case 0:
                armaActual = "Puno";
                MostrarImagen(imagenPuno);
                break;

            case 1:
                if (!tieneCuchillo || imagenCuchillo == null)
                {
                    Debug.Log("No tienes cuchillo.");
                    return;
                }

                armaActual = "Cuchillo";
                MostrarImagen(imagenCuchillo);
                break;

            case 2:
                if (cantidadBotiquines <= 0 || imagenBotiquin == null)
                {
                    Debug.Log("No tienes botiquines.");
                    return;
                }

                armaActual = "Botiquin";
                MostrarImagen(imagenBotiquin);
                break;

            case 3:
                armaActual = "Vacio";
                MostrarImagen(null);
                break;
        }
    }

    private void MostrarImagen(Sprite imagen)
    {
        casillaArmaUI.sprite = imagen;
        casillaArmaUI.enabled = imagen != null;
    }

    // RECOGER OBJETOS DEL MAPA
    public void RecogerArma(string nombreObjeto, Sprite icono)
    {
        if (icono == null)
            return;

        string nombre = nombreObjeto.ToLower().Replace("í", "i");

        if (nombre.Contains("cuchillo"))
        {
            imagenCuchillo = icono;
            tieneCuchillo = true;

            Debug.Log("¡Has recogido el cuchillo!");
        }
        else if (nombre.Contains("botiquin"))
        {
            imagenBotiquin = icono;
            cantidadBotiquines++;

            Debug.Log("Botiquines disponibles: " + cantidadBotiquines);
        }
    }

    // CONSUMIR UN BOTIQUÍN
    public void UsarBotiquin()
    {
        if (cantidadBotiquines <= 0 || armaActual != "Botiquin")
            return;

        cantidadBotiquines--;

        Debug.Log("Botiquín utilizado. Te quedan: " + cantidadBotiquines);

        if (cantidadBotiquines > 0)
        {
            EquiparSlotRapido(2);
        }
        else
        {
            EquiparSlotRapido(0);
        }
    }
}
