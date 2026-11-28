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

    [Header("Animators")]
    public Animator robotAnimator;
    public Animator humanAnimator;

    public bool IsRobotSpeaking { get; private set; }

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

        if (IsRobotSpeaking)
        {
            source = robotAudioSource;

            if (wantsAI)
                clip = robotRequestAI;
            else
                clip = robotRequestHuman;
        }
        else
        {
            source = humanAudioSource;

            if (wantsAI)
                clip = humanRequestAI;
            else
                clip = humanRequestHuman;
        }

        if (source == null || clip == null)
        {
            Debug.LogWarning("Missing character audio!");
            return 0f;
        }

        source.PlayOneShot(clip);

        return clip.length;
    }

    public void StopDialogue()
    {
        if (robotAudioSource != null)
            robotAudioSource.Stop();

        if (humanAudioSource != null)
            humanAudioSource.Stop();
    }

    public float PlayEducationalTip()
    {
        StopDialogue();

        // Randomly choose which character speaks
        IsRobotSpeaking = Random.value < 0.5f;

        AudioSource source;
        AudioClip[] tips;

        if (IsRobotSpeaking)
        {
            source = robotAudioSource;
            tips = robotTips;
        }
        else
        {
            source = humanAudioSource;
            tips = humanTips;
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

        return clip.length;
    }



}