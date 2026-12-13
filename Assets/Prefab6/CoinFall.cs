using UnityEngine;

public class CoinFall : MonoBehaviour
{
    void FixedUpdate()
    {
        if (transform.position.y < -2f)
        {
            Debug.Log("Удалена монета: " + gameObject.name);
            CoinSpawn.activeCoins--;
            Destroy(gameObject);
        }
    }
}