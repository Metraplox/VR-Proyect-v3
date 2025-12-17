using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Generador automático de teclado VR para Meta Quest
/// Agrega este script a un GameObject vacío hijo de Canvas en la escena UserIdPrompt
/// </summary>
public class VRKeyboardSpawner : MonoBehaviour
{
    [Header("Referencias Requeridas")]
    [Tooltip("Arrastra aquí el UserIdInputField del Canvas")]
    public TMP_InputField targetInputField;
    
    [Header("Configuración del Teclado")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.9f);
    public Color hoverColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color pressedColor = new Color(0.15f, 0.15f, 0.15f, 1f);

    [Header("Ajustes de Posición y Escala")]
    [Tooltip("Escala global del teclado (1 = escala estándar VR 0.001)")]
    public float keyboardScale = 1.0f;
    [Tooltip("Desplazamiento en Z para acercarlo (negativo suele ser hacia la cámara en Canvas World Space)")]
    public float zOffset = -50f;
    
    private VRKeyboard keyboard;
    private GameObject keyboardPanel;
    
    void Start()
    {
        // Safety check: asegurar valores válidos
        if (keyboardScale <= 0.0001f) keyboardScale = 1.0f;
        
        // Solo generar en Play Mode si no existe ya
        if (transform.Find("VRKeyboard_Panel") == null)
        {
            GenerateKeyboard();
        }
    }

    [ContextMenu("Generate Keyboard Now")]
    public void GenerateKeyboard()
    {
        if (targetInputField == null)
        {
            Debug.LogError("VRKeyboardSpawner: Target Input Field is not assigned in Inspector!");
        }

        // Resetear transform del contenedor para asegurar visibilidad
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        // Limpiar existente si hay
        var existing = transform.Find("VRKeyboard_Panel");
        if (existing != null)
        {
            if (Application.isPlaying) Destroy(existing.gameObject);
            else DestroyImmediate(existing.gameObject);
        }

        Debug.Log("Generando VR Keyboard...");

        // Crear panel principal del teclado
        keyboardPanel = new GameObject("VRKeyboard_Panel");
        keyboardPanel.transform.SetParent(transform, false);
        
        // Aplicar escala VR estándar (0.001) multiplicada por la escala personalizada
        keyboardPanel.transform.localScale = Vector3.one * 0.001f * keyboardScale;
        keyboardPanel.transform.localRotation = Quaternion.identity;
        
        RectTransform panelRect = keyboardPanel.AddComponent<RectTransform>();
        // Usar anchoredPosition3D para aplicar el offset en Z
        panelRect.anchoredPosition3D = new Vector3(0, -200, zOffset);
        panelRect.sizeDelta = new Vector2(900, 500); // Tamaño más razonable
        
        // IMPORTANTE: Añadir Canvas para poder controlar sorting order
        Canvas keyboardCanvas = keyboardPanel.AddComponent<Canvas>();
        keyboardCanvas.renderMode = RenderMode.WorldSpace; // Asegurar World Space para VR
        if (Camera.main != null) keyboardCanvas.worldCamera = Camera.main; // Asignar cámara principal
        keyboardCanvas.overrideSorting = true;
        keyboardCanvas.sortingOrder = 100; // Asegurar que aparezca delante de otros canvas
        
        // Añadir GraphicRaycaster para interacción
        // FIX: Usar TrackedDeviceGraphicRaycaster para soporte VR completo
        try 
        {
            // Intentamos añadir el componente específico de XR Interaction Toolkit
            keyboardPanel.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>();
            Debug.Log("VRKeyboardSpawner: Added TrackedDeviceGraphicRaycaster");
        }
        catch
        {
            // Fallback por si acaso
            keyboardPanel.AddComponent<GraphicRaycaster>();
            Debug.LogWarning("VRKeyboardSpawner: TrackedDeviceGraphicRaycaster not found, using standard GraphicRaycaster");
        }
        
        // Añadir fondo
        Image panelImage = keyboardPanel.AddComponent<Image>();
        panelImage.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);
        
        // Añadir el componente VRKeyboard
        keyboard = keyboardPanel.AddComponent<VRKeyboard>();
        keyboard.targetInputField = targetInputField;
        
        // Auto-link con UserIdPromptController para asegurar conectividad
        var controller = FindObjectOfType<UserIdPromptController>();
        if (controller != null)
        {
            if (controller.vrKeyboard == null) 
            {
                controller.vrKeyboard = keyboard;
                Debug.Log("VRKeyboardSpawner: Auto-assigned keyboard to UserIdPromptController.");
            }
            
            // Si no tenemos input field asignado, usar el del controlador
            if (keyboard.targetInputField == null)
            {
                keyboard.targetInputField = controller.userIdInputField;
                targetInputField = controller.userIdInputField; // Actualizar referencia local
            }
        }
        
        // Crear display de texto
        GameObject displayObj = CreateTextDisplay();
        
        // Crear teclado con diseño optimizado para VR
        CreateKeyboardLayout();
        
