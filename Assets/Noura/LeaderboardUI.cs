using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    public TMP_Text highScoreText;
    public TMP_Text scoresListText;

    void OnEnable()
    {
        // Highest score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = highScore.ToString();

        // Score history
        string scores = PlayerPrefs.GetString("Scores", "");
        string[] splitScores = scores.Split(',');

        scoresListText.text = "";
        foreach (string s in splitScores)
        {
            if (!string.IsNullOrEmpty(s))
                scoresListText.text += s + "\n";
        }
    }
}
