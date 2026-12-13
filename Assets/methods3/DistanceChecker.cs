using UnityEngine;

public class DistanceChecker : MonoBehaviour
{
    public Transform user;
    public Transform target;

    void Start()
    {
        float distance = GetDistance(user, target);
        Debug.Log("Расстояние: " + distance.ToString("F2") + " м");

        if (distance < 1f)
        {
            Debug.Log("Too close!");
        }
    }

    float GetDistance(Transform a, Transform b)
    {
        return Vector3.Distance(a.position, b.position);
    }
}