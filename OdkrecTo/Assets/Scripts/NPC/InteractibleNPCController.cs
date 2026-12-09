using UnityEngine;

public class InteractibleNPCController : ClueObject
{
    private NPCDialogueUIController DialogueUIController;

    public override void Interact()
    {
        base.Interact();

        if (DialogueUIController)
        {
            DialogueUIController.StartDialogue();
        }
    }

    void Start()
    {
        DialogueUIController = GetComponent<NPCDialogueUIController>();
    }

    void Update()
    {
        
    }
}
