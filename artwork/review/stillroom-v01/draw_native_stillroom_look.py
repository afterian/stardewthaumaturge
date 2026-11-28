from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import random, math
R=Path(__file__).resolve().parent
N=Image.Resampling.NEAREST
P={'ink':'#3a2b32','dark':'#53343d','wal':'#85513e','walHi':'#c78853','walMid':'#a86a46','wall':'#684a50',
'flr':'#bb8058','brass':'#b3844e','gold':'#e5bb74','paper':'#f4dfaa','glass':'#6f938a','g-hi':'#d4e9ce',
'stone':'#5c6673','stoMid':'#87928c','stoHi':'#b2bba2','leaf':'#69805a','new':'#a6ac67'}
ESS=[('Air','breeze','#d9ad62','#f2cd7e','#fff1ba'),('Water','drop','#397c91','#6aafc5','#b7e7e6'),
('Fire','flame','#a85049','#d47056','#f7a574'),('Earth','sprout','#516a4c','#86a26b','#c9d693'),
('Light','star','#c6a376','#f4df9e','#fff9e2'),('Shadow','crescent','#60476e','#9573a0','#d8acd6')]
def c(x):return P.get(x,x)
def canvas(w,h):return Image.new('RGBA',(w,h))
def poly(d,k,*pts):d.polygon(pts,fill=c(k))
def line(d,k,*pts,w=1):d.line(pts,fill=c(k),width=w)
def glyph(d,k,x,y,ink='dark'):
 def p(*ps):poly(d,ink,*[(x+a,y+b) for a,b in ps])
 def l(*ps):line(d,ink,*[(x+a,y+b) for a,b in ps])
 if k==0:
  l((0,1),(3,1),(4,0)); l((0,3),(4,3),(5,2));l((1,5),(3,5))
 if k==1: p((2,0),(4,3),(4,4),(3,5),(1,5),(0,4),(0,3))
 if k==2: p((0,5),(0,3),(1,2),(1,3),(3,0),(3,2),(5,4),(4,5))
 if k==3: l((2,5),(2,2));p((0,1),(2,2),(2,4),(0,3));p((3,2),(5,0),(5,2),(3,4))
 if k==4: p((2,0),(3,2),(5,2),(3,3),(2,5),(1,3),(0,2),(1,2))
 if k==5: p((1,0),(3,0),(2,2),(2,3),(4,4),(5,3),(4,5),(1,5),(0,4),(0,1))
def jars(k=1,fill=1.0):
 a=canvas(16,32);d=ImageDraw.Draw(a)
 poly(d,'ink',(4,11),(11,11),(11,14),(14,17),(15,20),(15,27),(13,30),(2,30),(0,27),(0,20),(2,16),(4,14))
 poly(d,'glass',(4,14),(11,14),(13,18),(14,20),(14,26),(12,29),(3,29),(1,26),(1,20),(3,17))
 d.rounded_rectangle((2,18,13,27),2,fill='#69867f')
 if fill:
  y=27-round(fill*8);dark,mid,hi=ESS[k][2:]
  poly(d,dark,(2,y),(13,y),(13,26),(11,28),(4,28),(2,26))
  poly(d,mid,(3,y+1),(12,y+1),(12,25),(10,27),(4,27),(3,25))
  line(d,hi,(3,y),(12,y))
 line(d,'g-hi',(2,20),(2,23));d.point((3,18),fill=c('g-hi'))
 d.rectangle((3,10,12,13),fill=c('ink'));d.rectangle((4,10,11,12),fill=c('brass'))
 line(d,'gold',(4,10),(10,10))
 d.rectangle((8,22,14,29),fill=c('dark'));d.rectangle((9,22,14,28),fill=c('paper'))
 glyph(d,k,9,23);d.point((10,21),fill=c('gold'))
 return a
