using UnityEngine;

public class InvestigationPictureObject : InteractableObject
{
    [SerializeField] private InvestigationPictureData m_Picture;
    [SerializeField] private bool m_DisableAfterPickUp;

    public override void Interact()
    {
        if (m_Picture == null || GameManager.Instance == null || GameManager.Instance.InvestigationManager == null)
            return;

        base.Interact();
        GameManager.Instance.InvestigationManager.AddPicture(m_Picture);
        if (m_DisableAfterPickUp)
        {
            GameManager.Instance.Player.SetInteractableObject(null);
            gameObject.SetActive(false);
        }
    }
}
