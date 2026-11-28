from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import json
P=Path(__file__).resolve().parent
BASE=P.parent/'tree-redesign-v03/sprites'
OUT=P/'overlays';OUT.mkdir(exist_ok=True)
SIZE=(48,96)
SEASONS=('spring','summer','fall','winter')
WOOD=('elderwood','moonwood')
# Coordinates are relative to the top-left of the V03 mature tree crop.
ED={'spring':[(13,42),(37,42),(11,57)],'summer':[(12,43),(38,43),(11,57)],'fall':[(12,43),(38,43),(11,57)],'winter':[]}
MO={'spring':[(8,47),(43,28),(35,8)],'summer':[(8,47),(43,28),(35,8)],'fall':[(8,47),(43,28),(35,8)],'winter':[(43,28),(35,8)]}
def layers(kind,season):
    prop=Image.new('RGBA',SIZE); emission=Image.new('RGBA',SIZE)
    d=ImageDraw.Draw(prop); e=ImageDraw.Draw(emission)
    anchors=(ED if kind=='elderwood' else MO)[season]
    for i,(x,y) in enumerate(anchors):
        if kind=='elderwood':
            stem='#637044' if season!='fall' else '#926547'
            hues=('#4b353e','#925735','#c88446','#e9ab51','#ffda7d','#fff0b0')
            if season=='spring':hues=('#4c4936','#858049','#b7a251','#d6bb64','#efda8e','#fff0bb')
            d.line([(x+2,y-4),(x+1,y-3),(x,y-1),(x,y)],fill=stem)
            if i==2 and season=='spring':
                d.polygon([(x-1,y),(x+1,y),(x+2,y+2),(x,y+4),(x-2,y+2)],fill=hues[0])
                d.line([(x,y+1),(x,y+3)],fill=hues[4]); e.point((x,y+1),fill=(235,207,134,145))
            else:
                d.polygon([(x-1,y),(x+1,y),(x+3,y+2),(x+3,y+4),(x+1,y+6),(x,y+7),(x-2,y+5),(x-3,y+3),(x-2,y+1)],fill=hues[0])
                d.polygon([(x-1,y+1),(x+1,y+1),(x+2,y+3),(x+2,y+4),(x,y+6),(x-2,y+4),(x-2,y+2)],fill=hues[1])
                d.polygon([(x-1,y+1),(x+1,y+2),(x+1,y+4),(x,y+5),(x-1,y+4),(x-2,y+3)],fill=hues[3])
                d.line([(x-1,y+2),(x-1,y+3)],fill=hues[4]);d.point((x-1,y+2),fill=hues[5])
                d.point((x+1,y+4),fill=hues[2])
                e.line([(x-1,y+2),(x-1,y+4)],fill=(255,216,134,215))
                e.point((x,y+3),fill=(255,197,112,150))
        else:
            cold={'spring':('#477477','#acd1be','#e3f2cd'),'summer':('#4c789a','#a4d8df','#e0feec'),'fall':('#6c648e','#c8afde','#eee3ff'),'winter':('#687b9e','#a6c4dd','#dbf3fa')}[season]
            d.line([(x-1,y),(x,y-1),(x+1,y),(x,y+1),(x-1,y)],fill='#3a495f')
            d.point((x,y+1),fill=cold[0]);d.point((x-1,y),fill=cold[1]);d.point((x,y),fill=cold[2])
            if i==0 and season!='winter':
                d.point((x,y-1),fill=cold[1]);d.point((x+1,y+2),fill=cold[0])
            e.point((x,y),fill=(202,237,255,226 if season!='winter' else 128))
            e.point((x-1,y),fill=(173,221,242,120 if season!='winter' else 72))
    assert set(prop.getchannel('A').get_flattened_data())<={0,255}
    if kind=='moonwood':assert not prop.crop((18,21,32,38)).getbbox()
    assert bool(prop.getbbox())==bool(anchors)
    assert bool(emission.getbbox())==bool(anchors)
    return prop,emission,anchors
