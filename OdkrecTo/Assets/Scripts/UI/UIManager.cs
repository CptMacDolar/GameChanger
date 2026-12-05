using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject m_MapPanel;
    
    
    public void ToggleMapPanel()
    {
        m_MapPanel.SetActive(!m_MapPanel.activeSelf);
    }
    public void SwitchMapPanel(bool is_enabled)
    {
        m_MapPanel.SetActive(is_enabled);
    }
}
