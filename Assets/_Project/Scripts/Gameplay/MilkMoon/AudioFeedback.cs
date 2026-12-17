using UnityEngine;
namespace MilkMoon
{
    public class AudioFeedback:MonoBehaviour
    {
        public MilkMoonAssets assets;
        public AudioSource[] voices;
        public AudioSource holdSource;
        int cursor;
        float[] gains;
        void Awake()=>gains=new float[voices.Length];
        void LateUpdate(){for(int i=0;i<voices.Length;i++)voices[i].volume=gains[i]*MilkMoonSettings.Sfx;holdSource.volume=.22f*MilkMoonSettings.Sfx;}
        public void Play(AudioClip clip,float gain=1,float pitch=1)
        {if(clip==null||voices.Length==0)return;int index=cursor++%voices.Length;gains[index]=gain;var s=voices[index];s.Stop();s.clip=clip;s.pitch=pitch;s.volume=MilkMoonSettings.Sfx*gain;s.Play();}
        public void Judge(Judgement j)
        { Play(j.grade==Grade.Miss?assets.miss:j.grade==Grade.Perfect?assets.notesPerfect[(int)j.direction]:assets.notesGood[(int)j.direction],j.grade==Grade.Miss?.22f:j.tail?.4f:.85f,1+(j.index%3-1)*.008f); }
        public void Hold(bool active)
        {holdSource.volume=.22f*MilkMoonSettings.Sfx;if(active&&!holdSource.isPlaying)holdSource.Play();else if(!active&&holdSource.isPlaying)holdSource.Stop();}
        public void Pause(){foreach(var s in voices)s.Pause();holdSource.Pause();}
        public void Resume(){foreach(var s in voices)s.UnPause();holdSource.UnPause();}
        public void Stop(){foreach(var s in voices)s.Stop();holdSource.Stop();}
    }
}
