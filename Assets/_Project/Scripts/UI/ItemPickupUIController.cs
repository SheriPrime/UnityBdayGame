using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemPickupUIController : MonoBehaviour
{
    public static ItemPickupUIController instance { get; private set; }
    public GameObject popupPrefab;
    public int maxPopups = 5;
    public float popupDuration = 2f;
    private readonly List<GameObject> popups = new List<GameObject>();
    void Awake() { if (instance == null) instance = this; else Destroy(gameObject); }
    void OnDestroy() { if (instance == this) instance = null; }
    public void ShowPopup(string itemName, Sprite itemIcon)
    {
        if (popupPrefab == null || maxPopups <= 0) return;
        popups.RemoveAll(p => p == null);
        while (popups.Count >= maxPopups) { var oldest = popups[0]; popups.RemoveAt(0); Destroy(oldest); }
        var popup = Instantiate(popupPrefab, transform);
        var text = popup.GetComponentInChildren<TMP_Text>();
        if (text != null) text.text = itemName;
        var icon = popup.transform.Find("itemIcon")?.GetComponent<UnityEngine.UI.Image>();
        if (icon != null) { icon.sprite = itemIcon; icon.enabled = itemIcon != null; }
        popups.Add(popup);
        StartCoroutine(Fade(popup));
    }
    IEnumerator Fade(GameObject popup)
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(0, popupDuration));
        if (popup == null) yield break;
        var group = popup.GetComponent<CanvasGroup>();
        if (group != null)
            for (float t = 0; t < 1 && popup != null; t += Time.unscaledDeltaTime)
            { group.alpha = 1 - t; yield return null; }
        popups.Remove(popup);
        if (popup != null) Destroy(popup);
    }
    void OnDisable()
    {
        StopAllCoroutines();
        foreach (var popup in popups) if (popup != null) Destroy(popup);
        popups.Clear();
    }
}
