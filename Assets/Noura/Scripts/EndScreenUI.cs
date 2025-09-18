using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Text;

public class EndScreenUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text highScoreValueText;    
    public TMP_Text leaderboardListText;    
    public Button restartButton;
    public Button menuButton;

    [Header("Scenes")]
    public string gameplaySceneName = "GameplayScene";
    public string menuSceneName = "MainMenu";

    const string PP_FINAL_SCORE = "FinalScore";

    void Start()
    {
       
        if (PlayerPrefs.HasKey(PP_FINAL_SCORE))
        {
            int s = PlayerPrefs.GetInt(PP_FINAL_SCORE, 0);
            ScoreService.AddScore(s);
        }

        
        if (highScoreValueText)
            highScoreValueText.text = ScoreService.GetHighScore().ToString();

        
        if (leaderboardListText)
            leaderboardListText.text = BuildChronoList();

       
        if (restartButton) restartButton.onClick.AddListener(() => SceneManager.LoadScene(gameplaySceneName));
        if (menuButton) menuButton.onClick.AddListener(() => SceneManager.LoadScene(menuSceneName));

       
        var sr = GetComponentInChildren<ScrollRect>();
        if (sr) sr.verticalNormalizedPosition = 0f; 
    }

    string BuildChronoList()
    {
        var list = ScoreService.GetByDateAscending(); 
        var sb = new StringBuilder();
        // "yyyy/MM/dd HH:mm — <score>"
        for (int i = 0; i < list.Count; i++)
            sb.Append(list[i].dateTime).Append(" — ").AppendLine(list[i].score.ToString());
        return sb.ToString();
    }
}
