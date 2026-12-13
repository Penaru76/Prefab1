using UnityEngine;

public class CoinDrop : MonoBehaviour
{
    public GameObject coinPrefab;

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            float randomX = Random.Range(-3f, 3f);
            float randomZ = Random.Range(-3f, 3f);
            float fixedY = 5f;
            
            Vector3 spawnPosition = new Vector3(randomX, fixedY, randomZ);
            
            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
        
        Debug.Log("Создано 5 падающих монет");
    }
}