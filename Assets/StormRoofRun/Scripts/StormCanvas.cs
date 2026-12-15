using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StormRoofRun
{
    // All positions use top-left 480x270 reference pixels. One reusable mesh and atlas.
    public sealed class StormCanvas : Graphic
    {
        [System.Serializable] public struct Part { public string name; public int x,y,w,h; }
        [System.Serializable] public class Sheet { public Part[] parts; }
        readonly Dictionary<string,Part> parts = new Dictionary<string,Part>();
        Texture2D atlas;
        VertexHelper mesh;
        public System.Action<StormCanvas> paint;
        public override Texture mainTexture => atlas;
        public static readonly Color Night=new Color32(35,46,56,255), Gold=new Color32(242,193,78,255),
            Pink=new Color32(229,107,127,255), Mint=new Color32(141,181,128,255),
            Brown=new Color32(74,47,39,255), Sky=new Color32(85,112,124,255);
        public static Color Fade(Color c,float a) { c.a=Mathf.Clamp01(a); return c; }

        public static StormCanvas Create(Transform parent,Texture2D atlas,TextAsset map,System.Action<StormCanvas> paint)
        {
            var go=new GameObject("Storm overlay",typeof(RectTransform),typeof(Canvas));
            go.transform.SetParent(parent,false);
            var root=go.GetComponent<Canvas>();
            root.renderMode=RenderMode.ScreenSpaceOverlay;
            root.sortingOrder=200;
            var layer=new GameObject("Storm artwork",typeof(RectTransform),typeof(CanvasRenderer),typeof(StormCanvas));
            var view=layer.GetComponent<StormCanvas>();
            var rect=view.rectTransform;
            rect.SetParent(go.transform,false);
            rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            view.raycastTarget=false;
            view.atlas=atlas;
            view.paint=paint;
            foreach(var p in JsonUtility.FromJson<Sheet>(map.text).parts) view.parts.Add(p.name,p);
            return view;
        }
        float scale,ox,oy;
        public Vector2 Pointer(Vector2 screen)
        {
            float s=Mathf.Min(Screen.width/480f,Screen.height/270f);
            return new Vector2(240+(screen.x-Screen.width*.5f)/s,135-(screen.y-Screen.height*.5f)/s);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (!atlas) return;
            mesh=vh;
            var rect=rectTransform.rect;
            scale=Mathf.Min(rect.width/480,rect.height/270);
            ox=rect.center.x-240*scale;
            oy=rect.center.y+135*scale;
            paint?.Invoke(this);
            mesh=null;
        }
        void Quad(float x,float y,float w,float bottomX,float bottomY,float bottomW,Color color,
                  float u,float v,float uw,float vh)
        {
            int i=mesh.currentVertCount;
            Color32 c=color;
            mesh.AddVert(new Vector3(ox+x*scale,oy-y*scale),c,new Vector2(u,v));
            mesh.AddVert(new Vector3(ox+(x+w)*scale,oy-y*scale),c,new Vector2(u+uw,v));
            mesh.AddVert(new Vector3(ox+(bottomX+bottomW)*scale,oy-bottomY*scale),c,new Vector2(u+uw,v-vh));
            mesh.AddVert(new Vector3(ox+bottomX*scale,oy-bottomY*scale),c,new Vector2(u,v-vh));
            mesh.AddTriangle(i,i+1,i+2); mesh.AddTriangle(i+2,i+3,i);
        }
        public void Strip(string key,float x,float y,float w,float bx,float by,float bw,Color c,float top=0,float height=1)
        {
            var p=parts[key];
            Quad(x,y,w,bx,by,bw,c,p.x/1024f,1-(p.y+top*p.h)/1024f,p.w/1024f,p.h*height/1024f);
        }
        public void Pic(string key,float x,float y,float w,float h,int frame=0,int frames=1,Color? tint=null)
        {
            var p=parts[key];
            Quad(x,y,w,x,y+h,w,tint??Color.white,(p.x+p.w*frame/frames)/1024f,1-p.y/1024f,p.w/frames/1024f,p.h/1024f);
        }
        public void Box(float x,float y,float w,float h,Color c)
        {
            var p=parts["white"];
            Quad(x,y,w,x,y+h,w,c,(p.x+1)/1024f,1-(p.y+1)/1024f,0,0);
        }
        public void Panel(float x,float y,float w,float h,Color c)
        {
            Box(x+2,y,w-4,h,c);Box(x,y+2,2,h-4,c);Box(x+w-2,y+2,2,h-4,c);
        }
        public void Text(string text,float x,float y,Color c,float size=1,bool center=true)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (center) x-=Mathf.Floor(text.Length*3*size);
            var p=parts["letters"];
            for(int i=0;i<text.Length;i++,x+=6*size)
            {
                int k=text[i]-32;
                if (k<=0||k>=96) continue;
                Quad(x,y,6*size,x,y+8*size,6*size,c,(p.x+k%16*6)/1024f,1-(p.y+k/16*8)/1024f,6/1024f,8/1024f);
            }
        }
        public void Weather(float time,float strength,float slow,bool flash)
        {
            for(int i=0;i<115*strength;i++)
            {
                float y=Mathf.Repeat(i*83+time*(154+i%6*19),290)-20;
                float x=Mathf.Repeat(i*139-y*.27f-time*41,480);
                Pic(slow>.5f?"rain_streak_long":"rain_streak",x,y,2,7+slow*10,tint:Fade(Color.white,.23f+i%4*.08f));
            }
            for(int i=0;i<12*strength;i++)
                Pic("leaf_debris",Mathf.Repeat(i*87-time*105,480),50+i*18+Mathf.Sin(i+time*4)*11,5,5,i%3,3);
            if(flash && time%8>7.8f) Box(0,0,480,270,Fade(Color.white,(8-time%8)*.84f));
        }
    }
}
