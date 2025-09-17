using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public GameObject endPanel;
    public GameObject pausePanel;

    private int score = 0;
    private float timeRemaining = 120f;
    private bool isGameActive = true;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (!isPaused)
                PauseGame();
            else
                ResumeGame();
        }

        if (isGameActive && !isPaused)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining < 0)
                timeRemaining = 0;

            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);

            timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);

            if (timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = score.ToString();

        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();
        //SceneManager.LoadScene("EndScreenScene");
    }

    void EndGame()
    {
        isGameActive = false;
        endPanel.SetActive(true);
        Time.timeScale = 0f;

        if (finalScoreText != null)
            finalScoreText.text = score.ToString();
    }

    void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
