using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintBoost = 10f;
    [SerializeField] private float jumpForce = 5f;

    [SerializeField] private Animator animator;
    public bool isWalking = false;
    public bool isSprinting = false;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    private bool isGrounded;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = .5f;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float lastDashTime = -Mathf.Infinity;
    private Vector3 dashDirection;

    [Header("Camera Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 100f;

    [Header("Health")]
    public int maxHealth = 10;
    public int currentHealth = 0;

    [Header("Weapon")]
    public Weapon weapon;

    [Header("Collectables")]
    public int score = 0;
    public int dropValue = 0;
    public bool hasKey = false;
    public bool KeySpawner = true;
    public Transform KeyPos;
    public GameObject Key;

    [Header("UI")]
    public GameObject scoreText;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 30f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentHealth = maxHealth;

        if (playerCamera == null) playerCamera = Camera.main;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleLook();
        HandleJump();
        HandleDash();
        weapon?.UpdateWeapon();
        KeySpawn();
    }

    void FixedUpdate()
    {
        HandleMovement();
        ApplyDash();
    }

    void HandleMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        float speed = Input.GetKey(KeyCode.LeftShift) ? moveSpeed + sprintBoost : moveSpeed;

        if (!isDashing)
        {
            Vector3 targetVelocity = move.normalized * speed;
            Vector3 velocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
            rb.linearVelocity = velocity;
        }
    }

    void HandleJump()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); // reset y velocity before jump
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void HandleDash()
    {
        if (!isDashing && Input.GetKeyDown(KeyCode.LeftAlt) && Time.time >= lastDashTime + dashCooldown)
        {
            Vector3 inputDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
            dashDirection = (transform.right * inputDir.x + transform.forward * inputDir.z).normalized;

            isDashing = true;
            dashTimer = dashDuration;
            lastDashTime = Time.time;
        }
    }

    void ApplyDash()
    {
        if (isDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
            dashTimer -= Time.fixedDeltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
    }

    void KeySpawn()
    {
        if (dropValue >= 2 && KeySpawner)
        {
            Instantiate(Key, KeyPos.position, Quaternion.identity);
            KeySpawner = false;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Drop"))
        {
            Destroy(other.gameObject);
            IncreaseScore();
        }
        else if (other.CompareTag("Key"))
        {
            hasKey = true;
        }
        else if (other.CompareTag("CannonBullet"))
        {
            Vector3 knockbackDir = -transform.forward;
            rb.AddForce(knockbackDir * knockbackForce, ForceMode.Impulse);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Weapon"))
        {
            WeaponStats stats = other.GetComponent<WeaponStats>();
            if (stats != null && weapon != null)
            {
                weapon.EquipWeapon(stats);
                Destroy(other.gameObject);
            }
        }
    }

    void IncreaseScore()
    {
        score++;
        dropValue++;

        if (scoreText != null)
        {
            TMP_Text scoreTMP = scoreText.GetComponent<TMP_Text>();
            if (scoreTMP != null)
            {
                scoreTMP.text = "Score: " + score;
            }
        }
    }
}
