using System;
using UnityEngine;

namespace ProjectHotfix.PhysicsJump
{
    // The ring bell (2026-11-12 review: "라운드 시작과 끝은 권투나 ufc종소리를 쓰면 되지않을까"): one stroke when the countdown
    // ends and the fight is on, three quick ones when the round is decided, as at a boxing ring. It is a signal only;
    // there is no bell in the scene. Made here like the punch sounds (PhysicalPunchFeedbackReview), so no recording is
    // shipped. The user picked the sound of Pixabay's "Opening Bell" and then asked for one of our own made like it
    // ("저 다운받은 소리의 파형이랑 비슷하게 우리가 만들면 되는거아닌가"), so the partials below are that bell's as measured from
    // the recording (its first stroke, 24 kHz): how high each is, how loud at the stroke, how long it rings, and the close
    // pairs whose beating gives the stroke its flutter (the loudest, at 4.5 kHz, swells and fades 8.7 times a second).
    // The recording repeats one stroke every .24 s and stops .58 s after the third; here the strokes ring over each other
    // and the last rings out. Not played when the review is stepped by hand (tests, captures).
    public sealed partial class ActiveGrabPairReview
    {
        public bool RoundBell=true;
        public float RoundBellVolume=.7f;
        // Every partial's frequency times this: 1 is the measured bell (the first bell made here, an octave and more
        // lower, was "음역대가 너무 낮아").
        public float RoundBellTune=1f;
        public const int BellSampleRate=48000;
        public const float BellStrokeGap=.24f,BellRingSeconds=1.3f;
        private AudioSource _bellSource;private readonly AudioClip[] _bells=new AudioClip[2];

        // Frequency (Hz), level at the stroke, time to fall to a thousandth (s), where in its cycle it starts (turns), and
        // for a partial that swells after the stroke instead of starting full, the time that takes (s).
        private static readonly (float hz,float level,float seconds,float phase,float swell)[] BellPartials=
        {
            (492f,.03f,6f,0,0),
            (1286.1f,.23f,3.3f,0,.045f),
            (2252f,.20f,7f,0,0),(2244f,.05f,7f,.5f,0),
            (3323.2f,.15f,2.2f,0,0),(3326.1f,.15f,2.2f,0,0),
            (4511.8f,.41f,1f,0,0),(4520.5f,.59f,1f,0,0),
            (5825.6f,.35f,.45f,0,0),(5830.3f,.10f,.45f,0,0),
            (7263f,.09f,.6f,0,0),
        };
        public static float[] BellSamples(int strokes,float tune=1f)
        {
            var one=new float[(int)(BellSampleRate*BellRingSeconds)];uint noise=0x2c9277b5;
            for(var i=0;i<one.Length;i++)
            {
                var t=i/(double)BellSampleRate;double value=0;
                foreach(var partial in BellPartials)
                {
                    // Nothing above 16 kHz: it would only fold back.
                    var hz=partial.hz*tune;if(hz>16000)continue;
                    var level=partial.level*Math.Exp(-6.9*t/partial.seconds)*(partial.swell>0?1-.4*Math.Exp(-t/partial.swell):1);
                    value+=level*Math.Sin(2*Math.PI*(hz*t+partial.phase));
                }
                // The hammer: a few milliseconds of noise.
                noise=1664525u*noise+1013904223u;
                value+=.12*((noise>>8)/8388608.0-1)*Math.Exp(-t/.0025);
                // No click at the start, and the ring let down over the last .45 s.
                one[i]=(float)(value*Math.Min(1,t/.0008)*Math.Min(1,(one.Length-1-i)/(BellSampleRate*.45)));
            }
            var gap=(int)(BellSampleRate*BellStrokeGap);var samples=new float[one.Length+gap*(strokes-1)];
            for(var s=0;s<strokes;s++)for(var i=0;i<one.Length;i++)samples[s*gap+i]+=one[i];
            var peak=0f;foreach(var sample in samples)peak=Mathf.Max(peak,Mathf.Abs(sample));
            if(peak>0)for(var i=0;i<samples.Length;i++)samples[i]*=.9f/peak;
            return samples;
        }
        private void RingBell(int strokes)
        {
            if(!RoundBell||ManualStep||!Application.isPlaying)return;
            if(_bellSource==null)
            {
                _bellSource=gameObject.AddComponent<AudioSource>();_bellSource.playOnAwake=false;_bellSource.spatialBlend=0;
                if(UnityEngine.Object.FindFirstObjectByType<AudioListener>()==null&&View!=null)View.gameObject.AddComponent<AudioListener>();
            }
            var index=strokes>1?1:0;
            if(_bells[index]==null)
            {
                var pcm=BellSamples(strokes>1?3:1,RoundBellTune);_bells[index]=AudioClip.Create(index==1?"Round bell x3":"Round bell",pcm.Length,1,BellSampleRate,false);_bells[index].SetData(pcm,0);
            }
            _bellSource.PlayOneShot(_bells[index],RoundBellVolume);
        }
    }
}
