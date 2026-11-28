from pathlib import Path
from PIL import Image
from hashlib import sha256
from zipfile import ZipFile,ZIP_DEFLATED
import io,json

root=Path(__file__).resolve().parents[2]
review=root/'artwork/review'
exports=root/'artwork/exports'
revised=review/'tree-redesign-v03'
lantern=review/'tree-lanterns-v04'
manual=root/'docs/tree-art-build-handoff.md'
pack=lantern/'Stardew-Thaumaturge-Approved-Tree-Art.zip'
parts={'mature':[0,0,48,96],'stump':[0,96,16,32],'young':[16,96,16,32],
       'debris':[32,96,16,16],'seed':[0,128,16,32],'sprout':[16,128,16,32],'sapling':[32,128,16,32]}
plan={}
manifest={'revision':'V03 trees + V04 lanterns','ground_contact_pixel':[24,94],'parts_xywh':parts,'trees':{}}
lamps=json.loads((lantern/'manifest.json').read_text('utf8'))
def require(condition,why):
    if not condition:raise ValueError(why)
def registered(n,src,size,old=None,blank=False,hard=False):
    data=src.read_bytes()
    with Image.open(io.BytesIO(data)) as image:
        image.load()
        require((image.format,image.mode,image.size)==('PNG','RGBA',size),n)
        a=image.getchannel('A')
        require((a.getbbox() is None)==blank,(n,'nonempty'))
        if hard:require(set(a.get_flattened_data()) <= {0,255},(n,'sprite alpha'))
        if size==(48,160):
            for label,(x,y,w,h) in parts.items():require(a.crop((x,y,x+w,y+h)).getbbox(),(n,label))
            require(a.crop((0,0,48,96)).getbbox()[3]==95,(n,'ground contact'))
            require(not a.crop((0,128,48,144)).getbbox() and not a.crop((32,112,48,128)).getbbox(),(n,'padding'))
        elif n.startswith('tree-moonwood'):
            require(not a.crop((18,21,32,38)).getbbox(),(n,'wellspring exclusion'))
    dst=exports/n
    if dst.exists() and dst.read_bytes()!=data:
        require(old is not None and old.is_file() and dst.read_bytes()==old.read_bytes(),(n,'unexpected local version; will not overwrite'))
    plan[n]=data
    return {'file':n,'size':size,'sha256':sha256(data).hexdigest()}
for species in ('elderwood','moonwood'):
    for season in ('spring','summer','fall','winter'):
        stem=f'tree-{species}-{season}'
        base=stem+'.png'
        x={'base':registered(base,revised/'sprites'/base,(48,160),review/'answers-garden'/base,hard=True),'overlay_offset':[0,0]}
        for layer in ('ornament','emission'):
            name=stem+'-'+layer+'.png'
            key=lamps[name]
            x[layer]=registered(name,lantern/'overlays'/name,(48,96),blank=key['optional_blank'],hard=layer=='ornament')
            x[layer]['intentionally_blank']=key['optional_blank']
            x[layer]['anchor_xy']=key['anchor_xy']
        manifest['trees'][stem]=x
require(len(plan)==24,'expected 24 PNGs')
require(manual.is_file(),'missing documentation')
for name,data in plan.items():
    dst=exports/name
    if dst.exists() and dst.read_bytes()==data:continue
    tmp=dst.with_suffix('.png.tree-release.tmp')
    with tmp.open('xb') as handle: handle.write(data)
    tmp.replace(dst)
for n,b in plan.items(): require((exports/n).read_bytes()==b,(n,'export verification failed'))
m=lantern/'approved-tree-build-manifest.json'
m.write_text(json.dumps(manifest,indent=2),encoding='utf8')
with ZipFile(pack,'w',ZIP_DEFLATED) as zip:
    for n in plan:zip.write(exports/n,'artwork/exports/'+n)
    for f in (manual,m,Path(__file__),revised/'draw_trees.py',lantern/'draw_tree_lanterns.py'):
        zip.write(f,f.relative_to(root).as_posix())
    zip.write(lantern/'Thaumaturge-Lantern-Fruit-Review.png','Thaumaturge-Lantern-Fruit-Review.png')
with ZipFile(pack) as zip:
    require(zip.testzip() is None,'ZIP integrity')
    require(all(zip.read('artwork/exports/'+n)==b for n,b in plan.items()),'ZIP payload mismatch')
print(f'{len(plan)} approved textures verified in {exports}; {len(list(exports.glob("*.png")))} total PNGs')
print(pack)

