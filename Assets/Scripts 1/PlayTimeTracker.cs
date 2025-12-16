using UnityEngine;
using System;
using System.IO;

public class PlaytimeTracker : MonoBehaviour
{
    private static PlaytimeTracker instance;
    private float sessionStartTime;
    private float totalPlaytime;
    private string filePath;

    void Awake()
    {
        // Evitar duplicados si la escena carga otra vez el mismo objeto
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        sessionStartTime = Time.time;

        // Ruta del archivo CSV
        filePath = Path.Combine(Application.persistentDataPath, "playtime_log.csv");

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "Fecha,Duracion (segundos)\n");
        }
    }

    void OnApplicationQuit()
    {
        SavePlaytime();
    }

    void OnDisable()
    {
        // En caso de que el objeto se desactive o el usuario quite el visor
        SavePlaytime();
    }

    private void SavePlaytime()
    {
        totalPlaytime = Time.time - sessionStartTime;

        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string line = $"{date},{totalPlaytime:F2}\n";

        try
        {
            File.AppendAllText(filePath, line);
            Debug.Log($"[PlaytimeTracker] Tiempo guardado: {totalPlaytime:F2} segundos");
            Debug.Log($"Archivo CSV: {filePath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error al guardar CSV: {ex.Message}");
        }
    }
}
