using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public event EventHandler<EventArgs> OnTimerCompleted;

    public bool IsRunning => isRunning;

    public bool KeepAlive { get; set; } = false;

    [SerializeField] private float duration;
    [SerializeField] private bool isRunning;
    [SerializeField] private float currentTime; 
    
    public float Duration
    {
        get => duration;
        set
        {
            duration = value;
        }
    }

    public float Progress => Mathf.Clamp01(currentTime / duration);

    private void Awake()
    {
        currentTime = duration;
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        if(!KeepAlive)
        {
            currentTime = duration;
        }

        isRunning = false;
    }

    private void Update()
    {
        Tick();
    }

    private void Tick()
    {
        if (!isRunning)
            return;
        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
            isRunning = false;
            currentTime = duration;
            OnTimerCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}
