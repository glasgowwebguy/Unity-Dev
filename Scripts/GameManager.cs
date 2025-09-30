using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool isSceneTransitioning = false;

    void Update()
    {
        // Check for keyboard input to change vehicle
        if (Input.GetKeyDown(KeyCode.C) && !isSceneTransitioning)
        {
            LoadNextLevel();
        }
    }

    void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Debugging logs
        Debug.Log($"Current Scene Index: {currentSceneIndex}");
        Debug.Log($"Next Scene Index: {nextSceneIndex}");

        // If next scene index is out of bounds, wrap around to the first scene
        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }

        // Debugging log for final scene index to load
        Debug.Log($"Loading Scene Index: {nextSceneIndex}");

        // Load the next scene
        // Use LoadSceneMode.Single to unload the current scene
        SceneManager.LoadScene(nextSceneIndex, LoadSceneMode.Single);
    }

    void Awake()
    {
        // Make sure this instance of GameManager persists across scenes
        DontDestroyOnLoad(gameObject);

        // Ensure there's only one GameManager instance
        if (FindObjectsOfType<GameManager>().Length > 1)
        {
            Destroy(gameObject);
        }
    }
}

