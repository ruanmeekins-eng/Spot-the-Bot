using UnityEngine;
using System;
using System.Collections.Generic;

public class HighScoreManager : MonoBehaviour
{
    public int maxSavedScores = 5;

    private const string SaveKey = "SpotTheBotScores";

    [Serializable]
    private class HighScoreList
    {
        public List<HighScoreEntry> scores =
            new List<HighScoreEntry>();
    }

    private HighScoreList highScores = new HighScoreList();

    private void Awake()
    {
        LoadScores();
    }

    // Add a completed game to the high scores
    public void AddScore(int score, Difficulty difficulty,
        int correctAnswers, int totalRounds)
    {
        HighScoreEntry entry = new HighScoreEntry();

        entry.score = score;
        entry.difficulty = difficulty.ToString();
        entry.correctAnswers = correctAnswers;
        entry.totalRounds = totalRounds;
        entry.date = DateTime.Now.ToString("MM/dd/yy");

        highScores.scores.Add(entry);

        // Sort from highest to lowest
        highScores.scores.Sort(
            (a, b) => b.score.CompareTo(a.score));

        // Remove scores outside the top 10
        while (highScores.scores.Count > maxSavedScores)
        {
            highScores.scores.RemoveAt(
                highScores.scores.Count - 1);
        }

        SaveScores();
    }

    // Return the saved scores
    public List<HighScoreEntry> GetScores()
    {
        return highScores.scores;
    }

    // Save scores locally
    private void SaveScores()
    {
        string json = JsonUtility.ToJson(highScores);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    // Load previously saved scores
    private void LoadScores()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);

            highScores =
                JsonUtility.FromJson<HighScoreList>(json)
                ?? new HighScoreList();
        }
    }

    // Delete all saved scores
    public void ClearScores()
    {
        highScores.scores.Clear();

        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
