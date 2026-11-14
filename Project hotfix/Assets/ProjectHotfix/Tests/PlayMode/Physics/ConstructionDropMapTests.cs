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
    // solid but the tower's own core under the slab (no place to land or hold) and the four obstacles put on the roof
    // on purpose, alike for the two halves of it.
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

        [UnityTest] public IEnumerator OnlyTheCoreAndTheObstaclesAreSolid()
        {
            Create();
            var map=_scene.GetRootGameObjects().Single(o=>o.name=="MAP_P00_CONSTRUCTION_DROP");
            var solid=map.GetComponentsInChildren<Collider>();var renderers=map.GetComponentsInChildren<Renderer>().Length;
            Debug.Log($"MAP P00: {renderers} renderers, solid: {string.Join(", ",solid.Select(c=>c.name+" "+c.bounds.size.ToString("F1")+" top "+c.bounds.max.y.ToString("F2")))}; floor {_pair.FloorSize}, view far {_pair.View.farClipPlane}, fog {RenderSettings.fog}");
            var obstacles=ConstructionDropGreybox.Obstacles;var roof=ConstructionDropGreybox.Roof;
            Assert.That(solid.Length,Is.EqualTo(1+obstacles.Length),"the background cannot be stood on, hit or put between camera and character");
            var core=solid.Single(c=>c.GetComponentInParent<ReviewNoGrip>()!=null);
            foreach(var box in solid.Where(c=>c!=core))
            {
                var b=box.bounds;
                Assert.That(b.min.y,Is.EqualTo(0).Within(.01f),box.name+" stands on the roof");Assert.That(b.max.y,Is.LessThan(.9f),box.name+" is low enough to see over");
                Assert.That(Mathf.Abs(b.center.x)+b.extents.x,Is.LessThan(roof.x*.5f-ConstructionDropGreybox.EdgeBand+.01f));Assert.That(Mathf.Abs(b.center.z)+b.extents.z,Is.LessThan(roof.z*.5f-ConstructionDropGreybox.EdgeBand+.01f),box.name+" leaves the edge band free");
                foreach(var spawn in ConstructionDropGreybox.Spawns)Assert.That(Vector3.Distance(b.ClosestPoint(new Vector3(spawn.x,b.center.y,spawn.z)),new Vector3(spawn.x,b.center.y,spawn.z)),Is.GreaterThan(1f),box.name+" is clear of the spawns");
                Assert.That(solid.Any(o=>o!=box&&o!=core&&Vector3.Distance(o.bounds.center,new Vector3(-b.center.x,b.center.y,-b.center.z))<.01f&&Vector3.Distance(o.bounds.size,b.size)<.01f),Is.True,box.name+" has its twin across the middle");
            }
            Assert.That(map.GetComponentsInChildren<MeshFilter>().All(f=>f.sharedMesh!=null),Is.True,"every model of the kit was found");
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

        // One bot south of the north beam stack, its opponent north of it on the edge band: they do not stand pushing at
        // the steel between them, they go round it and meet.
        [UnityTest] public IEnumerator BotsGoRoundAnObstacleToMeet()
        {
            var stack=ConstructionDropGreybox.Obstacles[0];
            var spawns=new[]{new Vector3(stack.At.x,0,stack.At.y-1.3f),new Vector3(stack.At.x,180,stack.At.y+1f),new Vector3(5.5f,-90,-3.5f),new Vector3(3.5f,90,-3.5f)};
            Create(spawns);
            var start=Vector3.ProjectOnPlane(Root(1)-Root(0),Vector3.up).magnitude;var nearest=start;var at=-1;
            for(var i=0;i<600;i++){Tick();var d=Vector3.ProjectOnPlane(Root(1)-Root(0),Vector3.up).magnitude;if(d<nearest){nearest=d;at=i;}}
            Debug.Log($"MAP P00 round the stack: {start:F2} m apart across it at the start, nearest {nearest:F2} m after {(at-180)*Dt:F1} s of fighting; both in {!_pair.Players[0].Out&&!_pair.Players[1].Out}");
            Assert.That(nearest,Is.LessThan(.8f),"they reach each other round the stack");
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
