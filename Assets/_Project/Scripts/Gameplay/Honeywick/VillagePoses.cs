using UnityEngine;

namespace Honeywick
{
    public sealed class VillagePoses : ScriptableObject
    {
        public Sprite[] idle, front, side, back;
        [Min(.1f)] public float strideLength;
    }
}
