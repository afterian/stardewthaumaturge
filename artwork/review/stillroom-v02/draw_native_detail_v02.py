from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
R=Path(__file__).resolve().parent
P={'a':'#382633','b':'#55343c','c':'#714338','d':'#9a5d40','e':'#bd7b4d','f':'#dea064','g':'#f0cb83',
 'n':'#334c52','o':'#48636a','p':'#617f7d','q':'#92aca0','r':'#bdcbbb','s':'#e3e8c6',
 'h':'#694c33','i':'#ad7c46','j':'#c79a5c','k':'#ecd08e','l':'#f8e4aa',
 't':'#535366','u':'#6a6d7d','v':'#94949b','w':'#bcb5af','G':'#758049','H':'#9ba655',
 'I':'#bfc36c','M':'#514329','E':'#6b4944','R':'#975856','W':'#f7edd0','z':'#64463d'}
E=[
 ('Air','BREEZE',('#a17a4b','#c79a56','#dfac61','#ffe2a0')),
 ('Water','DROP',('#335b78','#447e99','#65aac0','#c4e3dc')),
 ('Fire','FLAME',('#884751','#b75b50','#d67b5d','#ffc38b')),
 ('Earth','SPROUT',('#52634e','#677946','#859c5e','#d1d492')),
 ('Light','STAR',('#99784e','#cfb273','#f2e3bb','#fff8e8')),
 ('Shadow','CRESCENT',('#5d405e','#7d5479','#a375a0','#e8bfda'))]
LER=[[ "....x.", "xxx.x.", "...x..", "xxxx..", "......", ".xxx.." ],
     [ "..x...", ".xxx..", ".xxx..", "xxxxx.", "xxxxx.", ".xxx.." ],
     [ "..x...", "..xx..", "x.xx..", "xxxxx.", "xxxxx.", ".xxx.." ],
     [ "....x.", "x..xx.", "xxxxx.", ".xxx..", "..x...", "..x..." ],
     [ "..x...", "..x...", "xxxxx.", ".xxx..", "..x...", "..x..." ],
     [ ".xxx..", "xxx...", "xx....", "xx....", "xxxxx.", ".xxx.." ]]
def px(ar,p=None):
 h=len(ar); w=max(map(len,ar));img=Image.new('RGBA',(w,h));d=ImageDraw.Draw(img)
 palette=P if p is None else P|p
 for y,r in enumerate(ar):
  for x,v in enumerate(r):
   if v!='.': d.point((x,y),fill=palette[v])
 return img
def glyph(k,ink='#643c44'):
 return px(LER[k],{'x':ink})
def jar(k,level):
 body=px([
 '.....bbbbbb.....',
 '....befggfda....',
 '....bdedddca....',
 '....beijjica....',
 '.....aoopqa.....',
 '....apqppnpa....',
 '...aqrrpppnoa...',
 '..aqrsoppopnpa..',
 '.aprsopoooopnpa.',
 '.apqopoooooopna.',
 'apqopooooooooqna',
 'apqopooooooopona',
 'apopooooooopoona',
 'anopoooooooponpa',
 'anopoooooooponpa',
 'anopoooooooponpa',
 'anopooooooopona.',
 '.anpqqoopqopona.',
 '.bpqpppppponpa..',
 '..apqqpqpqpna...',
 '...aaaaaaaaa....'])
 a=Image.new('RGBA',(16,32));a.alpha_composite(body,(0,7));d=ImageDraw.Draw(a)
 if level:
  lo,mid,hi,gl=E[k][2];y=24-round(level*8)
  d.polygon([(2,y),(13,y),(13,24),(11,25),(4,25),(2,23)],fill=lo)
  d.polygon([(3,y+1),(12,y+1),(12,23),(10,24),(4,24),(3,23)],fill=mid)
  d.line((3,y,12,y),fill=hi)
  d.line((4,y,6,y),fill=gl);d.point((10,y),fill=gl)
  d.line((3,y+2,3,min(23,y+4)),fill=hi)
  d.point((5,24),fill=hi)
 d.line((1,17,1,20),fill='#b4c6ad');d.point((3,15),fill='#e2dac0')
 # Wrapped cord and parchment with notched lower corner, shaded only on the fold.
 d.line(((11,11),(12,13),(11,16),(11,18)),fill='#b58250')
 d.line(((11,13),(11,15)),fill='#eed299')
 d.polygon([(9,17),(13,18),(15,20),(14,26),(10,27),(8,25)],fill='#533740')
 d.polygon([(9,18),(13,19),(14,20),(13,25),(10,26),(9,25)],fill='#dfbf86')
 d.line(((9,19),(9,24),(10,25)),fill='#f4dca1')
 mark=glyph(k,'#704455')
 # 5×6 mark on tag, uncolored to prove symbols rather than palette.
 a.alpha_composite(mark,(9,20))
 return a
