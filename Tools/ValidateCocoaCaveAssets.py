"""Validate generated art, Unity imports and decoded audio."""
import json, subprocess
from pathlib import Path
import numpy as np
from PIL import Image
root=Path(__file__).resolve().parents[1]/'Assets/CocoaCave'
doc=json.loads((root/'Data/art-manifest.json').read_text())
palette={tuple(bytes.fromhex(v)) for v in '4A2F27 F2C14E 8DB580 E56B7F FFF8EE F9E3B4 C99A2E 7A5A4E 140B14 0B0712 1E1328 241530 2A1B3A FFF3A0 FFF3C4 5FD0BC 8DEADA B07BDB CFC2E8 8A4A2E 9A5A36'.split()}
assert set((root/'Art').glob('*.png'))=={root/'Art'/(e['name']+'.png') for e in doc['assets']}
for e in doc['assets']:
 name=e['name']
 path=root/'Art'/(name+'.png')
 im=Image.open(path).convert('RGBA')
 w,h=e['frame']
 assert list(im.size)==e['size'] and im.width%w==im.height%h==0,name
 pixels=np.asarray(im)
 colors=set(map(tuple,pixels[pixels[:,:,3]>0,:3]))
 assert colors and colors<=palette,name
 alpha=set(np.unique(pixels[:,:,3]))
 if e['kind']=='pixel':
  assert alpha<={0,255},name
 else:
  assert len(colors)==1 and len(alpha)>32 and min(alpha)==0 and max(alpha)>240,name
 meta=Path(str(path)+'.meta').read_text()
 for field in ['spritePixelsToUnits: 16','enableMipMap: 0','filterMode: '+str(int(e['kind']=='glow')),'textureCompression: 0']:
  assert field in meta,(name,field)
audio=json.loads((root/'Data/audio-manifest.json').read_text())
for e in audio:
 path=root/'Audio'/(e['name']+'.ogg')
 info=subprocess.check_output(['ffprobe','-v','error','-show_entries','stream=sample_rate,channels,duration_ts','-of','csv=p=0',path]).strip()
 assert info==('48000,2,'+str(e['samples'])).encode(),info
 samples=np.frombuffer(subprocess.check_output(['ffmpeg','-v','error','-i',path,'-f','f32le','-']),dtype='<f4')
 assert abs(len(samples)-e['samples']*2)<=256 and 0<np.abs(samples).max()<=.2512,(path,len(samples),np.abs(samples).max())
print('PASS',len(doc['assets']),'textures, frame sizes, palette, alpha, imports and',len(audio),'audio lengths and peaks')
