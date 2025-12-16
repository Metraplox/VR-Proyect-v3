using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class VRPauseMenu : MonoBehaviour
{
    [Header("UI - MENÚ MANUAL")]
    public CanvasGroup manualPauseCanvas;   // Tu menú normal
    
    [Header("UI - PAUSA AUTOMÁTICA")]
    public CanvasGroup autoPauseCanvas;     // El nuevo Canvas para pausas automáticas
    public TextMeshProUGUI autoPauseCountdownText;
    public TextMeshProUGUI autoPauseMessageText;

    [Header("Opciones Manuales")]
    public bool startPaused = false;
    private bool isPaused = false;

    [Header("PAUSAS AUTOMÁTICAS")]
    public bool enableAutoPauses = true;
    public float autoPauseInterval = 480f; // 8 minutos
    public float autoPauseDuration = 20f;  // 20 segundos
    private float timeSinceLastAutoPause = 0f;
    private bool isAutoPauseActive = false;
    private Coroutine autoPauseCoroutine;

    [Header("Configuración Visual Auto-Pausa")]
    public string autoPauseTitle = "DESCANSO VISUAL OBLIGATORIO";
    public string autoPauseSubtitle = "Regresa en:";
    public Color autoPauseTitleColor = Color.yellow;
    public Color autoPauseCountdownColor = Color.red;

    // AGREGAR ESTA VARIABLE: Acción para detectar el botón de menú universalmente
    private InputAction menuAction;

    void Start()
    {
        // INICIALIZAR LA ACCIÓN AQUÍ
        // Esto busca el botón "menu" en cualquier controlador XR conectado (incluido el simulador)
        menuAction = new InputAction("MenuButton", binding: "<XRController>/menu");
        menuAction.Enable();

        // Inicializar ambos Canvas
        InitializeCanvases();
        
        // Estado inicial
        SetPaused(startPaused, force: true);
        
        // Iniciar temporizador de pausas automáticas
        if (enableAutoPauses)
        {
            StartAutoPauseTimer();
            Debug.Log($"⏱️ Sistema de pausas dual iniciado");
        }
    }

    void InitializeCanvases()
    {
        // Configurar Canvas manual (tu menú existente)
        if (manualPauseCanvas != null)
        {
            manualPauseCanvas.alpha = 0f;
            manualPauseCanvas.interactable = false;
            manualPauseCanvas.blocksRaycasts = false;
        }
        
        // Configurar Canvas automático (el nuevo)
        if (autoPauseCanvas != null)
        {
            autoPauseCanvas.alpha = 0f;
            autoPauseCanvas.interactable = false;
            autoPauseCanvas.blocksRaycasts = false;
            
            // Configurar textos
            if (autoPauseMessageText != null)
            {
                autoPauseMessageText.text = $"{autoPauseTitle}\n\n{autoPauseSubtitle}";
                autoPauseMessageText.color = autoPauseTitleColor;
            }
        }
    }

    void Update()
    {
        // Solo permitir pausa manual si no hay pausa automática activa
        if (!isAutoPauseActive)
        {
            // CAMBIAR ESTA PARTE:
            // Usamos la acción que definimos en Start. .WasPressedThisFrame() devuelve true si se pulsó.
            bool questMenuPressed = menuAction != null && menuAction.WasPressedThisFrame();

            // Tecla Escape usando el New Input System
            bool escPressed = Keyboard.current != null && 
                            Keyboard.current.escapeKey.wasPressedThisFrame;

            if (questMenuPressed || escPressed)
            {
                ToggleManualPause();
            }
        }

        // Actualizar temporizador de pausas automáticas
        if (enableAutoPauses && !isAutoPauseActive && !isPaused)
        {
            timeSinceLastAutoPause += Time.deltaTime;
        }
    }

    // ============================================
    // SISTEMA DE PAUSA AUTOMÁTICA (CANVAS SEPARADO)
    // ============================================

    void StartAutoPauseTimer()
    {
        if (autoPauseCoroutine != null)
        {
            StopCoroutine(autoPauseCoroutine);
        }
        
        autoPauseCoroutine = StartCoroutine(AutoPauseTimerRoutine());
    }

    IEnumerator AutoPauseTimerRoutine()
    {
        while (enableAutoPauses)
        {
            yield return new WaitForSeconds(1f);
            
            if (!isAutoPauseActive && !isPaused)
            {
                timeSinceLastAutoPause += 1f;
                
                if (timeSinceLastAutoPause >= autoPauseInterval)
                {
                    StartAutoPause();
                }
            }
        }
    }

    void StartAutoPause()
    {
        if (isAutoPauseActive || isPaused) return;
        
        isAutoPauseActive = true;
        timeSinceLastAutoPause = 0f;
        
        Debug.Log($"⏸️ PAUSA AUTOMÁTICA ACTIVADA - {autoPauseDuration}s");
        
        // Mostrar Canvas de pausa automática (NO el manual)
        ShowAutoPauseCanvas();
        
        // Bloquear completamente al jugador
        LockPlayerCompletely(true);
        
        // Iniciar cuenta regresiva
        StartCoroutine(AutoPauseCountdown());
    }

    void ShowAutoPauseCanvas()
    {
        // Ocultar Canvas manual si está visible
        if (manualPauseCanvas != null && manualPauseCanvas.alpha > 0)
        {
            manualPauseCanvas.alpha = 0f;
            manualPauseCanvas.interactable = false;
            manualPauseCanvas.blocksRaycasts = false;
        }
        
        // Mostrar Canvas automático
        if (autoPauseCanvas != null)
        {
            autoPauseCanvas.alpha = 1f;
            autoPauseCanvas.interactable = false; // No interactuable
            autoPauseCanvas.blocksRaycasts = false;
            
            // Posicionar frente al jugador (si es necesario)
            PositionAutoPauseCanvas();
            
            Debug.Log("📊 Canvas de pausa automática mostrado");
        }
        
        // Pausar el tiempo del juego
        Time.timeScale = 0f;
    }

    void PositionAutoPauseCanvas()
    {
        if (autoPauseCanvas == null) return;
        
        // Posicionar el Canvas frente a la cámara principal
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Transform camTransform = mainCam.transform;
            
            // Posición: 2 metros frente a la cámara
            Vector3 canvasPosition = camTransform.position + 
                                   camTransform.forward * 4f;
            
            // Altura: nivel de los ojos
            canvasPosition.y = camTransform.position.y - 1.5f;
            
            autoPauseCanvas.transform.position = canvasPosition;
            
            // Rotar para mirar a la cámara
            autoPauseCanvas.transform.LookAt(
                2 * canvasPosition - camTransform.position
            );
            
            Debug.Log($"📍 Canvas auto-pausa posicionado en: {canvasPosition}");
        }
    }

    IEnumerator AutoPauseCountdown()
    {
        float remainingTime = autoPauseDuration;
        
        while (remainingTime > 0)
        {
            // Actualizar texto del contador
            UpdateAutoPauseCountdown(remainingTime);
            
            yield return new WaitForSecondsRealtime(1f);
            remainingTime -= 1f;
            
            // Cambiar color cuando quedan pocos segundos
            if (remainingTime <= 5 && autoPauseCountdownText != null)
            {
                autoPauseCountdownText.color = Color.red;
                autoPauseCountdownText.fontSize = 120;
            }
            else if (remainingTime <= 10 && autoPauseCountdownText != null)
            {
                autoPauseCountdownText.color = Color.yellow;
            }
        }
        
        EndAutoPause();
    }

    void UpdateAutoPauseCountdown(float timeLeft)
    {
        if (autoPauseCountdownText != null)
        {
            autoPauseCountdownText.text = Mathf.CeilToInt(timeLeft).ToString();
        }
    }

    void EndAutoPause()
    {
        isAutoPauseActive = false;
        
        // Ocultar Canvas automático
        if (autoPauseCanvas != null)
        {
            autoPauseCanvas.alpha = 0f;
            autoPauseCanvas.interactable = false;
            autoPauseCanvas.blocksRaycasts = false;
        }
        
        // Reanudar tiempo del juego
        Time.timeScale = 1f;
        
        // Desbloquear jugador
        LockPlayerCompletely(false);
        
        Debug.Log("▶️ PAUSA AUTOMÁTICA FINALIZADA");
        
        // Reiniciar temporizador
        StartAutoPauseTimer();
    }

    void LockPlayerCompletely(bool lockPlayer)
    {
        if (lockPlayer)
        {
            Debug.Log("🔒 JUGADOR COMPLETAMENTE BLOQUEADO");
            
            // Time.timeScale = 0 ya bloquea mucho, pero podemos agregar:
            // 1. Desactivar scripts de movimiento
            // 2. Desactivar input
            // 3. Cualquier otra cosa específica de tu juego
            
            // Ejemplo: desactivar componentes comunes en VR
            MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
            foreach (var script in allScripts)
            {
                if (script != this && 
                    !script.GetType().Name.Contains("Canvas") &&
                    !script.GetType().Name.Contains("Camera"))
                {
                    // Desactivar scripts de control/movimiento
                    string scriptName = script.GetType().Name.ToLower();
                    if (scriptName.Contains("controller") ||
                        scriptName.Contains("input") ||
                        scriptName.Contains("movement") ||
                        scriptName.Contains("locomotion"))
                    {
                        script.enabled = false;
                    }
                }
            }
        }
        else
        {
            Debug.Log("🔓 JUGADOR DESBLOQUEADO");
            
            // Reactivar todo
            MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
            foreach (var script in allScripts)
            {
                if (script != this)
                {
                    script.enabled = true;
                }
            }
        }
    }

    // ============================================
    // SISTEMA DE PAUSA MANUAL (CANVAS ORIGINAL)
    // ============================================

    void ToggleManualPause()
    {
        if (isAutoPauseActive)
        {
            Debug.Log("⛔ No se puede pausar manualmente durante pausa automática");
            return;
        }
        
        SetPaused(!isPaused);
    }

    public void SetPaused(bool pause, bool force = false)
    {
        if (isAutoPauseActive && !force)
        {
            Debug.Log("⛔ No se puede modificar pausa durante pausa automática");
            return;
        }
        
        if (!force && pause == isPaused) return;

        isPaused = pause;
        Time.timeScale = isPaused ? 0f : 1f;

        if (manualPauseCanvas != null)
        {
            manualPauseCanvas.alpha = isPaused ? 1f : 0f;
            manualPauseCanvas.interactable = isPaused;
            manualPauseCanvas.blocksRaycasts = isPaused;
            
            // Posicionar frente al jugador cuando se muestra
            if (isPaused)
            {
                PositionManualPauseCanvas();
            }
        }
        
        // Reiniciar temporizador de auto-pausa cuando se reanuda manualmente
        if (!isPaused && enableAutoPauses)
        {
            timeSinceLastAutoPause = 0f;
            Debug.Log("🔄 Temporizador de auto-pausa reiniciado");
        }
    }

    void PositionManualPauseCanvas()
    {
        if (manualPauseCanvas == null) return;
        
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            Transform camTransform = mainCam.transform;
            
            Vector3 canvasPosition = camTransform.position + 
                                   camTransform.forward * 1.5f;
            canvasPosition.y = camTransform.position.y;
            
            manualPauseCanvas.transform.position = canvasPosition;
            manualPauseCanvas.transform.LookAt(
                2 * canvasPosition - camTransform.position
            );
        }
    }

    // Métodos para botones del menú manual
    public void OnResumeButton()
    {
        SetPaused(false);
    }

    public void OnQuitButton()
    {
        // Primero quitar pausa (por si el Time.timeScale está en 0)
        SetPaused(false);

        // Luego cargar el menú principal
        SceneManager.LoadScene("MainMenu");
    }

    // ============================================
    // MÉTODOS PÚBLICOS PARA CONTROL
    // ============================================

    public void SetAutoPauseIntervalMinutes(float minutes)
    {
        autoPauseInterval = minutes * 60f;
        timeSinceLastAutoPause = 0f;
        Debug.Log($"⏱️ Intervalo cambiado a: {minutes} minutos");
    }

    public void ForceAutoPauseNow()
    {
        if (!isAutoPauseActive)
        {
            StartAutoPause();
        }
    }

    public void SkipCurrentAutoPause()
    {
        if (isAutoPauseActive)
        {
            StopAllCoroutines();
            EndAutoPause();
        }
    }

    // ============================================
    // DEBUG Y VISUALIZACIÓN
    // ============================================

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 14;
        
        if (isAutoPauseActive)
        {
            style.normal.textColor = Color.red;
            GUI.Label(new Rect(10, 100, 400, 30), 
                     $"⏸️ PAUSA AUTOMÁTICA ACTIVADA", style);
        }
        else if (isPaused)
        {
            style.normal.textColor = Color.yellow;
            GUI.Label(new Rect(10, 100, 400, 30), 
                     $"⏸️ PAUSA MANUAL ACTIVADA", style);
        }
        else if (enableAutoPauses)
        {
            style.normal.textColor = Color.green;
            float timeUntilPause = autoPauseInterval - timeSinceLastAutoPause;
            int minutes = Mathf.FloorToInt(timeUntilPause / 60);
            int seconds = Mathf.FloorToInt(timeUntilPause % 60);
            
            GUI.Label(new Rect(10, 100, 400, 30), 
                     $"⏰ Próxima pausa automática: {minutes:00}:{seconds:00}", style);
        }
        
        // Info de Canvas
        GUI.Label(new Rect(10, 130, 400, 30), 
                 $"Manual Canvas: {(manualPauseCanvas != null ? manualPauseCanvas.alpha : 0):F2}", style);
        GUI.Label(new Rect(10, 160, 400, 30), 
                 $"Auto Canvas: {(autoPauseCanvas != null ? autoPauseCanvas.alpha : 0):F2}", style);
    }

    void OnDestroy()
    {
        if (Time.timeScale == 0f)
        {
        // LIMPIEZA DE LA ACCIÓN
        if (menuAction != null)
        {
            menuAction.Disable();
            menuAction.Dispose();
        }

            Time.timeScale = 1f;
        }
    }
}