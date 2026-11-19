using System.Linq;
using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // Ring-out and the smallest round that makes it a game (2026-11-11 review: "탈락 판정도 만드는게 좋겠다"). A player
    // whose root falls below KillHeight, or into a ReviewKillZone placed in the scene, is out: every hand on it and of it
    // lets go and its rig is switched off. The last one in wins; the round starts again by itself after a countdown.
    // No score to win, timer or patches: those are the round system's.
    public sealed partial class ActiveGrabPairReview
    {
        public enum RoundPhase { Off, Countdown, Fight, Over }
        public bool EnableRounds;
        // Below the lowest thing a falling player could still hold on to.
        public float KillHeight=-4f;
        public float CountdownSeconds=3f,RoundOverSeconds=3f;
        public RoundPhase Round {get;private set;}
        public float RoundClock {get;private set;}
        public int RoundNumber {get;private set;}
        // The last round's winner; -1 when nobody was left.
        public int Winner {get;private set;}=-1;
        public int[] Wins {get;private set;}
        public int AliveCount=>Players.Count(p=>!p.Out);
        private ReviewKillZone[] _killZones;

        // No moving or hitting through the countdown (the view still turns), and never for a player who is out.
        private bool InputGated(int player)=>EnableRounds&&(Round==RoundPhase.Countdown||Round==RoundPhase.Off||Players[player].Out);

        public void RestartRound()
        {
            ResetReview();Round=RoundPhase.Countdown;RoundClock=CountdownSeconds;RoundNumber++;
            // The view starts again behind player 1 where it now stands.
            _lookStarted=false;FreeViewWeight=0;
        }
        // At the start of a step, on the positions the last one left.
        private void StepRound(float seconds)
        {
            if(!EnableRounds){Round=RoundPhase.Off;return;}
            if(Wins==null||Wins.Length!=Players.Length)Wins=new int[Players.Length];
            if(_killZones==null)_killZones=gameObject.scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<ReviewKillZone>()).ToArray();
            if(Round==RoundPhase.Off){Round=RoundPhase.Countdown;RoundClock=CountdownSeconds;RoundNumber++;}
            if(Round==RoundPhase.Countdown){if((RoundClock-=seconds)<=0){Round=RoundPhase.Fight;RingBell(1);}}
            else if(Round==RoundPhase.Over){if((RoundClock-=seconds)<=0)RestartRound();}
            // Out is out whenever it happens: the winner can still fall after the round is decided.
            for(var p=0;p<Players.Length;p++)
            {
                var player=Players[p];if(player.Out||!Active(player))continue;
                var reason=KillReason(player.Rig.Actor.Motor.Body.position);
                if(reason!=null)Eliminate(p,reason);
            }
            if(Round==RoundPhase.Fight&&AliveCount<=1)
            {
                Winner=System.Array.FindIndex(Players,p=>!p.Out);if(Winner>=0)Wins[Winner]++;
                Round=RoundPhase.Over;RoundClock=RoundOverSeconds;RingBell(3);
            }
            for(var p=0;p<Players.Length;p++)
            {
                if(!InputGated(p))continue;
                var player=Players[p];player.Move=Vector2.zero;player.Sprint=player.Jump=false;player.Hands[0].Button=player.Hands[1].Button=false;
            }
        }
        private string KillReason(Vector3 point)
        {
            if(point.y<KillHeight)return "Fall";
            foreach(var zone in _killZones)if(zone!=null&&zone.isActiveAndEnabled&&zone.Contains(point))return zone.name;
            return null;
        }
        private void Eliminate(int index,string reason)
        {
            var player=Players[index];var rig=player.Rig;
            for(var side=0;side<2;side++)Release(index,side,"Out",true);
            for(var other=0;other<Players.Length;other++)
                if(other!=index)for(var side=0;side<2;side++)if(Players[other].Hands[side].TargetRig==rig)Release(other,side,"TargetOut",true);
            if(player.ClimbSession)EndClimbHolds(player);
            IgnoreDownedWithRoot(index,false,true);
            // With two players nobody is left to touch: the skin patches (they hang from the rig going off) are dropped and
            // built again once everyone is back. With more, the others' go on working; this rig's switch off with it.
            if(Players.Length<=2){StandingContacts?.Dispose();StandingContacts=null;}
            player.Move=Vector2.zero;player.Sprint=player.Jump=false;player.Hands[0].Button=player.Hands[1].Button=false;
            player.Out=true;player.OutTick=Tick;player.OutReason=reason;
            rig.SetOut(true);
        }

        private GUIStyle _roundStyle;
        private void OnGUI()
        {
            if(!EnableRounds||!Ready||Players==null||Wins==null)return;
            if(_roundStyle==null)_roundStyle=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
            _roundStyle.fontSize=Mathf.Max(18,Screen.height/9);
            var text=Round==RoundPhase.Countdown?Mathf.CeilToInt(Mathf.Max(.001f,RoundClock)).ToString():Round==RoundPhase.Over?(Winner<0?"무승부":$"{Winner+1}P 승리"):null;
            if(text!=null)
            {
                var area=new Rect(0,Screen.height*.18f,Screen.width,Screen.height*.2f);
                _roundStyle.normal.textColor=new Color(0,0,0,.6f);GUI.Label(new Rect(area.x+3,area.y+3,area.width,area.height),text,_roundStyle);
                _roundStyle.normal.textColor=Color.white;GUI.Label(area,text,_roundStyle);
            }
            _roundStyle.fontSize=Mathf.Max(12,Screen.height/36);_roundStyle.normal.textColor=Color.white;
            GUI.Label(new Rect(0,8,Screen.width,Screen.height/20f),string.Join("  :  ",Wins.Select((w,i)=>$"{i+1}P {w}")),_roundStyle);
        }
    }
}
