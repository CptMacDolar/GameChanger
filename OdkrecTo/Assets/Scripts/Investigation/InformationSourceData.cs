using UnityEngine;

[CreateAssetMenu(fileName = "InformationSource", menuName = "___OdkrecTo/Investigation/Information Source")]
public class InformationSourceData : ScriptableObject
{
    public enum SourceReliability { Unknown, Low, Medium, High }

    public string SourceName;
    [TextArea] public string Description;
    [Tooltip("Authoring metadata. The player infers reliability from the source description; this value is not displayed.")]
    public SourceReliability Reliability = SourceReliability.Unknown;
}
