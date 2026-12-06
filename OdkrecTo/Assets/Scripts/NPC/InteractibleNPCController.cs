using UnityEngine;

public class InteractibleNPCController : InteractableObject
{
    public GameObject DialogueUIPrefab;

    private GameObject ActiveUI;
    private NPCDialogueUIController NPCDialogueUIController;

    public override void Interact()
    {
        base.Interact();

        if (ActiveUI == null || NPCDialogueUIController == null)
        {
            ActiveUI = Instantiate(DialogueUIPrefab);
            NPCDialogueUIController = ActiveUI.GetComponent<NPCDialogueUIController>();
            NPCDialogueUIController.StartDialogue();
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
