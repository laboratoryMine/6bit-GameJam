using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Text;

public class EndScreenUI : MonoBehaviour
{
    [Header("UI Refs")]
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    public TMP_Text leaderboardListText;
    public TMP_Text messageText; 

    [Header("Buttons")]
    public Button restartButton;
    public Button backToMenuButton;

    [Header("Fireworks")]
    public ParticleSystem[] fireworks;
    public float fireworksDelay = 0.6f;

    [Header("Scene Names")]
    public string gameplaySceneName = "GameplayScene";
    public string menuSceneName = "MainMenu";

    [Header("Debug")]
    public bool debugSeedIfEmpty = false;

    const string PP_FINAL_SCORE = "FinalScore";

    void Awake()
    {
        if (debugSeedIfEmpty && ScoreService.GetSorted().Count == 0)
        {
            ScoreService.AddScore(50);
            ScoreService.AddScore(120);
            ScoreService.AddScore(80);
        }
    }

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt(PP_FINAL_SCORE, 0);

        int prevHigh = ScoreService.GetHighScore();
        ScoreService.AddScore(finalScore);
        int newHigh = ScoreService.GetHighScore();

        if (finalScoreText) finalScoreText.text = finalScore.ToString();
        if (highScoreText) highScoreText.text = newHigh.ToString();
        if (leaderboardListText) leaderboardListText.text = BuildLeaderboardText();

        if (messageText)
        {
            if (finalScore == 0)
                messageText.text = "جولة غير موفقة — جرّب مرة أخرى!";
            else if (newHigh > prevHigh && finalScore == newHigh)
                messageText.text = "رقم قياسي جديد! أحسنت 👏";
            else
                messageText.text = "";
        }

        if (restartButton) restartButton.onClick.AddListener(() => SceneManager.LoadScene(gameplaySceneName));
        if (backToMenuButton) backToMenuButton.onClick.AddListener(() => SceneManager.LoadScene(menuSceneName));

        Invoke(nameof(PlayFireworks), fireworksDelay);
    }

    string BuildLeaderboardText()
    {
        var list = ScoreService.GetSorted();
        var sb = new StringBuilder();
        for (int i = 0; i < list.Count; i++)
        {
            var e = list[i];
            sb.Append(i + 1).Append(") ").Append(e.score).Append(" — ").AppendLine(e.dateTime);
        }
        return sb.ToString();
    }

    void PlayFireworks()
    {
        if (fireworks == null) return;
        foreach (var fx in fireworks) if (fx) fx.Play();
    }
}
