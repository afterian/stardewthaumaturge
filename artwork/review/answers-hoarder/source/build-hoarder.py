from PIL import Image,ImageDraw
import hashlib,json
from pathlib import Path
here=Path(__file__).parent.parent
walk=Image.open(here/'source/approved-walk.png').convert('RGBA')
pal=dict(zip('123456789ab',['#3f2d3f','#e8c580','#bb7845','#dba259','#965537','#a38ba2','#5f527a','#c69a85','#b4836a','#4a3e5d','#756683']))
pal.update({'c':'#edd4a1','d':'#d7af97'})
# The shoulders and elbows move, feet remain planted. Positions 7,28 and 10,28 are the foot contacts.
still=(
'........111.....','....111123111...','...1233433431...','..11433345311...',
'..15311111431...','..131116714311..','..151118915341..','..131118815391..',
'..1a7119817341..',' .1a7b11177431..'.replace(' ','.'),'..177b116177431.','..17b11a117b341.',
'..11b1aa1a1b31..','...11aa11a511...','...1771717116...','...1b777714677..',
'..11ba777b1171..','..17ba7a7711....','..17ba7a7711....','..1a7b7b7171....','..1111111171....')
base=['.'*16]*3+list(still)+['.....1a1.1a1....','.....131.131....','.....141.141....','.....141.141....','.....111.111....']+['.'*16]*3
poses=[
{},
{12:'..1a7b11177431..',13:'..177b116177431.',14:'..17b7aa117b341.',15:'..11b1aa1a1b31..',16:'...177a11a511...',17:'...1b71717116...'},
{11:'..1a7119817341..',12:'..1a7b11177341..',13:'...17711617b431.',14:'...1b1a7117b431.',15:'...1771d1ab431..',16:'...1b77d1a531...',17:'...1771d17111...',18:'...1b77777a631..',19:'..11ba777b1131..'},
{11:'..1a7119817341..',12:'..1a7b11177431..',13:'...177116177431.',14:'...1b1a8117b431.',15:'...17cd81ab431..',16:'...1b7d91a531...',17:'...1771a171616..',18:'...1b777714677..',19:'..11ba777b1171..'}]
sprite=Image.new('RGBA',(64,160))
sprite.paste(walk,(0,0))
for i,edits in enumerate(poses):
    pix=sprite.load()
    for y,default in enumerate(base):
        row=edits.get(y,default)
        assert len(row)==16,(i,y,row)
        for x,v in enumerate(row):
            if v!='.':
                from PIL import ImageColor
                pix[16*i+x,128+y]=ImageColor.getrgb(pal[v])+(255,)
assert sprite.crop((0,0,64,128)).tobytes()==walk.tobytes()
assert len({sprite.crop((i*16,128,i*16+16,160)).tobytes() for i in range(4)})==4
assert all(sprite.getpixel((i*16+7,156))[3]==255 for i in range(4))
sprite.save(here/'hoarder.png')

