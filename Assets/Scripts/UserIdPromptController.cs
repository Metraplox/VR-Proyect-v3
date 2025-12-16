using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UserIdPromptController : MonoBehaviour
{
    public TMP_InputField userIdInputField;
    public Button confirmButton;
    public Button generateIdButton;
    public TMP_Text errorMessageText;
    public Button backButton;
    
    [Header("VR Keyboard (Optional)")]
    [Tooltip("Arrastra aquí el componente VRKeyboard si lo usas")]
    public VRKeyboard vrKeyboard;

    private string targetSceneName;

    void Start()
    {
        if (SessionManager.Instance == null)
        {
            Debug.LogError("SessionManager not found. Ensure SessionManager is in a scene and marked as DontDestroyOnLoad.");
            return;
        }

        targetSceneName = MainMenuController.sceneToLoadAfterUserIdPrompt;
        if (string.IsNullOrEmpty(targetSceneName))
        {
            errorMessageText.text = "Error: No scene specified to load.";
            confirmButton.interactable = false;
            generateIdButton.interactable = false;
            if (backButton != null) backButton.interactable = false;
            Debug.LogError("UserIdPromptController does not know which scene to load next. Returning to MainMenu.");
            SceneManager.LoadScene("MainMenu");
            return;
        }

        confirmButton.onClick.AddListener(OnConfirmUserId);
        generateIdButton.onClick.AddListener(OnGenerateNewId);

        if (backButton != null)
        {
            backButton.onClick.AddListener(ReturnToMainMenu);
        }
        
        // Configurar el teclado VR si está presente
        if (vrKeyboard != null)
        {
            vrKeyboard.targetInputField = userIdInputField;
            vrKeyboard.onSubmit.AddListener(OnVRKeyboardSubmit);
        }

        errorMessageText.text = "";
    }

    void OnConfirmUserId()
    {
        string inputId = userIdInputField.text.Trim().ToUpper();

        if (string.IsNullOrEmpty(inputId) || inputId.Length != 4)
        {
            errorMessageText.text = "The code must be exactly 4 characters long.";
            return;
        }

        // Define the valid character set explicitly
        const string validChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        foreach (char c in inputId)
        {
            // Check if the character is NOT found in our valid character set
            if (!validChars.Contains(c.ToString())) // Using Contains on string for simplicity
            {
                errorMessageText.text = "The code can only contain letters (A-Z) and numbers (0-9).";
                return;
            }
        }

        SessionManager.Instance.SetUserId(inputId);
        LoadSceneWithTransition(targetSceneName);
    }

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
            SceneManager.LoadScene(sceneName);
        }
    }

    void OnGenerateNewId()
    {
        string newId = SessionManager.Instance.GenerateRandomUserId();
        userIdInputField.text = newId;
        errorMessageText.text = "A new code has been generated.";
    }

    public void ReturnToMainMenu()
    {
        LoadSceneWithTransition("MainMenu");
    }
    
    /// <summary>
    /// Método llamado cuando el usuario confirma desde el teclado VR
    /// </summary>
    void OnVRKeyboardSubmit(string inputText)
    {
        // El teclado VR ya actualiza el input field, solo necesitamos confirmar
        OnConfirmUserId();
    }
}