using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField]
    SpriteRenderer m_PlayerSpriteRenderer;
    [SerializeField]
    bool m_SpriteFacesRight = false;
    
    [Header("Movement")]
    [SerializeField]
    private Rigidbody2D m_PlayerRigidbody;
    [SerializeField]
    private float m_Speed = 5f;
    [SerializeField]
    private float m_SprintSpeed = 7f;
    [SerializeField]
    private bool m_CanMove = true;
    [SerializeField]
    private bool m_CanMoveVertical = false;
    
    private Vector2 m_InputDirection;
    
    void Start()
    {
        m_InputDirection =  Vector2.zero;
        m_PlayerRigidbody.gravityScale = m_CanMoveVertical ? 0.0f : 1.0f;
    }
    
    private void Update()
    {
        Movement();
        AdjustSpriteFacing();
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
        float input_vertical = m_CanMoveVertical ? Input.GetAxisRaw("Vertical") : 0.0f;
        m_InputDirection.x = input_horizontal;
        m_InputDirection.y = input_vertical;
        
        float speed = Input.GetButton("Fire3") ? m_SprintSpeed : m_Speed; 
        
        transform.Translate(m_InputDirection.normalized * (speed * Time.deltaTime),Space.World);
    }
    
    private void AdjustSpriteFacing()
    {
        if (m_InputDirection.x > 0.0f)
        {
            m_PlayerSpriteRenderer.flipX = !m_SpriteFacesRight;
        }
        else if (m_InputDirection.x < 0.0f)
        {
            m_PlayerSpriteRenderer.flipX = m_SpriteFacesRight;
        }
    }
    
}
