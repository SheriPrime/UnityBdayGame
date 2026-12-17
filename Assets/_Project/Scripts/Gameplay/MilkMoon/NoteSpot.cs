using UnityEngine;
namespace MilkMoon
{
    public class NoteSpot:MonoBehaviour
    {
        public Direction direction;
        public SpriteRenderer ring,flare,rippleA,rippleB;
        public Sprite[] rippleFrames;
        float age=10,lastPulse=-10;
        Grade grade;
        public void ResetPulse(){age=10;lastPulse=-10;flare.enabled=rippleA.enabled=rippleB.enabled=false;}
        public void Hit(Grade g,float visualTime)
        {grade=g;if(g==Grade.Miss||visualTime-lastPulse<.334f)return;lastPulse=visualTime;age=0;}
        public void Tick(float dt)
        {
            age+=dt;bool on=age<.6f&&grade!=Grade.Miss&&!MilkMoonSettings.ReduceGlow;
            flare.enabled=rippleA.enabled=on;rippleB.enabled=on&&grade==Grade.Perfect;
            if(!on)return;
            float t=age/.6f;flare.color=new Color(1,1,1,(1-t)*.55f);
            int max=direction==Direction.Down?14:24;
            rippleA.sprite=rippleFrames[Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(6,direction==Direction.Down?10:15,t)),0,24)];
            rippleB.sprite=rippleFrames[Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(6,max,t)),0,24)];
            rippleA.color=rippleB.color=new Color(1,1,1,(1-t)*.5f);
        }
    }
}
