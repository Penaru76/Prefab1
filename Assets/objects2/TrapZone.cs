using UnityEngine;

public class TrapZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trap!");
            Destroy(other.gameObject);
        }
    }
}