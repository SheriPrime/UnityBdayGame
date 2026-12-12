using UnityEngine;

public static class GameplayState
{
    public static bool ModalOpen { get; set; }
    public static bool MenuOpen { get; set; }
    public static bool Transitioning { get; set; }
    public static bool WorldInputBlocked => ModalOpen || MenuOpen || Transitioning || NPC.Active != null;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() { ModalOpen = false; MenuOpen = false; Transitioning = false; }
}
