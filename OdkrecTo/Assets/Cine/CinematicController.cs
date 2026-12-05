using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CinematicController : MonoBehaviour
{
    public CinematicData TEMP_DEBUG_CinematicToPlay;

    private bool isPlaying = false;
    private CinematicData cinematicData;

    [Header("UI References")]
    [SerializeField]  private GameObject cinematicCanvas;
    [SerializeField]  private Image backgroundImage;
    [SerializeField]  private TMP_Text subtitleText;
    [SerializeField] private TMP_Text speakerText;

    private void Awake()
    {
        cinematicCanvas.SetActive(false);
    }
    
    void Start()
    {
        // TEMP
        Debug.Log("DEBUG: Play debug cinematic");
        PlayCinematic(TEMP_DEBUG_CinematicToPlay);
    }

    // Update is called once per frame
    //void Update()
    //{
        
    //}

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
            subtitleText.text = panel.dialogue;
            speakerText.text = panel.speakerName;
            yield return new WaitForSeconds(panel.duration);
        }
        isPlaying = false;
        cinematicCanvas.SetActive(false);
    }
}
