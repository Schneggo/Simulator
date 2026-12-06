using System;
using UnityEngine;

public class DayNightCycleController : MonoBehaviour
{
    private float currentTime;

    [SerializeField] private int ticksPerDay = 240;

    [SerializeField] private int ticksPerSecond = 1;

    [SerializeField] private long dayTime;

    private const int MINUTESPERDAY = 24 * 60;

    private int timeOfDay => (int)(dayTime % ticksPerDay);

    private float accumulator;
    private float TickLength => 1f / ticksPerSecond;

    public int CurrentHour => totalMinutes / 60;
    public int TotalMinutes => totalMinutes % 60;

    private int minuteSinceMidnight => timeOfDay * MINUTESPERDAY / ticksPerDay;
    private int lastLoggedMinute;

    public string clock;

    private int totalMinutes
    {
        get
        {
            var minutes = timeOfDay * MINUTESPERDAY / ticksPerDay;
            return minutes;
        }
    }


    public void Start()
    { 
    
    }

    public void Update()
    {
        accumulator += Time.deltaTime;

        while (accumulator >= TickLength)
        {
            accumulator -= TickLength;
            dayTime++;
        }

        if(minuteSinceMidnight != lastLoggedMinute)
        {
            lastLoggedMinute = minuteSinceMidnight;
            Debug.Log(TimeStamp());
            clock = TimeStamp();
        }

    }

    public string TimeStamp()
    {
        return $"{CurrentHour:00}:{TotalMinutes:00}";
    }

}
