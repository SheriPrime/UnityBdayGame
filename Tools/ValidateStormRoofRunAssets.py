import json
from AssetPaths import AssetPaths
from PIL import Image
paths = AssetPaths("StormRoofRun")
manifest=json.loads((paths.manifests/'Atlas.json').read_text())
allowed={tuple(bytes.fromhex(v)) for v in manifest['palette']}
atlas=Image.open(paths.texture('atlas'))
assert atlas.size==(1024,1024)
for part in manifest['parts']:
    name=part['name']
    im=Image.open(paths.texture(name))
    x,y,w,h=[part[k] for k in ('x','y','w','h')]
    assert im.size==(w,h) and atlas.crop((x,y,x+w,y+h)).tobytes()==im.tobytes(),name
    assert im.mode=='RGBA' and im.getbbox(),name
    if part['alpha']:assert im.getextrema()[3][0]==0,name
    for _,(*rgb,a) in im.getcolors():
        assert a==0 or (a==255 and tuple(rgb) in allowed),name
clips=[*paths.sfx.glob('*.ogg'), *paths.music.glob('*.ogg')]
assert len(clips)==25 and all(p.read_bytes().startswith(b'OggS') for p in clips)
print(len(manifest['parts']),'sprites and sheets, atlas and',len(clips),'clips OK')
