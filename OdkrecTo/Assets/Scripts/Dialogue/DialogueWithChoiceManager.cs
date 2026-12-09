using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueWithChoiceManager : MonoBehaviour
{
    [SerializeField]
    public GameObject UIPrefab;
    private GameObject ActiveUI;
    private DialogueWithChoiceUIController UIController;

    bool bIsActive = false;

    public void PlayDialogueWithChoice(DialogueWithChoiceData Data)
    {
        bIsActive = true;
        Debug.Log("Play dialogue with choice");
        ActiveUI = Instantiate(UIPrefab);
        UIController = ActiveUI.GetComponent<DialogueWithChoiceUIController>();
        UIController.DisplayDialogue(Data);
    }
}
