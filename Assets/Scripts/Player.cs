using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5;
    public float jumpForce = 4;
    private float move;
    private Rigidbody2D rb2D;
    private Animator animator;

    [Header("Detección de Suelo")]
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRadious = 0.1f;
    public LayerMask groundLayer;

    [Header("Sistema de Monedas")]
    private int coins;
    public TMP_Text textCoins;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip AudioGuiro; // Sonido corto (moneda o salto)
    public AudioClip musicaFondo;

    // ELIMINADO: [Header("Interfaz")] public GameObject panelDerrota;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Configuración de música de fondo
        if (audioSource != null && musicaFondo != null)
        {
            audioSource.clip = musicaFondo;
            audioSource.loop = true; 
            audioSource.Play();
        }
    }

    void Update()
    {
        // Movimiento horizontal
        move = Input.GetAxisRaw("Horizontal");
        rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);

        // Voltear sprite
        if (move != 0)
            transform.localScale = new Vector3(Mathf.Sign(move) * Mathf.Abs(transform.localScale.x),
                                               transform.localScale.y,
                                               transform.localScale.z);
        
        // Salto
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }

        // Animaciones
        animator.SetBool("IsRunning", move != 0);
        animator.SetFloat("yVelocity", rb2D.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadious, groundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Colisión con Moneda
        if (collision.transform.CompareTag("Coin"))
        {
            if(audioSource != null && AudioGuiro != null) 
            {
                audioSource.PlayOneShot(AudioGuiro); 
            }

            Destroy(collision.gameObject);
            coins++;
            textCoins.text = coins.ToString();
        }

        // Colisión con Abismo (Chasm) - Reinicio INMEDIATO
        if (collision.transform.CompareTag("Chasm"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // Colisión con Barril
        if (collision.transform.CompareTag("Barrel"))
        {
            Vector2 knockbackDir = (rb2D.position - (Vector2)collision.transform.position).normalized;
            rb2D.linearVelocity = Vector2.zero;
            rb2D.AddForce(knockbackDir * 3, ForceMode2D.Impulse);

            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();

            foreach(BoxCollider2D col in colliders)
            {
                col.enabled = false;
            }
            collision.GetComponent<Animator>().enabled=true;
            Destroy(collision.gameObject, 0.5f);
        }

        // Colisión con Vida
        if (collision.transform.CompareTag("Vida"))
        {
            Destroy(collision.gameObject, 0.5f);
        }
    }

    // ELIMINADO: IEnumerator SecuenciaDerrota()
}

