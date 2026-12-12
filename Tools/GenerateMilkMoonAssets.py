#!/usr/bin/env python3
"""Deterministic, palette-limited Milk Moon artwork and synthesized audio.
Run: python Tools/GenerateMilkMoonAssets.py (Pillow, numpy, soundfile).
"""
from pathlib import Path
import json, math
import numpy as np
from PIL import Image, ImageDraw
import soundfile as sf
ROOT=Path(__file__).resolve().parents[1]/'Assets/MilkMoon'
ART=ROOT/'Art'; AUDIO=ROOT/'Audio'
ART.mkdir(parents=True,exist_ok=True); AUDIO.mkdir(exist_ok=True)
P=dict(chocolate='#4A2F27',butter='#F2C14E',meadow='#8DB580',strawberry='#E56B7F',cream='#FFF8EE',pale='#F9E3B4',gold='#C99A2E',brown='#7A5A4E',outline='#5C4E92',navy='#0F1B3D',indigo='#2A2F6B',violet='#5A3E78',moon='#FFF3C4',firefly='#FFF3A0',night='#2F6B5A',hill='#24485A',grass='#3E8A6B')
def rgb(c): return tuple(bytes.fromhex(P.get(c,c).lstrip('#')))
def color(c,a=255): return (*rgb(c),a)
manifest=[]
def save(name,im,frame=None,kind='pixel',alpha='binary',border=0):
 im.save(ART/(name+'.png'))
 manifest.append(dict(name=name,size=list(im.size),frame=list(frame or im.size),kind=kind,alpha=alpha,border=border,ppu=16))
def canvas(w,h): return Image.new('RGBA',(w,h))
def outlined(d,shape,box,fill,width=1):
 getattr(d,shape)(box,fill=color(fill),outline=color('outline'),width=width)
def cow(state,frame):
 im=canvas(128,80); d=ImageDraw.Draw(im); breath=1 if frame in [1,2] else 0
 # Stable feet; soft hooves and warm shadow panels.
 lie=state==3 and frame==3
 y=breath+(5 if lie else 0)
 for x in [36,49,88,101]:
  outlined(d,'rounded_rectangle',(x,49+y,x+8,72 if not lie else 70),'pale' if x in [49,88] else 'cream',1)
  d.rectangle((x+1,68 if not lie else 67,x+7,71 if not lie else 69),fill=color('brown'))
 d.line([(28,36+y),(15,45+y),(10+(frame%2)*2,59+y)],fill=color('outline'),width=3)
 d.line([(28,36+y),(15,45+y),(10+(frame%2)*2,57+y)],fill=color('cream'),width=1)
 d.polygon([(8,56+y),(14,56+y),(12,64+y),(7,62+y)],fill=color('chocolate'))
 outlined(d,'ellipse',(20,22+y,103,63+y),'cream')
 d.arc((22,28+y,100,62+y),0,165,fill=color('pale'),width=3)
 d.ellipse((34,29+y,58,45+y),fill=color('chocolate'))
 d.polygon([(71,45+y),(82,42+y),(92,48+y),(90,55+y),(78,57+y),(70,52+y)],fill=color('chocolate'))
 # Horn, ears and large sleepy face.
 outlined(d,'polygon',[(91,18+y),(88,6+y),(101,17+y)],'butter')
 outlined(d,'ellipse',(84,17+y,104,27+y),'cream')
 d.ellipse((87,20+y,101,24+y),fill=color('strawberry'))
 outlined(d,'ellipse',(91,14+y,119,44+y),'cream')
 d.ellipse((91,18+y,101,27+y),fill=color('chocolate'))
 outlined(d,'ellipse',(106,33+y,126,46+y),'strawberry')
 d.rectangle((111,38+y,113,40+y),fill=color('chocolate')); d.rectangle((120,38+y,122,40+y),fill=color('chocolate'))
 if state==0:
  d.rectangle((106,25+y,109,29+y),fill=color('chocolate')); d.point((107,25+y),fill=color('cream'))
 elif state==1:
  d.line((104,27+y,111,27+y),fill=color('chocolate')); d.line((107,28+y,110,28+y),fill=color('chocolate'))
 else:
  d.line([(103,26+y),(105,28+y),(109,29+y),(112,27+y)],fill=color('chocolate'),width=1)
 d.rectangle((88,25+y,91,30+y),fill=color('butter')); d.point((89,27+y),fill=color('gold'))
 d.line((117,43+y,121,43+y),fill=color('chocolate'))
 return im
