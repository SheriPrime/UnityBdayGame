from pathlib import Path
import json
from PIL import Image
import soundfile as sf
import numpy as np
root=Path(__file__).resolve().parents[1]/'Assets/SunriseNest'
art=json.loads((root/'Data/art-manifest.json').read_text())
palette={tuple(bytes.fromhex(c[1:])) for c in art['palette']}
assert len(art['assets'])==25
for entry in art['assets']:
    name=entry['name']
    im=Image.open(root/'Art'/(name+'.png')).convert('RGBA')
    w,h=entry['frame']
    assert list(im.size)==entry['size'] and im.width%w==0 and im.height==h and entry['ppu']==16,name
    for x in range(0,im.width,w):assert im.crop((x,0,x+w,h)).getbbox(),name
    colors={p for p in im.getdata() if p[3]}
    if entry['kind']!='sky':assert all(p[:3] in palette for p in colors),name
    else:assert len(colors)>32 and w==1
    if entry['kind']=='glow':assert len(colors)>32
    else:assert all(p[3] in ([255] if entry['alpha']=='binary' else [32,64,96,160,255]) for p in colors),name
audio=json.loads((root/'Data/audio-manifest.json').read_text())
assert len(audio)==19
for e in audio:
    wave,rate=sf.read(root/'Audio'/(e['name']+'.ogg'))
    assert rate==48000 and wave.shape==(e['samples'],2) and 0<np.max(np.abs(wave))<=.2512,e
    if e['loop']:assert np.max(np.abs(wave[-1]-wave[0]))<.03,e
print('Sunrise Nest: 25 textures and 19 audio clips passed')
