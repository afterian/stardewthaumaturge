"""Original native-pixel Elderwood/Moonwood. No reference or V2 pixels used."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
from math import hypot
import json
P=Path(__file__).resolve().parent
O=P/'sprites';O.mkdir(exist_ok=True)
SEASONS=('spring','summer','fall','winter')
pals={
 'elderwood':{
 'bark':'352637 634035 8a5640 b97a47 dba659 f3bf68',
 'spring':'243e32 35563d 50764a 72964e abc560 e5d884',
 'summer':'223b30 31583a 48783d 71a64b a6c758 e2cd73',
 'fall':'4e302e 784135 9b5939 c27843 e7a052 f5cc73',
 'winter':'414358 64677f 9292a6 aaabba cdd1d2 f0ebdb',
 },
 'moonwood':{
 'bark':'34334c 525474 777d9c 9da6bb c1c5ce e4dedc',
 'spring':'26394b 385162 52777d 78a399 acbca8 d8d7c3',
 'summer':'23384b 304e65 48738f 6698ad 9db9c3 d6d7d2',
 'fall':'3e3352 5c4d73 7a6897 9d85ad c7a9c6 e4cad5',
 'winter':'34364e 4e5a77 78879d a8b3c3 cbd3d9 e4ece8',
 }}
def colors(p):return ['#'+x for x in p.split()]
def im(w,h):return Image.new('RGBA',(w,h))
def poly(d,p,c):d.polygon([(round(x),round(y)) for x,y in p],fill=c)
def line(d,p,c,w=1):d.line([(round(x),round(y)) for x,y in p],fill=c,width=w)
def pebble(d,x,y,c):
    w,h=d._image.size
    if 0<=x<w and 0<=y<h:d.point((x,y),fill=c)
def patch(d,p,c):poly(d,p,c)
def stroke(d,points,width,b):
    # Variable width ribbon, step-walked at native pixel centers.
    left=[];right=[]
    for i,(x,y) in enumerate(points):
        u,v=points[max(0,i-1)];a,c=points[min(len(points)-1,i+1)]
        k=max(.1,hypot(a-u,c-v));nx=(c-v)/k;ny=(u-a)/k
        left.append((x+nx*width[i],y+ny*width[i]))
        right.append((x-nx*width[i],y-ny*width[i]))
    patch(d,left+right[::-1],b[0])
    def mix(a,bb,t):return ((1-t)*a[0]+t*bb[0],(1-t)*a[1]+t*bb[1])
    patch(d,[mix(a,c,.20) for a,c in zip(left,right)]+[mix(a,c,.82) for a,c in zip(left,right)][::-1],b[1])
    patch(d,[mix(a,c,.35) for a,c in zip(left,right)]+[mix(a,c,.72) for a,c in zip(left,right)][::-1],b[2])
    line(d,[mix(a,c,.65 if d._image.height<50 else .58) for a,c in zip(left,right)][1:-1],b[3])
def leaf(d,a,z,w,c,flip=1,vein=True):
    x,y=a;t,u=z;k=hypot(t-x,u-y); px=(y-u)/k*flip; py=(t-x)/k*flip
    def q(f,h):return (x+(t-x)*f+px*w*h,y+(u-y)*f+py*w*h)
    patch(d,[q(f,h) for f,h in [(0,0),(.22,.66),(.48,1),(.62,.93),(.72,.69),(.92,.26),(1,0),(.74,-.45),(.58,-.67),(.39,-.58),(.19,-.25)]],c[0])
    patch(d,[q(f,h) for f,h in [(.13,.02),(.35,.61),(.51,.74),(.68,.62),(.90,.13),(.67,-.24),(.48,-.36),(.31,-.26)]],c[2])
    patch(d,[q(f,h) for f,h in [(.21,.09),(.42,.54),(.64,.54),(.83,.19),(.61,.12),(.44,-.08),(.33,-.13)]],c[3])
    if vein:
        line(d,[q(.31,0),q(.48,.07),q(.72,.16)],c[4])
        if w>3.8:
            line(d,[q(.49,.08),q(.54,.46)],c[3])
            pebble(d,*[round(v) for v in q(.59,.20)],c[5])
def snow(d,x,y,w,c):
    patch(d,[(x,y+2),(x+2,y),(x+w-3,y),(x+w-1,y+2),(x+w-2,y+3),(x+2,y+3)],c[2])
    line(d,[(x+2,y+1),(x+w-3,y+1)],c[4])
def grown(spec,season):
    a=im(48,96);d=ImageDraw.Draw(a); p=pals[spec]; b=colors(p['bark']); f=colors(p[season]); winter=season=='winter'
    if spec=='elderwood':
        branch=[
         ([(23,87),(21,73),(22,59),(19,48),(13,39),(9,30),(9,22),(12,18)],[4,4,3,3,2,1.5,1,.3]),
         ([(22,69),(27,59),(31,51),(35,47),(42,44),(45,38)],[4,3,2.3,2,1.2,.3]),
         ([(22,61),(18,55),(13,55),(9,58),(9,63),(11,66),(14,65),(15,62)],[3,2,1.7,1.6,1.2,1.1,.8,.4]),
         ([(22,60),(24,44),(23,35),(27,25),(29,15),(34,11)],[4.8,4,3.3,2.3,1.6,.4]),
         ([(24,36),(22,28),(23,19),(21,11),(17,7)],[2.5,1.7,1.5,1,.3]),
         ([(29,23),(33,21),(40,22),(44,19)],[1.8,1.4,1,.3])]
        for points,w in branch:stroke(d,points,w,b)
        stroke(d,[(23,90),(24,82),(23,73),(23,62),(25,51),(23,40),(25,33)],[5.4,4.6,4.7,4.7,4.0,3.6,1.8],b)
        patch(d,[(8,93),(14,91),(19,86),(20,82),(28,83),(30,88),(34,90),(40,93),(35,94),(29,93),(25,94),(20,93),(15,94)],b[0])
        patch(d,[(10,93),(16,91),(22,86),(23,82),(25,82),(25,90),(28,90),(29,87),(32,91),(37,93),(32,93),(27,92),(25,93),(20,92),(16,93)],b[2])
        line(d,[(14,92),(20,91),(24,87),(24,79),(22,75),(22,69)],b[3])
        line(d,[(27,88),(26,83),(27,77),(27,70)],b[1])
        line(d,[(21,77),(20,72),(21,68),(21,64),(22,61)],b[4])
        line(d,[(25,77),(24,74),(25,71),(26,70),(27,72),(25,74)],b[1])
        if not winter:
            # Individually keyed leaf clusters with windows in between tiers.
            for base,tips in [
                ((13,36),[(2,27,4),(3,37,3.8),(4,43,4),(12,46,3.6),(17,41,3.4),(15,23,4.2),(8,21,3.8)]),
                ((22,24),[(10,13,4),(14,7,4),(21,4,4.8),(29,5,4),(34,9,3.8),(35,17,4),(25,29,4),(15,30,3.8)]),
                ((34,32),[(45,22,5),(46,28,4),(47,36,4),(42,44,4.7),(34,42,3.6),(28,37,4),(30,20,4.3),(40,16,4.6)]),
                ((13,56),[(4,51,3),(2,55,3),(6,61,3.3),(15,62,3.2),(18,55,3.5)]),
                ((38,49),[(46,46,3.2),(47,51,3),(44,56,3.5),(37,57,3.8),(33,53,2.8)])]:
                for i,(x,y,w) in enumerate(tips):leaf(d,base,(x,y),w,f,-1 if i%3==1 else 1)
            for x,y,z in [(8,38,6),(30,31,6),(38,40,9),(16,56,5),(17,23,4)]:
                line(d,[(x,y),(x-1,y+3),(x,y+z)],f[1]);pebble(d,x,y+1,f[3]);pebble(d,x,y+z,f[2])
            # Broken clinging moss ribbons, not a uniform trunk overlay.
            m = ('#63573c','#8f713c','#bc9b4f') if season=='fall' else ('#45543c','#617748','#83914e')
            for strand in [
                [(22,57),(20,60),(20,63),(19,65),(19,68),(18,66),(18,62),(20,58)],
                [(28,69),(26,72),(26,76),(25,78),(25,74),(26,71)],
                [(25,47),(27,49),(26,53),(26,56),(24,54),(24,50)],
                [(14,87),(17,86),(21,88),(20,90),(16,89),(13,91),(11,91)]]:
                patch(d,strand,m[0])
                line(d,strand[:4],m[1])
                pebble(d,*strand[1],m[2])
            if season=='spring':
                for x,y in [(14,8),(8,21),(34,9),(4,43),(44,48)]:
                    line(d,[(x,y),(x+1,y)],'#dbcc85')
            if season=='fall':
                for x,y in [(4,46),(6,49),(42,59)]:
                    pebble(d,x,y,f[3]);pebble(d,x+1,y+1,f[2])
            for x,y in [(8,35),(10,39),(20,18),(19,24),(29,23),(37,32),(38,35),(44,48),(9,56),(13,53),(33,28)]:
                pebble(d,x,y,f[4]);pebble(d,x+1,y+1,f[3])
        else:
            for x,y,w in [(10,17,8),(7,28,6),(16,7,7),(24,17,6),(29,12,10),(37,19,8),(36,45,7),(43,38,5),(9,55,9),(17,90,9),(27,90,8)]:
                snow(d,x,y,w,f)
    else:
        # Tall candelabra crown of paired fiddlehead branches. Center left calm,
        # with an upper-middle pocket around (24,30) for the gameplay wellspring.
        trunk=[(23,90),(25,80),(24,70),(25,59),(23,47),(23,36),(27,26),(28,17),(27,12)]
        stems=[
          ([(23,68),(17,61),(12,56),(8,51),(8,45),(11,41),(15,41),(17,45),(16,49),(13,50),(11,47),(13,44),(15,46)],[3.1,2.8,2.3,2,2,2,2,1.8,1.5,1.3,1.1,1,.35]),
          ([(25,54),(31,48),(36,42),(38,35),(38,29),(40,24),(44,23),(46,26),(45,30),(42,31),(41,28),(43,27)],[2.9,2.6,2.3,2,1.8,1.7,1.7,1.5,1.4,1.2,1,.3]),
          ([(23,39),(18,31),(16,25),(12,20),(7,19),(4,16),(3,12),(5,8),(10,7),(13,9),(13,13),(10,15),(8,13),(9,11)],[2.6,2.4,2.1,1.9,1.8,1.7,1.7,1.6,1.6,1.4,1.3,1.1,.8,.35]),
          ([(27,24),(28,16),(27,10),(28,7),(31,4),(36,4),(39,7),(38,11),(35,13),(32,11),(32,8),(35,7),(36,9)],[2.0,2.2,2.0,1.8,1.8,1.8,1.6,1.5,1.4,1.1,1.1,.8,.3])]
        for stem,wid in stems:stroke(d,stem,wid, b if winter else [b[0],f[1],f[2],f[3],f[4],f[5]])
        stroke(d,trunk,[3.9,3.8,3.7,3.7,3.1,2.9,2.6,1.9,1],b)
        patch(d,[(13,94),(16,91),(20,88),(21,84),(28,85),(28,89),(30,91),(35,93),(29,94),(24,93),(20,94)],b[0])
        patch(d,[(15,93),(21,90),(23,84),(25,84),(25,90),(29,91),(31,93),(25,92),(22,93)],b[3])
        line(d,[(22,90),(24,84),(24,76),(23,71),(24,67),(23,62)],b[4])
        line(d,[(26,83),(26,80),(25,75),(26,67),(26,60),(25,53)],b[1])
        if not winter:
            sets=[
             ((22,31),[(16,20,2.5),(14,27,3),(16,34,3.5),(13,36,2.4)]),
             ((15,24),[(7,21,2.8),(6,26,2.6),(11,30,2.4)]),
             ((37,39),[(32,33,2.8),(34,28,2.7),(42,36,3.6),(47,33,2.2)]),
             ((32,48),[(41,45,3.1),(44,48,2.8),(39,52,3.1),(32,42,2.5)]),
             ((17,60),[(9,57,2.5),(4,55,2.2),(6,60,2.3),(11,64,2.9)]),
             ((22,66),[(17,65,2.6),(13,68,2.1),(17,71,2.4)]),
             ((28,20),[(19,18,2.6),(20,14,2.6),(24,10,2.5),(34,17,2.4),(40,16,2.5)])]
            for base,tips in sets:
                # Overlapping shell of close-set, slender leaflets.
                for i,(x,y,w) in enumerate(tips):leaf(d,base,(x,y),w,f,-1 if i%2 else 1)
            for x,y in [(11,41),(14,42),(9,48),(8,14),(9,7),(34,4),(43,24),(45,25),(39,32),(13,69),(40,45)]:
                pebble(d,x,y,f[4])
            for x,y in [(21,61),(24,51),(24,42),(27,29),(25,73),(26,79),(21,89)]:pebble(d,x,y,b[4])
        else:
            for x,y,w in [(4,7,8),(10,19,5),(18,30,5),(28,4,8),(35,8,5),(40,23,7),(35,41,7),(9,40,7),(8,53,6),(21,88,8)]:
                snow(d,x,y,w,f)
    return a
def small(spec,season,stage):
    a=im(16,32);d=ImageDraw.Draw(a);p=pals[spec];b=colors(p['bark']);f=colors(p[season]);win=season=='winter';e=spec=='elderwood'
    if stage=='seed':
        if e:
            patch(d,[(4,26),(5,25),(10,25),(12,27),(11,30),(6,30),(4,28)],b[0]);line(d,[(6,26),(9,26),(11,27)],b[4]);line(d,[(5,28),(7,28),(8,29)],b[2])
        else:
            patch(d,[(5,28),(6,26),(9,25),(11,26),(11,28),(9,30),(6,30)],b[0]);line(d,[(6,28),(8,26),(10,27),(8,28)],b[4]);pebble(d,7,29,b[2])
    elif stage=='stump':
        patch(d,[(1,29),(5,25),(5,19),(4,17),(5,15),(10,14),(13,16),(13,25),(15,29),(12,30),(9,28),(6,30),(2,30)],b[0])
        patch(d,[(3,29),(6,25),(6,18),(10,17),(12,19),(12,26),(14,29),(10,27),(8,28),(6,29)],b[2]);line(d,[(7,28),(8,25),(7,24),(8,19)],b[3])
        patch(d,[(5,17),(7,15),(10,15),(12,16),(11,18),(7,18)],b[4]);line(d,[(7,17),(10,16),(11,17)],b[2])
        if win:snow(d,4,13,7,f)
    else:
        shoot=stage=='sprout';sap=stage=='sapling'
        if e:
            pts= [(8,29),(8,25),(7,21),(8,20)] if shoot else ([(8,30),(8,25),(8,22),(7,19),(8,17)] if sap else [(8,30),(7,26),(8,20),(7,16),(8,11),(8,6)])
            stroke(d,pts,([.9,.7,.6,.2] if shoot else ([1.7,1.5,1.2,.9,.3] if sap else [2.3,1.6,1.4,1.3,1.2,.4])),b)
            if not win:
                groups=[((8,24),[(3,22,1.8),(13,19,2.1)])] if shoot else ([((8,20),[(3,17,2.5),(5,23,1.8),(13,17,2.3)])] if sap else [((8,11),[(2,7,2.3),(5,5,2.6),(11,3,2.6),(14,7,2.8),(13,12,2.2)]),((7,17),[(2,15,2.0),(4,20,1.8),(14,16,2.1)])])
                for anchor,tips in groups:
                    for x,y,w in tips:leaf(d,anchor,(x,y),w,f)
            elif not shoot:snow(d,5,18 if sap else 10,6,f)
        else:
            pts=[(8,30),(8,26),(7,23),(6,21),(7,19),(9,19),(10,21),(8,22),(8,20)]
            if sap:pts=[(8,30),(9,25),(8,22),(8,19),(10,17),(12,17),(13,19),(11,21),(10,20),(11,19)]
            if not shoot and not sap:pts=[(8,30),(8,24),(9,18),(8,13),(7,9),(8,6),(10,4),(13,5),(14,7),(13,9),(11,9),(10,7),(12,6)]
            stroke(d,pts,[1.5 if i<3 else 1.2 if i<len(pts)-2 else .45 for i in range(len(pts))],b if win else [b[0],f[1],f[2],f[3],f[4],f[5]])
            if not shoot:
                anchor=(8,25 if sap else 21)
                stroke(d,[anchor,(5,anchor[1]-3),(3,anchor[1]-4),(2,anchor[1]-2),(4,anchor[1]-1)],[1.1,1,.8,.7,.35],b)
                if win:snow(d,2,anchor[1]-5,5,f)
                else:leaf(d,anchor,(3,anchor[1]+1),1.5,f)
    return a
def debris(spec,season):
    a=im(16,16);d=ImageDraw.Draw(a);p=pals[spec];f=colors(p[season]);b=colors(p['bark'])
    if season=='winter':
        snow(d,1,2,5,f);line(d,[(8,11),(11,9),(13,7)],b[2],2);pebble(d,11,14,f[4])
    elif spec=='elderwood':
        leaf(d,(1,6),(6,2),1.9,f);leaf(d,(10,12),(14,8),2.0,f);leaf(d,(2,12),(5,14),1.0,f)
    else:
        leaf(d,(1,5),(6,2),1.3,f);leaf(d,(9,11),(14,7),1.6,f);leaf(d,(4,14),(8,12),1.2,f)
    return a
def validate(i):
    assert i.size==(48,160) and i.mode=='RGBA'
    A=i.getchannel('A');assert set(A.get_flattened_data())=={0,255}
    for x,y,w,h in [(0,0,48,96),(0,96,16,32),(16,96,16,32),(32,96,16,16)]+[(x,144,16,16) for x in (0,16,32)]:
        assert A.crop((x,y,x+w,y+h)).getbbox()
    assert not A.crop((0,128,48,144)).getbbox()
    assert not A.crop((32,112,48,128)).getbbox()
    assert A.crop((0,0,48,96)).getbbox()[3]==95
def render():
    board=Image.new('RGB',(1010,1040),'#2b2735');d=ImageDraw.Draw(board)
    def font(n,b=False):
        try:return ImageFont.truetype('segoeuib.ttf' if b else 'segoeui.ttf',n)
        except OSError:return ImageFont.load_default(size=n)
    ink='#ffebcc'; sub='#e3d1b9'
    def label(x,y,s,n=19,b=False):d.text((x,y),s,font=font(n,b),fill=ink if b else sub)
    def scale(i,x,y,z):
        i=i.resize((i.width*z,i.height*z),Image.Resampling.NEAREST);board.paste(i,(x,y),i)
    label(30,20,'Elderwood & Moonwood',40,True)
    label(31,74,'V03  /  original art at 4x  /  no game sprites included',19)
    for j,k in enumerate(pals):
        y=110+j*451
        label(30,y,'ELDERWOOD  /  moss and layered broadleaves' if not j else 'MOONWOOD  /  silverwood and curled fronds',20,True)
        for l,s in enumerate(SEASONS):
            x=30+l*243
            a=Image.open(O/f'tree-{k}-{s}.png')
            d.rounded_rectangle((x,y+35,x+224,y+406),radius=11,fill=['#534b47','#565145','#564947','#4b4d58'][l])
            scale(a.crop((0,0,48,96)),x+16,y+13,4)
            label(x+12,y+406,s.title(),17,True)
            for idx,part in enumerate([(0,128,48,160),(0,96,32,128),(32,96,48,112)]):
                scale(a.crop(part),x+86+idx*44,y+392,1)
    label(30,1010,'The Moonwood branch gap leaves room for the game-rendered wellspring.',16)
    board.save(P/'Thaumaturge-Trees-V03-Review.png')
if __name__=='__main__':
    for sp in pals:
        for sea in SEASONS:
            a=im(48,160);a.paste(grown(sp,sea),(0,0));a.paste(debris(sp,sea),(32,96))
            for stage,xy in [('stump',(0,96)),('young',(16,96)),('seed',(0,128)),('sprout',(16,128)),('sapling',(32,128))]:
                a.paste(small(sp,sea,stage),xy)
            validate(a); a.save(O/f'tree-{sp}-{sea}.png')
    render()
    print('8 verified native 48x160 tree textures')

