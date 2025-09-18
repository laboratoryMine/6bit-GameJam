using System.Collections;
using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public LayerMask carLayer;

    public GameObject[] carPrefabs;

    public GameObject greenGuy;

    public Transform[] spawnPoints;

    public float baseSpawnDelay = 2f;
    public float difficultyMultiplyier = 0.95f;// less than 1 = harder, greater than 1 = easier

    float currentDelay;

    public float carRadiuseCheck = 2f;


    [Range(0f, 1f)] public float greenGuyChance = 0.1f; // start chance
    public float greenGuyChanceIncrease = 0.01f;

    private void Start()
    {
        currentDelay = baseSpawnDelay;
        StartCoroutine(SPawnCars());

    }
    IEnumerator SPawnCars()
    {
        while (true)
        {
            yield return new WaitForSeconds(currentDelay);

            Transform spawnPos = spawnPoints[Random.Range(0, spawnPoints.Length)];

            float roll = Random.value;
            if (roll < greenGuyChance)
            {
                // Spawn GreenGuy
                GameObject guy = Instantiate(greenGuy, spawnPos.position, spawnPos.rotation);
                guy.GetComponent<GreenGuy>().Initialize(1f / currentDelay);

                // Increase chance a bit each time (max 50%)
                greenGuyChance = Mathf.Min(0.5f, greenGuyChance + greenGuyChanceIncrease);
            }
            else
            {
                // Try spawn car
                Collider[] hits = Physics.OverlapSphere(spawnPos.position, carRadiuseCheck , carLayer);
                bool occupied = false;
                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Car"))
                    {

                        float zDiff = Mathf.Abs(hit.transform.position.z - spawnPos.position.z);
                        if (zDiff < carRadiuseCheck)
                        {
                            occupied = true;
                            break;
                        }
                    }
                       
                }

                if (!occupied)
                {
                    GameObject car = Instantiate(
                        carPrefabs[Random.Range(0, carPrefabs.Length)],
                        spawnPos.position,
                        spawnPos.rotation
                    );

                    car.GetComponent<CarManager>().Initialized();
                }
            }

            currentDelay = Mathf.Max(0.5f , currentDelay *  difficultyMultiplyier);
        }
    }
    private void OnDrawGizmosSelected()
    {
        if (spawnPoints == null) return;

        Gizmos.color = Color.red;

        foreach (var spawnPos in spawnPoints)
        {
            if (spawnPos != null)
                Gizmos.DrawWireSphere(spawnPos.position, carRadiuseCheck);
        }
    }
}

