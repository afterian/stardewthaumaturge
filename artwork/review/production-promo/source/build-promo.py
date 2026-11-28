from PIL import Image, ImageDraw, ImageFont
from pathlib import Path
here=Path(__file__).resolve().parent.parent
# Native-resolution original illustration: each contour and highlight is placed on the 64 px lattice.
im=Image.new('RGBA',(64,64))
p=ImageDraw.Draw(im)
def poly(fill,*xy): p.polygon(xy,fill=fill)
def line(fill,*xy,width=1): p.line(xy,fill=fill,width=width)
ink='#292034';dusk='#303150';night='#22263d';gold='#a96443';brass='#c88f50';honey='#eeb86b';ivory='#ffeab0'
jade='#37695c';mint='#68b69b';light='#aee0bb';fire='#e3f4cc'
poly(ink,(31,1),(54,9),(60,20),(59,39),(54,49),(45,57),(31,63),(16,57),(7,49),(3,39),(3,20),(9,10))
poly(brass,(31,4),(52,12),(57,21),(56,39),(51,48),(44,54),(31,60),(18,54),(10,47),(6,38),(6,21),(11,13))
poly(dusk,(31,7),(50,14),(54,22),(53,39),(48,47),(41,52),(31,57),(20,52),(13,46),(9,38),(9,22),(13,15))
poly(night,(10,29),(54,29),(52,40),(47,48),(41,53),(31,57),(20,52),(13,46),(9,38))
line(gold,(7,30),(7,39),(12,47),(22,55),(31,59),(41,55),(51,47),(56,39),(56,29))
line(honey,(7,24),(7,21),(12,13),(30,5),(34,6))
line(honey,(46,11),(52,13),(56,20),(56,25))
line('#715354',(11,26),(12,21),(16,17),(25,13))
line('#715354',(39,51),(45,48),(50,41),(51,37))
# Shaped wand crossing behind the lens; aged wood, gilt ferrule and planar gemstone.
poly(ink,(18,54),(13,50),(40,17),(45,13),(51,15),(53,20),(49,25),(24,53))
poly('#83563f',(16,49),(41,20),(46,18),(47,23),(22,52),(19,53))
line('#bf8050',(18,50),(38,26),(44,21),width=2)
line(honey,(20,51),(23,47))
poly(gold,(37,24),(40,19),(46,20),(48,23),(43,29))
line(honey,(38,23),(42,27),(45,24))
poly(ink,(40,17),(42,12),(48,8),(53,10),(55,15),(53,20),(47,23),(43,22))
poly(jade,(42,17),(44,13),(49,10),(53,12),(54,15),(51,19),(46,21),(43,20))
poly(mint,(43,17),(48,12),(51,11),(53,13),(48,17),(44,20))
poly(light,(44,15),(48,12),(50,12),(47,16),(44,18))
line(fire,(48,12),(50,12))
# A coarse but faceted hand-built brass lens with reflected moon and a sea-green sweep.
poly(ink,(15,20),(22,16),(32,17),(39,21),(43,27),(44,34),(41,42),(35,47),(28,49),(20,47),(13,42),(10,35),(11,26))
poly(gold,(16,22),(22,18),(32,19),(38,23),(41,28),(42,34),(39,41),(34,45),(28,47),(20,45),(15,41),(12,34),(13,27))
poly(brass,(16,22),(22,18),(31,19),(37,22),(40,27),(38,35),(32,42),(20,44),(15,40),(12,33),(13,27))
poly(ink,(19,24),(24,21),(31,22),(36,25),(39,30),(38,37),(34,41),(28,43),(22,42),(17,38),(15,32),(16,27))
poly('#2d4d50',(20,25),(25,23),(31,24),(36,27),(37,31),(36,37),(33,40),(28,41),(23,40),(19,37),(17,32),(18,28))
poly('#3b7065',(18,29),(21,26),(25,25),(31,25),(33,26),(29,27),(25,29),(24,33),(25,36),(29,38),(33,36),(35,33),(36,33),(35,37),(32,39),(27,40),(22,39),(19,36))
line(mint,(19,32),(21,28),(24,27),(28,27))
line(light,(20,31),(21,29),(23,28))
line(mint,(35,32),(35,35),(32,38),(28,38),(25,36),(25,33),(28,31),(30,32))
line(light,(25,34),(26,32),(28,32))
p.point((33,30),fill=fire)
line(honey,(14,29),(16,25),(20,22),(24,20),(28,20))
line(ivory,(16,25),(18,23),(21,22))
line(brass,(28,46),(34,44),(37,42))
line(gold,(16,39),(20,43),(24,44))
# Small hand-set punctuation and chased crest points.
for x,y,c in [(31,10,honey),(12,16,brass),(53,24,brass),(49,39,honey),(35,51,brass),(14,45,brass),(28,54,brass),(46,31,mint)]:
 p.point((x,y),fill=c)
