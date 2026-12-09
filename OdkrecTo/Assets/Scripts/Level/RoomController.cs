using UnityEngine;

public class RoomController : MonoBehaviour
{
    [SerializeField]
    private Transform m_SpawnPoint;
    [SerializeField]
    private Transform m_CameraPosMinX;
    [SerializeField]
    private Transform m_CameraPosMaxX;

    public Vector2 GetSpawnPointPosition ()
    {
        return m_SpawnPoint.position;
    }
    
    public Vector3 GetCameraPosition()
    {
        return m_CameraPosMinX.position; // TODO: fix that
    }

    public Vector2 GetCameraBoundaries()
    {
        return new Vector2(m_CameraPosMinX.position.x, m_CameraPosMaxX.position.x);
    }
}
