using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.UI;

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
    private bool isShowing = false; // Flag para controlar visibilidad inicial
    private GameObject panelObject; // Referencia al Panel hijo
    private bool listenerAdded = false; // Control para evitar listeners duplicados

    void Start()
    {
        // Aplicar shader de superposición para evitar oclusión por terreno
        ApplyOverlayToSelf();
        ApplyOverlayToCameraCanvas();

        // CRÍTICO: Buscar referencias automáticamente si no están asignadas
        AutoAssignReferences();

        // CRÍTICO: Reconstruir UI si no tiene el componente SurveyToggleAnimator
        RebuildUIIfNeeded();

        // Asegurar que el Canvas tenga el componente necesario para interacción VR
        EnsureCanvasRaycaster();

        // Ocultar encuesta al inicio solo si no se está mostrando explícitamente
        if (panelObject != null && !isShowing)
        {
            panelObject.SetActive(false);
            // Debug.Log("[InSceneSurvey] Panel de encuesta iniciado (oculto)");
        }
        else if (surveyCanvas != null && !isShowing)
        {
            surveyCanvas.SetActive(false);
            // Debug.Log("[InSceneSurvey] Encuesta iniciada (oculta)");
        }

        // Configurar botón - DESHABILITADO hasta que se respondan ambas preguntas
        if (submitButton != null)
        {
            // Limpiar listeners previos para evitar duplicados
            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(OnSubmit);
            listenerAdded = true;
            submitButton.interactable = false;
            // Debug.Log($"[InSceneSurvey] ✓ Botón submit configurado. Listeners: {submitButton.onClick.GetPersistentEventCount()} persistentes + listener dinámico");
        }
        else
        {
            // Debug.LogError("[InSceneSurvey] ❌ submitButton es NULL! El botón no funcionará.");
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
    /// Se llama cada vez que el componente se activa - verifica el listener del botón
    /// </summary>
    void OnEnable()
    {
        // Re-verificar listener del botón submit cuando se activa
        if (submitButton != null && !listenerAdded)
        {
            // Debug.Log("[InSceneSurvey] OnEnable: Re-agregando listener al botón submit");
            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(OnSubmit);
            listenerAdded = true;
        }
    }

    /// <summary>
    /// Busca y asigna automáticamente las referencias que no estén asignadas
    /// </summary>
    void AutoAssignReferences()
    {
        // Buscar el Panel hijo
        if (surveyCanvas != null)
        {
            Transform panelTransform = surveyCanvas.transform.Find("Panel");
            if (panelTransform != null)
            {
                panelObject = panelTransform.gameObject;
                // Debug.Log("[InSceneSurvey] Panel encontrado automáticamente");
            }
        }

        // Auto-asignar toggles Likert si están vacíos o son null
        bool needsLikertAssignment = likertToggles == null || likertToggles.Length == 0;
        if (!needsLikertAssignment)
        {
            // Verificar si todos son null
            needsLikertAssignment = true;
            foreach (var t in likertToggles)
            {
                if (t != null) { needsLikertAssignment = false; break; }
            }
        }

        if (needsLikertAssignment && surveyCanvas != null)
        {
            Transform likertGroupTransform = surveyCanvas.GetComponentInChildren<ToggleGroup>()?.transform;
            if (likertGroupTransform == null)
            {
                // Buscar por nombre
                likertGroupTransform = FindDeepChild(surveyCanvas.transform, "LikertGroup");
            }

            if (likertGroupTransform != null)
            {
                likertGroup = likertGroupTransform.GetComponent<ToggleGroup>();
                
                // Obtener todos los toggles hijos
                Toggle[] foundToggles = likertGroupTransform.GetComponentsInChildren<Toggle>(true);
                if (foundToggles.Length > 0)
                {
                    likertToggles = foundToggles;
                    // Debug.Log($"[InSceneSurvey] ✓ {foundToggles.Length} toggles Likert asignados automáticamente");
                }
            }
        }

        // Auto-asignar toggles Yes/No si no están asignados
        if (toggleYes == null || toggleNo == null)
        {
            Transform repeatGroupTransform = FindDeepChild(surveyCanvas?.transform, "RepeatGroup");
            if (repeatGroupTransform != null)
            {
                repeatGroup = repeatGroupTransform.GetComponent<ToggleGroup>();
                
                if (toggleYes == null)
                {
                    Transform yesTransform = repeatGroupTransform.Find("ToggleYes");
                    if (yesTransform != null)
                    {
                        toggleYes = yesTransform.GetComponent<Toggle>();
                        // Debug.Log("[InSceneSurvey] ✓ ToggleYes asignado automáticamente");
                    }
                }
                
                if (toggleNo == null)
                {
                    Transform noTransform = repeatGroupTransform.Find("ToggleNo");
                    if (noTransform != null)
                    {
                        toggleNo = noTransform.GetComponent<Toggle>();
                        // Debug.Log("[InSceneSurvey] ✓ ToggleNo asignado automáticamente");
                    }
                }
            }
        }

        // Auto-asignar submitButton si no está asignado
        if (submitButton == null && surveyCanvas != null)
        {
            Transform submitTransform = FindDeepChild(surveyCanvas.transform, "SubmitButton");
            if (submitTransform != null)
            {
                submitButton = submitTransform.GetComponent<Button>();
                // Debug.Log("[InSceneSurvey] ✓ SubmitButton asignado automáticamente");
            }
        }

        // Auto-asignar textos si no están asignados
        if (feedbackText == null && surveyCanvas != null)
        {
            Transform feedbackTransform = FindDeepChild(surveyCanvas.transform, "FeedbackText");
            if (feedbackTransform != null)
            {
                feedbackText = feedbackTransform.GetComponent<TMP_Text>();
            }
        }
    }

    /// <summary>
    /// Busca un hijo en toda la jerarquía por nombre
    /// </summary>
    Transform FindDeepChild(Transform parent, string name)
    {
        if (parent == null) return null;
        
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            
            Transform found = FindDeepChild(child, name);
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>
    /// Asegura que el Canvas tenga TrackedDeviceGraphicRaycaster para interacción VR
    /// </summary>
    void EnsureCanvasRaycaster()
    {
        if (surveyCanvas == null) return;

        // Buscar Canvas en el objeto o sus padres
        Canvas canvas = surveyCanvas.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = surveyCanvas.GetComponentInParent<Canvas>();
        }

        if (canvas != null)
        {
            // Verificar si tiene el Raycaster de XR
            TrackedDeviceGraphicRaycaster raycaster = canvas.GetComponent<TrackedDeviceGraphicRaycaster>();
            if (raycaster == null)
            {
                // Si tiene GraphicRaycaster estándar, lo removemos para evitar conflictos (opcional, pero recomendado para XR)
                GraphicRaycaster standardRaycaster = canvas.GetComponent<GraphicRaycaster>();
                if (standardRaycaster != null)
                {
                    standardRaycaster.enabled = false; // Deshabilitar en lugar de destruir por seguridad
                }

                canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
                // Debug.Log($"[InSceneSurvey] TrackedDeviceGraphicRaycaster agregado al Canvas '{canvas.name}' para soporte VR.");
            }
        }
    }

    /// <summary>
    /// 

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
                    // Debug.Log("[InSceneSurvey] ⚠ UI antigua detectada, reconstruyendo con nuevas animaciones...");
                }
            }
        }

        if (needsRebuild)
        {
            SurveyUIBuilder builder = GetComponent<SurveyUIBuilder>();
            if (builder != null)
            {
                // Debug.Log("[InSceneSurvey] Reconstruyendo UI con SurveyToggleAnimator...");
                builder.LoadSprites();
                builder.BuildSurveyUI();
                uiRebuilt = true;
                // Debug.Log("[InSceneSurvey] ✓ UI reconstruida exitosamente con animaciones");
            }
            else
            {
                // Debug.LogWarning("[InSceneSurvey] No se encontró SurveyUIBuilder para reconstruir UI");
            }
        }
        else
        {
            // Debug.Log("[InSceneSurvey] UI ya tiene componentes de animación, no necesita reconstrucción");
        }
    }

    void ValidateReferences()
    {
        if (likertToggles == null || likertToggles.Length == 0)
        {
            // Debug.LogWarning("[InSceneSurvey] No se asignaron toggles Likert!");
        }
        
        if (toggleYes == null || toggleNo == null)
        {
            // Debug.LogWarning("[InSceneSurvey] No se asignaron toggles Yes/No!");
        }
        
        if (submitButton == null)
        {
            // Debug.LogWarning("[InSceneSurvey] No se asignó el botón Submit!");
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
                // Debug.Log("[InSceneSurvey] ✓ Ambas preguntas respondidas, botón habilitado");
            }
        }
    }

    /// <summary>
    /// Muestra la encuesta en pantalla
    /// </summary>
    public void ShowSurvey()
    {
        isShowing = true;
        
        // Mostrar el Panel si existe, sino el Canvas completo
        if (panelObject != null)
        {
            panelObject.SetActive(true);
            // Debug.Log("[InSceneSurvey] Panel de encuesta mostrado.");
        }
        else if (surveyCanvas != null)
        {
            surveyCanvas.SetActive(true);
            // Debug.Log("[InSceneSurvey] Encuesta mostrada.");
        }
        
        // CRÍTICO: Re-registrar el listener del botón Submit
        EnsureSubmitButtonListener();
        
        ResetSurvey();
    }

    /// <summary>
    /// Muestra la encuesta posicionándola frente a la cámara del usuario
    /// </summary>
    public void ShowSurveyInFrontOfCamera(Camera mainCamera)
    {
        if (surveyCanvas == null)
        {
            // Debug.LogError("[InSceneSurvey] surveyCanvas es null!");
            return;
        }

        isShowing = true;

        // Posicionar el Canvas frente a la cámara
        Transform canvasTransform = surveyCanvas.transform;

        if (mainCamera != null)
        {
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
            
            // Debug.Log($"[InSceneSurvey] ✓ Encuesta posicionada en {position}");
        }

        // Mostrar el Panel si existe, sino activar el Canvas
        if (panelObject != null)
        {
            panelObject.SetActive(true);
            // Debug.Log("[InSceneSurvey] ✓ Panel de encuesta activado");
        }
        else
        {
            surveyCanvas.SetActive(true);
            // Debug.Log("[InSceneSurvey] ✓ Canvas de encuesta activado");
        }
        
        // CRÍTICO: Re-registrar el listener del botón Submit después de activar el Panel
        EnsureSubmitButtonListener();
        
        ResetSurvey();
    }

    /// <summary>
    /// Asegura que el botón Submit tenga el listener registrado
    /// </summary>
    void EnsureSubmitButtonListener()
    {
        if (submitButton != null)
        {
            // Remover listeners duplicados y agregar uno nuevo
            submitButton.onClick.RemoveListener(OnSubmit);
            submitButton.onClick.AddListener(OnSubmit);
            // Debug.Log("[InSceneSurvey] ✓ Listener de botón Submit registrado/renovado");
        }
        else
        {
            // Debug.LogError("[InSceneSurvey] ❌ submitButton es NULL - no se puede registrar listener");
            // Intentar buscar el botón de nuevo
            AutoAssignReferences();
            if (submitButton != null)
            {
                submitButton.onClick.AddListener(OnSubmit);
                // Debug.Log("[InSceneSurvey] ✓ submitButton encontrado y listener registrado");
            }
        }
    }
    /// <summary>
    /// Oculta la encuesta
    /// </summary>
    public void HideSurvey()
    {
        isShowing = false;
        
        // Ocultar el Panel si existe, sino el Canvas completo
        if (panelObject != null)
        {
            panelObject.SetActive(false);
            // Debug.Log("[InSceneSurvey] Panel de encuesta ocultado.");
        }
        else if (surveyCanvas != null)
        {
            surveyCanvas.SetActive(false);
            // Debug.Log("[InSceneSurvey] Encuesta ocultada.");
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
        // Debug.Log("[InSceneSurvey] ========== BOTÓN SUBMIT PRESIONADO ==========");
        
        // Obtener respuesta Likert
        selectedLikert = 0;
        if (likertToggles != null)
        {
            for (int i = 0; i < likertToggles.Length; i++)
            {
                if (likertToggles[i] != null && likertToggles[i].isOn)
                {
                    selectedLikert = i + 1;
                    // Debug.Log($"[InSceneSurvey] Toggle Likert {i+1} seleccionado");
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

        // Debug.Log($"[InSceneSurvey] Datos capturados - Likert: {selectedLikert}, Repetir: {selectedRepeat}");

        // Validar que se completaron ambas preguntas
        if (selectedLikert == 0 || string.IsNullOrEmpty(selectedRepeat))
        {
            // Debug.LogWarning("[InSceneSurvey] ⚠ Validación fallida - faltan respuestas");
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
            // Debug.Log("[InSceneSurvey] SessionManager encontrado, intentando guardar...");
            SessionManager.Instance.SaveSurveyData(selectedLikert, selectedRepeat);
            
            if (feedbackText != null)
            {
                feedbackText.text = "¡Gracias por tu respuesta!";
                feedbackText.color = new Color(0.2f, 0.8f, 0.3f, 1f); // Verde brillante
            }

            // Debug.Log($"[InSceneSurvey] ✓ Encuesta guardada exitosamente en CSV - Likert: {selectedLikert}, Repetir: {selectedRepeat}");
        }
        else
        {
            // Debug.LogError("[InSceneSurvey] ❌ SessionManager.Instance es NULL!");
            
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

    // --- UI Overlay Fix ---
    private void ApplyOverlayToSelf()
    {
        ApplyOverlayToGameObject(gameObject);
    }

    private void ApplyOverlayToCameraCanvas()
    {
        GameObject camCanvas = GameObject.Find("CameraCanvas");
        if (camCanvas != null)
        {
            ApplyOverlayToGameObject(camCanvas);
            
            // También ajustar el Plane Distance si es Screen Space - Camera
            Canvas c = camCanvas.GetComponent<Canvas>();
            if (c != null && c.renderMode == RenderMode.ScreenSpaceCamera)
            {
                c.planeDistance = 0.1f; // Acercar para evitar clipping
            }
        }
    }

    private void ApplyOverlayToGameObject(GameObject go)
    {
        Shader overlayShader = Shader.Find("Custom/UIOverlay");
        if (overlayShader == null) overlayShader = Resources.Load<Shader>("Shaders/UIOverlay");
        
        if (overlayShader != null)
        {
            Material overlayMat = new Material(overlayShader);
            overlayMat.name = "UIOverlay_Mat_" + go.name;
            
            Graphic[] graphics = go.GetComponentsInChildren<Graphic>(true);
            foreach(var g in graphics) 
            {
                // No reemplazar si ya es un material de fuente TMP especial, a menos que sea necesario
                if (g is TMP_Text) continue; // TMP suele necesitar su propio shader
                
                g.material = overlayMat;
            }
            
            // Para TMP, intentar usar el shader de overlay si existe
            TMP_Text[] tmps = go.GetComponentsInChildren<TMP_Text>(true);
            foreach(var t in tmps)
            {
                if (t.fontSharedMaterial != null)
                {
                    // Intentar forzar ZTest Always en el material existente si es posible
                    // O crear una instancia y cambiar ZTest
                    Material newMat = new Material(t.fontSharedMaterial);
                    newMat.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
                    newMat.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
                    t.fontSharedMaterial = newMat;
                }
            }
        }
    }
}
