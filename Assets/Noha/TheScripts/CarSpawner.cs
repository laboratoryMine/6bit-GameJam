using System.Collections;
using UnityEngine;

public class CarSpawner : MonoBehaviour
{

    public GameObject[] carPrefabs;

    public GameObject greenGuy;

    public Transform[] spawnPoints;

    public float baseSpawnDelay = 2f;
    public float difficultyMultiplyier = 0.95f;// less than 1 = harder, greater than 1 = easier

    float currentDelay;

    public float carRadiuseCheck = 2f;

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
            if(roll < 0.9f)
            {
                Collider[] hits = Physics.OverlapSphere(spawnPos.position, carRadiuseCheck); // 1 = radius
                bool occupied = false;
                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Car"))
                        occupied = true;
                }

                if (!occupied)
                {
                    GameObject car = Instantiate(carPrefabs[Random.Range(0, carPrefabs.Length)], spawnPos.position,
                   spawnPos.rotation);

                    float speed = Random.Range(3f, 6f) * (1f / currentDelay);
                    car.GetComponent<CarManager>().Initialized();
                }

            }
            else
            {
              GameObject guy =   Instantiate(greenGuy, spawnPos.position, spawnPos.rotation);


                float difficultyFactor = 1f / currentDelay;
                guy.GetComponent<GreenGuy>().Initialize(difficultyFactor);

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

