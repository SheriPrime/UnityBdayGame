#!/usr/bin/env python3
from pathlib import Path
import json
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[1]/'Assets/MilkMoon'
def validate():
 doc=json.loads((ROOT/'Data/art-manifest.json').read_text());palette={tuple(bytes.fromhex(v[1:])) for v in doc['palette'].values()};errors=[]
 for item in doc['assets']:
  im=Image.open(ROOT/'Art'/(item['name']+'.png')).convert('RGBA');a=np.array(im)
  if list(im.size)!=item['size']:errors.append(item['name']+': size')
  fw,fh=item['frame']
  if im.width%fw or im.height%fh:errors.append(item['name']+': frames')
  if item['kind']=='pixel':
   colors=set(map(tuple,a[a[:,:,3]>0,:3])); allowed={0,255} if item['alpha']=='binary' else {0,46,64,140,192,255}
   if colors-palette:errors.append(item['name']+': palette '+str(colors-palette))
   if set(np.unique(a[:,:,3]))-allowed:errors.append(item['name']+': alpha')
   if item['name'] not in ['ui_calm_bar_fill','ui_calm_bar_frame'] and not np.any(a[:,:,3]==0):errors.append(item['name']+': missing cutout')
  elif item['kind']=='glow':
   if set(map(tuple,a[:,:,:3].reshape(-1,3)))!={tuple(bytes.fromhex(doc['palette']['moon'][1:]))}:errors.append(item['name']+': glow RGB')
   if np.max(a[:,:,3])<240 or a[0,0,3]!=0:errors.append(item['name']+': falloff')
  else:
   expected=('navy','indigo') if item['name']=='sky_gradient' else ('indigo','violet')
   if tuple(a[0,0,:3])!=tuple(bytes.fromhex(doc['palette'][expected[0]][1:])) or tuple(a[-1,0,:3])!=tuple(bytes.fromhex(doc['palette'][expected[1]][1:])):errors.append(item['name']+': sky endpoints')
   if np.min(a[:,:,3])!=255:errors.append(item['name']+': opaque sky')
 try:
  import soundfile as sf
  for entry in json.loads((ROOT/'Data/audio-manifest.json').read_text()):
   samples,rate=sf.read(ROOT/'Audio'/(entry['name']+'.ogg'))
   if rate!=48000 or len(samples)!=entry['samples'] or samples.shape[1]!=2:errors.append(entry['name']+': audio format/length')
   if np.max(np.abs(samples))>.2512:errors.append(entry['name']+': peak above -12 dBFS')
 except ImportError:errors.append('soundfile is required for audio validation')
 if errors:raise SystemExit('\n'.join(errors))
 print(f"PASS: {len(doc['assets'])} textures; palette, frames, alpha, gradients, audio lengths and peaks.")
if __name__=='__main__':validate()
