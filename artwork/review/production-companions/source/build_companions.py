"""Thaumaturge native companion masters. Authored silhouettes, clustered material ramps and stride keys."""
from PIL import Image,ImageDraw,ImageFont,ImageColor
from pathlib import Path
import json
O=Path(__file__).resolve().parent.parent
A=O/'native'
CO={
'straw':dict(o='#473043',d='#694039',m='#9f6040',q='#bb8450',h='#dcb16c',s='#f0cd88',b='#805849',a='#a57c52'),
'elderwood':dict(o='#412c3d',d='#613b3c',m='#884d39',q='#aa6541',h='#c68852',s='#dba464',b='#704b47',a='#ae8654'),
'stone':dict(o='#423444',d='#504657',m='#655b69',q='#807481',h='#9f9392',s='#c3ad9c',b='#756573',a='#b69967'),
'iron':dict(o='#373747',d='#414c5a',m='#586672',q='#6d818a',h='#9baaa8',s='#c5c8af',b='#5c555e',a='#c49362')}
EX=dict(g='#718542',v='#8fa853',l='#b8c362',e='#404a35',p='#726146',r='#b85f53',f='#d99867',u='#6f5470',c='#d4b37c',k='#eee0b2',n='#4a3c50',t='#e8c580')
DIRECTIONS=['down','right','up','left']
# Each facing is a separate native hull design, rather than palettes of one body.
HULLS={
'straw': {
'down':(1,3,[
'...ooooooo....','..oqhhqshoo...','.oqhshhsqhqo..','.ohshqshhhqo..','..ooqqqqooo...',
'..omobbbomo...','..ombllgomo...','.omobvlveomo..','.ohobvlveoho..','.ooqbgvboqoo..',
'..oqhhhqqo....','..oqhqhqoo....','...oqmqoo.....','....ooo.......']),
'right':(2,3,[
'...oooooo...','..oqhshqoo..','.oqhsqhshqo.','.ohshqqhhqo.','..ooqqqoooo.',
'..omobbomo..','..omobglvo..','..omovlelqo.','..ohoevgqo..','..oqhhqqoo..','...oqhqoo...','...oqmo.....','....ooo.....']),
'up':(1,3,[
'...ooooooo....','..osqshhho....','.oqhshqhhqo...','.ohshhqshqo...','..ooqqqqoo....',
'..omqhqhomo...','.omqhqmqhomo..','.oqhqmhmqhqo..','.ooqhmhmhqoo..','..oqhmhmhqo...',
'..oqhqomo.....','...oqmqoo.....','....oooo......'])},
'elderwood':{
'down':(1,3,[
'.....oooo.....','...ooaahhoo...','..oahssshaqo..','..ohhqmqqhho..','..oqoodooho...',
'..odoglvomoo..','.oabgvllvaao..','.oqbgevlvao...','..oavglvmo....','..omqhqhmmo...',
'..omhhqhmmo...','...omqommo....','...ommbmo.....','....oooo......']),
'right':(2,3,[
'....oooo....','...oahhhoo..','..ohsshahqo.','..oqhhmaqo..','..omoodoo...',
'..obmolvlo..','..oamelvoo..','..oaqgvlqo..','..omqhhhqo..','..omhhqmoo..','...omqmoo...','...ombmo....','....oooo....']),
'up':(1,3,[
'.....oooo.....','...oohhooo....','..oahsshaoo...','..oqhqqhhqo...','..omqhqhqmo...',
'..omqhshqmo...','.oaomqhmmoao..','.oqomqhqmomo..','..omqhommmo...','..omqhmbmmo...',
'...omqommo....','...ombmmo.....','....oooo......'])},
'stone':{
'down':(0,4,[
'......oooo......','....ooqsqoo.....','...oqshqhhqo....','...ohqhmqhho....','..oqomdmooho....',
'..ohobvlvoho....','.oqgodgvlvohqo..','.omqobevvobmqo..','..ooqqggqoooo...',
'..ohshqhmmho....','...oqmdoqmo.....','...oqhqqmmo.....','....oooooo......']),
'right':(2,4,[
'....oooo....','..ooqsqoo...','.oqshqhhqo..','.ohqhmmqqo..','.oqmdooohqo.',
'.ohqobglvqo.', 'oqmqobevlqo.', 'omoqmgvvqo..','.ooqhqmmoo..','..ohhqmoo...','..omdqqo....','...oooo.....']),
'up':(0,4,[
'......oooo......','....ooqsqoo.....','...oqshqhhqo....','...ohqhqmhho....','..oqhdmqqhqo....',
'..ohqhmqmdho....','.oqmoqshhmoho...','.omoohqmhdmoo...','..ooqhdmqqoo....','..oqqhmmmqo.....','...omdqomo......','...oqhqqmo......','....oooooo......'])},
'iron':{
'down':(0,3,[
'......oooo......','...ooosqhooo....','..oqshqqqhhqo...','..ohmddddmho....','..ohoddddoho....',
'..ohoobglvho....','.oahooevlvohao..','.ohqooglvvohqo..','..oqhqaavqhqo...','..odhmqhmqho....','...oqdqqhmo.....','...oqhbmqo......','....ooooo.......']),
'right':(1,3,[
'......oooo....','...ooqshhqo...','..oqshhqqhqo..','..ohmqmddho...','..ohodomddho..',
'.oahoosglvho..','.ohqoogvlvho..','..oqhqaagqo...','..odhmhqhqo...','...oqdqhmo....','...oqhbqo.....','....oooo......']),
'up':(0,3,[
'......oooo......','...ooosqhooo....','..oqshqqqhhqo...','..ohmddddmho....','..ohmqqhmqho....','..ohmdhmdqho....',
'.oahmoqqoqhaoo..','.ohqmoaaoqhoo..','..oqhqooqhqo....','..odhqqhmqho....','...oqdqhmo......','...oqhbqo.......','....ooooo.......'])}
}
# Per-material capped steps, full contact or lifted toe; these are separately drawn cels.
LEGS={
 'straw':[['omqo','omho','omao','obbo','oooo'],['omoo','oqho','omao','obbo'],['oqoo','omqo','omha','obbo','oooo']],
 'elderwood':[['odmo','oqmo','omhq','odoo','oooo'],['odmo','omqo','ohmo','oooo'],['oqoo','ommo','oqha','omdo','oooo']],
 'stone':[['odmo','omqo','ohqo','omqo','oooo'],['omoo','ohqo','omqo','oooo'],['ohqo','ommo','oqha','omdo','oooo']],
 'iron':[['odmo','omqo','ohho','odmo','oooo'],['omqo','ohho','omdo','oooo'],['ohqo','omqo','ohha','omdo','oooo']]}
