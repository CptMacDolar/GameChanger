using UnityEngine;
using TMPro;
using System;

public class CountdownTimer : MonoBehaviour
{
    [SerializeField]
    private float m_TimerDuration = 450f;

    public TMP_Text timerText;

    private bool timerRunning = false;
    private float m_TimeRemaining;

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
            timerRunning = false;
        }

        float minutes = Mathf.FloorToInt(m_TimeRemaining / 60);
        float seconds = Mathf.FloorToInt(m_TimeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StartTimer()
    {
        m_TimeRemaining = m_TimerDuration;
    }
    
    public void PauseTimer()
    {
        timerRunning = true;
    }

    public void UnpauseTimer()
    {
        timerRunning = true;
    }
 }