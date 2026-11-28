using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject difficultyPanel;
    public GameObject gameplayPanel;
    public GameObject resultsPanel;
    public GameObject previousScoresPanel;
    public GameObject howToPlayPanel;

    [Header("Managers")]
    public DifficultyManager difficultyManager;
    public HighScoreManager highScoreManager;

    [Header("Gameplay Images")]
    public Image leftImage;
    public Image rightImage;

    [Header("Image Feedback")]
    public Image leftImageBorder;
    public Image rightImageBorder;

    [Header("Gameplay Buttons")]
    public Button leftImageButton;
    public Button rightImageButton;
    

    [Header("Gameplay Text")]
    public TMP_Text roundText;
    public TMP_Text requestText;
    public TMP_Text feedbackText;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text currentDifficultyText;
    public TMP_Text scoresText;

    [Header("Results")]
    public TMP_Text resultsText;

    private void Start()
    {
        ShowMainMenu();
    }

    // PANEL NAVIGATION

    private void HideAllPanels()
    {
        mainMenuPanel.SetActive(false);
        difficultyPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        resultsPanel.SetActive(false);
        previousScoresPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    public void ShowMainMenu()
    {
        HideAllPanels();
        mainMenuPanel.SetActive(true);
        UpdateDifficultyText();
    }

    public void ShowDifficulty()
    {
        HideAllPanels();
        difficultyPanel.SetActive(true);
    }

    public void ShowGameplay()
    {
        HideAllPanels();
        gameplayPanel.SetActive(true);
    }

    public void ShowResults()
    {
        HideAllPanels();
        resultsPanel.SetActive(true);
    }

    public void ShowPreviousScores()
    {
        HideAllPanels();
        previousScoresPanel.SetActive(true);
        DisplayHighScores();
    }

    public void ShowHowToPlayPanel()
    {
        HideAllPanels();
        howToPlayPanel.SetActive(true);
    }

    // GAMEPLAY UI

    public void DisplayImages(Sprite left, Sprite right)
    {
        leftImage.sprite = left;
        rightImage.sprite = right;
    }

    public void UpdateRound(int current, int total)
    {
        roundText.text = "Round: " + current + "/" + total;
    }

    public void DisplayRequest(bool wantsAI)
    {
        if (wantsAI)
        {
            requestText.text =
                "Select the AI generated image!";
        }
        else
        {
            requestText.text =
                "Select the human made image!";
        }
    }

    public void ShowFeedback(bool correct, int points)
    {
        if (correct)
        {
            feedbackText.text = "Correct +" + points;
            feedbackText.color = Color.green;
        }
        else
        {
            feedbackText.text = "Incorrect " + points;
            feedbackText.color = Color.red;
        }
    }

    public void ClearFeedback()
    {
        feedbackText.text = "";
    }

    public void SetImageButtonsInteractable(bool value)
    {
        leftImageButton.interactable = value;
        rightImageButton.interactable = value;
    }

    public void DisplayResults(int correct, int total, int score)
    {
        resultsText.text =
            "Correct Answers: " + correct + "/" + total +
            "\nFinal Score: " + score;
    }

    // Display the remaining time
    public void UpdateTimer(float timeRemaining)
    {
        timerText.text = "Time: " +
            Mathf.CeilToInt(timeRemaining);

        if (timeRemaining <= 5)
            timerText.color = Color.red;
        else
            timerText.color = Color.white;
    }

    // Clear the timer during dialogue
    public void ClearTimer()
    {
        timerText.text = "Time: --";
        timerText.color = Color.white;
    }   

    public void ShowTimeExpired(int points)
    {
        feedbackText.text = "Time's Up " + points;
        feedbackText.color = Color.red;
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void SelectEasy()
    {
        difficultyManager.SetEasy();
        ShowMainMenu();
    }

    public void SelectMedium()
    {
        difficultyManager.SetMedium();
        ShowMainMenu();
    }

    public void SelectHard()
    {
        difficultyManager.SetHard();
        ShowMainMenu();
    }

    public void UpdateDifficultyText()
    {
        currentDifficultyText.text =
            "Difficulty: " + difficultyManager.CurrentDifficulty;

        switch (difficultyManager.CurrentDifficulty)
        {
            case Difficulty.Easy:
                currentDifficultyText.color = Color.green;
                break;

            case Difficulty.Medium:
                currentDifficultyText.color = Color.yellow;
                break;

            case Difficulty.Hard:
                currentDifficultyText.color = Color.red;
                break;
        }
    }

    public void DisplayHighScores()
    {
        List<HighScoreEntry> scores =
            highScoreManager.GetScores();

        if (scores.Count == 0)
        {
            scoresText.text = "No scores yet!";
            return;
        }

        scoresText.text = "<mspace=0.6em>";

        // Column headings
        scoresText.text +=
            $"{"Rank",-6}{"Score",-8}{"Difficulty",-12}{"Accuracy",-10}{"Date",-10}\n\n";

        for (int i = 0; i < scores.Count; i++)
        {
            HighScoreEntry entry = scores[i];

            string accuracy =
                entry.correctAnswers + "/" + entry.totalRounds;

            scoresText.text +=
                $"{i + 1,-6}{entry.score,-8}{entry.difficulty,-12}{accuracy,-10}{entry.date,-10}\n";
        }

        scoresText.text += "</mspace>";
    }
    public void ShowImageFeedback(bool correctImageIsLeft,bool selectedLeft)
    {
        ClearImageFeedback();

        // Highlight the correct image
        Image correctBorder = correctImageIsLeft
            ? leftImageBorder : rightImageBorder;

        correctBorder.color = Color.green;
        correctBorder.gameObject.SetActive(true);

        // Highlight the incorrect selection
        if (selectedLeft != correctImageIsLeft)
        {
            Image incorrectBorder = selectedLeft
                ? leftImageBorder : rightImageBorder;

            incorrectBorder.color = Color.red;
            incorrectBorder.gameObject.SetActive(true);
        }
    }

    public void ShowTimeoutFeedback(bool correctImageIsLeft)
    {
        ClearImageFeedback();

        Image correctBorder = correctImageIsLeft
            ? leftImageBorder : rightImageBorder;

        correctBorder.color = Color.green;
        correctBorder.gameObject.SetActive(true);
    }

    public void ClearImageFeedback()
    {
        leftImageBorder.gameObject.SetActive(false);
        rightImageBorder.gameObject.SetActive(false);
    }


}