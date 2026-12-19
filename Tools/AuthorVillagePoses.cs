using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Honeywick;

// Bake pixel poses once in the Editor. Coordinates are measured from the top left of the original PNG.
public static class AuthorVillagePoses
{
    const string Folder="Assets/_Project/Art/Sprites/";
    static readonly int[] swing={2,1,0,-1,-2,-1,0,1};
    static readonly int[] lift={0,0,0,0,0,1,2,1};
    static readonly string[] labels={"Idle","Down","Across","Up"};
    const int Pad=4;
    sealed class Painter
    {
        readonly Texture2D source=new Texture2D(2,2);
        readonly bool hen,keeper,forager;
        readonly int w,h;
        public readonly int width,height;
        public readonly Texture2D sheet;
        int ox,oy;

        public Painter(string path,string actor)
        {
            source.LoadImage(File.ReadAllBytes(path));
            hen=actor=="chicken";
            keeper=actor=="Roof keeper";
            forager=actor=="Cocoa forager";
            w=hen?16:source.width;
            h=source.height;
            width=w+Pad*2;
            height=h+Pad*2;
            sheet=new Texture2D(width*8,height*4,TextureFormat.RGBA32,false){
                name=actor+" poses",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            sheet.SetPixels32(new Color32[sheet.width*sheet.height]);
        }

        Color Ink(int x,int y)=>source.GetPixel(x,h-1-y);
        void Dot(int x,int y,Color c)=>sheet.SetPixel(ox+x,oy-y,c);
        void Fill(int x,int y,int wide,int high,Color c)
        {
            for(int j=y;j<y+high;j++)
                for(int i=x;i<x+wide;i++)Dot(i,j,c);
        }
        void Copy(int x,int y,int wide,int high,int dx,int dy)
        {
            for(int j=y;j<y+high;j++)
                for(int i=x;i<x+wide;i++)
                {
                    var c=Ink(i,j);
                    if(c.a>.5f)Dot(i+dx,j+dy,c);
                }
        }

        void Hen(int f,bool walk,bool blink,int rise)
        {
            var line=Ink(4,14);
            var gold=Ink(6,15);
            if(!walk&&rise==1)
            {
                Copy(16,0,16,16,-16,0);
                // Dip the head toward the ground while keeping the toes planted.
                Fill(8,0,8,7,Color.clear);
                Copy(24,0,8,8,-15,3);
                if(blink)Dot(12,8,Ink(10,5));
                return;
            }
            int nod=walk?-(f/2%2):0;
            Copy(0,0,16,14,0,nod);
            if(blink)Dot(11,4,Ink(10,4));
            for(int leg=0;leg<2;leg++)
            {
                int k=(f+leg*4)%8;
                int x=3+leg*5+(walk?swing[k]:0);
                int y=15-(walk&&lift[k]>0?1:0);
                Fill(x,13+nod,2,y-12-nod,line);
                Fill(x+1,y,3,1,gold);
                Dot(x+1,y-1,Ink(5,15));
            }
        }

        void Person(int row,int f,int rise,bool blink)
        {
            bool walk=row!=0,side=row==2,back=row==3;
            int feet=keeper?38:forager?32:23;
            int neck=keeper?23:forager?22:18;
            int mid=w/2;
            int lean=walk&&!side?Math.Sign(swing[f]):0;
            int dy=-rise;
            var outline=Ink(keeper?8:forager?9:6,h-3);
            var fur=Ink(keeper?13:forager?7:5,keeper?10:forager?16:12);
            var cloth=Ink(keeper?10:forager?13:6,keeper?28:forager?29:19);

            // Stance foot travels backwards at the speed of the ground. The other foot clears it.
            for(int leg=0;leg<2;leg++)
            {
                int k=(f+4*leg)%8;
                int x=leg*mid;
                int shift=side?swing[k]*(keeper||forager?2:1):0;
                int up=walk?lift[k]:0;
                if(walk&&!side&&swing[k]==2)up=back?1:-1;
                if(walk)
                {
                    int hip=keeper?8:forager?9:6;
                    if(leg==1)hip=w-hip-5;
                    Fill(hip+shift,feet-1-rise,5,2+rise,outline);
                }
                Copy(x,feet,mid,h-feet,shift,-up);
                if(up<0)Copy(x,feet,mid,1,shift,0);
            }
            // Extend the hem over the hip joint when the shoulders rise.
            Copy(0,feet-1,w,1,0,0);
            Copy(0,neck,w,feet-neck,0,dy);
            if(back)
            {
                if(keeper)Fill(10,29+dy,12,9,cloth);
                else if(forager)Fill(10,24+dy,12,7,cloth);
                else Fill(9,20+dy,5,3,cloth);
            }
            if(!forager&&!keeper)
            {
                // Cuffs and paws swing opposite the leading foot.
                for(int leg=0;leg<2;leg++)
                {
                    int reach=walk?swing[(f+leg*4)%8]:0;
                    int x=leg==0?3:16;
                    if(side)x=leg==0?6-reach:16;
                    int y=20+dy+reach/2;
                    Fill(x,y,4,4,outline);
                    Fill(x+1,y,2,1,cloth);
                    Fill(x+1,y+1,2,2,fur);
                }
            }
            else if(walk)
            {
                int y=keeper?28:24;
                int size=keeper?7:5;
                int x=keeper?3:6;
                Copy(x,y,6,size,side?-Math.Sign(swing[f]):0,dy+swing[f]/2);
                Copy(w-x-6,y,6,size,0,dy-swing[f]/2);
            }

            // Keep the original hat, ears and silhouette. Turn the face within that silhouette.
            Copy(0,0,w,neck,lean,dy);
            if(back&&forager)
            {
                Fill(9+lean,13+dy,14,9,fur);
                Fill(11+lean,21+dy,10,2,fur);
                Fill(10,24+dy,12,6,cloth);
                return;
            }
            int eyeY=forager?15:11;
            int left=keeper?10:forager?11:7;
            int right=keeper?20:forager?18:15;
            int eyeH=keeper?4:3;
            if(blink)
            {
                foreach(int x in new[]{left,right})
                {
                    Fill(x,eyeY+dy,2,eyeH,Ink(x-1,eyeY));
                    Fill(x-1,eyeY+dy+eyeH-1,3,1,Ink(x,eyeY));
                }
            }
            if(back||side)
            {
                for(int y=eyeY;y<neck;y++)
                {
                    int lo=keeper?8:forager?9:5;
                    int hi=keeper?24:forager?22:18;
                    if(y>=neck-2){lo++;hi--;}
                    for(int x=lo;x<hi;x++)
                    {
                        var c=side&&x>=lo+2?Ink(x-2,y):fur;
                        Dot(x+lean,y+dy,c);
                    }
                }
                if(side)Fill(right+1,eyeY+dy,2,eyeH,Ink(right,eyeY));
            }
        }

        public void Draw()
        {
            for(int row=0;row<4;row++)
                for(int f=0;f<(row==0?4:8);f++)
                {
                    ox=f*width+Pad;
                    oy=(4-row)*height-1-Pad;
                    int rise=row==0?f%2:(f%4==1||f%4==2?1:0);
                    if(hen)Hen(f,row!=0,row==0&&f>=2,rise);
                    else Person(row,f,rise,row==0&&f>=2);
                }
            sheet.Apply();
            UnityEngine.Object.DestroyImmediate(source);
        }
    }
    static Painter Paint(VillageRoamer npc)
    {
        string path=npc.name=="Roof keeper"?Folder+"StormRoofRun/RoofKeeper.png":AssetDatabase.GetAssetPath(npc.art.sprite);
        var painter=new Painter(path,npc.name);
        painter.Draw();
        return painter;
    }

