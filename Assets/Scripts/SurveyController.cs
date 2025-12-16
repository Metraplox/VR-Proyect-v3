using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SurveyController : MonoBehaviour
{
    [Header("UI Referencias")]
    public Button submitButton;
    public TMP_Text feedbackText;

    [Header("Pregunta Likert - Califica la experiencia")]
    public Toggle[] likertToggles; 
    public ToggleGroup likertGroup;

    [Header("Pregunta Sí/No - ¿Repetirías la experiencia?")]
    public Toggle toggleYes;
    public Toggle toggleNo;
    public ToggleGroup repeatGroup;

    [Header("Configuración")]
    [Tooltip("Nombre de la escena a cargar después de enviar la encuesta")]
    public string mainMenuSceneName = "MainMenu";

    private int selectedLikert = 0;
    private string selectedRepeat = "";

    void Start()
    {
        submitButton.onClick.AddListener(OnSubmit);
        feedbackText.text = "";
        
        // Validar referencias
        ValidateReferences();
        
        // Asegurar que ningún toggle está seleccionado al inicio
        ResetToggles();
    }

    void ValidateReferences()
    {
        if (likertToggles == null || likertToggles.Length == 0)
        {
            Debug.LogError("[SurveyController] No se asignaron toggles Likert!");
        }
        
        if (toggleYes == null || toggleNo == null)
        {
            Debug.LogError("[SurveyController] No se asignaron toggles Yes/No!");
        }
        
        if (submitButton == null)
        {
            Debug.LogError("[SurveyController] No se asignó el botón Submit!");
        }
    }

    void ResetToggles()
    {
        // Deseleccionar todos los toggles Likert
        if (likertGroup != null)
        {
            likertGroup.SetAllTogglesOff();
        }
        
        // Deseleccionar toggles Yes/No
        if (repeatGroup != null)
        {
            repeatGroup.SetAllTogglesOff();
        }
    }

    void OnSubmit()
    {
        selectedLikert = 0;
        for (int i = 0; i < likertToggles.Length; i++)
        {
            if (likertToggles[i] != null && likertToggles[i].isOn)
            {
                selectedLikert = i + 1;
                break;
            }
        }

        if (toggleYes != null && toggleYes.isOn) 
            selectedRepeat = "Si";
        else if (toggleNo != null && toggleNo.isOn) 
            selectedRepeat = "No";
        else 
            selectedRepeat = "";

        // Validar que se completaron ambas preguntas
        if (selectedLikert == 0 || string.IsNullOrEmpty(selectedRepeat))
        {
            feedbackText.text = "Por favor, completa todas las preguntas antes de enviar.";
            feedbackText.color = Color.red;
            return;
        }

        // Guardar datos
        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.SaveSurveyData(selectedLikert, selectedRepeat);
            feedbackText.text = "¡Gracias por tu respuesta!";
            feedbackText.color = Color.green;
        }
        else
        {
            Debug.LogWarning("[SurveyController] SessionManager no encontrado, no se guardaron los datos.");
        }
         
        // Volver al menú principal
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(mainMenuSceneName);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
