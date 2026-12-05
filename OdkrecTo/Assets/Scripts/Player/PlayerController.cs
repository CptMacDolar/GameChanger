using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float m_Speed = 5f;
    
    [SerializeField]
    private bool m_CanMove = true;
    
    void Start()
    {
        
    }
    
    private void Update()
    {
        Movement();
    }

    private bool CanMove()
    {
        return m_CanMove;
    }
    
    private void Movement()
    {
        if (!m_CanMove)
        {
            return;
        }
        
        float input_horizontal = Input.GetAxisRaw("Horizontal");
        float input_vertical = Input.GetAxisRaw("Vertical");
        Vector2 input_direction = new Vector2(input_horizontal, input_vertical).normalized;
        transform.Translate(input_direction * (m_Speed * Time.deltaTime),Space.World);
    }
    
}
