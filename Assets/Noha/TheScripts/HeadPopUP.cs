using System.Collections;
using DG.Tweening;
using UnityEngine;

public class HeadPopUP : MonoBehaviour
{

    public float popOutMax = 3f;
    public float popOutmin = 1f;

    public Transform[] headPositions;

    public GameObject[] headPrefab;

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

            if (headPos.childCount == 0)
            {
                GameObject randChara = headPrefab[Random.Range(0, headPrefab.Length)];

                GameObject head = Instantiate(randChara, headPos.position, headPos.rotation, headPos);

                Vector3 startLocalPos = new Vector3(0, -0.5f, 0);
                head.transform.localPosition = startLocalPos;

      
                Destroy(head, Random.Range(5f, 8f));
            }
            //Destroy head with mouse here !! 

          

            yield return new WaitForSeconds(Random.Range(popOutmin, popOutMax));
        }
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }
}
