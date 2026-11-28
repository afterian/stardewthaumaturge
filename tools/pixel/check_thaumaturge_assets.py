from pathlib import Path
from PIL import Image
import argparse,re,json,hashlib,zipfile
P=Path(__file__).resolve().parents[2];R=P/'artwork'/'review';E=P/'artwork'/'exports';O=R/'production-handoff'
groups={'sight':[1,2,3,4,5,6,8,9,10,11,12,13,24,70],'glass':[7,21,22,23,59,60],
'focus':[14,15,16,17,18,44,45,46,47,48,49,50,52,61,62],
'stillroom':[19,20,34,43,51,53,54,55,56,57,58,63,68,69],
'garden':list(range(25,34))+[73],
'companions':list(range(35,43))+[64,65,66,67,71,72],'promo':[76,77]}
hold={29:'Bean crop runtime growth-phase and tinted-pod layout unspecified.',32:'Seasonal naming/frame-to-runtime map unspecified.',33:'Seasonal naming/frame-to-runtime map unspecified.',
38:'Work pose matrix is a proposal; runtime slot to pose mapping unspecified.',65:'Candidate upgrade art; runtime slot mapping still proposed.',67:'Candidate trunk locomotion; runtime facings and pivot need confirmation.',72:'Candidate Hoarder locomotion; runtime actor contract needs confirmation.',
74:'Beyond terrain and gate layout unspecified.',75:'Beyond guardian/boss size, facings, and clips unspecified.'}
def sha(b):return hashlib.sha256(b).hexdigest()
def fmt(w,h,n=1,row=1,v=False):
 return {'cell':[w,h],'strip':[w if v else w*n,h*n if v else h*row],'frames':n*row,'layout':'vertical' if v else 'grid' if row!=1 else 'horizontal'}
