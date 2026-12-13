using UnityEngine;
using TMPro;

public class Task3_HUD : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        GameManager.Instance.OnScoreChanged += UpdateScore;
    }

    void OnDestroy()
    {
        GameManager.Instance.OnScoreChanged -= UpdateScore;
    }

    void UpdateScore(int newScore)
    {
        scoreText.text = "Счёт: " + newScore;
    }
}