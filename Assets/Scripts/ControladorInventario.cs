
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ControladorInventario : MonoBehaviour
{
    [Header("Interfaz")]
    public Image casillaArmaUI;

    [Header("Imagenes")]
    public Sprite imagenPuno;
    public Sprite imagenCuchillo;
    public Sprite imagenBotiquin;
    public Sprite imagenPistola;

    [Header("Objetos recogidos")]
    public bool tieneCuchillo = false;
    public int cantidadBotiquines = 0;
    public bool tienePistola = false;

    [Header("Objeto seleccionado")]
    public string armaActual = "Puno";

    private void Start()
    {
        tienePistola = false;

        string escenaActual = SceneManager.GetActiveScene().name;

        if (escenaActual == "Nivel2" && DatosPartida.tieneDatos)
        {
            CargarInventario();
        }
        else
        {
            DatosPartida.Reiniciar();

            tieneCuchillo = false;
            cantidadBotiquines = 0;

            EquiparSlotRapido(0);
        }
    }

    private void Update()
    {
        if (Keyboard.current == null || Time.timeScale == 0f)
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
                if (!tienePistola || imagenPistola == null)
                {
                    Debug.Log("No tienes pistola.");
                    return;
                }

                armaActual = "Pistola";
                MostrarImagen(imagenPistola);
                break;
        }
    }

    private void MostrarImagen(Sprite imagen)
    {
        if (casillaArmaUI == null)
            return;

        casillaArmaUI.sprite = imagen;
        casillaArmaUI.enabled = imagen != null;
    }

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
        else if (nombre.Contains("pistola"))
        {
            imagenPistola = icono;
            tienePistola = true;

            EquiparSlotRapido(3);

            Debug.Log("¡Has recogido la pistola!");
        }
    }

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

    public void GuardarInventario()
    {
        DatosPartida.tieneDatos = true;

        DatosPartida.tieneCuchillo = tieneCuchillo;
        DatosPartida.cantidadBotiquines = cantidadBotiquines;

        DatosPartida.imagenCuchillo = imagenCuchillo;
        DatosPartida.imagenBotiquin = imagenBotiquin;

        DatosPartida.armaActual = armaActual;

        Debug.Log("Inventario guardado correctamente.");
    }

    private void CargarInventario()
    {
        tieneCuchillo = DatosPartida.tieneCuchillo;
        cantidadBotiquines = DatosPartida.cantidadBotiquines;

        imagenCuchillo = DatosPartida.imagenCuchillo;
        imagenBotiquin = DatosPartida.imagenBotiquin;

        EquiparSlotRapido(0);

        switch (DatosPartida.armaActual)
        {
            case "Cuchillo":
                EquiparSlotRapido(1);
                break;

            case "Botiquin":
                EquiparSlotRapido(2);
                break;
        }

        Debug.Log("Inventario recuperado correctamente.");
    }
}