ACTIONS={'down':[(3,18,0,9,18,0),(3,18,2,9,17,1),(3,18,0,9,18,0),(3,17,1,9,18,2)],
'right':[(5,18,0,9,18,0),(4,18,2,11,17,1),(6,18,0,10,18,0),(4,17,1,10,18,2)],
'up':[(3,18,0,9,18,0),(3,17,1,9,18,2),(3,18,0,9,18,0),(3,18,2,9,17,1)],
'left':[(3,18,0,7,18,0),(1,17,1,8,18,2),(2,18,0,8,18,0),(2,18,2,8,17,1)]}
ARMS = {
 'straw': (['oqo','oha','omo','odo'],['oo.','oqo','oha','odo']),
 'elderwood': (['oao','oqo','obm','odo'],['oo.','oqo','obm','odo']),
 'stone': (['oqo','ohh','oqm','ood'],['oo.','ohq','oqm','ood']),
 'iron': (['oao','osh','oqm','odo'],['oo.','ohq','oqm','odo'])}
def tile(w=16,h=24):return Image.new('RGBA',(w,h))
def grid(im,rows,x=0,y=0,p=None,mirror=False):
 p=EX| (p or {})
 for yy,r in enumerate(rows,y):
  for xx,ch in enumerate(r):
   if ch in '. ':continue
   z=(im.width-1-x-xx if mirror else x+xx, yy)
   if 0<=z[0]<im.width and 0<=z[1]<im.height:im.putpixel(z,ImageColor.getcolor(p[ch],'RGBA'))
