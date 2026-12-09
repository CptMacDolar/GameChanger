using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogueUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject DialogueCanvas;
    [SerializeField] private TMP_Text TextWidget;

    [TextArea(2, 4)]
    public List<string> DialogueLines = new List<string>();

    private bool bIsActive = false;
    private int currentIndex = 0;
    public float singleCharTypeDelay = 0.05f;
    public float TextDelay = 1.0f;

    private void Awake()
    {
        DialogueCanvas.SetActive(false);
    }

    void Start()
    {
    }

    public void StartDialogue()
    {
        if (!bIsActive)
        {
            bIsActive = true;
            DialogueCanvas.SetActive(true);

            StartCoroutine(PlayPanels());
        }
    }

    private IEnumerator PlayPanels()
    {
        foreach (string line in DialogueLines)
        {
            TextWidget.text = "";
            foreach (char letter in line)
            {
                TextWidget.text += letter;
                yield return new WaitForSeconds(singleCharTypeDelay);
            }

            yield return new WaitForSeconds(TextDelay);
        }

        bIsActive = false;
        DialogueCanvas.SetActive(false);
    }
}
