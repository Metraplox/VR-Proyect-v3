using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

/// <summary>
/// Controlador de encuesta integrada en la escena con diseño ameno y legible.
/// Se muestra como overlay en la misma escena sin cambio de escena.
/// Compatible con Meta Quest y XR Device Simulator.
/// </summary>
public class InSceneSurveyController : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject surveyCanvas;
    public Button submitButton;
    public TMP_Text feedbackText;
    public TMP_Text questionLikertText;
    public TMP_Text questionRepeatText;

    [Header("Pregunta Likert - Califica la experiencia (1-5)")]
    public Toggle[] likertToggles; 
    public ToggleGroup likertGroup;

    [Header("Pregunta Sí/No - ¿Repetirías la experiencia?")]
    public Toggle toggleYes;
    public Toggle toggleNo;
    public ToggleGroup repeatGroup;

    [Header("Eventos")]
    public UnityEvent onSurveyCompleted;

    private int selectedLikert = 0;
    private string selectedRepeat = "";
    private bool surveyCompleted = false;
    private bool uiRebuilt = false;

    void Start()
    {
        // CRÍTICO: Reconstruir UI si no tiene el componente SurveyToggleAnimator
        RebuildUIIfNeeded();

        // Ocultar encuesta al inicio
        if (surveyCanvas != null)
        {
            surveyCanvas.SetActive(false);
            Debug.Log("[InSceneSurvey] Encuesta iniciada (oculta)");
        }

        // Configurar botón - DESHABILITADO hasta que se respondan ambas preguntas
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnSubmit);
            submitButton.interactable = false;
            Debug.Log("[InSceneSurvey] Botón submit deshabilitado hasta completar ambas preguntas");
        }

        // Agregar listeners a los toggles para habilitar botón cuando se seleccionen ambas respuestas
        if (likertToggles != null)
        {
            foreach (Toggle toggle in likertToggles)
            {
                if (toggle != null)
                {
                    toggle.onValueChanged.AddListener((value) => CheckIfBothQuestionsAnswered());
                }
            }
        }

        if (toggleYes != null)
        {
            toggleYes.onValueChanged.AddListener((value) => CheckIfBothQuestionsAnswered());
        }

        if (toggleNo != null)
        {
            toggleNo.onValueChanged.AddListener((value) => CheckIfBothQuestionsAnswered());
        }

        // Validar referencias
        ValidateReferences();
        
        // Configurar textos de preguntas
        SetupQuestionTexts();
    }

    /// <summary>
    /// Reconstruye la UI si no tiene los componentes nuevos de animación
    /// </summary>
    void RebuildUIIfNeeded()
    {
        // Verificar si los toggles tienen el componente SurveyToggleAnimator
        bool needsRebuild = false;
        
        if (likertToggles != null && likertToggles.Length > 0)
        {
            if (likertToggles[0] != null)
            {
                SurveyToggleAnimator animator = likertToggles[0].GetComponent<SurveyToggleAnimator>();
                if (animator == null)
                {
                    needsRebuild = true;
                    Debug.Log("[InSceneSurvey] ⚠ UI antigua detectada, reconstruyendo con nuevas animaciones...");
                }
            }
        }

        if (needsRebuild)
        {
            SurveyUIBuilder builder = GetComponent<SurveyUIBuilder>();
            if (builder != null)
            {
                Debug.Log("[InSceneSurvey] Reconstruyendo UI con SurveyToggleAnimator...");
                builder.LoadSprites();
                builder.BuildSurveyUI();
                uiRebuilt = true;
                Debug.Log("[InSceneSurvey] ✓ UI reconstruida exitosamente con animaciones");
            }
            else
            {
                Debug.LogWarning("[InSceneSurvey] No se encontró SurveyUIBuilder para reconstruir UI");
            }
        }
        else
        {
            Debug.Log("[InSceneSurvey] UI ya tiene componentes de animación, no necesita reconstrucción");
        }
    }

    void ValidateReferences()
    {
        if (likertToggles == null || likertToggles.Length == 0)
        {
            Debug.LogWarning("[InSceneSurvey] No se asignaron toggles Likert!");
        }
        
        if (toggleYes == null || toggleNo == null)
        {
            Debug.LogWarning("[InSceneSurvey] No se asignaron toggles Yes/No!");
        }
        
        if (submitButton == null)
        {
            Debug.LogWarning("[InSceneSurvey] No se asignó el botón Submit!");
        }
    }

    void SetupQuestionTexts()
    {
        if (questionLikertText != null)
        {
            questionLikertText.text = "¿Cómo calificarías tu experiencia?";
        }

        if (questionRepeatText != null)
        {
            questionRepeatText.text = "¿Repetirías esta experiencia?";
        }

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
    }

    /// <summary>
    /// Verifica si ambas preguntas fueron respondidas y habilita el botón submit
    /// </summary>
    void CheckIfBothQuestionsAnswered()
    {
        bool likertAnswered = false;
        bool repeatAnswered = false;

        // Verificar si se seleccionó una opción Likert
        if (likertToggles != null)
        {
            foreach (Toggle toggle in likertToggles)
            {
                if (toggle != null && toggle.isOn)
                {
                    likertAnswered = true;
                    break;
                }
            }
        }

        // Verificar si se seleccionó Sí o No
        if ((toggleYes != null && toggleYes.isOn) || (toggleNo != null && toggleNo.isOn))
        {
            repeatAnswered = true;
        }

        // Habilitar botón solo si ambas están respondidas
        if (submitButton != null)
        {
            bool shouldEnable = likertAnswered && repeatAnswered;
            submitButton.interactable = shouldEnable;
            
            if (shouldEnable)
            {
                Debug.Log("[InSceneSurvey] ✓ Ambas preguntas respondidas, botón habilitado");
            }
        }
    }

    /// <summary>
    /// Muestra la encuesta en pantalla
    /// </summary>
    public void ShowSurvey()
    {
        if (surveyCanvas != null)
        {
            surveyCanvas.SetActive(true);
            ResetSurvey();
            Debug.Log("[InSceneSurvey] Encuesta mostrada.");
        }
    }

    /// <summary>
    /// Muestra la encuesta posicionándola frente a la cámara del usuario
    /// </summary>
    public void ShowSurveyInFrontOfCamera(Camera mainCamera)
    {
        if (surveyCanvas == null)
        {
            Debug.LogError("[InSceneSurvey] surveyCanvas es null!");
            return;
        }

        if (mainCamera == null)
        {
            Debug.LogWarning("[InSceneSurvey] No hay cámara, mostrando en posición actual");
            surveyCanvas.SetActive(true);
            ResetSurvey();
            return;
        }

        // CRÍTICO: Posicionar el Canvas padre (no el Panel hijo)
        Transform canvasTransform = surveyCanvas.transform.parent;
        if (canvasTransform == null)
        {
            canvasTransform = surveyCanvas.transform;
        }

        // Posicionar frente a la cámara
        Vector3 forward = mainCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();

        if (forward.magnitude < 0.1f)
        {
            forward = mainCamera.transform.forward;
        }

        float distance = 2f;
        Vector3 position = mainCamera.transform.position + forward * distance;
        position.y = mainCamera.transform.position.y;

        canvasTransform.position = position;
        canvasTransform.LookAt(mainCamera.transform.position);
        canvasTransform.Rotate(0, 180, 0);

        surveyCanvas.SetActive(true);
        ResetSurvey();
        Debug.Log($"[InSceneSurvey] ✓ Encuesta mostrada en {position}");
    }

    /// <summary>
    /// Oculta la encuesta
    /// </summary>
    public void HideSurvey()
    {
        if (surveyCanvas != null)
        {
            surveyCanvas.SetActive(false);
            Debug.Log("[InSceneSurvey] Encuesta ocultada.");
        }
    }

    /// <summary>
    /// Reinicia el estado de la encuesta
    /// </summary>
    void ResetSurvey()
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

        selectedLikert = 0;
        selectedRepeat = "";
        surveyCompleted = false;

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }

        if (submitButton != null)
        {
            submitButton.interactable = false;
        }
    }

    void OnSubmit()
    {
        // Obtener respuesta Likert
        selectedLikert = 0;
        if (likertToggles != null)
        {
            for (int i = 0; i < likertToggles.Length; i++)
            {
                if (likertToggles[i] != null && likertToggles[i].isOn)
                {
                    selectedLikert = i + 1;
                    break;
                }
            }
        }

        // Obtener respuesta Sí/No
        if (toggleYes != null && toggleYes.isOn) 
            selectedRepeat = "Si";
        else if (toggleNo != null && toggleNo.isOn) 
            selectedRepeat = "No";
        else 
            selectedRepeat = "";

        // Validar que se completaron ambas preguntas
        if (selectedLikert == 0 || string.IsNullOrEmpty(selectedRepeat))
        {
            if (feedbackText != null)
            {
                feedbackText.text = "Por favor, completa todas las preguntas antes de enviar.";
                feedbackText.color = new Color(1f, 0.4f, 0.4f, 1f); // Rojo suave
            }
            return;
        }

        // Guardar datos en CSV
        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.SaveSurveyData(selectedLikert, selectedRepeat);
            
            if (feedbackText != null)
            {
                feedbackText.text = "¡Gracias por tu respuesta!";
                feedbackText.color = new Color(0.2f, 0.8f, 0.3f, 1f); // Verde brillante
            }

            Debug.Log($"[InSceneSurvey] ✓ Encuesta guardada exitosamente en CSV - Likert: {selectedLikert}, Repetir: {selectedRepeat}");
        }
        else
        {
            Debug.LogWarning("[InSceneSurvey] SessionManager no encontrado, no se guardaron los datos.");
            
            if (feedbackText != null)
            {
                feedbackText.text = "Error al guardar. Intenta nuevamente.";
                feedbackText.color = new Color(1f, 0.6f, 0.2f, 1f); // Naranja suave
            }
        }

        surveyCompleted = true;

        // Deshabilitar botón de submit
        if (submitButton != null)
        {
            submitButton.interactable = false;
        }

        // Invocar evento de completado
        onSurveyCompleted?.Invoke();

        // Ocultar encuesta después de 2 segundos
        Invoke(nameof(HideSurvey), 2f);
    }

    public bool IsSurveyCompleted()
    {
        return surveyCompleted;
    }
}