def geom(kind,d,j):
 im=tile(); p=CO[kind]; side=d in ('right','left'); mirror=d=='left'
 a,b,c,e,f,g=ACTIONS[d][j]
 def leg(x,y,style,far):
  # Extend hip linkage into the hull before drawing the independently placed ankles/toes.
  hinge={ 'straw':(16 if side else 17,'omo'), 'elderwood':(15 if side else 16,'oqo'), 'stone':(15 if side else 16,'oqo'), 'iron':(15 if side else 16,'oqo')}[kind]
  grid(im,[hinge[1]]*(y-hinge[0]+1),x,hinge[0],p)
  ramp=CO[kind].copy()
  if far:ramp['h']=ramp['q'];ramp['q']=ramp['m']
  grid(im,LEGS[kind][style],x,y,ramp)
 # The end poses carry different boot contacts; opposite shadow on the far limb.
 leg(a,b,c,side);leg(e,f,g,False)
 aa=j in (1,2);bb=j in (2,3)
 grid(im,ARMS[kind][int(aa)],1 if not side else 3,12+int(aa),p,mirror)
 xx,yy,rows=HULLS[kind]['right' if side else d]
 grid(im,rows,xx,yy,p,mirror)
 # Native joints and hand silhouette change under body; the torso stays registered.
 if side:grid(im,ARMS[kind][int(bb)],8,14-int(bb),p,mirror)
 else:grid(im,ARMS[kind][int(bb)],12,12+int(bb),p)
 # A tiny leaf crossing the crown line, leaving the center free for equipped hats.
 if d=='down':
  # An actual face on the leaf pilot: pale crown, eyes, and an unobtrusive orange cheek.
  face={'straw':(6,9),'elderwood':(5,9),'stone':(6,10),'iron':(7,9)}[kind]
  grid(im,['.lv.','lvel','v.vg'],*face)
  grid(im,['e.e'],face[0],face[1]+2)
  grid(im,['.v.','vl.','..g'],8 if j!=2 else 7,1)
 if d=='right' or d=='left':
  face={'straw':(8,9),'elderwood':(8,9),'stone':(8,9),'iron':(8,9)}[kind]
  grid(im,['.lv','lve','.vg'],*face,mirror=mirror)
  grid(im,['vg','lg','.g'],10,2,mirror=mirror)
 if d=='up':grid(im,['.v.','vl.','..g'],6 if j!=3 else 7,1)
 # Chest restraint remains fixed. Moss is deliberately broken into toe-sized clusters.
 if kind=='straw' and d=='down':grid(im,['g.','.g'],3,12)
 if kind=='stone' and d=='up':grid(im,['g.','.g'],4,12)
 if kind=='iron' and d=='up':grid(im,['a.a'],6,9,p)
 return im
# Separate bent cels. Each suit kneels against its own articulated surfaces, not a rescaled walk.
WORK={
'straw':[(1,8,['....oooooo....','...oqhshqoo...','..oqhshshqoo..','..omobglvoqo..','.omobevlvohqo.','.ohqoglvvohqo.','..oqhhqqoqoo..','...oqhqmoo....','...omqmqaoo...','..ooqhqooo....','..obbo.obbo...','..oooo.oooo...']),
(1,8,['....oooooo....','...oqhshqoo...','..oqhshshqoo..','..omobglvoqo..','..omoevlvohqo.','.ohqoglvvohqo.','..oqhhqqohho..','...oqhqmomm...','...omqmqam..v.','..ooqhqoo..vl.','..obbo.obbo.g.','..oooo.oooo...'])],
'elderwood':[(1,8,['......oooo....','...ooahhooo...','..oahshqaho...','..omobglvqo...','.oaboevlvqo...','.oqomglvohqo..','..omqhqhmoao..','...omqohmoao..','...omomaamo...','..oodmqooo....','..odoo.odoo...','..oooo.oooo...']),
(1,8,['......oooo....','...ooahhooo...','..oahshqaho...','..omobglvqo...','..oaoevlvqo...','.oqomglvohqo..','..omqhqhmoao..','...omqohmooo..','...omomaahhqo.','..oodmqoo.aao.','..odoo.odoo...','..oooo.oooo...'])],
'stone':[(0,8,['......oooo......','....ooqsqoo.....','...oqshqhhqo....','..oqhodglvho....','..ohobevvvoho...','.oqmqogvlvohqo..','.omqohqmqhhmqo..','..ooohqmqoho....','...oqhqqohqo....','...omdqqoomo....','...omqo omqo....','...oooo oooo....']),
(0,8,['......oooo......','....ooqsqoo.....','...oqshqhhqo....','..oqhodglvho....','..ohobevvvoho...','..omqogvlvohqo..','.omqohqmqhhmqo..','..ooohqmqoho....','...oqhqqohqho...','...omdqqoomqo...','...omqo omqo..q.','...oooo oooo....'])],
'iron':[(0,8,['......oooo......','...ooosqhooo....','..oqshqqqhhqo...','..ohodgvlvoho...','.oahoogvlvohao..','.ohqodgvlvohqo..','..oqhqaavqhqo...','..odhmqhmqho....','...oqdqqhoho....','...oqhdmoomo....','...odmo odmo....','...oooo oooo....']),
(0,8,['......oooo......','...ooosqhooo....','..oqshqqqhhqo...','..ohodgvlvoho...','..ohoogvlvohao..','.ohqodgvlvohqo..','..oqhqaavqhqo...','..odhmqhmqhho...','...oqdqqhohqo...','...oqhdmoomdo...','...odmo odmo....','...oooo oooo....'])]
}
def work(kind,j):
 x,y,rr=WORK[kind][1 if j in (2,3) else 0]
 im=tile();y+=3
 grid(im,rr,x,y-(j==0),CO[kind])
 if j==0:
  # An anticipatory rise changes upper torso without lifting the foot contact.
  grid(im,['.ooo.ooo.'],4,22,CO[kind])
 grid(im,['.lv.','lvel','e.e.'],7,y+3-(j==0))
 grid(im,['vl','.g'],9,y-2-(j==0))
 if j==3:grid(im,['.l','lg'],12,18)
 return im

