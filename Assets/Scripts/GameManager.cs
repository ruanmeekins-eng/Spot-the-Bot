using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Managers")]
    public ImageManager imageManager;
    public UIManager uiManager;
    public CharacterManager characterManager;
    public TimerManager timerManager;
    public ScoreManager scoreManager;
    public DifficultyManager difficultyManager;
    public HighScoreManager highScoreManager;
    public HapticManager hapticManager;

    [Header("Game Settings")]
    public int totalRounds = 10;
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
        ApplyDifficulty();
        
        timerManager.ResetTimer();
        characterManager.StopDialogue();
        
        currentRound = 0;
        correctAnswers = 0;
        
        scoreManager.ResetScore();
        uiManager.UpdateScore(scoreManager.Score);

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
        uiManager.ClearImageFeedback();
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
        bool correctImageIsLeft = imageManager.IsLeftImageAI == wantsAI;
        bool selectedLeft = selectedImageIsAI == imageManager.IsLeftImageAI;

        uiManager.ShowImageFeedback(
        correctImageIsLeft, selectedLeft);


        if (hapticManager != null)
        {
            if (correct)
            {
                hapticManager.CorrectAnswer();
            }
            else
            {
                hapticManager.IncorrectAnswer();
            }
        }

        int points;

        if (correct)
        {
            correctAnswers++;
            correctAnswerSound.Play();

            points = scoreManager.CorrectAnswer(
                timerManager.TimeRemaining,
                timerManager.TotalTime);
        }
        else
        {
            points = scoreManager.IncorrectAnswer();
            incorrectAnswerSound.Play();
        }

        uiManager.UpdateScore(scoreManager.Score);

        uiManager.ShowFeedback(correct, points);

        if (correct)
        {
            StartCoroutine(WaitForNextRound());
        }
        else
        {
            StartCoroutine(PlayTipAndContinue());
        }
    }

    private IEnumerator WaitForNextRound()
    {
        yield return new WaitForSeconds(feedbackDuration);

        NextRound();
    }

    private void EndGame()
    {
        CurrentState = GameState.GameOver;

        timerManager.StopTimer();

        uiManager.SetImageButtonsInteractable(false);

        // Save the completed game's score
        highScoreManager.AddScore(
            scoreManager.Score,
            difficultyManager.CurrentDifficulty,
            correctAnswers,
            currentRound);

        uiManager.DisplayResults(
            correctAnswers,
            currentRound,
            scoreManager.Score);

        uiManager.ShowResults();
    }

    public void ReturnToMainMenu()
    {
        StopAllCoroutines();

        characterManager.StopDialogue();

        CurrentState = GameState.MainMenu;

        uiManager.SetImageButtonsInteractable(false);
        uiManager.ShowMainMenu();
        timerManager.StopTimer();

        if (hapticManager != null)
        {
            hapticManager.StopVibration();
        }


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
        if (hapticManager != null)
        {
            hapticManager.TimeExpired();
        }

        uiManager.UpdateTimer(0);

        uiManager.SetImageButtonsInteractable(false);

        bool correctImageIsLeft = imageManager.IsLeftImageAI == wantsAI;

        uiManager.ShowTimeoutFeedback(correctImageIsLeft);

        int points = scoreManager.IncorrectAnswer();
        incorrectAnswerSound.Play();

        uiManager.UpdateScore(scoreManager.Score);

        uiManager.ShowTimeExpired(points);

        StartCoroutine(PlayTipAndContinue());
    } 

    private void ApplyDifficulty()
    {
        roundTime = difficultyManager.RoundTime;

        scoreManager.maxPoints = difficultyManager.MaxPoints;

        scoreManager.minPoints = difficultyManager.MinPoints;

        scoreManager.incorrectPenalty =
            difficultyManager.IncorrectPenalty;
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

    private IEnumerator PlayTipAndContinue()
    {
        // Allow the incorrect answer sound to finish
        yield return new WaitForSeconds(0.75f);

        // Play a random educational tip
        float duration = characterManager.PlayEducationalTip();

        // Wait for the character to finish speaking
        yield return new WaitForSeconds(duration);

        // Brief pause before the next round
        yield return new WaitForSeconds(0.5f);

        NextRound();
    }


}