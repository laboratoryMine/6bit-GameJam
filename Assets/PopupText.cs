using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class PopupText : MonoBehaviour
{
    public float moveUpSpeed = 50f;  
    public float lifetime = 1f;       

    private TextMeshProUGUI textMesh;
    private Color startColor;
    private float timer;

    void Awake()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        startColor = textMesh.color;
        timer = lifetime;
    }

    public void Setup(string message, Color color)
    {
        textMesh.text = message;
        textMesh.color = color;
        startColor = color;
        timer = lifetime;
    }

    void Update()
    {
       
        transform.Translate(Vector3.up * moveUpSpeed * Time.deltaTime);

        
        timer -= Time.deltaTime;
        float alpha = Mathf.Clamp01(timer / lifetime);
        textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

        if (timer <= 0f) Destroy(gameObject);
    }
}
