using System;
using SunriseNest;
void Check(bool ok){if(!ok)throw new Exception("Beam test failed");}
var b=new Board{window=new Vec2(0,2),eggs=new[]{new Vec2(0,-3)},mirrors=new[]{new Vec2(.10482f,0)},angles=new float[1]};
var r=new Trace(1);
for(int i=0;i<24;i++){
    b.angles[0]=15*i;
    BeamMath.Cast(b,r,-87);
    var v=r.lines[1].b-r.lines[1].a;
    var expected=Vec2.Direction(30*i+87);
    Check(r.count==2&&Math.Abs(v.Cross(expected))<.001&&v.Dot(expected)>0&&r.lines[1].intensity==.9f);
}
b.mirrors=Array.Empty<Vec2>();
b.jars=new[]{new Vec2(0,0)};
b.splits=new[]{18f};
BeamMath.Cast(b,r,-90);
Check(r.split&&r.count==3&&r.lines[1].intensity==.5f&&r.lines[1].b.x<0&&r.lines[2].b.x>0);
b.splits[0]=0;
BeamMath.Cast(b,r,-90);
Check(r.light[0]==1);
b.boxes=new[]{new Vec2(0,-1)}; b.halfSizes=new[]{new Vec2(.5f,.5f)};
BeamMath.Cast(b,r,-90);
Check(r.light[0]==0);
b.jars=Array.Empty<Vec2>();
b.mirrors=new[]{new Vec2(0,0),new Vec2(0,2.25f)};
b.angles=new float[2];
BeamMath.Cast(b,r,-90);
Check(r.count==7);
b.mirrors=Array.Empty<Vec2>();
b.jars=new[]{new Vec2(0,1.2f),new Vec2(0,0),new Vec2(0,-1.3f),new Vec2(0,-2.6f),new Vec2(0,-3.9f),new Vec2(0,-5.2f),new Vec2(0,-6.5f)};
b.boxes=b.eggs=Array.Empty<Vec2>();b.splits=new float[7];
for(int i=0;i<2;i++){BeamMath.Cast(b,r,-90);Check(r.count==64&&r.lines[7].b.y< -8);}
float exposure=0;
for(int i=0;i<500;i++){
    var alternating=i%2==0?new[]{.5f,0f}:new[]{0f,.5f};
    exposure=BeamMath.Hold(exposure,BeamMath.LitCount(alternating,.05f),2,.02f,1,3);
    Check(exposure==0);
}
Check(BeamMath.Hold(.98f,3,4,.1f,1,3)==0);
Check(BeamMath.Hold(0,4,4,3,.35f,3)<.36f);
for(int i=0;i<150;i++)exposure=BeamMath.Hold(exposure,4,4,.02f,1,3);
Check(exposure==1);
Console.WriteLine("Sunrise beam and simultaneous exposure checks passed");
