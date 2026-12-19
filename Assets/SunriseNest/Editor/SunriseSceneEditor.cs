using UnityEditor;
using UnityEngine;

namespace SunriseNest
{
    [CustomEditor(typeof(SunriseNestGameManager))]
    public sealed class SunriseSceneEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var game=(SunriseNestGameManager)target;
            if(!Application.isPlaying&&game.view)
            {
                EditorGUILayout.LabelField("Scene view",EditorStyles.boldLabel);
                EditorGUILayout.HelpBox("Pick a round to see its starting light. The player places pieces from the shelves. Play always begins with First light.",MessageType.Info);
                using(new EditorGUILayout.HorizontalScope())
                    for(int i=0;i<game.view.rounds.Length;i++)
                        if(GUILayout.Button("Round "+(i+1)))Switch(game,i,false);
                EditorGUILayout.Space();
            }
            DrawDefaultInspector();
        }
        static void Switch(SunriseNestGameManager game,int index,bool example)
        {
            foreach(var layout in game.view.rounds)
                Undo.RegisterFullObjectHierarchyUndo(layout.gameObject,"Preview Sunrise round");
            Undo.RegisterFullObjectHierarchyUndo(game.hud.gameObject,"Preview Sunrise round");
            Undo.RegisterFullObjectHierarchyUndo(game.view.beams[0].transform.parent.parent.gameObject,"Preview Sunrise round");
            Preview(game,index,example);
        }
        // Search the 12 optically distinct orientations of each installed mirror.
        public static bool Solve(Board b,RoundDefinition r,Trace trace,int index=0)
        {
            if(index<b.angles.Length)
            {
                float old=b.angles[index];
                for(int angle=0;angle<180;angle+=15)
                {
                    b.angles[index]=angle;
                    if(Solve(b,r,trace,index+1))return true;
                }
                b.angles[index]=old;
                return false;
            }
            for(int step=0;step<=16;step++)
            {
                BeamMath.Cast(b,trace,r.baseAngle+r.travelLimit*step/16);
                if(BeamMath.LitCount(trace.light,r.minLight)!=b.eggs.Length)return false;
            }
            return true;
        }
        public static void Preview(SunriseNestGameManager game,int index,bool example)
        {
            var view=game.view;
            var r=game.library.rounds[index];
            var layout=view.rounds[index];
            var b=view.Load(index,r);

            var trace=new Trace(b.eggs.Length);
            if(example&&!Solve(b,r,trace))Debug.LogWarning("No alignment lights every nest throughout the sweep.");
            BeamMath.Cast(b,trace,r.baseAngle);
            for(int i=0;i<layout.mirrors.Length;i++)
            {
                var m=layout.mirrors[i];
                int step=(int)b.angles[i]/15;
                m.plate.sprite=view.plates[step];
                m.outline.sprite=view.edges[step];
                m.outline.enabled=false;
            }
            foreach(var glint in layout.glints)glint.enabled=trace.split;
            for(int i=0;i<layout.nests.Length;i++)
            {
                var n=layout.nests[i];
                n.bird.sprite=view.eggs[trace.light[i]>=r.minLight?2:0];
                n.glow.color=new Color(1,1,1,trace.light[i]>=r.minLight?.2f:0);
            }
            view.DrawLight(b,trace,trace,0,false);
            game.hud.Round(index);
            game.hud.Draw(0,r.seconds,BeamMath.LitCount(trace.light,r.minLight),b.eggs.Length,null,null,0,true);
            SceneView.RepaintAll();
        }
    }
}
