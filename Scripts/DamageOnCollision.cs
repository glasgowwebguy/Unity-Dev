using UnityEngine;
using System;

public class DamageOnCollision : MonoBehaviour
{
    
    public static event Action CrashEvent;
    
    void OnTriggerEnter(Collider other) 
    {
         if (other.gameObject.tag == "Player" || other.gameObject.tag == "Ambulance")
        {
            
            PlayCrashNoise();
             // 1
            //Manager.Instance.score++;
            Destroy(this.gameObject);
            Debug.Log("Item collected!");

        }

    }
    public void PlayCrashNoise()
    {
        
        Debug.Log("Crash");

        // Trigger, Publish the crash event to subscribed listener ==>  AudioManager
        CrashEvent?.Invoke();
    }
    
}