
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetoRecolectable : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    public string nombreArma = "Cuchillo";
    public Sprite iconoArma;
    public float distanciaInteraccion = 2.5f;

    private Transform jugador;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj == null)
        {
            playerObj = GameObject.Find("Jugador");
        }

        if (playerObj != null)
        {
            jugador = playerObj.transform;
        }
        else
        {
            Debug.LogError("No se encontró al Jugador. Revisa su Tag o nombre.");
        }
    }

    void Update()
    {
        if (jugador == null || Keyboard.current == null)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            jugador.position
        );

        if (distancia <= distanciaInteraccion)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                RecogerObjeto();
            }
        }
    }

    void RecogerObjeto()
    {
        ControladorInventario inventario =
            jugador.GetComponent<ControladorInventario>();

        if (inventario == null)
        {
            Debug.LogError("El Jugador no tiene ControladorInventario.");
            return;
        }

        inventario.RecogerArma(nombreArma, iconoArma);

        Debug.Log("¡Has recogido " + nombreArma + "!");

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            distanciaInteraccion
        );
    }
}