def dome():
 a=px([
 '................',
 '.......bb.......',
 '......bgea......',
 '......bida......',
 '.....agjida.....',
 '....aprrqpna....',
 '...aprsoppnpa...',
 '..aprspooooopa..',
 '.aprsponooonopa.',
 '.aprsponooonopa.',
 'apqpoonnnnnnoopa',
 'apqpoonnnnnnoopa',
 'apqpoonnnnnnoopa',
 'apqooonnnnnnoopa',
 'apqooonnnnnnoopa',
 'apoooonnnnnnoopa',
 'apoooonnnnnnoopa',
 'apoooonnnnnnoopa',
 'apoooonnnnnnoopa',
 'apoooonnnnnnoopa',
 'apooponnnnnnoppa',
 'apopoonnnnnooqpa',
 'appoooonnooooqpa',
 'aqqppoooooopqppa',
 'ajiiijijjiiijjia',
 'belkjjkiiijjilea',
 'bbzduvvuuvdzdbba',
 'bcduvtuuvuvddcba',
 'beduvvuuvutdcdaa',
 'bcdeedcdcdcddcba',
 '.abbbbbbbbbbbba.',
 '..aaaaaaaaaaaa..'])
 d=ImageDraw.Draw(a)
 d.line([(4,16),(4,14),(6,12),(10,12),(11,14),(10,17),(8,19),(6,18),(6,16),(8,14),(9,15)],fill='#679f9a',width=2)
 d.line([(4,16),(4,14),(6,12),(9,12),(11,14),(10,16),(8,18),(6,17),(6,16),(8,15)],fill='#b7ded0')
 d.point([(6,12),(9,20),(3,13),(12,17),(8,15)],fill='#eef2ce')
 return a
def altar():
 a=Image.new('RGBA',(32,32));d=ImageDraw.Draw(a)
 def p(k,*pts):d.polygon(pts,fill=P[k])
 def l(k,*pts):d.line(pts,fill=P[k])
 p('a',(1,13),(5,8),(25,8),(30,13),(30,24),(28,26),(28,29),(25,30),(23,27),(7,27),(6,30),(3,30),(3,26),(1,24))
 p('b',(2,17),(29,17),(29,24),(27,25),(27,28),(25,28),(24,25),(7,25),(5,28),(4,29),(4,25),(2,24))
 p('d',(3,19),(28,18),(28,23),(26,24),(5,24),(3,23))
 l('e',(3,19),(8,20),(24,20),(28,19));l('c',(5,23),(13,23),(15,24),(25,24))
 p('c',(11,21),(20,21),(22,22),(20,24),(11,24),(9,23))
 l('e',(11,22),(14,22),(15,23),(18,22),(20,22));d.point((16,23),fill=P['g'])
 p('t',(2,13),(6,9),(25,9),(29,13),(29,16),(26,18),(6,18),(2,16))
 p('v',(3,13),(7,9),(24,9),(28,12),(28,14),(24,16),(7,16),(3,14))
 l('w',(4,12),(7,9),(13,9));l('w',(22,10),(24,10),(26,12))
 l('u',(3,15),(7,17),(23,17),(28,15));l('u',(10,11),(12,12),(16,11),(19,12))
 d.ellipse((9,10,22,15),outline='#decc9f');d.point([(16,9),(8,13),(23,13),(16,16)],fill='#f6e8be')
 l('g',(5,17),(7,18),(11,18));l('j',(24,18),(27,17))
 return a
