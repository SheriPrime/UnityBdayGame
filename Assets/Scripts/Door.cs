using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public string sceneToLoad;
    public LevelLoader levelLoader;
    public void Interact() { if (!GameplayState.WorldInputBlocked && levelLoader != null) levelLoader.LoadScene(sceneToLoad); }
    public string GetInteractPrompt() => "Press E to enter";
}
