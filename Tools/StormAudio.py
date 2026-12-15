"""Procedural audio for Storm Roof Run. Requires numpy and ffmpeg."""
import subprocess
from pathlib import Path
import numpy as np

root=Path("Assets/StormRoofRun/Audio")
rate=24000
rng=np.random.default_rng(82)
def write(name,a,music=False):
    peak=-8 if name.startswith("hammer") else -12.3
    a=a.astype('<f4')
    a*=10**(peak/20)/max(abs(a).max(),.0001)
    args=['ffmpeg','-loglevel','error','-y','-f','f32le','-ar',str(rate),'-ac','1','-i','-']
    if music: args+=['-af','loudnorm=I=-16:TP=-2:LRA=7']
    subprocess.run(args+['-ar',str(rate),'-c:a','libvorbis','-q:a','5',str(root/(name+'.ogg'))],input=a.tobytes(),check=True)

def tone(freq,length,decay=3,bend=0):
    t=np.arange(round(rate*length))/rate
    phase=2*np.pi*(freq*t+bend*t*t/2)
    return (np.sin(phase)+.22*np.sin(2*phase)+.09*np.sin(3*phase))*np.minimum(1,t*250)*np.exp(-decay*t/length)*np.minimum(1,(length-t)*110)

def noise(n,k):
    return np.convolve(rng.normal(size=n),np.ones(k)/np.sqrt(k),'same')

def generate():
    root.mkdir(parents=True,exist_ok=True)
    for calm in [0,1]:
        beat=60/(96 if calm else 128)
        song=np.zeros(round(rate*beat*4*(16 if calm else 64)))
        def add(at,wave,gain):
            i=round(rate*at*beat)
            song[i:i+len(wave)]+=wave[:len(song)-i]*gain
        for bar in range(16 if calm else 64):
            rootnote=[0,-5,-2,-7,-3,-5,-7,-5][bar%8]
            hz=146.83*2**(rootnote/12)
            chord=[0,3 if rootnote in (0,-5,-7) else 4,7,12,14,19]
            for j in chord[:3]:
                add(bar*4,tone(2*hz*2**(j/12),beat*4,.8),.114)
            for i in range(8):
                at=bar*4+i*.5
                if i%2==0:
                    add(at,tone(hz*.5,beat*1.1),.43)
                    if not calm: add(at,tone(104,.16,5,-440),.42)
                if not calm:
                    n=int(.09*rate)
                    add(at,noise(n,4 if i in (2,6) else 1)*np.exp(-np.arange(n)*6/n),.11 if i in (2,6) else .035)
                j=chord[[0,2,1,3,4,3,2,1][(i+bar//4)%8]]
                if not calm or i%2==0: add(at,tone(hz*2**(j/12)*(4 if bar%16>=8 else 2),beat*.84,4),.21)
        write('village_storm_intro_loop' if calm else 'storm_run_loop',song,True)
    for name,k in [('wind_loop',90),('rain_loop',2),('distant_thunder_a',160),('distant_thunder_b',210),('hurricane_cutscene_swell',60)]:
        n=rate*(8 if 'loop' in name else 3)
        t=np.arange(n)/n
        write(name,noise(n,k)*(.72+.26*np.sin(4*np.pi*t) if 'loop' in name else np.sin(np.pi*t)**2))
    for name,hz in zip('hammer_hit_a hammer_hit_b hammer_hit_c nail_sink wood_creak land_soft lane_swish stumble_thud scramble gap_whoosh'.split(),[330,302,358,480,182,130,560,98,225,115]):
        l=.13 if name.startswith('hammer') else .26
        a=tone(hz,l,6,-hz*1.6)
        a+=noise(len(a),6)*np.exp(-np.arange(len(a))*8/len(a))*.45
        if 'hammer' in name:a+=tone(hz*.49,l,5)
        write(name,a)
    for name,notes in dict(jump=[392],score_tick=[987],ui_click=[659],ui_confirm=[523,784],ding_done=[880,1318],roof_secured_chime=[587,740,880],seeds_gain=[659,784,988],success_sting=[294,370,440,587,740,880,1174]).items():
        step=.16 if name=='success_sting' else .065
        a=np.zeros(int(rate*(len(notes)*step+.6)))
        for i,f in enumerate(notes):
            v=tone(f,.18 if len(notes)==1 else .55,5,1150 if name=='jump' else 0)
            j=int(rate*i*step);a[j:j+len(v)]+=v
        write(name,a,name=='success_sting')
if __name__=='__main__':generate()
