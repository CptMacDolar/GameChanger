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
    
    [SerializeField]
    private LevelManager m_LevelManager;
    public LevelManager LevelManager => m_LevelManager;

    [SerializeField]
    private CinematicController m_CinematicController;
    public CinematicController CinematicController => m_CinematicController;
    
    [SerializeField]
    private AudioManager m_AudioManager;
    public AudioManager AudioManager => m_AudioManager;

    [SerializeField]
    private DialogueWithChoiceManager m_DialogueWithChoiceManager;
    public DialogueWithChoiceManager DialogueWithChoiceManager => m_DialogueWithChoiceManager;
   
    [SerializeField]
    private OutOfTimeTransitionController m_outOfTimeController;
    public OutOfTimeTransitionController OutOfTimeController  => m_outOfTimeController;

    [SerializeField]
    private CountdownTimer m_coutdownmanager;
    public CountdownTimer CountdownTimer => m_coutdownmanager;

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
