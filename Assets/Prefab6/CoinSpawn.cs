using UnityEngine;

public class CoinSpawn : MonoBehaviour
{
    public GameObject coinPrefab;
    private float timer = 0f;
    public static int activeCoins = 0;

    void Start()
    {
        activeCoins = 0;
        int coinNumber = 0;

        for (int i = 0; i < 8; i++)
        {
            float x = Random.Range(-4f, 4f);
            float z = Random.Range(-4f, 4f);
            Vector3 pos = new Vector3(x, 6f, z);

            GameObject coin = Instantiate(coinPrefab, pos, Quaternion.identity);
            coin.name = "Coin_" + coinNumber;
            coinNumber++;
            activeCoins++;
        }

        Debug.Log("Создано 8 падающих монет");
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            Debug.Log("Объектов на сцене: " + activeCoins);
            timer = 0f;
        }
    }
}