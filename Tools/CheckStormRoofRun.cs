using System;
using UnityEngine;
using UnityEditor;
using System.Linq;

namespace StormRoofRun
{
    public static class CheckStormRoofRun
    {
        static void Check(bool valid,string reason){if(!valid)throw new Exception(reason);}
        public static string Main()
        {
            var course=new RoofCourse();
            var repeat=new RoofCourse();
            var rules=new RunRules();
            const int runs=4096;
            int repairs=0,eligible=0,combos=0;
            double seconds=0,attempts=0;
            var sample=new RoofEvent();
            for(int n=2;n<=4;n++)
            for(int j=0;j<Math.Pow(3,n);j++)
            {
                sample.count=n;
                for(int k=0,num=j;k<n;k++,num/=3)sample.required[k]=2+num%3;
                foreach(bool longer in new[]{false,true})
                {
                    float w=sample.Window(longer);
                    Check(RoofCourse.Length(w)-8>13*(w*.2f+.25f*.4f+.3f*.4f),"Time margin");
                    combos++;
                }
            }
            for(int seed=0;seed<runs;seed++)
            {
                course.Generate(seed);repeat.Generate(seed);
                eligible+=course.eligible;
                float last=-10;
                for(int i=0;i<course.count;i++)
                {
                    var e=course.events[i];var copy=repeat.events[i];
                    Check(e.type==copy.type&&e.start==copy.start&&e.lane==copy.lane&&e.Window(true)==copy.Window(true),"Reproduction");
                    Check(e.start-last>=6,"No safe stretch");
                    last=e.End;
                    if(e.type==Hazard.Gap)Check(e.length<=.8f*9*.55f,"Gap length");
                    if(e.type==Hazard.Repair)
                    {
                        repairs++;
                        Check(e.start>=RoofCourse.Tutorial&&e.length>=e.Window(true)*2.6f+5.99f,"Repair zone");
                    }
                    else Check(Math.Abs(e.lane)<=1,"Lane");
                }
                // Model a player who dodges 90%, jumps 95%, and misses one nail on 10% of roofs.
                var rng=new System.Random(seed+3000);
                float points=0,z=0,t=0;
                int index=0;
                while(t<rules.limit&&points<rules.target)
                {
                    float dz=.05f*RoofCourse.Speed(t);
                    z+=dz;t+=.05f;points+=dz*rules.distanceRate/9;
                    if(z<course.events[index].start)continue;
                    var e=course.events[index++];
                    if(e.type==Hazard.Repair)
                    {
                        attempts++;
                        bool full=rng.NextDouble()<.9;
                        float duration=e.Window(false)*(full?.72f:1);
                        t+=duration*.8f;
                        points+=e.count*rules.nail+(full?rules.roof:-rules.miss-rules.nail);
                    }
                    else if(e.type==Hazard.Gap)points+=rng.NextDouble()<.95?rules.hop:-rules.fall;
                    else if(rng.NextDouble()<.1)points-=rules.bump;
                    points=Mathf.Max(0,points);
                }
                seconds+=t;
            }
            var data=new StormSave();
            Check(data.pending==0&&data.Complete("1",true,9,10)==7&&data.Complete("1",true,9,10)==0&&
                data.Complete("2",true,8,10)==5&&data.Complete("3",false,4,4)==2,"Reward tiers");
            Check(SaveFileStore.TryDeserialize("{\"version\":3,\"inventoryItems\":[]}",out var old)&&old.storm!=null&&old.storm.pending==0,"Old save");
            foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/StormRoofRun/Art","Assets/_Project/Art/Sprites/StormRoofRun"}))
            {
                var path=AssetDatabase.GUIDToAssetPath(guid);
                var tex=(TextureImporter)AssetImporter.GetAtPath(path);
                Check(tex.filterMode==FilterMode.Point&&tex.spritePixelsPerUnit==16&&!tex.mipmapEnabled&&tex.textureCompression==TextureImporterCompression.Uncompressed,path);
            }
            return $"{runs} layouts, {combos} windows, damage {100f*repairs/eligible:F1}%, mean {seconds/runs:F1}s and {attempts/runs:F2} repair roofs";
        }
    }
}
