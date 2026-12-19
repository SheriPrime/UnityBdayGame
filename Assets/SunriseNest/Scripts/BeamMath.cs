using System;

namespace SunriseNest
{
    public readonly struct Vec2
    {
        public readonly float x,y;
        public Vec2(float x,float y) { this.x=x; this.y=y; }
        public static Vec2 operator +(Vec2 a,Vec2 b)=>new Vec2(a.x+b.x,a.y+b.y);
        public static Vec2 operator -(Vec2 a,Vec2 b)=>new Vec2(a.x-b.x,a.y-b.y);
        public static Vec2 operator *(Vec2 a,float k)=>new Vec2(a.x*k,a.y*k);
        public float Dot(Vec2 b)=>x*b.x+y*b.y;
        public float Cross(Vec2 b)=>x*b.y-y*b.x;
        public static Vec2 Direction(float degrees)
        {
            float a=degrees*MathF.PI/180;
            return new Vec2(MathF.Cos(a),MathF.Sin(a));
        }
    }

    // All coordinates are in room units. Reuse the trace buffers across fixed steps.
    public sealed class Board
    {
        public Vec2 window, min=new Vec2(-14.8f,-8.3f),max=new Vec2(14.8f,2.55f);
        public Vec2[] mirrors,eggs,jars=Array.Empty<Vec2>(),boxes=Array.Empty<Vec2>(),halfSizes=Array.Empty<Vec2>();
        public float[] angles,splits;
        public float halfLength=.75f,radius=.55f,jarRadius=.6f,reflect=.9f;
    }
    public struct Segment
    {
        public Vec2 a,b;
        public float intensity;
        public int hit;
    }
    public sealed class Trace
    {
        public readonly Segment[] lines=new Segment[64];
        public readonly float[] light;
        public int count;
        public bool split;
        public Trace(int nests) { light=new float[nests]; }
    }
    public static class BeamMath
    {
        public static float Reflect(float plate,float angle)=>2*plate-angle;
        public static int LitCount(float[] light,float threshold)
        {
            int lit=0;
            foreach(float power in light)if(power>=threshold)lit++;
            return lit;
        }

        // A single uninterrupted exposure for the whole clutch. A partial route
        // cannot bank time, even if it hits every nest on different ticks.
        public static float Hold(float previous,int lit,int total,float dt,float sunlight,float seconds)
        {
            if(total==0||lit!=total)return 0;
            float next=previous+dt*sunlight/seconds;
            return next>=.999999f?1:next;
        }

        static float Circle(Vec2 d,Vec2 relative,float radius)
        {
            float t=d.Dot(relative), h=radius*radius-relative.Dot(relative)+t*t;
            return h<0?float.PositiveInfinity:t-MathF.Sqrt(h);
        }
        static bool Slab(float p,float d,float lo,float hi,ref float near,ref float far)
        {
            if(MathF.Abs(d)<.000001f)return p>=lo&&p<=hi;
            float a=(lo-p)/d,b=(hi-p)/d;
            near=MathF.Max(near,MathF.Min(a,b));
            far=MathF.Min(far,MathF.Max(a,b));
            return near<=far;
        }
        static float Box(Vec2 p,Vec2 d,Vec2 lo,Vec2 hi,bool room)
        {
            float near=0,far=float.PositiveInfinity;
            return Slab(p.x,d.x,lo.x,hi.x,ref near,ref far)&&Slab(p.y,d.y,lo.y,hi.y,ref near,ref far)
                ?room?far:near:float.PositiveInfinity;
        }
        public static void Cast(Board board,Trace result,float angle,float intensity=1)
        {
            Array.Clear(result.light,0,result.light.Length);
            result.count=0;
            result.split=false;
            Ray(board,result,board.window,angle,intensity,0,0,-1);
        }
        static void Ray(Board b,Trace r,Vec2 p,float angle,float power,int depth,int bounces,int last)
        {
            if(depth>=8||bounces>6||r.count>=r.lines.Length)return;
            Vec2 d=Vec2.Direction(angle);
            var line=Closest(b,p,d,power,last);
            int hit=line.hit;
            Vec2 end=line.b;
            int jars=b.mirrors.Length,nests=jars+b.jars.Length,blocks=nests+b.eggs.Length;
            r.lines[r.count++]=line;
            if(hit<0||hit>=blocks)return;
            if(hit<jars)
                Ray(b,r,end,Reflect(b.angles[hit],angle),power*b.reflect,depth+1,bounces+1,hit);
            else if(hit<nests)
            {
                r.split=true;
                float split=b.splits[hit-jars];
                Ray(b,r,end,angle-split,power*.5f,depth+1,bounces,hit);
                Ray(b,r,end,angle+split,power*.5f,depth+1,bounces,hit);
            }
            else r.light[hit-nests]=MathF.Min(1,r.light[hit-nests]+power);
        }
        // Used by the optional guide and the physics trace. Direction must be normalized.
        public static Segment Closest(Board b,Vec2 p,Vec2 d,float power,int last)
        {
            float best=Box(p,d,b.min,b.max,true);
            int hit=-1;
            int jars=b.mirrors.Length,nests=jars+b.jars.Length,blocks=nests+b.eggs.Length;
            void Test(float t,int id)
            {
                if(t>(id==last?.02f:.0001f)&&t<best){best=t;hit=id;}
            }
            for(int i=0;i<jars;i++)
            {
                if(b.mirrors[i].y>b.max.y)continue;
                Vec2 v=Vec2.Direction(b.angles[i]),delta=b.mirrors[i]-p;
                float det=d.Cross(v);
                if(MathF.Abs(det)>.00001f&&MathF.Abs(delta.Cross(d)/det)<=b.halfLength)
                    Test(delta.Cross(v)/det,i);
            }
            for(int i=0;i<b.jars.Length;i++)
                if(b.jars[i].y<=b.max.y&&jars+i!=last)Test(Circle(d,b.jars[i]-p,b.jarRadius),jars+i);
            for(int i=0;i<b.eggs.Length;i++)Test(Circle(d,b.eggs[i]-p,b.radius),nests+i);
            for(int i=0;i<b.boxes.Length;i++)Test(Box(p,d,b.boxes[i]-b.halfSizes[i],b.boxes[i]+b.halfSizes[i],false),blocks+i);
            Vec2 end=p+d*best;
            return new Segment{a=p,b=end,intensity=power,hit=hit};
        }
    }
}
