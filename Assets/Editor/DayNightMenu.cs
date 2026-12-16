using DayNight;
using UnityEditor;

public static class DayNightMenu
{
    const string Root = "Tools/Wissgame/Day-Night/";
    static void Jump(Phase p)
    {
        if (EditorApplication.isPlaying && !GameplayState.WorldInputBlocked)
        {
            WorldClock.Data.started = true;
            WorldClock.SetPhase(p);
        }
    }
    [MenuItem(Root+"Jump to Day")] static void Day() => Jump(Phase.Day);
    [MenuItem(Root+"Jump to Dusk")] static void Dusk() => Jump(Phase.Dusk);
    [MenuItem(Root+"Jump to Night")] static void Night() => Jump(Phase.Night);
    [MenuItem(Root+"Jump to Dawn")] static void Dawn() => Jump(Phase.Dawn);
    [MenuItem(Root+"Speed/Normal")] static void Normal() => WorldClock.Speed = 1;
    [MenuItem(Root+"Speed/10x")] static void Fast() => WorldClock.Speed = 10;
    [MenuItem(Root+"Speed/60x")] static void Faster() => WorldClock.Speed = 60;
}
