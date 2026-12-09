using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField]
    private List<RoomInfo> m_RoomInfos;
    [SerializeField]
    private Camera m_MainCamera;
    
    private int m_CurrentRoomId = 0;

    public RoomController GetCurrentRoom()
    {
        return GetRoomController(m_CurrentRoomId);
    }

    public RoomController GetRoomController(int room_id)
    {
        var room = m_RoomInfos.Find(r => r.RoomId == room_id);
        return room.RoomController;
    }

    public void TeleportPlayerToRoom(int room_id)
    {
        if (m_CurrentRoomId == room_id)
        {
            return;
        }
        m_CurrentRoomId =  room_id;
        var room = GetRoomController(room_id);
        GameManager.Instance.Player.TeleportPlayerToPosition(room.GetSpawnPointPosition());
        m_MainCamera.transform.position = room.GetCameraPosition();
    }
    
    public int GetCurrentRoomId() => m_CurrentRoomId;
}

[Serializable]
public struct RoomInfo
{
    public int RoomId;
    public RoomController RoomController;
} 
