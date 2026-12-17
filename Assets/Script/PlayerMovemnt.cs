using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(AudioSource))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Zemin Kontrolü (Ground Check)")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Yeniden Doğma (Respawn) Ayarları")]
    [SerializeField] private float fallThreshold = -4.3f;
    // Artık bu sadece oyunun "ilk" başladığı anki doğma noktası. Checkpoint alınca bu değer değişecek.
    [SerializeField] private Vector2 respawnCoordinates = new Vector2(-20.8f, 10f);

    [Header("Kamera Ayarları")]
    [SerializeField] private CinemachineCamera cam;

    [Header("Ses Efektleri")]
    [SerializeField] private AudioClip jumpSound;

    private AudioSource audioSource;
    private Rigidbody2D rb;
    private Animator animator;

    private float horizontalInput;
    private bool isFacingRight = true;
    private bool isGrounded;
    private bool isRunning;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift) && Mathf.Abs(horizontalInput) > 0f;

        if ((Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }

        Flip();
        UpdateAnimations();

        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        float currentSpeed = isRunning ? runSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(horizontalInput * currentSpeed, rb.linearVelocity.y);
    }

    // ---------------------------------------------------------
    // YENİ EKLENEN KISIM: Checkpoint Tetiklenme Kontrolü
    // ---------------------------------------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Checkpoint"))
        {
            respawnCoordinates = collision.transform.position;

            CheckpointFlag checkpointFlag = collision.GetComponent<CheckpointFlag>();

            if (checkpointFlag != null)
            {
                checkpointFlag.Activate();
            }

            Debug.Log("Checkpoint alındı: " + respawnCoordinates);
        }
    }

    private void Flip()
    {
        if (isFacingRight && horizontalInput < 0f || !isFacingRight && horizontalInput > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    private void UpdateAnimations()
    {
        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isRunning", isRunning);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    private void Respawn()
    {
        transform.position = respawnCoordinates;
        rb.linearVelocity = Vector2.zero;

        if (cam != null)
        {
            cam.PreviousStateIsValid = false;
        }
    }
}