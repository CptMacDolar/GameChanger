using UnityEngine;

public class MapRoomButton : MonoBehaviour
{
    [SerializeField] private int m_RoomId;

    public void TeleportPlayerToRoom()
    {
        GameManager.Instance.UIManager.MapUI.TeleportPlayerToRoom(m_RoomId);
    }
}
