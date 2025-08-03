using UnityEngine;

public class CubeExplosion : MonoBehaviour
{
    public GameObject GameObject;
    public GameObject Cubes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            GameObject Cube = Instantiate(Cubes, transform.position, Quaternion.identity);
            Destroy(GameObject);
            Destroy(Cube,2f);
        }
    }
}
