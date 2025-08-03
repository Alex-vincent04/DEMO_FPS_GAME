using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class AutoWeapon : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float rotationSpeed = 5f;

    [Header("Shooter Settings")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float shootDistance = 15f;
    [SerializeField] private float fireRate = 1f;
    private float nextFireTime;
    [SerializeField] private int maxHp =10;
    [SerializeField] private int currentHp;

    private void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }       
        currentHp = maxHp;
    }

    private void Update()
    {
        LookAt();
        float distanceToPlayer = Vector3.Distance(player.position, transform.position);
        if (distanceToPlayer <= shootDistance && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    private void LookAt()
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        directionToPlayer.y = 0;

        Debug.DrawRay(transform.position, directionToPlayer * 5f, Color.red);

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

    void Die()
    {
        Destroy(transform.parent.gameObject);
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            currentHp--;
            Destroy(other.gameObject);

            if (currentHp <= 0)
            {
                Die();
            }
        }
    }

}
