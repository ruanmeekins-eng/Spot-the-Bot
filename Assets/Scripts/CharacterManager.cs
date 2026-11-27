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
}