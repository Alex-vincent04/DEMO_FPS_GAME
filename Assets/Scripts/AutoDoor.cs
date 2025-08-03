using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    public float openHeight = 6f;
    public float doorSpeed = 3f;
    public float openDistance = 5f;
    public float closeDistance = 10f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen = false;

    private Transform player;

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + Vector3.up * openHeight;

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= openDistance)
        {
            isOpen = true;
        }
        else if (distance >= closeDistance)
        {
            isOpen = false;
        }

        if (isOpen)
        {
            transform.position = Vector3.MoveTowards(transform.position, openPos, doorSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, closedPos, doorSpeed * Time.deltaTime);
        }
    }
}
