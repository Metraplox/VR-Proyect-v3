using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Controlador de menú de pausa VR que replica exactamente la configuración 
/// del Canvas funcional del MainMenu para interacción con manos VR.
/// Incluye integración de encuesta al salir.
/// </summary>
public class VRPauseMenuController : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Nombre de la escena del menú principal")]
    public string mainMenuSceneName = "MainMenu";

    [Tooltip("Distancia del menú frente a la cámara (metros)")]
    public float menuDistance = 2f;
    
    [Tooltip("Altura del menú (metros)")]
    public float menuHeight = 1.5f;

    [Header("Encuesta")]
    [Tooltip("Referencia al controlador de encuesta en la escena")]
    public InSceneSurveyController surveyController;

    // Referencias
    private GameObject pauseMenuCanvas;
    private Camera mainCamera;
    private InputAction menuButtonAction;
    private bool isPaused = false;
    private bool showingSurvey = false;
    
    // Constantes que replican MainMenu exactamente
    private const float CANVAS_SCALE = 0.001f;
    private const int CANVAS_WIDTH = 1920;
    private const int CANVAS_HEIGHT = 1080;

    void Awake()
    {
        // Configurar input para botón de menú VR y teclado
        menuButtonAction = new InputAction("PauseMenu", InputActionType.Button);
        menuButtonAction.AddBinding("<XRController>{LeftHand}/menuButton");
        menuButtonAction.AddBinding("<XRController>{LeftHand}/menu");
        menuButtonAction.AddBinding("<Keyboard>/m");
        menuButtonAction.AddBinding("<Keyboard>/escape");
    }

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }

        // CRÍTICO: Configurar EventSystem con XRUIInputModule ANTES de crear el Canvas
        ConfigureEventSystemForXR();

        // Crear el menú de pausa
        CreatePauseMenu();

        // Ocultar al inicio
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }

        // Debug.Log("[VRPauseMenu] Inicializado correctamente.");
    }

    void OnEnable()
    {
        menuButtonAction?.Enable();
        if (menuButtonAction != null)
        {
            menuButtonAction.performed += OnMenuButtonPressed;
        }
    }

    void OnDisable()
    {
        if (menuButtonAction != null)
        {
            menuButtonAction.performed -= OnMenuButtonPressed;
            menuButtonAction.Disable();
        }
    }

    /// <summary>
    /// Configura el EventSystem para usar XRUIInputModule (igual que MainMenu)
    /// </summary>
    private void ConfigureEventSystemForXR()
    {
        EventSystem eventSystem = FindObjectOfType<EventSystem>();

        if (eventSystem == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            eventSystem = esObj.AddComponent<EventSystem>();
            // Debug.Log("[VRPauseMenu] EventSystem creado.");
        }

        // PASO 1: Remover InputSystemUIInputModule si existe
        InputSystemUIInputModule inputSystemModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (inputSystemModule != null)
        {
            // Debug.Log("[VRPauseMenu] Removiendo InputSystemUIInputModule...");
            DestroyImmediate(inputSystemModule);
        }

        // PASO 2: Remover StandaloneInputModule si existe
        StandaloneInputModule standaloneModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (standaloneModule != null)
        {
            // Debug.Log("[VRPauseMenu] Removiendo StandaloneInputModule...");
            DestroyImmediate(standaloneModule);
        }

        // PASO 3: Agregar XRUIInputModule si no existe (configuración EXACTA del MainMenu)
        XRUIInputModule xrModule = eventSystem.GetComponent<XRUIInputModule>();
        if (xrModule == null)
        {
            xrModule = eventSystem.gameObject.AddComponent<XRUIInputModule>();
            // Debug.Log("[VRPauseMenu] XRUIInputModule agregado.");
        }

        // Configurar XRUIInputModule igual que MainMenu
        xrModule.enableXRInput = true;
        xrModule.enableMouseInput = true;
        xrModule.enableTouchInput = true;

        // Debug.Log("[VRPauseMenu] EventSystem configurado con XRUIInputModule.");
    }

    private void OnMenuButtonPressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    /// <summary>
    /// Crea el Canvas World Space con la configuración EXACTA del MainMenu
    /// </summary>
    private void CreatePauseMenu()
    {
        // Crear Canvas GameObject
        pauseMenuCanvas = new GameObject("VR Pause Menu Canvas");
        pauseMenuCanvas.layer = 5; // UI Layer (igual que MainMenu)

        // RectTransform - Configuración EXACTA del MainMenu
        RectTransform canvasRect = pauseMenuCanvas.AddComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(CANVAS_WIDTH, CANVAS_HEIGHT);
        canvasRect.localScale = new Vector3(CANVAS_SCALE, CANVAS_SCALE, CANVAS_SCALE);
        canvasRect.anchoredPosition = new Vector2(0, menuHeight);
        canvasRect.localPosition = new Vector3(0, menuHeight, menuDistance);

        // Canvas Component - Configuración EXACTA del MainMenu
        Canvas canvas = pauseMenuCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace; // m_RenderMode: 2
        canvas.worldCamera = mainCamera; // m_Camera: referencia a Main Camera

        // CanvasScaler - Configuración EXACTA del MainMenu
        CanvasScaler scaler = pauseMenuCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.referencePixelsPerUnit = 100;

        // TrackedDeviceGraphicRaycaster - CRÍTICO para interacción XR
        TrackedDeviceGraphicRaycaster raycaster = pauseMenuCanvas.AddComponent<TrackedDeviceGraphicRaycaster>();
        raycaster.ignoreReversedGraphics = false; // m_IgnoreReversedGraphics: 0

        // Crear contenido del menú
        CreateMenuContent(pauseMenuCanvas.transform);

        // Debug.Log("[VRPauseMenu] Canvas creado con configuración idéntica a MainMenu.");
    }

    /// <summary>
    /// Crea el contenido del menú (panel, título, botones) con estilo ameno
    /// </summary>
    private void CreateMenuContent(Transform parent)
    {
        // Panel de fondo - Color azul oscuro suave, más acogedor
        GameObject panel = CreateUIElement("Panel", parent);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.25f, 0.2f);
        panelRect.anchorMax = new Vector2(0.75f, 0.8f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.15f, 0.2f, 0.35f, 0.95f); // Azul oscuro suave
        panelImage.raycastTarget = true;
        
        // Agregar esquinas redondeadas al panel
        AddRoundedEffect(panel);

        // Borde decorativo interno
        GameObject innerBorder = CreateUIElement("InnerBorder", panel.transform);
        RectTransform borderRect = innerBorder.GetComponent<RectTransform>();
        borderRect.anchorMin = new Vector2(0.02f, 0.02f);
        borderRect.anchorMax = new Vector2(0.98f, 0.98f);
        borderRect.offsetMin = Vector2.zero;
        borderRect.offsetMax = Vector2.zero;
        
        Image borderImage = innerBorder.AddComponent<Image>();
        borderImage.color = new Color(0.4f, 0.6f, 0.8f, 0.3f); // Borde celeste suave
        borderImage.raycastTarget = false;
        AddRoundedEffect(innerBorder);

        // Título "PAUSA" con color cálido
        GameObject title = CreateUIElement("Title", panel.transform);
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0.72f);
        titleRect.anchorMax = new Vector2(1, 0.92f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
        titleText.text = "PAUSA";
        titleText.fontSize = 80;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = new Color(1f, 0.95f, 0.85f, 1f); // Amarillo cálido
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.raycastTarget = false;

        // Línea decorativa bajo el título
        GameObject titleLine = CreateUIElement("TitleLine", panel.transform);
        RectTransform lineRect = titleLine.GetComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0.2f, 0.68f);
        lineRect.anchorMax = new Vector2(0.8f, 0.70f);
        lineRect.offsetMin = Vector2.zero;
        lineRect.offsetMax = Vector2.zero;
        
        Image lineImage = titleLine.AddComponent<Image>();
        lineImage.color = new Color(0.7f, 0.85f, 0.95f, 0.6f); // Celeste suave
        lineImage.raycastTarget = false;

        // Botón REANUDAR - Celeste suave
        CreateStyledButton(panel.transform, "ResumeButton", "Reanudar", 
            new Vector2(0.12f, 0.38f), new Vector2(0.88f, 0.58f), 
            new Color(0.5f, 0.75f, 0.9f, 1f), // Celeste
            OnResumeClicked);

        // Botón SALIR AL MENÚ - Rosa suave
        CreateStyledButton(panel.transform, "ExitButton", "Salir al Menú", 
            new Vector2(0.12f, 0.12f), new Vector2(0.88f, 0.32f), 
            new Color(0.9f, 0.7f, 0.75f, 1f), // Rosa pastel
            OnExitClicked);
    }

    /// <summary>
    /// Agrega efecto de esquinas redondeadas usando Outline
    /// </summary>
    private void AddRoundedEffect(GameObject obj)
    {
        Outline outline = obj.AddComponent<Outline>();
        outline.effectColor = new Color(0.6f, 0.75f, 0.9f, 0.4f); // Borde celeste suave
        outline.effectDistance = new Vector2(3f, 3f);
    }

    private GameObject CreateUIElement(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.layer = 5; // UI Layer
        obj.transform.SetParent(parent, false);
        obj.AddComponent<RectTransform>();
        return obj;
    }

    /// <summary>
    /// Crea un botón con estilo ameno y esquinas redondeadas
    /// </summary>
    private void CreateStyledButton(Transform parent, string name, string text, 
        Vector2 anchorMin, Vector2 anchorMax, Color baseColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObj = CreateUIElement(name, parent);
        RectTransform btnRect = buttonObj.GetComponent<RectTransform>();
        btnRect.anchorMin = anchorMin;
        btnRect.anchorMax = anchorMax;
        btnRect.offsetMin = Vector2.zero;
        btnRect.offsetMax = Vector2.zero;

        // Image (fondo del botón) con color pastel
        Image btnImage = buttonObj.AddComponent<Image>();
        btnImage.color = baseColor;
        btnImage.raycastTarget = true;

        // Efecto de esquinas redondeadas
        Outline btnOutline = buttonObj.AddComponent<Outline>();
        btnOutline.effectColor = new Color(1f, 1f, 1f, 0.3f);
        btnOutline.effectDistance = new Vector2(2f, 2f);

        // Button component
        Button btn = buttonObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;
        
        // Color transitions - Colores suaves y amenos
        ColorBlock colors = btn.colors;
        colors.normalColor = baseColor;
        colors.highlightedColor = new Color(
            Mathf.Min(baseColor.r + 0.15f, 1f), 
            Mathf.Min(baseColor.g + 0.15f, 1f), 
            Mathf.Min(baseColor.b + 0.1f, 1f), 1f);
        colors.pressedColor = new Color(
            baseColor.r * 0.85f, 
            baseColor.g * 0.85f, 
            baseColor.b * 0.85f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.15f; // Transición más suave
        btn.colors = colors;

        // Agregar listener
        btn.onClick.AddListener(onClick);
        // btn.onClick.AddListener(() => Debug.Log($"[VRPauseMenu] Botón '{name}' presionado."));

        // Texto del botón con sombra suave
        GameObject textObj = CreateUIElement("Text", buttonObj.transform);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI btnText = textObj.AddComponent<TextMeshProUGUI>();
        btnText.text = text;
        btnText.fontSize = 52;
        btnText.fontStyle = FontStyles.Bold;
        btnText.color = new Color(0.15f, 0.2f, 0.3f, 1f); // Texto oscuro para contraste
        btnText.alignment = TextAlignmentOptions.Center;
        btnText.raycastTarget = false;
    }

    private void CreateButton(Transform parent, string name, string text, 
        Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
    {
        // Redirigir al método con estilo usando color celeste por defecto
        CreateStyledButton(parent, name, text, anchorMin, anchorMax, 
            new Color(0.6f, 0.8f, 0.9f, 1f), onClick);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            ShowMenu();
        }
        else
        {
            HideMenu();
        }

        // Debug.Log(isPaused ? "[VRPauseMenu] Juego pausado." : "[VRPauseMenu] Juego reanudado.");
    }

    private void ShowMenu()
    {
        if (pauseMenuCanvas == null || mainCamera == null) return;

        // Posicionar frente a la cámara
        Vector3 forward = mainCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();

        if (forward.magnitude < 0.1f)
        {
            forward = mainCamera.transform.forward;
        }

        Vector3 position = mainCamera.transform.position + forward * menuDistance;
        position.y = mainCamera.transform.position.y;

        pauseMenuCanvas.transform.position = position;
        pauseMenuCanvas.transform.LookAt(mainCamera.transform.position);
        pauseMenuCanvas.transform.Rotate(0, 180, 0);

        pauseMenuCanvas.SetActive(true);
    }

    private void HideMenu()
    {
        if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }
    }

    private void OnResumeClicked()
    {
        TogglePause();
    }

    private void OnExitClicked()
    {
        // Debug.Log("[VRPauseMenu] Botón Salir presionado.");
        
        // Ocultar menú de pausa
        HideMenu();
        
        // CRÍTICO: Despausar el juego para que el usuario pueda moverse
        isPaused = false;
        Time.timeScale = 1f; // Asegurar que el tiempo esté corriendo

        // Validar que existe el surveyController
        if (surveyController == null)
        {
            // Debug.LogError("[VRPauseMenu] ❌ surveyController es NULL! Asegúrate de asignarlo en el Inspector.");
            // Debug.LogWarning("[VRPauseMenu] Saliendo directamente al menú principal sin encuesta.");
            ExitToMainMenu();
            return;
        }

        // Verificar que el surveyController está activo
        if (!surveyController.gameObject.activeInHierarchy)
        {
            // Debug.LogWarning("[VRPauseMenu] El GameObject de surveyController está desactivado, activándolo...");
            surveyController.gameObject.SetActive(true);
        }

        // Mostrar encuesta en lugar de salir directamente
        showingSurvey = true;
        
        // Pasar referencia de la cámara para posicionar la encuesta
        // Debug.Log($"[VRPauseMenu] Mostrando encuesta. Cámara: {(mainCamera != null ? mainCamera.name : "NULL")}");
        surveyController.ShowSurveyInFrontOfCamera(mainCamera);
        
        // Suscribirse al evento de completado para salir después
        surveyController.onSurveyCompleted.RemoveListener(OnSurveyCompletedAndExit); // Evitar duplicados
        surveyController.onSurveyCompleted.AddListener(OnSurveyCompletedAndExit);
        
        // Debug.Log("[VRPauseMenu] ✓ Encuesta mostrada. Usuario puede moverse libremente.");
    }

    /// <summary>
    /// Método llamado cuando se completa la encuesta, procede a salir
    /// </summary>
    private void OnSurveyCompletedAndExit()
    {
        // Debug.Log("[VRPauseMenu] Encuesta completada, saliendo al menú principal.");
        
        // Desuscribirse del evento
        if (surveyController != null)
        {
            surveyController.onSurveyCompleted.RemoveListener(OnSurveyCompletedAndExit);
        }

        showingSurvey = false;
        
        // Esperar un momento antes de salir (para que el usuario vea el mensaje de agradecimiento)
        Invoke(nameof(ExitToMainMenu), 1f);
    }

    /// <summary>
    /// Sale al menú principal
    /// </summary>
    private void ExitToMainMenu()
    {
        // Finalizar sesión
        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.EndSession();
        }

        Time.timeScale = 1f;

        // Limpiar
        if (pauseMenuCanvas != null)
        {
            Destroy(pauseMenuCanvas);
        }

        // Usar transición suave si está disponible
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(mainMenuSceneName);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    void OnDestroy()
    {
        if (pauseMenuCanvas != null)
        {
            Destroy(pauseMenuCanvas);
        }

        // Limpiar suscripción de eventos
        if (surveyController != null)
        {
            surveyController.onSurveyCompleted.RemoveListener(OnSurveyCompletedAndExit);
        }
    }

    public bool IsPaused()
    {
        return isPaused;
    }

    public bool IsShowingSurvey()
    {
        return showingSurvey;
    }
}
