using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

using System.Collections.Generic;

[System.Serializable]
public class DialogueChoiceRuntimeState
{
    public List<char> ChoicesMade = new List<char>();
}

public class DialogueWithChoiceManager : MonoBehaviour
{
    [SerializeField]
    public GameObject UIPrefab;
    private GameObject ActiveUI;
    private DialogueWithChoiceUIController UIController;
    private DialogueChoiceRuntimeState RuntimeState = new DialogueChoiceRuntimeState();

    bool bIsActive = false;

    public void PlayDialogueWithChoice(DialogueWithChoiceData Data)
    {
        if ((RuntimeState.ChoicesMade.Contains('A') && RuntimeState.ChoicesMade.Contains('B'))){
            return;
        }
        if (!bIsActive)
        {
            GameManager.Instance.CountdownTimer.PauseTimer();
            bIsActive = true;
            Debug.Log("Play dialogue with choice");
            ActiveUI = Instantiate(UIPrefab);
            UIController = ActiveUI.GetComponent<DialogueWithChoiceUIController>();
            UIController.DisplayDialogue(Data, RuntimeState);
            UIController.OnChoiceMade += UIController_OnChoiceMade;
            UIController.OnFinishedMakingChoice += UIController_OnFinishedMakingChoice;
        }
    }

    private void UIController_OnFinishedMakingChoice()
    {
        Destroy(ActiveUI);
        UIController = null;
        bIsActive = false;
        GameManager.Instance.CountdownTimer.UnpauseTimer();
    }

    private void UIController_OnChoiceMade(char choiceId)
    {
        RuntimeState.ChoicesMade.Add(choiceId);
    }
}
