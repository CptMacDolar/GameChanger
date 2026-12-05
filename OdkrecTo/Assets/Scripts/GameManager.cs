using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [SerializeField]
    private PlayerController m_Player;
    public PlayerController Player => m_Player;
    
    [SerializeField]
    private InvestigationManager m_InvestigationManager;
    public InvestigationManager InvestigationManager => m_InvestigationManager;
    
    [SerializeField]
    private UIManager m_UIManager;
    public UIManager UIManager => m_UIManager;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
}
