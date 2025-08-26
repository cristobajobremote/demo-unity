using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Moviemientos : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadMovimiento = 5f;
    [SerializeField] private float velocidadCorrer = 8f;
    [SerializeField] private float fuerzaSalto = 12f;
    
    [Header("Configuración")]
    [SerializeField] private LayerMask groundLayer = 1;
    [SerializeField] private float radioGroundCheck = 0.2f;
    [SerializeField] private Vector2 offsetGroundCheck = new Vector2(0, -0.5f);
    
    // Componentes
    private Rigidbody2D rb;
    private Transform groundCheck;
    
    // Estados
    private bool estaEnSuelo;
    private bool estaCorriendo;
    private float velocidadActual;
    private Vector2 movimientoInput;
    
    // Propiedades públicas para acceso desde otros scripts
    public bool EstaEnSuelo => estaEnSuelo;
    public bool EstaCorriendo => estaCorriendo;
    public float VelocidadActual => velocidadActual;
    public Vector2 MovimientoInput => movimientoInput;
    public Rigidbody2D Rigidbody => rb;
    
    void Awake()
    {
        // Obtener el Rigidbody2D (requerido por RequireComponent)
        rb = GetComponent<Rigidbody2D>();
        
        // Configurar el Rigidbody2D para mejor control
        rb.gravityScale = 3f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        
        // Crear el punto de verificación de suelo
        CrearGroundCheck();
    }
    
    void Start()
    {
        velocidadActual = velocidadMovimiento;
    }
    
    void Update()
    {
        // Verificar si está en el suelo
        VerificarSuelo();
        
        // Aplicar movimiento
        AplicarMovimiento();
        
        // Verificar correr con Shift
        VerificarCorrer();
    }
    
    // Método llamado por el nuevo Input System
    public void OnMove(InputValue value)
    {
        movimientoInput = value.Get<Vector2>();
    }
    
    // Método llamado por el nuevo Input System para salto
    public void OnJump(InputValue value)
    {
        if (value.isPressed && estaEnSuelo)
        {
            Saltar();
        }
    }
    
    void VerificarCorrer()
    {
        // Correr con Shift (mantenemos el sistema de teclas para Shift)
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            estaCorriendo = true;
            velocidadActual = velocidadCorrer;
        }
        else
        {
            estaCorriendo = false;
            velocidadActual = velocidadMovimiento;
        }
    }
    
    void VerificarSuelo()
    {
        estaEnSuelo = Physics2D.OverlapCircle(groundCheck.position, radioGroundCheck, groundLayer);
    }
    
    void AplicarMovimiento()
    {
        // Movimiento horizontal usando el nuevo Input System
        float movimientoHorizontal = movimientoInput.x;
        
        // Movimiento horizontal
        Vector2 velocidad = rb.linearVelocity;
        velocidad.x = movimientoHorizontal * velocidadActual;
        rb.linearVelocity = velocidad;
        
        // Girar el sprite según la dirección
        if (movimientoHorizontal != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(movimientoHorizontal), 1, 1);
        }
    }
    
    void CrearGroundCheck()
    {
        GameObject groundCheckObj = new GameObject("GroundCheck");
        groundCheckObj.transform.SetParent(transform);
        groundCheckObj.transform.localPosition = offsetGroundCheck;
        groundCheck = groundCheckObj.transform;
    }
    
    // Métodos públicos para control externo
    public void Saltar()
    {
        if (estaEnSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }
    }
    
    public void Saltar(float fuerzaPersonalizada)
    {
        if (estaEnSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaPersonalizada);
        }
    }
    
    public void Mover(Vector2 direccion)
    {
        movimientoInput = Vector2.ClampMagnitude(direccion, 1f);
    }
    
    public void DetenerMovimiento()
    {
        movimientoInput = Vector2.zero;
        Vector2 velocidad = rb.linearVelocity;
        velocidad.x = 0f;
        rb.linearVelocity = velocidad;
    }
    
    public void AplicarFuerza(Vector2 fuerza)
    {
        rb.AddForce(fuerza, ForceMode2D.Impulse);
    }
    
    public void CambiarVelocidad(float nuevaVelocidad)
    {
        velocidadMovimiento = nuevaVelocidad;
        if (!estaCorriendo)
        {
            velocidadActual = velocidadMovimiento;
        }
    }
    
    public void CambiarVelocidadCorrer(float nuevaVelocidad)
    {
        velocidadCorrer = nuevaVelocidad;
        if (estaCorriendo)
        {
            velocidadActual = velocidadCorrer;
        }
    }
    
    // Método para dibujar el gizmo del ground check en el editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, radioGroundCheck);
        }
        
        // Dibujar el offset del ground check
        Gizmos.color = Color.green;
        Vector3 posicionGroundCheck = transform.position + (Vector3)offsetGroundCheck;
        Gizmos.DrawWireSphere(posicionGroundCheck, radioGroundCheck);
    }
}
