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

    public bool IsRobotSpeaking { get; private set; }

    // Randomly select a character and play their request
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

        // Return the duration of the dialogue
        return clip.length;
    }

    // Stop any currently playing dialogue
    public void StopDialogue()
    {
        if (robotAudioSource != null)
            robotAudioSource.Stop();

        if (humanAudioSource != null)
            humanAudioSource.Stop();
    }
}