using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace MilkMoon
{
    public class HudController:MonoBehaviour
    {
        public TMP_Text percent,combo,tierCaption,hint,intro,status;
        public TMP_Text[] keys,hitText;
        public UnityEngine.UI.Image calmFill,bucket,bucketGlow;
        public MilkMoonAssets assets;
        public RectTransform[] hitRoots;
        float shown,visualTime;
        int lastPercent=-1,lastCombo=-1,hitCursor;
        readonly float[] hitAge={10,10,10,10};
        readonly Vector2[] hitStart=new Vector2[4];
        static readonly string[] tiers={"A little lullaby","She is settling down","Her eyes are getting heavy","Almost asleep"};
        public void ResetCalm(float c){shown=c;lastPercent=lastCombo=-1;visualTime=0;for(int i=0;i<4;i++){hitAge[i]=10;hitText[i].enabled=false;}}
        public void Hit(Judgement j,Vector3 position)
        {
            int i=hitCursor++%4;hitAge[i]=0;hitText[i].enabled=true;
            hitText[i].text=j.grade==Grade.Perfect?"Perfect!":j.grade==Grade.Good?"Good":"Almost";
            hitText[i].color=j.grade==Grade.Perfect?new Color32(242,193,78,255):j.grade==Grade.Good?new Color32(255,248,238,255):new Color32(249,227,180,150);
            hitStart[i]=new Vector2(position.x*16,position.y*16+24);hitRoots[i].anchoredPosition=hitStart[i];
        }
        public void Tick(HitJudge judge,double songTime,float dt,bool isIntro,float finale=-1)
        {
            visualTime+=dt;shown=Mathf.Lerp(shown,judge.Calm.Value,1-Mathf.Exp(-dt/.3f));calmFill.fillAmount=shown/100;
            int value=Mathf.RoundToInt(shown);if(value!=lastPercent){percent.SetText("{0}%",value);lastPercent=value;}
            if(lastCombo!=judge.Combo.Combo){combo.SetText("x{0}",judge.Combo.Combo);lastCombo=judge.Combo.Combo;}
            tierCaption.text=tiers[judge.Calm.Tier];intro.enabled=isIntro;intro.text="Hum her a lullaby.";
            float hints=Mathf.Clamp01(21-(float)songTime);hint.alpha=hints;foreach(var key in keys)key.alpha=hints;
            float fill=finale>=0?judge.Calm.Value*Mathf.Clamp01(finale/3):shown;bucket.sprite=assets.buckets[Mathf.Clamp(Mathf.RoundToInt(fill/20),0,5)];
            bucketGlow.color=new Color(1,1,1,MilkMoonSettings.ReduceGlow?.1f:.1f+fill/100*.25f);
            for(int i=0;i<4;i++){hitAge[i]+=dt;hitText[i].enabled=hitAge[i]<.7f;if(hitText[i].enabled){hitRoots[i].anchoredPosition=hitStart[i]+Vector2.up*(12*hitAge[i]/.7f);hitText[i].alpha=1-hitAge[i]/.7f;}}
        }
    }
}
