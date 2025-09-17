using UnityEngine;
using TMPro;

public class ClickManager : MonoBehaviour
{
    public int score = 0;                // Current score
    public int maxScore = 200;           // Maximum score (editable in Inspector)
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
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                var target = hit.collider.GetComponentInParent<ClickableTarget>();
                if (target != null)
                {
                    int newScore = score + target.scoreDelta;

                    // Clamp score so it doesn't pass maxScore or go below 0
                    score = Mathf.Clamp(newScore, 0, maxScore);

                    UpdateScoreUI();

                    string text = target.scoreDelta >= 0 ? $"+{target.scoreDelta}" : target.scoreDelta.ToString();
                    Vector3 worldPos = GetPopupWorldPos(hit, target);
                    ShowPopup(text, target.popupColor, worldPos);
                }
            }
        }
    }

    Vector3 GetPopupWorldPos(RaycastHit hit, ClickableTarget target)
    {
        if (target.popupAnchor != null) return target.popupAnchor.position;

        var rend = target.GetComponentInChildren<Renderer>();
        if (rend != null)
            return rend.bounds.center + Vector3.up * rend.bounds.extents.y * 1.1f;

        return hit.point + Vector3.up * 0.2f;
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"{score} / {maxScore}";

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
