using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndlessLevelHandler : MonoBehaviour
{
    [SerializeField]
    GameObject[] sectionsPrefab;

    GameObject[] sectionsPool = new GameObject[20];
    Transform playerCarTransform;

    // The sections visible in the game and taken from sectionsPool
    GameObject[] section = new GameObject[10];

    WaitForSeconds waitFor100ms = new WaitForSeconds(0.1f);

    const float sectionLength = 26;

    [SerializeField]
    RandomObjectSpawner randomObjectSpawner; // Reference to the RandomObjectSpawner

    void Start()
    {   
        // Find the player
        playerCarTransform = GameObject.FindGameObjectWithTag("Player").transform;

        // Create the pool and fill with gameObjects
        int prefabIndex = 0;

        // Create pool for endless sections
        for (int i = 0; i < sectionsPool.Length; i++)
        {
            sectionsPool[i] = Instantiate(sectionsPrefab[prefabIndex]);
            sectionsPool[i].SetActive(false);

            prefabIndex++;

            // Loop the prefab index if we run out of prefabs
            if (prefabIndex > sectionsPrefab.Length - 1)
            {
                prefabIndex = 0;
            }
        }

        // Add the first sections to the road
        for (int i = 0; i < section.Length; i++)
        {
            // Get a random section
            GameObject randomSection = GetRandomSectionFromPool();

            randomSection.transform.position = new Vector3(sectionsPool[i].transform.position.x, 0, i * sectionLength);
            randomSection.SetActive(true);

            // Set the section in the array
            section[i] = randomSection;

            // Spawn objects on the newly activated road section
            randomObjectSpawner.SpawnObjects(randomSection); // Add this line
        }

        StartCoroutine(UpdateLessOftenCO());
    }

    IEnumerator UpdateLessOftenCO()
    {
        while (true)
        {
            UpdateSectionPositions();
            yield return waitFor100ms;
        }
    }

    void UpdateSectionPositions()
    {
        for (int i = 0; i < section.Length; i++)
        {
            // Check if section is too far behind
            if (section[i].transform.position.z - playerCarTransform.position.z < -sectionLength)
            {
                // Store the position of the section and disable it
                Vector3 lastSectionPosition = section[i].transform.position;
                section[i].SetActive(false);

                // Get a new section, enable it, and move it forward
                section[i] = GetRandomSectionFromPool();

                // Move the new section in front and activate it
                section[i].transform.position = new Vector3(lastSectionPosition.x, 0, lastSectionPosition.z + sectionLength * section.Length);
                section[i].SetActive(true);

                // Spawn objects on the newly activated road section
                randomObjectSpawner.SpawnObjects(section[i]); // Add this line
            }
        }
    }

    GameObject GetRandomSectionFromPool()
    {
        int randomIndex = Random.Range(0, sectionsPool.Length);
        bool isNewSectionFound = false;

        while (!isNewSectionFound)
        {
            if (!sectionsPool[randomIndex].activeInHierarchy)
            {
                isNewSectionFound = true;
            }
            else
            {
                // If it was active, find another one
                randomIndex++;

                if (randomIndex > sectionsPool.Length - 1)
                {
                    randomIndex = 0;
                }
            }
        }

        return sectionsPool[randomIndex];
    }
}


