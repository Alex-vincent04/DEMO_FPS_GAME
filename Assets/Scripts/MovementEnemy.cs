using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private CharacterController controller;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float chaseDistance = 20f;
    [SerializeField] private float stopDistance;
    [SerializeField] private float rotationSpeed = 5f;

    // Ground check
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    // Player reference
    [SerializeField] private Transform player;

    private Vector3 velocity;
    private bool isGrounded;

    [Header("Health Settings")]
    public int maxHealth = 3;
    private int currentHealth = 0;

    [Header("Drops Settings")]
    public GameObject Drop;

    [Header("Ranged Attack")]
    public bool canShoot = false;
    public GameObject bullet;
    public float bulletSpeed;
    public Transform firePoint;
    public float shootRange = 2f;
    public int shootDamage = 1;
    public float nextShotTime = 1f;
    [SerializeField] private float distanceToPlayer;
    public int currentDamage;

    [Header("Melee Attack")]
    public bool canMelee = false;
    public float meleeRange = 2f;
    public int meleeDamage = 2;
    public float nextMeleeTime = 2f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        currentHealth = maxHealth;

        // Find player if not assigned
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            groundCheck = GameObject.FindGameObjectWithTag("Level").transform;
        }


        Debug.Log($"Enemy Start - Gravity: {gravity}, Move Speed: {moveSpeed}");
    }

    void Update()
    {
        currentDamage = Weapon.currentDamage;
        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        Debug.Log($"Enemy Is Grounded: {isGrounded}");

        // Reset velocity.y when grounded
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Calculate direction to player
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        float distanceToPlayer = Vector3.Distance(player.position, transform.position);

        // Move toward player
        Vector3 move = Vector3.zero;
        if (distanceToPlayer <= chaseDistance && distanceToPlayer > stopDistance)
        {
            directionToPlayer.y = 0;
            move = directionToPlayer * moveSpeed;
        }

        // Apply movement
        controller.Move(move * Time.deltaTime);

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, -50f);
        controller.Move(velocity * Time.deltaTime);

        // Debug falling
        if (!isGrounded)
        {
            Debug.Log($"Enemy Falling - Velocity.y: {velocity.y}, DeltaTime: {Time.deltaTime}");
        }

        if (canMelee)
        {
            stopDistance = 2;
            MeleeAttack();
        }
        else if (canShoot)
        {
            stopDistance = 5;
            shoot();
        }

        LookAt();
        CalculateDistance();
    }

    private void CalculateDistance()
    {
        distanceToPlayer = Vector3.Distance(transform.position, player.position);
    }

    private void LookAt()
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        directionToPlayer.y = 0;

        if (directionToPlayer != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void shoot()
    {
        if (distanceToPlayer <= shootRange && Time.time >= nextShotTime)
        {
            GameObject bullets = Instantiate(bullet, firePoint.position, Quaternion.identity);
            Rigidbody rb = bullets.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = firePoint.forward * bulletSpeed;
            }
            Destroy(bullets, 2f);
            nextShotTime = Time.time + 2f;
        }
    }

    void MeleeAttack()
    {
        if (distanceToPlayer <= meleeRange && Time.time >= nextMeleeTime)
        {
            nextMeleeTime = Time.time + 2f;
            MovementPlayer playerHealth = player.GetComponent<MovementPlayer>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(meleeDamage);
            }
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            if (Drop != null)
            {
                Instantiate(Drop, transform.position, Quaternion.identity);
            }

            Die();
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(currentDamage);
            Destroy(other.gameObject);
            if (currentHealth <= 0)
            {
                GameObject drops = Instantiate(Drop, transform.position, Quaternion.identity);
                //GameManager.Instance.AddScore(1);
                Die();
            }
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}