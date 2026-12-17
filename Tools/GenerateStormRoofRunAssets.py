"""Rebuild with Python, Pillow, numpy and ffmpeg from the project root."""
import json,random,sys
from AssetPaths import AssetPaths
from PIL import Image,ImageDraw
sys.dont_write_bytecode=True
import StormAudio

paths = AssetPaths("StormRoofRun")
paths.prepare()
palette='4A2F27 F2C14E 8DB580 E56B7F FFF8EE F9E3B4 C99A2E 7A5A4E 232E38 3A4A52 55707C D8E4E8 7A5A42 9A7452 6E5038 4E3826 1A2228 5C6A6E 788A8E 161D20 5C4E92'.split()
brown,gold,green,pink,cream,butter,amber,tan,night,slate,sky,rain,wood,light,far,shade,gap,grey,lip,ink,purple=['#'+x for x in palette]
assets={}
random.seed(256)
r=random.randint
def start(name,w,h,c=None):
    global im,d
    im=Image.new('RGBA',(w,h),c)
    d=ImageDraw.Draw(im)
    assets[name]=im
def box(x,y,w,h,c):d.rectangle((x,y,x+w-1,y+h-1),c)
def line(p,c,w=1):d.line(p,c,w)
def oval(x,y,w,h,c):d.ellipse((x,y,x+w-1,y+h-1),c)
def poly(p,c):d.polygon(p,c)
start('white',2,2,cream)
# Rooftop boards have staggered joints and warm double seams between lanes.
for name,base in [('plain',wood),('far',far),('damaged',wood)]:
    start('roof_'+name+('_base' if name=='damaged' else '_strip'),96,64,base)
    for y in range(0,64,8):
        for x in range(-16 if y%16 else 0,96,32):
            yy=y-(name=='damaged' and r(0,3)==1)
            box(x,yy,32,8,shade);box(x+1,yy,31,6,random.choice([base,base,base,far]))
            box(x+1,yy,31,1,light if name!='far' else wood)
            for _ in range(4):box(x+r(2,23),yy+r(2,5),r(2,7),1,random.choice([light,base,wood]))
            box(x+2,yy+3,1,1,shade)
    for x in [0,31,63,94]:
        box(x,0,2,64,shade)
        for y in range(0,64,8):box(x,y,1,6,amber if x in [0,94] else light)
start('roof_edge',96,16,shade)
for y,c in enumerate([butter,amber,wood,light,far,shade]):box(0,y,96,1,c)
for x in range(3,96,8):box(x,7,5,9,brown);box(x,8,1,8,wood)
start('gap_dark',96,32,gap)
for i in range(22):box(r(0,94),r(0,30),r(1,6),2,night)
for i,key in enumerate('abc'):
    start('crack_set_'+key,96,64)
    for j in range(3):
        x,y=8+i*4+9*j,10+20*j
        path=[(x,y)]
        for k in range(17):
            x+=r(2,4);y=max(3+j*20,min(18+j*20,y+random.choice([-3,-2,-1,1,2,3])))
            path.append((x,y))
        for k in random.sample(range(2,15),5):
            x,y=path[k];s=random.choice([-1,1])
            branch=[(x,y),(x+3,y+s*3),(x+5,y+s*3),(x+7,y+s*6)]
            line([(a,b-1) for a,b in branch],light);line(branch,ink)
        for k in range(17):
            x,y=path[k]
            line([(a,b-1) for a,b in path[k:k+2]],lip)
            line(path[k:k+2],ink,1 if k<3 or k>13 else 2)
            if k%3==0:box(x+2,y-3,2,1,amber)
    start('crack_patched_'+key,96,64)
    for j in range(3):
        x,y=9+i*4+8*j,6+j*20
        box(x,y,54,10,shade);box(x+1,y,52,8,light);box(x+1,y,52,1,amber)
        for n in [3,48]:box(x+n,y+3,2,2,amber)
start('patch',22,10,shade);box(1,0,20,8,light);box(1,0,20,1,butter);box(3,5,13,1,wood)
for x in (2,18):box(x,3,2,2,gold)
start('chimney',24,40)
box(3,6,18,34,shade)
for y in range(7,39,5):
    for x in range(4,20,8):
        box(x,y,7,4,light if (x+y)%3 else tan);box(x,y,7,1,wood)
    box(16,y,4,4,far);box(4+(y%2)*4,y,1,4,shade)
