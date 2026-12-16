using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using MilkMoon;
public static class PlayCheckMilkMoon
{
    static void Check(bool b,string message){if(!b)throw new Exception(message);}
    static async Task Until(Func<bool> test,double seconds=8)
    {double deadline=EditorApplication.timeSinceStartup+seconds;while(!test()){if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out waiting for scene/state");await Task.Delay(30);}}
    static void AdvanceToEnd(MilkMoonGameManager m)
    {
        m.Resume();typeof(RhythmConductor).GetField("start",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(m.conductor,AudioSettings.dspTime-80.5);
    }
    public static async Task<string> Loop()
    {
        Check(Application.isPlaying,"Enter play in the village");Check(GameSession.SavePath.Contains("milkmoon"),"An isolated save path is required");
        var inventory=UnityEngine.Object.FindAnyObjectByType<InventoryController>();var cow=UnityEngine.Object.FindAnyObjectByType<CowInteractable>();Check(cow!=null&&inventory!=null,"Village wiring");
        GameSession.Data.birthdayOpeningSeen=true;
        DayNight.WorldClock.Data.started=true;
        DayNight.WorldClock.SetPhase(DayNight.Phase.Night);
        await Until(()=>cow.enabled);
        inventory.SetInventoryItems(new System.Collections.Generic.List<InventorySaveData>());cow.Interact();Check(cow.panel.IsOpen&&cow.panel.message.text.Contains("hungry"),"Zero-wheat prompt");cow.panel.Close();
        Check(inventory.AddItem(4,3),"Wheat catalog");cow.Interact();Check(GameplayState.WorldInputBlocked,"Feeding blocks world input");cow.Feed();
        await Until(()=>SceneManager.GetActiveScene().name=="MilkMoon");await Until(()=>UnityEngine.Object.FindAnyObjectByType<MilkMoonGameManager>()?.Judge!=null);
        float frozen=DayNight.WorldClock.Data.cycleSeconds;
        var m=UnityEngine.Object.FindAnyObjectByType<MilkMoonGameManager>();m.Resume();Check(!MilkMoonSession.Preview&&MilkMoonRewards.Count(4)==2,"One wheat consumed through fade");Check(Math.Abs(m.Judge.Calm.Value-15)<.01,"Entry calm");
        Check(UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Length==1,"One EventSystem");
        m.Pause();double paused=m.conductor.SongTime;await Task.Delay(200);Check(Math.Abs(m.conductor.SongTime-paused)<.00001,"Pause freezes DSP-derived clock");m.Resume();await Task.Delay(200);Check(m.conductor.SongTime>paused+.1,"Resume advances transport");
        Check(frozen==DayNight.WorldClock.Data.cycleSeconds,"Village clock frozen during song");
        // Jump transport, not score: ordinary manager Update expires every head and finalizes the no-input result.
        AdvanceToEnd(m);await Until(()=>m.State==MoonState.Finale||m.State==MoonState.Result);Check(m.Run.milkEarned==1&&m.Judge.Complete,"No-input finale reward");
        await Until(()=>m.State==MoonState.Result);Check(m.panel.IsOpen&&m.Run.maxCombo==0,"Result appears");
        m.Retry();Check(MilkMoonRewards.Count(4)==1&&Math.Abs(m.Judge.Calm.Value-15)<.01&&m.Judge.ResolvedHeads==0,"Retry charges once and resets");
        AdvanceToEnd(m);await Until(()=>m.State==MoonState.Finale||m.State==MoonState.Result);Check(MilkMoonRewards.PendingCount==2,"Both completed runs retained");
        m.Back();await Until(()=>SceneManager.GetActiveScene().name=="EnterLobby");await Task.Delay(200);
        inventory=UnityEngine.Object.FindAnyObjectByType<InventoryController>();cow=UnityEngine.Object.FindAnyObjectByType<CowInteractable>();
        Check(inventory.Model.Count(2)==2&&inventory.Model.Count(4)==1&&MilkMoonRewards.PendingCount==0,"Milk delivered after return");
        var player=GameObject.FindGameObjectWithTag("Player");Check(Vector3.Distance(player.transform.position,cow.returnAnchor.position)<.1,"Return anchor wins after restore");
        Check(DayNight.WorldClock.Used && DayNight.WorldClock.IsNight,"Used night after return");
        cow.Interact();Check(cow.panel.message.text.Contains("asleep"),"Sleeping cow");cow.panel.Close();
        DayNight.WorldClock.SetPhase(DayNight.Phase.Day);
        DayNight.WorldClock.SetPhase(DayNight.Phase.Night);
        await Until(()=>cow.enabled);
        cow.Interact();cow.Feed();await Until(()=>SceneManager.GetActiveScene().name=="MilkMoon");await Until(()=>UnityEngine.Object.FindAnyObjectByType<MilkMoonGameManager>()?.Judge!=null);
        m=UnityEngine.Object.FindAnyObjectByType<MilkMoonGameManager>();m.Resume();AdvanceToEnd(m);await Until(()=>m.State==MoonState.Finale||m.State==MoonState.Result);
        Check(MilkMoonRewards.Count(4)==0,"Last wheat consumed");m.Retry();await Until(()=>SceneManager.GetActiveScene().name=="EnterLobby");await Task.Delay(200);
        inventory=UnityEngine.Object.FindAnyObjectByType<InventoryController>();cow=UnityEngine.Object.FindAnyObjectByType<CowInteractable>();
        Check(inventory.Model.Count(2)==3&&MilkMoonRewards.PendingCount==0,"No-wheat retry returns and retains earned milk");
        // Full bag: completion stays pending; freeing one stack triggers partial delivery automatically.
        inventory.SetInventoryItems(new System.Collections.Generic.List<InventorySaveData>());Check(inventory.AddItem(1,24*99),"Fill bag");MilkMoonRewards.SyncInventory(inventory);
        var run=new RunRecord{runId=Guid.NewGuid().ToString("N"),wheatFed=1};MilkMoonRewards.Complete(run,96,70,cow.assets);MilkMoonRewards.Deliver(inventory,cow.assets);Check(MilkMoonRewards.PendingCount==4,"Full bag retains rewards");
        inventory.RemoveItem(0,99);Check(inventory.Model.Count(2)==3&&MilkMoonRewards.PendingCount==1,"Partial delivery retains Moon Milk");
        inventory.RemoveItem(1,99);Check(inventory.Model.Count(cow.assets.moonMilkId)==1&&MilkMoonRewards.PendingCount==0,"Moon Milk delivered when space opens");
        MilkMoonRewards.Return(run);MilkMoonRewards.Save();Check(GameSession.Reload()&&MilkMoonRewards.PendingCount==0,"Delivered journal reload");
        return "PASS: zero-wheat prompt, paid feed/fade, clock pause/resume, no-input finale/result, paid retry, retained rewards, no-wheat retry, return anchor, full bag and partial Moon Milk delivery.";
    }
}
