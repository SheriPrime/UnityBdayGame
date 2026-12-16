from pathlib import Path
import json
import numpy as np
from PIL import Image
import soundfile as sf

root=Path(__file__).resolve().parents[1]/'Assets/DayNight'
art=json.loads((root/'Data/art-manifest.json').read_text())
palette={tuple(bytes.fromhex(c[1:])) for c in art['palette']}
assert len(art['assets'])==5
for name,spec in art['assets'].items():
    pixels=np.array(Image.open(root/'Art'/(name+'.png')).convert('RGBA'))
    assert list(pixels.shape[1::-1])==spec['size'],name
    assert pixels.shape[1]%spec['frames']==0,name
    a=pixels[:,:,3]
    assert set(map(tuple,pixels[a>0,:3]))<=palette,name
    if spec['alpha']=='radial':
        assert a[32,32]>=250 and a[0,0]==0 and np.all(a==a[::-1]),name
    else:
        assert set(np.unique(a))<=({0,255} if spec['alpha']=='binary' else {0,140,192}),name
    frames=np.split(pixels,spec['frames'],axis=1)
    assert all(f[:,:,3].any() for f in frames),name
    if len(frames)>1: assert not np.array_equal(frames[0],frames[1]),name
audio=json.loads((root/'Data/audio-manifest.json').read_text())
assert len(audio)==5
for name,spec in audio.items():
    samples,sr=sf.read(root/'Audio'/(name+'.ogg'))
    assert sr==48000 and samples.shape==(spec['samples'],2),name
    assert .005<np.max(abs(samples))<=10**(-12/20),name
    if spec['loop']:
        assert np.max(abs(samples[0]-samples[-1]))<.001,name
        assert len(samples)==sr*(8 if name.startswith('cow') else 20),name
print('PASS 5 sprite textures and 5 stereo clips, palette, alpha, frames, seams, duration and peak')
