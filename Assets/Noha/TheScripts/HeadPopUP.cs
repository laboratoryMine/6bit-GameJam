using System.Collections;
using UnityEngine;

public class HeadPopUP : MonoBehaviour
{

    public float popOutMax = 3f;
    public float popOutmin = 1f;

    public Transform[] headPositions;

    public GameObject headPrefab;

    private void Start()
    {
        StartCoroutine(HeadPopUp());
    }




    IEnumerator HeadPopUp()
    {
        yield return new WaitForSeconds(Random.Range(2, 4f));
        while (true)
        {

            Transform headPos = headPositions[Random.Range(0, headPositions.Length)];

            GameObject head = Instantiate(headPrefab, headPos.position, headPos.rotation, headPos);

            //Destroy head with mouse here !! 

            Destroy(head, Random.Range(2f, 4f));

            yield return new WaitForSeconds(Random.Range(popOutmin, popOutMax));
        }
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }
}
