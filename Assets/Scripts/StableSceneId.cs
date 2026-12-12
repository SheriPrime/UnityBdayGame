using UnityEngine;

// Serialized once by the setup tool; renaming a boundary does not invalidate saves.
public class StableSceneId : MonoBehaviour
{
    [SerializeField] private string id;
    public string Id => id;
#if UNITY_EDITOR
    public void EnsureId() { if (string.IsNullOrEmpty(id)) id = System.Guid.NewGuid().ToString("N"); }
#endif
}
