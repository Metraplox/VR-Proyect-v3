using UnityEngine;

public class SimpleMusicPlayer : MonoBehaviour
{
    public AudioClip[] songs;  // Arrastra audios aquí
    public float volume = 0.5f;
    
    private AudioSource audioPlayer;
    private int currentSong = 0;
    
    void Start()
    {
        audioPlayer = gameObject.AddComponent<AudioSource>();
        audioPlayer.volume = volume;
        
        if (songs.Length > 0)
        {
            PlaySong(currentSong);
        }
    }
    
    void Update()
    {
        if (songs.Length > 0 && !audioPlayer.isPlaying)
        {
            currentSong = (currentSong + 1) % songs.Length;
            PlaySong(currentSong);
        }
    }
    
    void PlaySong(int index)
    {
        audioPlayer.clip = songs[index];
        audioPlayer.Play();
    }
}