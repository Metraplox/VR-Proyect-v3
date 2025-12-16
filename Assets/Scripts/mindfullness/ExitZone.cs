using UnityEngine;
using UnityEngine.SceneManagement; // <--- NECESARIO para cambiar de escena
using UnityEngine.UI;
using System.Collections;

public class ExitZone : MonoBehaviour
{
    [Header("Configuración")]
    public string sceneToLoad = "MenuPrincipal"; // El nombre EXACTO de la escena de menú
    public float fadeDuration = 1.0f;

    [Header("Referencias")]
    public Image blackPanel; // Usamos el mismo panel negro de siempre

    private bool hasActivated = false;

    void OnTriggerEnter(Collider other)
    {
        if (hasActivated) return;

        // Filtro para que el suelo no active la salida por error
        if (other.gameObject.name.Contains("Terrain") || other.gameObject.name.Contains("Plane")) return;

        Debug.Log("Saliendo del nivel...");
        StartCoroutine(LeaveLevelSequence());
    }

    IEnumerator LeaveLevelSequence()
    {
        hasActivated = true;

        // 1. Fundido a Negro
        if (blackPanel != null)
        {
            blackPanel.gameObject.SetActive(true);
            float timer = 0f;
            Color start = new Color(0, 0, 0, 0);
            Color end = new Color(0, 0, 0, 1);

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                blackPanel.color = Color.Lerp(start, end, timer / fadeDuration);
                yield return null;
            }
            blackPanel.color = end;
        }

        // 2. Esperar un momentito en negro
        yield return new WaitForSeconds(0.5f);

        // 3. Cargar la otra escena
        // IMPORTANTE: El nombre debe coincidir exactamente con el archivo de la escena
        SceneManager.LoadScene(sceneToLoad);
    }
}