from pathlib import Path
from PIL import Image,ImageDraw
import io,struct
p=Path('E:/Projects/stardewthaumaturge/artwork/review/junimo-forklift-v01')
def read(name):
    f=io.BytesIO((p/(name+'.texture-local')).read_bytes())
    def v():
        z=0
        for n in range(0,35,7):
            a=f.read(1)[0];z|=(a&127)<<n
            if a<128:return z
    for _ in range(v()):
        print(f.read(v())); f.read(4)
    for _ in range(2):print('meta',v())
    fmt,w,h,num,size=struct.unpack('<5I',f.read(20))
    print(name,fmt,w,h,num,size)
    assert fmt==0 and size==4*w*h
    return Image.frombytes('RGBA',(w,h),f.read(size))

from PIL import ImageFont, ImageChops
import hashlib
src=read('Junimo')
orig=[src.crop((0,y*16,16,y*16+16)) for y in (0,2,4)]
raw_farmer=read('farmer_base').crop((0,0,16,32))
# Use vanilla frame geometry. The color overlay is a concept tint, not a redraw.
def tint(img,rgb):
    col=ImageChops.multiply(img.convert('RGB'),Image.new('RGB',img.size,rgb))
    col.putalpha(img.getchannel('A'))
    return col
j=[tint(x,(154,224,113)) for x in orig]
pal=dict(o='#38282c',s='#554047',t='#6e4940',m='#ac6338',a='#d98949',h='#efb56b',b='#ffe0a2',k='#263039',d='#414c55',c='#69747a',l='#a3a6a1',p='#e1ccb1',g='#918160',f='#79675d',e='#5a4e58',i='#fff2bc',n='#513044')
def make(view):
    sheet=Image.new('RGBA',(24,24)); dr=ImageDraw.Draw(sheet)
    def poly(s,*p):dr.polygon(p,fill=pal[s])
    def line(s,*p):dr.line(p,fill=pal[s])
    def rect(s,*p):dr.rectangle(p,fill=pal[s])
    def pix(s,*p):dr.point(p,fill=pal[s])
    def driver(x,y):sheet.alpha_composite(j[view],(x,y))
    if view==1:
        # Side. Seat, counterweight and wheels behind driver; mast and carriage ahead.
        poly('o',(0,15),(2,12),(6,12),(7,10),(10,10),(11,14),(15,14),(17,16),(17,20),(15,21),(3,21),(0,19))
        poly('m',(1,15),(3,13),(6,13),(7,15),(14,15),(16,17),(16,19),(2,19),(1,18))
        line('h',(2,15),(4,14),(6,14));line('a',(1,17),(7,17),(8,16),(14,16))
        rect('s',7,10,8,14);pix('h',(7,10))
        poly('o',(2,18),(5,17),(8,18),(9,20),(8,22),(7,23),(3,23),(1,22),(1,20))
        poly('d',(2,20),(3,18),(6,18),(8,20),(7,22),(3,22))
        poly('c',(3,20),(4,19),(6,19),(7,20),(6,21),(4,21))
        pix('b',(5,20));pix('s',(2,22))
        poly('o',(12,19),(15,18),(17,20),(17,22),(16,23),(13,23),(12,22))
        poly('d',(13,20),(15,19),(16,20),(16,22),(13,22));pix('h',(15,21));pix('c',(14,20))
        driver(5,2)
        # Nose stays fully readable. Keep steering tiller and wheel guard under the face.
        line('o',(13,16),(14,12),(15,11));line('d',(14,11),(16,11));pix('b',(15,11))
        line('h',(9,15),(12,15));line('t',(10,17),(13,17))
        pix('h',(2,16));pix('i',(2,15))
        # Twin vertical highlights and a separate, stepped L fork.
        rect('o',17,6,19,20);rect('d',17,7,18,19);line('l',(17,7),(17,17));line('s',(19,8),(19,16))
        rect('o',16,16,20,18);line('c',(16,16),(19,16));pix('b',(18,17))
        poly('o',(19,16),(21,16),(21,18),(23,18),(23,20),(19,20))
        line('l',(20,17),(20,19),(23,19));pix('c',(21,19))
        poly('o',(17,18),(20,18),(20,21),(23,21),(23,22),(22,23),(17,23))
        line('p',(18,19),(18,22),(22,22));line('c',(19,20),(19,21),(23,21))
    elif view==0:
        poly('o',(5,13),(7,11),(16,11),(18,13),(19,17),(18,21),(15,22),(7,22),(4,20),(4,16))
        poly('a',(5,15),(7,13),(16,13),(18,15),(17,19),(6,19))
        line('h',(6,15),(8,14),(15,14),(17,15))
        for x in (4,16):
            rect('o',x,17,x+3,22);rect('d',x+1,18,x+2,21);pix('c',(x+1,19))
        driver(4,1)
        line('s',(7,14),(9,15),(14,15),(16,14))
        # Open cab: keep rails low and to the sides.
        for x in (6,16):
            line('o',(x,10),(x,19));line('c',(x+1,10),(x+1,18));pix('l',(x+1,10))
        rect('o',6,18,17,20);line('l',(7,18),(16,18));line('d',(7,19),(16,19));pix('b',(11,19),(12,19))
        for x in (7,14):
            poly('o',(x,19),(x+2,19),(x+2,22),(x+1,23),(x-1,23),(x-1,22))
            line('p',(x,20),(x+1,20),(x+1,22),(x-1,22));pix('c',(x,21))
        pix('i',(5,16),(18,16));pix('m',(5,15),(18,15))
    else:
        poly('o',(4,13),(7,11),(16,11),(19,13),(20,18),(18,22),(5,22),(3,18))
        poly('m',(5,14),(8,12),(16,12),(18,14),(19,18),(17,21),(6,21),(4,18))
        for x in (4,16):
            line('o',(x+2,9),(x+2,16));pix('l',(x+2,9));rect('o',x,17,x+3,23);rect('d',x+1,18,x+2,22);pix('c',(x+1,19))
        driver(4,1)
        poly('o',(6,14),(9,13),(14,13),(17,14),(17,20),(15,22),(8,22),(6,20))
        poly('a',(7,15),(9,14),(14,14),(16,15),(16,19),(15,21),(8,21),(7,19))
        line('h',(8,15),(15,15));line('m',(8,20),(15,20));line('t',(10,17),(13,17));line('m',(10,18),(13,18));pix('b',(8,17),(15,17))
    return sheet
