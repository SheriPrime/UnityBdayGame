using UnityEngine;
namespace MilkMoon
{
    public class CowController:MonoBehaviour
    {
        public Animator animator;
        int state=-1;
        int pending=-1;
        float transition;
        static readonly int Restless=Animator.StringToHash("Restless"),Settled=Animator.StringToHash("Settled"),Sleepy=Animator.StringToHash("Sleepy"),Sigh=Animator.StringToHash("Sigh"),Lie=Animator.StringToHash("Lie");
        public void SetCalm(float calm,float dt=0)
        {
            int next=calm<34?0:calm<=66?1:2;
            if(next==state){pending=-1;transition=0;return;}
            if(next!=pending){pending=next;transition=0;}
            transition+=dt;
            // Finish half a second of the current discrete pose before settling into the next.
            if(state>=0&&state<3&&transition<.5f)return;
            state=next;pending=-1;animator.Play(next==0?Restless:next==1?Settled:Sleepy);
        }
        public void Finale(float t){int next=t<2?3:4;if(next==state)return;state=next;animator.Play(next==3?Sigh:Lie);}
        public void Pause(bool value)=>animator.speed=value?0:1;
    }
}
