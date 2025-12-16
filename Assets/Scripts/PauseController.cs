using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [Header("UI")]
    public GameObject pauseMenu;
    
    [Header("Input - Botón de Menú (Meta Quest: botón menú del controlador izquierdo)")]
    [Tooltip("Referencia al InputActionAsset XRI Default Input Actions")]
    public InputActionAsset inputActions;
    
    [Header("Input Manual (alternativa si no usas XRI Input Actions)")]
    [Tooltip("Acción personalizada para pausa")]
    public InputActionProperty customPauseAction;
    
    // Referencia interna a la acción del botón de menú
    private InputAction menuButtonAction;
    
    private bool isPaused = false;

    void Awake()
    {
        // Crear una acción para el botón de menú del controlador izquierdo (Meta Quest)
        // El botón de menú está en: <XRController>{LeftHand}/menuButton
        menuButtonAction = new InputAction("MenuButton", InputActionType.Button);
        menuButtonAction.AddBinding("<XRController>{LeftHand}/menuButton");
        menuButtonAction.AddBinding("<XRController>{LeftHand}/menu");
        // También agregar soporte para teclado M en el simulador
        menuButtonAction.AddBinding("<Keyboard>/m");
    }

    void OnEnable()
    {
        // Habilitar la acción del botón de menú
        menuButtonAction?.Enable();
        if (menuButtonAction != null)
        {
            menuButtonAction.performed += OnMenuButtonPressed;
        }
        
        // Habilitar acción personalizada si está configurada
        if (customPauseAction.action != null)
        {
            customPauseAction.action.Enable();
            customPauseAction.action.performed += OnMenuButtonPressed;
        }
    }

    void OnDisable()
    {
        // Deshabilitar la acción del botón de menú
        if (menuButtonAction != null)
        {
            menuButtonAction.performed -= OnMenuButtonPressed;
            menuButtonAction.Disable();
        }
        
        // Deshabilitar acción personalizada
        if (customPauseAction.action != null)
        {
            customPauseAction.action.performed -= OnMenuButtonPressed;
            customPauseAction.action.Disable();
        }
    }

    void Update()
    {
        // Mantener soporte para teclado Escape (backup)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void OnMenuButtonPressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(isPaused);
        }
        
        Time.timeScale = isPaused ? 0f : 1f;
        Debug.Log(isPaused ? "[PauseController] Game paused." : "[PauseController] Game resumed.");
    }

    public void ReturnToMainMenu()
    {
        if (SessionManager.Instance != null)
            SessionManager.Instance.EndSession();

        Time.timeScale = 1f;
        
        // Usar transición suave si está disponible
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    
    public bool IsPaused()
    {
        return isPaused;
    }
}
