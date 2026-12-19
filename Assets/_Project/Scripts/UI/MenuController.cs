using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(-200)]
public class MenuController : MonoBehaviour
{
    public GameObject menuUI;
    public TabController tabs;
    public SettingsPanel settings;
    public SaveController saver;
    public LevelLoader loader;
    public GameObject pauseOptions, quitConfirmation;
    public Button resumeButton, cancelButton;
    public TMP_Text feedback;

    InputAction cancel;
    int lastCancelFrame = -1;
    float clearAt;
    bool paused;

    void Awake()
    {
        menuUI.SetActive(false);
        // Esc can arrive while the village entrance fade is still playing.
        foreach (var fade in loader.GetComponentsInChildren<Animator>(true))
            fade.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    void OnEnable()
    {
        cancel = InputSystem.actions.FindAction("UI/Cancel", true);
        cancel.performed += OnCancel;
        cancel.Enable();
    }

    void OnDisable()
    {
        if (cancel != null) cancel.performed -= OnCancel;
        Resume();
    }

    void OnDestroy() => ReleasePause();

    void OnCancel(InputAction.CallbackContext context)
    {
        if (lastCancelFrame == Time.frameCount) return;
        lastCancelFrame = Time.frameCount;
        // The rest panel consumes Esc in its own Update later this frame.
        if (GameplayState.ModalOpen || GameplayState.Transitioning) return;
        if (NPC.Active != null)
        {
            NPC.Active.closeButton();
            return;
        }
        if (paused)
        {
            if (quitConfirmation.activeSelf) CancelQuit();
            else if (!settings.HandleCancel()) Resume();
            return;
        }

        ClearFeedback();
        menuUI.SetActive(true);
        tabs.ShowPlayer();
        paused = GameplayState.MenuOpen = true;
        Time.timeScale = 0f;
        resumeButton.Select();
    }

    void Update()
    {
        if (!paused) return;
        if (!menuUI || !menuUI.activeInHierarchy || GameplayState.Transitioning)
        {
            Resume();
            return;
        }
        if (clearAt > 0 && (!feedback.isActiveAndEnabled || Time.unscaledTime >= clearAt))
            ClearFeedback();
    }

    void ReleasePause()
    {
        if (!paused) return;
        paused = GameplayState.MenuOpen = false;
        Time.timeScale = 1f;
    }

    public void Resume()
    {
        ReleasePause();
        ClearFeedback();
        if (menuUI) menuUI.SetActive(false);
        if (quitConfirmation && quitConfirmation.activeSelf) SetConfirmation(false);
    }

    void ClearFeedback()
    {
        clearAt = 0;
        if (feedback) feedback.text = "";
    }

    void ShowFeedback(string message)
    {
        feedback.text = message;
        clearAt = Time.unscaledTime + 2f;
    }

    public void SaveGame()
    {
        ShowFeedback(saver.TrySaveGame() ? "Game Saved" : "Save failed. Please try again.");
    }

    public void MainMenu()
    {
        if (loader.TryReturnToMenu(saver)) Resume();
        else ShowFeedback("Could not save and return. Please try again.");
    }

    void SetConfirmation(bool show)
    {
        ClearFeedback();
        tabs.gameObject.SetActive(!show);
        pauseOptions.SetActive(!show);
        quitConfirmation.SetActive(show);
        if (paused) (show ? cancelButton : resumeButton).Select();
    }

    public void AskQuit() => SetConfirmation(true);
    public void CancelQuit() => SetConfirmation(false);

    public void ConfirmQuit()
    {
        if (!saver.TrySaveForQuit())
        {
            CancelQuit();
            ShowFeedback("Save failed. Still paused.");
            return;
        }
        Resume();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
