using System;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance;

    private string csvPath;
    private string surveyCsvPath;
    private string currentUserId;
    private string sessionId;
    private DateTime startTime;
    private DateTime endTime;
    private string currentScene;
    private bool sessionActive = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            csvPath = Path.Combine(Application.persistentDataPath, "sessions.csv");
            if (!File.Exists(csvPath) || new FileInfo(csvPath).Length == 0)
            {
                File.WriteAllText(csvPath, "id_session,id_user,scene_name,start_timestamp,end_timestamp\n");
            }

            surveyCsvPath = Path.Combine(Application.persistentDataPath, "survey_results.csv");
            if (!File.Exists(surveyCsvPath) || new FileInfo(surveyCsvPath).Length == 0)
            {
                File.WriteAllText(surveyCsvPath, "id_session,id_user,scene_name,likert_score,repeat_experience,timestamp\n");
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetUserId(string id)
    {
        currentUserId = id;
        Debug.Log($"[SessionManager] ========== USER ID SET ==========\nUser ID: {currentUserId}\nInstance: {(Instance != null ? "EXISTS" : "NULL")}");
    }

    public string GenerateRandomUserId()
    {
        const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        char[] userIdChars = new char[4];
        for (int i = 0; i < 4; i++)
        {
            userIdChars[i] = chars[Random.Range(0, chars.Length)];
        }
        return new string(userIdChars);
    }

    public void StartSession(string sceneName)
    {
        string mappedName = GetMappedSceneName(sceneName);
        Debug.Log($"[SessionManager] Request to start session for '{sceneName}' (Mapped: '{mappedName}'). Active: {sessionActive}, Current: '{currentScene}'");

        // Si hay una sesión activa, terminarla antes de iniciar una nueva
        // NOTA: Eliminada la protección de duplicados para asegurar que siempre se inicie la sesión
        if (sessionActive)
        {
            Debug.Log($"[SessionManager] 🔄 Ending previous session ({currentScene}) to start new one ({mappedName}).");
            EndSession();
        }

        if (string.IsNullOrEmpty(currentUserId))
        {
            Debug.LogError($"[SessionManager] ❌❌❌ CRITICAL ERROR ❌❌❌\nNo User ID set! Cannot start session for '{sceneName}'.\ncurrentUserId is: '{currentUserId}'\nInstance exists: {(Instance != null)}\nThis object: {gameObject.name}");
            return;
        }

        sessionId = Guid.NewGuid().ToString();
        currentScene = mappedName;
        startTime = DateTime.Now;
        sessionActive = true;
        Debug.Log($"[SessionManager] ✅ Session STARTED: {mappedName} (ID: {sessionId}, User: {currentUserId}) at {startTime:HH:mm:ss}");
    }

    private string GetMappedSceneName(string originalName)
    {
        switch (originalName)
        {
            case "GetStarted_Scene": return "Mindfullness";
            case "Nivel1": return "CoquimboAyer1";
            case "SampleScene": return "CoquimboAyer2";
            default: return originalName;
        }
    }

    public void EndSession()
    {
        if (!sessionActive)
        {
            Debug.LogWarning("[SessionManager] No active session to end.");
            return;
        }

        endTime = DateTime.Now;
        TimeSpan duration = endTime - startTime;
        sessionActive = false;

        string line = $"{sessionId},{currentUserId},{currentScene},{startTime:o},{endTime:o}\n";
        
        try
        {
            File.AppendAllText(csvPath, line);
            Debug.Log($"[SessionManager] Session saved: {currentScene} | Duration: {duration.TotalMinutes:F2} minutes | File: {csvPath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SessionManager] Error saving session: {ex.Message}");
        }
    }

    public void SaveSurveyData(int likertScore, string repeatAnswer)
    {
        Debug.Log($"[SessionManager] === GUARDANDO ENCUESTA === userId={currentUserId}, sessionId={sessionId}");
        
        if (string.IsNullOrEmpty(currentUserId))
        {
            Debug.LogError("[SessionManager] ❌ No se puede guardar encuesta: currentUserId está vacío. El usuario no ingresó su código.");
            // Intentar usar un ID genérico para no perder los datos
            currentUserId = "ANONYMOUS_" + DateTime.Now.ToString("HHmmss");
            Debug.LogWarning($"[SessionManager] Usando ID temporal: {currentUserId}");
        }

        string idToUse = !string.IsNullOrEmpty(sessionId) ? sessionId : "NO_SESSION";
        string timestamp = DateTime.Now.ToString("o");
        string sceneToSave = !string.IsNullOrEmpty(currentScene) ? currentScene : "UNKNOWN_SCENE";

        string line = $"{idToUse},{currentUserId},{sceneToSave},{likertScore},{repeatAnswer},{timestamp}\n";
        
        try
        {
            File.AppendAllText(surveyCsvPath, line);
            Debug.Log($"[SessionManager] ✓ Datos de encuesta guardados en CSV: Usuario={currentUserId}, Escena={sceneToSave}, Likert={likertScore}, Repetir={repeatAnswer}");
            Debug.Log($"[SessionManager] ✓ Archivo: {surveyCsvPath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SessionManager] Error al guardar datos de encuesta: {ex.Message}");
        }
    }
}
