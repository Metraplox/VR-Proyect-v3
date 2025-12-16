using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Static variable to store which game scene should be loaded after the user ID prompt
    public static string sceneToLoadAfterUserIdPrompt;

    /// <summary>
    /// Carga una escena usando transiciones suaves si están disponibles.
    /// </summary>
    private void LoadSceneWithTransition(string sceneName)
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(sceneName);
        }
        else
        {
            // Fallback si no hay transición manager
            SceneManager.LoadScene(sceneName);
        }
    }

    public void LoadCoquimboAyer()
    {
        sceneToLoadAfterUserIdPrompt = "MainMenu";
        LoadSceneWithTransition("UserIdPrompt"); // Load the user ID prompt scene
    }

    public void LoadMindfulness()
    {
        sceneToLoadAfterUserIdPrompt = "GetStarted_Scene";
        LoadSceneWithTransition("UserIdPrompt"); // Load the user ID prompt scene
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game exited.");
    }
}