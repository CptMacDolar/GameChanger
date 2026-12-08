using System;
using TMPro;
using UnityEngine;

public class NotepadUI : MonoBehaviour
{
    [SerializeField]
    private int m_HiddenPosX = 250;
    [SerializeField]
    private int m_ShownPosX = -50;
    [SerializeField]
    private int m_AnimSpeed = 5;

    [SerializeField]
    private TextMeshProUGUI m_CluesText;
    
    private bool m_IsShown = false;
    private RectTransform m_RectTransform;
    private Vector2 m_TargetPosition;
    private InvestigationManager m_InvestigationManager;

    private void Awake()
    {
        m_RectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        m_TargetPosition = new Vector2(m_HiddenPosX, 0);

        m_InvestigationManager = GameManager.Instance.InvestigationManager;
        m_InvestigationManager.OnClueAdded.AddListener(UpdateCluesText);
        UpdateCluesText();
    }

    private void OnDestroy()
    {
        if (m_InvestigationManager != null)
            m_InvestigationManager.OnClueAdded.RemoveListener(UpdateCluesText);
    }

    public void SwitchShown(bool is_shown)
    {
        if (m_IsShown == is_shown || !m_RectTransform)
        {
            return;
        }
        m_IsShown = is_shown;
        
        m_TargetPosition.x = m_IsShown ? m_ShownPosX :  m_HiddenPosX;
    }

    private void Update()
    {
        m_RectTransform.anchoredPosition = Vector2.Lerp(m_RectTransform.anchoredPosition, m_TargetPosition, Time.deltaTime * m_AnimSpeed);
    }

    private void UpdateCluesText()
    {
        if (m_CluesText == null || m_InvestigationManager == null)
            return;
        m_CluesText.richText = false;
        m_CluesText.text = InvestigationUI.BuildClueText(m_InvestigationManager.GetClues());
    }
}
