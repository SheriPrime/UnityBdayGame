using System;
using System.Collections.Generic;
using UnityEngine;

namespace MilkMoon
{
    public enum Direction { Up, Down, Left, Right }
    public enum SpawnEdge { Top, Left, Right, Bottom, Moon }
    public enum Grade { Perfect, Good, Miss }
    [Serializable] public struct NoteEvent
    {
        public float hitTime, holdSeconds, curveBend;
        public Direction dir;
        public SpawnEdge spawnEdge;
    }
    [Serializable] public struct ApproachPoint { public float time, seconds; public ApproachPoint(float t,float s) { time=t; seconds=s; } }
    [CreateAssetMenu(menuName="Milk Moon/Song pattern")]
    public class SongPattern : ScriptableObject
    {
        public string songId="milk-moon-lullaby", displayName="A little lullaby";
        public float bpm=72, durationSeconds=80, leadInSeconds=1, approachSeconds=1.6f, finaleStartSeconds=72, tutorialEndSeconds=15;
        public int beatsPerBar=4, seed=42;
        public AudioClip[] layers=new AudioClip[4];
        public List<NoteEvent> notes=new List<NoteEvent>();
        public ApproachPoint[] approachRamp={new ApproachPoint(0,1.8f),new ApproachPoint(15,1.8f),new ApproachPoint(19,1.6f),new ApproachPoint(50,1.6f),new ApproachPoint(54,1.4f),new ApproachPoint(68,1.4f),new ApproachPoint(72,1.8f)};
        public float Approach(float t)
        {
            if(approachRamp==null || approachRamp.Length==0) return approachSeconds;
            for(int i=1;i<approachRamp.Length;i++) if(t<approachRamp[i].time)
                return Mathf.Lerp(approachRamp[i-1].seconds,approachRamp[i].seconds,Mathf.InverseLerp(approachRamp[i-1].time,approachRamp[i].time,t));
            return approachRamp[approachRamp.Length-1].seconds;
        }
        [ContextMenu("Generate demo pattern")]
        public void GenerateDemoPattern()
        {
            notes.Clear(); var random=new System.Random(seed); double eighth=60.0/bpm/2;
            var lastEnd=new float[]{-10,-10,-10,-10};
            for(int i=0;i<70;i++)
            {
                int tick=i<8 ? 4*(i+1) : i<40 ? 36+(int)Math.Round((i-8)*82.0/31) : i<62 ? 120+(int)Math.Round((i-40)*50.0/21) : 174+(i-62)*2;
                float hit=(float)(tick*eighth); bool hold=i==11||i==15||i==23||i==29||i==41||i==54;
                int dir=i<8?0:(i+1)%4;
                for(int j=0;j<4 && hit-lastEnd[dir]<.5f;j++) dir=(dir+1)%4;
                float length=hold?(float)(2*eighth):0;
                lastEnd[dir]=hit+length;
                notes.Add(new NoteEvent {hitTime=hit,holdSeconds=length,dir=(Direction)dir,curveBend=(float)(random.NextDouble()*1.6-.8),spawnEdge=dir==0?(i%3==0?SpawnEdge.Moon:SpawnEdge.Top):dir==1?SpawnEdge.Bottom:dir==2?SpawnEdge.Left:SpawnEdge.Right});
            }
        }
        public string Validate(bool audio=true)
        {
            if(!float.IsFinite(bpm)||bpm<=0||!float.IsFinite(durationSeconds)||durationSeconds<=0||!float.IsFinite(leadInSeconds)||leadInSeconds<=0) return "Song clock settings are invalid.";
            if(notes==null||notes.Count==0) return "The song has no notes.";
            if(audio && (layers==null||layers.Length!=4)) return "Four music layers are required.";
            if(audio) foreach(var layer in layers) if(layer==null||Math.Abs(layer.length-durationSeconds)>.03) return "A music layer has the wrong duration.";
            float[] last={-10,-10,-10,-10}; float previous=-1;
            for(int i=0;i<notes.Count;i++)
            {
                var n=notes[i]; int d=(int)n.dir;
                if(d<0||d>3||!float.IsFinite(n.hitTime)||!float.IsFinite(n.holdSeconds)||!float.IsFinite(n.curveBend)||n.hitTime<0||n.hitTime<previous||n.holdSeconds<0||Math.Abs(n.curveBend)>1||n.hitTime+n.holdSeconds+.375f>durationSeconds||Approach(n.hitTime)<=0) return "A note is outside the song's timing bounds.";
                if(n.hitTime-last[d]<.499f) return "Two notes need the same key too closely.";
                last[d]=n.hitTime+n.holdSeconds;previous=n.hitTime;
                int pressed=0,visible=0;
                for(int j=0;j<notes.Count;j++)
                {
                    var other=notes[j];
                    if(other.hitTime<=n.hitTime && other.hitTime+other.holdSeconds>=n.hitTime) pressed++;
                    float spawn=n.hitTime-Approach(n.hitTime);
                    if(other.hitTime-Approach(other.hitTime)<=spawn && other.hitTime+other.holdSeconds>=spawn) visible++;
                }
                if(pressed>2||visible>3) return "The song asks for too many overlapping fireflies.";
            }
            return null;
        }
    }
}
