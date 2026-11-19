using System;
using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // The first map's background in motion (stage 3 of its look, 2026-11-14): traffic on the roads 60 m down, the clouds
    // going round, the east frame's crane swinging its jib and its hoist running up and down, the red beacons blinking.
    // All of it is looked at and nothing more: it moves transforms that have no collider and no body, on a clock of its
    // own, so the fight neither feels nor changes it.
    //
    // The clock runs with the game's frames, except while the review is stepped by hand (tests, captures): then nothing
    // here moves unless Advance is called, and what a test measures stays what it was.
    //
    // ConstructionDropGreybox.Build fills the fields in; a saved scene keeps them.
    public sealed class ConstructionDropMotion : MonoBehaviour
    {
        // One direction of one road. Its cars are kept leader first: Cars[Head] is the one furthest along, and when it
        // runs off the end it starts again at the beginning as the last.
        [Serializable] public sealed class Lane
        {
            public bool AlongX;public int Direction=1;
            // Where the lane lies on the other axis, where it starts and ends along its own (the road's ends, far in
            // the haze), and the height the cars' wheels are on.
            public float Across,Start,End,Height;
            // Stop lines for this direction (where a car's nose waits when the light is against it), along the road.
            public float[] Stops=new float[0];
            public Transform[] Cars=new Transform[0];
            // Each car's length, how fast it likes to go as a share of CarSpeed, and where its middle is along the road.
            public float[] Lengths=new float[0],Pace=new float[0],At=new float[0];
            [NonSerialized] public float[] Speed;[NonSerialized] public int Head;
        }

        public ActiveGrabPairReview Review;
        public Lane[] Lanes=new Lane[0];
        // Cars: cruising speed, how hard they pull away and brake (m/s2), the gap they keep when stopped.
        public float CarSpeed=9f,CarAccel=2.2f,CarBrake=4f,CarGap=2.2f;
        // Lights: every crossing shows the same. The roads along z go for GreenSeconds, nobody for ClearSeconds (a car
        // too close to stop when its light went runs through in that time), then the roads along x, then nobody again.
        public float GreenSeconds=13f,ClearSeconds=3.5f;
        // The clouds' group turns about the roof, degrees a second.
        public Transform Clouds;public float CloudTurn=.25f;
        // The crane's top swings CraneSweep degrees either side of CraneYaw and back in CranePeriod seconds, resting at
        // each end.
        public Transform CraneTop;public float CraneYaw,CraneSweep=38f,CranePeriod=48f;
        // The hoist's cage runs between the two heights and waits at each. HoistPhase is where in its round it starts,
        // so that it starts from where the map stood it.
        public Transform Hoist;public float HoistLow,HoistHigh,HoistSpeed=1.6f,HoistWait=7f,HoistPhase;
        // The beacons share one material: lit for half of BeaconPeriod, dark for the other.
        public Material Beacon;public Color BeaconGlow=new Color(4f,.3f,.2f);public float BeaconPeriod=2.4f;
        // Seconds of motion so far.
        public float Clock;

        private static readonly int Emission=Shader.PropertyToID("_EmissionColor");

        private void Update()
        {
            if(Review!=null&&Review.ManualStep)return;
            Advance(Time.deltaTime);
        }

        public bool AlongZGreen=>Mathf.Repeat(Clock,2*(GreenSeconds+ClearSeconds))<GreenSeconds;
        public bool AlongXGreen{get{var t=Mathf.Repeat(Clock,2*(GreenSeconds+ClearSeconds));return t>=GreenSeconds+ClearSeconds&&t<2*GreenSeconds+ClearSeconds;}}

        public void Advance(float seconds)
        {
            if(seconds<=0)return;
            Clock+=seconds;
            bool alongZ=AlongZGreen,alongX=AlongXGreen;
            foreach(var lane in Lanes)Drive(lane,lane.AlongX?alongX:alongZ,seconds);
            if(Clouds!=null)Clouds.localRotation=Quaternion.Euler(0,Clock*CloudTurn,0);
            if(CraneTop!=null)CraneTop.localRotation=Quaternion.Euler(0,CraneYaw+CraneSweep*Swing(Clock/Mathf.Max(1f,CranePeriod)),0);
            if(Hoist!=null)
            {
                var run=Mathf.Max(.1f,HoistHigh-HoistLow)/Mathf.Max(.1f,HoistSpeed);var t=Mathf.Repeat(Clock+HoistPhase,2*(run+HoistWait));
                var up=t<run?t/run:t<run+HoistWait?1f:t<2*run+HoistWait?1f-(t-run-HoistWait)/run:0f;
                var p=Hoist.localPosition;p.y=Mathf.Lerp(HoistLow,HoistHigh,up);Hoist.localPosition=p;
            }
            if(Beacon!=null)Beacon.SetColor(Emission,Mathf.Repeat(Clock,BeaconPeriod)<BeaconPeriod*.5f?BeaconGlow:Color.black);
        }

        // -1..1 over one round: from the middle out to one end, a rest, back through the middle to the other end, a
        // rest, and back to the middle; eased at each end.
        private static float Swing(float rounds)
        {
            var u=Mathf.Repeat(rounds+.2f,1f);
            if(u<.4f)return Mathf.SmoothStep(-1f,1f,u/.4f);
            if(u<.5f)return 1f;
            if(u<.9f)return Mathf.SmoothStep(1f,-1f,(u-.5f)/.4f);
            return -1f;
        }

        // Every car goes as fast as it likes unless something ahead says otherwise: the car in front (it may close up
        // to CarGap behind it, at that car's speed) or a stop line with the light against it. For either it slows along
        // the curve that brings it to that speed at that place braking at CarBrake.
        private void Drive(Lane lane,bool green,float seconds)
        {
            var n=lane.Cars.Length;if(n==0)return;
            if(lane.Speed==null||lane.Speed.Length!=n){lane.Speed=new float[n];for(var i=0;i<n;i++)lane.Speed[i]=CarSpeed*lane.Pace[i];lane.Head=0;}
            float dir=lane.Direction;
            for(var k=0;k<n;k++)
            {
                var i=(lane.Head+k)%n;float p=dir*lane.At[i],half=lane.Lengths[i]*.5f,limit=float.MaxValue,ahead=0f;
                if(k>0){var j=(lane.Head+k-1)%n;limit=dir*lane.At[j]-lane.Lengths[j]*.5f-CarGap-half;ahead=lane.Speed[j];}
                if(!green)foreach(var stop in lane.Stops)
                {
                    var line=dir*stop-half;
                    // Past the line it goes on; too close to stop short of it, it goes through.
                    if(p>line+.05f||line-p<lane.Speed[i]*lane.Speed[i]/(2*CarBrake)-.5f)continue;
                    if(line<limit){limit=line;ahead=0f;}
                }
                var wish=CarSpeed*lane.Pace[i];var room=Mathf.Max(0f,limit-p);
                var target=limit==float.MaxValue?wish:Mathf.Min(wish,Mathf.Sqrt(ahead*ahead+2*CarBrake*room));
                lane.Speed[i]=Mathf.Min(Mathf.MoveTowards(lane.Speed[i],target,CarAccel*seconds),target);
                lane.At[i]=dir*(p+(limit==float.MaxValue?lane.Speed[i]*seconds:Mathf.Min(lane.Speed[i]*seconds,room)));
            }
            // Off the end: back to the beginning, behind whatever is last there.
            var head=lane.Head;var end=dir>0?lane.End:-lane.Start;
            if(dir*lane.At[head]>end&&n>1)
            {
                var last=(head+n-1)%n;var p=dir*lane.At[head]-(lane.End-lane.Start);
                p=Mathf.Min(p,dir*lane.At[last]-lane.Lengths[last]*.5f-CarGap-lane.Lengths[head]*.5f);
                lane.At[head]=dir*p;lane.Head=(head+1)%n;
            }
            Place(lane);
        }

        // Stands the lane's cars where their numbers say.
        public static void Place(Lane lane)
        {
            var turn=Quaternion.Euler(0,lane.AlongX?(lane.Direction>0?90:270):(lane.Direction>0?0:180),0);
            for(var i=0;i<lane.Cars.Length;i++)
            {
                if(lane.Cars[i]==null)continue;
                lane.Cars[i].SetPositionAndRotation(lane.AlongX?new Vector3(lane.At[i],lane.Height,lane.Across):new Vector3(lane.Across,lane.Height,lane.At[i]),turn);
            }
        }
    }
}