def make_face(pleased):
    im=Image.new('RGBA',(64,64))
    a=ImageDraw.Draw(im)
    def P(color,*v): a.polygon(v,fill=color)
    def L(color,*v,width=1): a.line(v,fill=color,width=width)
    ink='#3f2d3f'; soft='#57405a'; deep='#4c405e'; ash='#60527a'; lit='#796585'; silk='#977da0'; edge='#af8ca6'
    copper='#965537';caramel='#bb7845'; wheat='#dba259'; gold='#e8c580'; fiber='#f3d39b'
    skinShade='#9d685d'; skin='#ba866e'; petal='#d6a68a'; nose='#e7b99b'
    # Giant wicker pack behind shoulder, seen from the same three-quarter direction as walk frames.
    P(ink,(17,49),(14,34),(15,14),(23,7),(39,4),(47,7),(55,13),(58,21),(56,40),(52,54),(37,61),(26,60))
    P(copper,(18,31),(18,15),(25,9),(39,6),(47,8),(54,15),(56,24),(52,46),(47,56),(38,58),(27,57))
    P(caramel,(20,15),(29,10),(40,7),(48,10),(54,16),(55,23),(51,40),(46,49),(33,54),(25,48))
    P(wheat,(22,14),(30,9),(43,8),(48,11),(54,16),(54,21),(48,18),(39,17),(34,20),(27,24),(21,23))
    L(gold,(20,16),(25,12),(33,9),(40,8),(43,9),width=2)
    L(gold,(45,10),(51,14),(54,19))
    L(fiber,(24,12),(31,10),(34,10))
    P(caramel,(48,15),(52,17),(55,22),(54,32),(53,39),(49,45),(47,45),(49,36))
    L(wheat,(50,21),(52,25),(51,32),(50,37),width=2)
    for x,y in [(24,15),(28,14),(32,13),(37,11),(43,11),(48,13),(51,16),(52,22),(51,28),(50,33),(49,38),(47,43),(45,48)]:
        L(gold,(x,y),(x+1,y),(x+2,y+1))
        a.point((x+1,y+2),fill=copper)
    # Tailored hood, high collar, cloak and cinched bronze strap.
    P(ink,(8,49),(10,39),(13,35),(13,25),(16,19),(21,15),(28,13),(37,15),(43,20),(46,27),(45,39),(49,44),(51,53),(51,63),(5,63),(5,55))
    P(deep,(8,53),(14,43),(21,39),(28,37),(40,38),(47,45),(49,52),(49,63),(7,63))
    P(ash,(8,52),(15,44),(23,42),(26,45),(23,53),(23,63),(7,63))
    P(lit,(9,52),(16,46),(21,45),(16,52),(13,53),(10,60),(8,60))
    P(soft,(29,52),(43,46),(48,52),(49,63),(31,63))
    P(ash,(31,54),(44,50),(47,55),(48,63),(33,63))
    P(soft,(13,34),(14,25),(17,20),(23,16),(29,15),(37,17),(42,21),(45,28),(44,37),(43,41),(37,46),(29,44),(26,38),(21,43),(15,43),(12,39))
    P(ash,(15,33),(16,25),(19,20),(24,17),(29,16),(34,16),(41,21),(43,27),(42,36),(38,42),(34,43),(30,38),(25,36),(23,40),(17,42),(14,39))
    P(lit,(16,27),(18,23),(23,19),(28,18),(32,17),(37,20),(35,21),(29,20),(25,21),(20,26),(19,31),(16,34))
    L(silk,(17,26),(21,22),(26,19),(30,19))
    L(edge,(19,25),(21,23),(23,22))
    P(ink,(23,27),(27,23),(34,22),(39,25),(40,30),(41,34),(40,39),(36,42),(31,40),(31,36),(27,35),(25,31))
    P(skinShade,(30,28),(35,24),(38,26),(39,30),(39,33),(42,36),(40,39),(37,39),(36,41),(32,39),(32,35))
    P(skin,(34,27),(37,26),(38,29),(37,32),(40,35),(40,37),(37,38),(36,40),(33,38),(33,34))
    P(petal,(36,27),(37,27),(37,30),(38,33),(40,35),(39,36),(37,36),(36,34))
    L(nose,(37,33),(38,34),(39,35))
    P(skinShade,(32,34),(33,33),(35,33),(35,35),(33,35))
    if pleased:
        L(ink,(33,30),(34,29),(35,29),(36,30))
        L(ink,(35,38),(36,39),(38,38))
        a.point((34,36),fill='#d89b8d')
    else:
        L(ink,(34,29),(35,30),(35,31))
        L(ink,(35,38),(37,38))
    P(ash,(18,39),(23,36),(26,35),(30,37),(31,42),(34,44),(32,52),(26,49),(22,46),(18,45),(15,44))
    P(lit,(17,40),(24,37),(27,37),(29,39),(29,42),(26,43),(22,41),(18,43),(15,43))
    L(silk,(17,40),(23,38),(26,38))
    P(deep,(28,44),(33,43),(39,43),(44,39),(45,43),(40,48),(35,49),(31,50))
    P(copper,(41,46),(44,43),(47,46),(44,53),(42,63),(37,63),(39,54))
    L(wheat,(44,45),(43,50),(41,55),(40,62),width=2)
    P(ink,(36,53),(42,52),(45,55),(43,61),(36,61),(34,57))
    P(caramel,(36,54),(41,53),(43,55),(42,59),(36,59),(35,57))
    L(gold,(36,55),(38,54),(41,54))
    P(ink,(37,56),(41,56),(41,58),(37,58))
    L(silk,(22,51),(25,49),(27,50))
    L(lit,(22,57),(24,55),(25,55))
    if pleased:
        L(gold,(55,15),(55,21));L(gold,(52,18),(58,18));a.point((55,18),fill=fiber)
    return im

portrait=Image.new('RGBA',(128,64))
portrait.paste(make_face(False),(0,0));portrait.paste(make_face(True),(64,0))
portrait.save(here/'hoarder-portrait.png')
review=Image.new('RGB',(820,650),'#28263c')
def tile(img,x,y,scale):
    i=img.resize((img.width*scale,img.height*scale),Image.Resampling.NEAREST)
    review.paste(i,(x,y),i)
tile(sprite,20,30,3);tile(portrait,232,45,4);tile(portrait,232,350,1)
a=ImageDraw.Draw(review)
a.text((20,10),'HOARDER / Walk + wait',fill='#e8c580')
a.text((232,20),'SHOP / neutral and pleased',fill='#e8c580')
a.text((232,430),'Waiting: settle, breathe, reach, rummage',fill='#e8c580')
tile(sprite.crop((0,128,64,160)),232,453,5)
review.save(here/'Hoarder-Review.png')
targets={ 'hoarder.png':(64,160),'hoarder-portrait.png':(128,64)}
records=[]
for name,size in targets.items():
    f=here/name
    with Image.open(f) as check:
        assert check.mode=='RGBA' and check.size==size
        assert set(check.getchannel('A').get_flattened_data())=={0,255}
    with Image.open(f) as check: check.verify()
    records.append({'file':name,'size':list(size),'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
(here/'manifest.json').write_text(json.dumps({'rows':[72,79],'review_only':True,'anchor':[7,28],'walk_preserved':True,'portraits':['neutral','pleased'],'assets':records},indent=2)+'\n')


