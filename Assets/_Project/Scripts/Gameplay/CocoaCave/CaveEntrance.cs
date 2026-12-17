using UnityEngine;
using static CocoaCave.CocoaCaveSession;

namespace CocoaCave
{
    public class CaveEntrance : MonoBehaviour, IInteractable
    {
        public ForagerInteractable forager;
        public LevelLoader loader;
        public string GetInteractPrompt() => Data.quest == ForagerCocoaQuest.NotStarted ? "E  Lantern" : "E  Enter";
        public void Interact()
        {
            if (GameplayState.WorldInputBlocked) return;
            var panel = forager.panel;
            if (Data.quest == ForagerCocoaQuest.NotStarted)
            {
                panel.Show("A LITTLE LANTERN", "The forager left his lantern here. Perhaps he'd like some company.", 1, panel.Close);
                panel.Row(0,"Back",panel.Close);
                return;
            }
            if (Data.hesitated) { Enter(loader); return; }
            forager.face.flipX = true;
            panel.portrait.rectTransform.localScale = new Vector3(-1,1,1);
            panel.Show("THE FORAGER", "Oh... just a moment. My paws are trembling again.", 1, Cancel, true);
            panel.Row(0,"Take a breath", () => {
                panel.portrait.rectTransform.localScale = Vector3.one;
                panel.Show("THE FORAGER", "This is as far as I can go. Take my fireflies. They'll keep you company.", 1, Cancel, true);
                panel.Row(0,"Go inside", () => { Cancel(); Data.hesitated = true; Enter(loader); });
            });
        }
        void Cancel()
        {
            forager.face.flipX = false;
            forager.panel.portrait.rectTransform.localScale = Vector3.one;
            forager.panel.Close();
        }
    }
}
