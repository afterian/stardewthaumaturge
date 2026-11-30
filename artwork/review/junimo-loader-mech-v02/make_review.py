from PIL import Image
from pathlib import Path
import base64
p3=Path('E:/Projects/stardewthaumaturge/artwork/review/junimo-loader-mech-v02')
b=base64.b64decode(''.join((p3/f'source-{i}.b64').read_text().strip() for i in range(15)))
rawsample=Image.new('RGB',(160,110))
rawsample.putdata([tuple(b[k+1:k+4]) for k in range(0,len(b),4) for j in range(b[k])])
rawsample.save(p3/'loader-chassis-imagegen.png')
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

from PIL import ImageFont, ImageChops, ImageFilter
p2=p.parent/'junimo-loader-mech-v02'
src=read('Junimo').crop((0,0,16,16))
farmer=read('farmer_base').crop((0,0,16,32))
def tint(im):
    c=ImageChops.multiply(im.convert('RGB'),Image.new('RGB',im.size,(154,224,113)))
    c.putalpha(im.getchannel('A'));return c
j=tint(src)
raw=Image.open(p2/'loader-chassis-imagegen.png').convert('RGBA')
def remove_key(im):
    ary=[]
    for r,g,b,a in im.getdata():
        # Pure key and close matches. No greys removed.
        if min(r,b)>105 and min(r,b)-g>52 and abs(r-b)<135:
            ary.append((0,0,0,0))
        else:ary.append((r,g,b,a))
    im.putdata(ary)
    return im
cut=remove_key(raw)
bb=cut.getchannel('A').getbbox()
assert bb and bb!=(0,0,*raw.size), (bb,raw.size)
cut=cut.crop(bb)
w=34; h=round(cut.height*w/cut.width)
if h>26:
    h=26;w=round(cut.width*h/cut.height)
a=cut.resize((w,h),Image.Resampling.BOX)
native=Image.new('RGBA',(36,42))
filtered=[]
pal=Image.new('P',(1,1))
colors=['#2e272c','#463c3b','#4e4c4e','#686569','#777575','#8b8b83','#aba99c','#c8c5b0','#e2d9bd','#61483c','#80624b','#9a7954','#ca9a5d','#e2ba79','#555b50','#69745c']
from PIL import ImageColor
rgb=sum((list(ImageColor.getrgb(c)) for c in colors),[])
pal.putpalette(rgb+rgb[-3:]*(256-len(colors)))
indexed=a.convert('RGB').quantize(palette=pal,dither=Image.Dither.NONE).convert('RGB')
indexed.putalpha(a.getchannel('A').point(lambda v: 255 if v>=135 else 0))
native.alpha_composite(indexed,((36-w)//2,42-h))
# Exact game-lit pixels, no resampling and no chassis pixels drawn over the rider.
platform_y=42-h+1
for cy in range(max(0,42-h),min(42,42-h+6)):
    if sum(native.getpixel((x,cy))[3]>0 for x in range(14,22))>=6:
        platform_y=cy
        break
off=(10,platform_y-16)
assert off[1]>=0
# Emphasize the front lip of the seat as a separate color break below the rider.
seat=ImageDraw.Draw(native)
seat.line((12,platform_y,23,platform_y),fill='#e6b669')
seat.line((12,platform_y+1,23,platform_y+1),fill='#a87341')
seat.point((12,platform_y+1),fill='#ffe0a2')
seat.point((23,platform_y+1),fill='#ffe0a2')
native.alpha_composite(j,off)
for sy in range(16):
    for sx in range(16):
        if j.getpixel((sx,sy))[3]==255:
            assert native.getpixel((sx+off[0],sy+off[1]))==j.getpixel((sx,sy))
native.save(p2/'Junimo-Ride-On-Mech.local.png')
indexed.save(p2/'Loader-Chassis-Native.png')
art=Image.new('RGB',(862,700),'#202524')
d=ImageDraw.Draw(art)
def tx(x,y,s,sz=20,c='#efeadb',bold=False):
    f=ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if bold else 'segoeui.ttf'),sz)
    d.text((x,y),s,font=f,fill=c)
def box(x,y,w,h):d.rounded_rectangle((x,y,x+w,y+h),radius=15,fill='#2d382e',outline='#435247')
def show(im,x,y,k=1):
    if k!=1:im=im.resize((im.width*k,im.height*k),Image.Resampling.NEAREST)
    art.paste(im,(x,y),im)
tx(27,19,'STARDEW THAUMATURGE   /   DESIGN STUDY 02',15,'#c1d5a7',True)
tx(25,42,'Junimo loader mech',49,bold=True)
tx(28,113,'A walking cargo lifter. The Junimo rides on top, not inside.',22,'#c3cbb9')
box(28,158,450,424);box(495,158,339,424)
tx(46,173,'FRONT DESIGN',16,'#c1d5a7',True)
d.line((50,549,454,549),fill='#526050')
show(native,73,549-42*10,10)
tx(513,173,'4× GAME ZOOM',16,'#c1d5a7',True)
d.line((509,377,817,377),fill='#526050')
for x,im in [(536,farmer),(600,src),(666,native)]:
    b=im.getbbox();show(im,x,376-b[3]*4,4)
tx(521,389,'Farmer',15,'#c3cbb9');tx(585,389,'Junimo',15,'#c3cbb9');tx(722,389,'Mech',15,'#c3cbb9')
d.line((513,426,817,426),fill='#435247')
tx(513,443,'1× NATIVE PIXELS',16,'#c1d5a7',True)
for x,im in [(542,farmer),(632,src),(733,native)]:
    show(im,x,537-im.getbbox()[3],1)
d.line((513,538,816,538),fill='#526050')
tx(513,550,'Same native scale across all three.',15,'#c3cbb9')
tx(29,613,'Piston arms  /  cargo claws  /  wide-set boots',23,'#efd5ab',True)
tx(29,652,'Driver: actual game sprite, tinted green, with no cockpit or head swap.',17,'#c3cbb9')
out=p2/'Junimo-Loader-Mech-Design-V02.png'
art.save(out);print((w,h),off,native.getbbox(),out)


