using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject difficultyPanel;
    public GameObject gameplayPanel;
    public GameObject resultsPanel;
    public GameObject previousScoresPanel;

    void Start()
    {
        ShowMainMenu();
    }

    // Hide all screens
    private void HideAllPanels()
    {
        mainMenuPanel.SetActive(false);
        difficultyPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        resultsPanel.SetActive(false);
        previousScoresPanel.SetActive(false);
    }

    // Display the main menu
    public void ShowMainMenu()
    {
        HideAllPanels();
        mainMenuPanel.SetActive(true);
    }

    // Display the difficulty selection screen
    public void ShowDifficulty()
    {
        HideAllPanels();
        difficultyPanel.SetActive(true);
    }

    // Display the gameplay screen
    public void ShowGameplay()
    {
        HideAllPanels();
        gameplayPanel.SetActive(true);
    }

    // Display the final results
    public void ShowResults()
    {
        HideAllPanels();
        resultsPanel.SetActive(true);
    }

    // Display previous scores
    public void ShowPreviousScores()
    {
        HideAllPanels();
        previousScoresPanel.SetActive(true);
    }
}