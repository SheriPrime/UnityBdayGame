using System;
using System.Linq;
using System.Threading.Tasks;
using Honeywick;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class PlayCheckVillageRoaming
{
    const string Key="Wissgame.RoamingCheck";
    static void Require(bool ok,string reason)
    {
        if(!ok)throw new Exception(reason);
    }

    public static string Run()
    {
        Require(Application.isPlaying&&GameSession.SavePath.StartsWith("/tmp/cocoa-milkmoon-storm-roam-"),"Use isolated village save");
        SessionState.SetString(Key,"Running");
        Check();
        return Key;
    }

    static async void Check()
    {
        var keeper=Object.FindAnyObjectByType<StormRoofRun.StormVillageDirector>().neighbour.gameObject;
        bool visible=keeper.activeSelf;
        var player=Object.FindAnyObjectByType<CatMovement>().GetComponent<Rigidbody2D>();
        Vector2 start=player.position;
        try
        {
            keeper.SetActive(true);
            var walkers=Object.FindObjectsByType<VillageRoamer>();
            Require(walkers.Length==8,"Expected eight walkers");
            var bodies=walkers.Select(w=>w.GetComponent<Rigidbody2D>()).ToArray();
            var initial=bodies.Select(b=>b.position).ToArray();
            var moved=new bool[bodies.Length];
            var rested=new bool[bodies.Length];
            var steps=walkers.Select(w=>new System.Collections.Generic.HashSet<Sprite>()).ToArray();
            var idles=walkers.Select(w=>new System.Collections.Generic.HashSet<Sprite>()).ToArray();
            foreach(var w in walkers)
            {
                var set=w.poses;
                Require(set && set.front.Concat(set.side).Concat(set.back).Concat(set.idle)
                    .Count(s=>s&&s.texture&&s.vertices.Length>=4)==28,w.name+" missing frames");
            }
            Time.timeScale=4;
            for(int sample=0;sample<240;sample++)
            {
                await Task.Delay(25);
                if(!Application.isPlaying)return;
                for(int i=0;i<bodies.Length;i++)
                {
                    var w=walkers[i];
                    var frame=w.art.sprite;
                    if(w.poses.idle.Contains(frame))idles[i].Add(frame);
                    else if(w.poses.front.Contains(frame)||w.poses.side.Contains(frame)||w.poses.back.Contains(frame))steps[i].Add(frame);
                    var p=bodies[i].position;
                    var local=p-w.Home;
                    Require(w.range.Contains(local),w.name+" out of bounds: "+local);
                    moved[i]|=Vector2.Distance(initial[i],p)>.25f;
                    rested[i]|=!w.Walking;
                }
            }
            for(int i=0;i<bodies.Length;i++)Require(moved[i]&&rested[i],walkers[i].name+" did not walk and rest");
            for(int i=0;i<bodies.Length;i++)
                Require(steps[i].Count>=4&&idles[i].Count>=2,walkers[i].name+" frames "+steps[i].Count+"/"+idles[i].Count);
            Time.timeScale=1;
            var pip=GameObject.Find("Pip").GetComponent<NPC>();
            player.position=(Vector2)pip.transform.position+Vector2.down;
            await Task.Delay(250);
            var stop=pip.transform.position;
            Require(ReferenceEquals(player.GetComponent<PlayerInteraction>().Selected,pip),"Pip prompt");
            await Task.Delay(400);
            Require(stop==pip.transform.position,"Approach stop");
            pip.Interact();
            Require(NPC.Active==pip,"Conversation");
            var paused=bodies.Select(b=>b.position).ToArray();
            await Task.Delay(400);
            Require(bodies.Select(b=>b.position).SequenceEqual(paused),"Dialogue freezes village");
            pip.closeButton();
            SessionState.SetString(Key,"PASS eight walkers, walk and idle poses, bounds, rests, proximity, prompt and dialogue");
        }
        catch(Exception ex){SessionState.SetString(Key,ex.ToString());}
        finally
        {
            if(Application.isPlaying)
            {
                Time.timeScale=1;
                player.position=start;
                keeper.SetActive(visible);
            }
        }
    }
}
