using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SocialPlatforms.Impl;

public class Enemy : MonoBehaviour
{
    public Transform target;
    public GameObject bullet;
    public Transform firePoint;
    public GameObject Drop;

    //public Transform patrolPointA;
    //public Transform patrolPointB;
    public float enemySpeed = 4f;
    public float rotateSpeed = 10f;
    public float followDistance = 5f;
    public float lookDistance = 5f; 
    public int enemyLife = 3;

    public bool canMelee = false;
    public float meleeRange = 2f;
    public int meleeDamage = 2;
    public float nextMeleeTime = 2f;

    public bool canShoot;
    public float shootRange = 2f;
    public int shootDamage = 1;
    public float nextShotTime = 1f;

    //private bool movingToA = true;
    private float distanceToPlayer;
    private bool inRange = false;

    //public GameObject scoreText;
    //public PlayerMovement playerScript;

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        CalculateDistance();

        if (distanceToPlayer <= followDistance)
        {
            EnemyFollow();
        }
        //else
        //{
        //    Patrol();
        //}

        if (distanceToPlayer <= lookDistance)
        {
            LookAtPlayer();
        }

        if(canMelee)
        {
            MeleeAttack();
        }
        if (canShoot)
        {
            shoot();
        }

        //scoreText.GetComponent<TMP_Text>().text = "Score: " + score;
    }

    void CalculateDistance()
    {
        distanceToPlayer = Vector3.Distance(transform.position, target.position);
        distanceToPlayer = Vector3.Distance(transform.position, target.position);

        if (distanceToPlayer <= 21f && !inRange)
        {
            Debug.Log("ALERT");
            inRange = true;
        }
        else if (distanceToPlayer > 20f)
        {
            Debug.Log("SAFE");
            inRange = false;
        }
    }

    //void Patrol()
    //{
    //    Transform targetPoint = movingToA ? patrolPointA : patrolPointB;

    //    transform.position = Vector3.MoveTowards(
    //        transform.position,
    //        targetPoint.position,
    //        enemySpeed * Time.deltaTime
    //    );

    //    Vector3 direction = (targetPoint.position - transform.position).normalized;
    //    if (direction != Vector3.zero)
    //    {
    //        Quaternion lookRotation = Quaternion.LookRotation(direction);
    //        transform.rotation = Quaternion.Slerp(
    //            transform.rotation,
    //            lookRotation,
    //            Time.deltaTime * rotateSpeed
    //        );
    //    }

    //    float distanceToTarget = Vector3.Distance(transform.position, targetPoint.position);
    //    if (distanceToTarget < 0.1f)
    //    {
    //        movingToA = !movingToA;
    //    }
    //}

    void EnemyFollow()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            enemySpeed * Time.deltaTime
        );
    }

    void LookAtPlayer()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                Time.deltaTime * rotateSpeed
            );
        }
    }

    void MeleeAttack()
    {
        if (distanceToPlayer <= meleeRange && Time.time >= nextMeleeTime)
        {
            nextMeleeTime = Time.time + 2f;
            PlayerMovement playerHealth = target.GetComponent<PlayerMovement>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(meleeDamage);
            }
        }
    }

    void shoot()
    {
        if (distanceToPlayer <= shootRange && Time.time >= nextShotTime)
        {
            GameObject bullets = Instantiate(bullet, firePoint.position, Quaternion.identity);
            Destroy(bullets, 2f);
            nextShotTime = Time.time + 2f;
            PlayerMovement playerHealth = target.GetComponent<PlayerMovement>();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            enemyLife--;
            Destroy(other.gameObject);
            if (enemyLife <= 0)
            {
                GameObject drops = Instantiate(Drop, transform.position, Quaternion.identity);
                //playerScript.UpdateScore();
                Die();
            }
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}