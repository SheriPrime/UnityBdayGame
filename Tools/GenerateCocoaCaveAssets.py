"""Run with Pillow, numpy and ffmpeg from any directory."""
from pathlib import Path
import json, random, subprocess
from PIL import Image, ImageDraw
import numpy as np
root=Path(__file__).resolve().parents[1]/'Assets/CocoaCave'
rng=random.Random(117)
brown,gold,leaf,pink,cream,pale,trim,tan,deep,night,rock,slate,mist,light,warm,teal,mint,lilac,lily,shell,ridge=[
 '#'+h for h in '4A2F27 F2C14E 8DB580 E56B7F FFF8EE F9E3B4 C99A2E 7A5A4E 140B14 0B0712 1E1328 241530 2A1B3A FFF3A0 FFF3C4 5FD0BC 8DEADA B07BDB CFC2E8 8A4A2E 9A5A36'.split()]
palette=dict(zip('chocolate butter meadow strawberry cream pale gold brown violet shadow wall wallLight mist glow firefly moss mossLight lilac lilacLight shell shellLight'.split(),[brown,gold,leaf,pink,cream,pale,trim,tan,deep,night,rock,slate,mist,light,warm,teal,mint,lilac,lily,shell,ridge]))
assets=[]
def new(w,h,c=None):
 global im,d
 im=Image.new('RGBA',(w,h),c);d=ImageDraw.Draw(im)
def save(name,frame=None,soft=False,border=0):
 im.save(root/'Art'/(name+'.png'))
 assets.append(dict(name=name,size=im.size,frame=frame or im.size,alpha='gradient' if soft else 'binary',kind='glow' if soft else 'pixel',border=border,ppu=16))
