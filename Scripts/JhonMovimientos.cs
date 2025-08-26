using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadMovimiento = 5f;
    [SerializeField] private float velocidadCorrer = 8f;
    [SerializeField] private float fuerzaSalto = 12f;
    
    [Header("Componentes")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    
    [Header("Configuración")]
    [SerializeField] private float radioGroundCheck = 0.2f;
    
    private bool estaEnSuelo;
    private bool estaCorriendo;
    private float velocidadActual;
    private float movimientoHorizontal;
    
    void Start()
    {
        // Obtener el Rigidbody2D si no está asignado
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
            
        // Crear el punto de verificación de suelo si no existe
        if (groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.SetParent(transform);
            groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheck = groundCheckObj.transform;
        }
        
        velocidadActual = velocidadMovimiento;
    }
    
    void Update()
    {
        // Input del jugador
        movimientoHorizontal = Input.GetAxisRaw("Horizontal");
        
        // Verificar si está en el suelo
        estaEnSuelo = Physics2D.OverlapCircle(groundCheck.position, radioGroundCheck, groundLayer);
        
        // Correr con Shift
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
        
        // Salto con W o Space
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && estaEnSuelo)
        {
            Saltar();
        }
        
        // Aplicar movimiento
        Mover();
    }
    
    void Mover()
    {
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
    
    void Saltar()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
    }
    
    // Método para dibujar el gizmo del ground check en el editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, radioGroundCheck);
        }
    }
}