box(0,0,24,8,brown);box(1,1,22,4,light);box(4,1,16,2,ink);box(1,5,21,1,amber)
start('roof_vent',16,16);box(2,5,12,11,night);box(3,6,10,9,grey)
for y in [7,10,13]:box(4,y,8,1,slate)
poly([(0,6),(8,0),(15,6)],rain);box(0,6,16,2,sky)
start('tile_pile',16,12)
for x,y in [(0,8),(6,7),(3,4),(5,1)]:box(x,y,10,4,shade);box(x,y,9,2,pink)
start('fallen_plank',24,8);poly([(0,4),(22,0),(23,5),(1,7)],light);line([(0,4),(22,0)],gold);box(3,5,2,2,ink)
start('tarp_flap',72,16)
for k in range(3):
    x=k*24
    poly([(x,15),(x+4,5),(x+13,1+3*k),(x+23,10),(x+19,15)],green)
    line([(x,15),(x+4,5),(x+13,1+3*k),(x+23,10)],cream)
start('barrel_lid',16,16);oval(0,0,16,16,night);oval(1,1,14,14,amber);oval(3,3,10,10,wood)
for x in [5,9]:box(x,4,1,8,shade)
# Adapt the project's back walk cycle. Snap fur and shadow to the storm palette.
cat=Image.open('Assets/_Project/Art/Sprites/Characters/Cat/CatSpriteSheet.png').convert('RGBA')
for action,n in [('run',6),('jump',3),('stumble',3),('scramble',4)]:
    start('cat_'+action+'_back',48*n,48)
    for i in range(n):
        j=[0,1,2,2,3,0][i]
        frame=cat.crop((j*48+15,61,j*48+33,83))
        frame.putdata([(0,0,0,0) if not a else tuple(bytes.fromhex((purple if red<130 else butter if red<230 else cream)[1:]))+(255,) for red,g,b,a in frame.getdata()])
        frame=frame.resize((36,44),Image.Resampling.NEAREST)
        if action=='stumble':frame=frame.rotate([14,-16,6][i])
        if action=='jump':frame=frame.resize((36,[37,46,38][i]),Image.Resampling.NEAREST)
        x=i*48
        im.alpha_composite(frame,(x+6,48-frame.height+(-2 if i%3==1 else 0)))
        if action=='scramble':
            for xx in (x+9,x+32):oval(xx,17+i*4,7,7,purple);oval(xx+1,18+i*4,5,5,cream)
start('hammer',16,16);line([(3,15),(11,4)],shade,4);line([(3,15),(11,4)],amber,2)
poly([(4,3),(7,0),(15,6),(12,10)],night);line([(6,2),(14,7)],rain,3)
start('cat_hammer_overlay',192,48)
for i in range(4):
    x=i*48
    line([(x+40,34),(x+27,21+i*3)],purple,9);line([(x+40,34),(x+27,21+i*3)],cream,6)
    im.alpha_composite(assets['hammer'].transpose(Image.Transpose.FLIP_LEFT_RIGHT).resize((26,26),0).rotate(32-22*i),(x+8,1+i*5))
start('nail_states',32,8)
for i in range(4):
    x=i*8;box(x+3,2+i,2,6-i,night);box(x+1,1+i,6,3,amber);box(x+1,i,6,1,cream)
start('spark',5,5);box(2,0,1,5,cream);box(0,2,5,1,gold)
start('dust_puff',18,6)
for i in range(3):oval(6*i,i,6-i,6-i,rain)
for name,c in [('ring',gold),('pulse_ring',cream),('urgency_ring',pink)]:
    start('nail_'+name,72,72);d.ellipse((2,2,69,69),outline=c,width=4)
start('nail_check',24,24);line([(2,11),(9,18),(22,4)],green,5)
for name,h in [('rain_streak',10),('rain_streak_long',18)]:start(name,2,h);line([(0,h-1),(1,0)],rain)
start('leaf_debris',12,4)
for k,c in enumerate([green,amber,light]):line([(4*k,3),(4*k+3,0)],c,2)
start('straw_debris',6,2,amber);start('thatch_piece',24,6)
for x in [0,8,16]:
    for y in range(4):line([(x,y+1),(x+7,y)],random.choice([wood,amber,light]))
for j,key in enumerate('ab'):
    start('cloud_layer_'+key,480,80)
    for i in range(55):
        x,y=r(0,479),r(-28,16)
        for off in (-480,0,480):oval(x+off,y,78,40,slate if j else night)
start('lightning_flash',480,270,rain)
start('far_village',480,112)
for i in range(24):
    x=i*20;y=r(20,78)
    box(x,y,22,112-y,slate);box(x+4,y-17,4,18,night)
    poly([(x-3,y+1),(x+10,y-14),(x+24,y+1)],night)
    for yy in range(y+6,108,13):
        for xx in [x+4,x+13]:box(xx,yy,4,6,random.choice([sky,night,amber]))
