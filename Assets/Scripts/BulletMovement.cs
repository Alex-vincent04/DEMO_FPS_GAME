using UnityEngine;
public class BulletMovement : MonoBehaviour
{
    public float bulletSpeed = 20f;

    void Update()
    {
        transform.Translate(Vector3.left * bulletSpeed * Time.deltaTime);
    }
}
