using UnityEngine;

public class ShooterEnemy : MonoBehaviour
{
    private CharacterController controller;

    [SerializeField] private float gravity = -30f;
    [SerializeField] private float rotationSpeed = 5f;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Health Settings")]
    public int maxHealth = 3;
    [SerializeField] private int currentHealth = 0;

    [Header("Shooter Settings")]
    [SerializeField] private bool canShoot = false;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float shootDistance = 15f;
    [SerializeField] private float fireRate = 1f;
    private float nextFireTime;

    [Header("Tank Settings")]
    [SerializeField] private bool canTank = false;
    [SerializeField] private float tankMoveSpeed = 2f;
    [SerializeField] private float meleeRange = 2f;
    [SerializeField] private int meleeDamage = 1;
    [SerializeField] private float meleeCooldown = 2f;
    private float nextMeleeTime;

    [Header("Shield Settings")]
    [SerializeField] private Transform Shield;
    [SerializeField] private GameObject brokenShield;
    public int shieldHealth = 10;
    [SerializeField] private int shieldDurability = 0;


    [SerializeField] private Transform player;
    //[SerializeField] private LineRenderer lineRenderer;
    //public float lineLength = 100f;


    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        currentHealth = maxHealth;
        shieldDurability = shieldHealth;
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        velocity.y = Mathf.Max(velocity.y, -50f);
        controller.Move(velocity * Time.deltaTime);

        LookAt();

        if (canTank)
        {
            Tank();
        }
        else if (canShoot)
        {
            float distanceToPlayer = Vector3.Distance(player.position, transform.position);
            if (distanceToPlayer <= shootDistance && Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + 1f / fireRate;
            }
        }
    }

    private void LookAt()
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        directionToPlayer.y = 0;

        Debug.DrawRay(transform.position, directionToPlayer * 5f, Color.red); // <== Add this

        if (directionToPlayer != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
    }


    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        if (bulletRb != null)
        {
            Vector3 shootDirection = (player.position - firePoint.position).normalized;
            bulletRb.linearVelocity = shootDirection * bulletSpeed;
            Destroy(bullet, 3f);
        }
    }

    private void Tank()
    {
        float distanceToPlayer = Vector3.Distance(player.position, transform.position);

        // Move toward player
        if (distanceToPlayer > meleeRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0;
            controller.Move(direction * tankMoveSpeed * Time.deltaTime);
        }
        else if (Time.time >= nextMeleeTime)
        {
            MeleeAttack();
            nextMeleeTime = Time.time + meleeCooldown;
        }
    }

    private void MeleeAttack()
    {
        MovementPlayer playerHealth = player.GetComponent<MovementPlayer>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(meleeDamage);
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            if (shieldDurability > 0 && canTank)
            {
                shieldDurability--;
                Destroy(other.gameObject);
                if (shieldDurability <= 0)
                {
                    GameObject shield = Instantiate(brokenShield, Shield.position, Shield.rotation);
                    Destroy(shield,3f);
                    Destroy(Shield.gameObject);
                }
            }
            else
            {
                currentHealth--;
                Destroy(other.gameObject);
            }

            if (currentHealth <= 0)
            {
                Die();
            }
        }
    }

}