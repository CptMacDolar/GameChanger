using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct CinematicPanel
{
    public Sprite backgroundImage;
    public string speakerName;
    [TextArea(2, 4)]
    public string dialogue;
    public float duration;
}

[CreateAssetMenu(fileName = "NewCinematicData", menuName = "Cinematic/Cinematic Data")]
public class CinematicData : ScriptableObject
{
    public string cinematicName;
    public List<CinematicPanel> PanelsToUse = new List<CinematicPanel>();
}
