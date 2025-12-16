using UnityEngine;
using TMPro;
using System.Collections;

public class BreathingLogic : MonoBehaviour
{
    [Header("UI Elements")]
    public Transform lungSphere; // La esfera que se infla
    public TextMeshPro guideText; // El texto que dice "Inhala", etc.

    [Header("Configuración (Segundos)")]
    public float stepDuration = 4.0f; // 4 segundos para respiración cuadrada

    [Header("Tamaños")]
    public float minScale = 0.5f; // Tamaño desinflado
    public float maxScale = 1.5f; // Tamaño inflado
    private readonly float baseScale = 1.0f; // Tamaño base

    private bool isRunning = false;

    // Esta función la llamaremos desde el otro script
    public void BeginExercise()
    {
        if (!isRunning)
        {
            isRunning = true;
            gameObject.SetActive(true); // Hacemos visible todo el objeto
            StartCoroutine(BreathingRoutine());
        }
    }

    // Esta función se llama sola cada vez que haces SetActive(false)
    void OnDisable()
    {
        isRunning = false; // Reseteamos el interruptor
        StopAllCoroutines(); // Detenemos cualquier animación que haya quedado a medias

        // Opcional: Resetear el tamaño de la esfera al original por si acaso
        if (lungSphere != null) lungSphere.localScale = new Vector3(minScale, minScale, minScale);
    }

    IEnumerator BreathingRoutine()
    {
        guideText.text = "Preparate";
        yield return StartCoroutine(ScaleSphere(baseScale, minScale, stepDuration));

        while (true) // Bucle infinito hasta que termine la app
        {
            // 1. INHALAR (Crecer)
            guideText.text = "Inhala";
            yield return StartCoroutine(ScaleSphere(minScale, maxScale, stepDuration));

            // 2. RETENER (Mantener grande)
            guideText.text = "Mantén";
            yield return new WaitForSeconds(stepDuration);

            // 3. EXHALAR (Achicar)
            guideText.text = "Exhala";
            yield return StartCoroutine(ScaleSphere(maxScale, minScale, stepDuration));

            // 4. RETENER (Mantener vacío)
            guideText.text = "Mantén";
            yield return new WaitForSeconds(stepDuration);
        }
    }

    // Una pequeña rutina auxiliar para cambiar el tamaño suavemente
    IEnumerator ScaleSphere(float startSize, float endSize, float duration)
    {
        float timer = 0f;
        Vector3 initialScale = new Vector3(startSize, startSize, startSize);
        Vector3 targetScale = new Vector3(endSize, endSize, endSize);

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = timer / duration;

            // Lerp hace la transición suave matemática entre dos valores
            lungSphere.localScale = Vector3.Lerp(initialScale, targetScale, progress);
            yield return null;
        }
        lungSphere.localScale = targetScale; // Asegurar tamaño final exacto
    }
}