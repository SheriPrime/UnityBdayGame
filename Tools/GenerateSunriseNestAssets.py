"""Sunrise Nest source art and sound. Pillow, numpy and soundfile."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter
import random, math, json, struct, zlib
import numpy as np
import soundfile as sf

root=Path(__file__).resolve().parents[1]/'Assets/SunriseNest'
for folder in ['Art','Audio','Data']: (root/folder).mkdir(parents=True,exist_ok=True)
rng=random.Random(16)
palette=['#'+v for v in '4A2F27 F2C14E 8DB580 FFF8EE F9E3B4 C99A2E 7A5A4E 5C4E92 A9D3DC C9D3D6 E8B96A 8A6A4A 6E5236 8FB4CC DDEBEF'.split()]
ink,sun,leaf,white,pale,gold,brown,violet,glass,tin,straw,wood,dark,blue,sky=palette
art=[]
def blank(w,h): return Image.new('RGBA',(w,h))
def save(name,im,n=1,kind='pixel',alpha='binary'):
    im.save(root/'Art'/(name+'.png'))
    art.append(dict(name=name,size=im.size,frame=[im.width//n,im.height],kind=kind,alpha=alpha,border=0,ppu=16))
def sheet(name,w,h,n,paint):
    im=blank(w*n,h)
    for i in range(n):
        frame=blank(w,h)
        paint(ImageDraw.Draw(frame),i)
        im.paste(frame,(w*i,0))
    save(name,im,n)
def timber(d,x,y,w,h):
    d.rectangle((x,y,x+w-1,y+h-1),dark,ink)
    d.rectangle((x+1,y+1,x+w-3,y+h-3),wood)
    d.line((x+1,y+1,x+w-3,y+1),straw)
    d.line((x+1,y+2,x+1,y+h-3),brown)
    for _ in range(max(w,h)//17):
        a,b=x+rng.randrange(3,w-3),y+rng.randrange(3,h-3)
        d.line((a,b,min(a+6,x+w-3),b),dark)
def hay(d,x,y,w,h):
    for i in range(110):
        a=x+rng.randrange(w)
        b=y+int(h*rng.random()**.65)
        d.line((a,b,a+rng.randint(-6,6),b-rng.randrange(1,6)),rng.choice([gold,straw,pale]),rng.randint(1,2))
im=blank(480,270); d=ImageDraw.Draw(im)
for y in range(90,270,15):
    for x in range(-rng.randrange(110),480,110):
        d.rectangle((x,y,x+109,y+14),rng.choice([wood,wood,wood,brown]))
        d.line((x,y,x+109,y),dark)
        d.line((x,y,x,y+14),dark)
        for _ in range(8):
            a,b=x+rng.randrange(100),y+rng.randrange(2,14)
            d.line((a,b,a+rng.randrange(2,11),b),rng.choice([wood,brown,dark]))
for y in range(0,91,15): timber(d,-3,y,490,15)
for x in [6,95,365,454]:
    d.polygon([(x+4,44),(x+4,32),(x+35,1),(x+48,1)],dark,ink)
    d.polygon([(x+4,44),(x+4,32),(x-27,1),(x-40,1)],wood,ink)
    timber(d,x,0,16,99)
    for y in [17,82]: d.rectangle((x+6,y,x+8,y+2),ink)
timber(d,0,0,480,10)
for x in [0,468]: timber(d,x,0,12,270)
for x in range(16,470,36):
    if x<177 or x>276: hay(d,x,75,33,16)
for x in [13,422]: hay(d,x,249,44,21)
for _ in range(32):
    x,y=rng.randrange(20,458),rng.randrange(106,260)
    d.line((x,y,x+4,y+rng.choice([-2,2])),straw)
    d.point((x+6,y-2),gold)
save('coop_room',im)
im=blank(96,72); d=ImageDraw.Draw(im)
for x in [1,87]: timber(d,x,0,8,70)
for y in [0,63]: timber(d,0,y,96,9)
d.rectangle((46,7,49,63),wood,dark);d.rectangle((8,33,87,36),wood,dark)
for x in [16,62]:
    d.line((x,22,x+8,14),sky,2);d.line((x+5,24,x+10,19),sky)
d.polygon([(9,62),(9,54),(14,54),(14,50),(24,50),(24,55),(31,55),(31,59),(39,59),(39,62)],blue)
save('window_frame',im)
for name,a,b in [('cool',blue,sky),('gold',pale,sun)]:
    rgb=lambda c:list(bytes.fromhex(c[1:]))
    save('window_sky_'+name,Image.fromarray(np.linspace(rgb(a),rgb(b),72).astype('uint8')[:,None,:]).convert('RGBA'),kind='sky')
im=blank(48,28);d=ImageDraw.Draw(im)
d.ellipse((0,3,47,27),dark,ink,2);d.ellipse((2,2,45,24),straw,ink)
d.ellipse((6,5,41,19),gold);d.ellipse((9,6,38,17),dark)
for i in range(84):
    t=rng.random()*math.tau
    x=23+int(math.cos(t)*rng.randrange(16,22));y=13+int(math.sin(t)*rng.randrange(7,12))
    d.line((x-2,y+1,x+2,y-1),rng.choice([pale,gold,straw,sun,dark]),2)
save('nest',im);im.paste((0,0,0,0),(0,0,48,17));save('nest_front',im)
def egg(d,i):
    d.polygon([(5,0),(10,0),(13,4),(15,10),(15,14),(12,18),(9,19),(5,19),(1,16),(0,11),(2,5)], [tin,straw,sun,gold,gold,gold][i],ink)
    d.ellipse((2,2,12,16),[sky,pale,pale,white,white,white][i])
    d.line((4,8,6,4),white,2)
    for k in range(min(i,3)): d.line((5+k*2,16,5+k*2,14),gold)
    if i>=4:d.line([(5,1),(9,6),(6,8),(10,12 if i==5 else 10)],ink)
    if i==5:d.line([(0,10),(5,12),(9,9),(15,12)],ink)
sheet('egg_sheet',16,20,6,egg)
def bird(d,i,hen=False):
    s=2 if hen else 1
    def oval(x,y,w,h,c):d.ellipse((x*s,y*s,w*s,h*s),c,ink)
    base=white if hen else sun
    for x in [6,10]:d.rectangle((x*s,13*s,(x+1)*s,15*s),gold)
    if hen:oval(6,0,10,4,sun)
    d.polygon([(11*s,10*s),(15*s,6*s),(15*s,11*s),(12*s,13*s)],base,ink)
    oval(2,6,13,14,base);oval(2,2,11,11,base)
    d.rectangle((4*s,8*s,10*s,12*s),base)
    d.polygon([(0,8*s),(4*s,6*s),(4*s,9*s)],gold,ink)
    d.rectangle((5*s,6*s,6*s,(6 if i in [2,5] else 7)*s),ink)
    oval(8,6 if i in [1,4] else 9,13,12,pale if hen else straw)
    if i in [1,3]:d.point((2*s,9*s),ink)
sheet('chick_sheet',16,16,4,bird)
sheet('hen_sheet',32,32,6,lambda d,i:bird(d,i,True))
save('hen_portrait',Image.open(root/'Art/hen_sheet.png').crop((96,0,128,32)))
def mirror(d,i):
    d.ellipse((5,24,27,31),wood,ink,2);d.rectangle((14,13,18,27),wood,ink)
    a=math.radians(i*15)
    def p(x,y):return round(16+x*math.cos(a)-y*math.sin(a)),round(15-x*math.sin(a)-y*math.cos(a))
    def plate(w,h,c):d.polygon([p(-w,-h),p(w,-h),p(w,h),p(-w,h)],c)
    plate(14,6,ink);plate(13,5,straw);plate(12,4,brown);plate(11,3,tin)
    d.line((p(-10,-2),p(10,-2)),glass)
    for x in [-6,-2,6]:d.line((p(x,-3),p(x+4,3)),white,2)
sheet('mirror_sheet',32,32,24,mirror)
im=Image.open(root/'Art/mirror_sheet.png');mask=im.getchannel('A').filter(ImageFilter.MaxFilter(3))
out=Image.new('RGBA',im.size,sun);out.putalpha(mask);out.paste((0,0,0,0),mask=im.getchannel('A'));save('mirror_outline_sheet',out,24)
im=blank(24,32);d=ImageDraw.Draw(im)
d.rounded_rectangle((1,6,22,31),5,glass,ink,2);d.rectangle((5,3,18,8),glass,ink)
d.rounded_rectangle((3,0,20,5),2,white,ink);d.rectangle((5,2,18,3),dark)
d.rounded_rectangle((3,14,20,28),3,blue);d.line((3,14,20,14),sky);d.line((5,10,5,22),white,2);d.line((17,24,17,26),sky)
save('prism_jar',im)
im=blank(32,24);d=ImageDraw.Draw(im);d.rounded_rectangle((0,0,31,23),3,straw,ink,2)
hay(d,5,5,21,17)
for x in [8,23]:d.rectangle((x,0,x+2,23),brown,ink)
save('hay_bale',im)
def puff(d,i):
    for j in range(7):
        x=12+int((3+2*i)*math.cos(j*.9));y=12+int((3+2*i)*math.sin(j*.9))
        d.line((x,y,x+2-i//2,y-1),pale,2-i//3)
sheet('hatch_puff',24,24,5,puff)
def glint(d,i):
    d.line((i,4,7-i,4),white);d.line((4,i,4,7-i),white)
sheet('jar_glint',8,8,4,glint)
sheet('dust_mote',3,3,2,lambda d,i:d.ellipse((0,0,2-i,2-i),pale))
sheet('feather',5,3,3,lambda d,i:d.line((0,i,4,2-i),white,2))
im=blank(24,24);d=ImageDraw.Draw(im);d.ellipse((0,0,23,23),sun,gold);d.ellipse((3,3,20,20),pale);save('sun_disc',im)
for name,c in [('frame',ink),('fill',sun)]:
    im=blank(100,8);ImageDraw.Draw(im).rounded_rectangle((0,0,99,7),3,c,ink);save('ui_sun_bar_'+name,im)
save('ui_egg_icon',Image.open(root/'Art/egg_sheet.png').crop((16,0,32,20)).resize((12,12),Image.Resampling.NEAREST))
for name,w,h,c in [('window_light_pool',64,64,pale),('cloud_shadow',128,64,violet),('beam_tile',8,16,sun)]:
    im=Image.new('RGBA',(w,h),c)
    for x in range(w):
        for y in range(h):
            a,b=(x+.5)*2/w-1,(y+.5)*2/h-1
            if w==8:im.putpixel((x,y),(*bytes.fromhex((white if abs(b)<.14 else sun)[1:]),[255,160,96,64,32,32,0,0][min(7,int(abs(b)*8))]))
            else:im.putpixel((x,y),(*im.getpixel((x,y))[:3],int(255*max(0,1-a*a-b*b)**2)))
    save(name,im,kind='pixel' if w==8 else 'glow',alpha='stepped')
(root/'Data/art-manifest.json').write_text(json.dumps(dict(palette=palette,assets=art),indent=2)+'\n')

# Wrapped plucks, phase-aligned 16-bar layers and a wind bed.
rate=48000
audio=[]
def clip(name,seconds,notes,loop=False,wind=False):
    n=round(rate*seconds);mix=np.zeros((n,2))
    if wind:
        gen=np.random.default_rng(12)
        for channel in range(2):
            curve=gen.normal(0,.065,12000)
            mix[:,channel]=np.interp(np.arange(n),np.linspace(0,n,len(curve)+1),np.r_[curve,curve[0]])
    for start,hz,length,gain,attack in notes:
        t=np.arange(round(length*rate))/rate
        wave=np.sin(math.tau*hz*t)+.18*np.sin(math.tau*hz*2*t)+.055*np.sin(math.tau*hz*3*t)
        wave*=gain*np.minimum(1,t/attack)*np.exp(-4*t/length)*np.minimum(1,(length-t)/.04)
        for delay,volume in [(0,1),(.073,.15),(.141,.07)]:
            index=round(rate*(start+delay))
            if not loop and index>=n:continue
            index%=n
            tone=wave[:,None]*[volume,volume*(.93+.06*math.cos(start))]
            take=min(n-index,len(tone));mix[index:index+take]+=tone[:take]
            if loop:mix[:len(tone)-take]+=tone[take:]
    if not loop:mix[-960:]*=np.linspace(1,0,960)[:,None]
    mix*=.19/max(.1,np.max(np.abs(mix)))
    path=root/'Audio'/(name+'.ogg')
    with sf.SoundFile(path,'w',rate,2,subtype='VORBIS') as stream:
        for start in range(0,n,4096):stream.write(mix[start:start+4096])
    # libsndfile randomises the stream serial. Fix it and rebuild the Ogg page CRC.
    data=bytearray(path.read_bytes());pos=0
    while pos<len(data):
        size=27+data[pos+26];size+=sum(data[pos+27:pos+size])
        struct.pack_into('<II',data,pos+14,zlib.crc32(name.encode()),struct.unpack_from('<I',data,pos+18)[0])
        data[pos+22:pos+26]=bytes(4);crc=0
        for byte in data[pos:pos+size]:
            crc^=byte<<24
            for _ in range(8):crc=((crc<<1)^(0x04c11db7 if crc&0x80000000 else 0))&0xffffffff
        struct.pack_into('<I',data,pos+22,crc);pos+=size
    path.write_bytes(data)
    audio.append(dict(name=name,samples=n,channels=2,loop=loop))
scale=[261.63,293.66,329.63,392,440]
for key,hz in zip('cdega',scale):clip('harp_'+key+'4',1.2,[(0,hz,1.12,.7,.008)])
for name,freqs in dict(mirror_turn=[880,1320],prism_split=[784,988],egg_crack=[195,310,370],hatch_chime=[523,659,784,1046],chick_peep_a=[1318,1568],chick_peep_b=[1568,1318],round_clear=[392,523,659,784],ui_click=[660],ui_confirm=[523,784]).items():
    length=.72 if 'chime' in name or 'clear' in name else .15
    clip(name,length*1.8,[(i*length*.22,h,length,.5,.012) for i,h in enumerate(freqs)])
clip('cloud_whoosh',2,[],wind=True)
beat=60/84
for layer,step,octave,length,attack in [('base',1,1,1.6,.02),('pad',4,.5,5,1),('chimes',8,2,3,.05)]:
    notes=[]
    for i in range(0,64,step):
        rootnote=[0,3,4,2,0,1,3,0][i//4%8]
        for k in ([0,2] if layer=='pad' else [0]):
            pitch=(rootnote+[0,2,3,2][i%4]+k)%5
            notes.append((i*beat,scale[pitch]*octave,length,.6,attack))
    clip('sn_morning_'+layer,beat*64,notes,True)
clip('coop_morning_loop',20,[(s,h,.38,.08,.08) for s,h in [(3,196),(3.4,164),(9,123),(15,220),(15.3,196)]],True,True)
(root/'Data/audio-manifest.json').write_text(json.dumps(audio,indent=2)+'\n')
