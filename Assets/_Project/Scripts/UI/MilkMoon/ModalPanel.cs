using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace MilkMoon
{
    public class ModalPanel:MonoBehaviour
    {
        public GameObject overlay;
        public TMP_Text heading,message,footer;
        public UnityEngine.UI.Image portrait;
        public UnityEngine.UI.Button[] buttons;
        public TMP_Text[] labels;
        public UnityEngine.UI.Image[] fills;
        public Slider[] sliders;
        Action[] actions;Action<int>[] adjustments;
        Action<float>[] sliderChanges;
        Action escape;
        int count,selected,openedFrame;
        bool priorNavigation;
        public bool IsOpen=>overlay.activeSelf;
        public AudioFeedback sound;
        void Awake()
        {
            actions=new Action[buttons.Length];adjustments=new Action<int>[buttons.Length];sliderChanges=new Action<float>[buttons.Length];
            for(int i=0;i<buttons.Length;i++){int index=i;buttons[i].onClick.AddListener(()=>Activate(index));sliders[i].onValueChanged.AddListener(value=>{Select(index);sliderChanges[index]?.Invoke(value);});}
            overlay.SetActive(false);
        }
        public void Show(string title,string text,int rows,Action onEscape,bool face=false)
        {
            if(actions==null)Awake();
            if(!IsOpen&&EventSystem.current!=null){priorNavigation=EventSystem.current.sendNavigationEvents;EventSystem.current.sendNavigationEvents=false;}
            overlay.SetActive(true);GameplayState.ModalOpen=true;heading.text=title;message.text=text;portrait.gameObject.SetActive(face);footer.text="ARROWS / TAB  Move     ENTER  Choose     ESC  Back";
            count=rows;selected=0;escape=onEscape;openedFrame=Time.frameCount;
            var card=(RectTransform)heading.transform.parent;
            float height=rows>=6?238:rows*22+124;
            card.sizeDelta=new Vector2(340,height);
            heading.rectTransform.anchoredPosition=new Vector2(0,height/2-24);
            message.rectTransform.anchoredPosition=new Vector2(0,height/2-59);
            portrait.rectTransform.anchoredPosition=new Vector2(-142,height/2-24);
            footer.rectTransform.anchoredPosition=new Vector2(0,-height/2+12);
            for(int i=0;i<buttons.Length;i++)((RectTransform)buttons[i].transform).anchoredPosition=new Vector2(0,height/2-94-i*(rows>=6?17:22));
            for(int i=0;i<buttons.Length;i++){buttons[i].gameObject.SetActive(i<rows);actions[i]=null;adjustments[i]=null;sliderChanges[i]=null;sliders[i].gameObject.SetActive(false);}
            Highlight();
        }
        public void Row(int i,string text,Action action,Action<int> adjust=null,float fill=-1,Action<float> change=null)
        {labels[i].text=text;actions[i]=action;adjustments[i]=adjust;sliderChanges[i]=change;sliders[i].gameObject.SetActive(fill>=0);if(fill>=0)sliders[i].SetValueWithoutNotify(fill);}
        public void Label(int i,string text,float fill=-1){labels[i].text=text;if(fill>=0)fills[i].fillAmount=fill;}
        public void Select(int index){selected=Mathf.Clamp(index,0,count-1);Highlight();}
        void Highlight()
        {
            for(int i=0;i<count;i++)
            {
                var focus=buttons[i].transform.Find("Focus");if(focus!=null)focus.gameObject.SetActive(i==selected);
            }
            if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(buttons[selected].gameObject);
        }
        void Activate(int i){if(Time.frameCount==openedFrame)return;selected=i;Highlight();if(sound!=null)sound.Play(sound.assets.click,.4f);actions[i]?.Invoke();}
        void Update()
        {
            if(!IsOpen||Time.frameCount==openedFrame)return;
            if(Input.GetKeyDown(KeyCode.Escape)){escape?.Invoke();return;}
            int move=Input.GetKeyDown(KeyCode.DownArrow)?1:Input.GetKeyDown(KeyCode.UpArrow)?-1:Input.GetKeyDown(KeyCode.Tab)?(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)?-1:1):0;
            if(move!=0){selected=(selected+move+count)%count;Highlight();}
            int adjust=Input.GetKeyDown(KeyCode.RightArrow)?1:Input.GetKeyDown(KeyCode.LeftArrow)?-1:0;
            if(adjust!=0)adjustments[selected]?.Invoke(adjust);
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))Activate(selected);
        }
        public void Close(){overlay.SetActive(false);GameplayState.ModalOpen=false;if(EventSystem.current!=null)EventSystem.current.sendNavigationEvents=priorNavigation;}
        void OnDisable(){if(overlay!=null&&overlay.activeSelf)Close();}
        public void Settings(Action back)
        {
            Show("A COMFORTABLE LULLABY","Timing and tap-only changes are for your next song.",7,back);
            Action refresh=null;
            refresh=()=>{
                Row(0,"Reduce glow   "+(MilkMoonSettings.ReduceGlow?"ON":"OFF"),()=>{MilkMoonSettings.ReduceGlow=!MilkMoonSettings.ReduceGlow;refresh();});
                Row(1,"Relaxed timing   "+(MilkMoonSettings.Relaxed?"ON":"OFF"),()=>{MilkMoonSettings.Relaxed=!MilkMoonSettings.Relaxed;refresh();});
                Row(2,"Tap-only   "+(MilkMoonSettings.TapOnly?"ON":"OFF"),()=>{MilkMoonSettings.TapOnly=!MilkMoonSettings.TapOnly;refresh();});
                Row(3,"Music   "+Mathf.RoundToInt(MilkMoonSettings.Music*100)+"%",()=>{},d=>{MilkMoonSettings.Music+=d*.05f;refresh();},MilkMoonSettings.Music,v=>{MilkMoonSettings.Music=Mathf.Round(v*20)/20;refresh();});
                Row(4,"Soft notes   "+Mathf.RoundToInt(MilkMoonSettings.Sfx*100)+"%",()=>{},d=>{MilkMoonSettings.Sfx+=d*.05f;refresh();},MilkMoonSettings.Sfx,v=>{MilkMoonSettings.Sfx=Mathf.Round(v*20)/20;refresh();});
                Row(5,"Night ambience   "+Mathf.RoundToInt(MilkMoonSettings.Ambience*100)+"%",()=>{},d=>{MilkMoonSettings.Ambience+=d*.05f;refresh();},MilkMoonSettings.Ambience,v=>{MilkMoonSettings.Ambience=Mathf.Round(v*20)/20;refresh();});
                Row(6,"Back",back);
            };refresh();
        }
    }
}
