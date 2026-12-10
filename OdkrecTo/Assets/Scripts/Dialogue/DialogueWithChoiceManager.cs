using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

using System.Collections.Generic;

[System.Serializable]
public class DialogueChoiceRuntimeState
{
    public List<char> ChoicesMade = new List<char>();
    public bool bAllChoicesMade;
}


public class DialogueWithChoiceManager : MonoBehaviour
{
    [SerializeField]
    public GameObject UIPrefab;

    private GameObject ActiveUI;
    private DialogueWithChoiceUIController UIController;

    private bool bIsActive = false;
    public bool IsActive => bIsActive;

    private DialogueChoiceRuntimeState currentlyEvaluatedRuntimeState;

    public void PlayDialogueWithChoice(DialogueWithChoiceData Data, DialogueChoiceRuntimeState RuntimeState)
    {
        if (bIsActive)
            return;

        currentlyEvaluatedRuntimeState = RuntimeState;

        GameManager.Instance.CountdownTimer.PauseTimer();

        bIsActive = true;

        ActiveUI = Instantiate(UIPrefab);

        UIController = ActiveUI.GetComponent<DialogueWithChoiceUIController>();

        UIController.OnChoiceMade += UIController_OnChoiceMade;
        UIController.OnFinishedMakingChoice += UIController_OnFinishedMakingChoice;

        UIController.DisplayDialogue(Data, RuntimeState);
    }

    private void UIController_OnChoiceMade(char choiceId)
    {
        currentlyEvaluatedRuntimeState.ChoicesMade.Add(choiceId);
        if (currentlyEvaluatedRuntimeState.ChoicesMade.Count == 2)
        {
            currentlyEvaluatedRuntimeState.bAllChoicesMade = true;
        }
    }

    private void UIController_OnFinishedMakingChoice()
    {
        UIController.OnChoiceMade -= UIController_OnChoiceMade;
        UIController.OnFinishedMakingChoice -= UIController_OnFinishedMakingChoice;

        Destroy(ActiveUI);

        ActiveUI = null;
        UIController = null;

        currentlyEvaluatedRuntimeState = null;

        bIsActive = false;

        GameManager.Instance.CountdownTimer.UnpauseTimer();
    }
}