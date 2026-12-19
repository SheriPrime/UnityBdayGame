using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace SunriseNest
{
    // Run in EnterLobby Play Mode with an isolated, fresh /tmp/wiss-sunrise-* save.
    public static class PlayCheckSunriseNest
    {
        const string Key="Wissgame.SunriseCheck";
        static void Check(bool ok,string reason){if(!ok)throw new Exception(reason);}
        static T Find<T>() where T:Component=>Object.FindAnyObjectByType<T>();
        static async Task Until(Func<bool> ready,string label)
        {
            double end=Time.realtimeSinceStartupAsDouble+35;
            while(!ready())
            {
                Check(Application.isPlaying&&Time.realtimeSinceStartupAsDouble<end,"Timed out at "+label);
                await Task.Delay(25);
            }
        }
        static Vector2[] Route(int round)
        {
            var center=new Vector2(-.6f,.85f);
            var right=new Vector2(1.15f,-1.581f);
            var leftMirror=new Vector2(-2.1f,-1.148f);
            var farMirror=new Vector2(4.6f,-3.226f);
            if(round==0)return new[]{leftMirror,center};
            if(round==1)return new[]{leftMirror,farMirror,center,right};
            return new[]{new Vector2(-5.8f,-3.226f),new Vector2(.85f,-3.65f),farMirror,center,new Vector2(-2.35f,-1.581f),right};
        }
        public static string Run()
        {
            Check(Application.isPlaying&&GameSession.SavePath.StartsWith("/tmp/wiss-sunrise-"),"Use a fresh isolated test save");
            Check(!SunriseSession.Resting&&Find<HenInteractable>()&&Find<InventoryController>().Model.Count(1)==0,"Expected fresh village");
            SessionState.SetString(Key,"Running");
            Loop();
            return "Read SessionState.GetString(\"Wissgame.SunriseCheck\",\"\") for result";
        }
        static async void Loop()
        {
            try
            {
                var hen=Find<HenInteractable>();
                var player=Find<CatMovement>();
                Vector2 start=(Vector2)hen.transform.position+Vector2.down*.8f;
                player.GetComponent<Rigidbody2D>().position=start;
                await Until(()=>player.GetComponent<PlayerInteraction>().Selected is HenInteractable,"hen trigger");
                hen.Interact();
                Check(hen.panel.IsOpen,"Hen invitation");
                hen.StartVisit();
                await Until(()=>Find<SunriseNestGameManager>()!=null,"coop");
                var g=Find<SunriseNestGameManager>();
                await Until(()=>g.State==SunriseNestGameManager.Phase.Playing,"first round");
                g.Pause();
                float clock=g.Elapsed;
                await Task.Delay(180);
                Check(clock==g.Elapsed&&GameplayState.ModalOpen&&Time.timeScale==0,"Pause");
                g.Resume();
                await Task.Delay(100);
                var interaction=g.cat.GetComponent<PlayerInteraction>();
                async Task Aim(int index,int angle)
                {
                    Vector2 p=g.view.rounds[g.Index].mirrors[index].transform.position;
                    g.cat.GetComponent<Rigidbody2D>().position=p+(Vector2.left);
                    await Until(()=>interaction.Selected is Mirror m&&m.index==index,"mirror "+index);
                    var plate=(Mirror)interaction.Selected;
                    for(int i=0;i<12&&(int)g.Board.angles[index]%180!=angle;i++)
                    {
                        int diff=(angle-(int)g.Board.angles[index]+360)%180;
                        if(diff>90)plate.Interact();else g.Turn(plate,1);
                        await Task.Delay(65);
                    }
                    Check((int)g.Board.angles[index]%180==angle,"Rotate");
                }
                int expected=0;
                for(int i=0;i<3;i++)
                {
                    await Until(()=>g.Index==i&&g.State==SunriseNestGameManager.Phase.Playing,"round "+i);
                    Check(g.Lit==0&&g.Exposure==0,"Empty floor");
                    var positions=Route(i);
                    for(int j=positions.Length-1;j>=0;j--)
                    {
                        g.Supply.Take(j,false);
                        g.Supply.Move(positions[j]);
                        Check(!g.Supply.Invalid,"Illegal placement "+i+"/"+j);
                        g.Supply.Drop();
                    }
                    var goals=new[]{new[]{45},new[]{30,135},new[]{0,120,0}}[i];
                    for(int j=0;j<goals.Length;j++)
                    {
                        await Aim(j,goals[j]);
                        if(j<goals.Length-1)Check(g.Hatched==expected&&g.Exposure==0,"No partial credit");
                    }
                    await Until(()=>g.Exposure>.2f,"all nests lit");
                    if(i==0)
                    {
                        await Aim(0,60);
                        await Until(()=>g.Exposure==0,"Interruption resets exposure");
                        await Aim(0,45);
                    }
                    if(i==1)ScreenCapture.CaptureScreenshot("/tmp/wiss-sunrise-all.png");
                    expected+=i+2;
                    await Until(()=>g.Hatched==expected,"simultaneous hatch "+i);
                    Time.timeScale=1;
                }
                await Until(()=>g.State==SunriseNestGameManager.Phase.Result,"result");
                Check(g.Hatched==9&&g.Earned==4&&GameSession.Data.sunrise.pending==4,"Reward");
                g.Replay();
                Check(SunriseSession.practice&&g.Hatched==0&&g.Lit==0&&g.Board.jars[0].y>g.Board.max.y,"Practice replay");
                g.Pause();
                g.Leave();
                await Until(()=>Find<InventoryController>()&&Find<InventoryController>().Model.Count(1)==4,"return delivery");
                Check(GameSession.Data.sunrise.pending==0&&Time.timeScale==1&&SunriseSession.Resting,"Cooldown and delivery");
                Check(Vector2.Distance(Find<CatMovement>().transform.position,start)<1.5f,"Return position");
                SessionState.SetString(Key,"PASS hen trigger, pause, mirrors, 9 chicks, 4 eggs, practice and return");
            }
            catch(Exception ex){SessionState.SetString(Key,ex.ToString());}
            finally{if(Application.isPlaying)Time.timeScale=1;}
        }
    }
}
