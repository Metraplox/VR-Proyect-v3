using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Maneja animaciones visuales para toggles de encuesta:
/// - Crecimiento al pasar el mouse/puntero
/// - Permanece grande cuando está seleccionado
/// - Borde más visible cuando está seleccionado
/// </summary>
public class SurveyToggleAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Configuración de Escala")]
    [Tooltip("Escala normal del toggle")]
    public Vector3 normalScale = Vector3.one;
    
    [Tooltip("Escala al pasar el puntero")]
    public Vector3 hoverScale = new Vector3(1.15f, 1.15f, 1f);
    
    [Tooltip("Escala cuando está seleccionado")]
    public Vector3 selectedScale = new Vector3(1.2f, 1.2f, 1f);
    
    [Tooltip("Velocidad de la animación")]
    public float animationSpeed = 10f;

    [Header("Efectos Visuales")]
    [Tooltip("Borde más grueso cuando está seleccionado")]
    public Vector2 selectedOutlineDistance = new Vector2(6f, 6f);
    
    [Tooltip("Borde normal")]
    public Vector2 normalOutlineDistance = new Vector2(4f, 4f);

    private Toggle toggle;
    private RectTransform rectTransform;
    private Outline outline;
    private Vector3 targetScale;
    private bool isHovering = false;
    private bool wasSelected = false;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        rectTransform = GetComponent<RectTransform>();
        outline = GetComponent<Outline>();
        
        if (rectTransform != null)
        {
            rectTransform.localScale = normalScale;
        }
        
        targetScale = normalScale;
    }

    void Start()
    {
        if (toggle != null)
        {
            // Escuchar cambios en el toggle
            toggle.onValueChanged.AddListener(OnToggleChanged);
        }
    }

    void Update()
    {
        // Animar hacia la escala objetivo
        if (rectTransform != null && rectTransform.localScale != targetScale)
        {
            rectTransform.localScale = Vector3.Lerp(
                rectTransform.localScale, 
                targetScale, 
                Time.deltaTime * animationSpeed
            );
        }

        // Actualizar estado visual si cambió la selección
        if (toggle != null && toggle.isOn != wasSelected)
        {
            wasSelected = toggle.isOn;
            UpdateVisualState();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        UpdateVisualState();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        UpdateVisualState();
    }

    void OnToggleChanged(bool isOn)
    {
        wasSelected = isOn;
        UpdateVisualState();
        
        if (isOn)
        {
            Debug.Log($"[SurveyToggle] ✓ {gameObject.name} seleccionado - escala aumentada");
        }
    }

    void UpdateVisualState()
    {
        if (toggle == null || rectTransform == null) return;

        // Determinar escala objetivo basado en estado
        if (toggle.isOn)
        {
            // Seleccionado: siempre grande
            targetScale = selectedScale;
            
            // Borde más grueso
            if (outline != null)
            {
                outline.effectDistance = selectedOutlineDistance;
                outline.effectColor = new Color(0.1f, 0.7f, 0.2f, 1f); // Verde para seleccionado
            }
        }
        else if (isHovering)
        {
            // Hover pero no seleccionado: mediano
            targetScale = hoverScale;
            
            // Borde normal
            if (outline != null)
            {
                outline.effectDistance = normalOutlineDistance;
                outline.effectColor = new Color(0.2f, 0.4f, 0.7f, 1f); // Azul normal
            }
        }
        else
        {
            // Normal: tamaño base
            targetScale = normalScale;
            
            // Borde normal
            if (outline != null)
            {
                outline.effectDistance = normalOutlineDistance;
                outline.effectColor = new Color(0.2f, 0.4f, 0.7f, 1f); // Azul normal
            }
        }
    }

    void OnDestroy()
    {
        if (toggle != null)
        {
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
        }
    }
}
