using UnityEngine;

public class EndGame : MonoBehaviour
{
    public int finalScore;

    public void SaveScore()
    {
        PlayerPrefs.SetInt("LastScore", finalScore);

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (finalScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", finalScore);
        }

        string scores = PlayerPrefs.GetString("Scores", "");
        scores += finalScore.ToString() + ",";
        PlayerPrefs.SetString("Scores", scores);

        PlayerPrefs.Save();
    }
}
