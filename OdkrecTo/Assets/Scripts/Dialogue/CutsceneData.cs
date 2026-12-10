using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CutsceneData", menuName = "Cinematic/Cutscene Data")]
public class CutsceneData : ScriptableObject
{
    [SerializeField] private List<DialogueLine> dialogueLines = new List<DialogueLine>();
    [SerializeField, Min(0f)] private float fadeInDuration = 0.25f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.25f;

    public IReadOnlyList<DialogueLine> DialogueLines => dialogueLines;
    public float FadeInDuration => fadeInDuration;
    public float FadeOutDuration => fadeOutDuration;
}