def golem():
 return px([
 '................',
 '......GH........',
 '.....GH.I.......',
 '...ahhhhha......',
 '..ahijkjjha.....',
 '.ahkjjjijja.....',
 '.aijddddija.....',
 '..acbbbbda......',
 '.aaaGHIIaa.a....',
 'abdiHIIIIdbba...',
 'adciIGGIIidca...',
 'abbibbbibadaa...',
 '.acdjijkjdbaa...',
 '.adijjjijca.....',
 '..abcedcda......',
 '...abcbaa.......',
 '...ab.ab........',
 '..adb.abca......',
 '..adc.abda......',
 '..aec.abeca.....',
 '.abeda.bedca....',
 '.aceda.bedca....',
 '.abbba.bbbba....',
 '..aaa..aaaa.....'])
from PIL import ImageOps
NEAR=Image.Resampling.NEAREST
def put(o,img,x,y,s):
 im=img.resize((img.width*s,img.height*s),NEAR);o.paste(im,(x,y),im)
def font(s,b=False):
 return ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),s)
im=Image.new('RGB',(1260,760),'#2f262e');d=ImageDraw.Draw(im)
def t(x,y,s,z=22,b=False,col='#e9d5b3',anchor=None):
 d.text((x,y),s,fill=col,font=font(z,b),anchor=anchor)
t(30,19,'STARDEW THAUMATURGE    /    NATIVE PIXEL STUDY 02',17,True,'#dca97f')
t(26,43,'It needs to belong on the shelf.',50,True,'#f5e1bf')
t(30,110,'Exact sprite canvases • 4× nearest-neighbor on the working row • concepts only',19,False,'#d1b7a2')
d.rounded_rectangle((28,156,1231,394),11,fill='#4b3a42',outline='#745648')
d.rectangle((55,309,1204,322),fill='#5c3339')
d.rectangle((56,307,1203,313),fill='#a8694b')
d.line((60,307,1199,307),fill='#ce9661',width=2)
for i,(name,sym,_) in enumerate(E):
 x=115+i*166
 put(im,jar(i,1),x-32,202,4);put(im,glyph(i,'#e7bc91'),x-12,333,4)
 t(x,363,name,16,True,anchor='mt')
put(im,dome(),1071,182,4);t(1103,361,'Captured wellspring',16,True,anchor='mt')
for i,(label,frames) in enumerate([('Read the fill',[jar(1,j) for j in (0,.5,1)]),('Slab & carved apron',[altar()]),('Junimo in the cockpit',[golem()])]):
 x=28+i*408
 d.rounded_rectangle((x,414,x+386,701),10,fill='#493840',outline='#75594e')
 t(x+16,428,label,21,True)
 samples=len(frames);w=frames[0].width;s=5 if i==2 else 4
 for j,img0 in enumerate(frames):
  at=x+193+(j-(samples-1)/2)*96
  put(im,img0,int(at-w*s/2),475,s)
  if i==0:t(at,612,['Empty','Half','Full'][j],15,True,anchor='mt')
  if i==1:t(at,629,'32 × 32',15,True,anchor='mt')
  if i==2:t(at,615,'16 × 24',15,True,anchor='mt')
 wording=['Cork, two-step glass, folded paper tag.','Cut-stone top; warm wood underneath.','Leaf, eyes, and two weight-bearing feet.'][i]
 t(x+16,667,wording,15,False,'#cbb299')
t(29,723,'Original sprites. Gameplay detail is carried by shaped value clusters, not by blur or an oversized texture.',16,False,'#d1b7a2')
p=R/'Stardew-Thaumaturge-Native-Detail-V02.png';im.save(p,optimize=True)
with Image.open(p) as f:f.verify()

