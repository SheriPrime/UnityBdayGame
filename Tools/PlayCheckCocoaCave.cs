using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;
using static CocoaCave.CocoaCaveSession;

namespace CocoaCave
{
    public static class PlayCheckCocoaCave
    {
        static T Find<T>() where T:Component => UnityEngine.Object.FindAnyObjectByType<T>();
        static void Check(bool test,string why) { if (!test) throw new Exception(why); }
        static async Task Wait(Func<bool> check)
        {
            double deadline=Time.realtimeSinceStartupAsDouble+10;
            while(!check()) { Check(Time.realtimeSinceStartupAsDouble<deadline,"Scene transition timed out");await Task.Delay(40); }
        }
        static Vector2 Approach(Component door)
        {
            var boxes=door.GetComponentsInChildren<BoxCollider2D>();
            var trigger=boxes.Single(c=>c.isTrigger);
            var rock=boxes.Single(c=>!c.isTrigger);
            Vector2 direction=door is Door ? Vector2.down : Vector2.up;
            Vector2 point=(Vector2)trigger.bounds.center-direction*.5f;
            Check(trigger.OverlapPoint(point) && !rock.OverlapPoint(point),"Clear approach to "+door.name);
            Check(Physics2D.CapsuleCastAll(point,new Vector2(.8f,1.06f),CapsuleDirection2D.Vertical,0,direction,1f)
                .Any(hit=>hit.collider==rock && hit.distance>0),"Solid cave wall at "+door.name);
            return point;
        }
        static int Reachable(CaveGameManager g)
        {
            var collider=Find<TilemapCollider2D>();
            Check(collider.shapeCount>0,"Missing collision");
            var queue=new Queue<Vector2Int>();
            var visited=new HashSet<Vector2Int>();
            var start=new Vector2Int(0,-28);
            queue.Enqueue(start);
            while(queue.Count>0)
            {
                var p=queue.Dequeue();
                if(visited.Contains(p)||Math.Abs(p.x)>64||Math.Abs(p.y)>36)continue;
                if(Physics2D.OverlapBoxAll((Vector2)p*.5f,new Vector2(.82f,1.14f),0)
                    .Any(c=>!c.isTrigger && c.attachedRigidbody==null || c==collider))continue;
                visited.Add(p);
                queue.Enqueue(p+Vector2Int.up);queue.Enqueue(p+Vector2Int.down);
                queue.Enqueue(p+Vector2Int.left);queue.Enqueue(p+Vector2Int.right);
            }
            foreach(var t in g.pods.Select(p=>p.shell.transform).Concat(g.motes.Select(m=>m.mote.transform)))
                Check(visited.Any(v=>Vector2.Distance((Vector2)v*.5f,t.position)<.65f),"Unreachable "+t.name+" "+t.position);
            var exit=Approach(g.exit);
            Check(visited.Any(v=>Vector2.Distance((Vector2)v*.5f,exit)<.5f),"Unreachable cave exit");
            return visited.Count;
        }
        public static async Task<string> Loop()
        {
            Check(Application.isPlaying && GameSession.SavePath.Contains("/tmp/cocoa-"),"Use isolated Play Mode");
            var village=Find<ForagerInteractable>();
            if (village && Data.quest==ForagerCocoaQuest.NotStarted)
            {
                var gate=Find<CaveEntrance>();
                var panel=village.panel;
                gate.Interact();
                Check(!GameplayState.Transitioning && panel.IsOpen,"Locked gate");
                panel.Close();
                village.Interact();
                await Task.Delay(200);
                Check(!panel.message.isTextOverflowing && panel.message.text.Contains("Would you go"),"Quest offer");
                panel.buttons[1].onClick.Invoke();
                Check(Data.quest==ForagerCocoaQuest.NotStarted && !panel.IsOpen,"Decline");
                village.Interact();
                await Task.Delay(150);
                panel.buttons[0].onClick.Invoke();
                panel.Close();
                Check(Data.quest==ForagerCocoaQuest.Active,"Accept");
                var player=GameObject.FindWithTag("Player");
                player.GetComponent<Rigidbody2D>().position=Approach(gate);
                await Task.Delay(200);
                Check(player.GetComponent<PlayerInteraction>().eKeyPrompt.activeSelf,"Entrance trigger");
                gate.Interact();
                for(int n=0;n<2;n++){await Task.Delay(180);panel.buttons[0].onClick.Invoke();}
                await Wait(()=>Find<CaveGameManager>() && !GameplayState.Transitioning);
                Check(Data.hesitated,"Hesitation");
            }
            var g=Find<CaveGameManager>();
            Check(g && Data.Count==0 && Data.quest==ForagerCocoaQuest.Active,"Start at first cave entry");
            int cells=Reachable(g);
            await Task.Delay(1200);
            int frames=Time.frameCount;
            double time=Time.realtimeSinceStartupAsDouble;
            await Task.Delay(5000);
            double fps=(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-time);
            void Move(Transform t) => g.cat.GetComponent<Rigidbody2D>().position=t.position;
            Move(g.patches[0].pool.transform);
            float before=g.Meter.Value;
            await Task.Delay(1250);
            Check(g.Meter.Value<before-4 && g.lantern.Radius<1.5f,"Shadow drain");
            g.Meter.Add(-100);
            await Task.Delay(120);
            Check(g.lantern.Radius==.9f,"Light floor");
            Move(g.mushrooms[0].cap.transform);
            await Task.Delay(1200);
            Check(g.Meter.Value>2 && g.lantern.Radius>.9f,"Recharge");
            Move(g.motes[0].mote.transform);
            await Task.Delay(170);
            Check(g.Meter.Value>15 && Data.motes==1,"Mote refill");
            for(int i=0;i<Goal;i++)
            {
                Move(g.pods[i].shell.transform);
                await Task.Delay(160);
                Check(Data.Count==i+1 && g.pods[i].Taken,"Missing pod "+i);
                if(i!=2)continue;
                g.cat.GetComponent<Rigidbody2D>().position=Approach(g.exit);
                await Task.Delay(120);
                Check(g.cat.GetComponent<PlayerInteraction>().eKeyPrompt.activeSelf,"Door prompt");
                g.exit.Interact();
                await Wait(()=>Find<ForagerInteractable>() && !GameplayState.Transitioning);
                var f=Find<ForagerInteractable>();
                f.Interact();
                Check(f.panel.message.text.Contains("start") && Find<InventoryController>().Model.Count(Pod)==3,"Partial delivery");
                f.panel.Close();
                Find<CaveEntrance>().Interact();
                await Wait(()=>Find<CaveGameManager>() && !GameplayState.Transitioning);
                g=Find<CaveGameManager>();
                Check(g.pods.Take(3).All(p=>p.Taken) && !g.motes[0].mote.enabled,"Persistence");
            }
            Check(g.State==CaveGameManager.Phase.Complete,"Completion");
            g.exit.Interact();
            await Wait(()=>Find<ForagerInteractable>() && !GameplayState.Transitioning);
            var npc=Find<ForagerInteractable>();
            npc.Interact();
            var inventory=Find<InventoryController>().Model;
            Check(inventory.Count(Pod)==0 && inventory.Count(Chocolate)==2 && Data.quest==ForagerCocoaQuest.Complete,"Trade");
            npc.panel.Close();npc.Interact();npc.panel.Close();
            Check(inventory.Count(Chocolate)==2 && GameSession.Reload() && Data.quest==ForagerCocoaQuest.Complete,"Duplicate or missing reward");
            Find<CaveEntrance>().Interact();
            await Wait(()=>Find<CaveGameManager>() && !GameplayState.Transitioning);
            Check(Find<CaveGameManager>().pods.All(p=>p.Taken),"Respawn");
            return $"5s average {fps:F1} FPS at {Screen.width}x{Screen.height}. Reachable half-unit positions: "+cells+". Light, pickups, partial exit, delivery, save reload and revisit passed.";
        }
    }
}
