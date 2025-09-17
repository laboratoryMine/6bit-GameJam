using UnityEngine;

public class PointCollect : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                switch (hit.collider.gameObject.tag)
                {
                    case "CarWithHead":
                        GameManager.Instance.AddScore(5);
                        break;

                    case "GreenGuy":
                        GameManager.Instance.AddScore(10);
                        break;

                    case "CarNoHead":
                        GameManager.Instance.AddScore(-5);
                        break;

                    case "GreenCar":
                        GameManager.Instance.AddScore(-10);
                        break;
                }
            }
        }
    }
}
