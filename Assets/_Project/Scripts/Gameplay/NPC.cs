using System.Collections;
using TMPro;
using UnityEngine;

public class NPC : MonoBehaviour, IInteractable
{
    public NpcDialogue dialogue;
    public GameObject dialogueUI;
    public TMP_Text dialogueText, nameText;
    public UnityEngine.UI.Image npcPortrait;
    public Sprite playerPortrait;
    public string sceneToLoad;
    public LevelLoader levelLoader;
    public AudioSource audioSource;
    public static NPC Active { get; private set; }
    private int currentLineIndex;
    private bool isTyping;
    private Coroutine lineRoutine;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetActive() => Active = null;
    public virtual string GetInteractPrompt() => "Press E to talk";
    public virtual void Interact()
    {
        if (GameplayState.MenuOpen || GameplayState.Transitioning || Active != null && Active != this) return;
        if (dialogue == null || dialogue.LineCount == 0) { Travel(); return; }
        if (Active == this) { ContinueDialogue(); return; }
        if (dialogueUI == null || dialogueText == null) { Debug.LogError("Dialogue UI is not assigned.", this); return; }
        Active = this; currentLineIndex = 0;
        dialogueUI.SetActive(true);
        ShowLine();
    }
    void ShowLine()
    {
        CancelLine();
        var line = dialogue.GetLine(currentLineIndex);
        if (line == null) { EndDialogue(); return; }
        if (nameText != null) nameText.text = line.speaker == NpcDialogue.Speaker.NPC ? dialogue.npcName : "You";
        if (npcPortrait != null) npcPortrait.sprite = line.speaker == NpcDialogue.Speaker.NPC ? dialogue.npcPortrait : playerPortrait;
        dialogueText.text = line.text ?? "";
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        lineRoutine = StartCoroutine(TypeLine(line));
    }
    IEnumerator TypeLine(NpcDialogue.Line line)
    {
        isTyping = true;
        int count = dialogueText.textInfo.characterCount;
        float delay = dialogue.typingSpeed * SettingsPanel.DialogueDelayMultiplier;
        for (int i = 1; i <= count; i++)
        {
            dialogueText.maxVisibleCharacters = i;
            if (audioSource != null && dialogue.typingSound != null) { audioSource.pitch = dialogue.voicePitch; audioSource.PlayOneShot(dialogue.typingSound); }
            if (delay > 0) yield return new WaitForSecondsRealtime(delay);
        }
        isTyping = false;
        if (line.autoAdvance)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0, dialogue.autoAdvanceDelay));
            while (GameplayState.MenuOpen) yield return null;
            if (Active == this) { lineRoutine = null; ContinueDialogue(); }
        }
    }
    void ContinueDialogue()
    {
        bool wasTyping = isTyping;
        CancelLine();
        if (wasTyping) { dialogueText.maxVisibleCharacters = int.MaxValue; return; }
        if (++currentLineIndex < dialogue.LineCount) ShowLine(); else EndDialogue();
    }
    void CancelLine()
    {
        if (lineRoutine != null) StopCoroutine(lineRoutine);
        lineRoutine = null; isTyping = false;
    }
    public void EndDialogue() { closeButton(); Travel(); }
    public void closeButton()
    {
        // The shared panel's serialized button may point at a different NPC.
        if (Active != null) Active.CloseOwnedDialogue();
    }
    void CloseOwnedDialogue()
    {
        CancelLine();
        if (Active != this) return;
        Active = null; currentLineIndex = 0;
        if (dialogueText != null) { dialogueText.text = ""; dialogueText.maxVisibleCharacters = int.MaxValue; }
        if (dialogueUI != null) dialogueUI.SetActive(false);
    }
    void OnDisable() { if (Active == this) CloseOwnedDialogue(); else CancelLine(); }
    void Travel() { if (levelLoader != null && !string.IsNullOrEmpty(sceneToLoad)) levelLoader.LoadScene(sceneToLoad); }
}
