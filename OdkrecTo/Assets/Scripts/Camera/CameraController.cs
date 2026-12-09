using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private float m_CameraSpeed = 10;

    void Update()
    {
        var player = GameManager.Instance.Player;

        var current_room = GameManager.Instance.LevelManager.GetCurrentRoom();
        var camera_boundaries = current_room.GetCameraBoundaries();

        var target_x = Mathf.Clamp(player.transform.position.x, camera_boundaries.x, camera_boundaries.y);
        var target_pos = transform.position;
        target_pos.x = target_x;
        transform.position = Vector3.Lerp(transform.position, target_pos, Time.deltaTime * m_CameraSpeed);
    }
}
