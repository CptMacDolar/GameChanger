using UnityEngine;

[System.Serializable]
public struct DialogueLine
{
    [TextArea(2, 4)]
    public string Line;
    public string Speaker;
}
