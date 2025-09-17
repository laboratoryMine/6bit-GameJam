using UnityEngine;

public class NPCWalker : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform target;
    private float startDelay;

    void Start()
    {
        target = pointB;

        // Add a random delay before moving (0–2 seconds)
        startDelay = Random.Range(0f, 2f);

        // Add a small random offset so they don’t overlap exactly
        transform.position += new Vector3(Random.Range(-0.5f, 0.5f), 0, Random.Range(-0.5f, 0.5f));
    }

    void Update()
    {
        // Wait during delay
        if (startDelay > 0)
        {
            startDelay -= Time.deltaTime;
            return;
        }

        // Move towards the target
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Switch target if reached
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            target = target == pointA ? pointB : pointA;
            transform.LookAt(target);
        }
    }
}
