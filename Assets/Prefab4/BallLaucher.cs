using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        rb.AddForce(Vector3.up * 8f, ForceMode.Impulse);
        
        Debug.Log("Шар подброшен!");
    }

    void FixedUpdate()
    {
        if (transform.position.y < -2f)
        {
            Debug.Log("Ball fell");
        }
    }
}