using UnityEngine;
using TMPro;
using System;

public delegate void TimerStateChanged();

public class CountdownTimer : MonoBehaviour
{
    [SerializeField]
    private float m_TimerDuration = 450f;

    public TMP_Text timerText;

    private bool timerRunning = false;
    private float m_TimeRemaining;

    public TimerStateChanged OnTimerStarted;
    public TimerStateChanged OnTimerEnded;

    void Start()
    {
        // StartTimer();
    }

    void Update()
    {
        if(!timerRunning)
        {
            return;
        }


        if (m_TimeRemaining > 0)
        {
            m_TimeRemaining -= Time.deltaTime;
        }
        else
        {
            m_TimeRemaining = 0;
            OnTimerEnded?.Invoke();
            timerRunning = false;

            // TEMP
            // StartTimer();
        }

        float minutes = Mathf.FloorToInt(m_TimeRemaining / 60);
        float seconds = Mathf.FloorToInt(m_TimeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StartTimer()
    {
        m_TimeRemaining = m_TimerDuration;
        timerRunning = true;
        OnTimerStarted?.Invoke();
    }
    
    public void PauseTimer()
    {
        timerRunning = false;
    }

    public void UnpauseTimer()
    {
        timerRunning = true;
    }
 }