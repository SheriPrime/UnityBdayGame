using UnityEngine;

public class TabController : MonoBehaviour
{
    public UnityEngine.UI.Image[] tabImages;
    public GameObject[] pages;
    void Start() => ShowPlayer();
    public void ShowPlayer() => ActivateTab(0);
    public void ActivateTab(int index)
    {
        if (pages == null || tabImages == null || index < 0 || index >= pages.Length || index >= tabImages.Length) return;
        for (int i = 0; i < pages.Length; i++) if (pages[i] != null) pages[i].SetActive(i == index);
        for (int i = 0; i < tabImages.Length; i++) if (tabImages[i] != null) tabImages[i].color = i == index ? Color.white : Color.gray;
    }
}
