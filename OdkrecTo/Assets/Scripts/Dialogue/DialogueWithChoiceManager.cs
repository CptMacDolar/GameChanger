using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueWithChoiceManager : MonoBehaviour
{
    [SerializeField]
    public GameObject UIPrefab;
    private GameObject ActiveUI;
    private DialogueWithChoiceUIController UIController;

    public void PlayDialogueWithChoice(DialogueWithChoiceData Data)
    {
        Debug.Log("Play dialogue with choice");
        ActiveUI = Instantiate(UIPrefab);
        UIController = ActiveUI.GetComponent<DialogueWithChoiceUIController>();
        UIController.DisplayDialogue(Data);
    }
}
