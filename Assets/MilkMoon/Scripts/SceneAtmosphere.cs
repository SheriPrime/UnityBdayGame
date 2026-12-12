using UnityEngine;
namespace MilkMoon
{
    public class SceneAtmosphere:MonoBehaviour
    {
        public MilkMoonAssets assets;
        public SpriteRenderer calmSky,moonGlow,farHill,nearHill,ripple;
        public SpriteRenderer[] stars,grass,ambient,ambientGlows;
        public CowController cow;
        Vector3[] origins;
        float visualTime,smoothed,rippleAge=10;
        public float SmoothedCalm=>smoothed;
        void Awake(){origins=new Vector3[ambient.Length];for(int i=0;i<ambient.Length;i++)origins[i]=ambient[i].transform.position;}
        public void ResetCalm(float calm){smoothed=calm;visualTime=0;rippleAge=10;}
        public void Tier()=>rippleAge=0;
        public void Tick(float calm,float dt,float finale=-1)
        {
            visualTime+=dt;rippleAge+=dt;smoothed=Mathf.Lerp(smoothed,calm,1-Mathf.Exp(-dt/1.5f));float c=smoothed/100;
            calmSky.color=new Color(1,1,1,c);moonGlow.color=new Color(1,1,1,.25f+.45f*c);moonGlow.transform.localScale=Vector3.one*Mathf.Lerp(.8f,1,c);
            farHill.color=Color.Lerp(new Color(.65f,.65f,.8f),Color.white,c);nearHill.color=Color.Lerp(new Color(.6f,.7f,.7f),Color.white,c);
            int starCount=Mathf.RoundToInt(14+26*c),flyCount=Mathf.RoundToInt(8+8*c);
            for(int i=0;i<stars.Length;i++){stars[i].enabled=i<starCount;stars[i].sprite=assets.stars[Mathf.FloorToInt(visualTime*(.6f+.2f*c)+i*.71f)%3];}
            for(int i=0;i<grass.Length;i++){int frame=Mathf.FloorToInt(visualTime*Mathf.Lerp(.4f,.8f,c)*3+i*.43f)%3;grass[i].sprite=assets.grass[frame*6+i%6];}
            for(int i=0;i<ambient.Length;i++)
            {
                var f=ambient[i];f.enabled=finale>=0||i<flyCount;
                if(i<ambientGlows.Length){ambientGlows[i].enabled=f.enabled;ambientGlows[i].color=new Color(1,1,1,MilkMoonSettings.ReduceGlow?.2f:.25f+.05f*Mathf.Sin(visualTime*2+i));}
                if(finale>=0)
                {
                    float t=Mathf.Clamp01(finale/4);float angle=i*Mathf.PI*2/ambient.Length+finale*.8f;Vector3 moon=new Vector3(9.375f,5);
                    Vector3 spiral=moon+new Vector3(Mathf.Cos(angle),Mathf.Sin(angle))*(2.8f-1.6f*t);
                    f.transform.position=Vector3.Lerp(origins[i],spiral,Mathf.SmoothStep(0,1,t));
                }
                else f.transform.position=origins[i]+new Vector3(Mathf.Sin(visualTime*.35f+i)*.7f,Mathf.Sin(visualTime*.47f+i*1.7f)*.4f);
                var frames=finale>=0?assets.fireflyBig:assets.firefly;
                f.sprite=frames[MilkMoonSettings.ReduceGlow?0:Mathf.FloorToInt(visualTime*2+i)%4];
            }
            ripple.enabled=rippleAge<1.5f&&!MilkMoonSettings.ReduceGlow;
            if(ripple.enabled){ripple.transform.localScale=Vector3.one*(1+rippleAge*8);ripple.color=new Color(1,1,1,.12f*(1-rippleAge/1.5f));}
            if(finale>=0)cow.Finale(finale);else cow.SetCalm(smoothed,dt);
        }
    }
}