def spring(k=1):
 a=canvas(32,32);d=ImageDraw.Draw(a);dark,mid,hi=ESS[k][2:]
 d.arc((5,5,26,25),37,322,fill=dark,width=3);d.arc((5,5,26,25),51,303,fill=mid,width=2)
 d.arc((10,8,21,20),113,435,fill=hi,width=1)
 d.arc((11,10,20,18),14,248,fill=mid,width=2)
 d.point([(6,26),(25,5),(28,17)],fill=hi)
 line(d,hi,(24,25),(26,25));line(d,hi,(25,24),(25,26))
 return a
def bell():
 a=canvas(16,32);d=ImageDraw.Draw(a)
 poly(d,'ink',(6,2),(9,2),(10,5),(12,6),(14,8),(15,12),(15,27),(0,27),(0,12),(1,9),(3,6),(5,5))
 poly(d,'glass',(5,6),(10,6),(13,9),(14,12),(14,26),(1,26),(1,12),(3,8))
 poly(d,'#374d53',(5,8),(10,8),(12,10),(13,13),(13,24),(2,24),(2,13),(4,9))
 a.alpha_composite(spring(1).resize((14,14),N),(1,10));d=ImageDraw.Draw(a)
 line(d,'g-hi',(3,13),(2,16),(2,20))
 d.rectangle((6,2,10,4),fill=c('brass'));line(d,'gold',(7,2),(9,2))
 poly(d,'ink',(0,25),(15,25),(15,29),(12,31),(2,31),(0,30))
 d.rectangle((1,26,14,29),fill=c('wal'));line(d,'gold',(2,26),(13,26));line(d,'walHi',(3,29),(12,29))
 return a
def wand(i):
 a=canvas(16,16);d=ImageDraw.Draw(a)
 shades=[('wal','walHi'),('dark','gold'),('stone','g-hi'),('stone','gold')]
 l,h=shades[i]
 segs=[[(2,13),(6,10),(8,6),(12,3)],[(2,13),(6,10),(11,5),(13,2)],[(2,13),(7,8),(11,5)],[(1,14),(9,6),(12,4)]]
 line(d,'ink',*segs[i],w=3);line(d,l,*segs[i],w=2);line(d,h,*segs[i],w=1)
 if i==0:line(d,'leaf',(8,7),(12,7));d.point((12,6),fill=c('new'))
 if i==1:line(d,'gold',(8,6),(10,8));d.point((12,3),fill=c('paper'))
 if i==2:
  d.arc((8,1,14,8),60,328,fill=c('g-hi'),width=2)
  d.point((12,4),fill=c('gold'))
 if i==3:
  poly(d,'dark',(12,0),(14,3),(15,3),(14,6),(12,8),(10,6),(9,4),(10,3))
  glyph(d,4,10,1,'gold')
 return a
def golem():
 a=canvas(16,24);d=ImageDraw.Draw(a)
 for x in [2,10]:
  poly(d,'ink',(x,16),(x+4,16),(x+4,22),(x+3,23),(x,23));line(d,'walHi',(x+1,20),(x+3,20),w=2)
 poly(d,'ink',(3,5),(12,5),(14,9),(14,16),(10,20),(4,19),(1,15),(1,9))
 poly(d,'walHi',(4,6),(11,6),(13,10),(13,15),(10,17),(4,17),(2,15),(2,10))
 d.rectangle((4,8,11,15),fill=c('dark'));d.ellipse((4,8,11,14),fill=c('leaf'));d.ellipse((5,8,10,13),fill=c('new'))
 line(d,'leaf',(7,8),(8,5),(10,5));d.point([(6,11),(9,11)],fill=c('ink'))
 for x in [0,14]:
  line(d,'ink',(x,11),(x,17),w=2);line(d,'walHi',(x,12),(x,16))
 line(d,'gold',(3,16),(11,16));d.point((7,18),fill=c('gold'))
 return a
def pedestal():
 a=canvas(16,32);d=ImageDraw.Draw(a)
 poly(d,'ink',(2,11),(12,11),(15,14),(14,18),(11,19),(11,26),(13,28),(13,30),(2,30),(2,27),(4,26),(4,19),(1,17),(0,14))
 poly(d,'stone',(5,16),(11,16),(11,26),(13,28),(12,29),(3,29),(3,27),(5,25))
 poly(d,'stoHi',(2,12),(12,12),(14,14),(12,16),(2,16),(1,14))
 line(d,'brass',(4,17),(11,17));line(d,'stoMid',(5,20),(5,26))
 return a
