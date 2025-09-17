using UnityEngine;

public class CrowdSpawner : MonoBehaviour
{
    [Header("NPC Settings")]
    public GameObject npcPrefab;
    public int npcCount = 10;

    [Header("Waypoints")]
    public Transform[] waypoints;   // must have at least 2

    [Header("Movement Settings")]
    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    void Start()
    {
        for (int i = 0; i < npcCount; i++)
        {
            SpawnNPC();
        }
    }

    void SpawnNPC()
    {
        // Pick two random waypoints
        Transform pointA = waypoints[Random.Range(0, waypoints.Length)];
        Transform pointB = waypoints[Random.Range(0, waypoints.Length)];

        while (pointA == pointB) // make sure they’re different
            pointB = waypoints[Random.Range(0, waypoints.Length)];

        // Pick random start position (A or B)
        Transform start = (Random.value > 0.5f) ? pointA : pointB;

        // Create NPC
        GameObject npc = Instantiate(npcPrefab, start.position, Quaternion.identity);

        // Set up NPC walker
        NPCWalker walker = npc.GetComponent<NPCWalker>();
        walker.pointA = pointA;
        walker.pointB = pointB;
        walker.speed = Random.Range(minSpeed, maxSpeed);

        npc.transform.LookAt(walker.pointB);
    }
}
