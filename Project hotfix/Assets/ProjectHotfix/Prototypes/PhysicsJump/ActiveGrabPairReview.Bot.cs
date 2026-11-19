using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // Sparring bots for the seats nobody plays (2026-11-12: three and four player rounds have to be tried by one or two
    // people). Deliberately simple, a body to fight and to be in the way, not an opponent to tune against: it walks at
    // its opponent (running when far), circles a little, throws one-twos in reach, keeps off the platform's edge, and
    // pushed over it holds on and climbs back the way a player does (grab, wait to be pulled up, jump, let go, grab
    // again; from the top jump, let go and move in). Its choices come from a seeded generator, so a run repeats.
    public sealed partial class ActiveGrabPairReview
    {
        public bool EnableBots;
        // The first seat a bot takes (2: players 3 and 4; 1: player 2 as well).
        public int BotFrom=2;
        public float BotReach=.5f,BotPunchRange=.7f,BotRunFrom=2.5f,BotEdgeMargin=.9f;
        public bool IsBot(int index)=>EnableBots&&Players!=null&&index>=BotFrom&&index<Players.Length;
        private sealed class BotState
        {
            public System.Random Random;public float PunchIn,StrafeFor,Strafe;public int Side,Release=-1,ReleaseIn;
            public int ClimbTick=-1;public bool Over;
        }
        private readonly BotState[] _bots=new BotState[MaxPlayers];
        private readonly RaycastHit[] _botHits=new RaycastHit[8];
        private void StepBots(float seconds)
        {
            if(!EnableBots||Players==null)return;
            for(var i=Mathf.Max(0,BotFrom);i<Players.Length;i++)StepBot(i,seconds);
        }
        private void StepBot(int index,float seconds)
        {
            var player=Players[index];var bot=_bots[index]??=new BotState{Random=new System.Random(1000+index)};
            player.Move=Vector2.zero;player.Sprint=player.Jump=false;
            if(bot.Release>=0&&--bot.ReleaseIn<=0){SubmitPhysicalHandEdge(index,bot.Release,false,2*seconds);bot.Release=-1;}
            if(Suppressed||player.Out||!Active(player)||player.Rig.RagdollActive||InputGated(index)){if(bot.ClimbTick>=0||player.Hands[0].Button||player.Hands[1].Button)Buttons(index,false,false);bot.ClimbTick=-1;return;}
            var rig=player.Rig;var body=rig.Actor.Motor.Body;var position=body.position;
            var centre=_floor!=null?_floor.position:Vector3.zero;var home=Vector3.ProjectOnPlane(centre-position,Vector3.up);
            // Over the edge or on a wall: hold on and climb.
            if(OverDrop(index)||player.ClimbSession)
            {
                var left=WallGrip(player,0);var right=WallGrip(player,1);var holding=left!=null||right!=null;
                if(bot.ClimbTick<0){bot.ClimbTick=0;Buttons(index,true,true);}
                if(!holding&&!player.ClimbSession){player.Move=Flat(home);return;}
                if(!holding&&bot.ClimbTick==0){Buttons(index,true,true);if(home.sqrMagnitude>.01f)player.Move=Flat(home)*.6f;return;}
                var hold=holding?Mathf.Max(left!=null?left.PointB.y:float.NegativeInfinity,right!=null?right.PointB.y:float.NegativeInfinity):position.y;
                // Wait until it hangs under its hold, then the 45-tick beat.
                if(bot.ClimbTick==0&&holding&&hold-position.y>.55f)return;
                var cycle=bot.ClimbTick%45;
                if(cycle==0)bot.Over=holding&&player.ClimbWall!=null&&hold>TopAbove(player.ClimbWall,player.ClimbWallPoint,-player.ClimbNormal)-ClimbTopHold;
                player.Jump=cycle<2;
                if(cycle==(bot.Over?6:7))Buttons(index,false,false);if(cycle==(bot.Over?44:10))Buttons(index,true,true);
                if(bot.Over&&cycle>=5)player.Move=new Vector2(-player.ClimbNormal.x,-player.ClimbNormal.z)*.6f;
                bot.ClimbTick++;
                // Back on its feet (or dropped): the beat starts again at the next hold.
                if(cycle==44&&!holding)bot.ClimbTick=0;
                return;
            }
            if(bot.ClimbTick>=0){bot.ClimbTick=-1;Buttons(index,false,false);}
            var targetIndex=Opponent(index);var target=Players[targetIndex];
            var fight=targetIndex!=index&&!target.Out&&Active(target)&&!target.Rig.RagdollActive;
            var move=Vector3.zero;
            if(fight)
            {
                var to=Vector3.ProjectOnPlane(target.Rig.Actor.Motor.Body.position-position,Vector3.up);var distance=to.magnitude;var toward=distance>1e-4f?to/distance:Vector3.zero;
                if((bot.StrafeFor-=seconds)<=0){bot.StrafeFor=.8f+(float)bot.Random.NextDouble()*1.2f;bot.Strafe=bot.Random.Next(3)-1;}
                move=distance>BotReach+.05f?toward:distance<BotReach-.2f?-toward:Vector3.zero;
                if(distance<1.5f)move+=Vector3.Cross(Vector3.up,toward)*(bot.Strafe*.5f);
                player.Sprint=distance>BotRunFrom;
                if(distance<BotPunchRange&&bot.Release<0&&(bot.PunchIn-=seconds)<=0)
                {
                    SubmitPhysicalHandEdge(index,bot.Side,true);bot.Release=bot.Side;bot.ReleaseIn=2;bot.Side=1-bot.Side;
                    bot.PunchIn=.22f+(float)bot.Random.NextDouble()*.3f;
                }
            }
            else if(home.magnitude>1.5f)move=home.normalized*.6f;
            // Something standing in its way (an obstacle on a map): it goes along it, to the side nearer where it was
            // heading (head on, the side it happens to be strafing).
            if(move.sqrMagnitude>1e-4f)
            {
                var count=gameObject.scene.GetPhysicsScene().Raycast(position+Vector3.up*.25f,move.normalized,_botHits,.6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                for(var i=0;i<count;i++)
                {
                    var hit=_botHits[i];if(hit.rigidbody!=null||hit.normal.y>.5f)continue;
                    var along=Vector3.Cross(Vector3.up,hit.normal).normalized;var lean=Vector3.Dot(along,move.normalized);
                    if(lean<-.1f||Mathf.Abs(lean)<=.1f&&bot.Strafe<0)along=-along;
                    move=along*move.magnitude;break;
                }
            }
            // Keeps off the edge: the nearer it is, the more it turns in.
            var half=new Vector2(FloorSize.x*.5f,FloorSize.z*.5f);var local=position-centre;
            var edge=Mathf.Min(half.x-Mathf.Abs(local.x),half.y-Mathf.Abs(local.z));
            if(edge<BotEdgeMargin&&home.sqrMagnitude>1e-4f)move=Vector3.Lerp(home.normalized,move,Mathf.Clamp01(edge/BotEdgeMargin));
            player.Move=Flat(Vector3.ClampMagnitude(move,1));
        }
        private static Vector2 Flat(Vector3 direction){direction.y=0;return direction.sqrMagnitude>1e-6f?new Vector2(direction.x,direction.z).normalized*Mathf.Min(1,direction.magnitude):Vector2.zero;}
    }
}
