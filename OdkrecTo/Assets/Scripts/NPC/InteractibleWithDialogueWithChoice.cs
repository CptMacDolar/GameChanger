using UnityEngine;

public class InteractibleWithDialogueWithChoice : InteractableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueWithChoiceData DialogueData;

    public override void Interact()
    {
        base.Interact();

        GameManager.Instance.DialogueWithChoiceManager.PlayDialogueWithChoice(DialogueData);
    }
}