def mock(kind,season,night):
    with Image.open(BASE/f'tree-{kind}-{season}.png') as a: tree=a.crop((0,0,*SIZE)).convert('RGBA')
    pro,emi,anchors=layers(kind,season)
    if night:
        tint=Image.new('RGBA',SIZE)
        tint.putdata([(r*49//100,g*57//100,min(255,b*70//100+10),a) for r,g,b,a in tree.get_flattened_data()])
        tree=tint
    tile=Image.new('RGBA',SIZE,('#263348' if night else '#5a5a49'))
    grd=ImageDraw.Draw(tile)
    grd.rectangle((0,88,47,95),fill='#253b3d' if night else '#585d47')
    grd.ellipse((10,92,38,95),fill='#242e37' if night else '#494b42')
    tile.alpha_composite(tree)
    if night:
        # Low, hard-edged pixel halo only in this lighting mock-up. The centered
        # color mask is delivered separately so actual radius needn't be baked.
        halo=Image.new('RGBA',SIZE);h=ImageDraw.Draw(halo)
        for idx,(x,y) in enumerate(anchors):
            if kind=='elderwood':
                y+=3
                rgb=(255,174,78);r=6;levels=(13,22,34)
            else:
                rgb=(155,205,250) if season!='fall' else (188,148,239);r=4;levels=(14,22,39)
                if season=='winter':levels=(6,12,19)
            for j,v in enumerate(levels):
                q=max(1,r-2*j)
                h.ellipse((x-q,y-q,x+q,y+q),fill=rgb+(v,))
        tile.alpha_composite(halo)
    tile.alpha_composite(pro)
    if night:tile.alpha_composite(emi)
    return tile
def font(sz,bold=False):
    try:return ImageFont.truetype('segoeuib.ttf' if bold else 'segoeui.ttf',sz)
    except OSError:return ImageFont.load_default(size=sz)
def review():
    board=Image.new('RGB',(900,781),'#242331');d=ImageDraw.Draw(board)
    def label(x,y,s,sz=19,b=False):d.text((x,y),s,font=font(sz,b),fill='#f9e7c8' if b else '#dbcfca')
    label(26,16,'Thaumaturge | Lantern fruit',39,True)
    label(28,68,'Native sprite overlays  /  3x preview  /  dusk lighting mock-up',19)
    heads=['Elderwood | day','Elderwood | dusk','Moonwood | day','Moonwood | dusk']
    for i,x in enumerate([28,246,464,682]):label(x,120,heads[i],19,True)
    for row,season in enumerate(('summer','winter')):
        top=147+306*row
        for i,x in enumerate([28,246,464,682]):
            kind=WOOD[i//2]
            m=mock(kind,season,bool(i%2)).resize((144,288),Image.Resampling.NEAREST)
            panel=Image.new('RGB',(188,288),'#263348' if i%2 else '#5a5a49')
            panel.paste(m,(22,0),m);board.paste(panel,(x,top))
            ImageDraw.Draw(board).text((x+8,top+262),season.title(),font=font(14,bold=True),fill='#e9dec6')
    label(28,755,'Amber pods drop out in winter. Moonwood keeps two faint points at its tips.',16)
    board.save(P/'Thaumaturge-Lantern-Fruit-Review.png')
if __name__=='__main__':
    manifest={}
    for k in WOOD:
        for s in SEASONS:
            pro,emi,anchors=layers(k,s)
            for kind,image in [('ornament',pro),('emission',emi)]:
                name=f'tree-{k}-{s}-{kind}.png'
                image.save(OUT/name)
                manifest[name]={'size':SIZE,'pivot_offset':[0,0],'anchor_xy':anchors,'optional_blank':not anchors}
    (P/'manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
    review()
    print('16 registered overlay PNGs; base and export trees unchanged')