def oval(box,c,out=None):d.ellipse(box,c,out)
def box(b,c,out=None):d.rectangle(b,c,out)
def poly(points,c):d.polygon(points,c)
def line(points,c,w=1):d.line(points,c,w)
new(16*24,16)
for i in range(24):
 x=i*16
 if i<8:
  box((x,0,x+15,15),rock)
  for j in range(rng.randrange(2,6)):
   a=x+rng.randrange(13);b=rng.randrange(16)
   line((a,b,a+rng.randrange(3),b),rng.choice([deep,slate]))
 elif i<16:
  box((x,0,x+15,15),deep)
  for j in range(3):
   a=x+j*5;y=rng.randrange(5);h=rng.randrange(8,16)
   poly([(a,y+1),(a+3,y),(a+5,y+3),(a+4,h-2),(a+2,h),(a,h-3)],slate)
   line((a,y+2,a+2,y,a+4,y+1),mist)
   line((a+1,y+3,a+1,h-3),rock)
  if i%3==1:
   for j in range(6):
    a=x+2*j;h=rng.randrange(3,11)
    line((a,0,a+1,h//2,a,h),night)
    d.point((a+1,h//2),mist)
 elif i<20:
  for j in range(4):
   a=x+j*4;h=rng.randrange(4,16)
   poly([(a,0),(a+4,0),(a+2,h)],night)
   line((a+1,0,a+2,h//2),slate)
 else:
  for j in range(5):
   a=x+rng.randrange(10);b=rng.randrange(4,14)
   oval((a,b,a+rng.randrange(2,7),b+2),slate,deep);line((a+1,b,a+2,b),mist)
save('cave_wall_tiles',(16,16))
for name,c,hi in [('teal',teal,mint),('lilac',lilac,lily)]:
 new(48,48)
 for i in range(3):
  for cx,y,r,h in [(8,21,7,11),(4,45,4,6),(10,45,4,9),(13,46,2,4)]:
   x=cx+i*16
   oval((x-r,y-2,x+r-1,y+1),deep)
   box((x-1,y-h,x+1,y-1),c);line((x-1,y-h,x-1,y-2),hi)
   oval((x-r,y-h-r,x+r-1,y-h+1),c,rock)
   oval((x-r+1,y-h-2,x+r-2,y-h+1),mist)
   line((x-r+1,y-h-2,x+r-2,y-h-2),hi)
   for j in range(i+1):d.point((x-1+j,y-h-r+1+j%2),hi)
   if r>4:
    line((x-4,y-h-4,x-2,y-h-6),hi)
    for dx in (-4,-2,2,4):line((x+dx,y-h-1,x+dx//2,y-h),c)
    line((x+1,y-h+2,x+1,y-2),mist)
    for dx,dy in [(-3,4),(3,5),(5,3)]:
     d.point((x+dx,y-h-dy),hi)
    for dx in [-6,-4,4,6]:
     line((x+dx,y,x+dx-1,y-3-abs(dx)%3),mist)
     d.point((x+dx-1,y-3-abs(dx)%3),c)
    line((x-1,y-3,x-2,y-1),hi)
 save('glow_mushroom_'+name,(16,24))
new(4,4);oval((0,0,3,3),lily);save('spore_particle')
new(16,8)
for x,c in [(0,trim),(8,gold)]:
 oval((x,1,x+3,4),lily);oval((x+4,1,x+7,4),lily);oval((x+2,2,x+5,6),c,brown);line((x+3,4,x+4,4),light)
save('firefly_mote_dormant',(8,8))
new(2,2,light);save('glint_pixel')
for icon in [False,True]:
 new(16,16)
 line((10,5,12,1,14,1),trim if icon else tan,2)
 poly([(1,14),(2,8),(6,3),(10,2),(13,5),(12,10),(8,14)],deep)
 poly([(2,13),(3,8),(7,4),(10,3),(12,5),(11,10),(7,13)],shell)
 for j in range(3):line((3+j,12,5+j*2,8,9+j,4+j),gold if icon else ridge)
 line((5,6,8,4),trim)
 save('ui_pod_counter_icon' if icon else 'cocoa_pod_cave')
new(16,16)
for x in [1,8]:
 for y in [1,8]:
  box((x,y,x+6,y+6),shell,deep);box((x+1,y+1,x+4,y+4),ridge);line((x+1,y+1,x+4,y+1),tan)
poly([(1,14),(14,6),(14,14)],trim);line((2,14,14,7),pale)
save('chocolate')
new(16,16);d.rounded_rectangle((0,0,15,15),4,night,trim);d.rounded_rectangle((2,2,13,13),2,rock,slate);save('ui_light_bar_frame',border=5)
new(8,4,gold);line((0,0,7,0),light);save('ui_light_bar_fill')
# Felt cap, leaf pin, scarf and a basket.
new(32,36)
for x in [9,17]:box((x,30,x+5,34),brown,deep)
oval((6,19,25,32),leaf,brown);oval((20,22,30,31),trim,brown)
for y in (25,28):line((21,y,29,y),shell)
oval((5,6,26,24),brown,deep);oval((8,9,23,23),pale,brown)
for x in (11,18):
 line((x,15,x,17),deep,2);line((x-1,13,x+1,12),brown);line((x-1,19,x+1,19),pink)
line((14,20,16,20),brown)
oval((5,1,25,12),leaf,brown);box((6,8,26,11),trim,brown)
oval((2,9,28,12),gold,brown);oval((19,3,26,7),teal,brown);line((19,8,24,5),leaf)
line((9,23,16,25,22,23),pink,3);line((17,25,21,30),pink,3)
oval((6,24,11,28),pale,brown);oval((19,24,24,28),pale,brown)
save('forager');im=im.crop((0,0,32,32));save('forager_portrait')
new(48,40);oval((1,1,46,58),slate,deep);oval((10,10,37,59),night)
for i in range(11):
 a=np.pi*i/10;x=int(23+18*np.cos(a));y=int(32-25*np.sin(a))
 oval((x-5,y-6,x+5,y+6),tan,brown);line((x-3,y-3,x,y-5,x+3,y-4),leaf,2)
for x in [3,39]:oval((x-2,29,x+5,38),leaf,brown)
line((15,38,32,38),tan,2);save('cave_mouth')
new(16,16);oval((8,4,14,11),None,trim);box((1,4,10,11),gold,brown)
for x in [2,5,9]:line((x,4,x,11),brown)
save('lantern')
y,x=np.mgrid[-1:1:128j,-1:1:128j];r=np.hypot(x,y);a=np.arctan2(y,x)
for name,c,v in [('cat_light_mask',light,(1-r)**2*(r<1)),('dark_patch',night,1.6-2*r+.13*np.sin(5*a+9*r)+.09*np.cos(7*a)),('vignette',lilac,(r-.75)*1.6)]:
 new(128,128,c);im.putalpha(Image.fromarray((255*np.clip(v,0,1)).astype('uint8')));save(name,soft=True)
(root/'Data/art-manifest.json').write_text(json.dumps(dict(palette=palette,assets=assets),indent=2)+'\n')
audio_entries=[]
def audio(name,seconds,notes,air=False):
 t=np.arange(int(seconds*48000))/48000
 v=np.zeros_like(t)
 for start,f,duration,gain in notes:
  u=(t-start)%seconds
  v+=gain*np.sin(np.pi*np.minimum(u/duration,1))**2*(np.sin(2*np.pi*f*u)+.15*np.sin(4*np.pi*f*u))
 if air:
  noise=np.random.default_rng(12).normal(size=len(t))
  v+=np.convolve(noise,np.hanning(200)/120,'same')*(.4+.2*np.cos(t*2*np.pi/seconds))
 v*=min(1,.21/np.max(np.abs(v)))
 audio_entries.append(dict(name=name,samples=len(v)))
 subprocess.run(['ffmpeg','-loglevel','error','-y','-f','f32le','-ar','48000','-ac','2','-i','-','-c:a','libvorbis','-q:a','6',str(root/'Audio'/(name+'.ogg'))],input=np.repeat(v,2).astype('<f4').tobytes(),check=True)
audio('cave_ambience_loop',16,[(0,110,16,.06),(8,165,16,.04),(3,780,.35,.09),(3.4,520,.5,.04),(12,640,.4,.08)],True)
audio('pod_hint_chime_loop',5,[(0,330,3,.32),(2,494,2,.14),(3,247,3,.22)])
audio('pod_collect_chime',1,[(0,523,.38,.4),(.11,659,.43,.34),(.22,988,.64,.2)])
audio('mushroom_recharge_hum',6,[(0,220,6,.2),(3,330,6,.15)])
audio('low_light_cue',2,[(0,294,1,.27),(.45,220,1.4,.28)])

(root/'Data/audio-manifest.json').write_text(json.dumps(audio_entries,indent=2)+'\n')
