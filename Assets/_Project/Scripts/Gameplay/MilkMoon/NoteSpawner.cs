using UnityEngine;
namespace MilkMoon
{
    public class NoteSpawner:MonoBehaviour
    {
        public Firefly[] pool;
        public MilkMoonAssets assets;
        public NoteSpot[] spots;
        int next;
        public void ResetPool(){next=0;foreach(var f in pool){f.Index=-1;f.gameObject.SetActive(false);}}
        public void Tick(HitJudge judge,double now)
        {
            while(next<judge.Song.notes.Count && now>=judge.Song.notes[next].hitTime-judge.Song.Approach(judge.Song.notes[next].hitTime))
            {
                if(judge.Status[next]==2 || judge.Status[next]==3 && now-judge.ResolvedAt[next]>=1){next++;continue;}
                Firefly available=null;foreach(var f in pool)if(f.Index<0){available=f;break;}
                if(available==null)throw new System.InvalidOperationException("Milk Moon firefly pool exhausted; validate the chart.");
                available.Index=next++;available.gameObject.SetActive(true);
            }
            foreach(var f in pool)
            {
                int i=f.Index;if(i<0)continue;byte status=judge.Status[i];
                if(status==2 || status==3&&now-judge.ResolvedAt[i]>=1){f.Index=-1;f.gameObject.SetActive(false);continue;}
                var n=judge.Song.notes[i];f.Render(n,status,judge.ResolvedAt[i],now,spots[(int)n.dir].transform.position,judge.Song.Approach(n.hitTime),assets,judge.TapOnly);
            }
        }
    }
}
