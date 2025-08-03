using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Required for UI Text (or TMPro for TextMeshPro)
using Unity.VisualScripting;
using TMPro;

public class BulletShooter : MonoBehaviour
{
    public GameObject Bullet;
    public Transform firePoint;
    public int BulletRemaining;
    //public float BulletSpeed = 20f;
    public bool hasBullets = true;

    public TextMeshProUGUI reloadPromptText;

    void Start()
    {
        // Hide the reload prompt at start
        if (reloadPromptText != null)
        {
            reloadPromptText.gameObject.SetActive(false);
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(Bullet, firePoint.position, firePoint.rotation);
        //bullet.transform.Translate(Vector3.left * BulletSpeed * Time.deltaTime);
        BulletRemaining--;
        Destroy(bullet, 5f);
    }

    void Update()
    {
        // Check if bullets are depleted
        if (BulletRemaining <= 0)
        {
            hasBullets = false;
            // Show reload prompt
            if (reloadPromptText != null)
            {
                reloadPromptText.gameObject.SetActive(true);
            }
        }
        else
        {
            // Hide reload prompt if bullets are available
            if (reloadPromptText != null)
            {
                reloadPromptText.gameObject.SetActive(false);
            }
        }

        if (Input.GetButtonDown("Fire1") && hasBullets)
        {
            Shoot();
        }

        if (Input.GetButtonDown("Fire2") && !hasBullets)
        {
            Invoke("Reload", 2f);
        }


    }

    void Reload()
    {
        BulletRemaining = 6;
        hasBullets = true;
        // Hide reload prompt after reloading
        if (reloadPromptText != null)
        {
            reloadPromptText.gameObject.SetActive(false);
        }
    }
}