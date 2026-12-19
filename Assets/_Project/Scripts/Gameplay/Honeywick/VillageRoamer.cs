using UnityEngine;

namespace Honeywick
{
    // The saved scene position is home. Only the walker's centre moves inside this rectangle.
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class VillageRoamer : MonoBehaviour
    {
        public Rect range = new Rect(-1,-1,2,2);
        [Min(.05f)] public float speed=.8f;
        public Vector2 restSeconds=new Vector2(1.4f,4.2f);
        [Min(0)] public float greetingDistance=1.85f;
        public SpriteRenderer art;
        public Transform player;
        public Vector2 Home => Application.isPlaying && body ? home : (Vector2)transform.position;
        public bool Walking {get;private set;}

        Rigidbody2D body;
        Vector2 home,goal,footprint,offset;
        public VillagePoses poses;
        Sprite[] cycle;
        float breath,blink;
        bool initialFlip;
        float wait,stride;
        int outings;
        System.Random random;
        readonly RaycastHit2D[] hits=new RaycastHit2D[12];
        readonly ContactFilter2D solids=new ContactFilter2D{useTriggers=false};

        void Awake()
        {
            body=GetComponent<Rigidbody2D>();
            home=goal=body.position;
            cycle=poses ? poses.front : null;
            initialFlip=art.flipX;
            footprint=new Vector2(.68f,.7f);
            foreach(var collider in GetComponents<Collider2D>())
            {
                if(collider.isTrigger)continue;
                footprint=collider.bounds.size;
                offset=(Vector2)collider.bounds.center-home;
                break;
            }
            random=new System.Random(unchecked(System.Environment.TickCount+name.GetHashCode()));
            wait=Between(.2f,2.4f);
            breath=Between(0,2.6f);
            blink=Between(.5f,3.7f);
        }

        float Between(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());

        bool Clear(Vector2 delta)
        {
            int count=Physics2D.BoxCast(body.position+offset,footprint,0,delta.normalized,
                solids,hits,delta.magnitude+.025f);
            for(int i=0;i<count;i++)
                if(hits[i].rigidbody!=body)return false;
            return true;
        }

        bool ChooseStop()
        {
            for(int i=0;i<10;i++)
            {
                // Return to the usual spot regularly, with different stops in between.
                var local=outings>=3&&i==0?Vector2.zero:
                    new Vector2(Between(range.xMin,range.xMax),Between(range.yMin,range.yMax));
                Vector2 candidate=home+local;
                Vector2 delta=candidate-body.position;
                if(delta.sqrMagnitude<.36f||!Clear(delta))continue;
                outings=local==Vector2.zero?0:outings+1;
                goal=candidate;
                return true;
            }
            wait=.7f;
            return false;
        }

        void FixedUpdate()
        {
            bool continuing=Walking;
            Walking=false;
            if(GameplayState.WorldInputBlocked||!art.gameObject.activeInHierarchy)return;
            Vector2 toPlayer=(Vector2)player.position-body.position;
            if(toPlayer.sqrMagnitude<=greetingDistance*greetingDistance)
            {
                Face(toPlayer.x);
                return;
            }
            float dt=Time.fixedDeltaTime;
            if(wait>0)
            {
                wait-=dt;
                if(wait<=0)ChooseStop();
                return;
            }
            var next=Vector2.MoveTowards(body.position,goal,speed*dt);
            var step=next-body.position;
            if(step.sqrMagnitude<.000001f||!Clear(step))
            {
                wait=Between(restSeconds.x,restSeconds.y);
                return;
            }
            Face(step.normalized.x);
            if(poses)
            {
                cycle=Mathf.Abs(step.x)>Mathf.Abs(step.y) ? poses.side :
                    step.y>0 ? poses.back : poses.front;
                if(!continuing)stride=0;
                stride=Mathf.Repeat(stride+step.magnitude/poses.strideLength,1);
            }
            Walking=true;
            body.MovePosition(next);
        }

        void Face(float direction)
        {
            if(Mathf.Abs(direction)>.08f)art.flipX=initialFlip^(direction<0)^(art.transform.lossyScale.x<0);
        }

        void LateUpdate()
        {
            if(!poses||!art.gameObject.activeInHierarchy)return;
            if(Walking&&!GameplayState.WorldInputBlocked)
            {
                art.sprite=cycle[Mathf.FloorToInt(stride*cycle.Length)];
                return;
            }
            breath=Mathf.Repeat(breath+Time.deltaTime,2.6f);
            blink-=Time.deltaTime;
            if(blink<0)blink=Between(2.3f,5.2f);
            int pose=breath<1.1f?1:0;
            if(blink<.14f)pose+=2;
            art.sprite=poses.idle[pose];
        }

        void OnValidate()
        {
            range=Rect.MinMaxRect(Mathf.Min(range.xMin,0),Mathf.Min(range.yMin,0),
                Mathf.Max(range.xMax,0),Mathf.Max(range.yMax,0));
            restSeconds.x=Mathf.Max(.1f,restSeconds.x);
            restSeconds.y=Mathf.Max(restSeconds.x,restSeconds.y);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color=new Color(.45f,1,.62f,.9f);
            Gizmos.DrawWireCube(Home+range.center,range.size);
            Gizmos.DrawWireSphere(Home,.12f);
        }
    }
}
