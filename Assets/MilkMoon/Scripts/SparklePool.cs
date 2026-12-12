using UnityEngine;
namespace MilkMoon
{
    public class SparklePool:MonoBehaviour
    {
        public SpriteRenderer[] particles;
        float[] age;Vector3[] start,velocity;int cursor;
        void Awake(){age=new float[particles.Length];start=new Vector3[age.Length];velocity=new Vector3[age.Length];for(int i=0;i<age.Length;i++){age[i]=10;particles[i].enabled=false;}}
        public void Clear(){if(age==null)return;for(int i=0;i<age.Length;i++){age[i]=10;particles[i].enabled=false;}}
        public void Burst(Vector3 point,int count)
        {for(int k=0;k<count;k++){int i=cursor++%particles.Length;age[i]=0;start[i]=point;float angle=k*6.283185f/count;velocity[i]=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle))*(1.1f+k%3*.2f);particles[i].enabled=true;}}
        public void Tick(float dt)
        {for(int i=0;i<age.Length;i++){age[i]+=dt;bool live=age[i]<.7f;particles[i].enabled=live;if(live){particles[i].transform.position=start[i]+velocity[i]*age[i];particles[i].color=new Color(1,1,1,1-age[i]/.7f);}}}
    }
}
