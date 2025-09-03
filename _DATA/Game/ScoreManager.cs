using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    [SerializeField] private int score = 0;

    void OnValidate()
    {
        if (score < 0) score = 0;
    }

    public int GetScore() => score;

    public void AddScore(int value)
    {
        score += value;
    }
    
    public void ResetScore()
    {
        score = 0;
    }
}
