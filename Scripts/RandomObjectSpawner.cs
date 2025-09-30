using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RandomObjectSpawner : MonoBehaviour
{
    public GameObject[] objectsToSpawn; // Array of objects (e.g., `a` and `a4`) to spawn randomly
    public float roadLength = 26f; // Length of the road segment to calculate random Z position

    public Vector2 spawnRangeX = new Vector2(-2.5f, 2.5f); // X-axis spawn range (side to side on road)
    public float spawnY = 0.34f; // Fixed Y position
    public Vector2 spawnRangeZ = new Vector2(0.75f, 1.02f); // Z-axis spawn range (fixed range)

    // Method to spawn random objects on the given road segment
    public void SpawnObjects(GameObject road)
    {
        Debug.Log("SpawnObjects called for road: " + road.name);
        
        if (objectsToSpawn == null || objectsToSpawn.Length == 0)
        {
            Debug.LogWarning("No objects set to spawn on the road.");
            return;
        }

        int numberOfObjects = Random.Range(1, 3);
        Debug.Log("Spawning " + numberOfObjects + " object(s) on road: " + road.name);

        for (int i = 0; i < numberOfObjects; i++)
        {
            GameObject randomObject = objectsToSpawn[Random.Range(0, objectsToSpawn.Length)];
            Debug.Log("Spawning object: " + randomObject.name);

            Vector3 spawnPosition = new Vector3(
                Random.Range(spawnRangeX.x, spawnRangeX.y), // X position
                spawnY, // Fixed Y position
                road.transform.position.z + Random.Range(spawnRangeZ.x, spawnRangeZ.y) // Z position relative to the road
            );

            GameObject spawnedObject = Instantiate(randomObject, spawnPosition, Quaternion.identity);
            //Debug.Log("Object spawned at position: " + spawnPosition);
        }
    }
}