        Debug.Log("VR Keyboard generado exitosamente.");
    }
    
    GameObject CreateTextDisplay()
    {
        GameObject displayObj = new GameObject("Display");
        displayObj.transform.SetParent(keyboardPanel.transform, false);
        
        RectTransform displayRect = displayObj.AddComponent<RectTransform>();
        displayRect.anchoredPosition = new Vector2(0, 220);
        displayRect.sizeDelta = new Vector2(400, 80);
        
        Image displayBg = displayObj.AddComponent<Image>();
        displayBg.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(displayObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        TMP_Text displayText = textObj.AddComponent<TextMeshProUGUI>();
        displayText.text = "____";
        displayText.fontSize = 48;
        displayText.alignment = TextAlignmentOptions.Center;
        displayText.color = Color.black;
        displayText.fontStyle = FontStyles.Bold;
        displayText.raycastTarget = false; // No bloquear raycast
        
        // Intentar copiar la fuente del InputField objetivo para asegurar que se vea
        if (targetInputField != null && targetInputField.textComponent != null)
        {
            displayText.font = targetInputField.textComponent.font;
        }
        
        keyboard.displayText = displayText;
        
        return displayObj;
    }
    
    void CreateKeyboardLayout()
    {
        float buttonSize = 90f;
        float spacing = 10f;
        float startY = 120f;
        
        // Fila 1: Números 1-5
        CreateButtonRow(new string[] { "1", "2", "3", "4", "5" }, startY, buttonSize, spacing);
        
        // Fila 2: Números 6-0
        CreateButtonRow(new string[] { "6", "7", "8", "9", "0" }, startY - 100, buttonSize, spacing);
        
        // Fila 3: Q-T
        CreateButtonRow(new string[] { "Q", "W", "E", "R", "T" }, startY - 200, buttonSize, spacing);
        
        // Fila 4: Y-P
        CreateButtonRow(new string[] { "Y", "U", "I", "O", "P" }, startY - 300, buttonSize, spacing);
        
        // Fila 5: A-G
        CreateButtonRow(new string[] { "A", "S", "D", "F", "G" }, startY - 400, buttonSize, spacing);
        
        // Fila 6: H-N
        CreateButtonRow(new string[] { "H", "J", "K", "L", "M", "N" }, startY - 500, buttonSize, spacing);
        
        // Botones especiales en la última fila
        float lastRowY = startY - 600;
        CreateSpecialButton("←", new Vector2(-200, lastRowY), new Vector2(buttonSize * 1.5f, buttonSize), () => keyboard.OnBackspace());
        CreateSpecialButton("CLEAR", new Vector2(0, lastRowY), new Vector2(buttonSize * 1.5f, buttonSize), () => keyboard.OnClear());
        CreateSpecialButton("OK", new Vector2(200, lastRowY), new Vector2(buttonSize * 1.5f, buttonSize), () => keyboard.OnConfirm());
    }
    
    void CreateButtonRow(string[] keys, float yPos, float buttonSize, float spacing)
    {
        float totalWidth = (keys.Length * buttonSize) + ((keys.Length - 1) * spacing);
        float startX = -totalWidth / 2 + buttonSize / 2;
        
        for (int i = 0; i < keys.Length; i++)
        {
            float xPos = startX + i * (buttonSize + spacing);
            CreateKeyButton(keys[i], new Vector2(xPos, yPos), new Vector2(buttonSize, buttonSize));
        }
    }
    
    void CreateKeyButton(string key, Vector2 position, Vector2 size)
    {
        GameObject buttonObj = new GameObject("Key_" + key);
        buttonObj.transform.SetParent(keyboardPanel.transform, false);
        
        RectTransform rectTransform = buttonObj.AddComponent<RectTransform>();
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;
        
        // Añadir imagen de fondo
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = normalColor;
        
        // Añadir botón
        Button button = buttonObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        button.colors = colors;
        
        button.onClick.AddListener(() => keyboard.OnKeyPressed(key));
        
        // Añadir texto
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        TextMeshProUGUI buttonText = textObj.AddComponent<TextMeshProUGUI>();
        buttonText.text = key;
        buttonText.fontSize = 36;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.color = Color.white;
        buttonText.fontStyle = FontStyles.Bold;
        buttonText.raycastTarget = false; // CRÍTICO: El texto no debe bloquear el raycast del botón
        
        // Copiar fuente también para los botones
        if (targetInputField != null && targetInputField.textComponent != null)
        {
            buttonText.font = targetInputField.textComponent.font;
        }
    }
    
    void CreateSpecialButton(string label, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObj = new GameObject("Key_" + label);
        buttonObj.transform.SetParent(keyboardPanel.transform, false);
        
        RectTransform rectTransform = buttonObj.AddComponent<RectTransform>();
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.3f, 0.5f, 0.8f, 0.9f);
        
        Button button = buttonObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        button.colors = colors;
        
        button.onClick.AddListener(action);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        TextMeshProUGUI buttonText = textObj.AddComponent<TextMeshProUGUI>();
        buttonText.text = label;
        buttonText.fontSize = 28;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.color = Color.white;
        buttonText.fontStyle = FontStyles.Bold;
    }
}