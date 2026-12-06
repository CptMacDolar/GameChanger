using UnityEngine;

public class RoomController : MonoBehaviour
{
    [SerializeField]
    private Transform m_SpawnPoint;
    
    [SerializeField]
    private Transform m_CameraPos;
    
    public Vector2 GetSpawnPointPosition ()
    {
        return m_SpawnPoint.position;
    }
    
    public Vector3 GetCameraPosition()
    {
        return m_CameraPos.position;
    }
}
