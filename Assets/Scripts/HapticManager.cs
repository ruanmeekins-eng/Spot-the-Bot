using UnityEngine;
using System.Collections;

public class HapticManager : MonoBehaviour
{
    [Header("Correct Answer")]
    [Range(0f, 1f)]
    public float correctIntensity = 0.4f;
    public float correctDuration = 0.15f;

    [Header("Incorrect Answer")]
    [Range(0f, 1f)]
    public float incorrectIntensity = 0.8f;
    public float incorrectDuration = 0.35f;

    [Header("Timeout")]
    [Range(0f, 1f)]
    public float timeoutIntensity = 0.6f;
    public float timeoutDuration = 0.25f;

    public void CorrectAnswer()
    {
        PlayVibration(correctIntensity, correctDuration);
    }

    public void IncorrectAnswer()
    {
        PlayVibration(incorrectIntensity, incorrectDuration);
    }

    public void TimeExpired()
    {
        PlayVibration(timeoutIntensity, timeoutDuration);
    }

    private void PlayVibration(float intensity, float duration)
    {
        StopVibration();

        StartCoroutine(Vibrate(intensity, duration));
    }

    private IEnumerator Vibrate(float intensity, float duration)
    {
        // Start vibration on both controllers
        OVRInput.SetControllerVibration(
            1f, intensity, OVRInput.Controller.LTouch);

        OVRInput.SetControllerVibration(
            1f, intensity, OVRInput.Controller.RTouch);

        yield return new WaitForSecondsRealtime(duration);

        // Stop vibration
        StopControllers();
    }

    private void StopControllers()
    {
        OVRInput.SetControllerVibration(
            0f, 0f, OVRInput.Controller.LTouch);

        OVRInput.SetControllerVibration(
            0f, 0f, OVRInput.Controller.RTouch);
    }

    public void StopVibration()
    {
        StopAllCoroutines();
        StopControllers();
    }

    private void OnDisable()
    {
        StopVibration();
    }
}
