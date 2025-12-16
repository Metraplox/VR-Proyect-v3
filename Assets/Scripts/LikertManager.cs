using UnityEngine;
using UnityEngine.SceneManagement;

public class LikertManager : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Arrastra aquí el GameObject del Canvas entero para ocultarlo al final")]
    public GameObject panelLikertCompleto;

    public void RegistrarPuntuacion(int puntuacion)
    {
        Debug.Log("El usuario ha seleccionado la puntuación: " + puntuacion);

        CerrarPanel();

        // Cargar la escena de menú principal
        SceneManager.LoadScene("MainMenu");
    }


    void CerrarPanel()
    {
        if (panelLikertCompleto != null)
        {
            panelLikertCompleto.SetActive(false);
            Debug.Log("Evaluación finalizada. Panel cerrado.");
        }
    }
}