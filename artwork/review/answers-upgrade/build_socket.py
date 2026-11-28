from pathlib import Path
from PIL import Image
# 1x neutral luminance with discrete light and bezel; dot is transparent.
# Beveled silhouette, hard alpha; brighter facing upper left.
master=('.h.','h@b','.b.')
tones={'h':214,'@':253,'b':142}
out=Image.new('RGBA',(3,3))
for y,row in enumerate(master):
    for x,key in enumerate(row):
        if key in tones:
            q=tones[key]
            out.putpixel((x,y),(q,q,q,255))
out.save(Path(__file__).with_name('golem-socket.png'))
