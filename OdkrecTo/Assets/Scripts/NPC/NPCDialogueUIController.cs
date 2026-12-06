using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogueUIController : MonoBehaviour
{
    [Header("UI References")]
    protected GameObject DialogueCanvas;
    protected TMP_Text TextWidget;

    [TextArea(2, 4)]
    public List<Text> DialogueLines = new List<Text>();

    public bool bIsActive = false;
    private int currentIndex = 0;

    private void Awake()
    {
        DialogueCanvas.SetActive(false);
    }

    public void StartDialogue()
    {
        bIsActive = true;
        DialogueCanvas.SetActive(true);



    }
}
