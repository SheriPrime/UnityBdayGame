using UnityEngine;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using static StormRoofRun.RoofRunGameManager;

namespace StormRoofRun
{
    public static class PlayCheckStormRoofRun
    {
        static T Find<T>() where T:Component=>UnityEngine.Object.FindAnyObjectByType<T>();
        static void Check(bool ok,string reason) { if(!ok)throw new Exception(reason); }
        static async Task Until(Func<bool> ready)
        {
            double stop=Time.realtimeSinceStartupAsDouble+15;
            while(!ready()){Check(Time.realtimeSinceStartupAsDouble<stop,"Timed out");await Task.Delay(30);}
        }
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        static FieldInfo Field(object o,string name)=>o.GetType().GetField(name,flags);
        static void Set(object o,string name,object value)=>Field(o,name).SetValue(o,value);
        static T Get<T>(object o,string name)=>(T)Field(o,name).GetValue(o);
        static void Call(object o,string name,params object[] args)=>o.GetType().GetMethod(name,flags).Invoke(o,args);
        public static async Task<string> Loop()
        {
            Check(Application.isPlaying&&GameSession.SavePath.StartsWith("/tmp/cocoa-milkmoon-storm-"),"Isolate save first");
            var d=Find<StormVillageDirector>();
            var bag=Find<InventoryController>();
            Check(bag.Model.Count(8)==0,"Fresh game starts without seeds");
            Check(Get<float>(d,"threshold")>=30&&Get<float>(d,"threshold")<=40,"Countdown range");
            GameplayState.ModalOpen=true;
            float paused=Get<float>(d,"elapsed");
            await Task.Delay(180);
            GameplayState.ModalOpen=false;
            Check(paused==Get<float>(d,"elapsed"),"Modal countdown");
            var farm=Find<TilemapFarming>();
            Vector3 initial=farm.player.position;
            foreach(var cell in farm.soilTilemap.cellBounds.allPositionsWithin)
                if(farm.soilTilemap.HasTile(cell)){farm.player.position=farm.soilTilemap.GetCellCenterWorld(cell);break;}
            Check(bag.AddItem(8,2),"Planting test seeds");
            Check(farm.TryInteract()&&bag.Model.Count(8)==1,"One seed");
            farm.TryInteract();
            Check(bag.Model.Count(8)==1,"Growing crop");
            farm.Restore(new List<CropSaveData>());
            bag.SetInventoryItems(new List<InventorySaveData>());
            farm.TryInteract();Check(farm.Capture().Count==0,"No free planting");
            farm.player.position=initial;
            Check(bag.AddItem(1,bag.slotCount*99),"Fill bag");
            GameSession.Data.storm.pending=5;
            Check(GameSession.Data.storm.Deliver(bag)==0,"Full bag");
            bag.RemoveItem(0,99);
            Check(bag.Model.Count(8)==5&&GameSession.Data.storm.pending==0,"Deferred delivery");
            Find<SaveController>().SaveGame();Find<SaveController>().LoadGame();
            Check(bag.Model.Count(8)==5,"No duplicate reward on load");
            if(d.village)
            {
                farm.player.position=new Vector3(18,3,0);
                farm.player.GetComponent<Rigidbody2D>().position=new Vector2(18,3);
                await Until(()=>d.village.Visiting);
                d.SendMessage("OnApplicationFocus",true);
            }
            Set(d,"threshold",Get<float>(d,"elapsed")+.05f);
            await Until(()=>Get<bool>(d,"playing"));
            Set(d,"film",4f);
            await Task.Delay(250);
            Check(Find<StormCanvas>().canvasRenderer.GetMesh().vertexCount>300,"Cutscene visible");
            var advance=d.GetType().GetMethod("AdvanceFilm",flags);
            bool Hold(float dt,bool down)=>(bool)advance.Invoke(d,new object[]{dt,down});
            Check(!Hold(.6f,true)&&!Hold(.01f,false)&&!Hold(.7f,true)&&Hold(.31f,true),"Continuous one-second skip");
            Set(d,"held",0f);
            Set(d,"film",5.4f);
            await Until(()=>Get<float>(d,"film")>=6.35f);
            Check(!GameplayState.Transitioning&&Find<StormCanvas>().canvasRenderer.GetMesh().vertexCount>300,"Cat leap before fade");
            await Until(()=>Get<float>(d,"film")>=7.3f);
            Check(!GameplayState.Transitioning,"Show landing before travel");
            await Until(()=>Find<RoofRunGameManager>()&&!GameplayState.Transitioning);
            var g=Find<RoofRunGameManager>();
            var seed=g.Seed;
            g.Restart();
            Check(seed!=g.Seed&&GameSession.Data.storm.pending==0,"Restart");
            int frames=Time.frameCount;
            double start=Time.realtimeSinceStartupAsDouble;
            await Task.Delay(3000);
            double fps=(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start);
            Check(Find<StormCanvas>().canvasRenderer.GetMesh().vertexCount>300,"Runner visible");
            var course=Get<RoofCourse>(g,"course");
            Set(g,"laneBuffer",.1f);Set(g,"queuedLane",1);
            await Task.Delay(200);
            Check(Get<float>(g,"laneX")==1,"Lane move");
            Set(g,"distance",64.95f);
            await Until(()=>Get<int>(g,"cursor")==1);
            Check(Get<float>(g,"stumble")<=0,"Chimney dodge");
            Set(g,"distance",127.7f);Set(g,"jumpBuffer",.1f);
            await Until(()=>Get<int>(g,"cursor")==2);
            Check(Get<float>(g,"scramble")<=0,"Clean gap");
            int index=Array.FindIndex(course.events,e=>e.type==Hazard.Repair);
            var roof=course.events[index];
            Set(g,"cursor",index);Set(g,"distance",roof.start-.04f);
            await Until(()=>g.State==Phase.Repair&&Time.timeScale<.21f);
            Call(g,"OnApplicationFocus",false);
            float left=Get<float>(g,"remaining");
            await Task.Delay(120);
            Check(g.Paused&&Time.timeScale==0&&Get<float>(g,"remaining")==left,"Pause freezes window");
            var options=(bool[])typeof(StormOptions).GetField("values",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
            bool[] previous=(bool[])options.Clone();
            try
            {
                for(int i=0;i<5;i++)options[i]=true;
                Call(g,"ApplyWindowOption");
                Check(Mathf.Abs(Get<float>(g,"window")-1.5f*roof.Window(false))<.001f,"Longer window");
                Check((float)g.GetType().GetProperty("Radius",flags).GetValue(g)>20,"Larger circles");
                Check(StormOptions.Reduced&&StormOptions.Still&&StormOptions.Keys,"Accessibility settings");
            }
            finally { previous.CopyTo(options,0);Call(g,"ApplyWindowOption"); }
            Call(g,"OnApplicationFocus",true);g.Pause(false);
            var circles=Get<Vector2[]>(g,"circles");
            for(int i=0;i<roof.count;i++)
            {
                if(i>0)Check(circles[i].x-circles[i-1].x>58,"Circle separation");
                for(int j=0;j<roof.required[i];j++)Call(g,"Tap",circles[i]);
            }
            Check(g.Repairs==1&&g.State==Phase.Running,"Repair");
            await Until(()=>Time.timeScale==1);
            Check(g.rules.target==1200,"Roof Run target");
            Set(g,"points",(float)g.rules.target);
            await Until(()=>g.State==Phase.Result);
            Check(GameSession.Data.storm.pending==7,"Bonus");
            g.Restart();
            index=Array.FindIndex(course.events,e=>e.type==Hazard.Repair);
            roof=course.events[index];
            Set(g,"cursor",index);Set(g,"distance",roof.start-.04f);
            await Until(()=>g.State==Phase.Repair);
            Set(g,"points",1000f);Set(g,"remaining",.001f);
            await Until(()=>g.State==Phase.Running);
            Check(g.Repairs==0&&Math.Abs(g.Score-(1000-150*roof.count))<4,"Miss penalties");
            g.rules.limit=g.Elapsed+.15f;
            await Until(()=>g.State==Phase.Result);
            Check(GameSession.Data.storm.pending==9,"Partial result");
            g.Back();
            await Until(()=>Find<StormVillageDirector>()&&!GameplayState.Transitioning);
            Check(Find<InventoryController>().Model.Count(8)==14&&GameSession.Data.storm.pending==0,"Returned seeds");
            Check(Time.timeScale==1&&Math.Abs(Time.fixedDeltaTime-.02f)<.0001f,"Restored clock");
            Find<StormVillageDirector>().Interact();
            await Until(()=>Find<RoofRunGameManager>()&&!GameplayState.Transitioning);
            Find<RoofRunGameManager>().Back();
            await Until(()=>Find<StormVillageDirector>()&&!GameplayState.Transitioning);
            Check(Find<InventoryController>().Model.Count(8)==14,"Abandonment");
            return $"PASS: village, farming, deferred delivery, cutscene, runner, pause, repair, results, replay. Runner {fps:F1} FPS over 3s.";
        }
    }
}
