using UnityEngine;
using System.Collections;

public class TrainLvl1 : MonoBehaviour
{
    [Header("Animations")]
    public Animator animator;

    [Header("Sounds")]
    public AudioSource engineSound;
    public AudioSource breakSound;

    // Eliminamos lógica automática. Solo responde órdenes.

    public void TriggerDeparture() // El TrainMaster llamará esto
    {
        PlayEngineSound();
        if(animator) 
        {
            animator.SetBool("isStopped", false);
            animator.SetTrigger("Depart");
        }
    }

    public void TriggerArrival() // El TrainMaster llamará esto
    {
        PlayBrakeSound();
        StopEngineSound();
        if(animator) animator.SetBool("isStopped", true);
    }

    void PlayBrakeSound()
    {
        if (breakSound != null)
        {
            breakSound.Play();
            StartCoroutine(StopBreakSoundAfterSeconds(0.5f)); 
        }
    }

    IEnumerator StopBreakSoundAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (breakSound != null && breakSound.isPlaying) breakSound.Stop();
    }

    void StopEngineSound()
    {
        if (engineSound != null && engineSound.isPlaying) engineSound.Stop();
    }

    void PlayEngineSound()
    {
        if (engineSound != null && !engineSound.isPlaying) engineSound.Play();
    }
}