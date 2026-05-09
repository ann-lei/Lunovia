using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Lunovia/Dialogue")]
public class DialogueData : ScriptableObject
{
    public string   speakerName;
    [TextArea(2, 6)]
    public string[] lines;
}
