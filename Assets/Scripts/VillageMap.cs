using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class VillageMap : MonoBehaviour, IDragHandler, IScrollHandler
{
    // The north-up village render covers (-42, -25) to (62, 35).
    static readonly Vector2 Origin = new(-42, -25);
    static readonly Vector2 WorldSize = new(104, 60);
    public RawImage terrain;
    public RectTransform marker;
    public GameObject labels;
    public TMP_Text location, scaleText;
    public Button zoomIn, zoomOut, center;
    Transform player;
    Vector2 focus, lastPosition;
    bool following;
    int zoom = 1;
    const int MaxZoom = 4;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        zoomIn.onClick.AddListener(() => Zoom(1));
        zoomOut.onClick.AddListener(() => Zoom(-1));
        center.onClick.AddListener(Recenter);
    }

    void OnEnable() => Recenter();
    void Recenter()
    {
        following = true;
        Draw();
    }

    void Zoom(int delta)
    {
        zoom = Mathf.Clamp(zoom + delta, 1, MaxZoom);
        if (zoom == 1) following = true;
        Draw();
    }

    public void OnScroll(PointerEventData e)
    {
        if (e.scrollDelta.y != 0) Zoom(e.scrollDelta.y > 0 ? 1 : -1);
    }

    public void OnDrag(PointerEventData e)
    {
        if (zoom == 1) return;
        var rect = terrain.rectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position, e.pressEventCamera, out var end);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position - e.delta, e.pressEventCamera, out var start);
        focus -= (end - start) / rect.rect.size / zoom;
        following = false;
        Draw();
    }

    void LateUpdate()
    {
        if ((Vector2)player.position != lastPosition) Draw();
        marker.localScale = Vector3.one * (1 + .06f * Mathf.Sin(Time.unscaledTime * 4));
    }

    void Draw()
    {
        lastPosition = player.position;
        Vector2 here = (lastPosition - Origin) / WorldSize;
        float span = 1f / zoom;
        if (following) focus = here;
        Vector2 edge = Vector2.one * (span * .5f);
        focus = Vector2.Min(Vector2.one - edge, Vector2.Max(edge, focus));
        terrain.uvRect = new Rect(focus - edge, Vector2.one * span);
        marker.anchorMin = marker.anchorMax = (here - terrain.uvRect.min) * zoom;
        zoomIn.interactable = zoom < MaxZoom;
        zoomOut.interactable = zoom > 1;
        scaleText.text = zoom + "x";
        labels.SetActive(zoom == 1);
        location.text = Region(lastPosition);
    }

    static string Region(Vector2 p)
    {
        if (p.x > 12 && p.y < 10) return "Honeywick";
        if (p.x < -13) return p.y > 7 ? "Cocoa Grove" : "West Pasture";
        if (p.y > 21) return "Orchard";
        if (p.y > 5) return "North Trail";
        return p.x < 0 ? "Home" : "Farm";
    }
}
