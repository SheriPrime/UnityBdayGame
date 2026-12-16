using System.Collections;
using UnityEngine;
using MilkMoon;

namespace DayNight
{
    public class RestInteractable : MonoBehaviour, IInteractable
    {
        public ModalPanel panel;
        public LevelLoader fade;
        public AudioSource chime;
        public string GetInteractPrompt() => "E  Rest";
        public void Interact()
        {
            if (GameplayState.WorldInputBlocked || !WorldClock.Data.started) return;
            panel.Show("A LITTLE REST", "When would you like to wake up?", 2, panel.Close);
            panel.Row(0, WorldClock.IsNight ? "Rest until morning" : "Rest until night", Rest);
            panel.Row(1, "Never mind", panel.Close);
        }
        public void Rest()
        {
            if (!panel.IsOpen || GameplayState.Transitioning) return;
            StartCoroutine(Wake());
        }
        IEnumerator Wake()
        {
            GameplayState.Transitioning = true;
            panel.Close();
            chime.volume = .45f * MilkMoonSettings.Sfx;
            chime.Play();
            fade.transition.SetTrigger("Start");
            yield return new WaitForSecondsRealtime(fade.transitionTime);
            WorldClock.SetPhase(WorldClock.IsNight ? Phase.Day : Phase.Night);
            SaveController.SaveBeforeTravel();
            fade.transition.Play("crossFade_end",0,0);
            yield return new WaitForSecondsRealtime(fade.transitionTime);
            GameplayState.Transitioning = false;
        }
    }
}
