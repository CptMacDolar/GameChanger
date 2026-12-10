using System;
using UnityEngine;

[CreateAssetMenu(fileName = "InvestigationPicture", menuName = "___OdkrecTo/Investigation/Picture")]
public class InvestigationPictureData : ScriptableObject
{
    [Tooltip("Stable identifier for external integrations. Placement rules use asset references, independently of this ID.")]
    public string PictureName;
    public string PictureTooltip;
    public Sprite Image;
}
