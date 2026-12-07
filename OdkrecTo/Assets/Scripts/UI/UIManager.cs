using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private MapUI m_MapUI;
    public MapUI MapUI => m_MapUI;
    
    [SerializeField]
    private InvestigationUI m_InvestigationUI;
    public InvestigationUI InvestigationUI => m_InvestigationUI;
    
    public void ToggleInvestigationPanel()
    {
        m_InvestigationUI.gameObject.SetActive(!m_InvestigationUI.gameObject.activeSelf);
    }
    public void SwitchMapPanel(bool is_enabled)
    {
        m_MapUI.gameObject.SetActive(is_enabled);
    }
}
