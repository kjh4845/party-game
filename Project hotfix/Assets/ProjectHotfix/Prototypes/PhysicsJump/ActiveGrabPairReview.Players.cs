using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // More than two players (2026-11-12). Everything written for a pair asked for "the other player"; with three or four
    // that is the one this player is dealing with, chosen once a step: Opponent, the nearest other still in the round
    // (one on its feet before one lying, and the current one kept until another is clearly nearer), is who it faces,
    // reaches for and shapes its punch to; Downed, the nearest other lying knocked down, is whose body its skin is kept
    // off, pushed and punched low. A hit, a kick or a grab lands on whoever is actually touched. With two players both
    // are simply the other one, as before.
    public sealed partial class ActiveGrabPairReview
    {
        private readonly int[] _opponent={1,0,0,0},_downedOf={1,0,0,0},_reachLying={1,0,0,0};
        public int Opponent(int index)=>Players.Length==2?1-index:_opponent[index];
        public int Downed(int index)=>Players.Length==2?1-index:_downedOf[index];
        // The lying body the hands go down to: the nearest one, unless someone on their feet is nearer.
        private int ReachLying(int index)=>Players.Length==2?1-index:_reachLying[index];
        public int IndexOf(ActiveUpperBodyReview rig)
        {
            if(rig==null)return -1;
            for(var i=0;i<Players.Length;i++)if(Players[i].Rig==rig)return i;
            return -1;
        }
        // The bodies a player's parts are in now, standing or knocked down (tests and probes).
        public Rigidbody[] KnockdownBodiesOf(ActiveUpperBodyReview rig)=>KnockdownBodies(rig);
        // How much nearer than the current opponent another has to be to take its place.
        public float OpponentSwitch=.8f;
        private void UpdateOpponents()
        {
            if(Players.Length==2)return;
            for(var i=0;i<Players.Length;i++)
            {
                var fallback=i==0?1:0;
                if(!Active(Players[i])){_opponent[i]=_downedOf[i]=_reachLying[i]=fallback;continue;}
                var from=Players[i].Rig.Actor.Motor.Body.position;
                int standing=-1,lying=-1;float standingAt=float.PositiveInfinity,standingReal=float.PositiveInfinity,lyingAt=float.PositiveInfinity;
                for(var o=0;o<Players.Length;o++)
                {
                    var other=Players[o];if(o==i||other.Out||!Active(other))continue;
                    var distance=Vector3.ProjectOnPlane(other.Rig.Actor.Motor.Body.position-from,Vector3.up).magnitude;
                    if(other.Rig.RagdollActive){if(distance<lyingAt){lyingAt=distance;lying=o;}continue;}
                    var weighed=o==_opponent[i]?distance*OpponentSwitch:distance;
                    if(weighed<standingAt){standingAt=weighed;standingReal=distance;standing=o;}
                }
                _opponent[i]=standing>=0?standing:lying>=0?lying:fallback;
                _downedOf[i]=lying>=0?lying:_opponent[i];
                _reachLying[i]=lying>=0&&(standing<0||lyingAt<standingReal)?lying:_opponent[i];
            }
        }
    }
}
