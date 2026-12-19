using System;
using UnityEngine;

namespace SunriseNest
{
    // The transforms in the coop are the source of truth for both tracing and display.
    public sealed class RoundLayout : MonoBehaviour
    {
        [Serializable] public class Nest
        {
            public Transform target;
            public SpriteRenderer bird,glow,puff;
            [NonSerialized] public float hatched=-10,pulse=-10;
        }
        public Mirror[] mirrors;
        public Transform[] jars;
        public SpriteRenderer[] glints;
        public BoxCollider2D[] blockers;
        public Nest[] nests;

        static Vec2 V(Vector2 p)=>new Vec2(p.x,p.y);
        public Board Layout(RoundDefinition r,Transform origin)
        {
            return new Board{
                window=V(origin.position),
                eggs=Array.ConvertAll(nests,n=>V(n.target.position)),
                mirrors=Array.ConvertAll(mirrors,m=>V(m.transform.position)),
                angles=Array.ConvertAll(mirrors,m=>15f*m.startStep),
                jars=Array.ConvertAll(jars,j=>V(j.position)),
                splits=Array.ConvertAll(r.jars,j=>j.splitDegrees),
                boxes=Array.ConvertAll(blockers,b=>V(b.transform.TransformPoint(b.offset))),
                halfSizes=Array.ConvertAll(blockers,b=>V(Vector2.Scale(b.size,b.transform.lossyScale)*.5f)),
                halfLength=r.mirrorLength/2,radius=r.eggRadius,jarRadius=r.jarRadius,reflect=r.reflectivity};
        }
    }
}
