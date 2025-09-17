using UnityEngine;

public class ClickableTarget : MonoBehaviour
{
    [Tooltip("Score change when clicked (positive or negative)")]
    public int scoreDelta = 20;

    [Tooltip("Popup color (white for correct, red for wrong)")]
    public Color popupColor = Color.white;

    [Tooltip("Optional: popup spawn point. If left empty, renderer top will be used")]
    public Transform popupAnchor;
}
