using UnityEngine;

[DefaultExecutionOrder(-200)]
public class menuController : MonoBehaviour
{
    public GameObject menuUI;
    void Start() { if (menuUI != null) menuUI.SetActive(false); GameplayState.MenuOpen = false; }
    void Update()
    {
        if (!GameplayState.ModalOpen && Input.GetKeyDown(KeyCode.Escape) && menuUI != null && !GameplayState.Transitioning) menuUI.SetActive(!menuUI.activeSelf);
        GameplayState.MenuOpen = menuUI != null && menuUI.activeInHierarchy;
    }
    void OnDisable() => GameplayState.MenuOpen = false;
}