start('house',76,92);box(4,29,68,63,far);box(7,29,58,63,tan)
for y in range(36,92,12):box(6,y,59,2,shade)
for x in (8,31,60):box(x,30,4,62,brown)
for x in [14,42]:
    for y in [40,67]:
        box(x,y,14,17,shade);box(x+2,y+2,10,12,gold);box(x+6,y+2,2,12,brown);box(x+2,y+7,10,2,brown)
box(52,2,9,24,wood)
for i in range(6):
    x=15-3*i
    box(x,6+i*5,76-2*x,6,shade);box(x,6+i*5,76-2*x,4,wood);box(x,6+i*5,76-2*x,1,light)
start('villager_portrait',32,32)
for x in [2,21]:oval(x,4,9,10,brown);oval(x+2,6,5,6,pink)
oval(2,6,28,25,brown);oval(3,7,26,22,light);oval(8,16,16,12,butter)
for x in [9,21]:box(x,14,2,4,night);box(x-2,19,4,2,pink)
oval(13,18,6,4,brown);box(15,23,2,2,brown);box(7,28,18,4,green)
start('roof_keeper',32,44)
for x in (7,18):
    oval(x,36,8,7,brown);oval(x+1,37,6,4,light)
oval(5,21,22,19,brown);oval(6,22,20,16,green)
box(10,29,12,9,butter);box(11,32,10,2,amber)
for x in (3,23):
    oval(x,27,6,8,brown);oval(x+1,28,4,5,light)
im.alpha_composite(assets['villager_portrait'].resize((26,26),0),(3,0))
box(10,24,12,3,pink);box(18,26,3,5,pink)
start('icon_seeds',16,16)
for x,y in [(1,8),(6,3),(9,9)]:
    oval(x,y,6,7,brown);oval(x+1,y,4,6,gold);box(x+2,y+1,1,3,cream)
line([(8,5),(12,1),(15,1)],green,2)
for name,c in [('card_9slice',cream),('button_9slice',gold),('banner_9slice',pink),('progress_frame',night),('progress_fill',green)]:
    start('ui_'+name,16,16);d.rounded_rectangle((0,0,15,15),3,c,brown,1)
# Five-column bitmap alphabet for the 480 x 270 HUD.
glyphs='''7e0909097e 7f49494936 3e41414122 7f4141221c 7f49494941 7f09090901 3e4149497a 7f0808087f 00417f4100 2040413f01 7f08142241 7f40404040 7f020c027f 7f0408107f 3e4141413e 7f09090906 3e4151215e 7f09192946 2649494932 01017f0101 3f4040403f 1f2040201f 7f2018207f 6314081463 0708700807 6151494543
3e5149453e 00427f4000 6249514946 2241494936 1814127f10 2745454539 3e49494932 0171090503 3649494936 264949493e
00005f0000 0201510906 0000606000 0000503000 2010080402 0808080808 08083e0808 0000363600 2313086462 0000030000 0041221408 0814224100 0004400400'''.split()
table=dict(zip("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!?.,/-+:%'><*",glyphs))
start('letters',96,48)
for index in range(96):
    for x,bits in enumerate(bytes.fromhex(table.get(chr(32+index).upper(),''))):
        for y in range(7):
            if bits & (1<<y):box(index%16*6+x,index//16*8+y,1,1,cream)
widths=[6]*96
atlas=Image.new('RGBA',(1024,1024))
x=y=row=0
meta=[]
for name,pic in sorted(assets.items(),key=lambda item:-item[1].height):
    w,h=pic.size
    pic.save(paths.texture(name))
    if x+w>1024:x=0;y+=row+2;row=0
    assert y+h<=1024
    atlas.paste(pic,(x,y))
    meta.append(dict(name=name,x=x,y=y,w=w,h=h,alpha=pic.getextrema()[3][0]==0))
    row=max(h,row);x+=w+2
atlas.save(paths.texture('atlas'))
(paths.manifests/'Atlas.json').write_text(json.dumps(dict(parts=meta,widths=widths,palette=palette),indent=2))
if '--art-only' not in sys.argv:StormAudio.generate()
paths.notes.write_text('# Storm Roof Run assets\n\nRun `python3 Tools/GenerateStormRoofRunAssets.py` at the project root. Uses the existing cat walk sheet. The generated atlas contains all art below.\n\n## Art at 16 PPU\n\n'+''.join(f'- {paths.texture(n).name} ({p.width} × {p.height})\n' for n,p in sorted(assets.items()))+'\n## Audio\n\n'+''.join(f'- {p.name}\n' for p in sorted([*paths.sfx.glob('*.ogg'), *paths.music.glob('*.ogg')],key=lambda p:p.name)))