# Trotting cedar trunk, from lid to latch and bands. Hoarder lumbering plum-cloth traveler.
MISC=dict(EX,o='#3f2d3f',d='#63403f',m='#965537',q='#bb7845',h='#dba259',s='#efca7d',b='#68535a',a='#b08b56',z='#4a3e5d',j='#5f527a',w='#756683',i='#a38ba2',y='#b4836a',x='#c69a85')
TRUNK={
'down':(0,6,['....ooooooo.....','..ooqhhqhqhoo...','.oqhsshhhsqhqo..','.ohhqhhqhhqqqo..','ohhhhhhhhhhhhqo.','oqsqqshsqsqqhqo.','ohqqhoaoqhqhqo..','oooooaaaoooooo..','omqqqoaomqqqqo..','omqhqoaoqhqmqoo.','oqhhqmqhqhqqmoo.','omqmqmhqmqmqmoo.','ooommmqmmmoooo..','...ooooooo......']),
'right':(1,6,['...oooooo.....','..oqhhqhqoo...','.oqhshhqhhqo..','.ohhqhhqhhqo..','.ohqhhqhhqho..','.ooaaooooooo..','.oqaaqhqmqo...','.oaooqhqmqo...','.omqqhqmqmo...','.oqhmhqhqmo...','.oomqmqmmoo...','...ooooooo....']),
'up':(0,6,['....ooooooo.....','..ooqhhqhqhoo...','.oqhsshhhsqhqo..','.ohhqhhqhhqqqo..','ohhhhhhhhhhhhqo.','oqsqqshsqsqqhqo.','omhqqqhqhhqqqo..','oooobooooboooo..','omqqbqhqqbqqqo..','omqhbqhqhbqmqoo.','oqhhbqhqhbqqmoo.','omqmbmqhmbmqmoo.','ooommmqmmmoooo..','...ooooooo......'])}
HOARD={
'down':(0,3,['........ooo.....','....ooootqooo...','...otqqhqqhqo...','..oohqqqhmqoo...', '..omqooooohqo...', '..oqoooijohqoo..','..omoooxyomqho..','..oqoooxxomqyo..','..ozjooyxojqho..','.oozjwooojjhqo..','.ojjwooiojjhqoo.','.ojwoozoojwqho..','.oowozzozowqo...', '..ooozzoozmoo...','...ojjojojoo....','...owjjjjoho....','..oowzjjjwoo....','..ojwzjzjjoo....','..ojwzjzjjoo....','..ozjwjwjo......','..oooooooo......']),
'right':(0,3,['.....ooo........','...ooqhtoo......','..oqhqhqtooo....','.omhqhmqojo.....','.oqhqhmqoijo....','.oqhqmqoijoo....','.omqhqqozzxyo...','.oqmhqozooxyo...','.omqhmqozojo....','.oqhqqmowwjo....','.omqhqoowojoo...','.oqhmqojjowjo...','.omohqojzzwjo...','..oqhmojzjjjo...','..oooqozjjjo....','....ozzjwjo.....','....ojzwjoo.....','....ojzwjoo.....','....ojzzjo......','.....oooo.......']),
'up':(0,3,['.......ooo......','....oooqhqo.....','...ohqqhqhqo....','..ohqhqhqhqoo...','..oqhqhqhqhqoo..','.omqmhqhqhqhoo..','.oqhmhqhqhqmhoo.','.omqhqhqhqhmqoo.','.oqhmqqqqhqhqoo.','.omqhabboahqmoo.','.omqhqhmqhqhqoo.','.oqhmqhmqhqmqoo.','.omqhabboahqmoo.','.oqhmqhqhqhqoo..','..omqhqhqmoo....','..oooqhmooo.....','....ojwjo.......','....ojwjo.......','...ojzwjoo......','...ozjwjo.......','...oooooo.......'])}
def trunk(d,j):
 a=tile()
 pts={'down':[(4,19,9,19),(3,18,10,20),(5,20,8,18),(5,19,10,18)],'right':[(4,19,9,19),(3,18,10,20),(5,20,8,18),(5,19,10,18)],'up':[(4,19,9,19),(4,18,8,20),(5,20,10,18),(3,19,9,18)],'left':[(3,19,8,19),(2,19,9,18),(4,20,8,18),(2,18,7,20)]}[d][j]
 for x,y in zip(pts[::2],pts[1::2]):
  grid(a,['odo']*(y-16)+['odo','oqo','oho','ooo'],x,16,MISC)
 x,y,rr=TRUNK['right' if d=='left' else d]
 grid(a,rr,x,y-(j==2),MISC,d=='left')
 return a
