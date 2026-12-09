using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClueUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI m_ClueName;
    [SerializeField] private TextMeshProUGUI m_ClueDescription;

    private ClueData m_ClueData;

    public event Action<ClueData> Clicked;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && m_ClueData != null)
            Clicked?.Invoke(m_ClueData);
    }

    public void FillClueData(ClueData clueData)
    {
        m_ClueData = clueData;
        m_ClueName.text = clueData.ClueName;
        m_ClueDescription.text = clueData.ClueInformation;
    }
}
