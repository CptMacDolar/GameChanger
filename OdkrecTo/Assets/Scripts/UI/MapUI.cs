using UnityEngine;

public class MapUI : MonoBehaviour
{
    public void TeleportPlayerToRoom(int room_id)
    {
        GameManager.Instance.LevelManager.TeleportPlayerToRoom(room_id);
        GameManager.Instance.UIManager.SwitchMapPanel(false);
    }
}
