from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
P=Path(__file__).resolve().parents[2];R=P/'artwork'/'review';O=R/'production-handoff';O.mkdir(exist_ok=True)
def asset(f,w,h,idx=0,row=0):
 a=list(R.glob('production-*/**/'+f))
 a=[p for p in a if p.parent!=O]
 assert len(a)==1,(f,a)
 with Image.open(a[0]) as s:return s.convert('RGBA').crop((idx*w,row*h,(idx+1)*w,(row+1)*h))
C=Image.new('RGB',(1250,748),'#2a2630');d=ImageDraw.Draw(C)
font=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),n)
def t(x,y,s,n,b=False,k='#efdaba',an=None):d.text((x,y),s,font=font(n,b),fill=k,anchor=an)
t(27,18,'STARDEW THAUMATURGE   /   STILLROOM V02',18,True,'#dbaa83')
t(25,43,'Native sprite production',47,True)
t(28,106,'4× nearest-neighbor on light and dark swatches. No production sprites cut from a concept render.',17)
sections=[
 ('Sight and research',[('seers-lens.png',16,16,0,'Lens'),('almanac.png',16,16,0,'Almanac'),('lost-page.png',16,16,0,'Lost page'),('wellspring-hungry.png',32,32,5,'Hungry wellspring')]),
 ('Wands and resources',[('wands.png',16,16,0,'Twig'),('wands.png',16,16,1,'Elderwood'),('wands.png',16,16,2,'Moonwood'),('wands.png',16,16,3,'Starmetal')]),
 ('Stillroom furniture',[('imbuing-altar.png',32,32,1,'Altar'),('cauldron.png',16,32,3,'Cauldron'),('distiller.png',16,32,2,'Distiller'),('arcane-lamp.png',16,32,1,'Arcane lamp')]),
 ('Junimo suits',[('golem-straw.png',16,24,1,'Straw'),('golem-elderwood.png',16,24,1,'Elderwood'),('golem-stone.png',16,24,1,'Stone'),('golem-iron.png',16,24,1,'Iron')]),
 ('Forage and materials',[('magic-plants.png',16,16,0,'Cinder flower'),('magic-plants.png',16,16,1,'Shimmer leaf'),('starmetal.png',16,16,0,'Starmetal ore'),('woven-cloth.png',16,16,0,'Cloth')]),
 ('Foci',[('foci.png',16,16,0,'Ember'),('foci.png',16,16,3,'Delve'),('foci.png',16,16,7,'Mason'),('foci.png',16,16,8,'Starfall')])]
for i,(title,files) in enumerate(sections):
 x=27+(i%2)*608;y=148+(i//2)*189
 d.rounded_rectangle((x,y,x+582,y+173),9,fill='#433640',outline='#65504e')
 t(x+13,y+9,title,21,True)
 for j,(fn,w,h,f,label) in enumerate(files):
  cx=x+17+j*143
  d.rounded_rectangle((cx,y+39,cx+121,y+140),4,fill=('#554651' if j in (0,2) else '#977f68'))
  m=asset(fn,w,h,f)
  a=m.crop(m.getbbox()).resize(tuple(a*4 for a in m.crop(m.getbbox()).size),Image.Resampling.NEAREST)
  if a.height>96 or a.width>119:a.thumbnail((119,96),Image.Resampling.NEAREST)
  C.paste(a,(cx+60-a.width//2,y+89-a.height//2),a)
  t(cx+60,y+146,label,13,True,an='mt')
t(28,724,'Representative assets, not a gameplay screenshot. Full strips and frame orders are in the production handoff.',15,k='#bca99b')
p=O/'Stardew-Thaumaturge-Production-Quick-Look.jpg';C.save(p,quality=94,optimize=True);print(p)

