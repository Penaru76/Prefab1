using UnityEngine;

public class GoldCounter : MonoBehaviour
{
    public GameObject[] coins;
    public int goldValue = 50;

    void Start()
    {
        int count;
        bool found = TryCountGold(coins, goldValue, out count);

        if (found)
        {
            Debug.Log("Золотых монет: " + count);
        }
        else
        {
            Debug.Log("No gold coins");
        }
    }

    bool TryCountGold(GameObject[] coins, int goldValue, out int count)
    {
        count = 0;

        foreach (GameObject coin in coins)
        {
            CoinData data = coin.GetComponent<CoinData>();

            if (data != null && data.value >= goldValue)
            {
                count++;
            }
        }

        return count > 0;
    }
}