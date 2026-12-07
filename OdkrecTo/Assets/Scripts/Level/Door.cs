using UnityEngine;

public class Door : InteractableObject
{
   public override void Interact()
   {
      base.Interact();
      GameManager.Instance.UIManager.SwitchMapPanel(true);
   }
}
