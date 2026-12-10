using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SingleChoiceData
{
    [TextArea(2, 4)]
    public string ChoiceText;
    [TextArea(2, 4)]
    public string Response;
    public ClueData GrantedClue;
    public InvestigationPictureData GrantedPicture;
}

[CreateAssetMenu(fileName = "NewDialogueWithChoice")]
public class DialogueWithChoiceData : ScriptableObject
{
    public string SpeakerName;
    public string speakerText;
    public SingleChoiceData ChoiceA;
    public SingleChoiceData ChoiceB;
}