D={
1:fmt(16,16),2:fmt(16,16),3:fmt(32,32,8,3),4:fmt(32,32,4),5:fmt(32,32,10),6:fmt(32,32,6),7:fmt(16,16,6),8:fmt(16,16),9:fmt(48,48),10:fmt(16,16,8),11:fmt(16,16,4),12:fmt(32,32,12),13:fmt(16,16,6),
14:fmt(16,16,4),15:fmt(16,16,6),16:fmt(16,16,12),17:fmt(8,48,2),18:fmt(16,16,6),19:fmt(16,32,4),20:fmt(16,32,4),
21:fmt(16,32,3),22:fmt(16,32,16),23:fmt(9,9,6),24:fmt(16,16,4),25:fmt(16,16),26:fmt(16,16),27:fmt(16,16),28:fmt(16,16,3),
30:fmt(16,16,2),31:fmt(16,16,2),34:fmt(16,32,3),35:fmt(16,24,4,4),36:fmt(16,24,4,4),37:fmt(16,24,4,4),38:fmt(16,24,16),
39:fmt(16,16,4),40:fmt(16,16,7),41:fmt(16,16),42:fmt(9,9,7),43:fmt(16,32,2),44:fmt(16,16,9),45:fmt(16,16,4),46:fmt(64,64),47:fmt(16,16,4,9),48:fmt(20,20,4,v=True),49:fmt(16,16),50:fmt(16,16),51:fmt(16,32,3),52:fmt(16,16,2),53:fmt(16,32,2),54:fmt(32,32,5),55:fmt(16,32,3),56:fmt(16,16,14),57:fmt(16,16,6),58:fmt(48,8,2),59:fmt(16,32,7),60:fmt(16,16,20),61:fmt(9,9,5),62:fmt(16,16,3),63:fmt(16,32,2),64:fmt(16,24,4,4),65:fmt(16,16,6),66:fmt(16,16,2),67:fmt(16,24,4,4),68:fmt(16,32,2),69:fmt(16,32,4),70:fmt(16,16,8),71:fmt(16,16,4),72:fmt(16,32,4,4),73:fmt(16,16,2),76:fmt(64,64),77:fmt(480,120)}
gray={'essence-jar-fill.png':set(range(16)),'wellspring-jar-swirls.png':set(),'wellspring.png':set(),'wellspring-pop.png':set(),'drain-stream.png':set()}
known_blank={'essence-jar-fill.png':{0,1}}
parser=argparse.ArgumentParser()
parser.add_argument('--groups',nargs='*',choices=groups)
parser.add_argument('--promote',action='store_true')
q=parser.parse_args()
listpath=P/'docs'/'art-asset-list.md'
spec={int(a):b for a,b in re.findall(r'(?m)^\|\s*(\d+)\s*\|\s*'+chr(96)+r'([^'+chr(96)+r']+)'+chr(96),listpath.read_text(encoding='utf-8-sig'))}
assets={};report=[]
for g in list(q.groups or groups):
 folder=R/('production-'+g)
 for i in groups[g]:
  name=spec[i]
  matches=list(folder.rglob(name))
  if i in hold:report.append((name,'REVIEW ONLY',hold[i],len(matches)));continue
  if not matches:report.append((name,'MISSING',g));continue
  # Each reviewed asset family has one staged canonical name, not a backup.
  if len(matches)!=1:report.append((name,'MULTIPLE',*[str(f.relative_to(folder)) for f in matches]));continue
  f=matches[0];d=D[i]
  try:
   with Image.open(f) as im:
    assert im.format=='PNG',im.format
    assert list(im.size)==d['strip'],(list(im.size),d['strip'])
    if i!=77:assert im.mode=='RGBA',im.mode
    a=im.convert('RGBA');alpha=set(a.getchannel('A').get_flattened_data())
    assert alpha<={0,255} and 255 in alpha,alpha
    if i not in (52,77):assert 0 in alpha,('no transparency',alpha)
    if name in gray: assert all(r==g==b for r,g,b,z in a.get_flattened_data() if z), 'tintable base must be grayscale'
    w,h=d['cell']
    cs=[]
    for row in range(im.height//h):
     for col in range(im.width//w):
      cell=a.crop((w*col,h*row,w*(col+1),h*(row+1)))
      cs.append(cell.getbbox())
    empty={j for j,b in enumerate(cs) if b is None}
    assert empty<=known_blank.get(name,set()),('blank cells',empty)
   b=f.read_bytes()
   assets[name]={**d,'row':i,'group':g,'sha256':sha(b),'path':f.relative_to(P).as_posix(),'empty_cels':sorted(empty)}
  except (OSError,AssertionError) as ex:report.append((name,'CHECK',str(ex)))
for i in (74,75):report.append((spec[i],'UNSPECIFIED',hold[i]))
print('Pass:',len(assets),'files,',sum(a['frames'] for a in assets.values()),'cells')
for z in report:print(*z,sep=' | ')
if q.promote:
 failures=[r for r in report if r[1] in ('MISSING','CHECK','MULTIPLE')]
 if failures:raise SystemExit('Fix all discrepancies in selected families before promoting.')
 O.mkdir(exist_ok=True)
 for n,m in assets.items():
  e=E/n
  if e.exists():assert sha(e.read_bytes())==m['sha256'],('unrelated existing export',n)
 for n,m in assets.items():
  b=(P/m['path']).read_bytes();assert sha(b)==m['sha256']
  if not (E/n).exists():
   with (E/n).open('xb') as af:af.write(b)
  assert sha((E/n).read_bytes())==m['sha256']
 tag='-'.join(q.groups or ('all',))
 f=O/('production-manifest-'+tag+'.json')
 f.write_text(json.dumps({'files':assets,'not_promoted':report},indent=2),encoding='utf8')
 z=O/f'Stardew-Thaumaturge-Native-Art-{tag}.zip'
 with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED) as a:
  a.write(f,f.name)
  for n in assets:a.write(E/n,'artwork/exports/'+n)
 with zipfile.ZipFile(z) as a:assert len(a.namelist())==len(assets)+1 and not a.testzip()
 print('Byte verified, promoted without overwrites:',z)

