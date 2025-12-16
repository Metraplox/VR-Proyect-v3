using UnityEngine;
using UnityEngine.SceneManagement;

public class SessionSceneTracker : MonoBehaviour
{
    private string currentSceneName;
    private bool sessionStarted = false;

    private void Start()
    {
        currentSceneName = SceneManager.GetActiveScene().name;
        
        // Intentar iniciar sesión inmediatamente
        TryStartSession();
    }

    private void OnEnable()
    {
        // Intentar iniciar sesión cuando se active (por si se desactivó/activó)
        if (!sessionStarted && !string.IsNullOrEmpty(currentSceneName))
        {
            TryStartSession();
        }
    }

    private void TryStartSession()
    {
        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.StartSession(currentSceneName);
            sessionStarted = true;
            Debug.Log($"[SessionSceneTracker] Session started for scene: {currentSceneName}");
        }
        else
        {
            Debug.LogWarning("[SessionSceneTracker] SessionManager not found! Session tracking will not work.");
        }
    }

    private void OnDisable()
    {
        // Terminar sesión cuando se desactive el GameObject
        EndSessionSafely();
    }

    private void OnDestroy()
    {
        // Terminar sesión cuando se destruya el GameObject
        EndSessionSafely();
    }

    private void OnApplicationQuit()
    {
        // Asegurar que se termine la sesión cuando se cierre la aplicación
        EndSessionSafely();
    }

    private void EndSessionSafely()
    {
        if (sessionStarted && SessionManager.Instance != null)
        {
            SessionManager.Instance.EndSession();
            sessionStarted = false;
            Debug.Log($"[SessionSceneTracker] Session ended for scene: {currentSceneName}");
        }
    }
}