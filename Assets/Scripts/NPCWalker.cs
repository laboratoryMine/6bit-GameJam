using UnityEngine;

public class NPCWalker : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform target;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        // Move towards the target
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Check if reached target
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            // Switch target
            target = target == pointA ? pointB : pointA;

            // Flip NPC to face direction
            transform.LookAt(target);
        }
    }
}
