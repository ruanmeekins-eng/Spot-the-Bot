using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Managers")]
    public ImageManager imageManager;
    public UIManager uiManager;
    public CharacterManager characterManager;
    public TimerManager timerManager;

    [Header("Game Settings")]
    public int totalRounds = 6;
    public float feedbackDuration = 2f;
    public float roundTime = 15f;

    public AudioSource correctAnswerSound;
    public AudioSource incorrectAnswerSound;

    public GameState CurrentState { get; private set; }
        = GameState.MainMenu;

    private int currentRound;
    private int correctAnswers;
    private int roundsThisGame;
    private bool wantsAI;

    public void StartGame()
    {
        StopAllCoroutines();
        timerManager.ResetTimer();
        characterManager.StopDialogue();
        currentRound = 0;
        correctAnswers = 0;

        imageManager.ResetImages();

        roundsThisGame = Mathf.Min(
            totalRounds, imageManager.GetPairCount());

        if (roundsThisGame <= 0)
        {
            Debug.LogWarning("No image pairs available!");
            ReturnToMainMenu();
            return;
        }

        uiManager.ShowGameplay();

        NextRound();
    }

    private void NextRound()
{
    if (currentRound >= roundsThisGame)
    {
        EndGame();
        return;
    }

    if (!imageManager.SelectImagePair())
    {
        EndGame();
        return;
    }

    currentRound++;

  
    wantsAI = Random.value < 0.5f;

    uiManager.DisplayImages(
        imageManager.LeftImage,
        imageManager.RightImage);

    uiManager.UpdateRound(
        currentRound, roundsThisGame);

    uiManager.DisplayRequest(wantsAI);
    uiManager.ClearFeedback();
    timerManager.ResetTimer();
    uiManager.ClearTimer();


    CurrentState = GameState.CharacterSpeaking;

    uiManager.SetImageButtonsInteractable(false);

    StartCoroutine(PlayCharacterDialogue());
}

    public void SelectLeftImage()
    {
        CheckAnswer(imageManager.IsLeftImageAI);
    }


    public void SelectRightImage()
    {
        CheckAnswer(!imageManager.IsLeftImageAI);
    }

    private void CheckAnswer(bool selectedImageIsAI)
    {
        if (CurrentState != GameState.Playing)
        return;

        CurrentState = GameState.ShowingFeedback;

        timerManager.StopTimer();

        uiManager.UpdateTimer(timerManager.TimeRemaining);

        uiManager.SetImageButtonsInteractable(false);

        bool correct = selectedImageIsAI == wantsAI;

        if (correct)
        {
            correctAnswers++;
            correctAnswerSound.Play();
            
        }
        else{
            incorrectAnswerSound.Play();
        }

        uiManager.ShowFeedback(correct);

        StartCoroutine(WaitForNextRound());
    }

    private IEnumerator WaitForNextRound()
    {
        yield return new WaitForSeconds(feedbackDuration);

        NextRound();
    }

    private void EndGame()
    {
        CurrentState = GameState.GameOver;

        uiManager.SetImageButtonsInteractable(false);

        uiManager.DisplayResults(
            correctAnswers, currentRound);

        uiManager.ShowResults();
        timerManager.StopTimer();
    }

    public void ReturnToMainMenu()
    {
        StopAllCoroutines();

        characterManager.StopDialogue();

        CurrentState = GameState.MainMenu;

        uiManager.SetImageButtonsInteractable(false);
        uiManager.ShowMainMenu();
        timerManager.StopTimer();
    }

    private IEnumerator PlayCharacterDialogue()
    {
        float duration = characterManager.PlayRequest(wantsAI);

        yield return new WaitForSeconds(duration);

        CurrentState = GameState.Playing;

        timerManager.StartTimer(roundTime);

        uiManager.UpdateTimer(timerManager.TimeRemaining);

        uiManager.SetImageButtonsInteractable(true);
    }

    private void HandleTimeExpired()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.ShowingFeedback;

        uiManager.UpdateTimer(0);

        uiManager.SetImageButtonsInteractable(false);

        uiManager.ShowTimeExpired();

        StartCoroutine(WaitForNextRound());
    }



    private void OnEnable()
    {
        timerManager.OnTimeExpired += HandleTimeExpired;
    }   

    private void OnDisable()
    {
        timerManager.OnTimeExpired -= HandleTimeExpired;
    }

    private void Update()
    {
        if (CurrentState == GameState.Playing)
        {
            uiManager.UpdateTimer(
                timerManager.TimeRemaining);
        }
    }

}