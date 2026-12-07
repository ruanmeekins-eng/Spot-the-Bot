using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource robotAudioSource;
    public AudioSource humanAudioSource;

    [Header("Robot Dialogue")]
    public AudioClip robotRequestAI;
    public AudioClip robotRequestHuman;

    [Header("Human Dialogue")]
    public AudioClip humanRequestAI;
    public AudioClip humanRequestHuman;

    [Header("Educational Tips")]
    public AudioClip[] robotTips;
    public AudioClip[] humanTips;

    [Header("Captions (shown in the speech bubble while the line plays)")]
    [TextArea] public string robotRequestAICaption = "Find the AI made image.";
    [TextArea] public string robotRequestHumanCaption = "Find the human-made image.";
    [TextArea] public string humanRequestAICaption = "Give me the AI made image.";
    [TextArea] public string humanRequestHumanCaption = "Try to find the human-made image.";

    [Tooltip("Same order as Robot Tips")]
    [TextArea]
    public string[] robotTipCaptions =
    {
        "Watch for objects with unusual shapes or proportions.",
        "Look closely at small details in the background.",
        "Check whether reflections match their surroundings.",
        "Pay attention to unnatural textures and surfaces.",
        "Look for inconsistencies in the shadows."
    };

    [Tooltip("Same order as Human Tips")]
    [TextArea]
    public string[] humanTipCaptions =
    {
        "Look for repeating patterns that seem unnatural.",
        "Check whether the lighting is consistent throughout the image.",
        "Look for objects that blend together in unusual ways.",
        "Remember, realistic looking images can still be AI generated.",
        "Visual clues aren't always reliable. Checking the original source can help."
    };

    [Header("Speech Bubbles")]
    public SpeechBubble robotBubble;
    public SpeechBubble humanBubble;

    [Header("Animators")]
    public Animator robotAnimator;
    public Animator humanAnimator;

    public bool IsRobotSpeaking { get; private set; }

    private void Awake()
    {
        ClearCaption(); // bubbles start hidden
    }

    private void Update()
    {
        robotAnimator.SetBool("IsTalking", robotAudioSource.isPlaying);
        humanAnimator.SetBool("IsTalking", humanAudioSource.isPlaying);
    }

    public float PlayRequest(bool wantsAI)
    {
        StopDialogue();

        IsRobotSpeaking = Random.value < 0.5f;

        AudioSource source;
        AudioClip clip;
        string caption;

        if (IsRobotSpeaking)
        {
            source = robotAudioSource;
            clip = wantsAI ? robotRequestAI : robotRequestHuman;
            caption = wantsAI ? robotRequestAICaption : robotRequestHumanCaption;
        }
        else
        {
            source = humanAudioSource;
            clip = wantsAI ? humanRequestAI : humanRequestHuman;
            caption = wantsAI ? humanRequestAICaption : humanRequestHumanCaption;
        }

        if (source == null || clip == null)
        {
            Debug.LogWarning("Missing character audio!");
            return 0f;
        }

        source.PlayOneShot(clip);
        ShowCaption(caption, clip.length);

        return clip.length;
    }

    public void StopDialogue()
    {
        if (robotAudioSource != null)
            robotAudioSource.Stop();

        if (humanAudioSource != null)
            humanAudioSource.Stop();

        CancelInvoke(nameof(ClearCaption));
        ClearCaption();
    }

    public float PlayEducationalTip()
    {
        StopDialogue();

        // Randomly choose which character speaks
        IsRobotSpeaking = Random.value < 0.5f;

        AudioSource source;
        AudioClip[] tips;
        string[] captions;

        if (IsRobotSpeaking)
        {
            source = robotAudioSource;
            tips = robotTips;
            captions = robotTipCaptions;
        }
        else
        {
            source = humanAudioSource;
            tips = humanTips;
            captions = humanTipCaptions;
        }

        // Make sure audio clips are available
        if (source == null || tips == null || tips.Length == 0)
        {
            return 0f;
        }

        // Randomly select a tip
        int index = Random.Range(0, tips.Length);
        AudioClip clip = tips[index];

        if (clip == null)
        {
            return 0f;
        }

        source.PlayOneShot(clip);

        string caption = (captions != null && index < captions.Length) ? captions[index] : "";
        ShowCaption(caption, clip.length);

        return clip.length;
    }

    private void ShowCaption(string text, float duration)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        SpeechBubble bubble = IsRobotSpeaking ? robotBubble : humanBubble;
        if (bubble == null)
            return;

        bubble.Show(text);
        Invoke(nameof(ClearCaption), duration);
    }

    private void ClearCaption()
    {
        if (robotBubble != null) robotBubble.Hide();
        if (humanBubble != null) humanBubble.Hide();
    }
}
