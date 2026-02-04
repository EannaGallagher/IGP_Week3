using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score = 0;

    public void Add(int amount)
    {
        Score += amount;
    }

    public int GetScore()
    {
        return Score;
    }
}
