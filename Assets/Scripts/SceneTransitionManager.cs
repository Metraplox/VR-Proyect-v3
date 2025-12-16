using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

/// <summary>
/// Sistema de transición de escenas suave para usuarios ancianos.
/// Incluye fade a negro, mensajes amigables y carga asíncrona.
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Configuración de Transición")]
    [Tooltip("Duración del fade en segundos")]
    [Range(0.5f, 3f)]
    public float fadeDuration = 1.5f;

    [Tooltip("Tiempo mínimo mostrando la pantalla de carga")]
    [Range(1f, 5f)]
    public float minimumLoadingTime = 2f;

    [Tooltip("Color del fade (azul oscuro suave recomendado para VR)")]
    public Color fadeColor = new Color(0.1f, 0.15f, 0.25f, 1f); // Azul oscuro suave, más ameno que negro

    [Header("Mensajes Amigables")]
    [Tooltip("Mensajes que se muestran durante la carga")]
    [TextArea]
    public string[] loadingMessages = new string[]
    {
        "Preparando todo para ti...",
        "Un momento por favor...",
        "Ya casi estamos listos...",
        "Cargando con cariño...",
        "Preparando tu experiencia..."
    };

    // Componentes UI (se crean automáticamente)
    private Canvas transitionCanvas;
    private Image fadeImage;
    private TextMeshProUGUI loadingText;
    private TextMeshProUGUI progressText;
    private Image progressBar;
    private Image progressBarBackground;

    private bool isTransitioning = false;
    private AudioSource[] allAudioSources;

    void Awake()
    {
        // Singleton que persiste entre escenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateTransitionUI();
            Debug.Log("[SceneTransition] Sistema de transición inicializado.");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Crea la UI de transición que se superpone a todo.
    /// </summary>
    private void CreateTransitionUI()
    {
        // Canvas que cubre toda la pantalla
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform);
        transitionCanvas = canvasObj.AddComponent<Canvas>();
        transitionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        transitionCanvas.sortingOrder = 9999; // Siempre encima de todo

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        // Panel de fade (cubre toda la pantalla)
        GameObject fadePanel = new GameObject("FadePanel");
        fadePanel.transform.SetParent(canvasObj.transform, false);
        fadeImage = fadePanel.AddComponent<Image>();
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        fadeImage.raycastTarget = true;

        RectTransform fadeRect = fadeImage.rectTransform;
        fadeRect.anchorMin = Vector2.zero;
        fadeRect.anchorMax = Vector2.one;
        fadeRect.offsetMin = Vector2.zero;
        fadeRect.offsetMax = Vector2.zero;

        // Contenedor central para texto y barra de progreso
        GameObject centerContainer = new GameObject("CenterContainer");
        centerContainer.transform.SetParent(fadePanel.transform, false);
        RectTransform centerRect = centerContainer.AddComponent<RectTransform>();
        centerRect.anchorMin = new Vector2(0.5f, 0.5f);
        centerRect.anchorMax = new Vector2(0.5f, 0.5f);
        centerRect.sizeDelta = new Vector2(800, 200);
        centerRect.anchoredPosition = Vector2.zero;

        // Texto de carga (mensaje amigable) - Color cálido amarillo suave
        GameObject textObj = new GameObject("LoadingText");
        textObj.transform.SetParent(centerContainer.transform, false);
        loadingText = textObj.AddComponent<TextMeshProUGUI>();
        loadingText.text = "";
        loadingText.fontSize = 48;
        loadingText.alignment = TextAlignmentOptions.Center;
        loadingText.color = new Color(1f, 0.95f, 0.8f, 1f); // Amarillo cálido suave

        RectTransform textRect = loadingText.rectTransform;
        textRect.anchorMin = new Vector2(0, 0.6f);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // Fondo de barra de progreso - Color oscuro para buen contraste
        GameObject progressBgObj = new GameObject("ProgressBarBackground");
        progressBgObj.transform.SetParent(centerContainer.transform, false);
        progressBarBackground = progressBgObj.AddComponent<Image>();
        progressBarBackground.color = new Color(0.2f, 0.25f, 0.35f, 0.95f); // Azul grisáceo oscuro

        RectTransform progressBgRect = progressBarBackground.rectTransform;
        progressBgRect.anchorMin = new Vector2(0.1f, 0.3f);
        progressBgRect.anchorMax = new Vector2(0.9f, 0.45f);
        progressBgRect.offsetMin = Vector2.zero;
        progressBgRect.offsetMax = Vector2.zero;

        // Esquinas redondeadas simuladas con borde
        AddRoundedCorners(progressBgObj, 10f);

        // Barra de progreso - Gradiente de colores cálidos (celeste suave a lavanda)
        GameObject progressObj = new GameObject("ProgressBar");
        progressObj.transform.SetParent(progressBgObj.transform, false);
        progressBar = progressObj.AddComponent<Image>();
        progressBar.color = new Color(0.6f, 0.8f, 0.9f, 1f); // Celeste suave - muy amigable

        RectTransform progressRect = progressBar.rectTransform;
        progressRect.anchorMin = Vector2.zero;
        progressRect.anchorMax = new Vector2(0, 1);
        progressRect.pivot = new Vector2(0, 0.5f);
        progressRect.offsetMin = new Vector2(5, 5);
        progressRect.offsetMax = new Vector2(-5, -5);

        // Texto de porcentaje - color cálido
        GameObject percentObj = new GameObject("ProgressText");
        percentObj.transform.SetParent(centerContainer.transform, false);
        progressText = percentObj.AddComponent<TextMeshProUGUI>();
        progressText.text = "0%";
        progressText.fontSize = 32;
        progressText.alignment = TextAlignmentOptions.Center;
        progressText.color = new Color(1f, 0.98f, 0.9f, 1f); // Blanco cálido

        RectTransform percentRect = progressText.rectTransform;
        percentRect.anchorMin = new Vector2(0, 0);
        percentRect.anchorMax = new Vector2(1, 0.25f);
        percentRect.offsetMin = Vector2.zero;
        percentRect.offsetMax = Vector2.zero;

        // Inicialmente oculto
        transitionCanvas.gameObject.SetActive(false);
    }

    /// <summary>
    /// Simula esquinas redondeadas agregando un Outline.
    /// </summary>
    private void AddRoundedCorners(GameObject obj, float thickness)
    {
        // Agregar un outline suave para dar sensación de bordes redondeados
        var outline = obj.AddComponent<Outline>();
        outline.effectColor = new Color(0.85f, 0.8f, 0.75f, 0.5f);
        outline.effectDistance = new Vector2(thickness * 0.3f, thickness * 0.3f);
    }

    /// <summary>
    /// Carga una escena con transición suave.
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (!isTransitioning)
        {
            StartCoroutine(TransitionToScene(sceneName));
        }
        else
        {
            Debug.LogWarning("[SceneTransition] Ya hay una transición en progreso.");
        }
    }

    /// <summary>
    /// Carga una escena con transición suave (por índice).
    /// </summary>
    public void LoadSceneByIndex(int sceneIndex)
    {
        if (!isTransitioning)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(sceneIndex);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            StartCoroutine(TransitionToScene(sceneName));
        }
    }

    /// <summary>
    /// Coroutine principal de transición.
    /// </summary>
    private IEnumerator TransitionToScene(string sceneName)
    {
        isTransitioning = true;
        Debug.Log($"[SceneTransition] Iniciando transición a: {sceneName}");

        // Asegurar que el tiempo no esté pausado
        float originalTimeScale = Time.timeScale;
        Time.timeScale = 1f;

        // Guardar referencias de audio para fade out
        allAudioSources = FindObjectsOfType<AudioSource>();

        // Mostrar canvas de transición
        transitionCanvas.gameObject.SetActive(true);
        
        // Seleccionar mensaje aleatorio
        string message = loadingMessages[Random.Range(0, loadingMessages.Length)];
        loadingText.text = message;
        progressText.text = "0%";
        UpdateProgressBar(0);

        // FASE 1: Fade In (oscurecer pantalla) + Fade Out audio
        yield return StartCoroutine(FadeIn());

        // FASE 2: Cargar escena de forma asíncrona
        yield return StartCoroutine(LoadSceneAsync(sceneName));

        // FASE 3: Pequeña pausa para que el usuario lea el mensaje
        yield return new WaitForSecondsRealtime(0.5f);

        // FASE 4: Fade Out (aclarar pantalla)
        yield return StartCoroutine(FadeOut());

        // Ocultar canvas
        transitionCanvas.gameObject.SetActive(false);
        isTransitioning = false;

        Debug.Log($"[SceneTransition] Transición completada a: {sceneName}");
    }

    /// <summary>
    /// Fade a negro (oscurecer).
    /// </summary>
    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        Color startColor = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        Color endColor = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);

        // Guardar volúmenes originales
        float[] originalVolumes = new float[allAudioSources.Length];
        for (int i = 0; i < allAudioSources.Length; i++)
        {
            if (allAudioSources[i] != null)
                originalVolumes[i] = allAudioSources[i].volume;
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / fadeDuration);

            // Fade visual
            fadeImage.color = Color.Lerp(startColor, endColor, t);

            // Fade audio
            for (int i = 0; i < allAudioSources.Length; i++)
            {
                if (allAudioSources[i] != null)
                {
                    allAudioSources[i].volume = Mathf.Lerp(originalVolumes[i], 0, t);
                }
            }

            yield return null;
        }

        fadeImage.color = endColor;
    }

    /// <summary>
    /// Fade desde negro (aclarar).
    /// </summary>
    private IEnumerator FadeOut()
    {
        float elapsed = 0f;
        Color startColor = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);
        Color endColor = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);

        // Buscar nuevos AudioSources en la escena nueva
        AudioSource[] newAudioSources = FindObjectsOfType<AudioSource>();
        float[] targetVolumes = new float[newAudioSources.Length];
        
        for (int i = 0; i < newAudioSources.Length; i++)
        {
            if (newAudioSources[i] != null)
            {
                targetVolumes[i] = newAudioSources[i].volume;
                newAudioSources[i].volume = 0;
            }
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / fadeDuration);

            // Fade visual
            fadeImage.color = Color.Lerp(startColor, endColor, t);

            // Fade audio in
            for (int i = 0; i < newAudioSources.Length; i++)
            {
                if (newAudioSources[i] != null)
                {
                    newAudioSources[i].volume = Mathf.Lerp(0, targetVolumes[i], t);
                }
            }

            yield return null;
        }

        fadeImage.color = endColor;
    }

    /// <summary>
    /// Carga la escena de forma asíncrona con barra de progreso.
    /// </summary>
    private IEnumerator LoadSceneAsync(string sceneName)
    {
        float startTime = Time.unscaledTime;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        float displayProgress = 0f;

        while (!asyncLoad.isDone)
        {
            // El progreso real va de 0 a 0.9 (Unity reserva 0.9-1.0 para activación)
            float realProgress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            
            // Suavizar el progreso para que no salte
            displayProgress = Mathf.MoveTowards(displayProgress, realProgress, Time.unscaledDeltaTime * 0.5f);

            UpdateProgressBar(displayProgress);
            progressText.text = $"{Mathf.RoundToInt(displayProgress * 100)}%";

            // Cuando la carga está lista (progress >= 0.9)
            if (asyncLoad.progress >= 0.9f)
            {
                // Esperar el tiempo mínimo de carga
                float elapsed = Time.unscaledTime - startTime;
                if (elapsed < minimumLoadingTime)
                {
                    // Mostrar progreso completo mientras esperamos
                    displayProgress = Mathf.MoveTowards(displayProgress, 1f, Time.unscaledDeltaTime * 0.3f);
                    UpdateProgressBar(displayProgress);
                    progressText.text = $"{Mathf.RoundToInt(displayProgress * 100)}%";
                    yield return null;
                    continue;
                }

                // Completar la barra
                UpdateProgressBar(1f);
                progressText.text = "100%";
                loadingText.text = "¡Listo!";

                yield return new WaitForSecondsRealtime(0.3f);

                // Activar la escena
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    /// <summary>
    /// Actualiza la barra de progreso visualmente con colores que cambian suavemente.
    /// </summary>
    private void UpdateProgressBar(float progress)
    {
        if (progressBar != null)
        {
            RectTransform rect = progressBar.rectTransform;
            rect.anchorMax = new Vector2(progress, 1);

            // Gradiente de colores más visibles: turquesa -> lavanda -> coral
            Color colorStart = new Color(0.3f, 0.7f, 0.75f, 1f);    // Turquesa medio
            Color colorMiddle = new Color(0.6f, 0.5f, 0.8f, 1f);    // Lavanda medio
            Color colorEnd = new Color(0.9f, 0.55f, 0.55f, 1f);     // Coral suave

            Color currentColor;
            if (progress < 0.5f)
            {
                currentColor = Color.Lerp(colorStart, colorMiddle, progress * 2f);
            }
            else
            {
                currentColor = Color.Lerp(colorMiddle, colorEnd, (progress - 0.5f) * 2f);
            }

            progressBar.color = currentColor;
        }
    }

    /// <summary>
    /// Verifica si hay una transición en progreso.
    /// </summary>
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}
