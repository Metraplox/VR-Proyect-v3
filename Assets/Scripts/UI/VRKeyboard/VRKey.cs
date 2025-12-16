using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace VRCuida.UI.Keyboard
{
    public class VRKey : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private string character;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Button button;

        private VRKeyboardController keyboardController;

        private void OnValidate()
        {
            if (label != null && !string.IsNullOrEmpty(character))
            {
                label.text = character;
                gameObject.name = $"Key_{character}";
            }
            
            if (button == null) button = GetComponent<Button>();
        }

        public void Initialize(VRKeyboardController controller)
        {
            keyboardController = controller;
            if (button != null)
            {
                button.onClick.AddListener(OnKeyPress);
            }
        }

        public void SetCharacter(string newChar)
        {
            character = newChar;
            if (label != null) label.text = character;
            gameObject.name = $"Key_{character}";
        }

        private void OnKeyPress()
        {
            if (keyboardController != null)
            {
                keyboardController.HandleKeyPress(character);
            }
        }
    }
}
