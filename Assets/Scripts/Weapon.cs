using UnityEngine;
using TMPro;

public class Weapon : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    public int maxAmmo = 6;
    public float fireCooldown = 0.2f;
    public int damage = 2;

    private int currentAmmo;
    private float nextFireTime;

    public static int currentDamage;

    [Header("UI & Recoil")]
    public TextMeshProUGUI reloadPromptText;
    public CameraFunction recoilScript;

    private Vector3 currentTarget;

    void Start()
    {
        currentDamage = damage;
        currentAmmo = maxAmmo;
        HideReloadPrompt();
    }

    public void UpdateWeapon()
    {
        TrackTarget();

        if (currentAmmo <= 0)
        {
            ShowReloadPrompt();
        }
        else
        {
            HideReloadPrompt();
        }

        // Using Input Manager's Fire1 (typically Left Mouse) and Fire2 (typically Right Mouse)
        if (Input.GetButtonDown("Fire1") && currentAmmo > 0 && Time.time >= nextFireTime)
        {
            Shoot();
            recoilScript?.ApplyRecoil();
            nextFireTime = Time.time + fireCooldown;
        }

        if (Input.GetButtonDown("Fire2") && currentAmmo <= 0)
        {
            Invoke(nameof(Reload), 2f);
        }
    }

    public void EquipWeapon(WeaponStats stats)
    {
        if (stats == null) return;

        bulletSpeed = stats.bulletSpeed;
        fireCooldown = 1f / stats.fireRate;
        maxAmmo = stats.maxAmmo;
        bulletPrefab = stats.bulletPrefab;
        currentAmmo = stats.maxAmmo;
        damage = stats.damage;

        Weapon.currentDamage = stats.damage;
    }


    void TrackTarget()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            currentTarget = hit.point;
        }
        else
        {
            currentTarget = ray.GetPoint(100f);
        }

        if (firePoint)
        {
            Debug.DrawLine(firePoint.position, currentTarget, Color.yellow);
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        //currentDamage = damage;

        Vector3 direction = (currentTarget - firePoint.position).normalized;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));

        if (bullet.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = direction * bulletSpeed;
        }

        currentAmmo--;
        Destroy(bullet, 4f);
    }

    void Reload()
    {
        currentAmmo = maxAmmo;
        HideReloadPrompt();
    }

    void ShowReloadPrompt()
    {
        if (reloadPromptText != null && !reloadPromptText.gameObject.activeSelf)
        {
            reloadPromptText.gameObject.SetActive(true);
        }
    }

    void HideReloadPrompt()
    {
        if (reloadPromptText != null && reloadPromptText.gameObject.activeSelf)
        {
            reloadPromptText.gameObject.SetActive(false);
        }
    }
}
