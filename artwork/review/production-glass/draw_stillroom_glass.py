"""Registered native pixel masters: original stillroom glass and essence emblems."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json,hashlib,zipfile
R=Path(__file__).resolve().parent; A=R/'candidate';A.mkdir(exist_ok=True)
P={'a':'#382a35','b':'#4e3540','c':'#653e38','d':'#985739','e':'#bc7950','f':'#d99861','g':'#ecc381','h':'#f5d89a',
   'i':'#a47147','j':'#d69c61','q':'#3e5354','r':'#516969','s':'#698181','t':'#86a294','u':'#aabfb0','v':'#cedbc1','w':'#e7e6c3','x':'#515568','z':'#7d7d8d',
   '1':'#4e4e4e','2':'#777777','3':'#a5a5a5','4':'#cccccc','5':'#f6f6f6'}
names=['Air','Water','Fire','Earth','Light','Shadow']
ramps=[['#865c42','#ad8047','#d39e58','#f3c971','#fff0bb'],['#304e6b','#447c9c','#63a6bb','#a1d1cf','#e3f2e4'],
 ['#7b3b46','#aa4d4e','#cd6854','#ef9870','#ffd4a3'],['#3e5749','#587045','#739353','#9bb568','#dcdf9e'],
 ['#9f856a','#d7bb8b','#e8d7a1','#f5e4b4','#fff8e0'],['#483853','#664563','#815883','#ad82aa','#e7bdd7']]
dirs=['breeze','drop','flame','sprout','star','crescent']
mark=[
 ['...xx..','.xx..x.','x......','..xxxx.','.....x.','xxx....','.......'],
 ['...x...','..xxx..','..xxx..','.xxxxx.','.xxxxx.','..xxx..','.......'],
 ['...x...','...xx..','.x.xxx.','.xxxxx.','xxxxxx.','.xxxx..','.......'],
 ['x....x.','xx..xx.','.xxxx..','..xxx..','...x...','...x...','.......'],
 ['...x...','...x...','.xxxxx.','..xxx..','...x...','...x...','.......'],
 ['...xxx.','..xx...','.xx....','.xx....','.xxxxxx','..xxxx.','.......']]
jar_back=[
 '.....aaaaaa.....','....arqqqqsa....','....arqqqqqa....','...arrrqqqrsa...',
 '..asrrqqqqqssa..','.asrsqqqqqqrrsa.','.assrqqqqqqqssa.',
 'atssrqqqqqqqrssa','assrrqqqqqqqsrsa','asrrrqqqqqqqsrsa','asrrqqqqqqqqsrsa',
 'asrrqqqqqqqqrrsa','asrrqqqqqqqqrrsa','aarrqqqqqqqqrrba','.asrrqqqqqqrsa.','..astssrrtssa...','...aaaaaaaaa....']
jar_front=[
 '................','.....u..........','....t...........','...tu..........','..uv............',
 '..vw.........t..','.uv..........s..','.ut............s','.u.............s',
 '.u..............','.t..............','................','.............r..','...........st...',
 '..s.......srss..','...stts..stt....']
lid=[
 '.....aaaaaa.....','....aefggfda....','....affhgfea....','....abedddca....','....cggjgfda....','.....aaaaaa.....']
bell_back=[
 '......aaaa......','....aarsrraa....','...asrqqqqrsa...','..asrqqqqqqrsa..','.asrqqqqqqqqrsa.',
 '.asqqqqqqqqqrsa.','asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa',
 'asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa','asrqqqqqqqqqrrsa',
 'asrrqqqqqqqqsrsa','atssrrqqqrrsssta','.astsssrrssssta.','..aaaaaaaaaaaa..']
bell_front=[
 '................','.....u....t.....','....u......t....','...uv.......t...','..tv.........t..',
 '..v.............','.uv...........s.','.ut...........s.','.u............s.','.u.............s','.t.............r',
 '................','................','.............r..','............ss..','...s......stt...','...uttts.stt....']
bell_base=[
 '.....aaaaaa.....','.....aegfda.....','.....befdba.....','.....aggeaa.....','......agga......']
plinth=[
 'aaaaaaaaaaaaaaaa','abfgggeefgeegfba','abdefeeeeeddedba','abcdxxzxxzxcdcba','abddzxzzxzxcdcba',
 'avbddcbdcdbdbeba','.abbbbbbbbbbbba.','..aaaaaaaaaaaa..']
def canv(w=16,h=32):return Image.new('RGBA',(w,h))
def paint(im,rows,x,y,pal=P):
 d=ImageDraw.Draw(im)
 for v, row in enumerate(rows):
  for u,k in enumerate(row):
   if k!='.':
    assert 0<=x+u<im.width and 0<=y+v<im.height,(x+u,y+v,row)
    d.point((x+u,y+v),fill=pal[k])
def build(rows,x,y,w=16,h=32):
 im=canv(w,h);paint(im,rows,x,y);return im
jar=[build(jar_back,0,11),build(jar_front,0,11),build(lid,0,7)]
bell=[build(bell_back,0,6),build(bell_front,0,6),build(bell_base,0,1)]
paint(bell[2],plinth,0,24)
def tag(i):
 a=build(['..fff....','.befha...','abghha...','aghhhhea.','aghhhehba','agghhhgba','afghhgdb.','.bdddba..','.........'],0,0,9,9)
 d=ImageDraw.Draw(a);d.point((3,1),fill='#6c544d')
 small=[['.xx..','...x.','xxx..','....x'],['..x..','.x.x.','.x.x.','..x..'],['..x..','.xx..','x.xx.','.xx..'],['x...x','.x.x.','..x..','..x..'],['..x..','.xxx.','..x..','..x..'],['.xx..','x....','x..x.','.xx..']]
 paint(a,small[i],2,3,{'x':'#75474f'})
 return a
def icon(i):
 a=canv(16,16)
 paint(a,['...baaaa...','..abbcbba..','.abcdecba..','abcdeeeedba','abcdeeeedba','abbceeedcba',
           'abbceeedcba','.abbccdcba.','..abbcbba..','...aaaaa...'],2,3)
 d=ImageDraw.Draw(a)
 _,l,m,h,w=ramps[i]
 d.polygon([(4,6),(7,4),(10,4),(12,6),(12,10),(10,12),(6,11),(4,9)],fill=l)
 paint(a,mark[i],4,5,{'x':w})
 d.point((5,5),fill=h);d.point((10,11),fill=m)
 return a
# The neutral eight levels include the truly empty pair. Low-level liquid
# hugs the planed glass heel; later levels fill the barrel one row at a time.
def fill(level,phase):
 im=canv()
 if level==0:return im
 d=ImageDraw.Draw(im);top=(27,25,24,22,20,18,16,15)[level]
 for y in range(top,27):
  b=3 if y in (15,26) else 2
  d.line((b,y,15-b,y),fill=P['1'])
  d.line((b+1,y,14-b,y),fill=P['2'])
  d.point((b+1,y),fill=P['3'])
 d.line((3,top,12,top),fill=P['4'])
 d.line((4+phase*4,top,6+phase*4,top),fill=P['5'])
 d.point((4+phase*5,top+2),fill=P['4'])
 d.line((5,26,10,26),fill=P['3'])
 return im
swirl_master=[
 ['................','........3.......','....2444........','..24....4.3.....','..4......43.....','.34..3444.4.....',
  '.4..34..4.43....','.4..4.4.4.43....','..4.4.44.43.....','..34.44434......','....34443.......','......3....3....',
  '...........4....','...3............','................','................'],
 ['................','.........3......','.....24.44......','...244...43.....','..34......4.....','..4..344..43....',
  '..4.34..4.43....','..4.4.4.4.4.....','..34.444.43.....','...34.4343......','.....44433......','...........3....',
  '...3.......4....','................','................','................'],
 ['................','.....3..........','.....24444......','...24....43.....','..34...3..4.....','..4..344..4.....',
  '..4.3...4.43....','..43.43.4.4.....','..344.44343.....','...343443.......','.....443........','...........3....',
  '..........3.....','...4............','................','................'],
 ['................','......4.........','....24444.......','...24....4......','..34......43....','..4..3444.43....',
  '..4.3...4.4.....','..4.4.4.4.43....','..34.433.43.....','...3434434......','.....4443.......','...........4....',
  '...3......3.....','................','................','................']]
def swirl(i,j):
 im=build(swirl_master[j],0,0,16,16);d=ImageDraw.Draw(im)
 if i==1:  # Radiant: brief star at the crown.
  x=11+j%2; y=2+j%2
  d.line((x-1,y,x+1,y),fill=P['5']);d.line((x,y-1,x,y+1),fill=P['5'])
 if i==2: # Gloom: a dim hood lining the downstage arc.
  d.line(((2,6),(3,8+j%2),(4,10),(7,11)),fill=P['1'],width=2)
  d.point((11-j,12),fill=P['3'])
 if i==3: # Hungry: a pocket opens toward the observer.
  d.polygon([(4,6),(7,7),(10,6),(9,9+j%2),(6,10),(4,8)],fill=P['1'])
  d.line(((5,7),(6,8),(7,7),(8,8),(9,7)),fill=P['4'])
 if i==4: # Murk: weight low in the jar, not a recolored radiant.
  d.ellipse((4,8,11,12),fill=P['2'])
  d.line(((5,10),(7,9+j%2),(10,10)),fill=P['3'])
  d.point((3+j%2,11),fill=P['4'])
 return im
def capture(j):
 im=canv();d=ImageDraw.Draw(im)
 # Original beat keys: contact, inward curl, condense, settle.
 paths=[[(1,12),(4,9),(7,9)],[(3,11),(6,9),(10,11),(11,13)],[(5,12),(9,11),(11,14),(8,17)],[(6,16),(8,14),(10,16)]]
 d.line(paths[j],fill=P['3'],width=2);d.line(paths[j],fill=P['5'])
 d.point((2+j*3,9+j),fill=P['4'])
 return im
assets={}
def pack(name,frames,order):
 w,h=frames[0].size;out=canv(w*len(frames),h)
 for i,img in enumerate(frames):
  assert img.size==(w,h);assert set(img.getchannel('A').get_flattened_data())<={0,255}
  out.paste(img,(i*w,0))
 f=A/(name+'.png');out.save(f,optimize=True)
 with Image.open(f) as a:assert a.tobytes()==out.tobytes() and a.mode=='RGBA'
 assets[f.name]={'cell':[w,h],'strip':[out.width,out.height],'order':order,'sha256':hashlib.sha256(f.read_bytes()).hexdigest()}
pack('essence-jar',jar,['back glass','front glass','lid and fittings'])
pack('essence-jar-fill',[fill(i,j) for i in range(8) for j in range(2)],[f'fill {i}/7, shimmer {j}' for i in range(8) for j in range(2)])
pack('essence-tags',[tag(i) for i in range(6)],names)
pack('essence-icons',[icon(i) for i in range(6)],names)
pack('wellspring-jar',bell+[capture(i) for i in range(4)],['back glass','front glass','base and cap','capture contact','capture curl','capture condense','capture settle'])
pack('wellspring-jar-swirls',[swirl(i,j) for i in range(5) for j in range(4)],[f'{k} {j}' for k in ['calm','radiant','gloom','hungry','murky'] for j in range(4)])
def colorize(im,r):
 x=canv(*im.size);d=ImageDraw.Draw(x);l=list(im.get_flattened_data())
 p={int(P[str(j+1)][1:3],16):k for j,k in enumerate(r)}
 for q,(v,_,__,a) in enumerate(l):
  if a:d.point((q%im.width,q//im.width),fill=p[v])
 return x
def comp(k,l):
 a=canv();a.alpha_composite(jar[0]);a.alpha_composite(colorize(fill(l,0),ramps[k]));a.alpha_composite(jar[1]);a.alpha_composite(jar[2]);a.alpha_composite(tag(k),(7,13));return a
def bellview(i):
 a=canv();a.alpha_composite(bell[0]);a.alpha_composite(colorize(swirl(i,1),['#335965','#3c747d','#5ba59a','#94d0bc','#ecf1cf']),(0,8))
 a.alpha_composite(bell[1]);a.alpha_composite(bell[2]);return a
fnt=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),n)
B=Image.new('RGB',(1176,790),'#282630');d=ImageDraw.Draw(B)
def t(x,y,s,n=18,b=False,k='#f0dec0',an=None):d.text((x,y),s,font=fnt(n,b),fill=k,anchor=an)
def show(im,x,y,s):
 z=im.resize((im.width*s,im.height*s),Image.Resampling.NEAREST);B.paste(z,(x,y),z)
t(27,16,'STARDEW THAUMATURGE   /   NATIVE ART CHECK',16,True,'#d8a884')
t(25,40,'Stillroom glass',48,True)
t(28,106,'Six essences, one glass family. Jar and fill layers are separate; nothing is painted into a screenshot.',17)
d.rounded_rectangle((27,145,1149,405),9,fill='#44363f',outline='#604b51')
for i in range(6):
 x=70+i*163;show(comp(i,7),x,173,5);show(icon(i),x+45,318,2)
 t(x+38,366,names[i],15,True,an='mt')
show(bellview(0),1040,164,5);t(1078,368,'Wellspring',15,True,an='mt')
d.rounded_rectangle((27,430,1149,707),9,fill='#383943',outline='#575565')
t(46,444,'Liquid levels',20,True)
for i in range(8):
 x=46+i*132;show(comp(1,i),x,467,5)
 t(x+38,624,str(i)+'/7',14,True,an='mt')
t(48,670,'1× checks:',15,True)
for i in range(6):show(comp(i,7),121+24*i,651,1)
show(bellview(3),271,651,1)
t(363,667,'4× and 5× enlargement in the review panels; engines receive the 1× strips.',15,k='#c6b3a3')
t(28,740,'Native layer proof for review. Not a screenshot or evidence of in-game integration.',16,k='#c6b3a3')
B.save(R/'Stardew-Thaumaturge-Glass-Production-Preview.png',optimize=True)
(R/'glass-manifest.json').write_text(json.dumps({'project':'Stardew Thaumaturge','basis':'approved Stillroom V02; hand-authored native cell masters',
 'notes':['Strip horizontal with no gutter. Each individual 16×32 frames uses anchor (8,31).','Jar draw order: back, tinted fill, front, lid, tag at (7,13).','Two frames at zero fill intentionally transparent.','Bell draw order: back, tinted swirl at (0,8), front, base/cap; capture cels are FX overlays.'],'assets':assets},indent=2),encoding='utf8')
print(f'{len(assets)} files; {sum(len(a["order"]) for a in assets.values())} native cells')

