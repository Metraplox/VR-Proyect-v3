using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VRKeyboardBuilder : MonoBehaviour
{
    [Header("References")]
    public VRKeyboard keyboard;
    public Transform keysContainer;
    
    [Header("Button Prefab")]
    public GameObject buttonPrefab;
    
    [Header("Layout Settings")]
    public float buttonSize = 80f;
    public float buttonSpacing = 10f;
    
    private string[] row1 = { "1", "2", "3", "4", "5" };
    private string[] row2 = { "6", "7", "8", "9", "0" };
    private string[] row3 = { "Q", "W", "E", "R", "T" };
    private string[] row4 = { "Y", "U", "I", "O", "P" };
    private string[] row5 = { "A", "S", "D", "F", "G" };
    private string[] row6 = { "H", "J", "K", "L", "Z" };
    private string[] row7 = { "X", "C", "V", "B", "N", "M" };
    
    void Start()
    {
        if (buttonPrefab != null && keysContainer != null)
        {
            BuildKeyboard();
        }
    }
    
    void BuildKeyboard()
    {
        float yOffset = 0;
        
        // Crear filas
        CreateRow(row1, yOffset); yOffset -= (buttonSize + buttonSpacing);
        CreateRow(row2, yOffset); yOffset -= (buttonSize + buttonSpacing);
        CreateRow(row3, yOffset); yOffset -= (buttonSize + buttonSpacing);
        CreateRow(row4, yOffset); yOffset -= (buttonSize + buttonSpacing);
        CreateRow(row5, yOffset); yOffset -= (buttonSize + buttonSpacing);
        CreateRow(row6, yOffset); yOffset -= (buttonSize + buttonSpacing);
        CreateRow(row7, yOffset); yOffset -= (buttonSize + buttonSpacing);
        
        // Crear botones especiales
        CreateSpecialButton("BACK", yOffset, -200, OnBackspace);
        CreateSpecialButton("CLEAR", yOffset, 0, OnClear);
        CreateSpecialButton("OK", yOffset, 200, OnConfirm);
    }
    
    void CreateRow(string[] keys, float yOffset)
    {
        float totalWidth = (keys.Length * buttonSize) + ((keys.Length - 1) * buttonSpacing);
        float xStart = -totalWidth / 2 + buttonSize / 2;
        
        for (int i = 0; i < keys.Length; i++)
        {
            float xPos = xStart + i * (buttonSize + buttonSpacing);
            CreateButton(keys[i], xPos, yOffset);
        }
    }
    
    void CreateButton(string keyValue, float x, float y)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, keysContainer);
        RectTransform rectTransform = buttonObj.GetComponent<RectTransform>();
        
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = new Vector2(x, y);
            rectTransform.sizeDelta = new Vector2(buttonSize, buttonSize);
        }
        
        // Configurar texto
        TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.text = keyValue;
            buttonText.fontSize = 36;
        }
        
        // Configurar botón
        Button button = buttonObj.GetComponent<Button>();
        if (button != null && keyboard != null)
        {
            button.onClick.AddListener(() => keyboard.OnKeyPressed(keyValue));
        }
        
        buttonObj.name = "Key_" + keyValue;
    }
    
    void CreateSpecialButton(string label, float y, float x, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObj = Instantiate(buttonPrefab, keysContainer);
        RectTransform rectTransform = buttonObj.GetComponent<RectTransform>();
        
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = new Vector2(x, y);
            rectTransform.sizeDelta = new Vector2(buttonSize * 1.5f, buttonSize);
        }
        
        TMP_Text buttonText = buttonObj.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.text = label;
            buttonText.fontSize = 28;
        }
        
        Button button = buttonObj.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(action);
        }
        
        buttonObj.name = "Key_" + label;
    }
    
    void OnBackspace()
    {
        if (keyboard != null) keyboard.OnBackspace();
    }
    
    void OnClear()
    {
        if (keyboard != null) keyboard.OnClear();
    }
    
    void OnConfirm()
    {
        if (keyboard != null) keyboard.OnConfirm();
    }
}