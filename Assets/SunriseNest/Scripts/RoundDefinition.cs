using UnityEngine;
using System;

namespace SunriseNest
{
    [Serializable] public struct Plate { public Vector2 position; public int startAngle; }
    [Serializable] public struct Jar { [HideInInspector] public Vector2 position; public float splitDegrees; }
    [Serializable] public struct Cloud
    {
        public float start,duration,strength,warnSeconds;
        public float Light(float t)
        {
            float edge=Mathf.Min(t-start,start+duration-t);
            return Mathf.SmoothStep(1,strength,Mathf.Clamp01(edge/.4f));
        }
    }
    [CreateAssetMenu(menuName="Sunrise Nest/Round")]
    public sealed class RoundDefinition : ScriptableObject
    {
        public string title;
        public float seconds,sweepDegrees,baseAngle=-91, warmSeconds=3,minLight=.05f;
        public float travelLimit=2f;
        public float mirrorLength=1.5f,eggRadius=.55f,jarRadius=.6f,reflectivity=.9f;
        // Defaults for the editor authoring tool only. Edit placed objects in RoundLayout.
        [HideInInspector] public Vector2 windowOrigin=new Vector2(-.6f,2.5f);
        [HideInInspector] public Vector2[] eggs;
        [HideInInspector] public Plate[] mirrors;
        public Jar[] jars;
        [HideInInspector] public Rect[] blockers;
        public Cloud[] cloudEvents;
        // Keep the full angular travel but reverse gently before the light misses
        // the short first plate. Each pass gives another chance at the same nests.
        public float Angle(float progress,bool slow)
        {
            float travel=Mathf.Clamp01(progress)*sweepDegrees*(slow?.6f:1);
            return baseAngle+travelLimit*Mathf.SmoothStep(0,1,Mathf.PingPong(travel/travelLimit,1));
        }
        public float Sun(float time)
        {
            float light=1;
            foreach(var cloud in cloudEvents)light*=cloud.Light(time);
            return light;
        }
    }
}
