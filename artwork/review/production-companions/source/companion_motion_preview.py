from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
p=Path(__file__).resolve().parents[1]
src=p/'native'; N=Image.Resampling.NEAREST
K=['straw','elderwood','stone','iron']
def get(a,x,y):return a.crop((x*16,y*24,(x+1)*16,(y+1)*24)).resize((64,96),N)
def generate():
 walk=[Image.open(src/f'golem-{k}.png').convert('RGBA') for k in K]
 work=Image.open(src/'golem-work.png').convert('RGBA')
 font=ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf',15);title=ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf',26)
 fr=[]
 for j in range(8):
  a=Image.new('RGB',(990,211),'#342934'); d=ImageDraw.Draw(a)
  d.text((23,13),'Walk and work cycles',font=title,fill='#f2dfb8')
  for i,k in enumerate(K):
   x=22+i*243;y=53
   d.rounded_rectangle((x,y,x+222,192),radius=8,fill='#534048',outline='#7d595e')
   d.text((x+12,y+4),k.capitalize(),font=font,fill='#f2dfb8')
   d.line((x+12,169,x+210,169),fill='#8b6c61')
   for ii,s in enumerate([get(walk[i],j%4,0),get(walk[i],j%4,1),get(work,j%4,i)]):
    a.paste(s,(x+8+ii*68,74),s)
   for ii,s in enumerate(['Front','Profile','Work']):
    d.text((x+15+ii*68,173),s,font=font,fill='#d7bd9a')
  fr.append(a)
 out=p/'Thaumaturge-companions-motion-4x.gif'
 fr[0].save(out,save_all=True,append_images=fr[1:],duration=[110,110,110,140]*2,loop=0,disposal=2)
 with Image.open(out) as q:
  assert q.n_frames==8
  for i in range(8):q.seek(i);q.load()
 print(out)
if __name__=='__main__':generate()

