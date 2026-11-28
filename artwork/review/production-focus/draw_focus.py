
from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import json
here=Path(__file__).parent
p={k:'#'+v for k,v in zip('XwdWbBgGtsTcaAierEfFyYhHLmnMSqQzZuvUV0123456789', '''3b2a3b 74433a 9f5d43 c2875a 8f654b c59a60 ddb57a f5dba1 2b414b 455f68 698a8e 89aaa1 a9c4b2 f4e8b3 5e474e a15549 c67462 ed9a78 f5bd8e 646643 84905b adac69 63758e 8496a8 c3cdda 3e515f 5d777c 8fb2ae d4ddbd 5d486e 806584 aa86a6 d3abbe 61504f 8b7675 b19a8a d8be9d 3a4239 5b6947 889768 bbc990 514e5a 757286 a3a2ac cbc8cd 404049 7f8290'''.split())}
p.update(dict(j='#235a7a', J='#508ba5', k='#7db9c6', K='#b1d7cc'))
# Individual master glyphs at native scale; "." is empty.
def pixels(rows,size=(16,16),at=None):
    rows=rows.replace(' ','').strip().split('/')
    w=max(map(len,rows)); h=len(rows)
    assert w<=size[0] and h<=size[1],(rows,size)
    x,y=at or ((size[0]-w)//2,(size[1]-h)//2)
    im=Image.new('RGBA',size)
    d=ImageDraw.Draw(im)
    for v,row in enumerate(rows):
        for u,k in enumerate(row):
            if k!='.': d.point((x+u,y+v),p[k])
    return im
stock={}
def add(name,labels,ims,columns=None):
    stock[name]=(labels.split('|'),ims,columns or len(ims))
def art(name,labels,maps,size=(16,16)):
    add(name,labels,[pixels(a,size) for a in maps])
art('wands','Twig|Elderwood|Moonwood|Starmetal staff',[
'..........ww/.........wWw/........wWw./.....w.wdw../.....wwdw.../......dw..../.....dw...../....dw....../...dw......./..dw......../.dw........./wX..........',
'..........gg./.........gGg./........gw.g./.......wddw../......wWwg.../.....wBw...../....wgW....../...wWw......./..wWw......../.wBw........./wBw........../Xw...........',
'.........tAaa./........taj..a/........tkaA../........tkk.../.......bgg..../......wtB...../.....wBwt...../....wbw......./...wgb......../..wBw........./.wgw........../Xb............',
'..........XgX./.........XgAgX/........XgAJgX/........XGkGgX/.........bGBX./.......XGgX.../......XgBX..../.....XgGX...../....XbG......./...XGg......../..XgX........./.XGX........../XbX.........../XX............'])
art('essence-crystals','Air|Water|Fire|Earth|Light|Shadow',[
'....ggg.../...gGGg../..gABBgg./.gABBBgBgg/gGGbbBgBbX/.gBgBBbBX./..gbbbBX../...gBXX.../....X.....',
'.....J...../....JkJ..../...Jkkj..../...JkJj..../..JkKJjj.../.JkKJJjjj../.JkJJJJjj../..jJJjjj.../...jjjj..../....jj.....',
'...r......./..ryer...../..yFer...../.yFEr..r.../.yFEr.rer../.rFEereer../..rEreer.../...reer..../....rr.....',
'......5.../.....54.../..5.543.../.54543..../.45433..../345343..../.43432..../.3432...../..32......',
'.....A...../....AiA..../..ggAAgg.../.gGAAiGg../gGAAiAggg./.ggAGgg.../...gGB...../....b......',
'.....zZzz../...zZuq.../..zZuqq.../.zZuqz..z./.Zuuqzzuz./.zuuUuUz../..zUUUz.../...zzz....'])
art('foci','Ember|Rime|Spark|Delve|Bloom|Lantern|Blink|Mason|Starfall',[
'....r....../...rFr...../...FEer..../..rFye.r.../..EFyerer../.rFEyeEer../.rEyFErr.../..reer...../..bbgb...../...bbb.....',
'....k....../...kKJ..J../.J.kKJ.kJ../..JkKkKJ.../..kKKKJ..../.kKJkKkJ.../.kJ.kJJkJ../...kKJ..J../...JjJ.....',
'.......gB../.....gGB.../....gGB..../...gGAgg.../..gGAiBGb../....gbGb.../...gGB...../..gGB....../.gB........',
'......tTb../.....taAb../..w.ttTgb../..wWttbW.../...wWb...../...wWw...../..wWw....../.wWw......./.ww..33..../....343....',
'...dEE...../..dEFr.er../...dyErEFr./.45.dErdr../.454.3.d.../..43533.45./....343454./....23243../....23.....',
'...bgg...../..gbgb...../.bGGGBb..../.gAiAGb..../.bAiAGb..../.gGGiGB..../.bAGGBb..../.wBGGBw..../..bWwb...../....t......',
'....zZA..../..zaaaAz.../.zaZZzqz.../.zZz..zUq../.zUq.zzUq../..zqqUzq.../...zzqz..../.z......../....A......',
'.....Hh..../..HHhHm..../.HmHhmM..../.hHmmMm..../...wWw...../...wWw...../..wWd....../..wWd....../..wX...MM../.....MHM...',
'......A..../.....AiA.../....GiG..../..AGAiA..../.AiAiAGg.../..AGiG...../....Bg..A../...GB...... /..Gb.......'.replace(' ','')])
art('focus-upgrades','Stronger|Thrifty|Wider|Lucky',[
'...dEe...../..dEFe..../.dEFEer.../.rEFer..../.rEer...../..brgb..../...bbb....',
'.....34..../...3543..../..3453...../.g34432..../.Gg232...../.bGGb....../..bbb......',
'...za..a.../..zZazaZ.../.zZqzZqz.../.zz.zqz..../.gbg..gb.../..b...b....',
'....gGg..../..ggAiGg.../.gAAiAGg.../.gGiAGgg.../..gGGBg..../...bgb...../....b......'])
art('wear','Wayfarer boots|Essence locket',[
'..2gg2...../.2Wbw2.22../.2dwW22Gw2./.2Www22dw2./..dwW22Ww2./.2WdWw2dw2./2WddwWwWw2./2WwwdwddWw2/22bbb22wwW2/.....222bb2',
'...bg....bg/..bg......g/.bg.......g/bg.......gb/bgg.....gb./..bgbgbgb../....bgb..../...bGBgb.../...gGicb.../...bGJGb.../....bgb....'])
for name, label,im in zip(['wayfarer-boots','essence-locket'],*stock['wear'][:2]): add(name,label,[im])
del stock['wear']
art('ward-ring','Base|Upgrade I|Upgrade II',[
'...bggb..../..bgGGgb.../.bgBg.bGb../.bgB...gb../.bgb...wb../..bgBbgw.../...bwwb....',
'...gtcb..../..bgaTgb.../.bgggtbgb../.bgB...gb../.bgb...wb../..bgGbgw.../...bwwb....',
'....A....../...gAAb..../..bgGcgb.../.bGGtcbgb../.bgB...gg../.bgb...Ab../..bgGbgw.../...bwwb....'])
art('empower-marks','Axe|Pickaxe|Hoe|Watering can|Sword',[
'.mHH.../.hHLm../..hHL../.wBhm../.Bw..A./Bw...../w......',
'.mHm.../mHLh.../HhWmH../..W.hH./.W...m./W....A.',
'..mHHH./...wHH./..W.m../.W...../W....A./w......',
'..mm.../.mkJm../mkJJj../mJJjm../.mjm.j./....k.A',
'.....HA/....HLH/...HLH./.bHLH../..Gg.../.Gw..A./bw.....'],(9,9))

art('paving','Swift|Warding',[
'tttttttttttttttt/ttsssstssssssttt/tstttsttttttsttt/tsTtssTtssTtsstt/tttTtsTtstTstttt/tssstTTTstsssstt/tstTtaTtsTtTsttt/tsttTtstTtTtsstt/tstttsttttttsttt/tssststssstssttt/ttttsttttstttttt/tsssstTtstssssst/tstTtssststTtstt/tstttttsttstttst/ttsssssttssssstt/tttttttttttttttt',
'2m2m2m2m2m2m2m2m/mtsssTsssTssst2m/2stttsstttttstm2/mtstttgtgtttsm2m/2ssttgggggtttsm2/mtsttgGBgbttsm2m/2ssttgGAgbtttsm2/mtsttggGgbttsm2m/2sstttggbttttsm2/mtsttttbtsttsm2m/2ssttttttstttsm2/mtsttTsststtsm2m/2ssttttttttttsm2/mtssssstsssssm2m/2m2m2m2m2m2m2m2m/m2m2m2m2m2m2m2m2'])
add('seers-spectacles','Down|Right|Left|Up',[
pixels(s,(20,20),at) for s,at in [
('..bgb.bgb../.btaBbgatb./.gbATbBtaB./..gbb.bgb..',(4,8)),
('gGggggb.. /.....btaB./.....bTaB./......gbb.'.replace(' ',''),(7,8)),
('..bggggGg/.Batb..../.Batb..../.bbg.....',(4,8)),
('....b...../..bbgbgb../.bg.....gb/.b.......b',(5,8))]],1)
# Shared mine substrate is intentional: deposit silhouettes and rock edges are hand-authored
# separately. Source maps are not tinted or rotated to generate the six deposits.
art('mine-rock','Air|Water|Fire|Earth|Light|Shadow',[
'.....99....../..99Hh999..../.9HHhHhm99.../9HhHhhhmm99../9HHhHmmmmm99./9hmHmmmm9999./.9mmmm99999../..99999999...',
'.....99....../...9HHh99..../..9HhHhm99.../.9HHhhmHmm9../9HHhhmmHmmm9./9hmmHmmm9999./.9mmmm99999../..99999999...',
'....999..99../.999HHh99h99./9HHhHhhhhHm99/9HhhmmmmHmm99/9HmHmmmm99999/.9mmmm99999../..99999999...',
'......999..../...99HHhm9.../..9HHhHmmh99./.9HHhHhhmHm9./9HmHhHmmmmm99/9HhHmmmmmmm99/.9mmm9999999./..99999999...',
'......99...../...999Hh9..../..9HHhHm9999./.9HHhhmHmHmm9/.9hHhHmmHmmm9/..9Hmmmm99999/...9mmm99999./....999999...',
'.....9999..../....9HHhm9.../...9HHhmHm99./.99HhHHmhmm99/9HHhHmmmmmm99/9Hmmmmmmm9999/.9mmmmm99999./..999999999..'])
art('mine-cluster','Air|Water|Fire|Earth|Light|Shadow',[
'...gGg...../...ggBb...g/.g..gBb.gGg/.ggGgBbGgbb/..ggbBgBgb./.mggbBbbhm./..mmmbmmm..',
'....J....../...JkJ...../...kKj....J/...Jkj.J.kJ/.J.JKjJkJkj/.JkJJjJKJJj/..jJJjJJJj./.mjjjmjmm../..mmmmm....',
'..rE..r.../..EFerE.../..FeerE..r/.rEeerE.Er/.FEerEEEr./..rEEEer../..mrErrm../...mmm....',
'.....5...../....543..../...543..5../..5454.543./.53453.543./.54345432../..334332.../.m23332mm../..mmmmm....',
'....A....../....G....../.A.AGg...A./.g.AAi.bBGg/.g.gGiGiGg./..gGGgGGgb./.mgbbbbgbm./..mmmbmm...',
'..zZ......./..Zuq....../.zZu....Zz./.Zuq..zzUq./.ZuzzuzUq../..zUUuUq.../.mzzqqqzm../..mmmmm....'])
a=stock.pop('mine-rock')[1]; b=stock.pop('mine-cluster')[1]
cr=[]
for rock,tip in zip(a,b):
    base=rock.copy()
    chip=tip.crop(tip.getbbox())
    base.alpha_composite(chip,(2,0))
    cr.append(base)
add('crystal-rocks','Air rock|Water rock|Fire rock|Earth rock|Light rock|Shadow rock|Air cluster|Water cluster|Fire cluster|Earth cluster|Light cluster|Shadow cluster',cr+b)
frame=Image.new('RGBA',(8,48)); d=ImageDraw.Draw(frame)
d.polygon([(2,0),(5,0),(5,3),(6,3),(6,7),(7,9),(7,43),(6,45),(6,46),(5,47),(2,47),(1,46),(1,45),(0,43),(0,9),(1,7),(1,3),(2,3)],fill=p['X'])
d.rectangle((2,2,5,7),p['b']);d.line((2,2,4,2),p['g'])
d.rounded_rectangle((1,8,6,44),2,fill=p['s'])
d.line((1,10,1,41),p['a']);d.line((6,11,6,43),p['t'])
for y in [14,22,30,38]:d.line((5,y,6,y),p['T'])
d.line((2,45,5,45),p['B']);d.line((3,46,4,46),p['w'])
fill=Image.new('RGBA',(8,48));d=ImageDraw.Draw(fill);d.rectangle((2,9,5,43),'#b5b5b5');d.line((2,9,4,9),'#ffffff');d.line((2,10,2,41),'#dddddd');d.line((5,10,5,43),'#777777')
add('essence-meter','Vial|Tintable fill',[frame,fill])
neutral=dict(p);p.update(v='#8b8b8b',u='#c5c5c5',a='#f0f0f0')
art('drain-stream','1|2|3|4|5|6',[
'a......./..u...../...uv.../.....v../.......v',
'..a...../...au.../.....uv./.u.....v/........',
'...au.../..u..av./.......v/.....v..',
'.......a/...u.au./..v....v/........',
'......../...u..a./......aa/......u.',
'......../......../......u./.......a/......v.'])
p.update(neutral)
wheel=Image.new('RGBA',(64,64));d=ImageDraw.Draw(wheel)
d.ellipse((2,2,61,61),p['X']);d.ellipse((3,3,60,60),p['b']);d.ellipse((4,4,59,59),p['B']);d.ellipse((6,6,57,57),p['X']);d.ellipse((7,7,56,56),p['t']);d.arc((4,4,59,59),185,295,p['g']);d.arc((5,5,58,58),30,103,p['w'])
for i,(x,y) in enumerate([(31,10),(45,14),(53,26),(50,41),(39,51),(24,52),(13,42),(10,28),(17,15)]):
    d.polygon([(x,y-2),(x+2,y),(x,y+2),(x-2,y)],fill=p['t'],outline=p['B'])
d.ellipse((20,20,43,43),p['X']);d.ellipse((21,21,42,42),p['b']);d.ellipse((22,22,41,41),p['s'])
d.polygon([(31,25),(33,30),(38,31),(33,33),(31,38),(29,33),(25,31),(29,30)],fill=p['B'])
d.point((31,31),p['A'])
add('focus-wheel','Selector',[wheel])

fx=[
['...e.. /..eF../..Er../...r..','...E..../..EFe.../..Fer.e./.eEreEr./.eFErEr./..erEr..','...E....../...FE..e../..EFe.e.../..FEEeEe../.eFEeErr../..Ereer.../...err....','..E....e.../.Fe......e./...e.E..e../....e..e.../.......r...'],
['..k../.kKJ./..J..','...k..../...kK.../..kKkJ../.kK.JkJ./...Jj...','.....K..../....kKJ.../.k..kKJ.k./.kKkKKJkJ./..JkKKJj../...JJj....','.....k...../.k...J...k./..J......J./....J.k..../......J....'],
['.B../.G../B...','....G../...iG../..iBG../..Gi.../.GB..../GB.....','.....G.../....iG..G/...iBG.G./.BGiG.G../..iG..B../.iB....../GB.......','...B...G./....G..../..G....../.....B.../.G.......'],
['......./......m/...hmHm/..mHmMm/.mmmmmm','....m..h./..h.m..../....m..../.m.hH.mm./..hHmmHm./.hHmmMmm./.mmmmmmmm','..h....m.../...M......h/.h...m..m../.........../...mhHhhm../.mhHmmmMmm./mmmmmmmmmmm','..m......../.....m..h../.m........./...mHhMm.../.mhmmMmhm../mmmmmmmmmm.'],
['...../..5../..4../..3..','.5...5./.45454./..345../...3.../...3...','..F..F../.EFEeFe./..eFe.../.5.4.5../..454.../...3..../...3....','..E......./.....e..E./.E......../....4.5.../...454..../....3...../....3.....'],
['..A../.GAG./..B..','...A.../...A.../.GAiAG./.GiAiG./...G.../...B...','.....A...../.....G...../..A..A..A../..GAAiAAG../.AiAiAiAiA./..GAAGGAG../..G..G..G../.....B.....','..G.....A../.......G.../....A....../...GAG...G./....G....../.G.........'],
['..za./.zAZ./.zUq./..q..','..zaaz../.zaAZUq./.aZ.zUq./.zq.Uz../..zUz...','..zaazza.../.zaAZ..a.../.aZ.....za./.zq.....Uq./.zqq..zUU../..zqqUUz.../...zzz.....','..a....z.../.AZ....a..z/....z..q.../......U..../.z.........'],
['...../..H../.hHm./.hmm.','......h./...hh.../..HHhm../..hmhm../..mmMM..','...h...h./.hhH..h../.HHhmHhm./.hmmHhmm./.HhhHmmM./.hmmMmmm./.MMMMMMM.','........./.h......./.HHhmHHhm/.hmhMhmmm/.HHhmHHhm/.hmmmmmmm/.MMMMMMMM'],
['.....A./....AG./...AG../..AG...','.....A../....AiG./...AGA../..AGA.../.AGA..A./.GB.....','..A.....A../....A..GG../..AG.AGiG../....GAA..A./...iAiG..G./.AGGGAGA.../...GB..G...','..A......A./...G......./.G......A../.......G.../...A....G../..GAG....../...G.......']
]
add('focus-effects','|'.join(f'{n} {i}' for n in stock['foci'][0] for i in range(1,5)),[pixels(r) for row in fx for r in row],4)
fnt=lambda n: ImageFont.truetype(r'C:\Windows\Fonts\segoeui.ttf',n)
bold=lambda n: ImageFont.truetype(r'C:\Windows\Fonts\segoeuib.ttf',n)
manifest={}
for name,(labels,ims,columns) in stock.items():
    assert len(labels)==len(ims)
    w,h=ims[0].size; out=Image.new('RGBA',(w*columns,h*((len(ims)+columns-1)//columns)))
    for i,im in enumerate(ims):
        assert im.size==(w,h)
        assert im.getbbox()
        out.alpha_composite(im,((i%columns)*w,(i//columns)*h))
    out.save(here/f'{name}.png')
    manifest[name+'.png']={'cell':[w,h],'sheet':list(out.size),'columns':columns,'rows':(len(ims)+columns-1)//columns,'order':labels}
    assert all(a in (0,255) for a in out.getchannel('A').getdata())
(here/'manifest.json').write_text(json.dumps(manifest,indent=2))
def board(names,title,sav):
    width=1100
    height=101+sum(33+(120 if n!='focus-wheel' else 293)*((len(stock[n][1])+8)//9) for n in names)
    im=Image.new('RGB',(width,height),'#2d252c'); d=ImageDraw.Draw(im)
    d.text((33,17),'THAUMATURGE / PRODUCTION ART REVIEW',font=bold(16),fill='#d6a477')
    d.text((32,40),title,font=bold(35),fill='#f3dfb9')
    y=102
    for n in names:
        labels,ims,_=stock[n]
        d.text((34,y),n.replace('-',' ').title(),font=bold(17),fill='#e2c29f')
        y+=30
        if n=='focus-wheel':
            wheel=ims[0]
            d.rectangle((34,y,302,y+265),fill='#483741')
            d.rectangle((319,y,401,y+83),fill='#c2ab85')
            large=wheel.resize((256,256),Image.Resampling.NEAREST)
            im.paste(large,(40,y+5),large); im.paste(wheel,(329,y+10),wheel)
            d.text((37,y+269),'4× nearest neighbor',font=fnt(13),fill='#e9d8be')
            d.text((320,y+87),'1×',font=fnt(13),fill='#e9d8be')
            y+=293
            continue
        for i,(im0,lab) in enumerate(zip(ims,labels)):
            x=34+(i%9)*115; yy=y+(i//9)*120
            d.rectangle((x,yy,x+107,yy+91),fill='#483741')
            d.rectangle((x+83,yy,x+107,yy+91),fill='#c2ab85')
            scale=4 if im0.height<=20 and im0.width<=20 else 1
            if im0.height==48:scale=1
            a=im0.resize((im0.width*scale,im0.height*scale),Image.Resampling.NEAREST)
            im.paste(a,(x+40-a.width//2,yy+44-a.height//2),a)
            im.paste(im0,(x+95-im0.width//2,yy+44-im0.height//2),im0)
            d.text((x+1,yy+94),lab,font=fnt(12),fill='#e9d8be')
        y+=120*((len(ims)+8)//9)
    im.save(here/sav)
board([n for n in stock if n!='focus-effects'],'Wands, crystals & charms','review-items.png')
board(['focus-effects'],'Focus effects • four frames','review-focus-effects.png')


