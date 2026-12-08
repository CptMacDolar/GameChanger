using UnityEngine;

[CreateAssetMenu(fileName = "ClueData", menuName = "___OdkrecTo/ClueData")]
public class ClueData : ScriptableObject
{
    public string ClueName;
    [TextArea]
    public string ClueInformation;
    [Tooltip("Legacy field retained for existing assets. Collectible pictures use InvestigationPictureData.")]
    public Sprite ClueImage;
    public InformationSourceData Source;
    [Tooltip("Authoring metadata only. Never displayed as a true/false label to the player.")]
    public bool IsTrue = true;
    
}
