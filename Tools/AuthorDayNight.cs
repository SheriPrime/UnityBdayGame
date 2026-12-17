using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using DayNight;
using MilkMoon;
using Object=UnityEngine.Object;

public static class AuthorDayNight
{
    const string Root=ProjectAssetPaths.Root;
    static Material unlit,lit;
    static int[] layers;
    static GameObject Child(Transform parent,string name,Vector3 pos)
    {
        var child=parent?.Find(name);
        if (!child) { child=new GameObject(name).transform; child.SetParent(parent,false); }
        child.localPosition=pos;
        return child.gameObject;
    }
    static T Add<T>(GameObject go) where T:Component => go.TryGetComponent<T>(out var found) ? found : go.AddComponent<T>();
    static Sprite[] Frames(string name) => AssetDatabase.LoadAllAssetsAtPath(ProjectAssetPaths.Art("DayNight", name)).OfType<Sprite>().OrderBy(s=>s.name).ToArray();
    static SpriteRenderer Draw(Transform parent,string name,Vector3 pos,Sprite sprite,int order=2)
    {
        var r=Add<SpriteRenderer>(Child(parent,name,pos));
        r.sprite=sprite;
        r.sharedMaterial=unlit;
        r.sortingLayerName="Decor";
        r.sortingOrder=order;
        return r;
    }
    static AudioSource Sound(Transform parent,string name,bool loop,bool local=false)
    {
        var src=Add<AudioSource>(Child(parent,name,Vector3.zero));
        src.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(ProjectAssetPaths.Audio("DayNight", name));
        src.playOnAwake=false;
        src.loop=loop;
        src.spatialBlend=local?1:0;
        src.rolloffMode=AudioRolloffMode.Linear;
        src.minDistance=1;
        src.maxDistance=9;
        return src;
    }
    static void Import()
    {
        AssetDatabase.Refresh();
        var factory=new SpriteDataProviderFactories();
        factory.Init();
        foreach(var path in Directory.GetFiles(Root+"Art/Sprites/DayNight","*.png"))
        {
            string id=Path.GetFileNameWithoutExtension(path);
            // Preserve existing sprite slice names and IDs on reimport.
            if (id=="WindowGlow") id="window_glow";
            if (id=="VillageCowSleep") id="village_cow_sleep";
            var t=(TextureImporter)AssetImporter.GetAtPath(path);
            t.textureType=TextureImporterType.Sprite;
            t.textureCompression=TextureImporterCompression.Uncompressed;
            t.filterMode=FilterMode.Point;
            t.mipmapEnabled=false;
            t.spritePixelsPerUnit=16;
            int n=id=="window_glow"?3:id=="village_cow_sleep"?2:1;
            t.spriteImportMode=n>1?SpriteImportMode.Multiple:SpriteImportMode.Single;
            if(n>1)
            {
                var p=factory.GetSpriteEditorDataProviderFromObject(t);
                p.InitSpriteEditorDataProvider();
                var old=p.GetSpriteRects();
                var rects=new SpriteRect[n];
                int w=n==3?16:64;
                for(int i=0;i<n;i++)
                {
                    string name=id+"_"+i;
                    var prior=old.FirstOrDefault(r=>r.name==name);
                    rects[i]=new SpriteRect{name=name,rect=new Rect(i*w,0,w,n==3?16:40),pivot=Vector2.one*.5f,alignment=SpriteAlignment.Center,spriteID=prior!=null?prior.spriteID:GUID.Generate()};
                }
                p.SetSpriteRects(rects);
                p.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));
                p.Apply();
            }
            t.SaveAndReimport();
        }
    }
    static void Prompt(ModalPanel panel, PlayerInteraction player, Camera view)
    {
        var canvas=panel.GetComponentInParent<Canvas>();
        var label=canvas.transform.Find("Rest or dream");
        if (!label)
        {
            label=new GameObject("Rest or dream",typeof(RectTransform)).transform;
            label.SetParent(canvas.transform,false);
        }
        var text=Add<TMPro.TextMeshProUGUI>(label.gameObject);
        text.font=MilkMoonAssets.Load().font;
        text.fontSize=9;
        text.wordSpacing=20;
        text.alignment=TMPro.TextAlignmentOptions.Center;
        text.raycastTarget=false;
        text.rectTransform.sizeDelta=new Vector2(130,18);
        text.color=new Color32(255,248,238,255);
        var shadow=Add<UnityEngine.UI.Shadow>(label.gameObject);
        shadow.effectColor=new Color32(74,47,39,255);
        shadow.effectDistance=new Vector2(1,-1);
        var hint=Add<RestPrompt>(label.gameObject);
        hint.view=view;hint.player=player;hint.label=text;
    }
    static npcDialogue Hint(npcDialogue source,string name,string text)
    {
        string path=Root+"Data/DayNight/SO_"+name+".asset";
        var copy=AssetDatabase.LoadAssetAtPath<npcDialogue>(path);
        if(!copy){copy=Object.Instantiate(source);AssetDatabase.CreateAsset(copy,path);}
        copy.MigrateLines();
        var lines=copy.lines.ToList();
        if(!lines.Any(l=>l.text==text))lines.Add(new npcDialogue.Line{text=text,speaker=npcDialogue.Speaker.NPC});
        copy.lines=lines.ToArray();
        EditorUtility.SetDirty(copy);
        return copy;
    }
    public static string Run()
    {
        var village=SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||village.name!="EnterLobby"||village.isDirty||SceneManager.sceneCount!=1)
            throw new Exception("Start from the saved village alone in Edit Mode.");
        Import();
        string path=Root+"Data/DayNight/Resources/DayNightSettings.asset";
        var cfg=DayNightSettings.Load();
        if(!cfg){cfg=ScriptableObject.CreateInstance<DayNightSettings>();AssetDatabase.CreateAsset(cfg,path);}
        layers=SortingLayer.layers.Select(l=>l.id).ToArray();
        var sprites=Object.FindObjectsByType<SpriteRenderer>();
        var moon=MilkMoonAssets.Load();
        unlit=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/Mat_PixelSprites.mat");
        lit=sprites.First(s=>s.sharedMaterial && s.sharedMaterial.shader.name.Contains("Sprite-Lit")).sharedMaterial;
        var root=GameObject.Find("Day and night") ?? new GameObject("Day and night");
        var world=Add<DayNightController>(root);
        world.sky=GameObject.Find("Global Light 2D").GetComponent<Light2D>();
        world.sky.targetSortingLayers=layers;
        var bulb=Frames("lamp_bulb_glow")[0];
        var cookie=Frames("lamp_light_cookie")[0];
        world.lamps=sprites.Where(s=>s.name=="lamp").OrderBy(s=>s.transform.position.x).ThenBy(s=>s.transform.position.y).Select(s=>{
            var lamp=Add<LampGlow>(s.gameObject);
            var point=s.transform.InverseTransformPoint(s.bounds.center+Vector3.up*s.bounds.size.y*.26f);
            lamp.bulb=Draw(s.transform,"Warm bulb",point,bulb);
            lamp.bulb.enabled=true;
            lamp.bulb.color=Color.clear;
            var light=lamp.lightSource=Add<Light2D>(Child(s.transform,"Lamplight",point));
            light.lightType=Light2D.LightType.Point;
            light.color=new Color32(242,193,78,255);
            light.pointLightOuterRadius=cfg.lampRadius;
            light.pointLightInnerRadius=.3f;
            light.falloffIntensity=.5f;
            light.lightCookieSprite=cookie;
            light.targetSortingLayers=layers;
            light.intensity=0;
            return lamp;
        }).ToArray();
        if(world.lamps.Length!=14)throw new Exception("Lamp count "+world.lamps.Length);
        world.panes=Frames("window_glow");
        var windows=new List<SpriteRenderer>();
        void Pane(Transform owner,Vector3 spot)
        {
            var r=Draw(owner,"Window warmth "+windows.Count,spot,world.panes[0]);
            r.color=Color.clear;
            windows.Add(r);
        }
        foreach(var s in sprites.Where(s=>new[]{"bakery","hall","flowers","cottage","inn","post","hearth"}.Contains(s.name)).OrderBy(s=>s.transform.position.x).ThenBy(s=>s.transform.position.y))
            foreach(float x in new[]{25f,72f}) Pane(root.transform,s.bounds.center+new Vector3((x-48)/16,-23.5f/16));
        Pane(root.transform,new Vector3(-5.5f,-.5f));
        Pane(root.transform,new Vector3(-3.5f,-.5f));
        foreach(var pane in windows.Skip(windows.Count-2))
        {
            pane.transform.localScale=Vector3.one*.5f;
            pane.transform.position+=Vector3.down*.0625f;
        }
        world.windows=windows.ToArray();
        world.birds=Sound(root.transform,"village_day_ambience_loop",true);
        world.crickets=Sound(root.transform,"village_night_ambience_loop",true);
        world.flies=Add<VillageFireflies>(root);
        world.flies.view=Camera.main;
        world.flies.pool=Enumerable.Range(0,14).Select(i=>{
            var f=Draw(root.transform,"Evening fly "+i,Vector3.zero,moon.firefly[0],5);
            f.enabled=false;f.transform.localScale=Vector3.one*.55f;return f;
        }).ToArray();
        var cow=Object.FindAnyObjectByType<CowInteractable>();
        var nc=Add<NightCow>(cow.gameObject);
        nc.cow=cow;
        Prompt(cow.panel,Object.FindAnyObjectByType<PlayerInteraction>(),Camera.main);
        nc.area=cow.GetComponent<BoxCollider2D>();
        nc.solid=cow.GetComponent<CapsuleCollider2D>();
        nc.art=cow.transform.Find("Friendly cow").GetComponent<SpriteRenderer>();
        nc.awakePose=nc.art.sprite;
        nc.sleep=Frames("village_cow_sleep");
        nc.hum=Sound(cow.transform,"cow_hum_loop",true,true);
        nc.chime=Sound(cow.transform,"cow_arrive_chime",false,true);
        var sourcePosition=cow.transform.position;
        sourcePosition.z=Object.FindAnyObjectByType<AudioListener>().transform.position.z;
        nc.hum.transform.position=nc.chime.transform.position=sourcePosition;
        nc.stars=Add<SparklePool>(Child(root.transform,"Cow sparkles",Vector3.zero));
        nc.stars.particles=Enumerable.Range(0,16).Select(i=>Draw(nc.stars.transform,"Star "+i,Vector3.zero,moon.sparkle,6)).ToArray();
        foreach(var r in nc.stars.particles)r.enabled=false;
        var sign=Draw(root.transform,"Pasture crescent",cow.transform.position+new Vector3(2.25f,-.25f),Frames("pasture_sign")[0]);
        sign.sharedMaterial=lit;
        var npc=Object.FindObjectsByType<NPC>().Single(n=>n.name=="Fern");
        var hints=Add<NpcNightDialogue>(npc.gameObject);
        hints.villager=npc;
        hints.day=Hint(npc.dialogue,"FernDay","Some nights I hear a cow humming out in the west meadow.");
        hints.night=Hint(npc.dialogue,"FernNight","The moon is out. She likes company tonight.");
        EditorSceneManager.MarkSceneDirty(village);
        EditorSceneManager.SaveScene(village);
        var home=EditorSceneManager.OpenScene("Assets/_Project/Scenes/home.unity",OpenSceneMode.Additive);
        SceneManager.SetActiveScene(home);
        var bed=home.GetRootGameObjects().FirstOrDefault(g=>g.name=="Bed rest")??new GameObject("Bed rest");
        bed.transform.position=new Vector3(4.5f,2.79f);
        var box=Add<BoxCollider2D>(bed);
        box.isTrigger=true;
        box.size=new Vector2(3.4f,3);
        var rest=Add<RestInteractable>(bed);
        rest.fade=home.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<LevelLoader>()).First(l=>l.transition);
        rest.chime=Sound(bed.transform,"rest_fade_chime",false);
        var canvas=Add<Canvas>(Child(bed.transform,"Rest canvas",Vector3.zero));
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=20;
        Add<PixelCanvas>(canvas.gameObject).canvas=canvas;
        Add<UnityEngine.UI.GraphicRaycaster>(canvas.gameObject);
        if(!rest.panel)
        {
            var menu=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/MilkMoonMenus.prefab"),canvas.transform);
            rest.panel=menu.GetComponentInChildren<ModalPanel>(true);
        }
        Prompt(rest.panel,home.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<PlayerInteraction>()).First(),
            home.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Camera>()).First());
        if(!home.GetRootGameObjects().Any(g=>g.GetComponentInChildren<EventSystem>(true)))
            new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        EditorSceneManager.MarkSceneDirty(home);
        EditorSceneManager.SaveScene(home);
        SceneManager.SetActiveScene(village);
        EditorSceneManager.CloseScene(home,true);
        AssetDatabase.SaveAssets();
        return "Authored "+world.lamps.Length+" lamps, "+windows.Count+" windows, cow, Fern and bed.";
    }
}
