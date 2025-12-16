using UnityEngine;
using System.Collections;




public class Train : MonoBehaviour
{
    [Header("Animations")]
    public Animator animator;

    [Header("Sounds")]
    public AudioSource engineSound;
    public AudioSource breakSound;
    public AudioSource narratorAudio;

    [Header("Durations")]
    public float breakSoundDuration = 0.5f;
    
    void Start()
    {
        //Configurar VideoPlayer
        
        animator.SetTrigger("Arrived");


        PlayEngineSound();
    }

    // -----------------------------
    // Animation Event Methods
    // -----------------------------

    public void PlayBrakeSound()
    {
        if (breakSound != null)
        {
            breakSound.Play();
            StartCoroutine(StopBreakSoundAfterSeconds(breakSoundDuration));
        }
    }

    private IEnumerator StopBreakSoundAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (breakSound != null && breakSound.isPlaying)
        {
            breakSound.Stop();
        }
    }


    public void StopEngineSound()
    {
        if (engineSound != null && engineSound.isPlaying)
        {
            engineSound.Stop();
        }
    }


    public void PlayEngineSound()
    {
        if (engineSound != null && !engineSound.isPlaying)
        {
            engineSound.Play();
        }
    }

    public void OnTrainStopped()
    {
        Debug.Log("El tren se ha detenido.");


        StopEngineSound();


        if (narratorAudio != null)
        {
            narratorAudio.Play();
            Invoke(nameof(DepartTrain), narratorAudio.clip.length);
        }
        else
        {
            Invoke(nameof(DepartTrain), 2f);
        }

        animator.SetBool("isStopped", true);
    }

    public void DepartTrain()
    {
        Debug.Log("El tren parte.");


        PlayEngineSound();

        animator.SetTrigger("Depart");
        animator.SetBool("isStopped", false);
    }
}
