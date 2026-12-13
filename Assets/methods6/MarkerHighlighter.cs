using UnityEngine;

public class MarkerHighlighter : MonoBehaviour
{
    public GameObject[] markers;

    void Start()
    {
        foreach (GameObject marker in markers)
        {
            Highlight(marker);
        }

        if (markers != null && markers.Length > 0)
        {
            Highlight(markers[0], Color.yellow);
        }
    }

    void Highlight(GameObject obj)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (r != null)
        {
            r.material.color = Color.green;
        }
    }

    void Highlight(GameObject obj, Color color)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (r != null)
        {
            r.material.color = color;
        }
    }
}