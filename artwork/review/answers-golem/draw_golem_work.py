
from pathlib import Path
from importlib.util import spec_from_file_location, module_from_spec
from PIL import Image, ImageDraw, ImageFont, ImageOps
import json
P=Path(__file__).parent
B=P.parent/'production-companions'
spec=spec_from_file_location('companions',B/'source'/'build_companions.py')
C=module_from_spec(spec);spec.loader.exec_module(C)
old=Image.open(B/'native'/'golem-work.png').convert('RGBA')
materials=('straw','elderwood','stone','iron')
# Reach silhouettes: shoulder, chosen elbow, palm each keyed; no job effects.
SIDE={
'straw':[
 (8,12,['oqo.','ohqo','omho','oodo','..oo']),
 (8,13,['oqoo...','ohhqo..','.oamho.','...obdo','....oo.']),
 (8,14,['oqoo....','oahqoo..','.omhqho.','...oqhdo','....oooo']),
 (8,13,['oqoo..','ohhqoo','.omaoo','..odo.','...oo.'])],
'elderwood':[
 (8,12,['oao.','oqho','obmo','oodo','..oo']),
 (8,13,['oaoo...','oqmqo..','.obmho.','...oado','....oo.']),
 (8,14,['oaoo....','oqmhoo..','.obmmho.','...oqado','....oooo']),
 (8,13,['oaoo..','oqmqoo','.obmoo','..odo.','...oo.'])],
'stone':[
 (8,12,['oqoo','ohho','oqmo','oodo','..oo']),
 (8,13,['oqooo..','ohqhmo.','.oqmhho','..ooddo','....oo.']),
 (8,14,['oqooo...','ohqhmoo.','.oqmhhho','..oodhdo','....oooo']),
 (8,13,['oqooo.','ohqhmo','.oqmho','..oddo','...ooo'])],
'iron':[
 (8,12,['oao.','osho','oqmo','oodo','..oo']),
 (8,13,['oaooo..','oshqmo.','.oqmhho','..ooddo','....oo.']),
 (8,14,['oaooo...','oshqmoo.','.oqmhsao','..oodhdo','....oooo']),
 (8,13,['oaooo.','oshqmo','.oqmho','..oddo','...ooo'])]
}
BACK=[
 (1,11,['.oqo','ohqo','oqmo','oodo']),
 (0,10,['.oqoo','oqhmo','oqmoo','oodo.']),
 (0,8,['.odo','oqho','ohqoo','oqmmo','..ooo']),
 (0,10,['.oqoo','oqhmo','oqmoo','oodo.'])
]
# Foot cels keep ground contact y=22 and show the far toe rocking into a brace.
FEET={
'straw':['oobo','omho','obbo','oooo'],
'elderwood':['odmo','oqmo','omho','oooo'],
'stone':['oqmo','ohqo','omqo','oooo'],
'iron':['omqo','ohho','omdo','oooo']}
def draw(kind,face,k):
    p=C.CO[kind]
    origx,origy,hull=C.HULLS[kind]['right' if face=='right' else 'up']
    im=C.tile()
    side=face=='right'
    C.grid(im,FEET[kind],3 if not side else 4,19,p)
    C.grid(im,FEET[kind],9 if not side else 10,19,p)
    if k in (1,2):
        C.grid(im,['ooo'], 2 if not side else 4,21,p)
        C.grid(im,['oo'], 12 if not side else 13,22,p)
    # Hold original leaf/crown line for the hat; shift toward the work only below
    # the crown; each forearm is a separate native drawing instead of warped walk.
    for j,r in enumerate(hull):
        if j>=4 and k in (1,2,3):
            dx=((1 if k!=2 else 2) if side else 0) if j<10 else (1 if side else 0)
            yy=origy+j+1+int(k==2 and j>=8)
        else:
            dx=0; yy=origy+j
        if j>=4 and k in (1,2,3) and j==4:
            C.grid(im,[r],origx,yy-1,p)
        C.grid(im,[r],origx+dx,yy,p)
    C.grid(im,['oqo','omo','ooo'],4 if side else 4,17,p)
    C.grid(im,['oqo','omo','ooo'],10 if side else 10,17,p)
    if side:
        armx,army,arm=SIDE[kind][k]
        C.grid(im,arm,armx,army,p)
        C.grid(im,['vg','lg','.g'],10,2)
        C.grid(im,['.lv','lve','.vg'],8+int(k!=0),9+int(k==2))
    else:
        armx,army,arm=BACK[k]
        tone=p.copy()
        if kind=='straw':tone['h']=p['s']
        if kind=='elderwood':tone['h']=p['a']
        if kind=='iron':tone['q']=p['h']
        C.grid(im,arm,armx,army,tone)
        # The other arm stays lower on the return, visible against the vent plate.
        C.grid(im,['oqo','omo','odo'],11,12+int(k!=2),p)
        C.grid(im,['.v.','vl.','..g'],6,1)
        if kind=='stone':C.grid(im,['g.','.g'],4,12)
        if kind=='iron':C.grid(im,['a.a'],6,9,p)
    return im
out={}
for i,m in enumerate(materials):
    im=Image.new('RGBA',(64,96))
    im.alpha_composite(old.crop((0,24*i,64,24*(i+1))), (0,0))
    for f in range(4):
        side=draw(m,'right',f)
        im.alpha_composite(side,(16*f,24))
        im.alpha_composite(draw(m,'up',f),(16*f,48))
        im.alpha_composite(ImageOps.mirror(side),(16*f,72))
    name=f'golem-work-{m}.png'
    assert im.crop((0,0,64,24)).tobytes()==old.crop((0,24*i,64,24*(i+1))).tobytes()
    assert all(im.crop((x*16,y*24,x*16+16,y*24+24)).getbbox() for x in range(4) for y in range(4))
    assert set(im.getchannel('A').get_flattened_data())=={0,255}
    im.save(P/name)
    out[name]=im
(P/'manifest.json').write_text(json.dumps({n:{'sheet':[64,96],'frame':[16,24],'rows':['down','right','up','left'],'columns':['brace','bend','full reach','recover'],'ground_y_new_rows':22,'hat_points':[[7,4],[9,4],[7,4],[6,4]],'socket_points':[[7,18],[8,18],[7,18],[5,18]]} for n in out},indent=2))
font=lambda s,b=False: ImageFont.truetype(r'C:\Windows\Fonts\segoeui'+('b' if b else '')+'.ttf',s)
b=Image.new('RGB',(1160,508),'#30272f'); d=ImageDraw.Draw(b)
d.text((23,12),'THAUMATURGE / GOLEM WORK STUDY',font=font(16,True),fill='#d6a477')
d.text((23,32),'Bend, reach, recover',font=font(29,True),fill='#f3dfb9')
for k,(nm,im) in enumerate(out.items()):
    xx=26+k*280; yy=99
    d.text((xx,72),materials[k].title(),font=font(16,True),fill='#f1dbb6')
    for r in range(4):
        y=yy+r*99
        d.rectangle((xx,y,xx+258,y+95),fill=['#4c3942','#36484d'][r%2])
        a=im.crop((0,24*r,64,24*(r+1))).resize((256,96),Image.Resampling.NEAREST)
        b.paste(a,(xx,y),a)
b.save(P/'review-golem-4x.png')

