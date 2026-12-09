using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;

public class CinematicController : MonoBehaviour
{
    public CinematicData TEMP_DEBUG_CinematicToPlay;
    [Header("Data")]
    public List<CinematicData> Cinematics;

    private bool isPlaying = false;
    private CinematicData cinematicData;
    private Coroutine activePanelCoroutine;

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
     
    }

    public void PlayCinematicFromIndex(int index)
    {
        if (index < 0 || index >= Cinematics.Count)
        {
            Debug.LogWarning("Cinematic Data not found");
            return;
        }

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

        foreach (CinematicPanel panel in cinematicData.PanelsToUse)
        {
            backgroundImage.sprite = panel.backgroundImage;
            speakerText.text = panel.speakerName;
            subtitleText.text = panel.dialogue;
            subtitleText.text = "";

            foreach (char letter in panel.dialogue)
            {
                subtitleText.text += letter;
                yield return new WaitForSeconds(singleCharTypeDelay);
            }

            yield return new WaitForSeconds(delayBetweenPanels);
        }

        isPlaying = false;
        cinematicCanvas.SetActive(false);
    }
}
