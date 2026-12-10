using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string GameSceneName;
    [SerializeField] private string MainMenuSceneName;
    [SerializeField] private bool PauseTime;


    public void StartGame()
    {
        // Load the game scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(GameSceneName);
    }

    public void ExitToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(MainMenuSceneName);
    }

    public void ExitGame()
    {     // Exit the application
        Application.Quit();
    }

    void OnEnable()
    {
        if(PauseTime)
            Time.timeScale = 0.0f;
    }

    void OnDisable()
    {
        Time.timeScale = 1.0f;
    }
}
