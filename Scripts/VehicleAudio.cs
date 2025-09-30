using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleAudio : MonoBehaviour
{
    
    public AudioSource engineSoundSource;
    public AudioSource sirenSound;
    public AudioSource hornSound;
    
    
    // Start is called before the first frame update
    void Start()
    {
       
    }

    void OnEnable()
    {
        // Listin for AudioMager to Publish an engine start event
        AudioManager.AudioManEngineStartEvent += StartEngineSound;
        AudioManager.AudioManEngineContinueEvent +=PlayEngineSound;
        AudioManager.AudioManEngineStopEvent +=StopEngineSound;

        AudioManager.SirenStartEvent += PlaySirenSound;
        AudioManager.SirenStopEvent += StopSirenSound;

        AudioManager.HornStartEvent += PlayHornSound;
        AudioManager.HornStopEvent += StopHornSound;
        
             
    }

    void OnDisable()
    {
        //
        AudioManager.AudioManEngineStartEvent -= StartEngineSound; 
        AudioManager.AudioManEngineContinueEvent -=PlayEngineSound;
        AudioManager.AudioManEngineStopEvent -=StopEngineSound;

        AudioManager.SirenStartEvent -= PlaySirenSound;
        AudioManager.SirenStopEvent -= StopSirenSound;

        AudioManager.HornStartEvent -= PlayHornSound;
        AudioManager.HornStopEvent -= StopHornSound;

    

    }

    // ===== ENGINE SOUND PLAY & STOP

    public void PlayEngineSound()
    {
        // Play engine sound if not already playing
        if (engineSoundSource != null && !engineSoundSource.isPlaying)
        {
            Debug.LogWarning("====>EngineSoundPlay");
            engineSoundSource.Play();
        }

    }

    public void StopEngineSound()
    {
        // Stop engine sound if playing
        if (engineSoundSource != null && engineSoundSource.isPlaying)
        {
            engineSoundSource.Stop();
        }

    }


    public void StartEngineSound()
    {
         Debug.LogWarning("====>StartPoliceEngineSound");
         // Ensure engine sound source is set and set to loop
        if (engineSoundSource != null)
        {
            engineSoundSource.playOnAwake = true;
            engineSoundSource.loop = true;
            engineSoundSource.Play();
        }


    }

    // ===== SIREN SOUND PLAY & STOP

    public void PlaySirenSound()
    {

        sirenSound.Play();

    }

    public void StopSirenSound()
    {

        //sirenSound.Stop();
        Debug.Log("Police siren sound stopped");  // Debug to verify
        if (sirenSound.isPlaying)
        {
            sirenSound.Stop();
        }

    }

    // ==== HORN SOUND PLAY & STOP

    public void PlayHornSound()
    {

        hornSound.Play();

    }

    public void StopHornSound()
    {

        //sirenSound.Stop();
        Debug.Log("Police horn sound stopped");  // Debug to verify
        if (hornSound.isPlaying)
        {
            hornSound.Stop();
        }

    }




}

