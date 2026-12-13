using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public event Action<int> OnScoreChanged;
    int score = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int v)
    {
        score += v;                   
        OnScoreChanged?.Invoke(score);
    }
}