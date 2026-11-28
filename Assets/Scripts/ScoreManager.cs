using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Scoring Settings")]
    public int maxPoints = 150;
    public int minPoints = 50;
    public int incorrectPenalty = 25;

    public int Score { get; private set; }

    // Calculate points for a correct answer
    public int CorrectAnswer(float timeRemaining, float totalTime)
    {
        float timeRatio = 0f;

        if (totalTime > 0)
        {
            timeRatio = Mathf.Clamp01(
                timeRemaining / totalTime);
        }

        int points = Mathf.RoundToInt(
            Mathf.Lerp(minPoints, maxPoints, timeRatio));

        Score += points;

        return points;
    }

    // Deduct points for an incorrect answer
    public int IncorrectAnswer()
    {
        int previousScore = Score;

        Score = Mathf.Max(0, Score - incorrectPenalty);

        return Score - previousScore;
    }

    // Reset the score for a new game
    public void ResetScore()
    {
        Score = 0;
    }
}