    public static void Preview()
    {
        foreach(var npc in UnityEngine.Object.FindObjectsByType<VillageRoamer>(FindObjectsInactive.Include))
        {
            var p=Paint(npc);
            File.WriteAllBytes("/tmp/poses-"+npc.name+".png",p.sheet.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(p.sheet);
        }
    }

    public static void Bake()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.name!="EnterLobby"||scene.isDirty||Application.isPlaying)throw new Exception("Open saved EnterLobby in edit mode");
        if(!AssetDatabase.IsValidFolder(Folder+"VillagePoses"))
            AssetDatabase.CreateFolder(Folder.TrimEnd('/'),"VillagePoses");
        foreach(var npc in UnityEngine.Object.FindObjectsByType<VillageRoamer>(FindObjectsInactive.Include))
        {
            string path=VillageRoamerEditor.PosePath(npc.name);
            var data=AssetDatabase.LoadAssetAtPath<VillagePoses>(path);
            var p=Paint(npc);
            if(data)
            {
                var old=data.idle[0].texture;
                if(old.width!=p.sheet.width||old.height!=p.sheet.height)throw new Exception("Source size changed");
                old.SetPixels32(p.sheet.GetPixels32());
                old.Apply();
                EditorUtility.SetDirty(old);
                UnityEngine.Object.DestroyImmediate(p.sheet);
            }
            else
            {
                data=ScriptableObject.CreateInstance<VillagePoses>();
                AssetDatabase.CreateAsset(data,path);
                AssetDatabase.AddObjectToAsset(p.sheet,data);
                Sprite[] Row(int row)
                {
                    var frames=new Sprite[row==0?4:8];
                    for(int f=0;f<frames.Length;f++)
                    {
                        var rect=new Rect(f*p.width,(3-row)*p.height,p.width,p.height);
                        var frame=Sprite.Create(p.sheet,rect,Vector2.one*.5f,16,0,SpriteMeshType.FullRect);
                        frame.name=labels[row]+" "+f;
                        AssetDatabase.AddObjectToAsset(frame,data);
                        frames[f]=frame;
                    }
                    return frames;
                }
                data.idle=Row(0);
                data.front=Row(1);
                data.side=Row(2);
                data.back=Row(3);
                data.strideLength=npc.name=="chicken"?.5f:p.width==32?.43f:.54f;
                EditorUtility.SetDirty(data);
            }
            npc.poses=data;
            EditorUtility.SetDirty(npc);
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
