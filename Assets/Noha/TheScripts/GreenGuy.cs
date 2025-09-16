using UnityEngine;

public class GreenGuy : MonoBehaviour
{

    public float baseSpeed = 5f;
    public float laneOffsetRange = 1f; 
    public float sideMoveSpeed = 2f;

    float moveSpeed;
     float targetX;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

    }
    public void Initialize(float difficultyMulti)
    {
        moveSpeed = baseSpeed * difficultyMulti;
        targetX = transform.position.x + Random.Range(-laneOffsetRange, laneOffsetRange);
    }

    private void FixedUpdate()
    {


        rb.linearVelocity = transform.forward * moveSpeed;

        float newX = Mathf.MoveTowards(transform.position.x, targetX, sideMoveSpeed * Time.fixedDeltaTime);
        rb.position = new Vector3(newX, transform.position.y, rb.position.z);

        if (Mathf.Abs(transform.position.x - targetX) < 0.1f)
        {
            targetX = transform.position.x + Random.Range(-laneOffsetRange, laneOffsetRange);
        }
    }


}
