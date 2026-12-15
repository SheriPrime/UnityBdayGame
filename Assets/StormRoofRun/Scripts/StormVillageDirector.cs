using UnityEngine;
using static StormRoofRun.StormCanvas;

namespace StormRoofRun
{
    public sealed class StormVillageDirector : MonoBehaviour, IInteractable
    {
        public StormLibrary library;
        public Honeywick.HoneywickLife village;
        public LevelLoader loader;
        public SpriteRenderer neighbour;
        public Vector2 roamRange=new Vector2(30,40);
        InventoryController bag;
        ChoppingSystem chopping;
        StormCanvas view;
        StormSound sound;
        float threshold,elapsed,film,held;
        bool ready,playing,leaving,focused=true,ownsModal;
        float sway;
        Vector3 decorOrigin;
        Transform decor;
        StormSave Data => GameSession.Data.storm;

        void OnEnable()=>SaveController.Restored+=Restore;
        void OnDisable()
        {
            SaveController.Restored-=Restore;
            if(bag) bag.Changed-=Deliver;
            if(ownsModal) GameplayState.ModalOpen=false;
            if(decor)decor.localPosition=decorOrigin;
        }
        void Restore(SaveController saver)
        {
            if(saver.gameObject.scene!=gameObject.scene)return;
            if(bag)bag.Changed-=Deliver;
            bag=FindAnyObjectByType<InventoryController>();
            if(!bag)return;
            bag.Changed+=Deliver;
            Deliver();
            if(Data.pending>0)
            {
                GameSession.Save();
                itemPickupUiController.instance?.ShowPopup("Seeds saved! Make room in your bag.",library.seeds);
            }
            neighbour.gameObject.SetActive(Data.introduced);
            ready=true;
        }
        void Deliver()
        {
            int n=Data.Deliver(bag);
            if(n==0)return;
            GameSession.Save();
            itemPickupUiController.instance?.ShowPopup("Wheat Seeds x"+n,library.seeds);
            sound?.Play("seeds_gain");
        }
        void Awake()
        {
            StormOptions.Load();
            neighbour.sortingLayerName="player";
            neighbour.sprite=library.keeper;
            neighbour.transform.localScale=Vector3.one*.55f;
            neighbour.GetComponent<BoxCollider2D>().size=Vector2.one*4.6f;
            threshold=Random.Range(roamRange.x,roamRange.y);
            chopping=FindAnyObjectByType<ChoppingSystem>();
            var layer=village ? village.transform.Find("Wind garden")?.gameObject : GameObject.Find("decor");
            if(layer&&!layer.GetComponent<Collider2D>())
            {
                decor=layer.transform;
                decorOrigin=decor.localPosition;
            }
            view=StormCanvas.Create(transform,library.atlas,library.map,Draw);
            sound=new StormSound(gameObject,library,true);
            if(Data.introduced||village)sound.Mix(0,0,0);
            neighbour.gameObject.SetActive(Data.introduced);
        }
        public string GetInteractPrompt()=>Data.introduced?"E  Thanks, friend! Fix roofs again?":"";
        public void Interact()
        {
            if(Data.introduced&&!GameplayState.WorldInputBlocked) Travel();
        }
        void Travel()
        {
            if(leaving||GameplayState.Transitioning)return;
            Data.introduced=true;
            loader.LoadScene("RoofRun");
            leaving=GameplayState.Transitioning;
            if(leaving)
            {
                loader.transition.GetComponentInParent<Canvas>().sortingOrder=300;
                sound.Mix(0,0,0);
            }
            else
            {
                Data.introduced=false;
                playing=ownsModal=GameplayState.ModalOpen=false;
                elapsed=film=held=0;
            }
        }
        void OnApplicationFocus(bool active)=>focused=active;
        void Update()
        {
            if(!ready||leaving||Data.introduced||!focused)return;
            if(!playing&&village&&!village.Visiting)
            {
                if(view.enabled)
                {
                    view.enabled=false;
                    sound.Mix(0,0,0);
                    if(decor)decor.localPosition=decorOrigin;
                }
                return;
            }
            if(!view.enabled)view.enabled=true;
            if(!playing&&(GameplayState.WorldInputBlocked||(chopping&&chopping.IsChopping)))return;
            if(Input.GetKeyDown(KeyCode.F1))StormOptions.Toggle(0);
            if(Input.GetKeyDown(KeyCode.F2))StormOptions.Toggle(1);
            float dt=Time.deltaTime;
            sway+=dt;
            if(!playing)
            {
                elapsed+=dt;
                if(elapsed>=threshold)
                {
                    playing=ownsModal=GameplayState.ModalOpen=true;
                    sound.Play("hurricane_cutscene_swell");
                    sound.Play("distant_thunder_a");
                }
            }
            else
            {
                bool skip=Input.GetKey(KeyCode.Space);
#if ENABLE_INPUT_SYSTEM
                skip|=UnityEngine.InputSystem.Keyboard.current?.spaceKey.isPressed==true;
#endif
                if(AdvanceFilm(dt,skip)){Travel();return;}
            }
            float buildup=Mathf.InverseLerp(threshold*.7f,threshold,elapsed);
            sound.Mix(0,buildup*.55f+Mathf.Min(.45f,film),1);
            if(buildup>0||playing)
            {
                if(decor)decor.localPosition=decorOrigin+Vector3.right*(Mathf.Round(Mathf.Sin(sway*7)*buildup*2)/16);
                view.SetVerticesDirty();
            }
        }
        bool AdvanceFilm(float dt,bool skip)
        {
            film+=dt;
            held=skip?held+dt:0;
            return film>=7||held>=1;
        }
        void Draw(StormCanvas c)
        {
            if(!ready||Data.introduced&&!playing)return;
            float t=Mathf.InverseLerp(threshold*.7f,threshold,elapsed);
            float intensity=Mathf.Clamp01(film);
            c.Box(-500,-500,1480,1270,Fade(Night,t*.36f+intensity*.39f));
            for(int i=0;i<14*t;i++)
                c.Pic("leaf_debris",Mathf.Repeat(i*59-(elapsed+film)*68,480),25+i*17+6*Mathf.Sin(elapsed*4+i),5,5,i%3,3);
            if(!playing)
            {
                if(t>0)
                {
                    c.Panel(88,242,304,18,Night);
                    c.Text(StormOptions.Reduced?"F1  Flashes off":"F1  Reduce flashing",169,247,Color.white);
                    c.Text(StormOptions.Still?"F2  Shake off":"F2  Reduce shake",317,247,Color.white);
                }
                return;
            }
            c.Box(0,0,480,270,Fade(Sky,intensity));
            c.Box(0,169,480,101,Fade(Night,intensity));
            float shake=StormOptions.Still?0:Mathf.Sin(film*31)*1.4f;
            c.Pic("cloud_layer_a",0,0,480,90,tint:Fade(Color.white,intensity));
            c.Pic("far_village",0,66,480,120,tint:Fade(Color.white,intensity));
            // Layers of rotating cloud and airborne straw form the hurricane funnel.
            for(int i=0;i<19;i++)
            {
                float x=204+38*Mathf.Sin(film*1.2f)+i*1.9f;
                float w=130-5*i;
                float y=18+i*5;
                c.Panel(x-w*.5f,y,w,8,Fade(i%3==0?Sky:Night,intensity*.85f));
                float spin=film*6+i*.48f;
                c.Panel(x+Mathf.Cos(spin)*w*.37f-8,y,16,2,Fade(Color.white,intensity*.38f));
            }
            for(int i=0;i<5;i++)
            {
                float x=i*105-15+shake, y=91+12*(i%2);
                c.Pic("house",x,y,108,134,tint:Fade(Color.white,intensity));
                if(film>1.1f+i*.18f)c.Pic("crack_set_b",x+12,y+18,83,30);
            }
            for(int i=0;i<54;i++)
            {
                float a=Mathf.Repeat(film*1.1f+i*.143f,1);
                c.Pic("thatch_piece",i%5*105+48-a*154,114-a*130+8*Mathf.Sin(i+a*9),12,9,i%3,3);
            }
            c.Weather(film,1,0,!StormOptions.Reduced);
            if(!StormOptions.Reduced&&film>1.3f&&film<1.48f)c.Box(0,0,480,270,Fade(Color.white,.18f));
            c.Box(0,0,480,19,Night);c.Box(0,247,480,23,Night);
            if(film>2)
            {
                c.Panel(40,178,400,60,Brown);c.Panel(42,180,396,56,Night);
                c.Pic("villager_portrait",49,183,48,48);
                c.Text("Village neighbours",106,190,Gold,1,false);
                c.Text(film<4?"The roofs! The wind is lifting the tiles!":"Please help us fix the roofs, friend!",106,211,Color.white,1,false);
            }
            c.Text("Hold SPACE to skip",406,255,Color.white);
            c.Box(352,265,108*held,2,Gold);
        }
    }
}
