using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameButton : MonoBehaviour
{
    [Tooltip("Scene name of the Survey menu")]
    public string surveySceneName = "Survey";

    public void FinishGameAndShowSurvey()
    {
        // Ensure game isn't paused
        Time.timeScale = 1f;

        // End the active gameplay session if any
        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.EndSession();
        }

        // Use transition manager if available
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(surveySceneName);
        }
        else
        {
            SceneManager.LoadScene(surveySceneName);
        }
    }
}
