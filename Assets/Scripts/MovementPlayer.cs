using TMPro;
using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    private CharacterController controller;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintBoost = 10f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float gravity = -20f;

    [SerializeField] private Animator animator;
    public bool isWalking = false;
    public bool isSprinting = false;
    //private bool wasJumping = false;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    private Vector3 velocity;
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
        controller = GetComponent<CharacterController>();
        currentHealth = maxHealth;

        if (playerCamera == null) playerCamera = Camera.main;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleDash();
        HandleLook();
        weapon?.UpdateWeapon();
        KeySpawn();
    }

    void HandleMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;

            //if (wasJumping && animator != null)
            //{
            //    animator.SetBool("isJumping", false);
            //    wasJumping = false;
            //}
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        bool isMoving = move.magnitude > 0.1f;
        isWalking = isMoving;
        isSprinting = isMoving && Input.GetKey(KeyCode.LeftShift);

        float speed = isSprinting ? moveSpeed + sprintBoost : moveSpeed;

        Vector3 horizontalMove = move.normalized * speed;

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

            //if (animator != null)
            //{
            //    animator.SetBool("isJumping", true);
            //}

            //wasJumping = true;
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = horizontalMove + velocity;
        controller.Move(finalMove * Time.deltaTime);

        if (animator != null)
        {
            animator.SetBool("isWalking", isWalking);
            animator.SetBool("isSprinting", isSprinting);

            // Reset all direction animations
            animator.SetBool("isMovingLeft", false);
            animator.SetBool("isMovingRight", false);
            animator.SetBool("isMovingBackward", false);
            animator.SetBool("isJumping", false);

            if (Input.GetKey(KeyCode.A))
            {
                animator.SetBool("isMovingLeft", true);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                animator.SetBool("isMovingRight", true);
            }
            if (Input.GetKey(KeyCode.S))
            {
                animator.SetBool("isMovingBackward", true);
            }
            if (Input.GetKey(KeyCode.Space))
            {
                animator.SetBool("isJumping", true);
            }
        }

    }

    void HandleDash()
    {
        if (isDashing)
        {
            controller.Move(dashDirection * dashSpeed * Time.deltaTime);
            dashTimer -= Time.deltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }
        else if (Input.GetKeyDown(KeyCode.LeftAlt) && Time.time >= lastDashTime + dashCooldown)
        {
            Vector3 inputDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
            dashDirection = (transform.right * inputDir.x + transform.forward * inputDir.z).normalized;

            isDashing = true;
            dashTimer = dashDuration;
            lastDashTime = Time.time;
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
            controller.Move(knockbackForce * Time.deltaTime * knockbackDir);
            Destroy(other.gameObject);
        }
        else  if (other.CompareTag("Weapon"))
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
