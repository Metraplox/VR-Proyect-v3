using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class VRKeyboard : MonoBehaviour
{
    [Header("Input Field Reference")]
    public TMP_InputField targetInputField;
    
    [Header("Display")]
    public TMP_Text displayText;
    
    [Header("Events")]
    public UnityEvent<string> onTextChanged;
    public UnityEvent<string> onSubmit;
    
    private string currentText = "";
    private const int MAX_LENGTH = 4;
    
    void Start()
    {
        SetupButtons();

        // Sincronizar con el input field si ya tiene texto al iniciar
        if (targetInputField != null && !string.IsNullOrEmpty(targetInputField.text))
        {
            // Usamos Trim() para evitar espacios en blanco accidentales que consuman caracteres
            SetText(targetInputField.text.Trim());
        }
        else
        {
            UpdateDisplay();
        }
    }

    private void SetupButtons()
    {
        Button[] buttons = GetComponentsInChildren<Button>();
        foreach (Button btn in buttons)
        {
            string btnName = btn.gameObject.name;
            
            // Limpiar listeners previos de runtime para evitar duplicados
            btn.onClick.RemoveAllListeners();

            if (btnName.StartsWith("Key_"))
            {
                string keyPart = btnName.Substring(4); // Remove "Key_"

                if (keyPart == "←")
                {
                    btn.onClick.AddListener(OnBackspace);
                }
                else if (keyPart == "CLEAR")
                {
                    btn.onClick.AddListener(OnClear);
                }
                else if (keyPart == "OK")
                {
                    btn.onClick.AddListener(OnConfirm);
                }
                else if (keyPart.Length == 1)
                {
                    // Capture the key variable for the closure
                    string k = keyPart; 
                    btn.onClick.AddListener(() => OnKeyPressed(k));
                }
            }
        }
    }
    
    // Método llamado por los botones del teclado
    public void OnKeyPressed(string key)
    {
        Debug.Log($"[VRKeyboard] Key pressed: {key}. Current text length: {currentText.Length}");
        if (currentText.Length >= MAX_LENGTH)
        {
            Debug.Log("[VRKeyboard] Max length reached.");
            return;
        }
        
        currentText += key.ToUpper();
        Debug.Log($"[VRKeyboard] New text: {currentText}");
        UpdateDisplay();
        UpdateInputField();
        onTextChanged?.Invoke(currentText);
    }
    
    // Borrar último carácter
    public void OnBackspace()
    {
        if (currentText.Length > 0)
        {
            currentText = currentText.Substring(0, currentText.Length - 1);
            UpdateDisplay();
            UpdateInputField();
            onTextChanged?.Invoke(currentText);
        }
    }
    
    // Limpiar todo
    public void OnClear()
    {
        currentText = "";
        UpdateDisplay();
        UpdateInputField();
        onTextChanged?.Invoke(currentText);
    }
    
    // Confirmar entrada
    public void OnConfirm()
    {
        onSubmit?.Invoke(currentText);
    }
    
    // Actualizar el display del teclado
    private void UpdateDisplay()
    {
        if (displayText != null)
        {
            displayText.text = currentText.PadRight(MAX_LENGTH, '_');
        }
        else
        {
            Debug.LogWarning("[VRKeyboard] Display Text reference is missing!");
        }
    }
    
    // Actualizar el input field vinculado
    private void UpdateInputField()
    {
        if (targetInputField != null)
        {
            targetInputField.text = currentText;
        }
        else
        {
            Debug.LogWarning("[VRKeyboard] Target Input Field reference is missing!");
        }
    }
    
    // Método público para obtener el texto actual
    public string GetCurrentText()
    {
        return currentText;
    }
    
    // Método público para establecer el texto
    public void SetText(string text)
    {
        currentText = text.Length > MAX_LENGTH ? text.Substring(0, MAX_LENGTH) : text;
        currentText = currentText.ToUpper();
        UpdateDisplay();
        UpdateInputField();
    }
}