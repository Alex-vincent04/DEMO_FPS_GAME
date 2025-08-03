using UnityEngine;

public class WeaponStats : MonoBehaviour
{
    public string weaponName;
    public float fireRate;
    public int damage;
    public float bulletSpeed;
    public int maxAmmo;
    public GameObject bulletPrefab;

    public float recoilAmount;
    public float recoilSpeed;
    public float returnSpeed;
}
