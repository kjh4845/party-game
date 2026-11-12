using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ProjectHotfix.PhysicsJump;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ProjectHotfix.Physics.Tests
{
    // Three and four players (2026-11-12): everyone stands and moves, a punch lands on whoever it meets, a body knocked
    // down among the others is walked over without anything flying off, the round goes to the last one in, the view of
    // a player who is out moves between those still in, and the sparring bots fight.
    public sealed class FourPlayerTests
    {
        private const float Dt=1f/60;
        private Scene _scene;private ActiveGrabPairReview _pair;
        private static string Model=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../BlenderSource/Characters/C1B-RW-046-slim-body/R43Character.bytes"));
        private void Create(int players,Vector3[] spawns=null,float separation=3f,System.Action<ActiveGrabPairReview> setup=null)
        {
            _scene=SceneManager.CreateScene("Four players",new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            _pair=ActiveGrabPairReview.Create(_scene,separation,ActiveGrabPairReview.GrabMotion.AdaptiveReach,Model,matchHandEnvelope:true,players:players,spawnPoints:spawns);
            _pair.EnableStandingSkinContacts=_pair.EnableLiftThrow=_pair.EnablePhysicalPunch=true;
            _pair.UseStrikeStyle(ActiveUpperBodyReview.ReviewStrikeStyle.BodyStrike);_pair.UseFightThrows();
            _pair.ThirdPerson=true;_pair.PunchOnPress=true;_pair.ManualStep=true;_pair.ReadKeyboard=false;
            _pair.UseFloor(new Vector3(8,1.5f,8));setup?.Invoke(_pair);
            UnityEngine.Physics.SyncTransforms();for(var i=0;i<60;i++)Tick();
        }
        private void Tick(){_pair.Look(default,Dt);_pair.Step(Dt);_scene.GetPhysicsScene().Simulate(Dt);_pair.CapturePhysics();}
        private Vector3 Position(int player)=>_pair.Players[player].Rig.Actor.Motor.Body.position;
        private static Vector3 Flat(Vector3 v){v.y=0;return v;}
        private float Fastest()=>_pair.Players.Where(p=>!p.Out).SelectMany(p=>p.Rig.RagdollActive?_pair.KnockdownBodiesOf(p.Rig):p.Rig.Links.Select(l=>l.Body).Append(p.Rig.Actor.Motor.Body)).Max(b=>b.linearVelocity.magnitude);
        [UnityTearDown] public IEnumerator Cleanup(){if(_scene.IsValid()&&_scene.isLoaded){var op=SceneManager.UnloadSceneAsync(_scene);while(!op.isDone)yield return null;}}

        [UnityTest] public IEnumerator ThreeAndFourPlayersStandWhereTheyAreSetAndWalk()
        {
            foreach(var count in new[]{3,4})
            {
                Create(count);
                Assert.AreEqual(count,_pair.Players.Length);
                // Players 1 and 2 where a pair has them, 3 and 4 across.
                Assert.Less(Vector3.Distance(Flat(Position(0)),new Vector3(0,0,-1.5f)),.05f);Assert.Less(Vector3.Distance(Flat(Position(1)),new Vector3(0,0,1.5f)),.05f);
                Assert.Less(Vector3.Distance(Flat(Position(2)),new Vector3(-1.5f,0,0)),.05f);if(count>3)Assert.Less(Vector3.Distance(Flat(Position(3)),new Vector3(1.5f,0,0)),.05f);
                var from=Enumerable.Range(0,count).Select(Position).ToArray();
                // Each walks away from the middle for a second.
                for(var i=0;i<60;i++){for(var p=0;p<count;p++){var away=Flat(from[p]).normalized;_pair.Players[p].Move=new Vector2(away.x,away.z);}Tick();}
                for(var p=0;p<count;p++)
                {
                    Assert.IsFalse(_pair.Players[p].Rig.RagdollActive);Assert.Less(Mathf.Abs(Position(p).y),.05f,$"player {p+1} left the floor");
                    Assert.Greater(Flat(Position(p)-from[p]).magnitude,.6f,$"player {p+1} did not walk");
                }
                Assert.Less(Fastest(),6f);
                yield return Cleanup();
            }
        }

        [UnityTest] public IEnumerator APunchLandsOnWhoeverItMeets()
        {
            // Player 3 stands in front of player 1; players 2 and 4 are elsewhere.
            Create(4,new[]{new Vector3(0,0,0),new Vector3(2.5f,270,2.5f),new Vector3(0,180,.45f),new Vector3(-2.5f,90,-2.5f)});
            Assert.AreEqual(2,_pair.Opponent(0),"player 1 is not dealing with the player in front of it");
            for(var n=0;n<3&&_pair.PhysicalPunches.Hits.Count==0;n++)
            {
                _pair.SubmitPhysicalHandEdge(0,n%2,true);Tick();Tick();_pair.SubmitPhysicalHandEdge(0,n%2,false,2*Dt);
                for(var i=0;i<30;i++)Tick();
            }
            var hit=_pair.PhysicalPunches.Hits.FirstOrDefault();
            Assert.IsNotNull(hit,"no punch landed");Assert.AreEqual(0,hit.attacker);Assert.AreEqual(2,hit.target,"the hit went to the wrong player");
            Assert.AreEqual(1,_pair.PhysicalPunches.Score(2).Points);Assert.AreEqual(0,_pair.PhysicalPunches.Score(1).Points);Assert.AreEqual(0,_pair.PhysicalPunches.Score(3).Points);
            // And player 3 hits back at player 1.
            var before=_pair.PhysicalPunches.Hits.Count;
            for(var i=0;i<40;i++)Tick();
            for(var n=0;n<4&&!_pair.PhysicalPunches.Hits.Skip(before).Any(h=>h.attacker==2);n++)
            {
                var gap=Flat(Position(0)-Position(2));_pair.Players[2].Move=gap.magnitude>.45f?new Vector2(gap.normalized.x,gap.normalized.z):Vector2.zero;
                _pair.SubmitPhysicalHandEdge(2,n%2,true);Tick();Tick();_pair.SubmitPhysicalHandEdge(2,n%2,false,2*Dt);
                for(var i=0;i<30;i++){gap=Flat(Position(0)-Position(2));_pair.Players[2].Move=gap.magnitude>.45f?new Vector2(gap.normalized.x,gap.normalized.z):Vector2.zero;Tick();}
            }
            var back=_pair.PhysicalPunches.Hits.Skip(before).FirstOrDefault(h=>h.attacker==2);
            Assert.IsNotNull(back,"player 3's punch did not land");Assert.AreEqual(0,back.target);
            yield return null;
        }

        [UnityTest] public IEnumerator ABodyDownAmongTheOthersIsWalkedOverWithoutFlyingOff()
        {
            Create(4,new[]{new Vector3(0,0,0),new Vector3(0,180,1.2f),new Vector3(-1.2f,90,0),new Vector3(1.2f,270,0)});
            Assert.IsTrue(_pair.Players[0].Rig.BeginKnockdown(new Vector3(0,0,-.5f)));
            var fastest=0f;
            // The three others walk in on it from three sides and through.
            for(var i=0;i<240;i++)
            {
                for(var p=1;p<4;p++){var to=Flat(Position(0)-Position(p));var d=i<150?to.normalized:-to.normalized;_pair.Players[p].Move=new Vector2(d.x,d.z);}
                Tick();
                var now=Fastest();if(now>fastest+2){var who=_pair.Players.SelectMany((q,qi)=>(q.Rig.RagdollActive?_pair.KnockdownBodiesOf(q.Rig):q.Rig.Links.Select(l=>l.Body).Append(q.Rig.Actor.Motor.Body)).Select(b=>(b,qi))).OrderByDescending(e=>e.b.linearVelocity.magnitude).First();Debug.Log($"Four players: t{i} {who.b.name} of P{who.qi+1} at {now:F1} m/s");}
                fastest=Mathf.Max(fastest,now);
            }
            Debug.Log($"Four players: fastest part while three walked over a downed body {fastest:F1} m/s");
            Assert.Less(fastest,8f,"something was thrown");
            for(var p=0;p<4;p++)Assert.Less(Mathf.Abs(Position(p).y),.6f,$"player {p+1} left the floor");
            for(var p=1;p<4;p++)Assert.IsFalse(_pair.Players[p].Rig.RagdollActive);
            for(var p=1;p<4;p++)_pair.Players[p].Move=Vector2.zero;
            // It gets up again.
            var up=false;for(var i=0;i<900&&!up;i++){Tick();up=!_pair.Players[0].Rig.RagdollActive;}
            Assert.IsTrue(up,"did not get up");
            yield return null;
        }

        [UnityTest] public IEnumerator TheRoundGoesToTheLastOfFourAndTheViewMovesBetweenThoseStillIn()
        {
            Create(4,null,3f,pair=>{pair.EnableRounds=true;pair.CountdownSeconds=1;pair.RoundOverSeconds=1;});
            var players=_pair.Players;
            for(var i=0;i<120&&_pair.Round!=ActiveGrabPairReview.RoundPhase.Fight;i++)Tick();
            Assert.AreEqual(ActiveGrabPairReview.RoundPhase.Fight,_pair.Round);
            // Player 1 runs off its edge: the round goes on, and its view follows one of the others, a click the next.
            for(var i=0;i<600&&!players[0].Out;i++){players[0].Move=new Vector2(0,-1);players[0].Sprint=true;Tick();}
            Assert.IsTrue(players[0].Out);Tick();
            Assert.AreEqual(ActiveGrabPairReview.RoundPhase.Fight,_pair.Round,"the round ended with three still in");Assert.AreEqual(3,_pair.AliveCount);
            var first=_pair.ViewIndex;Assert.AreNotEqual(0,first);
            _pair.CycleSpectate();var second=_pair.ViewIndex;Assert.AreNotEqual(first,second);Assert.AreNotEqual(0,second);
            _pair.CycleSpectate();_pair.CycleSpectate();Assert.AreEqual(first,_pair.ViewIndex,"three clicks did not come back round");
            // Players 3 and 4 run off too: player 2 wins.
            for(var i=0;i<600&&!(players[2].Out&&players[3].Out);i++){players[2].Move=new Vector2(-1,0);players[3].Move=new Vector2(1,0);players[2].Sprint=players[3].Sprint=true;Tick();}
            Assert.IsTrue(players[2].Out&&players[3].Out);Tick();
            Assert.AreEqual(ActiveGrabPairReview.RoundPhase.Over,_pair.Round);Assert.AreEqual(1,_pair.Winner);Assert.AreEqual(1,_pair.ViewIndex);
            CollectionAssert.AreEqual(new[]{0,1,0,0},_pair.Wins);
            // The next round: all four back on their feet where they started.
            for(var i=0;i<300&&!(_pair.Round==ActiveGrabPairReview.RoundPhase.Fight&&_pair.RoundNumber==2);i++)Tick();
            Assert.AreEqual(2,_pair.RoundNumber);
            for(var p=0;p<4;p++){Assert.IsFalse(players[p].Out);Assert.IsFalse(players[p].Rig.RagdollActive);Assert.Less(Mathf.Abs(Position(p).y),.05f);}
            Assert.AreEqual(0,_pair.ViewIndex);
            yield return null;
        }

        [UnityTest] public IEnumerator TheSparringBotsFight()
        {
            // Player 1 stands still; the three others are bots, on a 12 m platform with rounds on (whoever is pushed off
            // is back the next round).
            Create(4,null,4f,pair=>{pair.EnableBots=true;pair.BotFrom=1;pair.UseFloor(new Vector3(12,1.5f,12));pair.EnableRounds=true;pair.CountdownSeconds=1;pair.RoundOverSeconds=1;});
            var fastest=0f;
            for(var i=0;i<1800;i++){Tick();if(i%5==0)fastest=Mathf.Max(fastest,Fastest());}
            var hits=_pair.PhysicalPunches.Hits;
            Debug.Log($"Bots: {hits.Count} hits since the last round began by [{string.Join(",",hits.GroupBy(h=>h.attacker).OrderBy(g=>g.Key).Select(g=>$"P{g.Key+1}:{g.Count()}"))}] on [{string.Join(",",hits.GroupBy(h=>h.target).OrderBy(g=>g.Key).Select(g=>$"P{g.Key+1}:{g.Count()}"))}], knockdowns {_pair.Players.Sum(p=>p.Rig.Knockdowns)}, rounds {_pair.RoundNumber}, wins {string.Join("/",_pair.Wins)}, fastest part {fastest:F1} m/s");
            Assert.Less(fastest,12f,"something was thrown");
            Assert.IsTrue(hits.All(h=>h.attacker!=h.target&&h.attacker>=1));
            Assert.IsTrue(_pair.RoundNumber>1||hits.Count>=6&&hits.Select(h=>h.attacker).Distinct().Count()>=2,"the bots neither hit each other nor finished a round");
            yield return null;
        }
    }
}
