
using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento2d : MonoBehaviour
{
    public Controles Controles;
    public Vector2 direccion;
    public Rigidbody2D rb2D;

    public float velocidadMovimiento = 5f;
    public float fuerzasalto = 5f;

    public LayerMask queesSuelo;
    public Transform controladorSuelo;
    public Vector3 dimensionesCaja;
    public bool enSuelo;

    public float vida = 100f;
    public float vidaMaxima = 100f;

    private bool recibiendoDanio;
    private bool muerto = false;

    [Header("Pantalla de muerte")]
    public ControladorMuerte controladorMuerte;

    public Animator animator;

    private bool atacando;
    private bool atacandoCuchillo;

    private ControladorInventario inventario;

    [Header("Ataque Melee Puño")]
    public Transform controladorAtaque;
    public float radioAtaque = 0.5f;
    public int danioAtaque = 20;
    public LayerMask queEsEnemigo;

    [Header("Ataque Cuchillo")]
    public float radioAtaqueCuchillo = 0.8f;
    public int danioCuchillo = 35;

    private void Awake()
    {
        Controles = new Controles();
    }

    private void Start()
    {
        inventario = GetComponent<ControladorInventario>();

        if (inventario == null)
            Debug.LogError("No se encontró ControladorInventario en el Jugador.");
    }

    private void OnEnable()
    {
        Controles.Enable();
        Controles.Movimiento.Saltar.started += AlSaltar;
    }

    private void OnDisable()
    {
        if (Controles != null)
        {
            Controles.Movimiento.Saltar.started -= AlSaltar;
            Controles.Disable();
        }
    }

    private void AlSaltar(UnityEngine.InputSystem.InputAction.CallbackContext contexto)
    {
        if (!muerto)
            Saltar();
    }

    private void Update()
    {
        if (muerto)
            return;

        direccion = Controles.Movimiento.Mover.ReadValue<Vector2>();

        if (controladorSuelo != null)
        {
            enSuelo = Physics2D.OverlapBox(
                controladorSuelo.position,
                dimensionesCaja,
                0f,
                queesSuelo
            );
        }

        if (animator != null)
        {
            animator.SetFloat("movement", Mathf.Abs(direccion.x));
            animator.SetBool("ensuelo", enSuelo);
        }

        if (direccion.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (direccion.x > 0)
            transform.localScale = new Vector3(1, 1, 1);

        // CAMBIAR ARMAS
        if (inventario != null && Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                inventario.EquiparSlotRapido(0);

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                inventario.EquiparSlotRapido(1);

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
                inventario.EquiparSlotRapido(2);

            if (Keyboard.current.digit4Key.wasPressedThisFrame)
                inventario.EquiparSlotRapido(3);
        }

        // ATACAR CON EL BOTON IZQUIERDO DEL MOUSE
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            EjecutarAccionSegunObjeto();
        }
    }

    private void FixedUpdate()
    {
        if (muerto)
            return;

        if (rb2D != null)
        {
            rb2D.linearVelocity = new Vector2(
                direccion.x * velocidadMovimiento,
                rb2D.linearVelocity.y
            );
        }
    }

    private void Saltar()
    {
        if (enSuelo && rb2D != null)
        {
            rb2D.AddForce(
                new Vector2(0, fuerzasalto),
                ForceMode2D.Impulse
            );
        }
    }

    private void EjecutarAccionSegunObjeto()
    {
        if (inventario == null || muerto)
            return;

        if (inventario.armaActual == "Puno")
            AtacarPuno();

        else if (inventario.armaActual == "Cuchillo")
            AtacarCuchillo();

        else if (inventario.armaActual == "Botiquin")
            UsarBotiquin();
    }

    private void UsarBotiquin()
    {
        if (inventario == null || muerto)
            return;

        if (inventario.cantidadBotiquines <= 0)
        {
            Debug.Log("No tienes botiquines.");
            return;
        }

        if (vida >= vidaMaxima)
        {
            Debug.Log("Tu vida ya está al máximo.");
            return;
        }

        vida = Mathf.Min(vida + 50f, vidaMaxima);

        Debug.Log("Te has curado 50 HP. Vida actual: " + vida);

        inventario.UsarBotiquin();
    }

    public void AtacarPuno()
    {
        if (muerto || atacando || atacandoCuchillo)
            return;

        atacando = true;

        if (animator != null)
            animator.SetBool("Atacando", true);

        AplicarDanioMelee(radioAtaque, danioAtaque);

        Invoke(nameof(FinAtaquePuno), 0.5f);
    }

    public void FinAtaquePuno()
    {
        atacando = false;

        if (animator != null)
            animator.SetBool("Atacando", false);
    }

    public void AtacarCuchillo()
    {
        if (muerto || atacando || atacandoCuchillo)
            return;

        atacandoCuchillo = true;

        if (animator != null)
            animator.SetBool("atacandoCuchillo", true);

        AplicarDanioMelee(radioAtaqueCuchillo, danioCuchillo);

        Invoke(nameof(FinAtaqueCuchillo), 0.4f);
    }

    public void FinAtaqueCuchillo()
    {
        atacandoCuchillo = false;

        if (animator != null)
            animator.SetBool("atacandoCuchillo", false);
    }

    private void AplicarDanioMelee(float radio, int danio)
    {
        if (controladorAtaque == null)
            return;

        Collider2D[] enemigos = Physics2D.OverlapCircleAll(
            controladorAtaque.position,
            radio,
            queEsEnemigo
        );

        foreach (Collider2D enemigo in enemigos)
        {
            EnemyController zombie =
                enemigo.GetComponentInParent<EnemyController>();

            if (zombie != null)
                zombie.RecibeDanio(transform.position, danio);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (controladorAtaque != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(controladorAtaque.position, radioAtaque);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(
                controladorAtaque.position,
                radioAtaqueCuchillo
            );
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        if (controladorSuelo != null)
        {
            Gizmos.DrawWireCube(
                controladorSuelo.position,
                dimensionesCaja
            );
        }
    }

    public void RecibeDanio(Vector2 direccion, int cantDanio)
    {
        if (muerto || recibiendoDanio)
            return;

        recibiendoDanio = true;

        vida -= cantDanio;

        if (vida <= 0)
        {
            vida = 0;
            Morir();
            return;
        }

        if (rb2D != null)
        {
            Vector2 rebote = new Vector2(
                transform.position.x - direccion.x,
                1
            ).normalized;

            rb2D.AddForce(rebote, ForceMode2D.Impulse);
        }

        Invoke(nameof(DesactivaDanio), 0.5f);
    }

    private void Morir()
    {
        if (muerto)
            return;

        muerto = true;
        direccion = Vector2.zero;

        if (rb2D != null)
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        if (controladorMuerte != null)
        {
            controladorMuerte.IniciarMuerte();
        }
        else
        {
            Debug.LogError("No se ha asignado el ControladorMuerte al jugador.");
        }

        enabled = false;
    }

    public void DesactivaDanio()
    {
        recibiendoDanio = false;
    }
}
