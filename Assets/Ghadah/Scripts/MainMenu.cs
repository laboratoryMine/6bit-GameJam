using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject leaderBoard;
    public void StartGame()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("Maha Street");
    }

    public void ShowLeaderBoard()
    {
        leaderBoard.SetActive(true);

    }
    public void CloseLeaderBoard()
    {
        leaderBoard.SetActive(false);

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}