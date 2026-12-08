using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InvestigationHypothesis", menuName = "___OdkrecTo/Investigation/Hypothesis")]
public class InvestigationHypothesisData : ScriptableObject
{
    public string Title;
    [TextArea] public string Description;
    [Tooltip("Pictures belonging to this hypothesis. The player only sees those already collected.")]
    public List<InvestigationPictureData> Pictures = new List<InvestigationPictureData>();
    [Tooltip("TODO - use order from the list above as the rule of order")]
    public bool UsePicturesOrderAsRules; 
    public List<InvestigationManager.PlacementRule> PlacementRules = new List<InvestigationManager.PlacementRule>();
}