def altar():
 a=canvas(32,32);d=ImageDraw.Draw(a)
 poly(d,'ink',(4,11),(26,11),(31,16),(31,24),(27,28),(4,28),(0,24),(0,16))
 poly(d,'stone',(3,18),(28,18),(30,23),(26,27),(5,27),(1,23))
 poly(d,'stoHi',(5,12),(26,12),(30,16),(24,20),(8,20),(1,16))
 line(d,'brass',(4,21),(28,21)); d.ellipse((7,13,24,19),outline=c('paper'))
 d.point([(5,16),(26,16),(16,12),(16,19)],fill='#f9f3ce')
 d.polygon([(16,4),(19,7),(16,10),(13,7)],fill='#e6bd78',outline=c('wal'))
 return a
def plant():
 a=canvas(16,28);d=ImageDraw.Draw(a)
 poly(d,'ink',(3,18),(12,18),(12,21),(10,26),(5,26),(4,22))
 poly(d,'walHi',(4,19),(11,19),(10,24),(6,25))
 line(d,'leaf',(8,21),(7,15),(10,6))
 for pts in [[(8,15),(2,14),(1,8),(6,10)],[(8,17),(13,15),(14,10),(10,11)],[(8,10),(5,6),(7,2),(10,6)]]:poly(d,'leaf',*pts)
 d.point([(3,10),(5,11),(12,12),(7,5)],fill=c('new'));return a
def chair():
 a=canvas(16,30);d=ImageDraw.Draw(a)
 d.rectangle((2,3,12,23),fill=c('ink'));d.rectangle((3,4,11,15),fill=c('wal'))
 for x in (4,6,9):line(d,'walHi',(x,4),(x,14))
 poly(d,'walHi',(3,14),(11,14),(14,18),(13,22),(2,22),(1,19))
 line(d,'paper',(3,16),(11,16));line(d,'wal',(3,20),(12,20))
 line(d,'ink',(3,21),(3,27));line(d,'ink',(12,21),(11,27));return a
def candle():
 a=canvas(9,13);d=ImageDraw.Draw(a)
 line(d,'brass',(1,11),(7,11),w=2);d.rectangle((3,6,5,10),fill=c('paper'))
 poly(d,'gold',(3,6),(2,4),(4,0),(6,4),(5,6));d.point((4,4),fill='#fff7cc');return a
def room():
 a=Image.new('RGBA',(184,128),'#29232c');d=ImageDraw.Draw(a);rng=random.Random(77)
 d.rectangle((5,4,178,123),fill=c('flr'),outline=c('ink'),width=2)
 d.rectangle((6,5,177,29),fill=c('wall'));d.rectangle((6,22,177,32),fill=c('wal'))
 d.line((6,22,177,22),fill=c('walHi'),width=2);d.line((6,31,177,31),fill=c('dark'),width=2)
 for x in range(8,178,8):line(d,'walMid',(x,25),(x,29))
 for y in range(34,123,6):
  line(d,'#a3674f',(7,y),(177,y))
  for x in range(9+(y%4)*4,177,23):line(d,'#a3674f',(x,y),(x,y+4))
  for j in range(12):
   x=rng.randrange(9,172);line(d,'#d29463',(x,y+3),(x+rng.randrange(1,7),y+3))
 # Wall shelf is a concept furnishing; no claim of functional shelves.
 d.rectangle((13,22,111,28),fill=c('ink'));d.rectangle((14,22,110,26),fill=c('walHi'));line(d,'gold',(16,22),(107,22))
 for k in range(6):
  a.alpha_composite(jars(k,1),(15+k*16,-8))
 # Warm tile validation: 5 x 5 with exactly four pedestals and one center.
 d.rounded_rectangle((38,36,121,118),7,fill='#74505d',outline='#533b4d',width=2)
 d.rounded_rectangle((41,39,118,115),5,outline='#bb826d',width=1)
 for x in range(48,117,7):d.point((x,42),fill='#bc856a');d.point((x,112),fill='#bc856a')
 for x,y,k in [(39,36,0),(103,36,1),(39,100,2),(103,100,3)]:
  a.alpha_composite(pedestal(),(x,y-15))
  glyph(ImageDraw.Draw(a),k,x+5,y-7,'paper')
 a.alpha_composite(altar(),(64,61))
 # One sparse interrupted transfer cue; no luminous traffic or floor pipes.
 d=ImageDraw.Draw(a)
 for j in range(10):
  x=45+j*3;y=27+j*3;d.point((x,y),fill='#e3c67f' if j%3==0 else '#b59d78')
 d.point((80,62),fill='#ffe8b6');d.point((77,68),fill='#f2d58f')
 # Original proportion reference furnishings: stool and ordinary plant.
 a.alpha_composite(bell(),(145,12));a.alpha_composite(plant(),(151,86));a.alpha_composite(chair(),(141,51))
 a.alpha_composite(golem(),(122,81));a.alpha_composite(candle(),(127,31));a.alpha_composite(candle(),(64,101))
 return a
