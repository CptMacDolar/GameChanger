using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueWithChoiceUIController : MonoBehaviour
{
    [SerializeField] public GameObject DialogueCanvas;
    [SerializeField] public TMP_Text TextWidget;
    [SerializeField] public Button choiceA;
    [SerializeField] public Button choiceB;
    [SerializeField] public Button closeButton;

    public void DisplayDialogue(DialogueWithChoiceData dialogueWithChoiceData)
    {
        if (dialogueWithChoiceData == null)
        {
            Debug.LogError("DialogueWithChoiceData is NULL!");
            return;
        }

        if (DialogueCanvas == null || TextWidget == null ||
            choiceA == null || choiceB == null || closeButton == null)
        {
            Debug.LogError("One or more UI references are missing!");
            return;
        }

        DialogueCanvas.SetActive(true);
        TextWidget.text = dialogueWithChoiceData.speakerText;

        choiceA.GetComponentInChildren<TMP_Text>().text = dialogueWithChoiceData.ChoiceA.ChoiceText;
        choiceB.GetComponentInChildren<TMP_Text>().text = dialogueWithChoiceData.ChoiceB.ChoiceText;

        choiceA.onClick.AddListener(() => MakeChoice(dialogueWithChoiceData.ChoiceA));
        choiceB.onClick.AddListener(() => MakeChoice(dialogueWithChoiceData.ChoiceB));
        closeButton.onClick.AddListener(Close);
    }

    void MakeChoice(SingleChoiceData Choice)
    {
        TextWidget.text = Choice.Response;
        GameManager.Instance.InvestigationManager.AddClue(Choice.GrantedClue);
        closeButton.gameObject.SetActive(true);
        choiceA.gameObject.SetActive(false);
        choiceB.gameObject.SetActive(false);
    }

    void Close()
    {
        DialogueCanvas.SetActive(false);
    }
}
