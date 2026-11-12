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
    // 2026-11-11/12 review, getting back from a platform's edge. Falling with nothing below, a press grabs at once (it
    // was a jump kick, and the hands never reached for the side going past); the falling hands go to the face and the
    // hold is taken where the palm is; the climber gets back on top by its own wall jumps. A wall is held four seconds in
    // all, a hit on a hanging player takes time off, spent it lets go until the feet are down. A surface marked
    // ReviewNoGrip is not held, and the top a climber jumps over is the surface above its hold, not the collider's bounds.
    public sealed class ClimbRecoveryTests
    {
        private const float Dt=1f/60;
        private Scene _scene;private ActiveGrabPairReview _pair;
        private static string Model=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../BlenderSource/Characters/C1B-RW-046-slim-body/R43Character.bytes"));
        // Player 1 stands .25 m from the -z edge of a platform 3 m thick, facing in; a floor lies 3.2 m below the edge.
        private void Create(bool thirdPerson=true)
        {
            _scene=SceneManager.CreateScene("Climb recovery",new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            _pair=ActiveGrabPairReview.Create(_scene,3f,ActiveGrabPairReview.GrabMotion.AdaptiveReach,Model,matchHandEnvelope:true);
            _pair.EnableStandingSkinContacts=_pair.EnableLiftThrow=_pair.EnablePhysicalPunch=true;
            _pair.UseStrikeStyle(ActiveUpperBodyReview.ReviewStrikeStyle.BodyStrike);_pair.UseFightThrows();
            _pair.ThirdPerson=thirdPerson;_pair.PunchOnPress=true;_pair.ManualStep=true;_pair.ReadKeyboard=false;
            _pair.UseFloor(new Vector3(14,3,3.5f));
            Block("Ground below",new Vector3(0,-3.3f,-3),new Vector3(6,.2f,4));
            UnityEngine.Physics.SyncTransforms();for(var i=0;i<60;i++)Tick();
        }
        private GameObject Block(string name,Vector3 position,Vector3 scale)
        {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);SceneManager.MoveGameObjectToScene(go,_scene);go.name=name;go.transform.position=position;go.transform.localScale=scale;return go;}
        private void Tick(){if(_pair.ThirdPerson)_pair.Look(default,Dt);_pair.Step(Dt);_scene.GetPhysicsScene().Simulate(Dt);_pair.CapturePhysics();}
        private ActiveGrabPairReview.Player P=>_pair.Players[0];
        private Vector3 Root=>P.Rig.Actor.Motor.Body.position;
        private Vector3[] Holds=>P.Hands.Where(h=>h.Phase==ActiveGrabPairReview.HandPhase.Holding&&h.Connection!=null&&h.Connection.World).Select(h=>h.Connection.PointB).ToArray();
        [UnityTearDown] public IEnumerator Cleanup(){if(_scene.IsValid()&&_scene.isLoaded){var op=SceneManager.UnloadSceneAsync(_scene);while(!op.isDone)yield return null;}}

        private int _catchTick;
        // Off the edge backwards (shoved at speed, or walking when it is 0), the stick held toward the platform while
        // falling and both grabs pressed once the root is press metres below the top. Returns whether a hold was caught.
        private bool Fall(float speed,float press,int limit=240)
        {
            var pressed=false;_catchTick=-1;
            if(speed>0)P.Rig.ApplyKnockback(new Vector3(0,0,-speed));
            for(var i=0;i<limit;i++)
            {
                var off=Root.y<-.03f;
                if(!pressed&&Root.y<-press){pressed=true;_pair.Buttons(0,true,true);}
                P.Move=off&&!P.Rig.Supported?new Vector2(0,1):!off&&speed<=0?new Vector2(0,-1):Vector2.zero;
                Tick();
                if(Holds.Length>0){_catchTick=i;P.Move=Vector2.zero;return true;}
            }
            return false;
        }
        // The climb a player makes: wait until the body hangs under its hold, jump, let go, grab again; holding the top,
        // jump, let go as it leaves and move in. stopAtTop: stay hanging from the top instead.
        private bool Climb(int limit,bool stopAtTop=false)
        {
            var start=-1;var over=false;
            for(var i=0;i<limit;i++)
            {
                var holds=Holds;var y=Root.y;P.Jump=false;P.Move=Vector2.zero;
                var hung=holds.Length>0&&holds.Max(h=>h.y)-y<.55f;
                if(stopAtTop&&hung&&holds.Any(h=>h.y>-.15f))return true;
                if(start<0&&i>=20&&hung)start=i;
                if(start>=0)
                {
                    var cycle=(i-start)%45;
                    if(cycle==0&&!hung&&holds.Length>0){start++;cycle=-1;}
                    if(cycle==0)over=holds.Any(h=>h.y>-.15f);
                    if(cycle>=0){P.Jump=cycle<2;if(cycle==(over?6:7))_pair.Buttons(0,false,false);if(cycle==(over?44:10))_pair.Buttons(0,true,true);if(over&&cycle>=5)P.Move=new Vector2(0,.6f);}
                }
                Tick();
                if(!P.Climbing&&P.Rig.Supported&&Root.y>-.05f){_pair.Buttons(0,false,false);return true;}
                if(Root.y<-2.9f)return false;
            }
            return false;
        }

        [UnityTest] public IEnumerator OffAnEdgeAPressGrabsTheSideAndTheClimberGetsBackOnTop()
        {
            foreach(var (speed,press) in new[]{(2f,.3f),(0f,.6f),(2.5f,.05f),(2f,1f)})
            {
                Create();
                Assert.IsTrue(Fall(speed,press),$"shoved {speed} m/s, pressed {press} m down: no hold");
                Assert.AreEqual(0,_pair.PhysicalPunches.Kicks,"the press was a jump kick");
                var hold=Holds.Max(h=>h.y);
                Assert.IsTrue(Climb(900),$"shoved {speed} m/s, pressed {press} m down, caught at {hold:F2}: not back on top (root {Root.y:F2})");
                Debug.Log($"Climb recovery: shoved {speed} m/s, pressed {press} m down: caught at {hold:F2}, {P.WallJumps} wall jumps, hang left {P.HangLeft:F1} s");
                for(var i=0;i<5;i++)Tick();
                Assert.AreEqual(_pair.HangSeconds,P.HangLeft,1e-3f,"standing again did not fill the hang");
                yield return Cleanup();
            }
        }

        [UnityTest] public IEnumerator AJumpOnTheFloorStillKicksAndAPressOverADropDoesNot()
        {
            Create();
            // A hop on the platform: the press in the air is the jump kick.
            P.Jump=true;Tick();P.Jump=false;for(var i=0;i<6;i++)Tick();
            Assert.IsFalse(_pair.OverDrop(0));
            _pair.SubmitPhysicalHandEdge(0,0,true);Tick();_pair.SubmitPhysicalHandEdge(0,0,false,Dt);
            for(var i=0;i<60;i++)Tick();
            Assert.AreEqual(1,_pair.PhysicalPunches.Kicks,"no jump kick from a hop on the floor");
            yield return Cleanup();
            // Past the edge with 3 m of air below: the press reaches for a hold at once.
            Create();
            P.Rig.ApplyKnockback(new Vector3(0,0,-3.5f));var seeking=false;
            for(var i=0;i<60&&!seeking;i++)
            {
                if(_pair.OverDrop(0)){_pair.Buttons(0,true,true);Tick();seeking=P.Hands.All(h=>h.Phase==ActiveGrabPairReview.HandPhase.Seeking||h.Phase==ActiveGrabPairReview.HandPhase.Holding);break;}
                Tick();
            }
            Assert.IsTrue(seeking,"the hands did not reach at the press");Assert.AreEqual(0,_pair.PhysicalPunches.Kicks);
            yield return null;
        }

        [UnityTest] public IEnumerator AHangRunsOutShakingAndTakesNoHoldUntilTheFeetAreDown()
        {
            Create();
            Assert.IsTrue(Fall(2f,.3f));Assert.IsTrue(Climb(600,true),"never hung from the top");
            float hung=0,early=0,late=0,earlyLow=9,earlyHigh=-9,lateLow=9,lateHigh=-9;var i=0;
            for(;i<400&&P.HangDrops==0;i++)
            {
                var off=-Root.z;
                if(P.HangLeft>_pair.HangShake+.3f&&i>30){earlyLow=Mathf.Min(earlyLow,off);earlyHigh=Mathf.Max(earlyHigh,off);}
                if(P.HangLeft<.5f){lateLow=Mathf.Min(lateLow,off);lateHigh=Mathf.Max(lateHigh,off);}
                Tick();
            }
            early=earlyHigh-earlyLow;late=lateHigh-lateLow;
            Assert.AreEqual(1,P.HangDrops,"the hang never ran out");Assert.AreEqual(0,Holds.Length);
            Assert.AreEqual("HangSpent",P.LastRelease);
            Assert.Greater(late,early+.008f,$"no shake at the end of the hang (sway {early*1000:F0} mm before, {late*1000:F0} mm in the last half second)");
            // Falling, the grabs pressed again take no hold.
            for(var k=0;k<6;k++)Tick();_pair.Buttons(0,false,false);Tick();Tick();_pair.Buttons(0,true,true);
            var landed=false;
            for(var k=0;k<200&&!landed;k++){Tick();Assert.AreEqual(0,Holds.Length,"held the wall with the hang spent");landed=P.Rig.Supported;}
            Assert.IsTrue(landed);_pair.Buttons(0,false,false);for(var k=0;k<10;k++)Tick();
            Assert.AreEqual(_pair.HangSeconds,P.HangLeft,1e-3f,"the feet on the ground did not fill the hang");
            Debug.Log($"Hang: let go {i*Dt:F2} s after reaching the top hold, sway {early*1000:F0} mm before, {late*1000:F0} mm in the last half second");
            yield return null;
        }

        [UnityTest] public IEnumerator AHitOnAHangingPlayerTakesHangTimeOff()
        {
            // The hit is given directly: a punch from the top seldom reaches a hanging player yet (see HangSeconds).
            Create();
            Assert.IsTrue(Fall(2f,.3f));Assert.IsTrue(Climb(600,true),"never hung from the top");
            for(var k=0;k<30;k++)Tick();
            var left=P.HangLeft;Assert.Greater(left,_pair.HangHitCost+.5f);
            _pair.HitHanging(0);
            Assert.AreEqual(_pair.HangHitCost,left-P.HangLeft,1e-3f);Assert.AreEqual(1,P.HangHits);
            var i=0;for(;i<400&&P.HangDrops==0;i++)Tick();
            Assert.AreEqual(1,P.HangDrops);Assert.AreEqual((left-_pair.HangHitCost)/Dt,i,3,"it did not let go when the shortened hang ran out");
            // Standing, a hit takes nothing.
            for(var k=0;k<200&&!P.Rig.Supported;k++)Tick();_pair.Buttons(0,false,false);for(var k=0;k<10;k++)Tick();
            _pair.HitHanging(0);Assert.AreEqual(_pair.HangSeconds,P.HangLeft,1e-3f);
            yield return null;
        }

        [UnityTest] public IEnumerator ASurfaceMarkedNoGripIsNotHeld()
        {
            Create();
            _pair.transform.Find("Stage2Floor").gameObject.AddComponent<ReviewNoGrip>();
            Assert.IsFalse(Fall(2f,.3f,200),"held a surface marked no grip");
            Assert.Less(Root.y,-2.5f);
            yield return null;
        }

        [UnityTest] public IEnumerator TheTopJumpedOverIsTheSurfaceAboveTheHold()
        {
            // A ledge whose top slopes sideways: .55 m where the climber stands, the block's bounds .29 m higher.
            Create(false);
            var ledge=Block("Sloped ledge",new Vector3(0,.55f-.4f/Mathf.Cos(12*Mathf.Deg2Rad),-.3f),new Vector3(3,.8f,1.2f));ledge.transform.rotation=Quaternion.Euler(0,0,12);
            UnityEngine.Physics.SyncTransforms();
            Assert.Greater(ledge.GetComponent<Collider>().bounds.max.y,.8f);
            // The ledge's face is at z -.9; the climber starts at -1.5: grabs up, walks in, jumps holding the top, lets go
            // as it leaves and moves in (the low ledge climb).
            int climb=-1,top=-1;
            for(var tick=0;tick<540&&top<0;tick++)
            {
                if(tick==15)_pair.Buttons(0,true,true);
                var holding=Holds.Length;if((holding>0||P.Climbing)&&climb<0)climb=tick;
                var cycle=climb>=0&&tick>=climb+30?(tick-climb-30)%45:-1;
                P.Jump=cycle>=0&&cycle<2&&P.Climbing;
                if(cycle==6)_pair.Buttons(0,false,false);if(cycle==44)_pair.Buttons(0,true,true);
                var handsUp=P.Rig.HandPosition(0).y>.58f&&P.Rig.HandPosition(1).y>.58f;
                var approach=holding==0&&climb<0&&(-.90f-Root.z>.45f||handsUp);
                P.Move=tick>=40&&approach||climb>=0&&tick>=climb+30?new Vector2(0,.6f):Vector2.zero;
                Tick();
                if(!P.Climbing&&P.Rig.Supported&&Root.y>.45f)top=tick;
            }
            Debug.Log($"Sloped ledge: wall jumps {P.WallJumps} (over the top {P.TopJumps}), on top t{top}, root y {Root.y:F2}");
            Assert.GreaterOrEqual(P.TopJumps,1,"holding the real top was not a jump over it");
            Assert.GreaterOrEqual(top,0,"did not get onto the sloped ledge");
            yield return null;
        }
    }
}
