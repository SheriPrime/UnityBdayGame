using UnityEngine;
using UnityEngine.SceneManagement;
namespace DayNight
{
    [DefaultExecutionOrder(-80)]
    public sealed class ClockTicker : MonoBehaviour
    {
        void Update()
        {
            if (!WorldClock.CanTick(SceneManager.GetActiveScene().name)) return;
            float dt = Time.deltaTime;
#if UNITY_EDITOR
            dt *= WorldClock.Speed;
#endif
            WorldClock.Tick(dt);
        }
    }
}
