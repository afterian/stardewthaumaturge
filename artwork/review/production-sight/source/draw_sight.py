"""Editable 1x sight masters. Dot matrices and stroke coordinates are hand authored."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import json, hashlib
P=Path(__file__).resolve().parents[1]
N=Image.Resampling.NEAREST
C=dict(p='#503750',d='#674155',r='#944d60',b='#ae6074',a='#d88b88',k='#66524c',o='#8e664a',g='#ba8d55',y='#e3ad60',h='#ffdb8e',w='#fff1ce',u='#e7bb8e',f='#b17e6b',t='#3f6863',j='#58867a',c='#78aaa0',v='#b3d1b2',x='#dbe8c5',q='#51445f',l='#786783',z='#9a8497',s='#6e5072',e='#bb765c',i='#a95c57',m='#a75b88',n='#5c4c68')
C.update({str(x):f'#{y:02x}{y:02x}{y:02x}' for x,y in enumerate((90,126,158,187,210,229,243,255))})
# Parchment/book, glass/brass, violet haze and warm fire have separate shadow ramps.
def im(w,h):return Image.new('RGBA',(w,h))
def a(z,rows,x=0,y=0):
 for j,r in enumerate(rows.strip().split()):
  for i,c in enumerate(r):
   if c!='.':
    assert x+i<z.width and y+j<z.height,(z.size,x+i,y+j)
    z.putpixel((x+i,y+j),tuple(bytes.fromhex(C[c][1:]))+(255,))
 return z
def tex(w,h,rows,x=0,y=0):return a(im(w,h),rows,x,y)
def glyph(rows,x=2,y=2):return tex(16,16,rows,x,y)
def point(z,k,*pts):
 d=ImageDraw.Draw(z);d.point(pts,fill=C[k])
def stroke(z,k,pts,w=1):
 if pts:ImageDraw.Draw(z).line(pts,fill=C[k],width=w)
def coords(s):return [tuple(map(int,t.split(','))) for t in s.split()]
def draw_strokes(z, strokes):
 for k,w,pts in strokes:stroke(z,k,coords(pts),w)
 return z
lens=glyph("""
....pppp.....
..pgyyggp....
.pgytcvygp...
pygtvxtgygp..
pygcxcctggp..
pgjccjjtygp..
.pgjjttgygp..
..pgggggp....
...ppgppy....
.....pyyp....
......pyyp...
.......pggp..
........pp...
""",1,1)
book=glyph("""
...pppppppp.
..poryyyydp.
.pogrrrardp.
pogrbrrrdgp.
pogrrhrrdgp.
pogryhyrdgp.
pogrrhrrdgp.
pogrraardgp.
pogrrrrrdgp.
poodyyyodpp.
ppkuuuwukpp.
.ppppppppp..
""",2,2)
page=glyph("""
...pkkkpp...
..pkuuuukp..
..puywwukp..
.pkwwwwukp..
.puififukp..
.puwwwwukp..
.puffiwfk...
.puwwuwkp...
.pkffwup....
..ppufkp....
....pkp.....
""",2,2)
chapter_patterns=[
""".ggggg. .gywhg. gywpwyg .gwyhg. .ggggg.""",
"""......yh .....ygy ....ygy. ...yty.. ..ysg... .gog.... ppd.....""",
"""..kkkk.. kpwwuupk .pjttjp. pjtvcjjp pttjtjtp .pyggyp. ..kkkk..""",
"""..gggg.. .gyhyyg. .pvtvp.. ogxvvggo kgppppgk .gogogo. .pkpkp..""",
"""..yyygg. .yhooog. kggkogkk pkkkkkkp .gqp.qg. .gqp.qg. .pkp.pkp""",
"""...yh... ..yhhy.. ...gh... .ooyhyo. oyyggooo kgyggoop .kppppk.""",
"""...kgy.. .koyyg.. ..kggo.. .pjvvjp. ptvxcjtp pcvxcttp .pttttp. ..kkkp..""",
"""..gyyg.. .gyppygg gypzhpyg hypwhpyg gypyhpgg gggppggg .kkkkkk."""
]
chapters=[glyph(x,4,4) for x in chapter_patterns]
def frame_book():
 # Original single native 48px nine-slice master; center intentionally quiet.
 z=im(48,48)
 # Edge rows below describe bound parchment and a center stitching channel; repeated interior is non-detailed.
 border=[
 '....pppppppppppppppppppppppppppppppppppppppp....',
 '..ppdrrrrrrrrrrrrrrrrrrrppbrrrrrrrrrrrrrrrrrdpp..',
 '.pdbryygggggggggggggggggpgghgggggggggggggggyrbdp.',
 '.pdrgufuuuuuuuuuuuuuuuuupuuuuuuuuuuuuuuuuufgrdp.',
 'pdrgufwuuuuuuuuuuuuuuuuupuuuuuuuuuuuuuuuuuwfugrdp',
 'pdbgfuwwwwwwwwwwwwwwwwwupuuwwwwwwwwwwwwwwwwufgbdp',
 'pdryuwwwwwwwwwwwwwwwwwwupuuwwwwwwwwwwwwwwwwuyrdp']
 for y,r in enumerate(border):
  # Fill optical center by adding paper to any intentionally omitted center column.
  rr=r[:48].center(48,'.')
  a(z,rr,0,y)
 for y in range(7,42):
  row='pdryu'+ 'w'*17+'uupuu'+'w'*16+'uyrdp'
  a(z,row[:48].ljust(48,'p'),0,y)
 for y,r in enumerate(reversed(border[:6]),42):a(z,r[:48].center(48,'.'),0,y)
 draw_strokes(z,[('f',1,'4,8 4,40'),('h',1,'6,8 6,16'),('h',1,'6,31 6,40'),('f',1,'43,8 43,40'),
  ('u',1,'25,7 25,41'),('h',1,'9,4 22,4'),('h',1,'28,4 38,4'),('b',1,'13,44 21,44'),('b',1,'28,44 36,44')])
 a(z,'..h.. .yhy. gyhyg .yhy. ..g..',3,2);a(z,'..h.. .yhy. gyhyg .yhy. ..g..',40,2)
 a(z,'..y.. .ygy. gyhyg .yhy. ..g..',3,40);a(z,'..y.. .ygy. gyhyg .yhy. ..g..',40,40)
 return z
# Each wellspring pose carries arcs drawn independently at native scale. No rotation,
# dilation or scaled copies. Each line is an optical strand and each core is registered.
small=[
('10,15 11,12 14,10 18,11 20,13 20,17 18,19 15,19 14,17 16,15','11,14 13,11 16,11 18,12','17,20 20,19 22,16','11,20 21,10'),
('11,14 13,11 16,10 20,12 21,15 20,18 17,20 14,19 13,16 15,15','14,11 17,11 19,13 20,15','18,20 21,18 22,15','20,21 9,16'),
('12,12 15,10 19,11 22,14 22,17 19,20 15,20 12,17 14,15 17,16','15,11 18,12 20,14 21,16','16,21 13,20 11,17','22,20 11,10'),
('16,10 20,12 22,15 21,18 18,20 14,20 11,18 11,15 14,13 17,15','20,13 21,16 19,19 16,20','12,19 10,17 11,14','23,17 13,10'),
('19,11 22,14 22,17 19,20 15,21 12,19 10,16 11,13 14,12 17,14 17,16','21,15 20,18 18,20 15,20','11,18 10,15 12,12','20,10 10,21'),
('21,13 23,16 21,20 18,22 14,21 11,18 10,15 11,12 15,11 18,13 17,16','20,19 18,21 15,21 13,19','10,17 10,14 12,11','19,12 14,23'),
('21,17 19,20 16,22 12,20 10,16 11,13 14,10 18,11 21,14 19,16 16,16','17,21 14,21 11,18 11,15','12,12 15,9 18,10','20,11 10,20'),
('18,20 14,21 11,18 10,15 12,11 16,10 20,11 22,14 21,17 18,18 16,16','12,18 11,15 13,12 15,11','16,9 20,10 22,13','24,15 13,22')]
medium=[
('7,15 9,10 14,7 20,8 24,11 25,17 22,22 17,24 12,22 10,18 11,14 15,12 19,13 20,16 17,18','8,14 10,10 14,8 17,8','20,24 24,22 26,18 27,14','6,22 24,8 19,26'),
('8,11 12,8 17,7 22,9 25,13 25,18 23,22 18,25 13,24 9,21 8,16 11,12 15,11 19,13 19,16 16,17','14,8 18,8 22,10 24,13','22,23 25,20 26,16 26,12','7,18 21,25 23,7'),
('12,8 17,7 23,9 26,13 27,17 24,22 19,25 13,25 9,22 8,18 9,14 13,11 17,11 20,14 19,17 16,17','20,8 24,11 26,14 26,17','9,21 7,17 9,12 13,8','10,26 25,6 27,22'),
('17,7 23,9 26,12 27,17 25,21 21,24 16,26 11,24 8,21 7,17 9,13 12,10 17,11 20,14 18,17','25,12 26,16 24,21 21,23','10,24 7,21 6,17 8,13','13,7 24,25 9,24'),
('22,9 26,12 27,16 26,21 22,24 17,26 12,25 8,22 7,18 8,14 11,11 16,11 19,13 20,16 16,18','26,16 25,20 22,23 17,25','10,24 7,20 6,16 9,12 13,10','5,22 26,8 21,26'),
('26,13 27,17 24,22 20,25 15,26 10,24 7,21 7,16 9,12 13,10 17,10 21,13 20,17 17,18','25,21 21,24 16,25 12,24','8,22 6,18 8,13 11,10','12,26 27,9 18,7'),
('26,18 23,23 19,25 13,25 8,23 6,19 7,15 10,11 14,9 19,10 22,13 21,16 18,18 15,16','21,24 17,25 12,24 9,22','7,16 10,11 14,8 19,9','27,22 6,25 10,8'),
('23,23 18,25 12,24 8,22 6,18 8,13 12,9 17,8 22,9 25,12 25,16 22,19 17,20 14,17 16,14','11,23 8,20 7,17 9,13','11,9 16,7 21,8 24,10','9,26 28,16 18,6')]
large=[
('5,18 6,12 9,7 15,5 21,5 26,8 29,13 29,18 26,23 22,26 16,27 10,25 7,21 7,16 10,12 15,10 20,11 23,15 22,19 18,21 14,19 14,16 17,15','6,16 7,11 10,8 15,6 19,6','22,27 27,24 30,19 30,13','5,23 26,6 19,29'),
('6,12 10,7 15,4 21,5 27,9 30,14 29,20 26,24 20,28 14,28 9,25 6,21 6,16 9,11 15,9 21,11 24,15 23,19 19,21 15,20 13,17 16,15','11,7 16,5 21,6 26,9 28,13','26,25 29,21 30,16 29,11','4,20 26,6 17,30'),
('10,7 15,4 22,5 28,9 30,14 29,21 25,26 20,28 14,28 9,25 6,21 5,16 8,11 13,9 19,9 24,13 24,18 21,21 17,22 13,19 14,16','23,6 27,9 29,14 28,19','10,27 6,24 4,19 5,14 7,10','5,11 28,25 20,30'),
('16,5 23,6 28,9 30,14 29,21 25,26 20,29 14,28 9,26 5,22 5,16 8,11 12,9 18,9 23,13 24,17 22,20 17,22 14,20 13,16 16,15','28,10 29,14 28,20 25,24','11,27 6,24 4,20 5,14 10,9','29,25 4,26 23,4'),
('24,6 28,10 30,15 29,21 25,26 19,28 13,28 9,26 5,21 5,16 8,11 13,8 18,8 23,11 25,16 23,20 19,22 15,21 13,18 15,15','29,16 28,21 24,25 19,27','9,27 5,24 4,18 6,13 10,8','3,15 25,4 25,28'),
('28,10 30,15 29,21 24,26 19,29 13,28 8,25 5,21 5,15 8,10 13,8 18,8 23,10 26,15 24,19 20,22 16,22 13,20 13,16 16,14','28,20 24,25 20,27 14,27','7,25 4,20 4,15 7,10 12,7','4,24 25,26 20,5'),
('30,16 28,22 24,26 18,29 12,28 7,25 5,21 5,16 8,11 13,7 19,7 24,10 26,14 25,18 21,21 16,22 13,20 14,16 17,15','23,26 18,28 13,27 9,25 6,21','5,16 8,10 13,6 19,6 24,9','28,26 7,28 10,6'),
('28,22 24,26 18,28 12,27 8,25 5,21 5,16 8,10 13,7 19,7 24,8 27,12 28,16 25,19 21,21 16,20 14,17 16,15','12,26 8,24 6,20 6,16 8,12','11,8 16,5 22,6 27,8 30,12','4,24 30,20 16,30')]
def swell(strokes,idx,tier):
 q=im(32,32);primary,hit,secondary,motes=strokes
 draw_strokes(q,[('1',2 if tier<2 else 3,primary),('3',1,primary),('6',1,hit),('2',1,secondary)])
 h=coords(hit);point(q,'7',h[1]);pts=coords(motes);point(q,'4',*pts)
 for j,(x,y) in enumerate(pts):
  if (idx+j)%3==0 and x<31:point(q,'2',(x+1,y))
 point(q,'7',(16,16));point(q,'4',(15,17))
 return q


type_patterns=[
("gold radiant","y:16,5 8,8 24,9 6,17 26,18 11,25 21,26|h:16,6 8,9 23,9 6,18 25,18 11,24 21,25|w:16,7 25,17 11,25"),
("gloom","q:8,11 6,14 6,18 8,21 11,23 15,24 19,25 11,9 10,10 8,16 10,20|l:8,13 7,18 9,20 12,22 14,23|z:6,17 9,22 15,24 20,9 24,19"),
("flickering","g:10,9 12,5 18,7 22,11 23,24 19,28 8,24|e:11,8 12,6 23,23 23,25 20,27|y:10,7 12,4 18,6 21,11 8,23 20,28|w:12,5 23,24"),
("murky","n:8,18 10,22 8,24 11,25 14,26 12,28 17,28 21,25 24,25 24,22|s:7,22 11,23 10,25 13,25 14,27 16,26 19,25 23,24|z:13,22 10,26 18,27 23,20")
]
def type_mark(raw):
 z=im(32,32)
 for part in raw.split('|'):
  k,c=part.split(':');point(z,k,*coords(c))
 return z
# Explicit character cels. Speck cels outside this main sprite have independent trajectories.
hungry_pat=[
"""....llsssslll.... ...lszzzszslsll.. ..lszqllllqqzsl.. .lszqzwsqwszqzll. lsqzzwpzqwpzqslsl lsqzzwwwzwwwzqssl lszzszzzzzzszzssl lszzqppppppqzzssl .lszzqzpprqzzssl. ..lszlzzzlzzsll.. ...llsssssslll...""",
"""....lsssssll..... ...lszzzszssll... ..lszqlllqqzzsl.. .lszqzwszwszqzll. lsqzzwpzzwpzqslsl lsqzzwwwzwwwzqssl lszzszlzlzlszzssl lszzqppppppqzzssl .lszzqzzrrqzzssl. ..lszlzzzlzzsll.. ...llsssssslll...""",
"""...llssssslll.... ..lszzzzzzzsl.... .lszqllllllzsl... lsqzsslslslsqzl.. lsqzzqpzqpzqzzll. lszzqzwwwwzqzssl. lszzlzzzzzzzsssl. .lszzqppppqzzssl. ..lszqzzzzzqsll.. ...lszlllzssll... ....llssssll.....""",
"""....llssssslll... ...lszszszszssl.. ..lszqllllqqzsl.. .lszqzwszwszqzll. lsqzzwpzzwpzqslsl lsqzzwzwzwzqzqssl lszzszzzzzzszzssl lszzqpppprpqzzssl .lszzqzrrrqzzssl. ..lszlzzzlzzsll.. ...llsssssslll...""",
"""....llssssslll... ...lszzzzzzsll... ..lszqlllqzzl.... .lszzwpzwpzzsl... lszzswwzwwzszzl.. lszzlqqqqqzzssl.. lszzpwwpwppzzssl. lszzppprrrpzzssl. .lszzqrrrqzzzssl. ..lszzqqqzzssll.. ...llssssssll....""",
"""....lsssssssll.... ...lszzzzzzzsll... ..lszqllllqzzsl... .lszzwpzwpzzsll... lszzlwwzwwlzzsll.. lszzqpppppqzzsll.. lszzppwppwppzzsll. lszzppprrpppzzsll. lszzppprrrppzzsll. .lszzqrrrrqzzsll.. ..lszzzqqzzzsll... ...llsssssssll....""",
"""...llsssssssllll.. ..lszzzzzzzssssl.. .lszqllllqqzzssl.. lszzwppzwppzzsll.. lszzqppppppqzzsll. lszzpwwppwppzzsll. lszzppprrrppzzsll. lszzpprrrrrpzzsll. lszzqrrrprrqzzsll. .lszzzqqqqqzzsll.. ..lszzzzzzzzsll... ...llsssssslll....""",
"""....llssssslll... ...lszzzzzzssll.. ..lszqllllqzzsl.. .lszzsszsszzsll.. lszzqwzzwqzzsll.. lszzlzzzzrzzsll.. lszzqpppppqzsll.. lszzqqrrrqqzsll.. .lszzqrrrqzzssl.. ..lszzzqqzzzsll.. ...llsssssslll...""",
"""....llsssssll..... ...lszzzzzzssll... ..lszqllllqzzsll.. .lszzsszsszzzsll.. lszzqwzzwqzzzzsll. lszzlzzzzlzzzzsll. lszzzzqlqzzzzzsll. lszzqpppppqzzzsll. lszzqzrrrzqzzzsll. .lszzzqqqzzzzsll.. ..lszzzzzzzzsll... ...llsssssssll....""",
"""....llsssssll..... ...lszzzzzzssll... ..lszqllllqzzsll.. .lszzqzzqzzzzsll.. lszzqzsszqzzzzsll. lszzlzzzzlzzzzsll. lszzzzqlqzzzzzsll. lszzqprrrpqzzzsll. lszzqzzrzzqzzzsll. .lszzzqqqzzzzsll.. ..lszzzzzzzzsll... ...llsssssssll...."""
]
hungry=[]
for i,pat in enumerate(hungry_pat):
 z=tex(32,32,pat,7,10 if i<4 else 9);point(z,'z',(8+i%4,8),(21+i%4,22),(24,11+i%3))
 hungry.append(z)
pop_points=[
 ['16,12 16,13 16,14 16,15 16,16 16,17 16,18 16,19 16,20 12,16 13,16 14,16 15,16 17,16 18,16 19,16 20,16','15,15 16,15 16,16 17,16 16,17'],
 ['16,8 16,9 16,10 8,16 9,16 10,16 22,16 23,16 24,16 16,22 16,23 16,24 11,11 21,11 11,21 21,21','13,15 14,14 15,13 16,13 17,13 18,14 19,15 19,16 19,17 18,18 17,19 16,19 15,19 14,18 13,17 13,16'],
 ['16,6 6,16 26,16 16,26 8,9 23,8 24,24 9,24 10,14 20,22','12,11 13,10 15,10 17,10 19,11 21,13 22,15 21,18 20,20 18,21 16,22 13,21 11,19 10,18 10,16'],
 ['16,4 3,16 29,15 16,28 6,7 25,7 25,26 7,27','10,10 12,8 17,8 20,9 22,10 24,13 24,16 23,20 19,23 16,24 11,23 8,21 8,17 8,14'],
 ['16,3 4,17 28,16 16,29 6,6 24,6 26,25 6,25','9,11 18,7 24,11 22,22 12,25 8,20'],
 ['5,17 26,16 24,7 7,24 14,27','19,8 22,21 10,23'],
]
pop=[]
for i,(outline,bright) in enumerate(pop_points):
 z=im(32,32);point(z,str(max(1,5-i)),*coords(outline));point(z,str(max(2,7-i)),*coords(bright));pop.append(z)
cursor_base="""ggg......ggg
g..........g
g..........g
............
............
............
............
............
............
g..........g
g..........g
ggg......ggg"""
cursor_cores=[
"""..j.. .jxj. jxcxj .jxj. ..j..""",
"""..h.. .ywy. ywgwy .ywy. ..h..""",
"""....t ...tj t.tj. ttj.. .j...""",
"""..y.. .yhy. ..h.. .ygy. ..g.."""]
cursors=[]
for i,pat in enumerate(cursor_cores):
 q=glyph(cursor_base,2,2);a(q,pat,5,5)
 if i==2:point(q,'c',(2,2),(13,13))
 if i==3:point(q,'h',(2,3),(13,12))
 cursors.append(q)
ring_specs=[
("15,2 22,4 27,10 29,16 27,22 22,27 16,29 9,27 4,22 2,16 4,9 10,4 15,2","10,4 15,2 19,3|27,15 29,16 27,20|17,29 13,28 11,27"),
("16,4 22,6 25,10 27,16 25,22 21,25 16,27 10,25 6,21 4,16 6,10 10,6 16,4","11,6 16,4 21,6|25,11 27,16 25,21|20,25 16,27 12,25"),
("15,6 22,8 25,15 23,21 20,24 15,25 9,23 7,19 6,14 8,9 15,6","9,9 14,6 17,6|24,14 25,15 24,19|18,24 15,25 11,24"),
("16,8 21,9 24,15 22,21 17,23 11,22 8,17 8,13 11,10 16,8","11,10 15,8 18,8|23,14 24,15 23,19|17,23 13,23 11,22"),
("16,10 20,12 22,16 20,20 16,22 11,20 10,16 12,12 16,10","12,12 16,10 19,11|21,15 22,16 20,19|16,22 13,21 11,20"),
("16,12 19,13 20,16 18,19 15,20 12,18 12,15 14,13 16,12","14,13 16,12 18,13|20,15 20,17 18,19|15,20 13,19")
]
minigame=[]
for path,arc in ring_specs:
 z=im(32,32);stroke(z,'t',coords(path),2)
 for seg in arc.split('|'):stroke(z,'v',coords(seg))
 point(z,'g',(16,16));minigame.append(z)
motif_patterns=[
"""..1.. .135. 13571 .145. ..1..""",
"""...1. ..35. .3571 1341. .1...""",
"""..11.. .1351. 135751 .1441. ..11..""",
"""..1.. .141. 13471 .155. ..1.."""
]
for i,p in enumerate(motif_patterns):
 z=tex(32,32,p,13,13);point(z,'3',(11+i,18),(19,11+i));minigame.append(z)
for pat in ('......h. .....hh. ....hhy. ...hhy.. h.hhy... hhhyo... .gyo.... ..o.....','hh....hh .eh..he. ..ehhe.. ...ee... ...ee... ..ehhe.. .eh..he. hh....hh'):
 minigame.append(tex(32,32,pat,12,12))
spark=[
"""...h... ...w... ..ywy.. hywwwyh ..ywy.. ...w... ...h...""",
"""....h.... ....w.... ....w.... ...ywy... hwwwwwwwh ...ywy... ....w.... ....w.... ....h....""",
"""....h.... .h..w..h. ....h.... ...ywy... hwhywyhwh ...ywy... ....h.... .h..w..h. ....h....""",
"""..h.....h. .....y.... .......... ....y..... .y.ywy..h. ....y..... .......... .h...y.... .........h""",
"""y.......h. ....y..... .......... .....h.... ..h.....y. .......... ....y..... .h........ .......y..""",
""".......... .y.......h .......... .....y.... .......... .......... .......... h......... .......g.."""
]
sparks=[glyph(p,3,3) for p in spark]
witch=[
""".....y.... ....yh.... ....wyo... ...hwhg... ...wwhgy.. ..ywwhyo.. ..ywwhyg.. .oywhyyg.. ..oyygg... ...ooo....""",
"""......g... .....yh... ....ywh... ....whgo.. ...hwwyg.. ..owwwhyo. .oywwwhyg. ..oyhhyg.. ...oygg... ....o.....""",
"""...g...... ...hy..... ...hwy.... ..yhwhg... ..hwwhyg.. .oywwhgy.. .oywhhg... ..oyyg.... ...oy..... ....o.....""",
""".....o.... ....gh.... ....yh.... ...hwhy... ..ywwhyo.. ..ywwwhg.. .oywwhygo. ..oyhygo.. ...oyg.... ....o....."""
]
witches=[]
for i,p in enumerate(witch):
 z=glyph(p,3,2);point(z,'y',(4+i%3,10-i),(11-i%2,4+i%3));point(z,'g',(11,12-i));witches.append(z)
murk_patterns=[
"""...n...nn. ..nns.nn.. .nslzsnns. nnlslsslnn nlzlllsnsn .nlslssnn. nnsslsn... ..nnnn....""",
"""..n...nn.. .nsn.nsn.. nsllnnsln. nlzlslzlss .slnlssnln .nsslzssn. ..nslsnn.. ...nnn....""",
"""...nn....n ..nssn.nn. .nlslsssnn nsllzlslsn nnsssnnlsn .nsnlslnnn ..nnssnn.. ....nn....""",
"""..nnn..... .nssn...n. nslzsn.ns. nsllssllsn .sslzsslsn .nslssnnn. ..nlsnn... ...nn.....""",
"""...nn..... ..nnl....n ..nln...nl ...l..nln. .nnn...n.. nn...nn... n...nln... ....nn....""",
"""....nn.... ...nln..n. ...nn..nln ..nn..nln. .nn....n.. nn..nn.... ....nln... ...nn.....""",
"""..nn....n. ..nln..nln ..nn....ln .....nln.. ....nln... .nn..n...n nln....nn. .n.....n..""",
""".....nn... ....nln... ..nn..n... .nln...nn. .nn....nln ....nn.n.. ...nln.... ...nn....."""
]
murks=[glyph(p,3 if i%2 else 2,5 if i<4 else 3) for i,p in enumerate(murk_patterns)]


packs=[
(1,'seers-lens',[lens],1,['lens'],0),
(2,'almanac',[book],1,['bound guide'],0),
(3,'wellspring',[swell(st,i,t) for t,arr in enumerate((small,medium,large)) for i,st in enumerate(arr)],8,[f'{n} {i}' for n in ['small','medium','large'] for i in range(1,9)],1),
(4,'wellspring-types',[type_mark(s) for _,s in type_patterns],4,['radiant','gloom','flickering','murky'],0),
(5,'wellspring-hungry',hungry,10,['idle 1','idle 2','idle 3','idle 4','chomp 1','chomp 2','chomp 3','chomp 4','full 1','full 2'],0),
(6,'wellspring-pop',pop,6,[f'burst {i}' for i in range(1,7)],1),
(8,'lost-page',[page],1,['torn lore page'],0),
(9,'almanac-frame',[frame_book()],1,['open-cloth-bound-book nine-slice'],0),
(10,'almanac-chapters',chapters,8,['eye','wand','cauldron','golem','workbench','altar','jar','star door'],0),
(11,'scan-cursor',cursors,4,['ready','new','already scanned','busy'],0),
(12,'scan-minigame',minigame,12,[f'closing ring {i}' for i in range(1,7)]+[f'mote {i}' for i in range(1,5)]+['hit','miss'],[6,7,8,9]),
(13,'scan-sparkle',sparks,6,[f'success {i}' for i in range(1,7)],0),
(24,'witchlight',witches,4,[f'flame {i}' for i in range(1,5)],0),
(70,'murk',murks,8,[f'floor patch {i}' for i in range(1,5)]+[f'haze {i}' for i in range(1,5)],0)]
def tint(z,rgb):
 q=im(*z.size)
 for x,y in [(x,y) for y in range(z.height) for x in range(z.width) if z.getpixel((x,y))[3]]:
  p=z.getpixel((x,y))[0];q.putpixel((x,y),tuple(round(c*p/255) for c in rgb)+(255,))
 return q
def preview():
 # Two simulation cards, not reused game assets.
 bg=Image.new('RGBA',(1552,1060),'#251f2c');d=ImageDraw.Draw(bg)
 def ft(n,b=False):return ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),n)
 def txt(x,y,s,n=18,b=False,col='#f6dbc0'):d.text((x,y),s,font=ft(n,b),fill=col)
 def put(z,x,y,s=4):
  bg.alpha_composite(z.resize((z.width*s,z.height*s),N),(x,y))
 def box(x,y,w,h,color):
  d.rounded_rectangle((x,y,x+w,y+h),radius=11,fill=color,outline='#70526a',width=2)
 txt(35,22,'THAUMATURGE  /  THE WIZARD’S STILLROOM',20,True,'#e9ad69')
 txt(33,56,'Sight, books & wild magic',44,True);txt(35,115,'Native sprites  /  nearest-neighbor enlargement  /  original meadow and forest value tests',19)
 box(35,157,725,318,'#668248');box(790,157,725,318,'#354044')
 presentations=[('DAY GRASS',35,'#9db86a','#516e3e'),('DARK FOREST',790,'#465655','#344046')]
 for label,x,hi,lo in presentations:
  for m,n in [(45,35),(85,45),(116,24),(172,53),(220,38),(265,24),(330,47),(400,24),(430,54),(495,35),(625,43),(680,20)]:
   d.line((x+m,397+n%24,x+m+14,394+n%24),fill=hi,width=2)
   d.line((x+m-20,364+n%21,x+m-5,365+n%21),fill=lo,width=2)
  txt(x+19,169,label,16,True,'#fff1ce')
  for i,arr in enumerate((small,medium,large)):
   put(tint(swell(arr[(2+i)%8],(2+i)%8,i),(161,239,207)),x+38+i*163,218,4)
  put(hungry[6],x+530,219,4)
  for i,t in enumerate(('SMALL','MEDIUM','LARGE','HUNGRY')):
   txt(x+75+163*i,366,t,15,True,'#fff1ce')
  txt(x+22,430,'1× CHECK:',14,True,'#fff1ce')
  for i,arr in enumerate((small,medium,large)):put(tint(swell(arr[2],2,i),(161,239,207)),x+105+44*i,417,1)
  put(hungry[6],x+246,415,1);put(witches[1],x+288,422,1);put(murks[1],x+315,422,1)
 box(35,495,1480,211,'#493749')
 txt(55,509,'TOOLS, PAPER & CHAPTERS',17,True)
 for i,z in enumerate([lens,book,page]+chapters):
  put(z,49+82*i,552,4);put(z,76+82*i,635,1)
 put(packs[7][2][0],1023,508,4)
 txt(1235,611,'OPEN ALMANAC / 4×',14,True)
 box(35,726,1480,285,'#413347')
 txt(54,739,'SCAN TIMING  /  READY • NEW • SCANNED • BUSY',17,True)
 for i,z in enumerate(cursors):put(z,48+i*68,781,4)
 for i,z in enumerate(minigame[:6]):put(z,327+i*62,781,2)
 for i,z in enumerate(minigame[6:]):put(z,700+i*58,781,2)
 for i,z in enumerate(sparks):put(z,1060+i*62,781,3)
 txt(55,859,'WILDLIFE MARKS • POP • WITCHLIGHT • SOFT MURK',16,True)
 for i,(_,s) in enumerate(type_patterns):put(type_mark(s),46+i*70,893,2)
 for i,z in enumerate(pop):put(z,328+i*63,894,2)
 for i,z in enumerate(witches):put(z,720+i*52,897,3)
 for i,z in enumerate(murks):put(z,945+i*67,897,3)
 bg.convert('RGB').save(P/'sight-production-preview.png',optimize=True)
def main():
 assert sorted(n for n,*_ in packs)==[1,2,3,4,5,6,8,9,10,11,12,13,24,70]
 dst=P/'candidate'; dst.mkdir(exist_ok=True)
 files={}
 for row,n,frames,cols,order,t in packs:
  assert len(frames)==len(order) and len(frames)%cols==0
  w,h=frames[0].size
  out=im(w*cols,h*(len(frames)//cols))
  for i,z in enumerate(frames):
   assert z.size==(w,h) and z.getbbox() and z.mode=='RGBA'
   assert set(z.getchannel('A').get_flattened_data())<={0,255}
   if t==1 or isinstance(t,list) and i in t:assert all(r==g==b for r,g,b,a in z.get_flattened_data() if a),(n,i)
   out.paste(z,((i%cols)*w,(i//cols)*h))
  assert len(set(z.tobytes() for z in frames))==len(frames),(n,'duplicate')
  p=dst/(n+'.png');out.save(p,optimize=True)
  with Image.open(p) as q:assert q.mode=='RGBA' and q.size==out.size and q.tobytes()==out.tobytes() and 'icc_profile' not in q.info
  files[p.name]=dict(row=row,size=list(out.size),cell=[w,h],cols=cols,rows=len(frames)//cols,order=order,tintable='all' if t==1 else t if isinstance(t,list) else False,sha256=hashlib.sha256(p.read_bytes()).hexdigest())
 info={'art_direction':'The Wizard’s Stillroom V02','scope':'Sight (excluding shared essence icons), wild wellsprings, witchlight and murk','files':files,'source':'source/draw_sight.py','preview':'sight-production-preview.png','stage_only':True}
 (P/'sight-manifest.json').write_text(json.dumps(info,indent=2,ensure_ascii=False)+'\n',encoding='utf8')
 preview()
 print('Verified',len(files),'native PNGs and',sum(len(v['order']) for v in files.values()),'unique authored cels.')
if __name__=='__main__':main()

