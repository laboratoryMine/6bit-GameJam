using UnityEngine;

public class GreenGuy : MonoBehaviour
{

    public float baseSpeed = 5f;
    public float laneWidth = 1f; 
    public float sideMoveSpeed = 2f;

    public float checkDistance = 2f;
    public float newTargetCooldown = 0.5f;

    float moveSpeed;
     float targetX;
    float lastTargetTime;


    Animator anim;
    Rigidbody rb;

    Vector3 startPos;
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        startPos = transform.position;

    }
    public void Initialize(float difficultyMulti)
    {
        moveSpeed = baseSpeed * difficultyMulti;
        PickNewTarget();
    }

    private void FixedUpdate()
    {


        rb.linearVelocity = transform.forward * moveSpeed;

        float newX = Mathf.MoveTowards(transform.position.x, targetX, sideMoveSpeed * Time.fixedDeltaTime);

        Vector3 lateralMove = new Vector3(newX - transform.position.x, 0, 0);
        if (lateralMove.magnitude > 0.01f)
        {
            if (!Physics.Raycast(transform.position, lateralMove.normalized, lateralMove.magnitude + 0.2f))
            {
                rb.position = new Vector3(newX, transform.position.y, rb.position.z);
            }
            else
            {
                PickNewTarget();
            }
        }
    }

    void PickNewTarget()
    {
        targetX = startPos.x + Random.Range(-laneWidth, laneWidth);
        lastTargetTime = Time.time;
    }
}
