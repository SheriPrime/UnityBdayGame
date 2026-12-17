using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using MilkMoon;

public static class BuildMilkMoon
{
    const string Root=ProjectAssetPaths.Root;
    static MilkMoonAssets a;
    static Material material;
    static Color Cream=new Color32(255,248,238,255), Butter=new Color32(242,193,78,255), Chocolate=new Color32(74,47,39,255);
    [Serializable] class ArtEntry {public string name,kind,alpha;public int[] size,frame;public int border,ppu;}
    [Serializable] class ArtManifest {public ArtEntry[] assets;}
    public static string Build()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Exit play before building Milk Moon.");
        var original=SceneManager.GetActiveScene();if(original.isDirty)throw new Exception("The open scene has unsaved edits; save them before rebuilding Milk Moon.");
        Directory.CreateDirectory(Root+"Data/MilkMoon/Resources");AssetDatabase.Refresh();Import();
        a=AssetDatabase.LoadAssetAtPath<MilkMoonAssets>(Root+"Data/MilkMoon/Resources/MilkMoonAssets.asset");
        if(a==null){a=ScriptableObject.CreateInstance<MilkMoonAssets>();AssetDatabase.CreateAsset(a,Root+"Data/MilkMoon/Resources/MilkMoonAssets.asset");}
        AssignAssets();
        material=AssetDatabase.LoadAssetAtPath<Material>(Root+"Art/Materials/Mat_PixelSprites.mat");
        if(material==null){material=new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));AssetDatabase.CreateAsset(material,Root+"Art/Materials/Mat_PixelSprites.mat");}
        var village=SceneManager.GetSceneByPath("Assets/_Project/Scenes/EnterLobby.unity");bool hadVillage=village.IsValid()&&village.isLoaded;
        if(!hadVillage)village=EditorSceneManager.OpenScene("Assets/_Project/Scenes/EnterLobby.unity",OpenSceneMode.Additive);
        SceneManager.SetActiveScene(village);
        var sourceLoader=Find<LevelLoader>(village);if(sourceLoader==null)throw new Exception("Village fade loader is missing.");
        var fadePrefab=PrefabUtility.SaveAsPrefabAsset(sourceLoader.gameObject,Root+"Prefabs/UI/MilkMoonFade.prefab");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
        BuildScene(fadePrefab);
        EditorSceneManager.SaveScene(scene,Root+"Scenes/MilkMoon.unity");
        SceneManager.SetActiveScene(village);BuildVillage(village,sourceLoader);
        EditorSceneManager.SaveScene(village);
        // All scenes that already have an item catalog must recognize the new item.
        var home=EditorSceneManager.OpenScene("Assets/_Project/Scenes/home.unity",OpenSceneMode.Additive);
        foreach(var root in home.GetRootGameObjects())foreach(var cat in root.GetComponentsInChildren<ItemDictionary>(true))SyncCatalog(cat);
        EditorSceneManager.SaveScene(home);EditorSceneManager.CloseScene(home,true);
        var scenes=EditorBuildSettings.scenes.ToList();if(!scenes.Any(s=>s.path==Root+"Scenes/MilkMoon.unity"))scenes.Add(new EditorBuildSettingsScene(Root+"Scenes/MilkMoon.unity",true));EditorBuildSettings.scenes=scenes.ToArray();
        EditorUtility.SetDirty(a);AssetDatabase.SaveAssets();EditorSceneManager.CloseScene(scene,true);
        if(original.IsValid()&&original.isLoaded)SceneManager.SetActiveScene(original);
        return "MilkMoon authored, village cow and catalogs wired, scene added to build.";
    }
    static T Find<T>(Scene scene) where T:Component => scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).FirstOrDefault();
    static void Import()
    {
        var manifest=Newtonsoft.Json.JsonConvert.DeserializeObject<ArtManifest>(File.ReadAllText(Root+"Data/MilkMoon/Manifests/ArtManifest.json"));
        var factory=new SpriteDataProviderFactories();factory.Init();
        foreach(var e in manifest.assets)
        {
            string path=ProjectAssetPaths.Art("MilkMoon", e.name);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=16;importer.filterMode=e.kind=="pixel"?FilterMode.Point:FilterMode.Bilinear;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.isReadable=false;importer.alphaIsTransparency=true;importer.maxTextureSize=2048;
            bool multi=e.size[0]!=e.frame[0]||e.size[1]!=e.frame[1];importer.spriteImportMode=multi?SpriteImportMode.Multiple:SpriteImportMode.Single;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteBorder=Vector4.one*e.border;importer.SetTextureSettings(settings);
            if(multi)
            {
                var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
                var capability=provider.GetDataProvider<ISpriteFrameEditCapability>();
                if(capability==null||!capability.GetEditCapability().HasCapability(EEditCapability.CreateAndDeleteSprite))throw new Exception("Sprite importer cannot slice "+path);
                var old=provider.GetSpriteRects();var rects=new List<SpriteRect>();int index=0;
                for(int y=e.size[1]-e.frame[1];y>=0;y-=e.frame[1])for(int x=0;x<e.size[0];x+=e.frame[0])
                {string name=e.name+"_"+(index++).ToString("D2");var prior=old.FirstOrDefault(r=>r.name==name);rects.Add(new SpriteRect{name=name,rect=new Rect(x,y,e.frame[0],e.frame[1]),alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=prior!=null?prior.spriteID:GUID.Generate()});}
                provider.SetSpriteRects(rects.ToArray());var names=provider.GetDataProvider<ISpriteNameFileIdDataProvider>();names.SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();
            }
            importer.SaveAndReimport();
        }
        foreach(var file in new[]{Root+"Audio/Music/MilkMoon",Root+"Audio/SFX/MilkMoon","Assets/MilkMoon/Audio"}.SelectMany(dir=>Directory.GetFiles(dir,"*.ogg")))
        {var importer=(AudioImporter)AssetImporter.GetAtPath(file);var settings=importer.defaultSampleSettings;settings.loadType=Path.GetFileName(file).StartsWith("BGM_")?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.8f;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;importer.defaultSampleSettings=settings;importer.SaveAndReimport();}
    }
    static Sprite S(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(ProjectAssetPaths.Art("MilkMoon", name));
    static Sprite[] Frames(string name)=>AssetDatabase.LoadAllAssetsAtPath(ProjectAssetPaths.Art("MilkMoon", name)).OfType<Sprite>().OrderBy(s=>s.name).ToArray();
    static AudioClip Audio(string name)=>AssetDatabase.LoadAssetAtPath<AudioClip>(ProjectAssetPaths.Audio("MilkMoon", name));
    static void AssignAssets()
    {
        a.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/UI/Fonts/NormalFontSDF.asset");
        a.cow=Frames("cow_sheet");a.firefly=Frames("firefly");a.fireflyBig=Frames("firefly_big");a.ringsHit=Frames("ring_hit_sheet");a.ripples=Frames("ripple_frames");a.stars=Frames("star_sheet");a.grass=Frames("grass_blades");a.buckets=Frames("bucket_sheet");
        a.arrows=new[]{S("arrow_up"),S("arrow_down"),S("arrow_left"),S("arrow_right")};a.ring=S("ring_idle");a.moon=S("moon");a.moonGlow=S("moon_glow");a.sky=S("sky_gradient");a.calmSky=S("sky_gradient_calm");a.farHill=S("hill_far");a.nearHill=S("hill_near");a.sparkle=S("sparkle");a.trail=S("firefly_trail");a.holdTrail=S("hold_trail_tile");a.bucketGlow=S("bucket_glow");a.milkDrop=S("milk_drop");a.milk=S("icon_milk");a.moonMilk=S("icon_moon_milk");a.card=S("ui_card_9slice");a.button=S("ui_button_9slice");a.barFrame=S("ui_calm_bar_frame");a.barFill=S("ui_calm_bar_fill");a.portrait=S("cow_portrait");
        string[] dirs={"up","down","left","right"};a.notesPerfect=dirs.Select(d=>Audio("note_"+d+"_perfect")).ToArray();a.notesGood=dirs.Select(d=>Audio("note_"+d+"_good")).ToArray();
        a.miss=Audio("miss_soft");a.tier=Audio("tier_up_chime");a.sigh=Audio("cow_sigh");a.fill=Audio("milk_fill");a.complete=Audio("bucket_complete");a.click=Audio("ui_click");a.confirm=Audio("ui_confirm");a.hold=Audio("hold_loop");a.crickets=Audio("crickets_loop");a.breeze=Audio("night_breeze_loop");
        a.song=AssetDatabase.LoadAssetAtPath<SongPattern>(Root+"Data/MilkMoon/SO_Lullaby.asset");if(a.song==null){a.song=ScriptableObject.CreateInstance<SongPattern>();AssetDatabase.CreateAsset(a.song,Root+"Data/MilkMoon/SO_Lullaby.asset");}
        a.song.GenerateDemoPattern();a.song.layers=new[]{Audio("mm_lullaby_base"),Audio("mm_lullaby_pad"),Audio("mm_lullaby_bass"),Audio("mm_lullaby_chimes")};EditorUtility.SetDirty(a.song);
        var error=a.song.Validate();if(error!=null)throw new Exception(error);
        var items=new[]{"Item","Milk","Wood","Wheat","BirthdayCake"}
            .Select(name=>AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Items/"+name+".prefab")).Select(g=>g.GetComponent<Item>()).Where(i=>i!=null).GroupBy(i=>i.itemID).Select(g=>g.First()).ToList();
        var moon=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Items/MoonMilk.prefab");
        if(moon==null)
        {
            int id=5;while(items.Any(i=>i.itemID==id))id++;
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(items.First(i=>i.itemID==2).gameObject);instance.name="Moon Milk";var item=instance.GetComponent<Item>();item.itemID=id;item.itemName="Moon Milk";item.quantity=1;item.maxStack=99;
            if(instance.TryGetComponent<SpriteRenderer>(out var sr))sr.sprite=a.moonMilk;if(instance.TryGetComponent<UnityEngine.UI.Image>(out var ui))ui.sprite=a.moonMilk;
            moon=PrefabUtility.SaveAsPrefabAsset(instance,Root+"Prefabs/Items/MoonMilk.prefab");UnityEngine.Object.DestroyImmediate(instance);
        }
        items.Add(moon.GetComponent<Item>());
        // Non-village scenes restore the entire bag through this catalog.
        items.AddRange(a.catalog?.Where(i=>i!=null && !items.Any(existing=>existing.itemID==i.itemID)).ToArray() ?? Array.Empty<Item>());
        a.catalog=items.ToArray();a.moonMilkId=moon.GetComponent<Item>().itemID;
    }
    static GameObject G(string name,Transform parent=null){var g=new GameObject(name);if(parent!=null)g.transform.SetParent(parent,false);return g;}
    static SpriteRenderer Sprite(string name,Sprite sprite,Vector3 pos,int order,Transform parent=null)
    {var g=G(name,parent);g.transform.localPosition=pos;var s=g.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sortingOrder=order;s.sharedMaterial=material;return s;}
    static AudioSource Source(string name,Transform parent,AudioClip clip=null,bool loop=false)
    {var s=G(name,parent).AddComponent<AudioSource>();s.playOnAwake=false;s.clip=clip;s.loop=loop;s.spatialBlend=0;return s;}
    static AnimatorController CowAnimator()
    {
        string path=Root+"Art/Animations/Cow/AC_Cow.controller";var existing=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);if(existing!=null)return existing;
        var controller=AnimatorController.CreateAnimatorControllerAtPath(path);
        string[] names={"Restless","Settled","Sleepy","Sigh","Lie"};
        for(int state=0;state<5;state++)
        {
            var clip=new AnimationClip{name=names[state],frameRate=state==0?3:2};int start=state==4?15:state*4,count=state==3?3:state==4?1:4;
            var keys=new ObjectReferenceKeyframe[count+1];for(int i=0;i<=count;i++)keys[i]=new ObjectReferenceKeyframe{time=i/clip.frameRate,value=a.cow[start+i%count]};
            AnimationUtility.SetObjectReferenceCurve(clip,new EditorCurveBinding{path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"},keys);
            var set=AnimationUtility.GetAnimationClipSettings(clip);set.loopTime=state<3;AnimationUtility.SetAnimationClipSettings(clip,set);AssetDatabase.CreateAsset(clip,Root+"Art/Animations/Cow/Anim_Cow"+names[state]+".anim");
            controller.layers[0].stateMachine.AddState(names[state]).motion=clip;
        }return controller;
    }
    static void BuildScene(GameObject fadePrefab)
    {
        var camera=G("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.transform.position=new Vector3(0,0,-10);camera.orthographic=true;camera.orthographicSize=8.4375f;camera.backgroundColor=new Color32(15,27,61,255);camera.clearFlags=CameraClearFlags.SolidColor;camera.allowHDR=camera.allowMSAA=false;camera.gameObject.AddComponent<AudioListener>();
        var pp=camera.gameObject.AddComponent<PixelPerfectCamera>();pp.assetsPPU=16;pp.refResolutionX=480;pp.refResolutionY=270;pp.cropFrame=PixelPerfectCamera.CropFrame.Windowbox;pp.gridSnapping=PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
        var data=camera.GetUniversalAdditionalCameraData();data.antialiasing=AntialiasingMode.None;data.renderPostProcessing=false;
        var manager=G("GameManager").AddComponent<MilkMoonGameManager>();manager.assets=a;
        var atmosphere=G("Atmosphere").AddComponent<SceneAtmosphere>();manager.atmosphere=atmosphere;atmosphere.assets=a;
        var background=G("Background").transform;
        Sprite("Night sky",a.sky,Vector3.zero,-100,background).transform.localScale=new Vector3(480,1,1);
        atmosphere.calmSky=Sprite("Calm sky",a.calmSky,Vector3.zero,-99,background);atmosphere.calmSky.transform.localScale=new Vector3(480,1,1);atmosphere.calmSky.color=new Color(1,1,1,0);
        atmosphere.moonGlow=Sprite("Moon glow",a.moonGlow,new Vector3(9.375f,5),-80,background);Sprite("Moon",a.moon,new Vector3(9.375f,5),-79,background);
        atmosphere.farHill=Sprite("Far meadow",a.farHill,new Vector3(0,-4),-70,background);atmosphere.nearHill=Sprite("Near meadow",a.nearHill,new Vector3(0,-5.3125f),-60,background);
        var random=new System.Random(42);atmosphere.stars=new SpriteRenderer[40];
        for(int i=0;i<40;i++){float x=(float)random.NextDouble()*28-14,y=(float)random.NextDouble()*8+.1f;if(x<-4&&y>3)y-=3;atmosphere.stars[i]=Sprite("Star "+i,a.stars[0],new Vector3(x,y),-85,background);}
        atmosphere.grass=new SpriteRenderer[48];for(int i=0;i<48;i++){
            float gx=(float)random.NextDouble()*29-14.5f,gy=-6-(float)random.NextDouble()*2;
            if(gx<-3&&gy<-6.3f)gy=-6.1f;
            if(gx>9&&gy<-6.3f)gy=-6.1f;
            atmosphere.grass[i]=Sprite("Grass "+i,a.grass[i%6],new Vector3(gx,gy),-50,background);
        }
        atmosphere.ambient=new SpriteRenderer[16];atmosphere.ambientGlows=new SpriteRenderer[16];
        for(int i=0;i<16;i++)
        {
            var fly=Sprite("Ambient firefly "+i,a.firefly[0],new Vector3((float)random.NextDouble()*27-13.5f,(float)random.NextDouble()*9-6),-40,background);
            atmosphere.ambient[i]=fly;
            var glow=Sprite("Soft glow",a.moonGlow,Vector3.zero,-41,fly.transform);glow.transform.localScale=Vector3.one*.16f;
            atmosphere.ambientGlows[i]=glow;
        }
        atmosphere.ripple=Sprite("Meadow tier glow",a.moonGlow,new Vector3(0,-5),-55,background);atmosphere.ripple.enabled=false;
        var cow=Sprite("Cow",a.cow[0],new Vector3(.25f,-2.4375f),0).gameObject;atmosphere.cow=cow.AddComponent<CowController>();atmosphere.cow.animator=cow.AddComponent<Animator>();atmosphere.cow.animator.runtimeAnimatorController=CowAnimator();
        var ringRoot=G("NoteRings").transform;var positions=new[]{new Vector3(0,1.25f),new Vector3(0,-5.8125f),new Vector3(-5.625f,-2.5f),new Vector3(6.25f,-2.5f)};
        var spots=new NoteSpot[4];
        for(int i=0;i<4;i++)
        {
            var g=G(((Direction)i).ToString(),ringRoot);g.transform.position=positions[i];var spot=g.AddComponent<NoteSpot>();spots[i]=spot;spot.direction=(Direction)i;spot.ring=Sprite("Ring",a.ring,Vector3.zero,10,g.transform);Sprite("Arrow",a.arrows[i],Vector3.zero,12,g.transform);
            spot.flare=Sprite("Warm hit",a.ringsHit[0],Vector3.zero,11,g.transform);spot.rippleA=Sprite("Ripple one",a.ripples[0],Vector3.zero,9,g.transform);spot.rippleB=Sprite("Ripple two",a.ripples[0],Vector3.zero,9,g.transform);spot.rippleFrames=a.ripples;spot.flare.enabled=spot.rippleA.enabled=spot.rippleB.enabled=false;
        }
        var spawner=G("FireflyPool").AddComponent<NoteSpawner>();manager.spawner=spawner;spawner.assets=a;spawner.spots=spots;spawner.pool=new Firefly[24];
        for(int i=0;i<24;i++)
        {
            var fly=G("Firefly "+i,spawner.transform).AddComponent<Firefly>();spawner.pool[i]=fly;
            fly.body=Sprite("Light",a.firefly[0],Vector3.zero,22,fly.transform);fly.glow=Sprite("Glow",a.moonGlow,Vector3.zero,20,fly.transform);fly.glow.transform.localScale=Vector3.one*.17f;
            fly.arrow=Sprite("Direction",a.arrows[0],new Vector3(0,.65f),21,fly.transform);
            fly.trail=G("Hold trail",fly.transform).AddComponent<LineRenderer>();fly.trail.sharedMaterial=material;fly.trail.positionCount=12;fly.trail.startWidth=.12f;fly.trail.endWidth=.03f;fly.trail.sortingOrder=18;fly.trail.enabled=false;fly.gameObject.SetActive(false);
        }
        var particles=G("Sparkles").AddComponent<SparklePool>();manager.sparkles=particles;particles.particles=new SpriteRenderer[80];for(int i=0;i<80;i++){particles.particles[i]=Sprite("Sparkle "+i,a.sparkle,Vector3.zero,25,particles.transform);particles.particles[i].enabled=false;}
        var audio=G("Audio").transform;var conductor=audio.gameObject.AddComponent<RhythmConductor>();manager.conductor=conductor;conductor.layers=new AudioSource[4];for(int i=0;i<4;i++)conductor.layers[i]=Source("Music layer "+i,audio);conductor.crickets=Source("Crickets",audio,a.crickets,true);conductor.breeze=Source("Breeze",audio,a.breeze,true);
        var feedback=audio.gameObject.AddComponent<AudioFeedback>();manager.feedback=feedback;feedback.assets=a;feedback.voices=new AudioSource[12];for(int i=0;i<12;i++)feedback.voices[i]=Source("Soft note "+i,audio);feedback.holdSource=Source("Held note",audio,a.hold,true);
        var ui=CanvasRoot();manager.hud=BuildHud(ui);manager.panel=BuildPanel(ui);manager.panel.sound=feedback;
        var fade=(GameObject)PrefabUtility.InstantiatePrefab(fadePrefab);manager.loader=fade.GetComponent<LevelLoader>();
        foreach(var c in fade.GetComponentsInChildren<Canvas>(true))c.sortingOrder=100;
    }
    static RectTransform Rect(string name,Transform parent,Vector2 pos,Vector2 size)
    {var g=new GameObject(name,typeof(RectTransform));var rt=(RectTransform)g.transform;rt.SetParent(parent,false);rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);rt.sizeDelta=size;rt.anchoredPosition=pos;return rt;}
    static UnityEngine.UI.Image Image(string name,Transform parent,Sprite sprite,Vector2 pos,Vector2 size,Color? color=null)
    {var rt=Rect(name,parent,pos,size);var image=rt.gameObject.AddComponent<UnityEngine.UI.Image>();image.sprite=sprite;image.raycastTarget=false;image.color=color??Color.white;return image;}
    static TextMeshProUGUI Text(string name,Transform parent,string text,Vector2 pos,Vector2 size,float fontSize,Color color,TextAlignmentOptions align=TextAlignmentOptions.Left)
    {var rt=Rect(name,parent,pos,size);var t=rt.gameObject.AddComponent<TextMeshProUGUI>();t.font=a.font;t.fontSize=fontSize;t.wordSpacing=20;t.text=text;t.color=color;t.alignment=align;t.raycastTarget=false;t.textWrappingMode=TextWrappingModes.Normal;return t;}
    static RectTransform CanvasRoot()
    {
        var g=G("MilkMoonCanvas");var canvas=g.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=20;g.AddComponent<GraphicRaycaster>();g.AddComponent<PixelCanvas>().canvas=canvas;
        if(Find<EventSystem>(SceneManager.GetActiveScene())==null){var e=G("EventSystem");e.AddComponent<EventSystem>();e.AddComponent<StandaloneInputModule>();}
        return Rect("Logical480x270",g.transform,Vector2.zero,new Vector2(480,270));
    }
    static HudController BuildHud(RectTransform root)
    {
        var hud=root.gameObject.AddComponent<HudController>();hud.assets=a;
        Text("Title",root,"MILK MOON",new Vector2(-147,111),new Vector2(154,16),10,Butter);
        Text("Calm",root,"Calm",new Vector2(-207,94),new Vector2(34,14),9,Cream);
        Image("Calm track",root,a.barFrame,new Vector2(-145,94),new Vector2(100,8));hud.calmFill=Image("Calm fill",root,a.barFill,new Vector2(-145,94),new Vector2(100,8));hud.calmFill.type=UnityEngine.UI.Image.Type.Filled;hud.calmFill.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;hud.calmFill.fillOrigin=0;
        hud.percent=Text("Percent",root,"15%",new Vector2(-72,94),new Vector2(38,14),10,Cream);
        Text("Combo label",root,"Combo",new Vector2(-200,74),new Vector2(48,15),9,Cream);hud.combo=Text("Combo",root,"x0",new Vector2(-159,74),new Vector2(38,16),13,Butter);
        hud.tierCaption=Text("Tier caption",root,"A little lullaby",new Vector2(-152,56),new Vector2(144,12),7,Cream);
        hud.status=Text("Pause hint",root,"ESC  A moment to rest",new Vector2(158,113),new Vector2(130,12),7,Cream,TextAlignmentOptions.Right);
        hud.hint=Text("Tutorial",root,"Press the matching key when a firefly reaches its ring.",new Vector2(-132,-113),new Vector2(184,25),7,Cream);
        hud.intro=Text("Intro",root,"Hum her a lullaby.",new Vector2(0,80),new Vector2(220,22),12,Cream,TextAlignmentOptions.Center);
        hud.bucketGlow=Image("Bucket glow",root,a.bucketGlow,new Vector2(192,-84),new Vector2(64,64));hud.bucket=Image("Milk bucket",root,a.buckets[0],new Vector2(192,-84),new Vector2(48,48));Text("Bucket label",root,"Milk bucket",new Vector2(192,-115),new Vector2(70,12),8,Cream,TextAlignmentOptions.Center);
        var positions=new[]{new Vector2(0,-8),new Vector2(54,-93),new Vector2(-90,-66),new Vector2(100,-66)};var labels=new[]{"W / Up","S / Down","A / Left","D / Right"};hud.keys=new TMP_Text[4];for(int i=0;i<4;i++)hud.keys[i]=Text("Key "+i,root,labels[i],positions[i],new Vector2(64,12),8,Cream,TextAlignmentOptions.Center);
        hud.hitText=new TMP_Text[4];hud.hitRoots=new RectTransform[4];for(int i=0;i<4;i++){var t=Text("Hit text "+i,root,"Perfect!",Vector2.zero,new Vector2(100,18),12,Butter,TextAlignmentOptions.Center);hud.hitText[i]=t;hud.hitRoots[i]=t.rectTransform;t.enabled=false;}
        return hud;
    }
    static ModalPanel BuildPanel(RectTransform root)
    {
        var panel=G("Menus",root).AddComponent<ModalPanel>();var overlay=Image("Dimmed meadow",root,null,Vector2.zero,new Vector2(480,270),new Color(15/255f,27/255f,61/255f,.75f));panel.overlay=overlay.gameObject;overlay.raycastTarget=true;
        var card=Image("Cream card",overlay.transform,a.card,Vector2.zero,new Vector2(340,238));card.type=UnityEngine.UI.Image.Type.Sliced;
        panel.heading=Text("Heading",card.transform,"A LITTLE LULLABY",new Vector2(0,96),new Vector2(304,20),12,Chocolate,TextAlignmentOptions.Center);
        panel.message=Text("Message",card.transform,"",new Vector2(0,61),new Vector2(302,48),8,Chocolate,TextAlignmentOptions.Center);
        panel.portrait=Image("Cow portrait",card.transform,a.portrait,new Vector2(-142,95),new Vector2(24,24));panel.portrait.gameObject.SetActive(false);
        panel.footer=Text("Keyboard guide",card.transform,"",new Vector2(0,-107),new Vector2(314,14),6,Chocolate,TextAlignmentOptions.Center);
        panel.buttons=new UnityEngine.UI.Button[8];panel.labels=new TMP_Text[8];panel.fills=new UnityEngine.UI.Image[8];panel.sliders=new Slider[8];
        for(int i=0;i<8;i++)
        {
            var img=Image("Choice "+i,card.transform,a.button,new Vector2(0,26-i*17),new Vector2(288,15));img.type=UnityEngine.UI.Image.Type.Sliced;img.raycastTarget=true;
            var b=img.gameObject.AddComponent<UnityEngine.UI.Button>();b.targetGraphic=img;var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=Color.white;colors.pressedColor=new Color32(249,227,180,255);colors.selectedColor=Color.white;colors.fadeDuration=.1f;b.colors=colors;var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;panel.buttons[i]=b;var outline=img.gameObject.AddComponent<UnityEngine.UI.Outline>();outline.effectColor=Butter;outline.effectDistance=Vector2.one;outline.useGraphicAlpha=false;outline.enabled=false;
            var track=Image("Volume slider",img.transform,null,new Vector2(0,-4),new Vector2(274,6),Color.clear);track.raycastTarget=true;
            var fill=Image("Slider fill",track.transform,a.barFill,Vector2.zero,new Vector2(274,2));fill.type=UnityEngine.UI.Image.Type.Filled;fill.fillMethod=UnityEngine.UI.Image.FillMethod.Horizontal;panel.fills[i]=fill;
            var handle=Image("Handle",track.transform,null,Vector2.zero,new Vector2(3,4),Cream);
            var slider=track.gameObject.AddComponent<Slider>();slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.navigation=nav;slider.minValue=0;slider.maxValue=1;panel.sliders[i]=slider;
            // Slider drives stretch anchors; offsets must describe padding, not the original size.
            fill.rectTransform.sizeDelta=new Vector2(0,-4);handle.rectTransform.sizeDelta=new Vector2(3,-2);
            panel.labels[i]=Text("Label",img.transform,"",Vector2.zero,new Vector2(276,14),8,Chocolate,TextAlignmentOptions.Center);FocusFrame(b);
        }
        overlay.gameObject.SetActive(false);return panel;
    }
    static void FocusFrame(UnityEngine.UI.Button button)
    {
        if(button.transform.Find("Focus")!=null)return;
        var root=Rect("Focus",button.transform,Vector2.zero,new Vector2(294,21));
        Image("Top",root,null,new Vector2(0,10),new Vector2(294,1),Butter);
        Image("Bottom",root,null,new Vector2(0,-10),new Vector2(294,1),Butter);
        Image("Left",root,null,new Vector2(-146.5f,0),new Vector2(1,19),Butter);
        Image("Right",root,null,new Vector2(146.5f,0),new Vector2(1,19),Butter);
        root.gameObject.SetActive(false);
    }
    static void SyncCatalog(ItemDictionary catalog){foreach(var item in a.catalog)if(!catalog.itemPrefabs.Any(i=>i!=null&&i.itemID==item.itemID))catalog.itemPrefabs.Add(item);EditorUtility.SetDirty(catalog);}
    static void BuildVillage(Scene scene,LevelLoader loader)
    {
        foreach(var root in scene.GetRootGameObjects())foreach(var catalog in root.GetComponentsInChildren<ItemDictionary>(true))SyncCatalog(catalog);
        if(Find<CowInteractable>(scene)!=null)
        {
            var existing=Find<CowInteractable>(scene);
            existing.GetComponentInChildren<SpriteRenderer>().sortingLayerName="player";
            var oldCanvas=existing.panel.GetComponentInParent<Canvas>();
            if(oldCanvas==null||oldCanvas.name!="MilkMoonCanvas")throw new Exception("Unexpected village menu owner; refusing to replace it.");
            var refreshed=CanvasRoot();
            var forager=Find<CocoaCave.ForagerInteractable>(scene);
            if(forager!=null && forager.panel!=null && forager.panel.transform.IsChildOf(oldCanvas.transform))
                forager.panel.transform.parent.SetParent(refreshed.parent,false);
            UnityEngine.Object.DestroyImmediate(oldCanvas.gameObject);
            existing.panel=BuildPanel(refreshed);
            PrefabUtility.SaveAsPrefabAsset(refreshed.gameObject,Root+"Prefabs/UI/MilkMoonMenus.prefab");
            return;
        }
        var g=G("Milk Moon Cow");g.transform.position=new Vector3(-26.5f,.25f,0);var cow=g.AddComponent<CowInteractable>();cow.assets=a;cow.loader=loader;
        var sprite=Sprite("Friendly cow",S("village_cow"),Vector3.zero,-2,g.transform);
        sprite.sortingLayerName="player";sprite.transform.localScale=Vector3.one*.5f;
        var collider=g.AddComponent<BoxCollider2D>();collider.isTrigger=true;collider.size=new Vector2(2.75f,2.1f);
        var body=g.AddComponent<CapsuleCollider2D>();
        body.direction=CapsuleDirection2D.Horizontal;body.size=new Vector2(1.8f,.94f);
        var anchor=G("Return beside cow",g.transform);anchor.transform.localPosition=new Vector3(0,-1.25f,0);cow.returnAnchor=anchor.transform;
        var rootUI=CanvasRoot();cow.panel=BuildPanel(rootUI);
        var bridge=g.AddComponent<VillageMoonBridge>();bridge.assets=a;bridge.cow=cow;
        PrefabUtility.SaveAsPrefabAsset(cow.panel.overlay.transform.parent.gameObject,Root+"Prefabs/UI/MilkMoonMenus.prefab");
    }
}
