using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public Animator transition;
    public float transitionTime = 1f;
    public void LoadNextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings) LoadScene(SceneUtility.GetScenePathByBuildIndex(next));
    }
    public void LoadScene(string scene)
    {
        if (GameplayState.Transitioning || string.IsNullOrEmpty(scene)) return;
        if (!Application.CanStreamedLevelBeLoaded(scene)) { Debug.LogError($"Scene is not included in the build: {scene}", this); return; }
        BeginTransition(scene, true);
    }

    public bool TryReturnToMenu(SaveController saver)
    {
        if (GameplayState.Transitioning || !Application.CanStreamedLevelBeLoaded("menu")) return false;
        if (!saver.TrySaveGame()) return false;
        Time.timeScale = 1f;
        BeginTransition("menu", false);
        return true;
    }

    void BeginTransition(string scene, bool saveBeforeTravel)
    {
        GameplayState.Transitioning = true;
        if (saveBeforeTravel) SaveController.SaveBeforeTravel();
        StartCoroutine(Load(scene));
    }
    IEnumerator Load(string scene)
    {
        if (NPC.Active != null) NPC.Active.closeButton();
        if (transition != null) { transition.SetTrigger("Start"); yield return new WaitForSecondsRealtime(Mathf.Max(0, transitionTime)); }
        Time.timeScale = 1;
        GameplayState.MenuOpen = false;
        var operation = SceneManager.LoadSceneAsync(scene);
        if (operation != null) yield return operation;
        GameplayState.Transitioning = false;
    }
    void OnDestroy() { GameplayState.Transitioning = false; GameplayState.MenuOpen = false; }
}