native=[make(i) for i in range(3)]
# Pixel-locked static proof. No procedural animation, no runtime asset edits.
nt=Image.new('RGBA',(24*3,24))
for i,t in enumerate(native):nt.alpha_composite(t,(24*i,0))
nt.save(p/'forklift-fit-study.local.png')
bg='#1e2424'; card='#303a32'; trim='#405047'; text='#f3e4bd'; dim='#bcc6ad'; warm='#eab176'; mint='#c2dc9f'
art=Image.new('RGB',(906,897),bg);d=ImageDraw.Draw(art)
fontpath=Path('C:/Windows/Fonts')
def font(sz,b=False):return ImageFont.truetype(str(fontpath/('segoeuib.ttf' if b else 'segoeui.ttf')),sz)
def tx(x,y,s,sz=21,c=text,b=False):d.text((x,y),s,font=font(sz,b),fill=c)
def box(x,y,w,h):d.rounded_rectangle((x,y,x+w,y+h),radius=15,fill=card,outline=trim,width=1)
def draw(im,x,y,k=1):
    if k!=1:im=im.resize((im.width*k,im.height*k),Image.Resampling.NEAREST)
    art.paste(im,(x,y),im)
tx(28,17,'STARDEW THAUMATURGE     /     GOLEM REDESIGN 01',14,mint,True)
tx(26,40,'Junimo in a forklift',49,text,True)
tx(29,110,'A tiny open-cab loader, with the actual game sprite in the driver’s seat.',22,dim)
for i,(lab,name) in enumerate([('A','FRONT'),('B','SIDE'),('C','REAR')]):
    x=28+i*285;box(x,158,278,270)
    tx(x+15,170,lab,16,warm,True);tx(x+42,170,name,17,mint,True)
    d.line((x+18,405,x+260,405),fill=trim)
    draw(native[i],x+43,213,8)
tx(31,445,'Scale check',27,text,True)
tx(32,482,'Actual farmer and Junimo from the installed game. Same baseline, no resizing between subjects.',17,dim)
box(28,519,563,241);box(606,519,272,241)
tx(47,530,'4× GAME ZOOM',16,mint,True)
tx(628,530,'1× NATIVE PIXELS',16,mint,True)
for x,im,name in [(81,raw_farmer,'Farmer base'),(205,orig[0],'Vanilla Junimo'),(331,native[1],'Forklift'),(461,native[0],'Front')]:
    bb=im.getchannel('A').getbbox(); h=im.height
    draw(im,x,690-(h if im in native else bb[3])*4,4);tx(x-6,703,name,15,dim)
d.line((47,690,572,690),fill=trim)
tx(630,558,'This is the same artwork,',17,dim);tx(630,582,'shown pixel for pixel.',17,dim)
for x,im in [(652,raw_farmer),(720,orig[0]),(785,native[1])]:
    bb=im.getchannel('A').getbbox();draw(im,x,674-(im.height if im in native else bb[3]),1)
d.line((628,675,858,675),fill=trim)
tx(628,693,'24 × 24 concept cell',17,warm,True)
tx(628,718,'Current golem: 16 × 24',16,dim)
box(28,775,850,93)
tx(47,790,'Design call',17,warm,True)
tx(47,818,'Keep the face and leaf exposed. Two low tires, a visible mast, and forks out front.',18,text)
tx(47,842,'The fork tips use a wider art cell; this does not propose a wider collision footprint.',16,dim)
out=p/'Junimo-Forklift-Design-Sheet-V01.png'
art.save(out);print(out,hashlib.sha256(out.read_bytes()).hexdigest(),[x.getbbox() for x in orig])

