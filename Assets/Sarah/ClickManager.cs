using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class ClickManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public GameObject popupPrefab;
    public Canvas canvas;

    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Start()
    {
        UpdateScoreUI();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                int delta;
                Color color;

                if (!TryGetDeltaForTag(hit.collider.tag, out delta, out color))
                    return; 

                
                score += delta;
                UpdateScoreUI();

                
                string text = (delta >= 0) ? $"+{delta}" : delta.ToString();
                Vector3 worldPos = GetPopupWorldPos(hit.collider);
                ShowPopup(text, color, worldPos);

               
                
            }
        }
    }

    bool TryGetDeltaForTag(string tag, out int delta, out Color color)
    {
        switch (tag)
        {
            case "CarWithHead": delta = 5; color = Color.white; return true;
            case "GreenGuy": delta = 10; color = Color.white; return true;
            case "CarNoHead": delta = -5; color = Color.red; return true;
            case "GreenCar": delta = -10; color = Color.red; return true;
            default: delta = 0; color = Color.white; return false;
        }
    }

    Vector3 GetPopupWorldPos(Collider col)
    {
        var b = col.bounds;
        return b.center + Vector3.up * b.extents.y * 1.1f;
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"{score}";
    }

    void ShowPopup(string text, Color color, Vector3 worldPos)
    {
        if (popupPrefab == null || canvas == null || cam == null) return;

        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
        var popup = Instantiate(popupPrefab, canvas.transform);
        popup.transform.position = screenPos;

        popup.GetComponent<PopupText>().Setup(text, color);
    }
}
