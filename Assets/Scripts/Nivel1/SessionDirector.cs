using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI; // Para el texto del timer

public class SessionDirector : MonoBehaviour
{
    [Header("Configuración de Contenido")]
    // Aquí arrastras tus 3 vueltas con sus músicas y videos distintos
    public List<LoopContent> vueltas; 

    [Header("Configuración de Pausa")]
    public float duracionPausa = 20f; 
    public GameObject canvasPausa; 
    public Text textoTimerPausa; // El texto UI dentro del canvas (opcional)

    [Header("Referencias Globales")]
    public TrainMaster trainMaster;
    public AudioSource musicaSource;
    public GameObject canvasLikertFinal;

    void Start()
    {
        // Limpieza inicial
        if(canvasPausa) canvasPausa.SetActive(false);
        if(canvasLikertFinal) canvasLikertFinal.SetActive(false);

        StartCoroutine(ProcesoCompleto());
    }

    IEnumerator ProcesoCompleto()
    {
        // Iteramos por las vueltas configuradas (ej: 0, 1, 2)
        for (int i = 0; i < vueltas.Count; i++)
        {
            LoopContent vueltaActual = vueltas[i];
            // Debug.Log($"Iniciando {vueltaActual.nombreVuelta}");

            // A) CONFIGURAR ENTORNOS
            // 1. Cambiar Música
            if (musicaSource && vueltaActual.musicaFondo)
            {
                musicaSource.clip = vueltaActual.musicaFondo;
                musicaSource.Play();
            }

            // 2. Inyectar Videos al Tren
            trainMaster.ConfigureVideos(vueltaActual.videosVagones);

            // B) EJECUTAR TREN (Esperamos a que termine todo el recorrido)
            yield return StartCoroutine(trainMaster.RunTrainSequence());

            // C) PAUSA (Solo si NO es la última vuelta)
            if (i < vueltas.Count - 1)
            {
                yield return StartCoroutine(RutinaPausa());
            }
        }

        // D) FIN DE EXPERIENCIA
        FinalizarSesion();
    }

    IEnumerator RutinaPausa()
    {
        // Debug.Log("Iniciando Pausa...");
        
        // Oscurecer música suavemente (opcional) o pausarla
        if(musicaSource) musicaSource.Pause();

        // Mostrar Canvas
        if(canvasPausa) canvasPausa.SetActive(true);

        // Cuenta regresiva visual (sin congelar Time.timeScale)
        float timer = duracionPausa;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            
            // Actualizar texto si existe
            if(textoTimerPausa) 
                textoTimerPausa.text = $"Continuamos en {Mathf.CeilToInt(timer)}s";

            yield return null;
        }

        // Ocultar Canvas
        if(canvasPausa) canvasPausa.SetActive(false);
        
        // Reanudar música (el siguiente loop cambiará el clip de todas formas, 
        // pero esto evita silencio incómodo si hay delay)
        if(musicaSource) musicaSource.UnPause();
    }

    void FinalizarSesion()
    {
        if(musicaSource) musicaSource.Stop();
        if(canvasLikertFinal) canvasLikertFinal.SetActive(true);
        // Debug.Log("Experiencia completada.");
    }
}