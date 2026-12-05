using System;
using UnityEngine;

public class ClueObject : InteractableObject
{
    [SerializeField] private ClueData m_Clue;
    [SerializeField] private bool m_DisableAfterPickUp = false;

    public override void Interact()
    {
        base.Interact();
        
        GameManager.Instance.InvestigationManager.AddClue(m_Clue);
        
        if (m_DisableAfterPickUp)
        {
            GameManager.Instance.Player.SetInteractableObject(null);
            gameObject.SetActive(false);
        }
    }


}
