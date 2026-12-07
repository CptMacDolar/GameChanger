using UnityEngine;

public abstract class InteractableObject : MonoBehaviour
{
    [SerializeField]
    private SoundId m_InteractionSoundId = SoundId.Interaction;
    
    public virtual void Interact()
    {
        Debug.Log("Interacted with: " + gameObject.name);
        GameManager.Instance.AudioManager.Play(m_InteractionSoundId);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.Player.SetInteractableObject(this);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(GameManager.Instance.Player.GetInteractableObject() == this)
            {
                GameManager.Instance.Player.SetInteractableObject(null);
            }
        }
    }
}
