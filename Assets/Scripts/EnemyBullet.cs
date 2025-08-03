using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float BulletSpeed;

    private void Update()
    {
        transform.Translate(Vector3.back * BulletSpeed * Time.deltaTime);
    }
}
