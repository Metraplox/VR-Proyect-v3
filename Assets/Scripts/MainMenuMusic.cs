using UnityEngine;

/// <summary>
/// Reproduce música de fondo en el MainMenu en loop.
/// </summary>
public class MainMenuMusic : MonoBehaviour
{
    [Header("Configuración de Audio")]
    [Tooltip("Clip de música a reproducir")]
    public AudioClip musicClip;
    
    [Tooltip("Volumen de la música (0-1)")]
    [Range(0f, 1f)]
    public float volume = 0.5f;
    
    [Tooltip("Reproducir en loop")]
    public bool loop = true;
    
    [Tooltip("Reproducir al iniciar")]
    public bool playOnStart = true;

    private AudioSource audioSource;

    void Awake()
    {
        // Crear o obtener AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Configurar AudioSource
        audioSource.clip = musicClip;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D audio (no espacial)
    }

    void Start()
    {
        if (playOnStart && musicClip != null)
        {
            PlayMusic();
        }
    }

    public void PlayMusic()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
            Debug.Log("[MainMenuMusic] Música iniciada.");
        }
    }

    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            Debug.Log("[MainMenuMusic] Música detenida.");
        }
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }
}
