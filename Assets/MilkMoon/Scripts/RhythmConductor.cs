using UnityEngine;
namespace MilkMoon
{
    public class RhythmConductor:MonoBehaviour
    {
        public AudioSource[] layers;
        public AudioSource crickets,breeze;
        double start,pausedAt,frozen; bool scheduled,paused,preRoll;
        float offset;
        readonly float[] layerGains=new float[4];
        public double TransportTime=>paused?frozen:AudioSettings.dspTime-start;
        public double SongTime=>TransportTime-offset;
        public void Begin(SongPattern song,float delay)
        {
            Stop();offset=MilkMoonSettings.Offset/1000f;start=AudioSettings.dspTime+delay;
            for(int i=0;i<layers.Length;i++){layerGains[i]=i==0?1:0;layers[i].clip=song.layers[i];layers[i].loop=false;layers[i].volume=layerGains[i]*MilkMoonSettings.Music;layers[i].PlayScheduled(start);}
            scheduled=true;crickets.Play();breeze.Play();
        }
        public void Mix(int tier,float dt)
        {
            for(int i=0;i<layers.Length;i++){layerGains[i]=Mathf.MoveTowards(layerGains[i],i<=tier?1:0,dt/1.5f);layers[i].volume=layerGains[i]*MilkMoonSettings.Music;}
            float calm=tier==3?.7f:1;crickets.volume=.5f*MilkMoonSettings.Ambience*calm;breeze.volume=.3f*MilkMoonSettings.Ambience*calm;
        }
        public void Pause()
        {
            if(paused||!scheduled)return;frozen=TransportTime;pausedAt=AudioSettings.dspTime;preRoll=frozen<0;paused=true;
            foreach(var s in layers){if(preRoll)s.Stop();else s.Pause();}crickets.Pause();breeze.Pause();
        }
        public void Resume()
        {
            if(!paused)return;start+=AudioSettings.dspTime-pausedAt;
            foreach(var s in layers){if(preRoll)s.PlayScheduled(start);else s.UnPause();}crickets.UnPause();breeze.UnPause();paused=false;
        }
        public void Stop(){if(layers!=null)foreach(var s in layers)if(s!=null)s.Stop();if(crickets!=null)crickets.Stop();if(breeze!=null)breeze.Stop();scheduled=paused=false;}
        void OnDestroy()=>Stop();
    }
}
