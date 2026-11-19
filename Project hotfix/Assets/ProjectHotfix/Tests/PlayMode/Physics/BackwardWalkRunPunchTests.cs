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
    // 2026-11-11 review. Walking backwards (against the facing) is slower, Shift or not; and a punch pressed
    // while running in lands from arm's length down to the bodies meeting (.28 m), whichever arm and wherever it is in its pump
    // (before: every press from .60 m in missed, the stroke chosen for the distance at the press ran past the opponent).
    public sealed class BackwardWalkRunPunchTests
    {
        private const float Dt=1f/60;
        private Scene _scene;private ActiveGrabPairReview _pair;
        private static string Model=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../BlenderSource/Characters/C1B-RW-046-slim-body/R43Character.bytes"));
        private void Create(float separation)
        {
            _scene=SceneManager.CreateScene("Moving fight",new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            _pair=ActiveGrabPairReview.Create(_scene,separation,ActiveGrabPairReview.GrabMotion.AdaptiveReach,Model,matchHandEnvelope:true);
            _pair.EnableStandingSkinContacts=_pair.EnableLiftThrow=_pair.EnablePhysicalPunch=true;
            _pair.UseStrikeStyle(ActiveUpperBodyReview.ReviewStrikeStyle.BodyStrike);_pair.UseFightThrows();
            _pair.ThirdPerson=true;_pair.PunchOnPress=true;_pair.ManualStep=true;_pair.ReadKeyboard=false;
            _pair.UseFloor(new Vector3(30,.2f,30));
            UnityEngine.Physics.SyncTransforms();for(var i=0;i<60;i++)Tick();
        }
        private void Tick(){_pair.Look(default,Dt);_pair.Step(Dt);_scene.GetPhysicsScene().Simulate(Dt);_pair.CapturePhysics();}
        private Vector3 Position(int player)=>_pair.Players[player].Rig.Actor.Motor.Body.position;
        private static Vector3 Flat(Vector3 v){v.y=0;return v;}
        private Vector3 Facing(int player)=>Flat(_pair.Players[player].Rig.Actor.Motor.Body.rotation*Vector3.forward).normalized;
        private float Gap=>Flat(Position(1)-Position(0)).magnitude;
        // Metres a second over the last second of two with the move held.
        private float Speed(int player,Vector3 direction,bool sprint)
        {
            var p=_pair.Players[player];var from=Vector3.zero;
            for(var i=0;i<120;i++){p.Move=new Vector2(direction.x,direction.z);p.Sprint=sprint;Tick();if(i==59)from=Position(player);}
            var speed=Flat(Position(player)-from).magnitude;
            p.Move=Vector2.zero;p.Sprint=false;for(var i=0;i<30;i++)Tick();
            return speed;
        }
        [UnityTearDown] public IEnumerator Cleanup(){if(_scene.IsValid()&&_scene.isLoaded){var op=SceneManager.UnloadSceneAsync(_scene);while(!op.isDone)yield return null;}}

        [UnityTest] public IEnumerator WalkingBackwardsIsSlowerAndShiftDoesNotRunIt()
        {
            Create(8f);
            var forward=_pair.LookForward;var right=Vector3.Cross(Vector3.up,forward);
            var ahead=Speed(0,forward,false);
            var back=0f;
            {
                var p=_pair.Players[0];var from=Vector3.zero;var running=false;
                for(var i=0;i<120;i++){p.Move=new Vector2(-forward.x,-forward.z);Tick();if(i==59)from=Position(0);if(i>=60)running|=_pair.Running(0);}
                back=Flat(Position(0)-from).magnitude;
                Assert.IsFalse(running);
                Assert.Less(Vector3.Angle(Facing(0),forward),15f,"turned away from the view");
                p.Move=Vector2.zero;for(var i=0;i<30;i++)Tick();
            }
            var backShift=Speed(0,-forward,true);var side=Speed(0,right,false);var diagonal=Speed(0,(right-forward).normalized,false);
            Debug.Log($"Backward walk: forward {ahead:F2}, backward {back:F2}, backward with Shift {backShift:F2}, sideways {side:F2}, back diagonal {diagonal:F2} m/s");
            Assert.AreEqual(_pair.WalkSpeed,ahead,.08f);Assert.AreEqual(_pair.WalkSpeed,side,.08f);
            Assert.AreEqual(_pair.WalkSpeed*_pair.BackwardSpeedScale,back,.08f);
            Assert.AreEqual(_pair.WalkSpeed*_pair.BackwardSpeedScale,backShift,.08f,"Shift ran it backwards");
            Assert.AreEqual(_pair.WalkSpeed*_pair.BackwardSpeedScale,diagonal,.08f);
            // The other player faces its opponent: walking away from it is backwards too.
            var away=Flat(Position(1)-Position(0)).normalized;
            Assert.AreEqual(_pair.WalkSpeed*_pair.BackwardSpeedScale,Speed(1,away,true),.08f);
            yield return null;
        }

        [UnityTest] public IEnumerator ARunningPunchLandsFromAnyArmPhaseDownToBodyContact()
        {
            // Two run-ups half a stride apart put each arm at both ends of its pump at the press.
            foreach(var start in new[]{3.2f,3.5f})for(var side=0;side<2;side++)foreach(var pressAt in new[]{.6f,.5f,.4f,.28f})
            {
                Create(start);var p=_pair.Players[0];_pair.PhysicalPunches.LuckyChance=0;
                var forward=Flat(Position(1)-Position(0)).normalized;var press=-1;
                for(var i=0;i<200;i++)
                {
                    p.Sprint=press<0||i<press+24;p.Move=p.Sprint?new Vector2(forward.x,forward.z):Vector2.zero;
                    if(press<0&&Gap<=pressAt){Assert.IsTrue(_pair.Running(0),"not running at the press");press=i;_pair.SubmitPhysicalHandEdge(0,side,true);}
                    if(press>=0&&i==press+2)_pair.SubmitPhysicalHandEdge(0,side,false,2*Dt);
                    Tick();
                    if(press>=0&&i>press+40)break;
                }
                Assert.AreEqual(1,_pair.PhysicalPunches.Hits.Count(h=>h.attacker==0),$"run-up {start} m, {(side==0?"left":"right")} hand pressed at {pressAt} m");
                yield return Cleanup();
            }
        }
    }
}