line(light,(48,27),(48,31));line(mint,(46,29),(50,29))
line(honey,(30,10),(31,9),(32,10),(31,11),(30,10))
im.save(here/'mod-icon.png')
src=Image.open(here/'source/banner-generation.png').convert('RGB')
# Keep moon and both feet; trim only blank overscan vertical margins.
w,h=src.size
crop_top=round(h*0.083)
bh=round(w/4)
crop=(0,crop_top,w,crop_top+bh)
banner=src.crop(crop).resize((480,120),Image.Resampling.LANCZOS)
# A clean typographic layer separate from the illustration, with screen-size hand-set spacing.
S=4
overlay=Image.new('RGBA',(480*S,120*S))
dr=ImageDraw.Draw(overlay)
fontdir=Path('C:/Windows/Fonts')
head=ImageFont.truetype(str(fontdir/'palab.ttf'),32*S)
small=ImageFont.truetype(str(fontdir/'palab.ttf'),11*S)
def label(text, y, f, fill, sw=1):
    dr.text((240*S,(y+2)*S),text,font=f,fill='#101325',anchor='mt',stroke_width=sw*S,stroke_fill='#101325')
    dr.text((240*S,y*S),text,font=f,fill=fill,anchor='mt',stroke_width=sw*S,stroke_fill='#22203a')
label('S T A R D E W',43,small,'#edbc78',1)
label('Thaumaturge',59,head,'#fff1bd',1)
for x1,x2 in [(188,230),(250,292)]:
    dr.line((x1*S,99*S,x2*S,99*S),fill=(194,137,86,184),width=S)
dr.polygon([(240*S,95*S),(244*S,99*S),(240*S,103*S),(236*S,99*S)],fill='#79c6aa')
dr.point((240*S,98*S),fill='#e5f2b7')
banner=banner.convert('RGBA')
banner.alpha_composite(overlay.resize((480,120),Image.Resampling.LANCZOS))
banner.convert('RGB').save(here/'nexus-banner.png')
board=Image.new('RGB',(1000,560),'#27263c'); board.paste(banner.resize((960,240),Image.Resampling.NEAREST).convert('RGB'),(20,20))
for x,size in [(20,256),(298,128),(470,64)]:
 r=im.resize((size,size),Image.Resampling.NEAREST)
 board.paste(r,(x,289),r)
dr=ImageDraw.Draw(board)
dr.text((560,294),'Lens & wand crest / 64 x 64 (4x, 2x, and 1x)',fill=ivory)
dr.text((560,325),'Nexus banner / 480 x 120 (2x above)',fill='#d9c0a1')
dr.text((560,352),'Review only. No game assets or distribution.',fill='#aa9bb7')
board.save(here/'Promo-Review.png')
for k,dim in [('mod-icon.png',(64,64)),('nexus-banner.png',(480,120))]:
 p=Image.open(here/k); assert p.size==dim; p.verify()

import hashlib,json
spec=[(76,'mod-icon.png',(64,64),'RGBA','native original'),(77,'nexus-banner.png',(480,120),'RGB','generated with custom typography')]
records=[]
for n,f,size,mode,method in spec:
    q=here/f
    with Image.open(q) as item:
        assert item.format=='PNG' and item.mode==mode and item.size==size
        if mode=='RGBA':
            alpha=item.getchannel('A').getextrema()
            assert alpha==(0,255) and len(item.getchannel('A').getcolors(maxcolors=256))==2
    records.append({'row':n,'file':f,'width':size[0],'height':size[1],'mode':mode,'method':method,'sha256':hashlib.sha256(q.read_bytes()).hexdigest()})
(here/'manifest.json').write_text(json.dumps({'status':'review only','direction':'Stillroom V02','assets':records},indent=2)+'\n',encoding='utf-8')

