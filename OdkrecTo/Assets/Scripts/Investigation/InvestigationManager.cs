using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InvestigationManager : MonoBehaviour
{
    private List<ClueData> m_KnownClues = new List<ClueData>();
    public UnityEvent OnClueAdded;

    public void AddClue(ClueData clueData)
    {
        m_KnownClues.Add(clueData);
        OnClueAdded?.Invoke();
    }
    
    public List<ClueData> GetClues()
    {
        return m_KnownClues;
    }
}