def hoard(d,j):
 a=tile(16,32); side=d in ('right','left');mirror=d=='left'
 x,y,rr=HOARD['right' if side else d]
 for x0,y0,g in [(5-(j==1),23-(j==1),j==1),(9+(j==3),24-(j==3),j==3)]:
  grid(a,['ojo']*(y0-20)+(['ojo','ozo','oqo','oho','ooo'] if not g else ['ozo','oqo','oho','ooo']),x0,20,MISC,mirror)
 grid(a,rr,x,y-(j==2),MISC,mirror)
 if d=='down':
  grid(a,['.i.','ijj','ojo'],10 if j in (1,2) else 11,17+(j==3),MISC)
 return a
ITEMS={
'straw': ['...ooohho....','..ohshqhoo...','.ohshqhhqho..','..ooqqqqoo...','..ombllgomo..','..ogvlveomo..','..oqhhqhqqo..','..oqhqhqooo..','...oqmmoo....','...obo.obo...','...ooo.ooo...'],
'elderwood':['....oooo.....','..ooaahhooo..','..oahsshaho..','..oqoodohoo..','..odoglvooo..','.oabgevlaao..','.oqbgevlvao..','..omqhqhmmo..','..oommmooo...','...odo.odo...','...ooo.ooo...'],
'stone':['.....oooo....','...ooqsqoo...','..oqshqhhqo..','..ohodglvoo..','.oqmogvlvoqo.','.omqoevvohqo.','..ooqqggqoo..','..ohshqhmoo..','...oqmdoo....','...oqo.oqo...','...ooo.ooo...'],
'iron':['.....oooo....','..ooosqhoo...','..oqshqqhhqo.','..ohmdddmho..','..ohodglvho..','.oahoeglvhao.','.ohqoovlvoqo.','..oqhqaavqo..','..odhmqhmho..','...omo.omo...','...ooo.ooo...']}
HAT={
'gather':['...gv.......','...vlg......','...gv..v....','...gvlvg....','..oamqgo....','.oqhhshqo...','ohhqqhhhqo..','oooooooooo..'],
'harvest':['...oo.......','..oqho......','..ohhqoo....','.oqhshhqoo..','oqhhqqhhqo..','oqqhqqhqho..','oooooooooo..'],
'water':['....ooo.....','...ojowo....','..ojjwwwo...','..ozjwjwo...','.ozjjiwooo..','.ozjwjwjo...','..oooooo....'],
'porter':['.....ooo....','...ooqho....','..oqhqhhoo..','..omqmqhho..','.oqhqqqhqo..','oaooaoaoao..','oooooooooo..'],
'lumber':['....oooo....','..oondrsoo..','..orfsrsso..','.orfsfrsrso.','.orfsfrsrso.','oroooforooo.','ooooooooooo.'],
'rancher':['...oo.......','...oqoo..oo.','..oqhoqooqho','.oqhhqqqhhqo','oqhqoaoqhhqo','oooqmaqqoooo','...ooooo....'],
'tender':['....oo......','...oglo.....','...ovgvo....','..oglvgo....','.ogvgllgoo..','oglvglvlgoo.','ooogvgvoooo.','...ooooo....'],
'guard':['....oo......','...oho......','..oqshoo....','..ohmqqhoo..','.oaqmqqhqo..','.ohqaoaqho..','ooaaqhaaooo.','...ooooo....'],
'fisher':['.....vvg....','....vlg.....','....vgo.....','...oqhoo....','..ohshqhoo..','.oqhqhqhhqo.','oqhhqhhqhhoo','...oooooo...'],
'top hat':['...oooooo...','...ojwzjo...','...ojwzjo...','...ozwzzo...','...orfrro...','.ooozwzzooo.','ojwjwjwjjjoo','oooooooooooo'],
'red cap':['....oooo....','...orfsroo..','..orfsrrrso.','..orfrsrrroo','.orrrroorfoo','ooooorrrrooo','.....oooo...'],
'bow tie':['ooo.....ooo.','orsoo.oorso.','orfrororfro.','.orfooofro..','..oo...oo...'],
'spectacles':['.oooo.oooo..','oahhhoahhho.','oa..aqa..ao.','.oaaaoaaoo..','..oo...oo...']}
# Upgrade silhouettes and their own contrasting glyphs: Air, Water, Fire, Earth, Light, Shadow.
GEMS=[
(['....ooo...','...oosoo..','..ohqhsqo.','.ohshhqqo.','ohshhqqmo.','oqhqhqqmo.','..oqmmmo..','...oooo...'],dict(d='#7d553e',m='#b18445',q='#ca9f4e',h='#e9bf61',s='#f4db8c'),[(3,3),(4,3),(5,3),(6,2),(4,5),(5,5)]),
(['....oo....','...oqho...','..oqhho...','..ohshqo..','.ohshhqqo.','.oqhhhqmo.','..oqqmoo..','...ooo....'],dict(d='#426270',m='#426b89',q='#5899ae',h='#79b7c4',s='#bbdfd4'),[(4,3),(4,4),(5,4),(5,5)]),
(['....oo....','...oqho...','..ohshoo..','.oqhhqhoo.','ohshhqmmo.','oqhqqqmmo.','.oqmmmmo..','..ooooo...'],dict(d='#873e43',m='#975048',q='#c96851',h='#e98959',s='#ffc684'),[(4,3),(4,4),(5,4),(6,3),(5,5)]),
(['..ooooo...','.oqhshoo..','ohshhhqoo.','ohhqqhhmo.','oqhhqhmmo.','oqhqqqmmo.','.ommmooo..','..oooo....'],dict(d='#536447',m='#587247',q='#83a15b',h='#a8bb6b',s='#c2ce83'),[(4,5),(4,4),(3,3),(5,3)]),
(['....o.....','...oho....','..oqhqo...','.ohshhqo..','ohshhqqmo.','.oqhhqmo..','..oqmmo...','...ooo....'],dict(d='#a6895d',m='#b8a273',q='#d3bb80',h='#e8d3a0',s='#fff0c9'),[(4,2),(4,3),(4,4),(4,5),(3,4),(5,4)]),
(['..ooo.....','.oqhhoo...','ohshhqmo..','oqhqqqqmo.','oqhqqqmmo.','.oqmmmmo..','..ooooo...'],dict(d='#694565',m='#705172',q='#956e96',h='#b087b2',s='#dac3dc'),[(4,2),(3,3),(3,4),(4,5),(5,5)])]
MARK={
'home':['...o.....','..oqo....','.oqhqo...','oqhsqho..','.ohqho...','.ohqho...','.oohdoo..','..oooo...'],
'area':['ooooooo..','ohq.hho..','oq...qo..','o..h..o..','oq...qo..','ohq.hho..','ooooooo..'],
'take':['..ooo....','..olo....','..olo....','oolvloo..','.ovvvo...','..ovo....','...o.....'],
'give':['...o.....','..oro....','.orffo...','oorfroo..','..oro....','..oro....','..ooo....'],
'stuck':['.ooooo...','orrrrro..','orohoro..','orohoro..','orrorro..','orhfro...','.oooo....'],
'idle':['..oooo...','.oqqhqo..','oqhqqhqo.','ohdqdqho.','oqhqqhqo.','.oqqhqo..','..oooo...'],
'full':['.ooooo...','oqhhhqo..','oqssqqo..','oqhshqo..','oqhhhqo..','oddddoo..','.ooooo...']}
def icon(grid_data,w=16,h=16,x=1,y=4,p=MISC):
 a=tile(w,h);grid(a,grid_data,x,y,p);return a
