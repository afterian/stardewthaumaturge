from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import sys
ROOT=Path(__file__).resolve().parents[2]
EX=ROOT/'artwork/exports'
OUT=ROOT/'artwork/review/answers-handoff'
def load(n):
    with Image.open(EX/n) as im: return im.convert('RGBA')
def font(size,b=False):
    try:return ImageFont.truetype('segoeuib.ttf' if b else 'segoeui.ttf',size)
    except OSError:return ImageFont.load_default(size=size)
page=Image.new('RGB',(1080,1200),'#241e29')
d=ImageDraw.Draw(page)
cream='#ffebcb';secondary='#dbc6b8'
def title(x,y,s): d.text((x,y),s,font=font(24,True),fill=cream)
def label(x,y,s,color=secondary):d.text((x,y),s,font=font(15),fill=color)
def show(im,x,y,scale):
    im=im.resize((im.width*scale,im.height*scale),Image.Resampling.NEAREST)
    page.paste(im,(x,y),im)
def panel(x,y,w,h,light=False):
    d.rounded_rectangle((x,y,x+w,y+h),radius=10,fill='#77705d' if light else '#38303e')
d.text((35,24),'Stardew Thaumaturge',font=font(40,True),fill=cream)
label(37,81,'Confirmed sprites  /  nearest-neighbor art preview  /  not in-game')
title(35,118,'01  Essence Bean')
panel(35,154,1010,181,True)
bean=load('bean-crop.png'); pods=load('bean-crop-pods.png')
colors={'Seed A':None,'Seed B':None,'Sprout':None,'Low tendril':None,'Tall vine':None,'Ready':(162,224,147),'Regrow':None}
for i,(name,col) in enumerate(colors.items()):
    q=bean.crop((16*i,0,16*i+16,32))
    if col:
        p=pods.crop((16*i,0,16*i+16,32))
        gr=p.getchannel('R')
        colored=Image.merge('RGBA',tuple(gr.point(lambda x,k=k:x*k//255) for k in col)+(p.getchannel('A'),))
        q.alpha_composite(colored)
    x=64+i*141
    show(q,x,160,4);label(x-2,299,name,cream)
title(35,361,'02  Elderwood & Moonwood')
panel(35,396,1010,258)
for j,wood in enumerate(('elderwood','moonwood')):
    for i,season in enumerate(('spring','summer','fall','winter')):
        im=load(f'tree-{wood}-{season}.png')
        x=48+(i+j*4)*125
        show(im.crop((0,0,48,96)),x+10,417,2)
        show(im.crop((32,96,48,128)),x+78,528,2)
        label(x,623,season.title())
title(35,679,'03  Golem reach, bend & recover')
panel(35,714,540,217)
for j,body in enumerate(('straw','elderwood','stone','iron')):
    im=load(f'golem-work-{body}.png')
    show(im.crop((0,24,64,48)),51+j*129,752,2)
    show(im.crop((0,48,64,72)),51+j*129,807,2)
    label(52+j*129,885,body.title())
panel(599,714,446,217,True)
label(617,730,'Inventory gems and tintable sockets',cream)
show(load('golem-upgrades.png'),621,759,4)
body=load('golem-iron.png').crop((0,0,16,24)); s=load('golem-socket.png')
for i,c in enumerate(((157,207,255),(231,170,114))):
    gr=s.getchannel('R'); qc=Image.merge('RGBA',tuple(gr.point(lambda x,k=k:x*k//255) for k in c)+(s.getchannel('A'),))
    body.alpha_composite(qc,(7+i*4,18))
show(body,627,829,3); show(s,702,884,5)
title(35,953,'04  Trotting Trunk')
title(330,953,'05  Hoarder')
panel(35,987,270,179,True);panel(330,987,715,179)
show(load('trotting-trunk.png').crop((0,96,32,120)),65,1019,5)
show(load('hoarder.png').crop((0,128,64,160)),348,1020,4)
show(load('hoarder-portrait.png'),637,1008,2)
label(64,1141,'Half open / fully open',cream);label(352,1149,'Waiting & rummaging');label(639,1149,'Neutral / pleased')
OUT.mkdir(exist_ok=True)
page.save(OUT/'Stardew-Thaumaturge-Confirmed-Quick-Look.png')

