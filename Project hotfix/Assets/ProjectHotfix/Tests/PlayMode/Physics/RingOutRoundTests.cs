using System.Collections;
using System.IO;
using NUnit.Framework;
using ProjectHotfix.PhysicsJump;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ProjectHotfix.Physics.Tests
{
    // Ring-out, the round around it and the view of a player who cannot act (2026-11-11): on a platform with open edges a
    // player who falls 4 m below the top is out, the one left wins and the next round starts by itself with both standing;
    // knocked down, player 1's view lets go of the shoulder and looks around freely; out, it follows a player still in.
    public sealed class RingOutRoundTests
    {
        private const float Dt=1f/60;
        private Scene _scene;private ActiveGrabPairReview _pair;
        private static string Model=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../BlenderSource/Characters/C1B-RW-046-slim-body/R43Character.bytes"));
        private void Create(bool rounds)
        {
            _scene=SceneManager.CreateScene("Ring out",new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            _pair=ActiveGrabPairReview.Create(_scene,3f,ActiveGrabPairReview.GrabMotion.AdaptiveReach,Model,matchHandEnvelope:true);
            _pair.EnableStandingSkinContacts=_pair.EnableLiftThrow=_pair.EnablePhysicalPunch=true;
            _pair.UseStrikeStyle(ActiveUpperBodyReview.ReviewStrikeStyle.BodyStrike);_pair.UseFightThrows();
            _pair.ThirdPerson=true;_pair.PunchOnPress=true;_pair.ManualStep=true;_pair.ReadKeyboard=false;
            // The edge test scene's platform: 14 x 10 m, 1.5 m thick, nothing under it.
            _pair.UseFloor(new Vector3(14,1.5f,10));
            UnityEngine.Physics.SyncTransforms();for(var i=0;i<60;i++)Tick();
            _pair.EnableRounds=rounds;_pair.CountdownSeconds=1;_pair.RoundOverSeconds=1;
        }
        private void Tick(Vector2 mouse=default){_pair.Look(mouse,Dt);_pair.Step(Dt);_scene.GetPhysicsScene().Simulate(Dt);_pair.CapturePhysics();}
        private Vector3 Position(int player)=>_pair.Players[player].Rig.Actor.Motor.Body.position;
        private bool Until(int limit,System.Func<bool> done,System.Action each=null){for(var i=0;i<limit;i++){if(done())return true;each?.Invoke();Tick();}return done();}
        [UnityTearDown] public IEnumerator Cleanup(){if(_scene.IsValid()&&_scene.isLoaded){var op=SceneManager.UnloadSceneAsync(_scene);while(!op.isDone)yield return null;}}

        [UnityTest] public IEnumerator FallingOffEndsTheRoundAndTheNextStartsWithBothStanding()
        {
            Create(true);var players=_pair.Players;var spawn=Position(1);
            // Nobody moves through the countdown.
            Assert.IsTrue(Until(120,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Fight,()=>players[1].Move=new Vector2(0,1)));
            Assert.Less(Vector3.Distance(spawn,Position(1)),.05f,"moved during the countdown");
            // Player 2 runs off the far edge.
            Assert.IsTrue(Until(900,()=>players[1].Out,()=>{players[1].Move=new Vector2(0,1);players[1].Sprint=true;}),"never out");
            Assert.AreEqual("Fall",players[1].OutReason);Assert.IsFalse(players[1].Rig.gameObject.activeSelf);Assert.IsFalse(players[0].Out);
            Tick();
            Assert.AreEqual(ActiveGrabPairReview.RoundPhase.Over,_pair.Round);Assert.AreEqual(0,_pair.Winner);Assert.AreEqual(1,_pair.Wins[0]);Assert.AreEqual(0,_pair.Wins[1]);
            // The next round: both back where they started, standing, and able to move again after the countdown.
            Assert.IsTrue(Until(120,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Countdown));
            Assert.IsFalse(players[1].Out);Assert.IsTrue(players[1].Rig.gameObject.activeSelf);Assert.IsFalse(players[1].Rig.RagdollActive);
            Assert.Less(Vector3.Distance(spawn,Position(1)),.05f,"not back at its spawn");
            Assert.IsTrue(Until(120,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Fight));
            for(var i=0;i<90;i++){players[1].Move=new Vector2(0,-1);Tick();}
            Assert.Greater(spawn.z-Position(1).z,.8f,"cannot walk after coming back");
            Assert.AreEqual(2,_pair.RoundNumber);
            yield return null;
        }

        [UnityTest] public IEnumerator ALimpBodyFallingOffIsOutAndStandsAgainNextRound()
        {
            Create(true);var players=_pair.Players;
            _pair.UseFloor(new Vector3(14,1.5f,4));
            Assert.IsTrue(Until(120,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Fight));
            Assert.IsTrue(players[1].Rig.BeginLaunch(new Vector3(0,2f,4f),new Vector3(3,0,0)));
            Assert.IsTrue(Until(600,()=>players[1].Out),"never out");
            Assert.IsTrue(Until(240,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Fight&&_pair.RoundNumber==2));
            Assert.IsFalse(players[1].Rig.RagdollActive);
            // It can still be knocked down and get up.
            Assert.IsTrue(players[1].Rig.BeginKnockdown(new Vector3(0,0,-1.5f)));
            Assert.IsTrue(Until(900,()=>!players[1].Rig.RagdollActive),"did not get up");
            Assert.IsFalse(players[1].Out);
            yield return null;
        }

        [UnityTest] public IEnumerator KnockedDownTheViewLooksAroundFreelyAndReturnsToTheShoulder()
        {
            Create(false);var rig=_pair.Players[0].Rig;var counts=1/_pair.LookSensitivity;
            Assert.IsTrue(rig.BeginKnockdown(new Vector3(.6f,0,-1.6f)));
            for(var i=0;i<30;i++)Tick();
            Assert.AreEqual(1f,_pair.FreeViewWeight,1e-4f);
            // The view turns with the mouse while down, all the way round and further up and down than standing.
            var yaw=_pair.LookYaw;var forward=_pair.View.transform.forward;
            for(var i=0;i<45;i++)Tick(new Vector2(2*counts,0));
            _pair.Present(1);
            Assert.AreEqual(90f,_pair.LookYaw-yaw,.5f);Assert.Greater(Vector3.Angle(forward,_pair.View.transform.forward),60f,"the camera did not turn");
            for(var i=0;i<40;i++)Tick(new Vector2(0,-3*counts));
            Assert.Greater(_pair.LookPitch,_pair.LookPitchMax+10,"cannot look down past the standing limit");
            for(var i=0;i<60;i++)Tick(new Vector2(0,4*counts));
            Assert.Less(_pair.LookPitch,_pair.LookPitchMin-10,"cannot look up past the standing limit");
            // The camera stays on the body: it is in the middle of the picture, within the free view's distance.
            _pair.Present(1);
            var body=rig.Actor.Motor.Body.position;var seen=_pair.View.WorldToViewportPoint(body+Vector3.up*.2f);
            Assert.Less(Vector3.Distance(_pair.View.transform.position,body),_pair.FreeViewDistance+1f);
            // Standing again the shoulder camera and its pitch limits are back.
            Assert.IsTrue(Until(900,()=>!rig.RagdollActive),"did not get up");
            for(var i=0;i<60;i++)Tick();
            Assert.AreEqual(0f,_pair.FreeViewWeight,1e-4f);Assert.GreaterOrEqual(_pair.LookPitch,_pair.LookPitchMin-.01f);Assert.LessOrEqual(_pair.LookPitch,_pair.LookPitchMax+.01f);
            Debug.Log($"Downed view: body at viewport {seen:F2} while looking up from the floor");
            yield return null;
        }

        // Knocked down, the view never goes into the body it watches (2026-11-19: lying, the root sits a few cm into the
        // floor, the free view's casts started with their sphere on the floor, read it as a wall at 0 m, and put the
        // camera at its least distance from a pivot at floor height, inside the body lying there). Four falls, the view
        // turning all the while, level, looking up from the floor and looking down on the body.
        [UnityTest] public IEnumerator KnockedDownTheCameraStaysOutOfTheBody()
        {
            Create(false);var rig=_pair.Players[0].Rig;var counts=1/_pair.LookSensitivity;var mesh=new Mesh();var closest=float.MaxValue;var down=0;
            foreach(var push in new[]{new Vector3(.6f,0,-1.6f),new Vector3(0,0,1.8f),new Vector3(1.7f,0,.2f),new Vector3(-1.7f,0,-.4f)})
            {
                Assert.IsTrue(Until(900,()=>!rig.RagdollActive),"did not get up");
                Assert.IsTrue(Until(600,()=>rig.BeginKnockdown(push)),"could not be knocked down again");
                for(var i=0;i<600&&rig.RagdollActive;i++)
                {
                    var pitch=i<200?8f:i<400?-40f:70f;
                    Tick(new Vector2(1.5f*counts,(_pair.LookPitch-pitch)*counts*.2f));_pair.Present(1);down++;
                    closest=Mathf.Min(closest,SkinDistance(rig,_pair.View.transform.position,mesh));
                }
            }
            Debug.Log($"Downed camera: nearest own skin {closest:F3} m over {down} ticks down");
            Assert.Greater(down,400,"was hardly down");
            Assert.Greater(closest,.08f,"the camera went into the body it watches");
            yield return null;
        }
        private static float SkinDistance(ActiveUpperBodyReview rig,Vector3 point,Mesh mesh)
        {
            var skin=rig.Actor.Pose.GetComponentInChildren<SkinnedMeshRenderer>();skin.BakeMesh(mesh,true);
            var m=skin.transform.localToWorldMatrix;var best=float.MaxValue;
            foreach(var v in mesh.vertices)best=Mathf.Min(best,(m.MultiplyPoint3x4(v)-point).sqrMagnitude);
            return Mathf.Sqrt(best);
        }

        [UnityTest] public IEnumerator OutOfTheRoundTheViewFollowsThePlayerStillIn()
        {
            Create(true);var players=_pair.Players;var counts=1/_pair.LookSensitivity;
            Assert.IsTrue(Until(120,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Fight));
            Assert.AreEqual(0,_pair.ViewIndex);
            // Player 1 walks backwards off its own edge.
            _pair.RoundOverSeconds=3;
            Assert.IsTrue(Until(900,()=>players[0].Out,()=>players[0].Move=new Vector2(0,-1)),"never out");
            Assert.AreEqual(1,_pair.ViewIndex);
            for(var i=0;i<60;i++)Tick(new Vector2(counts,0));
            _pair.Present(1);
            Assert.AreEqual(1f,_pair.FreeViewWeight,1e-4f);
            Assert.Less(Vector3.Distance(_pair.View.transform.position,Position(1)),_pair.FreeViewDistance+1.2f,"the camera is not with the player still in");
            var seen=_pair.View.WorldToViewportPoint(Position(1)+Vector3.up*.5f);
            Assert.IsTrue(seen.z>0&&seen.x>.2f&&seen.x<.8f&&seen.y>.1f&&seen.y<.9f,$"the watched player is not in the picture: {seen}");
            // The next round the view is behind player 1 again.
            Assert.IsTrue(Until(400,()=>_pair.Round==ActiveGrabPairReview.RoundPhase.Fight&&_pair.RoundNumber==2));
            for(var i=0;i<30;i++)Tick();
            _pair.Present(1);
            Assert.AreEqual(0,_pair.ViewIndex);Assert.AreEqual(0f,_pair.FreeViewWeight,1e-4f);
            Assert.Less(Vector3.Distance(_pair.View.transform.position,Position(0)),_pair.CameraDistance+1.2f);
            yield return null;
        }
    }
}
