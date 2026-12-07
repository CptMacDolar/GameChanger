using System;
using UnityEngine;
using UnityEngine.UI;

public class MapRoomButton : MonoBehaviour
{
    [SerializeField] private int m_RoomId;
    private Button m_Button;

    private void Awake()
    {
        m_Button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        m_Button.interactable = GameManager.Instance.LevelManager.GetCurrentRoomId() != m_RoomId && GameManager.Instance.LevelManager.GetRoomController(m_RoomId);
    }

    public void TeleportPlayerToRoom()
    {
        GameManager.Instance.UIManager.MapUI.TeleportPlayerToRoom(m_RoomId);
    }
}
