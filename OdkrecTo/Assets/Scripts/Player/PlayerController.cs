using System;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField]
    SpriteRenderer m_PlayerSpriteRenderer;
    [SerializeField]
    bool m_SpriteFacesRight = false;
    [SerializeField]
    GameObject m_InteractionPanel;
    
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
    private Vector2 m_Velocity;
    private InteractableObject m_AvailableInteractableObject;

    [SerializeField]
    private Animator m_Animator;

    void Start()
    {
        m_InputDirection =  Vector2.zero;
        m_PlayerRigidbody.gravityScale = m_CanMoveVertical ? 0.0f : 1.0f;
    }
    
    private void Update()
    {
        Interaction();
        Movement();
        AdjustSpriteFacing();
        UIControls();
    }

    private void FixedUpdate()
    {
        m_PlayerRigidbody.MovePosition(m_PlayerRigidbody.position + m_Velocity  * Time.fixedDeltaTime);
    }

    private void Interaction()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (m_AvailableInteractableObject != null)
            {
                m_AvailableInteractableObject.Interact();
            }
        }
    }
    
    private void UIControls()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            GameManager.Instance.UIManager.ToggleInvestigationPanel();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.Instance.UIManager.TogglePauseMenu();
        }
    }
    
    private bool CanMove()
    {
        return m_CanMove && !GameManager.Instance.UIManager.AnyPanelOpen();
    }
    
    private void Movement()
    {
        if (!CanMove())
        {
            ToggleMovementAnimation(!Mathf.Approximately(0f, 0f));
            m_Velocity = Vector2.zero;
            m_InputDirection.x = 0f;
            m_InputDirection.y = 0f;
            return;
        }
        
        float input_horizontal = Input.GetAxisRaw("Horizontal");
        float input_vertical = m_CanMoveVertical ? Input.GetAxisRaw("Vertical") : 0.0f;
        m_InputDirection.x = input_horizontal;
        m_InputDirection.y = input_vertical;

        float speed = Input.GetKey(KeyCode.LeftShift) ? m_SprintSpeed : m_Speed;

        ToggleMovementAnimation(!Mathf.Approximately(m_InputDirection.sqrMagnitude, 0f));

        m_Velocity = m_InputDirection.normalized * speed;
    }
    
    private void AdjustSpriteFacing()
    {
        if (m_InputDirection.x < 0.0f)
        {
            m_PlayerSpriteRenderer.flipX = !m_SpriteFacesRight;
        }
        else if (m_InputDirection.x > 0.0f)
        {
            m_PlayerSpriteRenderer.flipX = m_SpriteFacesRight;
        }
    }

    public void SetInteractableObject(InteractableObject interactableObject)
    {
        m_AvailableInteractableObject = interactableObject;
        m_InteractionPanel.SetActive(m_AvailableInteractableObject != null);
        
        if(interactableObject != null)
        {
            GameManager.Instance.AudioManager.Play(SoundId.NewInteractable);
        }
    }
    
    public InteractableObject GetInteractableObject()
    {
        return m_AvailableInteractableObject;
    }
    
    public void TeleportPlayerToPosition(Vector2 position)
    {
        transform.position = position;
    }

    private void ToggleMovementAnimation(bool bIsMoving)
    {
        m_Animator.SetBool("bMovement", bIsMoving);

    }

    public void SetCanMove(bool b)
    {
        m_CanMove = b;
    }
}
