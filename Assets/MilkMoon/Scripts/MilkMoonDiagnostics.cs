#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MilkMoon
{
    // Opt-in development-player acceptance runner. Launch with an isolated XDG_CONFIG_HOME
    // and --milkmoon-verify; ordinary players never instantiate this component.
    public class MilkMoonDiagnostics : MonoBehaviour
    {
        [Serializable] public class Profile
        {
            public string name;
            public int frames,allocatedFrames;
            public double cpuP95Ms,gpuP95Ms,frameP95Ms;
            public long gcBytes,maxGcBytes;
            public long gameplayGcBytes,maxGameplayGcBytes;
            public int gameplayAllocatedFrames;
            public double worstFrameMs;
            public bool cpuTimingAvailable,gpuTimingAvailable;
        }
        [Serializable] public class Report
        {
            public string unity,os,cpu,gpu,savePath;
            public int memoryMb,width,height,heads,combo,milk,moonMilk;
            public int perfectHeads,goodHeads,missedHeads;
            public float[] missedHeadTimes=new float[70];
            public float calm;
            public double maxLayerSkewMs;
            public bool returnedToVillage,developmentBuild;
            public Profile song,stress;
        }
        readonly FrameTiming[] timing=new FrameTiming[1];
        readonly List<double> cpus=new List<double>(200000),gpus=new List<double>(200000),frames=new List<double>(200000);
        ProfilerRecorder gc;
        Profile current;
        MilkMoonGameManager manager;
        Report report;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(!Debug.isDebugBuild||Array.IndexOf(Environment.GetCommandLineArgs(),"--milkmoon-verify")<0)return;
            var go=new GameObject("Milk Moon acceptance runner");DontDestroyOnLoad(go);go.AddComponent<MilkMoonDiagnostics>();
        }
        int PerfectTrace(double time)
        {
            int held=0;
            foreach(var note in manager.assets.song.notes)
                if(time>=note.hitTime-.025&&time<=note.hitTime+Math.Max(.06,note.holdSeconds+.04))held|=1<<(int)note.dir;
            return held;
        }
        void BeginProfile(string name)
        {
            cpus.Clear();gpus.Clear();frames.Clear();current=new Profile{name=name};
            gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1);
        }
        void Sample(long stressBytes=-1)
        {
            FrameTimingManager.CaptureFrameTimings();
            if(FrameTimingManager.GetLatestTimings(1,timing)>0)
            {
                if(timing[0].cpuFrameTime>0)cpus.Add(timing[0].cpuFrameTime);
                if(timing[0].gpuFrameTime>0)gpus.Add(timing[0].gpuFrameTime);
            }
            frames.Add(Time.unscaledDeltaTime*1000d);current.frames++;
            current.worstFrameMs=Math.Max(current.worstFrameMs,Time.unscaledDeltaTime*1000d);
            long bytes=gc.Valid?gc.LastValue:0;current.gcBytes+=bytes;current.maxGcBytes=Math.Max(bytes,current.maxGcBytes);if(bytes>0)current.allocatedFrames++;
            long gameBytes=stressBytes>=0?stressBytes:manager.LastTickAllocatedBytes;
            current.gameplayGcBytes+=gameBytes;current.maxGameplayGcBytes=Math.Max(gameBytes,current.maxGameplayGcBytes);if(gameBytes>0)current.gameplayAllocatedFrames++;
        }
        static double P95(List<double> values){if(values.Count==0)return 0;values.Sort();return values[Math.Min(values.Count-1,(int)(values.Count*.95))];}
        Profile FinishProfile()
        {
            gc.Dispose();current.cpuTimingAvailable=cpus.Count>0;current.gpuTimingAvailable=gpus.Count>0;
            current.cpuP95Ms=P95(cpus);current.gpuP95Ms=P95(gpus);current.frameP95Ms=P95(frames);return current;
        }
        IEnumerator Start()
        {
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Application.runInBackground=true;
            report=new Report{unity=Application.unityVersion,os=SystemInfo.operatingSystem,cpu=SystemInfo.processorType,gpu=SystemInfo.graphicsDeviceName,memoryMb=SystemInfo.systemMemorySize,savePath=GameSession.SavePath,developmentBuild=Debug.isDebugBuild};
            SceneManager.LoadScene("MilkMoon");
            while((manager=FindAnyObjectByType<MilkMoonGameManager>())==null||manager.Judge==null)yield return null;
            manager.InputTrace=PerfectTrace;manager.Resume();
            double warmup=Time.realtimeSinceStartupAsDouble+10;
            while(Time.realtimeSinceStartupAsDouble<warmup){manager.Resume();yield return null;}
            manager.Retry();
            manager.Judge.Judged+=j=>{if(j.tail)return;if(j.grade==Grade.Perfect)report.perfectHeads++;else if(j.grade==Grade.Good)report.goodHeads++;else report.missedHeadTimes[report.missedHeads++]=manager.assets.song.notes[j.index].hitTime;};
            while(manager.State!=MoonState.Playing){manager.Resume();yield return null;}
            BeginProfile("80-second song after 10-second warmup");
            while(manager.State==MoonState.Playing||manager.State==MoonState.Resolving||manager.State==MoonState.Paused)
            {
                manager.Resume();Sample();
                int beforeSample=manager.conductor.layers[0].timeSamples,min=int.MaxValue,max=0;
                foreach(var source in manager.conductor.layers){min=Math.Min(min,source.timeSamples);max=Math.Max(max,source.timeSamples);}
                if(manager.conductor.layers[0].timeSamples==beforeSample)report.maxLayerSkewMs=Math.Max(report.maxLayerSkewMs,(max-min)/48d);
                yield return null;
            }
            report.song=FinishProfile();report.heads=manager.Judge.ResolvedHeads;report.combo=manager.Judge.Combo.MaxCombo;
            report.calm=manager.Run.finalCalm;report.milk=manager.Run.milkEarned;report.moonMilk=manager.Run.moonMilk;
            while(manager.State!=MoonState.Result){manager.Resume();yield return null;}
            manager.panel.Close();manager.enabled=false;manager.atmosphere.ResetCalm(100);
            manager.hud.status.text="MILK MOON";
            var notes=new NoteEvent[24];
            for(int i=0;i<24;i++){notes[i]=new NoteEvent{dir=(Direction)(i%4),spawnEdge=(SpawnEdge)(i%5),holdSeconds=1.5f,curveBend=(i%3-1)*.5f};manager.spawner.pool[i].gameObject.SetActive(true);}
            float burst=0;
            double stressEnd=Time.realtimeSinceStartupAsDouble+32;
            bool measuring=false;
            while(Time.realtimeSinceStartupAsDouble<stressEnd)
            {
                long before=GC.GetAllocatedBytesForCurrentThread();
                float dt=Time.unscaledDeltaTime;double now=Time.realtimeSinceStartupAsDouble;burst-=dt;
                if(burst<=0)
                {
                    burst=.35f;manager.sparkles.Burst(Vector3.zero,80);
                    for(int i=0;i<4;i++){manager.hud.Hit(new Judgement{direction=(Direction)i,grade=Grade.Perfect},manager.spawner.spots[i].transform.position);manager.spawner.spots[i].Hit(Grade.Perfect,(float)now);}
                }
                for(int i=0;i<24;i++){notes[i].hitTime=(float)now+.2f+i%6*.2f;manager.spawner.pool[i].Render(notes[i],0,0,now,manager.spawner.spots[i%4].transform.position,1.8f,manager.assets,false);}
                manager.sparkles.Tick(dt);manager.atmosphere.Tick(100,dt);manager.hud.Tick(manager.Judge,30,dt,false);foreach(var spot in manager.spawner.spots)spot.Tick(dt);
                long stressBytes=GC.GetAllocatedBytesForCurrentThread()-before;
                if(!measuring&&now>=stressEnd-30){BeginProfile("30-second maximum pooled render stress");measuring=true;}
                if(measuring)Sample(stressBytes);yield return null;
            }
            report.stress=FinishProfile();report.width=Screen.width;report.height=Screen.height;
            manager.Back();double deadline=Time.realtimeSinceStartupAsDouble+10;
            while(SceneManager.GetActiveScene().name!="EnterLobby"&&Time.realtimeSinceStartupAsDouble<deadline)yield return null;
            report.returnedToVillage=SceneManager.GetActiveScene().name=="EnterLobby";
            string path=Path.Combine(Application.persistentDataPath,"milkmoon-performance.json");File.WriteAllText(path,JsonUtility.ToJson(report,true));
            Debug.Log("Milk Moon acceptance report: "+path);Application.Quit(report.heads==70&&report.milk==3&&report.returnedToVillage?0:2);
        }
        void OnDestroy(){gc.Dispose();}
    }
}
#endif
