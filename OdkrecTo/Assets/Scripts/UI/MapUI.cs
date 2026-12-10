using UnityEngine;

public class MapUI : MonoBehaviour
{
    public void TeleportPlayerToRoom(int room_id)
    {
        GameManager.Instance.LevelManager.TeleportPlayerToRoom(room_id);
        Close();
    }

    public void Close()
    {
        UIManager ui = GameManager.Instance != null ? GameManager.Instance.UIManager : null;
        if (ui != null && ui.MapUI == this)
            ui.SwitchMapPanel(false);
        else
            gameObject.SetActive(false);
    }
}
