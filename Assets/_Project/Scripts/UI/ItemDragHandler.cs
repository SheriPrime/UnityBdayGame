using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Slot source;
    private CanvasGroup canvasGroup;
    private Canvas canvas;
    private bool dragging;
    public void Bind(Slot slot) { source = slot; }
    void Awake() => canvasGroup = GetComponent<CanvasGroup>();
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (source == null || source.Owner == null || GameplayState.Transitioning) return;
        canvas = GetComponentInParent<Canvas>()?.rootCanvas;
        if (canvas == null) return;
        dragging = true;
        transform.SetParent(canvas.transform, true);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)canvas.transform, eventData.position, eventData.pressEventCamera, out var position))
            transform.position = position;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        var target = eventData.pointerEnter != null ? eventData.pointerEnter.GetComponentInParent<Slot>() : null;
        RestoreParent();
        if (target != null && target.Owner == source.Owner) source.Owner.SwapSlots(source.Index, target.Index);
    }
    void OnDisable() { if (dragging) RestoreParent(); }
    void RestoreParent()
    {
        dragging = false;
        canvasGroup.blocksRaycasts = true; canvasGroup.alpha = 1f;
        if (source == null) return;
        transform.SetParent(source.transform, false);
        var rect = (RectTransform)transform;
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(5, 5); rect.offsetMax = new Vector2(-5, -5);
    }
}
