using UnityEngine;

[CreateAssetMenu(fileName = "New NPC Dialogue", menuName = "Dialogue/NPC Dialogue")]
public class npcDialogue : ScriptableObject
{
    public enum Speaker { NPC, Player }
    [System.Serializable]
    public class Line { [TextArea(3, 10)] public string text; public Speaker speaker; public bool autoAdvance; }
    public string npcName;
    public Sprite npcPortrait;
    public Line[] lines = new Line[0];
    [HideInInspector] public string[] dialogueLines;
    [HideInInspector] public Speaker[] speakers;
    [HideInInspector] public bool[] autoAdvance;
    [Min(0)] public float typingSpeed = 0.05f;
    public AudioClip typingSound;
    public float voicePitch = 1f;
    [Min(0)] public float autoAdvanceDelay = 2f;
    public int LineCount => lines != null && lines.Length > 0 ? lines.Length : dialogueLines?.Length ?? 0;
    public Line GetLine(int index)
    {
        if (index < 0 || index >= LineCount) return null;
        if (lines != null && lines.Length > 0) return lines[index];
        return new Line { text = dialogueLines[index], speaker = speakers != null && index < speakers.Length ? speakers[index] : Speaker.NPC, autoAdvance = autoAdvance != null && index < autoAdvance.Length && autoAdvance[index] };
    }
#if UNITY_EDITOR
    public void MigrateLines()
    {
        if (lines != null && lines.Length > 0 || dialogueLines == null) return;
        var migrated = new Line[dialogueLines.Length];
        for (int i = 0; i < migrated.Length; i++) migrated[i] = GetLine(i);
        lines = migrated;
    }
#endif
}
