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
    [SerializeField] public DialogueWithChoiceData dialogueWithChoiceData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        choiceA.onClick.AddListener(() => MakeChoice(dialogueWithChoiceData.ChoiceA));
        choiceB.onClick.AddListener(() => MakeChoice(dialogueWithChoiceData.ChoiceB));
        closeButton.onClick.AddListener(Close);
        DisplayDialogue();
    }

    void DisplayDialogue()
    {
        DialogueCanvas.SetActive(true);
        TextWidget.text = dialogueWithChoiceData.speakerText;
        choiceA.GetComponentInChildren<Text>().text = dialogueWithChoiceData.ChoiceA.ChoiceText;
        choiceB.GetComponentInChildren<Text>().text = dialogueWithChoiceData.ChoiceB.ChoiceText;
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
