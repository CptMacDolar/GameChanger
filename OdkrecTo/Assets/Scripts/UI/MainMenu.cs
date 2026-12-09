using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string GameSceneName;

    public void StartGame()
    {
        // Load the game scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(GameSceneName);
    }

    public void ExitGame()
    {     // Exit the application
        Application.Quit();
    }
}
