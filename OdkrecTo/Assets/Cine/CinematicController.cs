using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;

public delegate void CutsceneEvent(int cutsceneId);

public class CinematicController : MonoBehaviour
{
    public bool bVeryFastCinematics;
    public bool bPlayCinematicOnStart;

    public CutsceneEvent OnCutsceneEnded;

    public CinematicData TEMP_DEBUG_CinematicToPlay;

    [Header("Data")]
    public List<CinematicData> Cinematics;

    private bool isPlaying = false;
    private CinematicData cinematicData;
    private Coroutine activePanelCoroutine;
    private int ActiveCinematicIndex = -1;

    [Header("UI References")]
    [SerializeField]  private GameObject cinematicCanvas;
    [SerializeField]  private Image backgroundImage;
    [SerializeField]  private TMP_Text subtitleText;
    [SerializeField] private TMP_Text speakerText;

    [Header("Effects")]
    [SerializeField] private float singleCharTypeDelay = 0.1f;
    [SerializeField] private float delayBetweenPanels = 0.5f;

    private void Awake()
    {
        cinematicCanvas.SetActive(false);
    }

    void Start()
    {
        if (bPlayCinematicOnStart)
        {
            PlayCinematicFromIndex(0);
        }
    }

    public void PlayCinematicFromIndex(int index)
    {
        if (index < 0 || index >= Cinematics.Count)
        {
            Debug.LogWarning("Cinematic Data not found");
            return;
        }

        ActiveCinematicIndex = index;
        PlayCinematic(Cinematics[index]);
    }

    public void PlayCinematic(CinematicData data)
    {
        if (isPlaying)
        {
            Debug.Log("CinematicController : Another cinematic is playing, it will not be interrupted");
            return;
        }

        if (data == null)
        {
            Debug.Log("CinematicController : Cinematic Data is null");
            return;
        }

        Debug.Log($"CinematicController : Playing {data.cinematicName} cinematic");

        cinematicData = data;

        cinematicCanvas.SetActive(true);

        StartCoroutine(PlayPanels());
    }

    private IEnumerator PlayPanels()
    {
        isPlaying = true;

        float singleLetterDelayConditional = bVeryFastCinematics ? 0.01f : singleCharTypeDelay;
        float singlePanelDelayConditional = bVeryFastCinematics ? 0.1f : delayBetweenPanels;

        foreach (CinematicPanel panel in cinematicData.PanelsToUse)
        {
            backgroundImage.sprite = panel.backgroundImage;
            speakerText.text = panel.speakerName;
            subtitleText.text = panel.dialogue;
            subtitleText.text = "";

            foreach (char letter in panel.dialogue)
            {
                subtitleText.text += letter;
                
                yield return new WaitForSeconds(singleLetterDelayConditional);
            }

            yield return new WaitForSeconds(singlePanelDelayConditional);
        }

        ActiveCinematicIndex = -1;
        OnCutsceneEnded?.Invoke(ActiveCinematicIndex);
        isPlaying = false;
        cinematicCanvas.SetActive(false);
    }
}
