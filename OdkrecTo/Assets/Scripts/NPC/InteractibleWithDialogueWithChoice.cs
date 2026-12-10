using UnityEngine;

public class InteractibleWithDialogueWithChoice : InteractableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueWithChoiceData DialogueData;

    void Start()
    {
        GameManager.Instance.CountdownTimer.OnTimerStarted += OnTimerStarted;
    }

    public override void Interact()
    {
        base.Interact();

        GameManager.Instance.DialogueWithChoiceManager.PlayDialogueWithChoice(DialogueData);

        gameObject.SetActive(false);
    }

    private void OnTimerStarted()
    {
        gameObject.SetActive(true);
    }

}