sheet=canvas(512,320)
for row in range(4):
 for col in range(4): sheet.paste(cow(row,col),(col*128,row*80))
save('cow_sheet',sheet,(128,80))
save('village_cow',cow(1,0).resize((64,40),Image.Resampling.NEAREST))
portrait=cow(2,0).crop((91,13,123,45)); save('cow_portrait',portrait)
for name,n in [('firefly',8),('firefly_big',12)]:
 im=canvas(n*4,n)
 for f in range(4):
  d=ImageDraw.Draw(im); x=n*f; r=2+(f%2); m=n//2
  d.ellipse((x+m-r,m-r,x+m+r-1,m+r-1),fill=color('firefly'))
  d.rectangle((x+m-1,m-1,x+m,m),fill=color('cream'))
  d.point((x+m-r-1,m-1),fill=color('moon')); d.point((x+m+r,m-1),fill=color('moon'))
 save(name,im,(n,n))
for name,size in [('firefly_trail',(4,4)),('hold_trail_tile',(8,16))]:
 im=canvas(*size); d=ImageDraw.Draw(im); d.rectangle((1,0,size[0]-2,size[1]-1),fill=color('firefly',64)); d.line((size[0]//2,0,size[0]//2,size[1]-1),fill=color('cream',192)); save(name,im,alpha='stepped')
def ring(size,width=1):
 im=canvas(size,size); ImageDraw.Draw(im).ellipse((0,0,size-1,size-1),outline=color('butter'),width=width); return im
save('ring_idle',ring(36,2))
im=canvas(144,36)
for i in range(4):
 f=ring(36,2); ImageDraw.Draw(f).ellipse((3,3,32,32),fill=color('butter',140 if i<2 else 64)); im.paste(f,(36*i,0))
save('ring_hit_sheet',im,(36,36),alpha='stepped')
save('ripple_ring',ring(72))
# Pre-render each ripple diameter; no fractional sprite scaling in game.
im=canvas(72*25,72)
for i in range(25): im.paste(ring(24+i*2),(i*72+(72-(24+i*2))//2,(72-(24+i*2))//2))
save('ripple_frames',im,(72,72))
im=canvas(16,16); ImageDraw.Draw(im).polygon([(8,2),(14,13),(2,13)],fill=color('cream'))
for name,deg in [('up',0),('left',90),('down',180),('right',270)]: save('arrow_'+name,im.rotate(deg))
im=canvas(48,48); d=ImageDraw.Draw(im); d.ellipse((0,0,47,47),fill=color('moon')); d.ellipse((12,13,21,22),fill=color('pale')); d.ellipse((30,28,36,34),fill=color('pale')); save('moon',im)
for name,n in [('moon_glow',128),('bucket_glow',64)]:
 yy,xx=np.mgrid[:n,:n]; a=np.clip(1-np.hypot(xx-(n-1)/2,yy-(n-1)/2)/(n/2),0,1)**2
 arr=np.zeros((n,n,4),dtype=np.uint8); arr[:,:,:3]=rgb('moon'); arr[:,:,3]=(a*255).astype(np.uint8); save(name,Image.fromarray(arr),kind='glow',alpha='smooth')
for name,top,bottom in [('sky_gradient','navy','indigo'),('sky_gradient_calm','indigo','violet')]:
 arr=np.zeros((270,1,4),dtype=np.uint8)
 for y in range(270): arr[y,0]=(*np.round(np.array(rgb(top))*(1-y/269)+np.array(rgb(bottom))*y/269).astype(int),255)
 save(name,Image.fromarray(arr),kind='sky')
im=canvas(12,4);d=ImageDraw.Draw(im)
for i in range(3):
 x=i*4;d.point((x+1,1),fill=color('cream'))
 if i>0:d.line((x,1,x+2,1),fill=color('cream'));d.line((x+1,0,x+1,2),fill=color('cream'))
 if i==2:d.point((x+2,2),fill=color('moon'))
save('star_sheet',im,(4,4))
for name,h,c,phase in [('hill_far',120,'hill',0),('hill_near',100,'night',1.8)]:
 im=canvas(480,h);d=ImageDraw.Draw(im);points=[(x,int(15+10*math.sin(x/480*math.tau+phase))) for x in range(480)]
 d.polygon(points+[(479,h),(0,h)],fill=color(c));save(name,im)
im=canvas(48,24);d=ImageDraw.Draw(im)
for row in range(3):
 for col in range(6):
  x=col*8;y=row*8; bend=row-1;d.line([(x+3,y+7),(x+3+bend,y+1+col%3)],fill=color('grass'));d.line([(x+3,y+7),(x+6+bend,y+3)],fill=color('grass'))
save('grass_blades',im,(8,8))
im=canvas(288,48)
for i in range(6):
 f=canvas(48,48);d=ImageDraw.Draw(f);d.arc((3,1,44,30),180,360,fill=color('gold'),width=2)
 outlined(d,'polygon',[(3,13),(44,13),(39,44),(8,44)],'brown')
 if i:
  y=42-i*5;d.polygon([(7+(42-y)//14,y),(41-(42-y)//14,y),(38,42),(9,42)],fill=color('cream'))
 d.line((7,14,41,14),fill=color('pale'));d.line((11,16,14,40),fill=color('pale'));im.paste(f,(48*i,0))
save('bucket_sheet',im,(48,48))
im=canvas(4,6);ImageDraw.Draw(im).polygon([(2,0),(3,3),(3,4),(2,5),(0,4),(0,3)],fill=color('cream'));save('milk_drop',im)
im=canvas(5,5);ImageDraw.Draw(im).polygon([(2,0),(3,1),(4,2),(3,3),(2,4),(1,3),(0,2),(1,1)],fill=color('butter'));save('sparkle',im)
for name,moon in [('icon_milk',False),('icon_moon_milk',True)]:
 im=canvas(16,16);d=ImageDraw.Draw(im);outlined(d,'polygon',[(5,1),(10,1),(10,4),(12,6),(12,14),(3,14),(3,6),(5,4)],'cream');d.rectangle((5,1,10,3),fill=color('butter'));d.rectangle((4,8,11,12),fill=color('pale'));d.point((8,9),fill=color('moon' if moon else 'brown'));save(name,im)
for name,c in [('ui_card_9slice','cream'),('ui_button_9slice','strawberry')]:
 im=canvas(24,24);d=ImageDraw.Draw(im);d.rounded_rectangle((0,0,23,23),radius=3,fill=color(c),outline=color('pale' if c=='cream' else 'chocolate'),width=1);save(name,im,border=4)
im=Image.new('RGBA',(100,8),color('cream',46));save('ui_calm_bar_frame',im,alpha='stepped')
im=canvas(100,8);d=ImageDraw.Draw(im)
for x in range(100):d.line((x,0,x,7),fill=color('strawberry' if x<35 else 'pale' if x<65 else 'butter'))
save('ui_calm_bar_fill',im)
(ROOT/'Data/art-manifest.json').write_text(json.dumps(dict(palette=P,assets=manifest),indent=2))
# Soft synthesized music: exact 80 s, 48 kHz; wrap delays around loop seams.
SR=48000; audio=[]
def write_audio(name,a,loop=False):
 a=np.asarray(a,dtype=np.float32)
 if a.ndim==1:a=np.column_stack((a,np.roll(a,31)*.97))
 peak=float(np.max(np.abs(a)))
 if peak>.11:a*=.11/peak
 with sf.SoundFile(AUDIO/(name+'.ogg'),mode='w',samplerate=SR,channels=2,format='OGG',subtype='VORBIS') as output:
  for block in range(0,len(a),SR): output.write(a[block:block+SR])
 audio.append(dict(name=name,samples=len(a),channels=2,loop=loop))
def tone(freq,dur,amp=.08,decay=3,bell=False):
 t=np.arange(round(dur*SR))/SR; env=(1-np.exp(-t*65))*np.exp(-t*decay)*np.minimum(1,(dur-t)/.09)
 return amp*env*(np.sin(math.tau*freq*t)+(.15*np.sin(math.tau*freq*2*t) if bell else .08*np.sin(math.tau*freq*3*t)))
def add(a,clip,start):
 idx=int(round(start*SR)); ids=(np.arange(len(clip))+idx)%len(a);a[ids]+=clip
freqs=[261.6256,293.6648,329.6276,391.9954,440.0]
for layer in ['base','pad','bass','chimes']:
 a=np.zeros(SR*80,dtype=np.float32)
 if layer=='base':
  for beat in range(0,96,2):add(a,tone(freqs[[0,2,1,3,2,4,3,1][(beat//2)%8]],2.4,.045,2,True),beat*60/72)
 elif layer=='pad':
  for bar in range(24):
   dur=4*60/72;t=np.arange(round(dur*SR))/SR;env=np.sin(np.pi*t/dur)**2
   chord=[130.8128,164.8138,195.9977] if bar%4<2 else [110,130.8128,164.8138]
   add(a,env*sum(np.sin(math.tau*f*t) for f in chord)*.011,bar*dur)
 elif layer=='bass':
  for beat in range(0,96,4):add(a,tone(65.4064 if beat%16<8 else 55,3,.05,1.7),beat*60/72)
 else:
  for beat in range(3,96,4):add(a,tone(freqs[(beat//4)%5]*2,2.2,.024,2.2,True),beat*60/72)
 a+=np.roll(a,int(SR*.24))*.12+np.roll(a,int(SR*.47))*.06;write_audio('mm_lullaby_'+layer,a,True)
for direction,f in zip(['down','left','up','right'],freqs):
 for grade in ['perfect','good']:write_audio('note_'+direction+'_'+grade,tone(f,.6 if grade=='perfect' else .45,.08 if grade=='perfect' else .05,4,True))
for name,f,dur in [('miss_soft',196,.35),('ring_pulse',784,.3),('ui_click',392,.12),('ui_confirm',523,.35),('hold_loop',330,1.5),('cow_sigh',110,2.4),('cow_snore_loop',82,3)]:write_audio(name,tone(f,dur,.035,1.2 if 'cow' in name else 3), 'loop' in name)
for name in ['tier_up_chime','bucket_complete']:
 a=np.zeros(SR*2)
 for i,f in enumerate([523.25,659.25,783.99]):add(a,tone(f,1.3,.04,3,True),i*.25)
 write_audio(name,a)
rng=np.random.default_rng(42)
a=np.zeros(SR*3)
for i in range(22):add(a,tone(float(rng.uniform(500,1300)),.22,.018,12),i*.125)
write_audio('milk_fill',a)
t=np.arange(SR*20)/SR
cricket=np.sin(math.tau*2400*t)*(.5+.5*np.sin(math.tau*2*t))**12*.007
breeze=sum(np.sin(math.tau*f*t+f) for f in [47,73,109,131])*.0015*(.6+.4*np.sin(math.tau*t/20))
write_audio('crickets_loop',cricket,True);write_audio('night_breeze_loop',breeze,True)
(ROOT/'Data/audio-manifest.json').write_text(json.dumps(audio,indent=2))
lines=['# Milk Moon assets','','Generated by `python Tools/GenerateMilkMoonAssets.py` (Pillow, numpy, soundfile), deterministic hand-authored pixel primitives and synthesized tones. No external art or music. Palette includes the existing cat outline #5C4E92. Sprite slicing/import data: Data/art-manifest.json. Audio lengths: Data/audio-manifest.json.','','Font: existing project NinjaAdventure font (`Assets/Sprites/NormalFont SDF.asset`), reused without modification.','','## Art']
lines += [f"- Art/{a['name']}.png — {a['size'][0]}x{a['size'][1]}, frames {a['frame']}; {a['kind']}, {a['alpha']} alpha." for a in manifest]
lines += ['','## Audio']+[f"- Audio/{a['name']}.ogg — {a['samples']/SR:g} s, stereo 48 kHz; numpy synthesis with soft envelopes." for a in audio]
(ROOT/'ASSETS.md').write_text('\n'.join(lines)+'\n')
print(f'Generated {len(manifest)} textures and {len(audio)} audio clips.')
