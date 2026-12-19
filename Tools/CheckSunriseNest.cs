using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace SunriseNest
{
    public static class CheckSunriseNest
    {
        static void Require(bool ok,string why){if(!ok)throw new Exception(why);}

        public static string Run()
        {
            GameplayRegressionChecks.Run();
            var lib=AssetDatabase.LoadAssetAtPath<SunriseLibrary>("Assets/SunriseNest/Data/SunriseLibrary.asset");
            Require(lib&&lib.Ready,"Missing assets");
            var hen=UnityEngine.Object.FindAnyObjectByType<HenInteractable>();
            Require(hen&&hen.panel&&hen.levelLoader&&hen.library==lib&&hen.GetComponent<Collider2D>().isTrigger,"Open authored EnterLobby");
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SunriseNest/Data/CoopCat.prefab");
            Require(prefab.GetComponent<CatMovement>()&&!prefab.GetComponent<ChoppingSystem>()&&prefab.GetComponent<PlayerInteraction>(),"Coop cat");
            var scene=EditorSceneManager.OpenScene("Assets/SunriseNest/Scenes/SunriseNest.unity",OpenSceneMode.Additive);
            try
            {
                var game=scene.GetRootGameObjects().Select(g=>g.GetComponent<SunriseNestGameManager>()).Single(g=>g);
                var view=game.view;
                Require(view&&view.room.sprite&&game.hud&&game.sound&&view.origin&&view.hen.sprite,"Missing authored coop");
                Require(view.rounds.Length==3&&view.rounds.Sum(l=>l.nests.Length)==9&&view.rounds.Count(l=>l.gameObject.activeSelf)==1,"Round hierarchy");
                for(int i=0;i<lib.rounds.Length;i++)
                {
                var r=lib.rounds[i];
                var layout=view.rounds[i];
                Require(r.seconds>0&&r.warmSeconds>0&&r.travelLimit>0&&layout.mirrors.All(m=>m.plate&&m.outline&&m.game==game),"Invalid "+r.title);
                foreach(bool slow in new[]{false,true})
                    foreach(bool longer in new[]{false,true}) Solve(i,r,layout,view.origin,slow,longer);
                }
            }
            finally { EditorSceneManager.CloseScene(scene,true); }
            return "PASS village, assets, migrations, daily eggs and all rounds at four timing settings";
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
        static void Solve(int index,RoundDefinition r,RoundLayout layout,Transform origin,bool slow,bool longer)
        {
            var board=layout.Layout(r,origin);
            var trace=new Trace(board.eggs.Length);
            Require(board.mirrors.Length==index+1&&board.jars.Length==index+1,"Limited supply");
            Require(board.mirrors.Concat(board.jars).All(p=>p.y>board.max.y),"Empty floor");
            var route=Route(index);
            for(int i=0;i<route.Length;i++)
            {
                var p=new Vec2(route[i].x,route[i].y);
                if(i<board.mirrors.Length)board.mirrors[i]=p;
                else board.jars[i-board.mirrors.Length]=p;
            }
            Require(SunriseSceneEditor.Solve(board,r,trace),"No simultaneous solution for "+r.title);
            float length=r.seconds*(longer?1.5f:1);
            for(float time=0;time<length;time+=.02f)
            {
                BeamMath.Cast(board,trace,r.Angle(time/length,slow),r.Sun(time));
                Require(BeamMath.LitCount(trace.light,r.minLight)==board.eggs.Length,"Broken route in "+r.title);
            }
        }
    }
}
