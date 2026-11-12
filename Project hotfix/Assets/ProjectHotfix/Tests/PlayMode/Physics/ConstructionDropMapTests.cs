using System;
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
    // The first map's greybox (2026-11-12, ConstructionDropGreybox): the edge-test fight on the roof of a tower, with a
    // town round it for the per-player camera to look at. The dressing must not change the fight: nothing in it is
    // solid but the tower's own core under the slab, and that is no place to land or hold.
    public sealed class ConstructionDropMapTests
    {
        private const float Dt=1f/60;
        private Scene _scene,_was;private ActiveGrabPairReview _pair;
        private static string Model=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../BlenderSource/Characters/C1B-RW-046-slim-body/R43Character.bytes"));
        private void Create(Vector3[] spawns=null,bool bots=true)
        {
            _was=SceneManager.GetActiveScene();
            _scene=SceneManager.CreateScene("Construction Drop "+Guid.NewGuid().ToString("N").Substring(0,6),new CreateSceneParameters(LocalPhysicsMode.Physics3D));SceneManager.SetActiveScene(_scene);
            _pair=ActiveGrabPairReview.Create(_scene,3f,ActiveGrabPairReview.GrabMotion.AdaptiveReach,Model,matchHandEnvelope:true,players:4,spawnPoints:spawns??ConstructionDropGreybox.Spawns);
            _pair.EnableStandingSkinContacts=_pair.EnableLiftThrow=_pair.EnablePhysicalPunch=true;
            _pair.UseStrikeStyle(ActiveUpperBodyReview.ReviewStrikeStyle.BodyStrike);_pair.UseFightThrows();
            _pair.ThirdPerson=true;_pair.PunchOnPress=true;_pair.ManualStep=true;_pair.ReadKeyboard=false;_pair.LightPunchLegs=true;
            _pair.EnableBots=bots;_pair.BotFrom=0;_pair.EnableRounds=true;
            ConstructionDropGreybox.Build(_scene,_pair);
            UnityEngine.Physics.SyncTransforms();
        }
        private void Tick(){_pair.Look(default,Dt);_pair.Step(Dt);_scene.GetPhysicsScene().Simulate(Dt);_pair.CapturePhysics();}
        private Vector3 Root(int p)=>_pair.Players[p].Rig.Actor.Motor.Body.position;
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(_was.IsValid())SceneManager.SetActiveScene(_was);
            if(_scene.IsValid()&&_scene.isLoaded){var op=SceneManager.UnloadSceneAsync(_scene);while(!op.isDone)yield return null;}
        }

        [UnityTest] public IEnumerator OnlyTheBareCoreUnderTheSlabIsSolid()
        {
            Create();
            var map=_scene.GetRootGameObjects().Single(o=>o.name=="MAP_P00_CONSTRUCTION_DROP");
            var solid=map.GetComponentsInChildren<Collider>();var renderers=map.GetComponentsInChildren<Renderer>().Length;
            Debug.Log($"MAP P00: {renderers} renderers, solid: {string.Join(", ",solid.Select(c=>c.name+" "+c.bounds.size.ToString("F1")+" top "+c.bounds.max.y.ToString("F2")))}; floor {_pair.FloorSize}, view far {_pair.View.farClipPlane}, fog {RenderSettings.fog}");
            Assert.That(solid.Length,Is.EqualTo(1),"the background cannot be stood on, hit or put between camera and character");
            var core=solid[0];var roof=ConstructionDropGreybox.Roof;
            Assert.That(core.GetComponentInParent<ReviewNoGrip>(),Is.Not.Null,"the core is never held");
            Assert.That(core.bounds.max.y,Is.LessThanOrEqualTo(-roof.y+.001f),"it starts under the slab");
            Assert.That(core.bounds.extents.x,Is.LessThan(roof.x*.5f-.3f));Assert.That(core.bounds.extents.z,Is.LessThan(roof.z*.5f-.3f),"and is set in from its sides");
            Assert.That(_pair.FloorSize,Is.EqualTo(roof));
            Assert.That(_pair.View.clearFlags,Is.EqualTo(CameraClearFlags.Skybox));Assert.That(_pair.View.farClipPlane,Is.GreaterThan(600f),"the view reaches the far skyline");
            Assert.That(RenderSettings.fog,Is.True);Assert.That(RenderSettings.skybox,Is.Not.Null);
            Assert.That(map.GetComponentsInChildren<MonoBehaviour>().Count(c=>c.GetType().Name=="Volume"),Is.EqualTo(1),"the picture is graded");
            Assert.That(_scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Light>()).Count(l=>l.isActiveAndEnabled&&l.type==LightType.Directional),Is.EqualTo(1),"one sun");
            yield return null;
        }

        [UnityTest] public IEnumerator FourPlayersStandOnTheRoofAndTheBotsFight()
        {
            Create();var spawns=ConstructionDropGreybox.Spawns;
            for(var i=0;i<120;i++)Tick();
            for(var p=0;p<4;p++)
            {
                var off=Vector3.ProjectOnPlane(Root(p)-new Vector3(spawns[p].x,0,spawns[p].z),Vector3.up).magnitude;
                Assert.That(_pair.Players[p].Rig.RagdollActive,Is.False,$"player {p+1} stands");Assert.That(off,Is.LessThan(.3f),$"player {p+1} at its spawn through the countdown");
                Assert.That(Root(p).y,Is.GreaterThan(-.05f));
            }
            var hits=0;for(var i=0;i<600;i++){Tick();hits=Mathf.Max(hits,_pair.PhysicalPunches.Hits.Count);}
            Debug.Log($"MAP P00 fight: {hits} hits in 10 s after the countdown, {_pair.AliveCount} of 4 in");
            Assert.That(hits,Is.GreaterThan(3),"the bots meet and fight");
            yield return null;
        }

        // Knocked limp half a metre from the east edge with a shove outward: it goes over, down past the bare core and
        // out. Nothing under the roof catches it.
        [UnityTest] public IEnumerator ABodyKnockedOverTheEdgeFallsOut()
        {
            var spawns=ConstructionDropGreybox.Spawns;spawns[0]=new Vector3(ConstructionDropGreybox.Roof.x*.5f-.5f,90,0);
            Create(spawns,false);
            for(var i=0;i<30;i++)Tick();
            Assert.That(_pair.Players[0].Rig.BeginKnockdown(new Vector3(2.5f,0,0)),Is.True);
            var outAt=-1;var lowest=0f;
            for(var i=0;i<480&&outAt<0;i++){Tick();if(_pair.Players[0].Out)outAt=i;else lowest=Mathf.Min(lowest,Root(0).y);}
            Debug.Log($"MAP P00 edge: out {(outAt<0?"never":$"after {outAt*Dt:F2} s")} ({_pair.Players[0].OutReason}), lowest seen {lowest:F2} m");
            Assert.That(outAt,Is.GreaterThan(0),"over the edge is out");Assert.That(_pair.Players[0].OutReason,Is.EqualTo("Fall"));
            Assert.That(outAt*Dt,Is.LessThan(4f),"without stopping on the way down");
            yield return null;
        }
    }
}
