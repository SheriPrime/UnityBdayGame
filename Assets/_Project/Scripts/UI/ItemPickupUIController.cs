using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickupUIController : MonoBehaviour
{
    public static ItemPickupUIController instance { get; private set; }
    public GameObject popupPrefab;
    public int maxPopups = 5;
    public float popupDuration = 2f;
    private readonly List<GameObject> popups = new List<GameObject>();
    const float Padding = 16f, IconSize = 75f, Gap = 12f;
    const float MinWidth = 300f, MaxWidth = 500f;
    const float TargetSize = 36f, MinSize = 27f;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;

        if (!TryGetComponent<VerticalLayoutGroup>(out var stack)) return;
        var rect = (RectTransform)transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(Padding, Padding);
        stack.childAlignment = TextAnchor.LowerLeft;
        stack.childControlWidth = stack.childForceExpandWidth = false;
        stack.childControlHeight = stack.childForceExpandHeight = false;
        stack.spacing = 8f;

        // Grow upward even when five rows plus spacing exceed the scene's fixed height.
        if (!TryGetComponent<ContentSizeFitter>(out var fitter))
            fitter = gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }
    void OnDestroy() { if (instance == this) instance = null; }
    public void ShowPopup(string itemName, Sprite itemIcon)
    {
        if (popupPrefab == null || maxPopups <= 0) return;
        popups.RemoveAll(p => p == null);
        while (popups.Count >= maxPopups) { var oldest = popups[0]; popups.RemoveAt(0); Destroy(oldest); }
        var popup = Instantiate(popupPrefab, transform);
        LayoutPopup((RectTransform)popup.transform, itemName, itemIcon);
        popups.Add(popup);
        StartCoroutine(Fade(popup));
    }

    static void LayoutPopup(RectTransform popup, string message, Sprite sprite)
    {
        var icon = popup.Find("itemIcon")?.GetComponent<Image>();
        bool hasIcon = icon != null && sprite != null;
        if (icon != null)
        {
            icon.sprite = sprite;
            icon.enabled = hasIcon;
            var image = icon.rectTransform;
            image.anchorMin = image.anchorMax = image.pivot = new Vector2(0, 0.5f);
            image.anchoredPosition = new Vector2(Padding, 0);
            image.sizeDelta = new Vector2(IconSize, IconSize);
        }

        var text = popup.GetComponentInChildren<TMP_Text>();
        if (text == null) return;
        float left = hasIcon ? Padding + IconSize + Gap : Padding;
        text.enableAutoSizing = false;
        text.fontSize = TargetSize;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.text = message;
        float preferred = text.GetPreferredValues(message).x;
        float width = Mathf.Clamp(Mathf.Ceil(preferred) + left + Padding, MinWidth, MaxWidth);
        float available = width - left - Padding;

        // Notices normally omit the icon. StormRoofRun also sends a sentence with
        // the seeds icon, so wrap content that cannot fit even at minimum size.
        bool wrap = !hasIcon || preferred * MinSize / TargetSize > available;
        float height = 100f;
        if (wrap)
        {
            text.textWrappingMode = TextWrappingModes.Normal;
            height = Mathf.Max(height, Mathf.Ceil(text.GetPreferredValues(message, available, Mathf.Infinity).y) + 2 * Padding);
        }

        popup.sizeDelta = new Vector2(width, height);
        var label = text.rectTransform;
        label.anchorMin = Vector2.zero;
        label.anchorMax = Vector2.one;
        label.offsetMin = new Vector2(left, Padding);
        label.offsetMax = new Vector2(-Padding, -Padding);
        text.alignment = TextAlignmentOptions.Center;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.fontSizeMin = MinSize;
        text.fontSizeMax = TargetSize;
        text.enableAutoSizing = true;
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
