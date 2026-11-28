from pathlib import Path
import zipfile
P=Path(__file__).resolve().parents[2];R=P/'artwork'/'review';O=R/'production-handoff'
source=O/'Stardew-Thaumaturge-Native-Art-all.zip';target=O/'Stardew-Thaumaturge-Production-Handoff.zip'
garden=R/'production-garden';companions=R/'production-companions'
candidates=list(garden.rglob('*-candidate.png'))
for n in ['golem-work.png','golem-upgrades.png','trotting-trunk.png','hoarder.png']:
 f=list(companions.rglob(n));assert len(f)==1; candidates+=f
assert len(candidates)==14,len(candidates)
with zipfile.ZipFile(target,'w',zipfile.ZIP_DEFLATED) as out,zipfile.ZipFile(source) as old:
 assert not old.testzip()
 for n in old.namelist():out.writestr(n,old.read(n))
 for p in candidates:out.write(p,'review-only/'+p.relative_to(R).as_posix())
 for p in R.glob('production-*/**/*'):
  if p.is_file() and p.suffix.lower() in ('.md','.py','.json') and 'production-handoff' not in p.parts:
   out.write(p,'editable/'+p.relative_to(R).as_posix())
 for n in ['artwork-pipeline.md','art-direction-v02.md','art-production-handoff.md']:
  out.write(P/'docs'/n,'docs/'+n)
with zipfile.ZipFile(target) as out:
 assert not out.testzip()
 assert len([n for n in out.namelist() if n.startswith('artwork/exports/')])==68
 assert len([n for n in out.namelist() if n.startswith('review-only/')])==14
print(target,target.stat().st_size)

