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
            Debug.LogWarning("UserIdPromptController: No target scene defined (Direct Play?). Defaulting to 'MainMenu_Principal'.");
            targetSceneName = "MainMenu_Principal";
            
            // Si estamos en el editor, no bloqueamos la UI para permitir pruebas
            if (!Application.isEditor)
            {
                // En build, si algo falla gravemente, volvemos al menú principal
                // Pero aquí solo estamos asignando un default, así que permitimos continuar
            }
        }

        confirmButton.onClick.AddListener(OnConfirmUserId);
        generateIdButton.onClick.AddListener(OnGenerateNewId);

        if (backButton != null)
        {
            backButton.onClick.AddListener(ReturnToMainMenu);
        }
        
        // Intentar encontrar el teclado VR si no está asignado
        if (vrKeyboard == null)
        {
            vrKeyboard = FindObjectOfType<VRKeyboard>();
        }

        // Configurar el teclado VR si está presente
        if (vrKeyboard != null)
        {
            vrKeyboard.targetInputField = userIdInputField;
            // Remover listeners previos para evitar duplicados
            vrKeyboard.onSubmit.RemoveListener(OnVRKeyboardSubmit);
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
        
        // Actualizar el teclado VR si existe para mantener sincronía
        if (vrKeyboard != null)
        {
            vrKeyboard.SetText(newId);
        }
        
        errorMessageText.text = "A new code has been generated.";
    }

    public void ReturnToMainMenu()
    {
        LoadSceneWithTransition("MainMenu_Principal");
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