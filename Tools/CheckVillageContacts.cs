using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class CheckVillageContacts
{
    public static async Task<string> Check()
    {
        if (!Application.isPlaying || !GameSession.SavePath.StartsWith("/tmp/cocoa-"))
            throw new Exception("Run in EnterLobby with an isolated save");
        DayNight.WorldClock.Data.started=true;
        DayNight.WorldClock.SetPhase(DayNight.Phase.Night);
        UnityEngine.Object.FindAnyObjectByType<DayNight.NightCow>().Refresh();
        var player=GameObject.FindWithTag("Player");
        var body=player.GetComponent<Rigidbody2D>();
        var prompt=player.GetComponent<PlayerInteraction>().eKeyPrompt;
        var controller=player.GetComponent<CatActionController>();
        var movement=player.GetComponent<CatMovement>();
        var input=typeof(CatMovement).GetField("input",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        var cow=UnityEngine.Object.FindAnyObjectByType<MilkMoon.CowInteractable>();
        var forager=UnityEngine.Object.FindAnyObjectByType<CocoaCave.ForagerInteractable>();
        var saved=body.position;
        int checks=0;
        controller.enabled=false;
        try
        {
            foreach(var npc in new Component[]{cow,forager})
            {
                var solid=npc.GetComponent<CapsuleCollider2D>();
                var zone=npc.GetComponent<BoxCollider2D>();
                var panel=npc==cow?cow.panel:forager.panel;
                foreach(var dir in new[]{Vector2.down,Vector2.left,Vector2.right,Vector2.up})
                {
                    var extents=solid.bounds.extents+player.GetComponent<Collider2D>().bounds.extents;
                    var center=(Vector2)solid.bounds.center;
                    body.position=center+dir*(Mathf.Abs(Vector2.Dot(extents,dir))+.16f);
                    input.SetValue(movement,-dir);
                    await Task.Delay(380);
                    input.SetValue(movement,Vector2.zero);
                    if(!body.IsTouching(solid) || Vector2.Dot(body.position-center,dir)<=0)
                        throw new Exception(npc.name+" collision "+dir+" "+body.position);
                    if(!body.IsTouching(zone)||!prompt.activeSelf)
                        throw new Exception(npc.name+" trigger "+dir);
                    zone.GetComponent<IInteractable>().Interact();
                    if(!panel.IsOpen)throw new Exception(npc.name+" dialogue");
                    panel.Close();
                    checks++;
                }
            }
            return checks+" contacts, E prompts and dialogue checks passed";
        }
        finally
        {
            input.SetValue(movement,Vector2.zero);
            body.position=saved;
            controller.enabled=true;
        }
    }
}
