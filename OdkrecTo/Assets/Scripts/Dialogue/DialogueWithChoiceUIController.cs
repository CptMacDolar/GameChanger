using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public delegate void PlayerMadeChoice(char choiceId);
public delegate void PlayerFinished();

public class DialogueWithChoiceUIController : MonoBehaviour
{
    [SerializeField] public GameObject DialogueCanvas;
    [SerializeField] public TMP_Text TextWidget;
    [SerializeField] public TMP_Text SpeakerText;
    [SerializeField] public Button choiceA;
    [SerializeField] public Button choiceB;
    [SerializeField] public Button closeButton;
    public event PlayerMadeChoice OnChoiceMade; 
    public event PlayerFinished OnFinishedMakingChoice;

    public void DisplayDialogue(DialogueWithChoiceData dialogueWithChoiceData, DialogueChoiceRuntimeState RuntimeState)
    {
        if (dialogueWithChoiceData == null)
        {
            Debug.LogError("DialogueWithChoiceData is NULL!");
        }

        if (DialogueCanvas == null || TextWidget == null || choiceA == null || choiceB == null || closeButton == null || SpeakerText == null)
        {
            Debug.LogError("One or more UI references are missing!");
        }

        DialogueCanvas.SetActive(true);
        TextWidget.text = dialogueWithChoiceData.speakerText;

        if (!RuntimeState.ChoicesMade.Contains('A')){
            choiceA.onClick.AddListener(() => MakeChoice(dialogueWithChoiceData.ChoiceA, 'A'));
        } else
        {
            DisableButton(choiceA);
        }

        if (!RuntimeState.ChoicesMade.Contains('B')){
            choiceB.onClick.AddListener(() => MakeChoice(dialogueWithChoiceData.ChoiceA, 'B'));
        }
        else
        {
            DisableButton(choiceB);
        }
        choiceA.GetComponentInChildren<TMP_Text>().text = dialogueWithChoiceData.ChoiceA.ChoiceText;
        choiceB.GetComponentInChildren<TMP_Text>().text = dialogueWithChoiceData.ChoiceB.ChoiceText;
        SpeakerText.GetComponentInChildren<TMP_Text>().text = dialogueWithChoiceData.SpeakerName;

        closeButton.onClick.AddListener(Close);
    }

    void MakeChoice(SingleChoiceData Choice, char choiceId)
    {
        TextWidget.text = Choice.Response;

        if (Choice.GrantedClue)
        {
            GameManager.Instance.InvestigationManager.AddClue(Choice.GrantedClue);
        }

        if (Choice.GrantedPicture)
        {
            GameManager.Instance.InvestigationManager.AddPicture(Choice.GrantedPicture);
        }
        
        closeButton.gameObject.SetActive(true);
        choiceA.gameObject.SetActive(false);
        choiceB.gameObject.SetActive(false);
        OnChoiceMade?.Invoke(choiceId);
    }

    void Close()
    {
        OnFinishedMakingChoice?.Invoke();
        DialogueCanvas.SetActive(false);
    }

    void DisableButton(Button Button)
    {
        Button.enabled = false;
        Button.gameObject.SetActive(false);
    }
}
    