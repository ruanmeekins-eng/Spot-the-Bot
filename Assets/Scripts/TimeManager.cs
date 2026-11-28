using UnityEngine;
using System;

public class TimerManager : MonoBehaviour
{
    public float TimeRemaining { get; private set; }
    public float TotalTime { get; private set; }
    public bool IsRunning { get; private set; }

    public event Action OnTimeExpired;

    private void Update()
    {
        if (!IsRunning)
            return;

        TimeRemaining -= Time.deltaTime;

        if (TimeRemaining <= 0)
        {
            TimeRemaining = 0;
            IsRunning = false;

            OnTimeExpired?.Invoke();
        }
    }

    // Start a new countdown
    public void StartTimer(float duration)
    {
        TotalTime = duration;
        TimeRemaining = duration;
        IsRunning = true;
    }

    // Stop the countdown
    public void StopTimer()
    {
        IsRunning = false;
    }

    // Reset the countdown
    public void ResetTimer()
    {
        IsRunning = false;
        TimeRemaining = 0;
        TotalTime = 0;
    }
}
