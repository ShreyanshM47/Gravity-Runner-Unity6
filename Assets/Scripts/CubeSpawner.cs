using UnityEngine;
using System.Collections.Generic;

public class CubeSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public int totalCubesToSpawn = 10;
    
    public void GenerateLevel()
    {
        GameObject[] points = GameObject.FindGameObjectsWithTag("SpawnPoint");
        List<GameObject> availablePoints = new List<GameObject>(points);

        if (availablePoints.Count < totalCubesToSpawn)
        {
            Debug.LogError("Not enough SpawnPoints in the scene!");
            return;
        }

        for (int i = 0; i < totalCubesToSpawn; i++)
        {
            int randomIndex = Random.Range(0, availablePoints.Count);
            Transform spawnTransform = availablePoints[randomIndex].transform;

            Instantiate(cubePrefab, spawnTransform.position, spawnTransform.rotation);
            
            availablePoints.RemoveAt(randomIndex);
        }
    }
}