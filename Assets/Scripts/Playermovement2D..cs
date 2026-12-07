//using UnityEngine;
//using UnityEngine.InputSystem; // Requerido para el Input System

//public class PlayerMovement2D : MonoBehaviour
//{
//    [Header("Configuración de Movimiento")]
//    [SerializeField] private float moveSpeed = 5f;   // Velocidad horizontal
//    [SerializeField] private float jumpForce = 12f;  // Fuerza impulsora del salto

//    [Header("Detección de Suelo")]
//    [SerializeField] private Transform groundCheck;  // Punto en los pies del jugador para verificar el suelo
//    [SerializeField] private float checkRadius = 0.2f; // Radio del círculo de detección
//    [SerializeField] private LayerMask groundLayer;  // Capa asociada al suelo

//    private Vector2 movementInput;
//    private Rigidbody2D rb;
//    private bool isGrounded; // Define si el personaje está tocando el suelo o no

//    Variable para guardar el punto de inicio(Spawn)
//    private Vector3 startPosition;

//    private void Awake()
//    {
//        Obtenemos la referencia al componente Rigidbody2D adjunto al GameObject
//       rb = GetComponent<Rigidbody2D>();
//    }

//    private void Start()
//    {
//        Guardamos la posición exactade donde inicia el Player al dar Play
//       startPosition = transform.position;
//    }

//    private void Update()
//    {
//        Comprobamos si el punto 'groundCheck' toca algún objeto con la capa 'groundLayer'
//        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
//    }

//    Método invocado automáticamente por Player Input(Send Messages) para la acción 'Move'
//    public void OnMove(InputValue value)
//    {
//        Lee el valor en Vector2 recibido desde el Input Action
//        movementInput = value.Get<Vector2>();
//    }

//    Método invocado automáticamente por Player Input(Send Messages) para la acción 'Jump'
//    public void OnJump(InputValue value)
//    {
//        Solo saltamos si el botón fue presionado Y el jugador está en el suelo
//        if (value.isPressed && isGrounded)
//        {
//            Aplica una velocidad vertical instantánea preservando el movimiento en X
//            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
//        }
//    }

//    private void FixedUpdate()
//    {
//        Aplicamos la velocidad horizontal manteniendo la velocidad en Y
//        para no sobreescribir la aceleración producida por la gravedad.
//        rb.linearVelocity = new Vector2(movementInput.x * moveSpeed, rb.linearVelocity.y);
//    }

//    Método para regresar al inicio(Respawn)
//    public void Respawn()
//    {
//        Teletransportamos al Player a su posición inicial
//        transform.position = startPosition;

//        Reiniciamos la velocidad acumulada para evitar inercias al reaparecer
//        if (rb != null)
//        {
//            rb.linearVelocity = Vector2.zero;
//        }
//    }

//    Detección cuando el Player entra en contacto con una trampa física(Collision)
//    private void OnCollisionEnter2D(Collision2D collision)
//    {
//        Verificamos si el objeto tocado tiene el Tag "Trap" o el nombre de tu objeto
//        if (collision.gameObject.CompareTag("Trap") || collision.gameObject.name.Contains("ON(16x32)_0"))
//        {
//            Respawn();
//        }
//    }

//    Detección en caso de que el BoxCollider de la trampa sea un Trigger(Is Trigger activado)
//    private void OnTriggerEnter2D(Collider2D collider)
//    {
//        if (collider.CompareTag("Trap") || collider.gameObject.name.Contains("ON(16x32)_0"))
//        {
//            Respawn();
//        }
//    }

//    Permite visualizar el círculo de detección en la pestaña 'Scene' para facilitar el ajuste
//    private void OnDrawGizmosSelected()
//    {
//        if (groundCheck != null)
//        {
//            Gizmos.color = Color.red;
//            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
//        }
//    }
//}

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