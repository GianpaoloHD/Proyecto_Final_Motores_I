using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Detección de Suelo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Sistema de Vidas")]
    [SerializeField] private GameManager gameManager;

    private Vector2 movementInput;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isDead = false;
    private SpriteRenderer spriteRenderer;

    private Vector3 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("No se encontró GameManager en esta escena.");
        }
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (isDead || (gameManager != null && gameManager.IsGameOver()))
            return;

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            checkRadius,
            groundLayer
        );
    }

    public void OnMove(InputValue value)
    {
        if (gameManager == null)
        {
            Debug.LogError("No has asignado el GameManager al Player.");
            return;
        }
        if (isDead || gameManager.IsGameOver())
            return;

        movementInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (gameManager == null)
        {
            Debug.LogError("No has asignado el GameManager al Player.");
            return;
        }

        if (isDead || gameManager.IsGameOver())
            return;

        if (value.isPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            // SONIDO DE SALTO
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayJump();
        }
    }
    private void FixedUpdate()
    {
        if (isDead || gameManager.IsGameOver())
            return;

        rb.linearVelocity = new Vector2(
            movementInput.x * moveSpeed,
            rb.linearVelocity.y
        );

        // Voltear el sprite dependiendo de la dirección
        if (movementInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (movementInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    public void Respawn()
    {
        if (isDead || gameManager.IsGameOver())
            return;

        isDead = true;

        bool gameEnded = gameManager.LoseLife();

        movementInput = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        if (!gameEnded)
        {
            transform.position = startPosition;
            rb.linearVelocity = Vector2.zero;

            isDead = false;
        }
        else
        {
            rb.simulated = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (isDead || gameManager.IsGameOver())
            return;

        // TRAMPAS
        if (collider.CompareTag("Trap"))
        {
            Respawn();
        }

        // VIDAS
        else if (collider.CompareTag("Life"))
        {
            bool collected = gameManager.AddLife();

            if (collected)
            {
                Destroy(collider.gameObject);
            }
        }

        // DOCUMENTOS
        else if (collider.CompareTag("Document"))
        {
            DocumentCollectible document =
                collider.GetComponent<DocumentCollectible>();

            if (document != null)
            {
                gameManager.CollectDocument(
                    document.DocumentID,
                    document.gameObject
                );
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(
                groundCheck.position,
                checkRadius
            );
        }
    }

    public void RestartPlayer()
    {
        // Reactivar la física por si estaba desactivada
        rb.simulated = true;

        // Restaurar posición inicial
        transform.position = startPosition;

        // Eliminar velocidad acumulada
        rb.linearVelocity = Vector2.zero;

        // Restaurar controles
        movementInput = Vector2.zero;

        // Permitir movimiento nuevamente
        isDead = false;
    }
}