def f(sz,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),sz)
def text(d,p,s,sz=16,b=False,k='#ddc9a7',anchor=None):d.text(p,s,font=f(sz,b),fill=k,anchor=anchor)
out=Image.new('RGB',(1260,890),'#2b262e');d=ImageDraw.Draw(out)
text(d,(29,13),'STARDEW THAUMATURGE   /   ART DIRECTION V01',18,True,'#e3b67f')
text(d,(27,37),'The Wizard’s Stillroom',47,True,'#f6e6cd')
text(d,(29,102),'Drawn on a 16 px tile grid. Nearest-neighbor ×4. Original furniture for scale.',19,False)
room1=room().resize((736,512),N);out.paste(room1,(29,143))
d.rounded_rectangle((796,143,1231,655),10,fill='#382f3a',outline='#66504e')
text(d,(815,161),'MAGIC IN TWO CONTAINERS',18,True)
for x,lab,v in [(864,'Empty',0),(958,'Half',.5),(1052,'Full',1),(1146,'Captured',None)]:
 a=(bell() if v is None else jars(1,v)).resize((64,128),N);out.paste(a,(x-32,190),a);text(d,(x,327),lab,15,True,anchor='mt')
text(d,(815,377),'OPEN COCKPIT',18,True);a=golem().resize((64,96),N);out.paste(a,(814,404),a)
text(d,(896,427),'The Junimo is the face.',18,True);text(d,(896,454),'Wood and straw are the suit.',16)
text(d,(815,531),'WAND TIERS',18,True)
for i,n in enumerate(('Twig','Elderwood','Moonwood','Starmetal')):
 x=842+103*i;a=wand(i).resize((56,56),N);out.paste(a,(x-26,553),a);text(d,(x,621),n,14,True,anchor='mt')
for i,(n,k,lo,m,hi) in enumerate(ESS):
 x=29+i*202
 d.rounded_rectangle((x,682,x+190,846),8,fill='#3c323b',outline='#66504f')
 tile=jars(i,1).resize((48,96),N);out.paste(tile,(x+12,701),tile)
 glyph0=canvas(7,7);glyph(ImageDraw.Draw(glyph0),i,1,1,m)
 glyph1=glyph0.resize((21,21),N);out.paste(glyph1,(x+72,714),glyph1)
 text(d,(x+71,742),n,18,True);text(d,(x+72,767),k,15,k='#d1b9aa')
 for j,color in enumerate((lo,m,hi)):d.rectangle((x+72+j*21,798,x+89+j*21,815),fill=color)
text(d,(28,858),'Concept only. No production exports or game assets in this mock-up.',15,k='#c4aa96')
out.save(R/'Stardew-Thaumaturge-Native-Look.png',optimize=True)

