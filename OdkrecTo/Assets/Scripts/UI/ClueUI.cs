using TMPro;
using UnityEngine;

public class ClueUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_ClueName;
    [SerializeField] private TextMeshProUGUI m_ClueDescription;

    public void FillClueData(ClueData clueData)
    {
        m_ClueName.text = clueData.ClueName;
        m_ClueDescription.text = clueData.ClueInformation;
    }
}
