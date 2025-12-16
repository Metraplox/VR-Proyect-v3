using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ExperienceManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Image blackPanel;       // El panel negro (En el Canvas de Cámara)
    public TextMeshProUGUI welcomeText; // El texto (En el Canvas del Mundo)

    [Header("Settings")]
    public float fadeDuration = 3.0f;
    public float textStayDuration = 4.0f; // Cuánto tiempo se queda el texto antes de irse
    public AudioSource backgroundMusic;

    void Start()
    {
        // 1. Configurar estado inicial (Todo negro, texto invisible)
        if (blackPanel != null)
        {
            blackPanel.gameObject.SetActive(true);

            // Aseguramos que empiece negro
            blackPanel.color = new Color(0, 0, 0, 1);
        }

        if (welcomeText != null)
        {
            // El texto empieza con alpha 0 (invisible) para aparecer suavemente
            Color t = welcomeText.color;
            t.a = 0f;
            welcomeText.color = t;
        }

        if (backgroundMusic != null) backgroundMusic.Play();

        // 2. Iniciar la secuencia
        StartCoroutine(IntroSequence());
    }

    IEnumerator IntroSequence()
    {
        float timer = 0f;
        Color panelColor = blackPanel.color;
        Color textColor = welcomeText.color;

        // FASE 1: El panel negro se aclara (Fade In de la escena)
        // Y al mismo tiempo el texto aparece
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            // Panel: De 1 (negro) a 0 (transparente)
            panelColor.a = Mathf.Lerp(1f, 0f, progress);
            blackPanel.color = panelColor;

            // Texto: De 0 (invisible) a 1 (visible)
            if (welcomeText != null)
            {
                textColor.a = Mathf.Lerp(0f, 1f, progress);
                welcomeText.color = textColor;
            }

            yield return null;
        }

        // Asegurar valores finales fase 1
        panelColor.a = 0f;
        blackPanel.color = panelColor;
        blackPanel.gameObject.SetActive(false); // Apagamos el panel para ahorrar recursos

        // FASE 2: Esperar leyendo el texto
        yield return new WaitForSeconds(textStayDuration);

        // FASE 3: El texto desaparece suavemente (Fade Out del texto)
        timer = 0f;
        while (timer < 2.0f) // 2 segundos para que se vaya el texto
        {
            timer += Time.deltaTime;
            float progress = timer / 2.0f;

            if (welcomeText != null)
            {
                textColor.a = Mathf.Lerp(1f, 0f, progress);
                welcomeText.color = textColor;
            }
            yield return null;
        }

        // Apagar el objeto de texto al final
        if (welcomeText != null) welcomeText.gameObject.SetActive(false);
    }
}