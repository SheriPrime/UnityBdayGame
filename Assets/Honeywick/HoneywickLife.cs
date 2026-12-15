using UnityEngine;

namespace Honeywick
{
    // Idle movement stays on the pixel grid. Only the artwork moves, never interaction zones.
    public sealed class HoneywickLife : MonoBehaviour
    {
        public Transform sails, player;
        public Transform[] residents, smoke, spray, butterflies;
        public Rect village = new Rect(14,-21,36,29);
        public bool Visiting => player && (village.Contains(player.position) || new Rect(49.5f,-11,4,2).Contains(player.position));
        Vector3[] rest, stacks, jets, flowers;

        static Vector3[] Positions(Transform[] objects)
        {
            var p=new Vector3[objects.Length];
            for(int i=0;i<p.Length;i++)p[i]=objects[i].localPosition;
            return p;
        }
        void Awake()
        {
            rest=Positions(residents);stacks=Positions(smoke);
            jets=Positions(spray);flowers=Positions(butterflies);
        }
        static float Snap(float x)=>Mathf.Round(x*16)/16;
        void Update()
        {
            if(!player||player.position.x<4)return;
            float t=Time.time;
            sails.localRotation=Quaternion.Euler(0,0,-Mathf.Floor(t*12)*3);
            for(int i=0;i<residents.Length;i++)
            {
                var p=rest[i];
                p.y+=Mathf.Sin(i*2+t*3)>.3f?1f/16:0;
                residents[i].localPosition=p;
            }
            for(int i=0;i<smoke.Length;i++)
            {
                float a=Mathf.Repeat(t*.56f+i*.34f,1);
                smoke[i].localPosition=stacks[i]+new Vector3(Snap(.57f*a*a),Snap(a*1.36f));
                smoke[i].localScale=Vector3.one*Mathf.Sin(a*Mathf.PI);
            }
            for(int i=0;i<spray.Length;i++)
            {
                float a=Mathf.Repeat(t*1.8f+i*.22f,1);
                spray[i].localPosition=jets[i]+new Vector3(Snap((i%2==0?1:-1)*a*.74f),Snap(a*(1.2f-2.14f*a)));
            }
            for(int i=0;i<butterflies.Length;i++)
            {
                butterflies[i].localPosition=flowers[i]+new Vector3(Snap(Mathf.Sin(t+i)*.64f),Snap(.3f*Mathf.Sin(t*2+i)));
                butterflies[i].localScale=new Vector3(Mathf.Sin(t*13+i)>0?1:.4f,1,1);
            }
        }
    }
}
