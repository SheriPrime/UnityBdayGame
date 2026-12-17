using UnityEngine;
namespace MilkMoon
{
    public class Firefly:MonoBehaviour
    {
        public SpriteRenderer body,glow,arrow;
        public LineRenderer trail;
        public int Index=-1;
        public static Vector3 Spawn(SpawnEdge edge)=>edge==SpawnEdge.Top?new Vector3(0,10):edge==SpawnEdge.Bottom?new Vector3(0,-10):edge==SpawnEdge.Left?new Vector3(-17,2):edge==SpawnEdge.Right?new Vector3(17,3):new Vector3(9.375f,5);
        public static Vector3 Position(NoteEvent n,Vector3 ring,float approach,double now)
        {
            Vector3 s=Spawn(n.spawnEdge),delta=ring-s;
            Vector3 c=(s+ring)*.5f+new Vector3(-delta.y,delta.x).normalized*n.curveBend*3;
            float raw=(float)((now-n.hitTime+approach)/approach);
            if(raw>=1)return ring+Vector3.ClampMagnitude(2*(ring-c)/approach,4)*(float)(now-n.hitTime);
            float t=Mathf.Clamp01(raw);Vector3 p=(1-t)*(1-t)*s+2*(1-t)*t*c+t*t*ring;
            return p+new Vector3(-delta.y,delta.x).normalized*(.15f*Mathf.Sin((float)(2*Mathf.PI*1.2*(now-n.hitTime)))*Mathf.Sin(Mathf.PI*t));
        }
        public void Render(NoteEvent n,byte status,double resolved,double now,Vector3 ring,float approach,MilkMoonAssets a,bool tapOnly)
        {
            float alpha=status==3?Mathf.Clamp01(1-(float)(now-resolved)):1;
            transform.position=status==1?ring:Position(n,ring,approach,now);
            body.sprite=(n.hitTime>=a.song.finaleStartSeconds?a.fireflyBig:a.firefly)[MilkMoonSettings.ReduceGlow?0:(Mathf.FloorToInt((float)now*3)%4+4)%4];
            body.color=new Color(1,1,1,alpha);arrow.sprite=a.arrows[(int)n.dir];arrow.color=new Color(1,1,1,alpha*.7f);
            glow.color=new Color(1,1,1,alpha*(MilkMoonSettings.ReduceGlow?.2f:.28f+.08f*Mathf.Sin((float)now*3)));
            trail.enabled=n.holdSeconds>0&&!tapOnly&&status!=3;
            if(trail.enabled)
            {
                trail.startColor=new Color(1,.95f,.63f,.7f);trail.endColor=new Color(1,.95f,.63f,.15f);
                for(int i=0;i<12;i++)
                {
                    double time=now-i/11.0*Mathf.Max(0,n.hitTime+n.holdSeconds-(float)now);
                    trail.SetPosition(i,Position(n,ring,approach,time));
                }
            }
        }
    }
}
