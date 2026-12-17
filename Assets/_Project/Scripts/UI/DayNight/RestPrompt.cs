using UnityEngine;
using TMPro;
namespace DayNight
{
    public class RestPrompt : MonoBehaviour
    {
        public PlayerInteraction player;
        public Camera view;
        public TMP_Text label;
        void LateUpdate()
        {
            var target = player.Selected;
            label.enabled = !GameplayState.WorldInputBlocked && (target is RestInteractable ||
                (target is MilkMoon.CowInteractable cow && cow.isActiveAndEnabled && WorldClock.Used));
            if (!label.enabled) return;
            label.text = target is RestInteractable ? "Rest" : "She is dreaming";
            var pos = view.WorldToScreenPoint(player.transform.position);
            label.rectTransform.position = pos + Vector3.down * 20 * label.canvas.scaleFactor;
        }
    }
}
