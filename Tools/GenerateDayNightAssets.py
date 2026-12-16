"""Recreate the village's night sprites and ambience from palette primitives and oscillators."""
from pathlib import Path
import json
import numpy as np
import soundfile as sf
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[1]/'Assets/DayNight'
for folder in ('Art','Audio','Data'):
    (root/folder).mkdir(parents=True,exist_ok=True)
palette = ['#5C4E92','#FFF8EE','#4A2F27','#E56B7F','#F2C14E','#F9E3B4','#C99A2E','#7A5A4E']
ink,cream,brown,pink,gold,pale,ochre,wood = palette
art = {}
def save(name,im,frames=1,alpha='binary'):
    im.save(root/'Art'/(name+'.png'))
    art[name]=dict(size=im.size,frames=frames,alpha=alpha)

sheet=Image.new('RGBA',(128,40))
for i in range(2):
    im=Image.new('RGBA',(64,40))
    d=ImageDraw.Draw(im)
    d.line([(10,28),(4,26),(2,31)],ink,2)
    d.ellipse((0,29,5,33),brown)
    for x in (11,30,41):
        d.rounded_rectangle((x,30,x+12,36),3,cream,ink)
        d.rectangle((x+8,32,x+11,35),wood)
    d.ellipse((5,13-i,49,35),pale,ink)
    d.ellipse((6,14-i,48,32),cream)
    d.ellipse((13,16-i,24,23-i),brown)
    d.ellipse((27,23,39,31),brown)
    d.polygon([(42,22),(38,11),(48,19)],gold,ink)
    d.ellipse((35,17,45,23),pink,ink)
    d.ellipse((40,15,59,34),cream,ink)
    d.ellipse((41,17,47,23),brown)
    d.line([(49,23),(50,24),(54,24),(55,23)],brown)
    d.ellipse((48,26,63,35),pink,ink)
    for x in (53,59):
        d.rectangle((x,29,x+1,30),brown)
    sheet.paste(im,(64*i,0))
save('village_cow_sleep',sheet,2)
im=Image.new('RGBA',(16,24))
d=ImageDraw.Draw(im)
d.rectangle((6,9,9,23),wood,brown)
d.polygon([(0,2),(13,1),(15,4),(14,13),(1,14)],wood,brown)
d.rectangle((2,4,12,11),pale)
d.ellipse((4,4,10,10),gold)
d.ellipse((7,4,11,8),pale)
d.point((2,7),brown)
save('pasture_sign',im)
im=Image.new('RGBA',(48,16))
d=ImageDraw.Draw(im)
for i,c in enumerate([gold,pale,gold]):
    for x in (2,9):
        for y in (2,9):
            d.rectangle((16*i+x,y,16*i+x+4,y+4),c+'C0')
            d.line((16*i+x,y+4,16*i+x+4,y+4),ochre+'8C')
save('window_glow',im,3,'stepped')
im=Image.new('RGBA',(8,8))
d=ImageDraw.Draw(im)
d.ellipse((0,0,7,7),gold)
d.ellipse((1,1,6,6),pale)
save('lamp_bulb_glow',im)
y,x=np.indices((64,64))
im=Image.new('RGBA',(64,64),gold)
im.putalpha(Image.fromarray((255*np.clip(1-((x-31.5)**2+(y-31.5)**2)/992.25,0,1)**2).astype('uint8')))
save('lamp_light_cookie',im,1,'radial')
(root/'Data/art-manifest.json').write_text(json.dumps(dict(palette=palette,assets=art),indent=2)+'\n')

sr=48000
rng=np.random.default_rng(543)
audio={}
def wave(freq,t):
    return np.sin(2*np.pi*freq*t)
def write(name,s,loop=False):
    if loop:
        n=sr//8
        s[:n]*=np.sin(np.linspace(0,np.pi/2,n))**2
        s[-n:]*=np.sin(np.linspace(np.pi/2,0,n))**2
    stereo=np.column_stack((s,s*.96))
    sf.write(root/'Audio'/(name+'.ogg'),stereo,sr,format='OGG',subtype='VORBIS')
    audio[name]=dict(samples=len(s),loop=loop)
for night in (False,True):
    t=np.arange(20*sr)/sr
    wind=np.interp(t,np.arange(8001)/400,rng.normal(0,.012,8001))
    s=wind*(.65+.3*wave(.15,t))
    for start in (np.arange(.4,19.6,.8) if night else [1,1.4,5,9,9.5,16,17]):
        u=t-start
        span=.36 if night else .26
        a=np.sin(np.pi*np.clip(u/span,0,1))**2
        s+=a*(.022*wave(3480,u)*(.5+.5*wave(21,u)) if night else .036*wave(1630+480*u,u))
    write('village_'+('night' if night else 'day')+'_ambience_loop',s,True)
for name,seconds in [('cow_arrive_chime',1.2),('rest_fade_chime',1)]:
    t=np.arange(round(sr*seconds))/sr
    s=np.zeros_like(t)
    for start,hz in [(0,523.25),(.23,784)]:
        u=np.maximum(0,t-start)
        s+=.09*(wave(hz,u)+.17*wave(2*hz,u))*np.exp(-5*u)*np.minimum(1,u*90)
    write(name,s*np.clip((seconds-t)*12,0,1))
t=np.arange(8*sr)/sr
s=np.zeros_like(t)
for i,hz in enumerate([130.81,164.81,196,146.83]):
    u=t-2*i
    s+=.09*np.sin(np.pi*np.clip(u/2,0,1))**2*(wave(hz,u)+.2*wave(2*hz,u))
write('cow_hum_loop',s,True)
(root/'Data/audio-manifest.json').write_text(json.dumps(audio,indent=2)+'\n')
