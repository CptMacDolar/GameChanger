using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InvestigationHypothesis", menuName = "___OdkrecTo/Investigation/Hypothesis")]
public class InvestigationHypothesisData : ScriptableObject
{
    public string Title;
    [TextArea] public string Description;
    public Sprite FinalPicture;
    public Sprite ThesisPicture;
    [Tooltip("Correct picture order, starting at slot_1. The player only sees collected pictures.")]
    public List<InvestigationPictureData> Pictures = new List<InvestigationPictureData>();
    public bool IsCorrect;
}
