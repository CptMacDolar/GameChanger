using UnityEngine;

public class InteractibleWithDialogueWithChoice : InteractableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueWithChoiceData DialogueData;

    private Collider2D Collider;
    public SpriteRenderer SpriteRenderer;
    private DialogueChoiceRuntimeState RuntimeState = new DialogueChoiceRuntimeState();

    void Start()
    {
        GameManager.Instance.CountdownTimer.OnTimerStarted += OnTimerStarted;

        Collider = GetComponent<Collider2D>();
    }

    public override void Interact()
    {
        if (RuntimeState.bAllChoicesMade)
        {
            return;
        }

        base.Interact();

        GameManager.Instance.DialogueWithChoiceManager.PlayDialogueWithChoice(DialogueData, RuntimeState);

        Collider.enabled = false;
        Color newColor = SpriteRenderer.color;
        newColor.a = 0.75f;
        SpriteRenderer.color = newColor;
    }

    private void OnTimerStarted()
    {
        if (!RuntimeState.bAllChoicesMade)
        {
            gameObject.SetActive(true);
            Collider.enabled = true;
            Color newColor = SpriteRenderer.color;
            newColor.a = 1f;
            SpriteRenderer.color = newColor;
        }
    }

}
