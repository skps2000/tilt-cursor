from PIL import Image, ImageDraw
import math,struct as st
from pathlib import Path
out=Path('build/data');out.mkdir(parents=True,exist_ok=True)
roles=['SizeWE','SizeNS','SizeNWSE','SizeNESW','Wait','AppStarting']

# Independent rounded polygon, with a transparent outer margin.
def pointer():
 im=Image.new("RGBA",(368,384))
 d=ImageDraw.Draw(im)
 points=[(10,10),(36,20),(23,23),(19,37)]
 poly=[(8*x,8*y) for x,y in points]
 for col,r in [("white",38),("black",19)]:
  d.polygon(poly,fill=col)
  d.line(poly+[poly[0]],fill=col,width=2*r)
  for x,y in poly:d.ellipse((x-r,y-r,x+r,y+r),fill=col)
 return im
arrow=pointer()
arrow.save("build/app.ico",sizes=[(16,16),(32,32),(48,48),(64,64),(128,128),(256,256)])
def paint(role,j,n):
 a=256
 im=Image.new('RGBA',(a,a))
 d=ImageDraw.Draw(im)
 def stroke(ps,width,color):
  ps=[(round(x*8),round(y*8)) for x,y in ps]
  w=round(width*8);r=w//2
  d.line(ps,fill=color,width=w,joint='curve')
  for x,y in [ps[0],ps[-1]]:
   d.ellipse((x-r,y-r,x+r-1,y+r-1),fill=color)
 if role=='Hand':
  # The index fingertip stays fixed at (12, 3) on the 32 px grid.
  fingers=[(12,5.4),(16.7,12),(21.2,13.2),(25.4,15.1)]
  for c,pad in [('white',1.65),('black',0)]:
   for x,y in fingers:
    stroke([(x,y),(x,20)],4.6+2*pad,c)
   stroke([(5.4,16.8),(12.1,24.4)],5.0+2*pad,c)
   palm=[(12,17),(25.4,18),(25,22.2),(22.6,27),(14,27),(11.8,24)]
   d.polygon([(round(8*x),round(8*y)) for x,y in palm],fill=c)
   stroke(palm+[palm[0]],4.4+2*pad,c)
  for x,y in [(14.4,10.3),(19,11),(23.4,12.5)]:
   stroke([(x,y),(x,y+4.5)],1.1,'white')
 elif role=='IBeam':
  for c,w in [('white',5.0),('black',2.4)]:
   stroke([(16,5),(16,27)],w,c)
   for y in [5,27]:stroke([(12,y),(20,y)],w,c)
 elif role.startswith('Size'):
  angle=math.radians([0,90,45,-45][roles.index(role)])
  def rot(x,y):return (16+x*math.cos(angle)-y*math.sin(angle),16+x*math.sin(angle)+y*math.cos(angle))
  for w,c in [(5.8,'white'),(3,'black')]:
   stroke([rot(-12,0),rot(12,0)],w,c)
   for m in [-1,1]:
    for side in [-1,1]:stroke([rot(12*m,0),rot(6.6*m,side*5.4)],w,c)
 else:
  small=role=='AppStarting'
  if small:im.alpha_composite(arrow.resize((222,232),Image.Resampling.LANCZOS),(-20,29))
  x,y,r=(24.25,7.75,4.9) if small else (16,16,10.8)
  pts=[(x+r*math.cos(t),y+r*math.sin(t)) for t in [math.radians(12*j+i-45) for i in range(0,279,2)]]
  for w,c in [(4.6 if small else 7,'white'),(2.3 if small else 3.9,'black')]:stroke(pts,w,c)
 im=im.resize((n,n),Image.Resampling.LANCZOS)
 im.putalpha(im.getchannel('A').point(lambda a:0 if a<12 else a))
 return im
def cur(role,j):
 sizes=[32,40,48,64,96] if role in roles[-2:] else [32,40,48,56,64,72,80,96,112,128,160,192,224,256]
 if j and role=="Arrow":sizes=[32,48,64]
 head=st.pack('<3H',0,2,len(sizes));data=b''
 for n in sizes:
  if role=='Arrow':
   layer=Image.new('RGBA',(512,512))
   layer.alpha_composite(arrow.resize((258,269),Image.Resampling.LANCZOS),(204,204))
   layer=layer.rotate(-j,center=(256,256),resample=Image.Resampling.BICUBIC)
   layer=layer.resize((n*2,n*2),Image.Resampling.LANCZOS)
   l,t,r,b=layer.getchannel('A').point(lambda v:255 if v>=35 else 0).getbbox()
   assert r-l<=n and b-t<=n,(j,n,r-l,b-t)
   left=(l+r-n)//2;top=(t+b-n)//2
   x,y=n-left,n-top
   im=layer.crop((left,top,left+n,top+n))
  else:
   im=paint(role,j,n)
   x,y=(round(3*n/32),round(9*n/32)) if role=='AppStarting' else (n//2,n//2)
   if role=='Hand':
    x,y=round(12*n/32),round(3*n/32)
    assert im.getpixel((x,y))[3]>200
  im=im.transpose(Image.Transpose.FLIP_TOP_BOTTOM)
  mask=im.getchannel('A').point(lambda v:255 if not v else 0).convert('1').tobytes()
  w=n//8
  mask=b''.join(mask[i:i+w]+bytes(-w%4) for i in range(0,len(mask),w))
  block=st.pack('<IiiHH6I',40,n,2*n,1,32,0,n*n*4,0,0,0,0)+im.tobytes('raw','BGRA')+mask

  head+=st.pack('<4BHHII',n%256,n%256,0,0,x,y,len(block),6+16*len(sizes)+len(data))
  data+=block
 return head+data
def chunk(tag,b):return tag+st.pack('<I',len(b))+b+bytes(len(b)%2)
for role in roles[:4]:(out/(role+'.cur')).write_bytes(cur(role,0))
for role in roles[-2:]:
 frames=b''.join(chunk(b'icon',cur(role,j)) for j in range(30))
 hdr=st.pack('<9I',36,30,30,0,0,0,0,2,1)
 (out/(role+'.ani')).write_bytes(chunk(b'RIFF',b'ACON'+chunk(b'anih',hdr)+chunk(b'LIST',b'fram'+frames)))

for role in ['Arrow','Hand','IBeam']:(out/(role+'.cur')).write_bytes(cur(role,0))
(out/'frames').mkdir(exist_ok=True)
for j in range(-68,69,2):(out/'frames'/f'{j}.cur').write_bytes(cur('Arrow',j))
strip=Image.new('RGBA',(768,96))
for i,role in enumerate(['Arrow','Hand','IBeam']+roles[:5]):
 pic=arrow.resize((96,96),Image.Resampling.LANCZOS) if not i else paint(role,0,80)
 strip.alpha_composite(pic,(96*i+(96-pic.width)//2,(96-pic.height)//2))
strip.save('build/strip.png')
