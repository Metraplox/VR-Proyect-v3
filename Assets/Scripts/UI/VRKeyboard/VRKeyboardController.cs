using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

namespace VRCuida.UI.Keyboard
{
    public class VRKeyboardController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private GameObject keyPrefab;
        [SerializeField] private Transform keysContainer;
        
        [Header("Configuration")]
        [SerializeField] private bool autoCapitals = true;

        private void Start()
        {
            // If no keys exist, generate them
            if (keysContainer != null && keysContainer.childCount == 0 && keyPrefab != null)
            {
                GenerateKeyboard();
            }

            // Find and initialize all keys (whether generated or manual)
            var keys = GetComponentsInChildren<VRKey>();
            foreach (var key in keys)
            {
                key.Initialize(this);
            }
        }

        private void GenerateKeyboard()
        {
            string[] rows = new string[]
            {
                "1234567890",
                "QWERTYUIOP",
                "ASDFGHJKL",
                "ZXCVBNM"
            };

            foreach (string row in rows)
            {
                GameObject rowObj = new GameObject("Row");
                rowObj.transform.SetParent(keysContainer, false);
                
                // Add Layout Group to Row
                HorizontalLayoutGroup hLayout = rowObj.AddComponent<HorizontalLayoutGroup>();
                hLayout.childAlignment = TextAnchor.MiddleCenter;
                hLayout.childControlHeight = true;
                hLayout.childControlWidth = true;
                hLayout.spacing = 5;

                foreach (char c in row)
                {
                    CreateKey(c.ToString(), rowObj.transform);
                }
            }

            // Special Keys Row
            GameObject specialRow = new GameObject("Row_Special");
            specialRow.transform.SetParent(keysContainer, false);
            HorizontalLayoutGroup sLayout = specialRow.AddComponent<HorizontalLayoutGroup>();
            sLayout.childAlignment = TextAnchor.MiddleCenter;
            sLayout.childControlHeight = true;
            sLayout.childControlWidth = true;
            sLayout.spacing = 10;

            CreateKey("BACKSPACE", specialRow.transform, 2f);
            CreateKey("SPACE", specialRow.transform, 4f);
            CreateKey("ENTER", specialRow.transform, 2f);
        }

        private void CreateKey(string charKey, Transform parent, float widthMult = 1f)
        {
            GameObject keyObj = Instantiate(keyPrefab, parent);
            keyObj.name = $"Key_{charKey}";
            
            // Setup sizing if LayoutElement exists
            LayoutElement le = keyObj.GetComponent<LayoutElement>();
            if (le != null)
            {
                le.preferredWidth *= widthMult;
            }

            VRKey keyComponent = keyObj.GetComponent<VRKey>();
            if (keyComponent != null)
            {
                keyComponent.SetCharacter(charKey);
            }
        }

        public void SetInputField(TMP_InputField field)
        {
            inputField = field;
        }

        public void HandleKeyPress(string key)
        {
            if (inputField == null)
            {
                Debug.LogWarning("VRKeyboard: No InputField assigned!");
                return;
            }

            switch (key)
            {
                case "BACKSPACE":
                    Backspace();
                    break;
                case "ENTER":
                    Enter();
                    break;
                case "SPACE":
                    inputField.text += " ";
                    break;
                case "CLEAR":
                    inputField.text = "";
                    break;
                default:
                    inputField.text += key;
                    break;
            }
            
            inputField.ActivateInputField();
        }

        private void Backspace()
        {
            if (inputField.text.Length > 0)
            {
                inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
            }
        }

        private void Enter()
        {
            Debug.Log($"Submitted: {inputField.text}");
            // Optional: Close keyboard or trigger event
        }
    }
}
