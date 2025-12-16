using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Video;

public class TrainMaster : MonoBehaviour
{
    [Header("Referencias Físicas")]
    public Transform trainRoot;
    public Transform startPoint;
    public Transform stopPoint;
    public Transform wagonsParent;

    [Header("Controlador de Efectos")]
    // Arrastra aquí el vagón que tenga el script TrainLvl1 (o uno cualquiera si todos suenan)
    public TrainLvl1 effectsController; 

    [Header("Tiempos")]
    public float stopTime = 20f;  
    public float travelTime = 8f; 

    // Lista pública para que arrastres tus "Screen" manualmente como en tu foto
    public List<ScreenVideoController> wagonPlayers = new List<ScreenVideoController>();
    private List<Transform> wagons = new List<Transform>();

    void Awake()
    {
        wagons.Clear();
        foreach (Transform child in wagonsParent) wagons.Add(child);
    }

    // Método vital para cambiar los videos entre vueltas
    public void ConfigureVideos(List<VideoClip> newVideos)
    {
        for (int i = 0; i < wagonPlayers.Count; i++)
        {
            // Verificamos que hay video nuevo y que el player existe
            if (i < newVideos.Count && newVideos[i] != null && wagonPlayers[i].videoPlayer != null)
            {
                wagonPlayers[i].videoPlayer.clip = newVideos[i];
                // Preparamos el video para que no tarde en cargar
                wagonPlayers[i].videoPlayer.Prepare(); 
            }
        }
    }

    public void ResetTrainPosition()
    {
        if (startPoint) trainRoot.position = startPoint.position;
    }

    public IEnumerator RunTrainSequence()
    {
        ResetTrainPosition();
        
        // Loop por cada vagón
        for (int i = 0; i < wagonPlayers.Count; i++)
        {
            if (i >= wagons.Count) break;

            // 1. ARRANCAR (Sonido y Movimiento)
            if(effectsController) effectsController.TriggerDeparture();
            
            // Movemos el tren para alinear el vagón 'i'
            yield return MoveRoutine(wagons[i]);

            // 2. LLEGADA (Frenazo y Stop Motor)
            if(effectsController) effectsController.TriggerArrival();

            // 3. REPRODUCIR VIDEO
            if (wagonPlayers[i] != null) wagonPlayers[i].PlayVideo();

            // 4. ESPERAR (Mirando por la ventana)
            yield return new WaitForSeconds(stopTime);

            // 5. CORTAR VIDEO
            if (wagonPlayers[i] != null) wagonPlayers[i].StopVideo();
        }
    }

    IEnumerator MoveRoutine(Transform targetWagon)
    {
        Vector3 startPos = trainRoot.position;
        // Calculamos cuánto mover el tren para que 'targetWagon' quede en 'stopPoint'
        Vector3 offset = stopPoint.position - targetWagon.position;
        Vector3 endPos = trainRoot.position + offset;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / travelTime;
            // SmoothStep hace que arranque lento y frene lento visualmente
            trainRoot.position = Vector3.Lerp(startPos, endPos, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
    }
}