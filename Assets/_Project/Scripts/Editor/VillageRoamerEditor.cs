using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Honeywick;

[CustomEditor(typeof(VillageRoamer))]
public sealed class VillageRoamerEditor : Editor
{
    int preview=2;
    static readonly string[] actions={"Idle","Down","Across","Up"};
    public override bool RequiresConstantRepaint()=>!Application.isPlaying && ((VillageRoamer)target).poses;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var actor=(VillageRoamer)target;
        var poses=actor.poses;
        if(Application.isPlaying||!poses)return;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Animation preview",EditorStyles.boldLabel);
        preview=GUILayout.Toolbar(preview,actions);
        var frames=preview switch {0=>poses.idle,1=>poses.front,2=>poses.side,_=>poses.back};
        if(frames==null||frames.Length==0)return;
        float t=(float)EditorApplication.timeSinceStartup;
        int index=preview==0 ? (t%2.6f<1.1f?1:0)+(t%3.7f<.14f?2:0) :
            Mathf.FloorToInt(t*actor.speed/poses.strideLength*frames.Length);
        var sprite=frames[index%frames.Length];
        if(!sprite)return;
        var tex=sprite.texture;
        var r=sprite.rect;
        var box=GUILayoutUtility.GetRect(1,156,GUILayout.ExpandWidth(true));
        var scale=Mathf.Max(1,Mathf.Floor(Mathf.Min(box.width/r.width,box.height/r.height)));
        var dest=new Rect(Vector2.zero,r.size*scale){center=box.center};
        GUI.DrawTextureWithTexCoords(dest,tex,new Rect(r.x/tex.width,r.y/tex.height,r.width/tex.width,r.height/tex.height));
    }

    readonly BoxBoundsHandle area=new BoxBoundsHandle
    {
        axes=PrimitiveBoundsHandle.Axes.X|PrimitiveBoundsHandle.Axes.Y,
        wireframeColor=new Color(.4f,1,.55f)
    };
    void OnSceneGUI()
    {
        if(Application.isPlaying)return;
        var npc=(VillageRoamer)target;
        area.center=npc.Home+npc.range.center;
        area.size=npc.range.size;
        EditorGUI.BeginChangeCheck();
        area.DrawHandle();
        if(!EditorGUI.EndChangeCheck())return;
        var centre=(Vector2)area.center-npc.Home;
        var half=(Vector2)area.size*.5f;
        var lo=Vector2.Min(Vector2.zero,centre-half);
        var hi=Vector2.Max(Vector2.zero,centre+half);
        Undo.RecordObject(npc,"Resize walking area");
        npc.range=new Rect(lo,hi-lo);
        PrefabUtility.RecordPrefabInstancePropertyModifications(npc);
    }

    public static string PosePath(string actor)=>"Assets/_Project/Art/Sprites/VillagePoses/"+actor+".asset";

    // Initial limits are relative to the actor's authored home. Never overwrite edited areas.
    public static void Configure(GameObject actor, Transform player)
    {
        if(actor.GetComponent<VillageRoamer>())return;
        (Rect range,float speed)=actor.name switch
        {
            "Oat" => (new Rect(-2.9f,-2.1f,4.4f,2.55f),.84f),
            "Bram" => (new Rect(-.68f,-1.4f,2.15f,1.8f),.71f),
            "Pip" => (new Rect(-2.65f,-1.24f,3.66f,3.05f),1.05f),
            "Fern" => (new Rect(-3.5f,-2.9f,4.65f,2.93f),.68f),
            "Clover" => (new Rect(-1.5f,-.38f,2.12f,.84f),.65f),
            "Cocoa forager" => (new Rect(-.78f,-1.25f,2.72f,2.48f),.74f),
            "Roof keeper" => (new Rect(-.18f,-1.16f,1.78f,1.42f),.75f),
            "chicken" => (new Rect(-.9f,-.83f,1.78f,1.22f),.62f),
            _ => throw new System.ArgumentException("No walking area for "+actor.name)
        };
        var body=actor.AddComponent<Rigidbody2D>();
        body.bodyType=RigidbodyType2D.Kinematic;
        body.interpolation=RigidbodyInterpolation2D.Interpolate;
        body.freezeRotation=true;
        var walker=actor.AddComponent<VillageRoamer>();
        walker.poses=AssetDatabase.LoadAssetAtPath<VillagePoses>(PosePath(actor.name));
        walker.player=player;
        walker.art=actor.GetComponentInChildren<SpriteRenderer>(true);
        walker.range=range;
        walker.speed=speed;
        if(actor.name=="Pip")walker.restSeconds=new Vector2(.8f,2.2f);
        if(actor.name=="chicken")walker.greetingDistance=1.4f;
    }
}
