from __future__ import annotations
from argparse import ArgumentParser
from hashlib import sha256
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import json
from PIL import Image

root=Path(__file__).resolve().parents[2]
review=root/'artwork/review'
dest=root/'artwork/exports'
out=review/'answers-handoff'

# row, staging family, filename, canvas, native cell, intentional blanks
spec=[
 (29,'garden','bean-crop.png',(112,32),(16,32),set()),
 (29,'garden','bean-crop-pods.png',(112,32),(16,32),{0,1,2,3,4,6}),
 *[(i,'garden',f'tree-{wood}-{season}.png',(48,160),None,set()) for i,wood in [(32,'elderwood'),(33,'moonwood')] for season in ['spring','summer','fall','winter']],
 *[(38,'golem',f'golem-work-{body}.png',(64,96),(16,24),set()) for body in ['straw','elderwood','stone','iron']],
 (65,'upgrade','golem-upgrades.png',(96,16),(16,16),set()),
 (78,'upgrade','golem-socket.png',(3,3),(3,3),set()),
 (67,'trunk','trotting-trunk.png',(64,120),(16,24),{18,19}),
 (72,'hoarder','hoarder.png',(64,160),(16,32),set()),
 (79,'hoarder','hoarder-portrait.png',(128,64),(64,64),set()),
]
def get(stage,name):
    if stage=='upgrade' and name=='golem-upgrades.png':
        return review/'production-companions/native'/name
    p=review/f'answers-{stage}'
    return only(p.rglob(name),name)
def only(found,name):
    fs=list(found)
    if len(fs)!=1: raise ValueError((name,'expected one staging texture',fs))
    return fs[0]
def load(path):
    with Image.open(path) as img:
        assert img.format=='PNG' and img.mode=='RGBA',(path,img.format,img.mode)
        return img.copy()
def pixels(im):
    return list(im.get_flattened_data() if hasattr(im,'get_flattened_data') else im.getdata())
def bbox(im,xywh):
    x,y,w,h=xywh
    return im.getchannel('A').crop((x,y,x+w,y+h)).getbbox()
def validate_tree(im):
    for rect in [(0,0,48,96),(0,96,16,32),(16,96,16,32)]:
        assert bbox(im,rect),rect
    for x in (0,16,32):
        assert not bbox(im,(x,128,16,16)),x
        assert bbox(im,(x,144,16,16)),x
    assert bbox(im,(32,96,16,16)) and not bbox(im,(32,112,16,16)), 'seasonal loose-leaf cell misplaced'
def main():
    p=ArgumentParser()
    p.add_argument('--promote',action='store_true')
    a=p.parse_args()
    result={}
    for row,stage,name,size,cell,blank in spec:
        path=get(stage,name)
        im=load(path)
        assert im.size==size,(name,im.size,size)
        assert set(pixels(im.getchannel('A')))=={0,255},name
        if name in ('bean-crop-pods.png','golem-socket.png'):
            assert all(r==g==b for r,g,b,z in pixels(im) if z),name
        if cell:
            w,h=cell
            bxs=[bbox(im,(x,y,w,h)) for y in range(0,size[1],h) for x in range(0,size[0],w)]
            assert {n for n,b in enumerate(bxs) if b is None}==blank,(name,bxs)
        else:
            validate_tree(im)
        if row in (38,67,72):
            if row==38:
                j=['straw','elderwood','stone','iron'].index(name.removeprefix('golem-work-').removesuffix('.png'))
                prior=load(review/'production-companions/native/golem-work.png')
                assert im.crop((0,0,64,24)).tobytes()==prior.crop((0,j*24,64,j*24+24)).tobytes(),name
            else:
                prior=load(review/'production-companions/native'/name)
                assert im.crop((0,0,*prior.size)).tobytes()==prior.tobytes(),name
                w,h=cell
                assert len({im.crop((w*c,h*4,w*(c+1),h*5)).tobytes() for c in range(2 if row==67 else 4)})==(2 if row==67 else 4),name
        data=path.read_bytes()
        result[name]={'row':row,'source':path.relative_to(root).as_posix(),'dimensions':size,'cell':cell,'intentionally_empty':sorted(blank),'sha256':sha256(data).hexdigest()}
        if (dest/name).exists():
            assert (dest/name).read_bytes()==data,('refusing to overwrite nonmatching export',name)
    if a.promote:
        out.mkdir(exist_ok=True)
        for name,m in result.items():
            path=dest/name
            data=(root/m['source']).read_bytes()
            assert sha256(data).hexdigest()==m['sha256']
            if not path.exists():
                with path.open('xb') as stream: stream.write(data)
            assert path.read_bytes()==data
        manifest=out/'art-answers-manifest.json'
        manifest.write_text(json.dumps(result,indent=2),encoding='utf-8')
        archive=out/'Stardew-Thaumaturge-Confirmed-Sprites.zip'
        with ZipFile(archive,'w',ZIP_DEFLATED) as z:
            z.write(manifest,manifest.name)
            z.write(root/'docs/art-answers-01.md','docs/art-answers-01.md')
            z.write(root/'docs/art-production-answers-handoff.md','docs/art-production-answers-handoff.md')
            for name in result:
                z.write(dest/name,'artwork/exports/'+name)
            for folder in ['answers-'+x for x in ('garden','golem','upgrade','trunk','hoarder')]+['production-garden','production-companions']:
                for path in sorted((review/folder).rglob('*')):
                    if path.is_file() and path.suffix in ('.py','.md','.json'):
                        z.write(path,path.relative_to(root).as_posix())
            for relative in ('production-companions/native/golem-work.png','production-companions/native/trotting-trunk.png','production-companions/native/hoarder.png','production-companions/native/golem-upgrades.png','answers-hoarder/source/approved-walk.png'):
                path=review/relative
                z.write(path,path.relative_to(root).as_posix())
            z.write(Path(__file__),Path(__file__).relative_to(root).as_posix())
        with ZipFile(archive) as z:
            assert z.testzip() is None
            for name,m in result.items(): assert sha256(z.read('artwork/exports/'+name)).hexdigest()==m['sha256']
        print(archive)
    print(len(result),'validated PNG files,',len(list(dest.glob('*.png'))),'total project exports')
if __name__=='__main__': main()
