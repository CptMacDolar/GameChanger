using UnityEngine;

struct DialogueLine
{
    [TextArea(2, 4)]
    public string Line;
    [TextArea(2, 4)]
    public string Speaker;
}