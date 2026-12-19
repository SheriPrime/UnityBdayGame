using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SunriseNest
{
    public sealed class SunriseHud : MonoBehaviour
    {
        public TMP_Text clock,score,title,hint,prompt,caption;
        public Image bar,fade;
        readonly Color ink=new Color32(74,47,39,255);
        int lastTime=-1,lastCount=-1,lastProgress=-2;
        public void Round(int index)
        {
            lastCount=-1;
            lastProgress=-2;
            title.text="ROUND "+(index+1);
        }
        public void Draw(float time,float length,int count,int total,Mirror selected,string line,float opacity,bool playing,float exposure=0,PuzzleSupply supply=null)
        {
            int remaining=Mathf.Max(0,Mathf.CeilToInt(length-time));
            if(lastTime!=remaining){lastTime=remaining;clock.text=$"{remaining/60}:{remaining%60:00}";}
            if(lastCount!=count){lastCount=count;score.text=$"{count} / {total}";}
            bar.fillAmount=1-time/length;
            int progress=count==total?Mathf.FloorToInt(exposure*100):-1;
            if(supply!=null&&supply.Holding)progress=supply.Invalid?-3:-4;
            if(lastProgress!=progress)
            {
                lastProgress=progress;
                hint.text=progress==-3?"Choose a clear spot on the floor.":
                    progress==-4?"Aim for all eggs. E / Q turn. Drop or Enter to set.":
                    progress<0?"Drag or Tab to place. Light every egg at once!":$"All lit! Keep the light steady   {progress}%";
            }
            hint.transform.parent.gameObject.SetActive(playing);
            prompt.transform.parent.gameObject.SetActive(playing&&selected);
            if(selected) ((RectTransform)prompt.transform.parent).anchoredPosition=(Vector2)selected.transform.position*16+(selected.transform.position.x<0?new Vector2(-58,24):new Vector2(58,24));
            caption.transform.parent.gameObject.SetActive(line!=null);
            if(line!=null)caption.text=line;
            fade.color=new Color(ink.r,ink.g,ink.b,opacity);
        }
    }
}