def packed(fr,w,h,cols):
 rows=(len(fr)+cols-1)//cols;a=tile(w*cols,h*rows)
 for j,f in enumerate(fr):a.alpha_composite(f,((j%cols)*w,(j//cols)*h))
 return a
def main():
 tracks=[];vis={}
 def save(row,name,frames,w,h,c,order,known=True):
  assert all(f.size==(w,h) and f.getbbox() and set(f.getchannel('A').get_flattened_data())=={0,255} for f in frames),name
  a=packed(frames,w,h,c); path=A/name;a.save(path)
  with Image.open(path) as run:run.verify()
  with Image.open(path) as run:
   assert run.size==a.size and run.mode=='RGBA' and not run.info and run.tobytes()==a.tobytes()
  tracks.append(dict(row=row,name=name,cell=[w,h],size=a.size,count=len(frames),cols=c,order=order,layout_is_confirmed=known))
  vis[name]=frames
 for row,k in [(35,'straw'),(36,'elderwood'),(37,'stone'),(64,'iron')]:
  frames=[geom(k,d,j) for d in DIRECTIONS for j in range(4)]
  for d in range(4):
   assert len(set(f.tobytes() for f in frames[d*4:d*4+4]))==4,(k,d)
  save(row,f'golem-{k}.png',frames,16,24,4,[f'{d} stride {j+1}' for d in DIRECTIONS for j in range(4)])
 save(38,'golem-work.png',[work(k,j) for k in CO for j in range(4)],16,24,4,[f'{k} work {j+1}' for k in CO for j in range(4)],False)
 save(39,'golem-items.png',[icon(v,y=3,p=CO[k]) for k,v in ITEMS.items()],16,16,4,list(ITEMS))
 def hatted(v):return [icon(HAT[k],x=(16-len(HAT[k][0]))//2,y=5) for k in v]
 h=['gather','harvest','water','porter','lumber','rancher','tender']; save(40,'job-hats.png',hatted(h),16,16,7,h)
 b=icon(['.....oo......','....ohqo.....','....oooo.....','...oqsho.....','..oqsshqqo...','.oqhshqhhqo..','.ohqhqhqhqo..','.omqhqhqmoo..','ohhhhqhhhhoo.','ooqqqqqqoooo.','.ooooooaooo..','......ooo....'],y=2)
 save(41,'golem-bell.png',[b],16,16,1,['command bell'])
 save(42,'golem-markers.png',[icon(v,9,9,1,1) for v in MARK.values()],9,9,7,list(MARK))
 gems=[]
 for pix,p,ch in GEMS:
  a=icon(pix,x=3,y=4,p=MISC|p);grid(a,['.']*0)
  for x,y in ch:a.putpixel((x+3,y+4),ImageColor.getcolor(MISC['n'],'RGBA'))
  gems.append(a)
 save(65,'golem-upgrades.png',gems,16,16,6,['air','water','fire','earth','light','shadow'],False)
 h=['guard','fisher'];save(66,'job-hats-late.png',hatted(h),16,16,2,h)
 for row,name,fn,length in [(67,'trotting-trunk.png',trunk,24),(72,'hoarder.png',hoard,32)]:
  frames=[fn(d,j) for d in DIRECTIONS for j in range(4)]
  assert all(len({f.tobytes() for f in frames[i*4:i*4+4]})==4 for i in range(4))
  save(row,name,frames,16,length,4,[f'{d} stride {j+1}' for d in DIRECTIONS for j in range(4)],False)
 c=['top hat','red cap','bow tie','spectacles'];save(71,'golem-cosmetic-hats.png',hatted(c),16,16,4,c)
 assert {x['row'] for x in tracks}==set(range(35,43))|{64,65,66,67,71,72}
 manifest=dict(assets=sorted(tracks,key=lambda x:x['row']),provisional=['Row 38 does not prescribe layout/facing. Sheet is one down-facing work loop per material row (straw, elderwood, stone, iron).','Row 65 elements use the canonical six-element art order, no alternate order specified.','Rows 67 and 72 inherit walk order and facings from golems; integration not asserted.'],anchor={'golem_stance_baseline':[7,22],'trunk_ground':[7,23],'hoarder_ground':[7,28],'hat_head_provisional':{'down':[7,4],'right':[9,4],'up':[7,4],'left':[6,4]},'eyes_note':'No 20x80 vanilla player hats generated: these rows request 16x16 inventory/golem overlays. Bow tie and spectacles need their own attachment offsets during implementation.'},review='Original stand-ins for set scale only; no vanilla source pixels; review at 4x over wood/slate and black-free color ramps.')
 (O/'companions-art-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n',encoding='utf8')
 preview(vis)
 print('Validated',len(tracks),'native PNGs,',sum(x['count'] for x in tracks),'cels')
def preview(V):
 board=Image.new('RGB',(1270,1200),'#332834');c=ImageDraw.Draw(board)
 def t(x,y,a,n=19,B=False):
  c.text((x,y),a,fill='#f4dfb4',font=ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if B else 'segoeui.ttf'),n))
 def put(a,x,y,z):
  a=a.resize((a.width*z,a.height*z),Image.Resampling.NEAREST);board.paste(a,(x,y),a)
 def sl(x,y,w,h,shade='#4c3d47'):
  c.rounded_rectangle((x,y,x+w,y+h),12,fill=shade,outline='#7b5960')
 def ground(x,y,w):c.line((x,y,x+w,y),fill='#947263')
 t(31,22,'The Wizard’s field crew',51,True)
 t(34,89,'STARDEW THAUMATURGE  /  NATIVE COMPANIONS  /  SAME 4× GAME PIXEL SCALE',20)
 for i,k in enumerate(CO):
  x=30+i*307
  sl(x,142,283,264);t(x+16,152,k.capitalize(),22,True)
  for j,z in enumerate([0,4,8,12]):
   px=x+3+69*j;ground(px+2,278,58);put(V['golem-'+k+'.png'][z],px,182,4)
   t(px+14,280,['Down','Right','Up','Left'][j],12)
  ground(x+10,378,260)
  for j in range(4):
   px=x+3+69*j;put(V['golem-work.png'][i*4+j],px,282,4)
  t(x+16,381,'Work  /  four hand poses',13)
 for i,name in enumerate(['golem-straw.png','golem-elderwood.png','golem-stone.png','golem-iron.png','trotting-trunk.png','hoarder.png']):
  x=31+i*204;sl(x,428,189,174,'#594249')
  t(x+9,438,(['Straw','Elderwood','Stone','Iron','Trotting Trunk','Hoarder'][i]),17,True)
  ground(x+9,584,169)
  for j in range(2):
   idx=(1,3)[j] if i<4 else (5,7)[j];p=V[name][idx];put(p,x+7+j*88,584-p.height*4,4)
 groups=[
 ('Inventory figurines','golem-items.png'),('Jobs / gather to tender','job-hats.png'),('Late jobs / guard & fisher','job-hats-late.png'),('Dress-up','golem-cosmetic-hats.png'),('Command bell','golem-bell.png'),('Essence upgrades','golem-upgrades.png'),('Route markers','golem-markers.png')]
 for i,(label,n) in enumerate(groups):
  x=31+(i%2)*610;y=625+(i//2)*134;sl(x,y,596,120)
  t(x+14,y+9,label,18,True)
  for j,p in enumerate(V[n]):put(p,x+16+j*(39 if p.width==9 else 77),y+42,4)
 board.save(O/'Thaumaturge-companions-native-4x.png')
if __name__=='__main__':main()



