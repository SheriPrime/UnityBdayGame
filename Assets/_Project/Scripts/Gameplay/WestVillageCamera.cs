using Unity.Cinemachine;
using UnityEngine;

// The western crossings share enough camera space to switch rooms without
// moving the player. The original northern exits still own their transitions.
[RequireComponent(typeof(CinemachineConfiner2D), typeof(CinemachineCamera))]
public class WestVillageCamera : MonoBehaviour
{
    public PolygonCollider2D village;
    public PolygonCollider2D pasture;
    public PolygonCollider2D grove;
    public PolygonCollider2D honeywick;
    float originalSize;
    public float bridgeMidpointX;
    public float passageMidpointY;

    CinemachineConfiner2D confiner;
    CinemachineCamera trackingCamera;

    void Awake()
    {
        confiner = GetComponent<CinemachineConfiner2D>();
        trackingCamera = GetComponent<CinemachineCamera>();
        originalSize = trackingCamera.Lens.OrthographicSize;
    }

    void Update()
    {
        var current = confiner.BoundingShape2D;
        if (honeywick && trackingCamera.Follow != null)
        {
            var pos = trackingCamera.Follow.position;
            bool east = pos.x >= 6f && (pos.x >= 9f || pos.y < 5f) && pos.y < 9f;
            // The bounds overlap the farm so both shores stay visible on the bridge.
            trackingCamera.Lens.OrthographicSize = Mathf.Lerp(originalSize, 4.75f,
                east ? Mathf.InverseLerp(7, 15, pos.x) : 0);
            if (east)
            {
                if (current != honeywick) confiner.BoundingShape2D = honeywick;
                return;
            }
            if (current == honeywick) confiner.BoundingShape2D = current = village;
        }
        if (current != village && current != pasture && current != grove) return;
        if (trackingCamera.Follow == null) return;

        // Resolve from position so older saves using the shared village ID
        // also get the right camera when restored in either western room.
        Vector3 position = trackingCamera.Follow.position;
        var next = position.x >= bridgeMidpointX ? village
            : position.y >= passageMidpointY ? grove : pasture;
        if (current != next) confiner.BoundingShape2D = next;
    }
}
