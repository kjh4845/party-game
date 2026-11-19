using System;
using System.Globalization;
using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // Walk and run read differently (2026-10-20 review: both were the same upright shuffle with the arms
    // hanging still). The walk swings straight arms a little; the run leans the trunk forward, bends the
    // elbows and pumps the arms opposite the legs, with a longer, higher stride (UseDistinctRunGait).
    // Only free arms swing: a reaching, holding, punching or guarding arm keeps its own goal.
    public sealed partial class ActiveUpperBodyReview
    {
        public float WalkArmSwing = 24f, RunArmSwing = 45f, WalkElbow = 12f, RunElbow = 55f, RunLean = 12f;
        // The run's arm shape (2026-10-28 review, seen from behind in third person: "달릴 때 팔이 W 모양"). At RunElbow 85
        // the elbows stayed bent 74-84 deg, the upper arms hung 12-22 deg out to the sides and swung 50 back but only 20
        // forward, so the forearms rose behind the back and both elbows stuck out: a W. Now the elbow bends RunElbow plus
        // RunElbowForward as the arm comes forward (a pump, straighter behind), the upper arms are tucked RunArmTuck deg in
        // toward the body and the swing is biased RunArmForward deg forward.
        // 2026-10-29 review ("뒤로도 팔꿈치를 굽힌 상태에서 뒤로도 팔이 가야", then "뒷 각도는 R2", "앞으로 나가는 각도는 좀
        // 줄여도", picked 10 deg): the elbow stays bent 55 deg and bends RunElbowBack more as the arm swings back, so the
        // forearm no longer swings out straight behind; the forward half of the swing is RunArmForwardSwingShare of
        // RunArmSwing. Measured running: upper arm 10 deg forward to 51 back (was 34 forward, 36 back).
        public float RunElbowForward = 10f, RunArmTuck = 10f, RunArmForward = 2f;
        // Extra elbow bend as the arm swings back (deg), and the forward half of the run's swing as a share of RunArmSwing.
        public float RunElbowBack = 35f, RunArmForwardSwingShare = .55f;
        // The bent forearm points straight ahead (2026-10-29 review: "전완을 정면으로"): running, it pointed 2-22 deg out
        // (median 14). Only lining the elbow hinge up with the body's side axis left it 11 deg out: the upper arm hangs a
        // little out from the shoulder and the bent forearm keeps that slant. So the upper arm is twisted about its own length
        // (the elbow stays put) by the angle that leaves the bent forearm with no sideways slant, at most RunArmTwistMax
        // (the shoulder's twist limit is 15).
        public float RunArmTwistMax = 15f;
        // Shoulder extension while running (deg behind the bind; the standing limit is 25): the pumping arm
        // must get behind the body, or both bent arms hover in front (2026-10-20: "팔의 앞뒤 움직임이 어색").
        public float RunArmBackLimit = 55f;
        private float _runLean, _armBackLimit = 25f;
        // Free-arm drive gain while running: at the standing drive the arms followed the 3.4 Hz pump with half
        // the amplitude and a quarter-cycle lag, so both hovered in front (2026-10-20 measurement).
        public float RunArmDriveGain = 4f;
        private float _runArmDrive;
        // Walk arm swing at fighting range (set by the pair from the opponent's distance, 0..1). A punch thrown
        // from an arm swung back arrives late (2026-10-20: one of three head strikes missed its window), so
        // near the opponent the walking arms stay ready.
        // 2026-11-11: the run's pumping arms too (RunArmsReady). A punch pressed while running in from .6 m or nearer
        // missed whenever that arm was at the front of its pump (bent up before the chest): from there the close hook
        // swept past the opponent, while the same press with the arm behind landed (sweep over two start distances: the
        // misses followed the arm's phase, not the hand). Inside the same range the run's arms now come down ready as
        // the walk's do; the legs and the lean keep running.
        public float WalkArmSwingScale = 1f;
        public bool RunArmsReady = true;
        private float _walkSwingScale = 1f;

        // r43 interaction rig only. Run: half the walk-candidate cadence at the same speed, so each stride is
        // longer, with a high knee (lift .05 m inside a .07 m leg-shortening budget) and a bouncier pelvis.
        // PARTY_RUN_GAIT=cadence,lift,limit,lean,swing,elbow overrides for review comparisons.
        private void UseDistinctRunGait()
        {
            var pose = Actor.Pose;
            // The walk: longer, calmer steps (3 cycles/s instead of 4.8) that the physical arms can swing with;
            // at 4.8 the arm drives could not follow and the arms hung still.
            pose.WalkCadence = 3f;
            pose.SprintCadence = 3.4f; pose.FootPlantSprintLift = .05f; pose.SprintShorteningLimit = .07f;
            pose.FootPlantSprintPelvisDrop = .016f; pose.FootPlantSprintPelvisBob = .02f;
            // Jumps (2026-10-20: "점프할 때 무릎이 이상"): the knees fold in the air and absorb the landing as before,
            // but ease open before touchdown instead of snapping straight; the stride lets go quickly after take-off.
            pose.JumpTuckEase = .08f; pose.AirborneGaitFade = 25f;
            var tuning = Environment.GetEnvironmentVariable("PARTY_RUN_GAIT");
            if (string.IsNullOrEmpty(tuning)) return;
            var v = Array.ConvertAll(tuning.Split(','), s => float.Parse(s, CultureInfo.InvariantCulture));
            pose.SprintCadence = v[0]; pose.FootPlantSprintLift = v[1]; pose.SprintShorteningLimit = v[2];
            if (v.Length > 3) RunLean = v[3]; if (v.Length > 4) RunArmSwing = v[4]; if (v.Length > 5) RunElbow = v[5];
        }

        // After the reference arms are solved, before the guard and punch goals.
        private void ApplyLocomotionReference(float seconds)
        {
            if (!LocomotionPresentation) return;
            var pose = Actor.Pose; var gait = pose.GaitWeight; var run = pose.SprintBlend;
            var right = _goalRoot.right; var forward = _goalRoot.forward;
            var busy = IsStriking || _handActive[0] || _handActive[1] || _gripPosture[0] || _gripPosture[1];
            _runLean = Mathf.MoveTowards(_runLean, busy || !Supported ? 0 : RunLean * run * gait, seconds * 60);
            if (_runLean > .01f)
            {
                Find("Spine").Goal.rotation = Quaternion.AngleAxis(_runLean * .6f, right) * Find("Spine").Goal.rotation;
                Find("Chest").Goal.rotation = Quaternion.AngleAxis(_runLean * .4f, right) * Find("Chest").Goal.rotation;
                // The head keeps looking ahead instead of at the floor.
                Find("Head").Goal.rotation = Quaternion.AngleAxis(-_runLean * .7f, right) * Find("Head").Goal.rotation;
                if (LowReachWeight <= 0) pose.AdditionalPelvisPitch = _runLean * .4f;
            }
            else if (LowReachWeight <= 0) pose.AdditionalPelvisPitch = 0;
            _walkSwingScale = Mathf.MoveTowards(_walkSwingScale, Mathf.Clamp01(WalkArmSwingScale), seconds * 4);
            var back = Mathf.Lerp(25f, RunArmBackLimit, run * gait);
            if (Mathf.Abs(back - _armBackLimit) > .5f)
            {
                _armBackLimit = back;
                foreach (var name in new[] { "UpperArm_L", "UpperArm_R" }) Find(name).Joint.lowAngularXLimit = new SoftJointLimit { limit = -back };
            }
            _runArmDrive = run * gait;
            if (gait < .01f) return;
            // How much of the run is in the arms.
            var armRun = RunArmsReady ? run * _walkSwingScale : run;
            var swing = Mathf.Lerp(WalkArmSwing * _walkSwingScale, RunArmSwing, armRun) * gait;
            var elbow = Mathf.Lerp(WalkElbow * _walkSwingScale, RunElbow, armRun) * gait;
            for (var side = 0; side < 2; side++)
            {
                if (_punchReference[side] || _gripPosture[side] || _guardWeight[side] > 0) continue;
                var free = 1 - Mathf.SmoothStep(0, 1, _handWeights[side]);
                if (free <= 0) continue;
                // Opposite the same-side foot: forward while that foot is back (its stride ~ cos of the contact phase).
                // The run leads the arm phase a little: even the stronger drive trails the pump by ~45 deg.
                var phase = Mathf.Repeat(pose.GaitPhase - .25f + side * .5f + .1f * armRun, 1f);
                var pump = -Mathf.Cos(phase * Mathf.PI * 2f);
                var forwardSwing = (pump * swing * (pump > 0 ? Mathf.Lerp(1, RunArmForwardSwingShare, armRun) : 1) + RunArmForward * armRun * gait) * free;
                var suffix = side == 0 ? "L" : "R";
                var upper = Find("UpperArm_" + suffix); var forearm = Find("Forearm_" + suffix);
                // Running, the upper arm is brought in toward the body (about the facing axis at the shoulder).
                if (armRun * gait > .01f) SwingForward(upper.Goal, forward, forearm.Goal.position, side == 0 ? right : -right, RunArmTuck * armRun * gait * free);
                // Symmetric about the hanging arm: the hand comes up to the chest in front and passes the hip behind.
                SwingForward(upper.Goal, upper.Goal.rotation * upper.Joint.axis, forearm.Goal.position, forward, forwardSwing);
                var bend = (elbow + (RunElbowForward * Mathf.Max(0, pump) + RunElbowBack * Mathf.Max(0, -pump)) * armRun * gait) * free;
                if (armRun * gait > .01f) PointForearmAhead(upper.Goal, forearm, GoalHand(side), forward, right, bend, RunArmTwistMax * armRun * gait * free);
                SwingForward(forearm.Goal, forearm.Goal.rotation * forearm.Joint.axis, GoalHand(side), forward, bend);
            }
        }

        private void ApplyRunArmDrive(int side, ref JointDrive drive)
        {
            if (_runArmDrive <= 0 || _punchReference[side] || _handActive[side] || _gripPosture[side] || _guardWeight[side] > 0) return;
            var gain = Mathf.Lerp(1, RunArmDriveGain, _runArmDrive);
            drive.positionSpring *= gain; drive.maximumForce *= gain; drive.positionDamper *= Mathf.Sqrt(gain);
        }

        // Twists the upper arm goal about its own length (shoulder to elbow, so the elbow stays put), by at most limit
        // degrees, to the angle at which the forearm, once bent by bend degrees the way SwingForward bends it, has the least
        // sideways slant (along side).
        private static void PointForearmAhead(Transform upper, Link forearm, Vector3 hand, Vector3 forward, Vector3 side, float bend, float limit)
        {
            var length = forearm.Goal.position - upper.position;
            if (length.sqrMagnitude < 1e-8f || limit <= 0) return;
            var axis = length.normalized; var hinge = forearm.Goal.rotation * forearm.Joint.axis; var straight = hand - forearm.Goal.position;
            var sign = Vector3.Dot(Vector3.Cross(hinge, straight), forward) >= 0 ? 1 : -1;
            var bent = Quaternion.AngleAxis(bend * sign, hinge) * straight;
            float Slant(float twist) => Mathf.Abs(Vector3.Dot(Quaternion.AngleAxis(twist, axis) * bent, side));
            var best = 0f; var least = Slant(0);
            for (var twist = -limit; twist <= limit + 1e-3f; twist += limit / 12) { var s = Slant(twist); if (s < least - 1e-6f) { least = s; best = twist; } }
            // Refine around the best step.
            for (var step = limit / 24; step > .05f; step *= .5f)
                foreach (var twist in new[] { best - step, best + step })
                    if (Mathf.Abs(twist) <= limit && Slant(twist) < least) { least = Slant(twist); best = twist; }
            upper.rotation = Quaternion.AngleAxis(best, axis) * upper.rotation;
        }

        // Rotates a goal about its hinge so that its tip moves forward by degrees (backward when negative).
        private static void SwingForward(Transform goal, Vector3 axis, Vector3 tip, Vector3 forward, float degrees)
        {
            axis.Normalize();
            var sign = Vector3.Dot(Vector3.Cross(axis, tip - goal.position), forward) >= 0 ? 1 : -1;
            goal.rotation = Quaternion.AngleAxis(degrees * sign, axis) * goal.rotation;
        }
    }
}
