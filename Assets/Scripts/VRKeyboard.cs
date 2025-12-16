using UnityEngine;
using UnityEngine.Events;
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
        UpdateDisplay();
    }
    
    // Método llamado por los botones del teclado
    public void OnKeyPressed(string key)
    {
        if (currentText.Length >= MAX_LENGTH)
        {
            return;
        }
        
        currentText += key.ToUpper();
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
    }
    
    // Actualizar el input field vinculado
    private void UpdateInputField()
    {
        if (targetInputField != null)
        {
            targetInputField.text = currentText;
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