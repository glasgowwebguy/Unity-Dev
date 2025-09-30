using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    
    public AudioClip backgroundMusic; // Assign this in the Inspector
    
    public AudioSource hornSound;
    public AudioSource crashSound;

    private static AudioSource audioSource;

    private static bool isMusicPlaying = true; // Track if music is playing
    private static bool isSirenPlaying = false;
    private static bool isHornPlaying = false;

    public static event Action AudioManEngineStartEvent;
    public static event Action AudioManEngineStopEvent;
    public static event Action AudioManEngineContinueEvent;

    public static event Action SirenStartEvent;
    public static event Action SirenStopEvent;

    public static event Action HornStartEvent;
    public static event Action HornStopEvent;
    


    

    void Awake()
    {
        // ===== Initialize audioSource
        if (audioSource == null)
        {
            GameObject audioObject = new GameObject("BackgroundMusic");
            audioSource = audioObject.AddComponent<AudioSource>();
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.playOnAwake = false; // Don't play automatically, control it via script
            audioSource.volume = 0.5f; // Adjust volume as needed
   
        }
    }

    void Start()
    {
        
        //Start the engine sound
        StartEngineSound();
       
        // Start the background music if it's not already playing
        PlayBackGroundMusic();
    }

    void OnEnable()
    {
        // ===== Subscribe to sound effects
        DamageOnCollision.CrashEvent += PlayCrashSound;
        CarController.EngineStartEvent += EngineContinueSound;
        CarController.EngineStopEvent += StopEngineSound;
        CarController.BackgroundMusicStopEvent += ToggleBackGroundMusic;

        CarController.SirenEvent += ToggleSirenSound;
        CarController.HornEvent += ToggleHornSound;
    }

    void OnDisable()
    {
        // ===== Unsubscribe from sound effects
        DamageOnCollision.CrashEvent -= PlayCrashSound;
        CarController.EngineStartEvent -= EngineContinueSound;
        CarController.EngineStopEvent -= StopEngineSound;
        CarController.BackgroundMusicStopEvent -=  ToggleBackGroundMusic;

        CarController.SirenEvent -= ToggleSirenSound;
        CarController.HornEvent -= ToggleHornSound;
    }


    // ========== START CRASH SOUND

    void PlayCrashSound()
    {
        // Stop all current audio and play the crash sound
        crashSound.Play();
        //crashSound.volume = 5;
        Debug.Log("Crash sound played");
    }
 
    // =========== START HORN SOUND

    void ToggleHornSound()
    {
        if (isHornPlaying)
        {
            isHornPlaying = false;
            Debug.Log("Siren Toggle Off");
            StopHornSound();
            
        }
        else
        {
            isHornPlaying = true;
            
            Debug.Log("Siren Toggle On");
            PlayHornSound();
        }

    }

    void PlayHornSound()
    {
        // Publish a Play horn sound to the subscriber i.e the VehicleAudio Object!
        HornStartEvent?.Invoke();
       
    }

    void StopHornSound()
    {
         
        HornStopEvent?.Invoke();  

    }

    // ========== START SIREN SOUND

    void ToggleSirenSound()
    {
        if (isSirenPlaying)
        {
            isSirenPlaying = false;
            Debug.Log("Siren Toggle Off");
            StopSirenSound();
            
        }
        else
        {
            isSirenPlaying = true;
            
            Debug.Log("Siren Toggle On");
            PlaySirenSound();
        }

    }

    void PlaySirenSound()
    {

        SirenStartEvent?.Invoke();
             
    }

    void StopSirenSound()
    {
       
        SirenStopEvent?.Invoke();

    }

    // ========= START ENGINE SOUND
    
    void StartEngineSound()
    {
        
        AudioManEngineStartEvent?.Invoke();

    }

    void StopEngineSound()
    {
       
        AudioManEngineStopEvent?.Invoke();

    }
    
    void EngineContinueSound()
    {

       AudioManEngineContinueEvent?.Invoke();
           

    }

    // ========= START BACKGROUND MUSIC

    void ToggleBackGroundMusic()
    {
        if (isMusicPlaying)
        {
            StopBackGroundMusic();
        }
        else
        {
            PlayBackGroundMusic();
        }
    }

     void PlayBackGroundMusic()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
            isMusicPlaying = true;
            Debug.Log("Background music started");
        }
    }

    void StopBackGroundMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            isMusicPlaying = false;
            Debug.Log("Background music stopped");
        }
    }
    

    
}


