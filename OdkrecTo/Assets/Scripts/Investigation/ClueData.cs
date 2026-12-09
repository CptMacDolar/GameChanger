using UnityEngine;

[CreateAssetMenu(fileName = "ClueData", menuName = "___OdkrecTo/ClueData")]
public class ClueData : ScriptableObject
{
    public string ClueTitle;
    public string ClueSubtitle;
    [TextArea]
    public string ClueInformation;    
}
