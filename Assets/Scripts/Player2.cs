using UnityEngine;

public class Player2 : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5;
    private float move;

    [Header("Salto")]
    public float jumpForce = 4;
    private bool isGrounded;

    // Variables necesarias para detectar el suelo
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb2D;
    private Animator animator; // <--- NUEVA VARIABLE

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>(); // <--- OBTENEMOS EL COMPONENTE
    }

    void Update()
    {
        // 1. DETECCIÓN DEL SUELO
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        // 2. MOVIMIENTO HORIZONTAL
        move = Input.GetAxisRaw("Horizontal");

        rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);

        // 3. GIRO DEL PERSONAJE
        if (move != 0)
            transform.localScale = new Vector3(Mathf.Sign(move) * Mathf.Abs(transform.localScale.x),
                                               transform.localScale.y,
                                               transform.localScale.z);

        // 4. LÓGICA DE SALTO
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }

        // ---------------------------------------------------------
        // 5. CONTROL DE ANIMACIONES (NUEVO)
        // ---------------------------------------------------------

        // Avisamos al Animator si el personaje se está moviendo lateralmente
        // Si 'move' es distinto de 0, es true (corre). Si es 0, es false (quieto).
        animator.SetBool("IsRunning", move != 0);

        // Avisamos al Animator si estamos tocando el suelo
        animator.SetBool("IsGrounded", isGrounded);

        // Pasamos la velocidad vertical. 
        // Si es positiva (> 0.1) está subiendo/saltando.
        // Si es negativa (< -0.1) está cayendo.
        animator.SetFloat("yVelocity", rb2D.linearVelocity.y);
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
        }
    }
}