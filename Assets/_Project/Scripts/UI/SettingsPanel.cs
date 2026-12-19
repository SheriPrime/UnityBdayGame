using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    // Keep the existing title screen preferences and volume scale.
    const string VolumeKey = "Wiss.MasterVolume";
    const string FullscreenKey = "Wiss.Fullscreen";
    const string WidthKey = "Wiss.Width";
    const string HeightKey = "Wiss.Height";
    const string SpeedKey = "Wiss.DialogueSpeed";

    public GameObject options, controls, resetPrompt;
    public TMP_Text volume, fullscreen, resolution, nights, speed;
    public Button quieter, louder, controlsButton, resetButton, backButton, cancelButton;

    readonly List<Vector2Int> sizes = new();
    int sizeIndex;
    static int Volume => Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, 10), 0, 10);
    static bool Fullscreen => PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
    static int Speed => Mathf.Clamp(PlayerPrefs.GetInt(SpeedKey, 1), 0, 2);
    public static float DialogueDelayMultiplier => Speed switch { 0 => 1.5f, 2 => .5f, _ => 1f };

    static Vector2Int SavedSize => new(PlayerPrefs.GetInt(WidthKey), PlayerPrefs.GetInt(HeightKey));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplyPreferences()
    {
        AudioListener.volume = Volume / 10f;
        if (Application.isEditor) return;
        var saved = SavedSize;
        foreach (var mode in Screen.resolutions)
            if (mode.width == saved.x && mode.height == saved.y)
            {
                Screen.SetResolution(saved.x, saved.y, Fullscreen);
                return;
            }
    }

    int DefaultSizeIndex()
    {
        var display = Screen.mainWindowDisplayInfo;
        int native = sizes.IndexOf(new Vector2Int(display.width, display.height));
        return native >= 0 ? native : sizes.Count - 1;
    }

    void OnEnable()
    {
        sizes.Clear();
        foreach (var mode in Screen.resolutions)
        {
            // The village canvas scales by width. Ultrawide modes crop its tabs.
            if (mode.width < 960 || mode.width > mode.height * 1.8f) continue;
            var size = new Vector2Int(mode.width, mode.height);
            if (!sizes.Contains(size)) sizes.Add(size);
        }
        if (sizes.Count == 0) sizes.Add(new Vector2Int(Screen.width, Screen.height));
        sizeIndex = sizes.IndexOf(SavedSize);
        if (sizeIndex < 0) sizeIndex = sizes.IndexOf(new Vector2Int(Screen.width, Screen.height));
        if (sizeIndex < 0) sizeIndex = DefaultSizeIndex();
        Show(options);
        Refresh();
    }

    void Refresh()
    {
        volume.text = Volume * 10 + "%";
        quieter.interactable = Volume > 0;
        louder.interactable = Volume < 10;
        fullscreen.text = Fullscreen ? "On" : "Off";
        var size = sizes[sizeIndex];
        resolution.text = $"{size.x} x {size.y}";
        nights.text = DayNight.WorldClock.Brighter ? "On" : "Off";
        speed.text = Speed switch { 0 => "Slow", 2 => "Fast", _ => "Normal" };
    }

    public void AdjustVolume(int delta)
    {
        PlayerPrefs.SetInt(VolumeKey, Mathf.Clamp(Volume + delta, 0, 10));
        AudioListener.volume = Volume / 10f;
        SavePreferences();
    }

    public void AdjustSpeed(int delta)
    {
        PlayerPrefs.SetInt(SpeedKey, (Speed + delta + 3) % 3);
        SavePreferences();
    }

    public void ToggleNights()
    {
        DayNight.WorldClock.Brighter = !DayNight.WorldClock.Brighter;
        Refresh();
    }

    public void ToggleFullscreen() => ApplyDisplay(!Fullscreen);

    public void AdjustResolution(int delta)
    {
        sizeIndex = (sizeIndex + delta + sizes.Count) % sizes.Count;
        ApplyDisplay(Fullscreen);
    }

    void ApplyDisplay(bool full)
    {
        var size = sizes[sizeIndex];
        PlayerPrefs.SetInt(WidthKey, size.x);
        PlayerPrefs.SetInt(HeightKey, size.y);
        PlayerPrefs.SetInt(FullscreenKey, full ? 1 : 0);
        SavePreferences();
        if (!Application.isEditor) Screen.SetResolution(size.x, size.y, full);
    }

    void SavePreferences()
    {
        PlayerPrefs.Save();
        Refresh();
    }

    void Show(GameObject page)
    {
        options.SetActive(page == options);
        controls.SetActive(page == controls);
        resetPrompt.SetActive(page == resetPrompt);
    }

    public void OpenControls() { Show(controls); backButton.Select(); }
    public void AskReset() { Show(resetPrompt); cancelButton.Select(); }

    public void Back()
    {
        var origin = controls.activeSelf ? controlsButton : resetButton;
        Show(options);
        origin.Select();
    }

    public bool HandleCancel()
    {
        if (!isActiveAndEnabled || options.activeSelf) return false;
        Back();
        return true;
    }

    public void ResetDefaults()
    {
        PlayerPrefs.DeleteKey(VolumeKey);
        PlayerPrefs.DeleteKey(SpeedKey);
        AudioListener.volume = 1f;
        DayNight.WorldClock.Brighter = false;
        sizeIndex = DefaultSizeIndex();
        ApplyDisplay(true);
        Back();
    }
}
