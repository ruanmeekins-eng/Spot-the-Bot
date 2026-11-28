using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public Difficulty CurrentDifficulty { get; private set; }
        = Difficulty.Medium;

    public float RoundTime { get; private set; } = 15f;
    public int MaxPoints { get; private set; } = 150;
    public int MinPoints { get; private set; } = 50;
    public int IncorrectPenalty { get; private set; } = 25;

    public void SetEasy()
    {
        CurrentDifficulty = Difficulty.Easy;

        RoundTime = 20f;
        MaxPoints = 100;
        MinPoints = 50;
        IncorrectPenalty = 0;
    }

    public void SetMedium()
    {
        CurrentDifficulty = Difficulty.Medium;

        RoundTime = 15f;
        MaxPoints = 150;
        MinPoints = 50;
        IncorrectPenalty = 25;
    }

    public void SetHard()
    {
        CurrentDifficulty = Difficulty.Hard;

        RoundTime = 10f;
        MaxPoints = 200;
        MinPoints = 50;
        IncorrectPenalty = 50;
    }
}
