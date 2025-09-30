
using UnityEngine;
using System;

public class CarController : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 50f;
    private Rigidbody rb;

    public static event Action EngineStartEvent;
    public static event Action EngineStopEvent;
    public static event Action BackgroundMusicStopEvent;
    
    public static event Action SirenEvent;
    public static event Action HornEvent;

    public static event Action ChangeEmergencyVehicleEvent;

    private bool wasMoving = false; // Track the previous movement state

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;

        // Move the car forward and backward
        transform.Translate(0, 0, move);

        // Turn the car left and right
        transform.Rotate(0, turn, 0);

        // Handle engine noise based on movement
        HandleEngineNoise(move);

        InputController();
        
    }


    void InputController()
    {
        // Handle background music toggle with the "M" key
        if (Input.GetKeyDown(KeyCode.M))
        {
            /*
            
            START BACKGROUND MUSIC EVENT  - PUBLISH TO AUDIOMANAGER SUBSCRIBER - AUDIO MANAGER WILL SEND BACKGROUND MUSIC EVENT TO VEHICLE-AUDIO
            AND VEHICLE-AUDIO WILL TOGGLE BACKGROUND MUSIC ON AND OFF WHEN M KEY IS PRESSED

            */ 

            Debug.Log("Background music toggle pressed.");
            BackgroundMusicStopEvent?.Invoke();
        }
        if(Input.GetKeyDown(KeyCode.P))
        {
            // START SIREN EVENT - PUBLISH TO AUDIOMANAGER SUBSCRIBER
            Debug.Log("Siren music toggle pressed.");
            SirenEvent?.Invoke();

        }
        if(Input.GetKeyDown(KeyCode.H))
        {
            // START HORN EVENT - PUBLISH TO AUDIOMANAGER SUBSCRIBER 
            Debug.Log("Horn toggle pressed.");
            HornEvent?.Invoke();
        }

         if(Input.GetKeyDown(KeyCode.C))
        {
            // Code to change emergency vehicle...
            Debug.Log("Change emergency vehicle.");
            ChangeEmergencyVehicleEvent?.Invoke();

        }

    }

    void HandleEngineNoise(float move)
    {
        bool isMoving = move > 0.0f;

        if (isMoving && !wasMoving)
        {
            // Start engine noise if not already moving
            EngineStartEvent?.Invoke();
        }
        else if (!isMoving && wasMoving)
        {
            // Stop engine noise if previously moving
            EngineStopEvent?.Invoke();
        }

        // Update the previous movement state
        wasMoving = isMoving;
    }

    
}

