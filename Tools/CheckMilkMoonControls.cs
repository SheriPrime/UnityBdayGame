using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using MilkMoon;
public static class CheckMilkMoonControls
{
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    public static async Task<string> Run()
    {
        var m=UnityEngine.Object.FindAnyObjectByType<MilkMoonGameManager>();Check(m!=null&&MilkMoonSession.Preview,"Use isolated direct preview");
        float music=MilkMoonSettings.Music,sfx=MilkMoonSettings.Sfx,ambience=MilkMoonSettings.Ambience,offset=MilkMoonSettings.Offset;
        bool relaxed=MilkMoonSettings.Relaxed,tap=MilkMoonSettings.TapOnly,glow=MilkMoonSettings.ReduceGlow;
        try
        {
            m.Pause();float currentWindow=m.Judge.PerfectWindow;bool currentTap=m.Judge.TapOnly;
            m.panel.Settings(m.Resume);await Task.Delay(80);
            m.panel.buttons[1].onClick.Invoke();m.panel.buttons[2].onClick.Invoke();
            Check(m.Judge.PerfectWindow==currentWindow&&m.Judge.TapOnly==currentTap,"Timing changes deferred");
            m.panel.sliders[3].value=0;m.panel.sliders[4].value=0;m.panel.sliders[5].value=0;
            m.conductor.Mix(3,.01f);m.feedback.Play(m.assets.click);await Task.Delay(80);
            Check(m.conductor.layers.All(s=>s.volume==0)&&m.feedback.voices.All(s=>s.volume==0)&&m.conductor.crickets.volume==0,"All three volume controls mute immediately");
            m.panel.sliders[3].value=.35f;Check(Math.Abs(MilkMoonSettings.Music-.35f)<.001,"Pointer slider callback updates preference");
            MilkMoonSettings.Relaxed=true;MilkMoonSettings.TapOnly=true;PlayerPrefs.SetFloat("mm_offset_ms",100);m.Retry();m.Pause();
            Check(Math.Abs(m.Judge.PerfectWindow-.105f)<.00001&&m.Judge.TapOnly,"Next run applies accessibility");
            Check(Math.Abs(m.conductor.TransportTime-m.conductor.SongTime-.1)<.00001,"Positive offset sign");
            double frozen=m.conductor.SongTime;await Task.Delay(160);Check(Math.Abs(m.conductor.SongTime-frozen)<.00001,"Pre-roll freezes");
            m.Resume();await Task.Delay(3400);m.Resume();await Task.Delay(150);
            Check(m.conductor.TransportTime>0,"Audio reaches active playback");
            for(int i=0;i<3;i++)
            {
                m.Pause();frozen=m.conductor.SongTime;
                // AudioSource.Pause reaches the audio thread at its next buffer boundary.
                AudioSettings.GetDSPBufferSize(out int buffer,out int buffers);await Task.Delay((int)(buffer*2000d/AudioSettings.outputSampleRate)+10);
                int sample=m.conductor.layers[0].timeSamples;await Task.Delay(100);
                Check(Math.Abs(m.conductor.SongTime-frozen)<.00001&&m.conductor.layers[0].timeSamples==sample,"Active pause freezes clock and audio");
                m.Resume();await Task.Delay(120);var samples=m.conductor.layers.Select(s=>s.timeSamples).ToArray();Check(samples.Max()-samples.Min()<=1024,"Four layers stay aligned after pause");
            }
            PlayerPrefs.SetFloat("mm_offset_ms",-100);m.Retry();m.Pause();Check(Math.Abs(m.conductor.TransportTime-m.conductor.SongTime+.1)<.00001,"Negative offset sign");
            m.panel.Settings(m.Resume);Check(m.panel.buttons[0].transform.Find("Focus").gameObject.activeSelf,"Visible default focus");
            m.panel.Select(6);Check(m.panel.buttons[6].transform.Find("Focus").gameObject.activeSelf&&!m.panel.buttons[0].transform.Find("Focus").gameObject.activeSelf,"Focus follows selection");
            return "PASS: isolated preview, deferred accessibility, slider callbacks and immediate mute, +/-100 ms offset sign, pre-roll and three active pauses, music alignment, visible focus.";
        }
        finally
        {
            MilkMoonSettings.Music=music;MilkMoonSettings.Sfx=sfx;MilkMoonSettings.Ambience=ambience;PlayerPrefs.SetFloat("mm_offset_ms",offset);
            MilkMoonSettings.Relaxed=relaxed;MilkMoonSettings.TapOnly=tap;MilkMoonSettings.ReduceGlow=glow;
            m.Retry();m.Pause();
        }
    }
}
