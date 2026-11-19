using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectHotfix.PhysicsJump
{
    // Third-person fight (2026-10-28 review: "마우스로 바라보게 하고 움직이게 하자, tps 전투"). The mouse turns player 1's view
    // (yaw, pitch) and the body faces the view's yaw; WASD move relative to the view. The camera
    // orbits behind player 1 and is pulled in front of anything between it and the character, so the character is never
    // hidden. Esc frees the cursor (and pauses input, as before).
    public sealed partial class ActiveGrabPairReview
    {
        public bool ThirdPerson;
        // Degrees per mouse count; pitch positive looks down.
        public float LookSensitivity=.12f,LookPitchMin=-25f,LookPitchMax=65f,LookPitchStart=14f;
        // Over the right shoulder and just above the head (2026-10-28: centred at chest height the opponent ahead was hidden
        // behind the character, and pulled in by a wall the view was all head). CameraHead is the point inside the
        // character the shoulder offset is cast from, so nothing can come between the character and the pivot.
        public float CameraDistance=2.2f,CameraPivotHeight=.95f,CameraShoulder=.32f,CameraHead=.8f,CameraRadius=.14f,CameraMinimumDistance=.25f,CameraFieldOfView=60f,CameraReturnSpeed=3f;
        // The body's yaw follows the view's (2026-10-28 probe, a 90 deg turn over 4 ticks then mouse sweeps): the lock-on
        // turn (80/16 on the root's own yaw rate, capped 100 rad/s²) settled in 26 ticks and trailed a 360 deg/s sweep by
        // 66 deg. Damped on the root's own rate at any higher gain it swung ±35 deg every tick: the 8 kg root rattles on
        // its joints about the heavier trunk and arms, so the damping reads the whole body's yaw rate (BodyYawRate).
        public float LookTurnStiffness=250f,LookTurnDamping=32f,LookTurnMaxAcceleration=600f;
        // The view pumping in and out (2026-11-12 review: "가려지면 확대됐다가 원래크기로 돌아갔다가 … 너무 별로"): anything
        // touching the 2.2 m line to the camera for one frame pulled the view in at once, and it started back out the
        // next frame, so a post the view swept past or a body crossing behind zoomed it in and out over and over
        // (measured on the old rule, sweeping past a .22 m post: 19 moves of over .25 m in 10 s, up to 1.19 m in one
        // frame). It is still pulled in, but something narrow (a body: anything on a rigidbody; or level geometry
        // thinner than CameraNarrowWidth either side of where it is touched: a post, a rail) has to stay in the way for
        // CameraNarrowGrace before it counts, and the view then closes at CameraNarrowPullSpeed instead of jumping. A
        // wall or the floor still pulls it in at once (waiting there would put the camera inside it). Once clear it
        // stays in for CameraReturnDelay, so being covered again in that time is one stay and not another zoom, then
        // eases out over CameraReturnSeconds (no faster than CameraReturnSpeed).
        public float CameraReturnDelay=.35f,CameraReturnSeconds=.25f,CameraNarrowGrace=.5f,CameraNarrowPullSpeed=5f,CameraNarrowWidth=.45f;
        private struct CameraBoom{public float Now,Hold,Rate,Blocked;}
        private CameraBoom _boom=new CameraBoom{Now=-1},_shoulderBoom=new CameraBoom{Now=-1};
        private ulong _cameraTick;
        // Looking around while it cannot act (2026-11-11 review: "쓰러졌을때 자유럽게 카메라를 돌려서 볼 수 있게"): knocked
        // down, tumbling or getting up, the view lets go of the shoulder and orbits the body where it lies, from further
        // out and with the pitch nearly free (up from the floor at whoever stands over it, or straight down on itself).
        // Out of the round it does the same about a player still in it; a click moves on to the next. The body does not
        // turn with the view while down (it never did: MovePlayer is not run for a limp body).
        public float FreeViewDistance=2.8f,FreeViewPitchMin=-50f,FreeViewPitchMax=85f,FreeViewLyingHeight=.4f,FreeViewStandingHeight=.9f,FreeViewBlendSeconds=.3f,FreeViewFollowSeconds=.12f;
        public float FreeViewWeight {get;private set;}
        private float _freeViewHeight=-1;private int _spectate=-1;
        // The player the camera frames: player 1, or once it is out the one being watched.
        public int ViewIndex
        {
            get
            {
                if(Players==null||!Players[0].Out)return 0;
                if(_spectate<=0||_spectate>=Players.Length||Players[_spectate].Out)_spectate=Array.FindIndex(Players,p=>!p.Out);
                return _spectate<0?0:_spectate;
            }
        }
        public void CycleSpectate()
        {
            if(Players==null||!Players[0].Out)return;
            for(var step=1;step<=Players.Length;step++){var next=(Mathf.Max(0,_spectate)+step)%Players.Length;if(!Players[next].Out){_spectate=next;return;}}
        }
        private bool FreeView
        {
            get
            {
                if(Players[0].Out)return true;
                var rig=Players[0].Rig;return rig.RagdollActive&&!rig.Dropkicking&&!rig.ClimbingRagdoll;
            }
        }
        public float LookYaw {get;private set;}
        public float LookPitch {get;private set;}=12f;
        private float _previousLookYaw,_previousLookPitch,_lookYawRate;
        private bool _lookMoved,_lookStarted;
        private Vector3 _previousRoot,_currentRoot;
        private readonly RaycastHit[] _cameraHits=new RaycastHit[32];
        private readonly HashSet<Rigidbody> _cameraIgnore=new HashSet<Rigidbody>();

        public Vector3 LookForward=>Quaternion.Euler(0,LookYaw,0)*Vector3.forward;
        // Movement input in the view's frame, as the world-plane Move every other system reads.
        public Vector2 ViewMove(Vector2 input)
        {
            if(!ThirdPerson)return input;
            var world=Quaternion.Euler(0,LookYaw,0)*new Vector3(input.x,0,input.y);
            return new Vector2(world.x,world.z);
        }
        // Once per fixed step, before the step: the view turned by this step's mouse motion.
        public void Look(Vector2 mouseDelta,float seconds)
        {
            if(!_lookStarted)StartLook();
            _previousLookYaw=LookYaw;_previousLookPitch=LookPitch;
            _lookMoved=mouseDelta.sqrMagnitude>0;
            LookYaw+=mouseDelta.x*LookSensitivity;
            // The free view's wider pitch comes in and goes out with it: standing again the view is eased back inside the
            // shoulder camera's range.
            FreeViewWeight=Mathf.MoveTowards(FreeViewWeight,_lookStarted&&Players!=null&&FreeView?1:0,seconds/Mathf.Max(.01f,FreeViewBlendSeconds));
            LookPitch=Mathf.Clamp(LookPitch-mouseDelta.y*LookSensitivity,Mathf.Lerp(LookPitchMin,FreeViewPitchMin,FreeViewWeight),Mathf.Lerp(LookPitchMax,FreeViewPitchMax,FreeViewWeight));
            _lookYawRate=(LookYaw-_previousLookYaw)*Mathf.Deg2Rad/Mathf.Max(1e-4f,seconds);
        }
        private void StartLook()
        {
            _lookStarted=true;
            var body=Players[0].Rig.Actor.Motor.Body;var forward=Vector3.ProjectOnPlane(body.rotation*Vector3.forward,Vector3.up);
            LookYaw=_previousLookYaw=forward.sqrMagnitude>1e-6f?Mathf.Atan2(forward.x,forward.z)*Mathf.Rad2Deg:0;
            LookPitch=_previousLookPitch=LookPitchStart;
            _previousRoot=_currentRoot=body.position;
        }
        private void ReadLook()
        {
            var mouse=Mouse.current;
            Look(mouse!=null&&!Suppressed&&Application.isFocused?mouse.delta.ReadValue():Vector2.zero,Time.fixedDeltaTime);
        }
        // MovePlayer: player 1 faces the view (a wall it holds still turns it to the wall).
        private bool LookTurn(int index,out Vector3 direction,out float rate)
        {
            direction=default;rate=0;
            if(!ThirdPerson||index!=0||Players[0].HoldHeading)return false;
            direction=LookForward;rate=_lookYawRate;return true;
        }
        // The whole body's yaw rate: its angular momentum about the vertical through its centre of mass over its inertia
        // there. The 8 kg root's own rate is no measure of the body's turn: on its joints it rattles about the heavier
        // trunk and arms.
        private static float BodyYawRate(ActiveUpperBodyReview rig)
        {
            var root=rig.Actor.Motor.Body;var mass=root.mass;var center=root.mass*root.worldCenterOfMass;var velocity=root.mass*root.linearVelocity;
            foreach(var link in rig.Links){mass+=link.Body.mass;center+=link.Body.mass*link.Body.worldCenterOfMass;velocity+=link.Body.mass*link.Body.linearVelocity;}
            center/=mass;velocity/=mass;
            float momentum=0,inertia=0;
            void Add(Rigidbody body)
            {
                var axis=Quaternion.Inverse(body.rotation*body.inertiaTensorRotation)*Vector3.up;var d=body.inertiaTensor;
                var own=d.x*axis.x*axis.x+d.y*axis.y*axis.y+d.z*axis.z*axis.z;
                var r=Vector3.ProjectOnPlane(body.worldCenterOfMass-center,Vector3.up);var v=body.linearVelocity-velocity;
                momentum+=own*body.angularVelocity.y+body.mass*Vector3.Cross(r,v).y;inertia+=own+body.mass*r.sqrMagnitude;
            }
            Add(root);foreach(var link in rig.Links)Add(link.Body);
            return momentum/Mathf.Max(1e-6f,inertia);
        }
        // The view's turn rate fed forward through the damping, damped on the whole body's yaw rate, applied as the
        // lock-on turn is: on the root, sized by the whole body's inertia. (Aiming a step ahead as well made the body lead
        // a 360 deg/s sweep by 11 deg instead of 5.)
        private void ApplyLookTurn(ActiveUpperBodyReview rig,float error,float rate)
        {
            var root=rig.Actor.Motor.Body;
            var acceleration=Mathf.Clamp(error*LookTurnStiffness+(rate-BodyYawRate(rig))*LookTurnDamping,-LookTurnMaxAcceleration,LookTurnMaxAcceleration)*rig.ImpactMovementControl;
            var inertia=YawInertia(root,root.worldCenterOfMass);foreach(var link in rig.Links)inertia+=YawInertia(link.Body,root.worldCenterOfMass);
            root.AddTorque(Vector3.up*(acceleration*inertia),ForceMode.Force);
        }
        // After the step: the root's position for the camera's render interpolation.
        private void TrackCameraRoot()
        {
            if(!ThirdPerson||Players==null)return;
            var view=Players[ViewIndex];if(!Active(view))return;
            if(!_lookStarted)StartLook();
            // The free view trails the body (a limp root rolls and bounces; a watched player is glided to), the shoulder
            // camera is fixed to it.
            var root=view.Rig.Actor.Motor.Body.position;
            var follow=Mathf.Lerp(1,1-Mathf.Exp(-_stepSeconds/Mathf.Max(.01f,FreeViewFollowSeconds)),FreeViewWeight);
            _previousRoot=_currentRoot;_currentRoot=Vector3.Lerp(_currentRoot,root,follow);
            var height=view.Rig.RagdollActive&&!view.Rig.Dropkicking?FreeViewLyingHeight:FreeViewStandingHeight;
            _freeViewHeight=_freeViewHeight<0?height:Mathf.MoveTowards(_freeViewHeight,height,_stepSeconds*2f);
        }
        private void FrameThirdPerson(float alpha)
        {
            if(!_lookStarted)StartLook();
            View.orthographic=false;View.fieldOfView=CameraFieldOfView;View.nearClipPlane=.03f;
            var yaw=Mathf.LerpAngle(_previousLookYaw,LookYaw,alpha);var pitch=Mathf.Lerp(_previousLookPitch,LookPitch,alpha);
            var rotation=Quaternion.Euler(pitch,yaw,0);
            var free=FreeViewWeight;var freeHeight=_freeViewHeight<0?FreeViewStandingHeight:_freeViewHeight;
            var root=Vector3.Lerp(_previousRoot,_currentRoot,alpha);
            var back=rotation*Vector3.back;
            _cameraIgnore.Clear();
            var rig=Players[ViewIndex].Rig;_cameraIgnore.Add(rig.Actor.Motor.Body);foreach(var link in rig.Links)_cameraIgnore.Add(link.Body);
            if(rig.Knockdown!=null)foreach(var body in KnockdownBodies(rig))_cameraIgnore.Add(body);
            // Lying down the root sits a few cm into the floor (2026-11-19, P00 roof: -.03 to -.09 m), so the free view's
            // casts started with their sphere already on the floor, read it as a wall at 0 m, and the view closed in to
            // its least distance on a pivot at floor height: inside the body lying there. The free view's pivots are
            // lifted to start a sphere's width clear of the floor.
            if(free>0)root+=Vector3.up*(FreeViewLift(root,freeHeight*.5f)*free);
            var head=root+Vector3.up*Mathf.Lerp(CameraHead,freeHeight*.5f,free);
            // The pivot: from inside the head up and over the shoulder, kept short of anything in the way.
            var shoulder=root+Vector3.up*Mathf.Lerp(CameraPivotHeight,freeHeight,free)+Quaternion.Euler(0,yaw,0)*Vector3.right*(CameraShoulder*(1-free))-head;
            // Stepped by hand (tests, captures) the easing runs on the simulated time since the last frame.
            var dt=ManualStep?(Tick>_cameraTick?(Tick-_cameraTick)*_stepSeconds:0):Mathf.Max(0,Time.unscaledDeltaTime);_cameraTick=Tick;
            var level=CameraClear(head,shoulder.normalized,shoulder.magnitude,out var narrow);
            var pivot=head+shoulder.normalized*CameraSettle(ref _shoulderBoom,shoulder.magnitude,level,narrow,dt);
            // Pulled in front of whatever is between (walls, the floor looking up, the other player) and let out again
            // as CameraSettle has it: the character is in view, and the view does not pump.
            var full=Mathf.Lerp(CameraDistance,FreeViewDistance,free);
            level=Mathf.Max(CameraMinimumDistance,CameraClear(pivot,back,full,out narrow));
            var camera=pivot+back*CameraSettle(ref _boom,full,level,Mathf.Max(CameraMinimumDistance,narrow),dt);
            View.transform.SetPositionAndRotation(ClearOfOwnBody(camera),rotation);
        }
        // How far the free view's head point (offset above the root) is to be raised to start CameraFloorClearance
        // above the sphere's touch with the level ground under the body (bodies and props on rigidbodies are not ground).
        public float CameraFloorClearance=.06f,CameraOwnClearance=.15f;
        private readonly RaycastHit[] _viewGroundHits=new RaycastHit[16];
        private readonly Collider[] _ownOverlaps=new Collider[32];
        private float FreeViewLift(Vector3 root,float offset)
        {
            const float above=1f;
            var count=gameObject.scene.GetPhysicsScene().Raycast(root+Vector3.up*above,Vector3.down,_viewGroundHits,above+1.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            var ground=float.NegativeInfinity;
            for(var i=0;i<count;i++){var hit=_viewGroundHits[i];if(hit.collider!=null&&hit.rigidbody==null&&hit.distance>0)ground=Mathf.Max(ground,hit.point.y);}
            return float.IsNegativeInfinity(ground)?0:Mathf.Max(0,ground+CameraRadius+CameraFloorClearance-(root.y+offset));
        }
        // The casts pass through the viewed body on purpose (it must never pull the view in), so nothing kept the camera
        // out of it: wherever the view ends up, it is moved CameraOwnClearance clear of the body's colliders (out along
        // the nearest point, or up when it is inside one). All layers: a knocked-down body's parts are on Ignore Raycast.
        private Vector3 ClearOfOwnBody(Vector3 camera)
        {
            var physics=gameObject.scene.GetPhysicsScene();
            for(var pass=0;pass<3;pass++)
            {
                var count=physics.OverlapSphere(camera,CameraOwnClearance,_ownOverlaps,~0,QueryTriggerInteraction.Ignore);
                var moved=false;
                for(var i=0;i<count;i++)
                {
                    var collider=_ownOverlaps[i];var body=collider.attachedRigidbody;if(body==null||!_cameraIgnore.Contains(body))continue;
                    var away=camera-collider.ClosestPoint(camera);var distance=away.magnitude;
                    if(distance<1e-4f){camera+=Vector3.up*CameraOwnClearance;moved=true;continue;}
                    if(distance<CameraOwnClearance){camera+=away/distance*(CameraOwnClearance-distance);moved=true;}
                }
                if(!moved)break;
            }
            return camera;
        }
        // The length a boom is shown at this frame: level is as far as walls and floors let it go, narrow as far as
        // anything at all does.
        private float CameraSettle(ref CameraBoom boom,float full,float level,float narrow,float dt)
        {
            // Something narrow counts once it has been in the way for CameraNarrowGrace; clear frames run the count
            // back down, so a limb crossing now and then never adds up to it. With the view already in front of it (a
            // wall brought it there) it counts at once: letting the view out to pull it in again would be a pump too.
            var blocked=narrow<level-1e-3f;
            boom.Blocked=blocked&&boom.Now>=0&&boom.Now<=narrow+.05f?CameraNarrowGrace:Mathf.Clamp(boom.Blocked+(blocked?dt:-dt),0,CameraNarrowGrace);
            var target=boom.Blocked>=CameraNarrowGrace?narrow:level;
            if(boom.Now<0){boom.Now=target;boom.Hold=boom.Rate=0;}
            else if(target<boom.Now-1e-3f)
            {
                boom.Hold=CameraReturnDelay;boom.Rate=0;
                boom.Now=Mathf.MoveTowards(Mathf.Min(boom.Now,level),target,CameraNarrowPullSpeed*dt);
            }
            // Held in by something still in the way: the wait before going back out starts when it is clear.
            else if(target<full-1e-3f&&target<=boom.Now+1e-3f){boom.Hold=CameraReturnDelay;boom.Rate=0;}
            else if(boom.Hold>0)boom.Hold-=dt;
            else boom.Now=Mathf.Min(target,Mathf.SmoothDamp(boom.Now,target,ref boom.Rate,Mathf.Max(.01f,CameraReturnSeconds),CameraReturnSpeed,Mathf.Max(1e-4f,dt)));
            return boom.Now;
        }
        // Whether what the camera's sphere touched is narrow there: on lines along the cast CameraNarrowWidth to either
        // side of the touched point (or above and below it) the collider is not met, and those lines do not start
        // inside it. A post or a rail is; a wall, the floor or the corner of either is not.
        private bool CameraNarrow(Vector3 origin,Vector3 direction,RaycastHit hit)
        {
            var side=Vector3.Cross(Vector3.up,direction);side=side.sqrMagnitude>1e-6f?side.normalized:Vector3.right;var up=Vector3.Cross(direction,side);
            // From just inside the surface, so a wall the sphere only brushes along is not read as clear beside it.
            var inside=hit.point-hit.normal*.05f;var start=inside-direction*Vector3.Dot(inside-origin,direction);var length=hit.distance+CameraRadius+.3f;
            bool Clear(Vector3 offset)
            {
                var from=start+offset;var across=from-origin;
                return !(across.sqrMagnitude>1e-6f&&hit.collider.Raycast(new Ray(origin,across.normalized),out _,across.magnitude))&&!hit.collider.Raycast(new Ray(from,direction),out _,length);
            }
            return Clear(side*CameraNarrowWidth)&&Clear(-side*CameraNarrowWidth)||Clear(up*CameraNarrowWidth)&&Clear(-up*CameraNarrowWidth);
        }
        // How far a camera-sized sphere gets from origin along direction before a wall or the floor is in the way;
        // narrow is how far before anything but the viewed player is (another player or a prop: whatever is on a
        // rigidbody; a post or a rail: CameraNarrow).
        private float CameraClear(Vector3 origin,Vector3 direction,float distance,out float narrow)
        {
            var reach=narrow=distance;
            var count=gameObject.scene.GetPhysicsScene().SphereCast(origin,CameraRadius,direction,_cameraHits,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(var i=0;i<count;i++)
            {
                var hit=_cameraHits[i];if(hit.collider==null||hit.rigidbody!=null&&_cameraIgnore.Contains(hit.rigidbody))continue;
                // The other player already touching the start (a clinch) cannot be seen past by moving in; level
                // geometry there means the start is inside it, so it stays as close as it goes.
                if(hit.distance<=0&&hit.rigidbody!=null)continue;
                if(hit.rigidbody!=null||hit.distance>0&&CameraNarrow(origin,direction,hit))narrow=Mathf.Min(narrow,hit.distance);else reach=Mathf.Min(reach,hit.distance);
            }
            narrow=Mathf.Min(narrow,reach);
            return reach;
        }
        private void LockCursor()
        {
            if(!ThirdPerson||ManualStep||!Application.isFocused)return;
            var locked=!Suppressed;
            var mode=locked?CursorLockMode.Locked:CursorLockMode.None;
            if(Cursor.lockState!=mode)Cursor.lockState=mode;
            Cursor.visible=!locked;
        }
    }
}
