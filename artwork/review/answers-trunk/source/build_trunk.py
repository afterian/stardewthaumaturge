from pathlib import Path
from PIL import Image

base = Path(__file__).resolve().parents[1]
approved = base.parent / 'production-companions/native/trotting-trunk.png'
walk = Image.open(approved).convert('RGBA')
assert walk.size == (64, 96)
palette = dict(zip('abcdefgh',[(63,45,63),(99,64,63),(150,85,55),(176,139,86),(187,120,69),(219,162,89),(239,202,125),(80,53,58)]))
# Lid/interior edit only; lower box and feet are unchanged from approved front neutral.
opening = [
    (4, """
....aaaaaaa.....
..aaeffefefaa...
.aefggfffgefea..
.affeffeffeeea..
affffffffffffea.
aegeegfgegeefea.
afeefadaefefea..
aaaaaaadaaaaaa..
aceebhhhbbeeea..
aghbhhhhhhbgfa..
aefcccecccecfaa.
acefeadaefeceaa.
"""),
    (1, """
....aaaaaaa.....
..aaeffefefaa...
.acefegegefea...
.acceefefeeea...
acefccfeccfeea..
acfbcefebcfcea..
acfccebebcfcea..
acefegaegfefea..
aaeefdddefaeaa..
.abahdddhaba....
abhbhhhhhhbhba..
acehbhhhhbheca..
aefbeccccbefga..
agffffagafffga..
aefeeadaefefea..
"""),
]
sheet = Image.new('RGBA',(64,120))
sheet.paste(walk,(0,0))
neutral = walk.crop((0,0,16,24))
for i,(y,rows) in enumerate(opening):
    im = neutral.copy()
    im.paste((0,0,0,0),(0,0,16,16))
    for j,r in enumerate(rows.strip().splitlines()):
        assert len(r)==16,(j,r)
        for x,k in enumerate(r):
            if k!='.': im.putpixel((x,y+j),palette[k]+(255,))
    assert im.crop((0,16,16,24)).tobytes()==neutral.crop((0,16,16,24)).tobytes()
    sheet.paste(im,(16*i,96))
assert sheet.crop((0,0,64,96)).tobytes()==walk.tobytes()
assert not sheet.crop((32,96,64,120)).getbbox()
sheet.save(base / 'trotting-trunk.png')
sheet.resize((256,480),Image.Resampling.NEAREST).save(base / 'trunk-4x.png')

