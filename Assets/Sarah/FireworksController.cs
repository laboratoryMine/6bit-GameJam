using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireworksController : MonoBehaviour
{
    [Header("FX")]
    public GameObject fireworkPrefab;
    public List<Transform> spawnPoints = new List<Transform>();
    public int bursts = 8;           
    public float interval = 0.35f;   

    public void PlaySequence()
    {
        StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        if (fireworkPrefab == null || spawnPoints.Count == 0) yield break;

        for (int i = 0; i < bursts; i++)
        {
            Transform p = spawnPoints[Random.Range(0, spawnPoints.Count)];
            Instantiate(fireworkPrefab, p.position, Quaternion.identity);
            yield return new WaitForSecondsRealtime(interval);
        }
    }
}
