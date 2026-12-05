
using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento2d : MonoBehaviour
{
    public Controles Controles;
    public Vector2 direccion;
    public Rigidbody2D rb2D;

    [Header("Movimiento")]
    public float velocidadMovimiento = 5f;
    public float fuerzasalto = 5f;

    [Header("Deteccion del suelo")]
    public LayerMask queesSuelo;
    public Transform controladorSuelo;
    public Vector3 dimensionesCaja;
    public bool enSuelo;

    [Header("Vida del jugador")]
    public float vida = 100f;
    public float vidaMaxima = 100f;

    private bool recibiendoDanio;
    private bool muerto = false;

    [Header("Pantalla de muerte")]
    public ControladorMuerte controladorMuerte;

    [Header("Animaciones")]
    public Animator animator;

    private bool atacando;
    private bool atacandoCuchillo;
    private bool animandoPistola;

    private ControladorInventario inventario;
    private ControladorMunicion municion;

    [Header("Ataque Puno")]
    public Transform controladorAtaque;
    public float radioAtaque = 0.5f;
    public int danioAtaque = 20;
    public LayerMask queEsEnemigo;

    [Header("Ataque Cuchillo")]
    public float radioAtaqueCuchillo = 0.8f;
    public int danioCuchillo = 35;

    [Header("Configuracion Pistola")]
    public float duracionAnimacionPistola = 0.5f;
    public int danioPistola = 50;

    private void Awake()
    {
        Controles = new Controles();
    }

    private void Start()
    {
        inventario = GetComponent<ControladorInventario>();
        municion = GetComponent<ControladorMunicion>();

        if (rb2D == null)
            rb2D = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (inventario == null)
        {
            Debug.LogError(
                "No se encontro ControladorInventario."
            );
        }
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

        CancelInvoke(nameof(FinAtaquePuno));
        CancelInvoke(nameof(FinAtaqueCuchillo));
        CancelInvoke(nameof(FinAnimacionPistola));

        FinAtaquePuno();
        FinAtaqueCuchillo();
        FinAnimacionPistola();

        direccion = Vector2.zero;
    }

    private void AlSaltar(InputAction.CallbackContext contexto)
    {
        if (!muerto && Time.timeScale > 0f)
            Saltar();
    }

    private void Update()
    {
        if (muerto || Time.timeScale == 0f)
            return;

        direccion = Controles.Movimiento.Mover
            .ReadValue<Vector2>();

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
            animator.SetFloat(
                "movement",
                Mathf.Abs(direccion.x)
            );

            animator.SetBool("ensuelo", enSuelo);
        }

        if (direccion.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        else if (direccion.x > 0)
            transform.localScale = new Vector3(1, 1, 1);

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            EjecutarAccionSegunObjeto();
        }
    }

    private void FixedUpdate()
    {
        if (muerto || rb2D == null)
            return;

        rb2D.linearVelocity = new Vector2(
            direccion.x * velocidadMovimiento,
            rb2D.linearVelocity.y
        );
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

    // ACCION SEGUN EL INVENTARIO

    private void EjecutarAccionSegunObjeto()
    {
        if (inventario == null || muerto)
            return;

        if (atacando || atacandoCuchillo || animandoPistola)
            return;

        switch (inventario.armaActual)
        {
            case "Puno":
                AtacarPuno();
                break;

            case "Cuchillo":
                AtacarCuchillo();
                break;

            case "Botiquin":
                UsarBotiquin();
                break;

            case "Pistola":
                AnimarPistola();
                break;
        }
    }

    // BOTIQUIN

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
            Debug.Log("Tu vida ya esta al maximo.");
            return;
        }

        vida = Mathf.Min(vida + 50f, vidaMaxima);

        Debug.Log("Vida actual: " + vida);

        inventario.UsarBotiquin();
    }

    // PUNO

    public void AtacarPuno()
    {
        if (muerto || atacando ||
            atacandoCuchillo || animandoPistola)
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

    // CUCHILLO

    public void AtacarCuchillo()
    {
        if (muerto || atacando ||
            atacandoCuchillo || animandoPistola)
            return;

        atacandoCuchillo = true;

        if (animator != null)
            animator.SetBool("atacandoCuchillo", true);

        AplicarDanioMelee(
            radioAtaqueCuchillo,
            danioCuchillo
        );

        Invoke(nameof(FinAtaqueCuchillo), 0.4f);
    }

    public void FinAtaqueCuchillo()
    {
        atacandoCuchillo = false;

        if (animator != null)
            animator.SetBool("atacandoCuchillo", false);
    }

    // PISTOLA Y CONTADOR VIRTUAL

    private void AnimarPistola()
    {
        if (muerto || atacando || atacandoCuchillo ||
            animandoPistola || animator == null)
            return;

        if (inventario == null || !inventario.tienePistola)
            return;

        if (municion == null)
        {
            Debug.LogWarning(
                "No se encontro ControladorMunicion."
            );

            return;
        }

        // Actualizar el contador virtual.
        if (!municion.ConsumirUnidad())
        {
            Debug.Log("No quedan unidades disponibles.");
            return;
        }

        animandoPistola = true;

        animator.SetBool("disparandoPistola", true);

        AplicarDanioMelee(
            radioAtaqueCuchillo,
            danioPistola
        );

        Invoke(
            nameof(FinAnimacionPistola),
            duracionAnimacionPistola
        );
    }

    public void FinAnimacionPistola()
    {
        animandoPistola = false;

        if (animator != null)
            animator.SetBool("disparandoPistola", false);
    }

    // SISTEMA DE DANIO

    private void AplicarDanioMelee(float radio, int danio)
    {
        if (controladorAtaque == null)
            return;

        Collider2D[] enemigos = Physics2D.OverlapCircleAll(
            controladorAtaque.position,
            radio,
            queEsEnemigo
        );

        var enemigosProcesados =
            new System.Collections.Generic.HashSet<EnemyController>();

        foreach (Collider2D enemigo in enemigos)
        {
            EnemyController zombie =
                enemigo.GetComponentInParent<EnemyController>();

            if (zombie != null &&
                enemigosProcesados.Add(zombie))
            {
                zombie.RecibeDanio(
                    transform.position,
                    danio
                );
            }
        }
    }

    // GIZMOS

    private void OnDrawGizmosSelected()
    {
        if (controladorAtaque != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                controladorAtaque.position,
                radioAtaque
            );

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

    // RECIBIR DANIO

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

            rb2D.AddForce(
                rebote,
                ForceMode2D.Impulse
            );
        }

        Invoke(nameof(DesactivaDanio), 0.5f);
    }

    public void DesactivaDanio()
    {
        recibiendoDanio = false;
    }

    // MUERTE DEL JUGADOR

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
            Debug.LogError(
                "No se ha asignado el ControladorMuerte."
            );
        }

        enabled = false;
    }
}
