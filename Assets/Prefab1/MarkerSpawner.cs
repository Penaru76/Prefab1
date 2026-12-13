using UnityEngine;

public class MarkerSpawner : MonoBehaviour
{
    public GameObject markerPrefab;

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            Vector3 spawnPosition = new Vector3(i * 2f, 0f, 0f);
            
            GameObject spawnedMarker = Instantiate(markerPrefab, spawnPosition, Quaternion.identity);
            
            Debug.Log("Создан маркер: " + spawnedMarker.name);
        }
    }
}   