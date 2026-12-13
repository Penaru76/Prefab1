using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    void Start()
    {
        int spawnedCount = 0;

        for (int i = 0; i < 10; i++)
        {
            float randomX = Random.Range(-5f, 5f);
            float randomZ = Random.Range(-5f, 5f);
            float fixedY = 1f;

            Vector3 spawnPosition = new Vector3(randomX, fixedY, randomZ);

            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);

            spawnedCount++;
        }

        Debug.Log("Всего создано монет: " + spawnedCount);
    }
}
