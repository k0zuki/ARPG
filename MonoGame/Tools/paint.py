"""Generate original nearest-neighbour terrain, sprite frames and text atlas from scratch.
Run from the solution folder with Pillow, numpy, scipy and the Noto family installed."""
from PIL import Image,ImageDraw,ImageFont
import numpy as np, math, random, json, os
from scipy.ndimage import zoom
from pathlib import Path
out=Path('Game/Assets')
r=random.Random(1259)
R=r.randint
W,H=1280,832
def c(hex):return '#'+hex
def setup(im,x=0,y=0):
 global d,ox,oy
 d=ImageDraw.Draw(im);ox=x;oy=y
def pts(t):
 return [(round(x+ox),round(y+oy)) for x,y in zip(t[::2],t[1::2])]
def line(color,*t,w=1):d.line(pts(t),fill=c(color),width=w)
def poly(color,*t):d.polygon(pts(t),fill=c(color))
def box(color,*t):d.rectangle(pts(t),fill=c(color))
def oval(color,*t):d.ellipse(pts(t),fill=c(color))
ink='100f14';white='ffefd0';gold='f6b844'
def terrain():
 rng=np.random.default_rng(1260)
 y,x=np.mgrid[0:H,0:W]
 def noise(h,w):
  return zoom(rng.normal(size=(h,w)),(H/h,W/w),order=2)[:H,:W]
 n=noise(12,18);m=noise(60,77);small=noise(245,248)
 track=np.minimum(abs(y-419-41*np.sin(x*.013)),np.minimum(abs(y-400-.62*(x-640)-n*25),abs(y-417+.58*(x-660)-n*20)))
 dr=np.sqrt(((x-641)/1.35)**2+(y-416)**2)
 road=np.minimum(track-41,dr-113)+m*7+small*3
 w=x-(320+25.6*np.sin(y*.02))
 wet=(abs(w)<42+4*m) | ((m+n*.64+.17*small>1.82)&(road<42))
 land=np.where((road<0)[:,:,None],[74,60,54],np.where((road<47)[:,:,None],[58,57,47],[42,50,45]))
 land=np.where((road<-19)[:,:,None],land+[8,6,7],land)
 land=np.where(wet[:,:,None],[36,65,73],land)
 # Turquoise pools, charcoal wheel ruts and flax tufts
 detail=(rng.normal(size=(H,W))*3.8+small*3.1+m*4.7+n*2.7+noise(375,202)*2.6)
 land=land+detail[:,:,None]+(np.minimum(0,51-np.minimum.reduce([x,y,W-x,H-y]))*0)[:,:,None]
 land-=((np.abs(track-15)<3)|(np.abs(track-26)<2))[:,:,None]*8
 land=land*(.96+.05*np.cos(x*.023))[:,:,None]
 im=Image.fromarray(np.uint8(np.clip(land,0,254)));setup(im)
 for i in range(51000):
  a=R(5,W-6);b=R(5,H-6)
  if wet[b,a]:
   if i%2==0:line(r.choice(['28505a','56737b','1a3848','324758']),a,b,a+R(1,7),b)
   continue
  if road[b,a]>0 and i%3==0:
   color=r.choice(['354032','5c5841','51573f','76623e','59523b','424f43','4a5850','293433'])
   for j in range(R(2,5)):
    u=a+R(-2,3);v=b+R(-1,1)
    line(color,u,v,u+R(-2,1),v-R(1,4))
  elif i%9==0:
   t=R(1,3)
   line('292427',a-t,b,a+t,b);line('6d6053',a-t+1,b-1,a+t-1,b-1)
  else:
   line(r.choice(['675246','443c36','393535','584436','363233','312d2a','655749']),a,b,a+R(0,2),b)
 for i in range(150):
  a=R(60,W-60);b=R(40,H-40)
  if wet[b,a]:continue
  if road[b,a]<0:
   for j in range(5):line('37292b',a+j*6,b+j*3,a+j*6+3,b+j*3+1,w=2)
  elif i%2:
   for j in range(8):
    u=a+R(-5,5);v=b+R(-2,3);line('767041',u,v,u+2,v-5);box(r.choice(['d38350','d4aa60','b87951']),u+2,v-6,u+3,v-5)
 for b in range(30,H-30,4):
  a=int(320+25.6*math.sin(b*.02))
  if abs(b-416)<32:continue
  for s in (-1,1):
   for j in range(3):
    u=a+(42+R(-11,11))*s;v=b-R(7,22)
    line('2f3024',u-1,b+1,u-2,v);line('95804a',u,b,u-1,v);line('c8a05b',u-1,v,u-2,v-4)
 # Low wooden crossing
 for i in range(18):
  u=275+i*7;v=390+R(-2,2)
  box('241f21',u,v,u+7,v+57)
  box(r.choice(['715644','634c3b','82664e']),u+1,v+1,u+6,v+53)
  for j in range(9):
   t=u+R(1,5);s=v+R(1,45);line('4d3c33',t,s,t,s+R(2,7))
  for j in [5,48]:box('271d1a',u+3,v+j,u+4,v+j+1)
 # Border tree lines, fencing, shrines and alder groups
 def tree(a,b,k=1):
  oval('172326',a-int(k*21),b-7,a+int(k*23),b+6)
  def limb(x,y,angle,n,w,depth):
   u=x+n*math.cos(angle);v=y-n*math.sin(angle)
   line('15191c',x,y,u,v,w=w+2);line('483831',x,y,u,v,w=w)
   if w>3:line('72604c',x-w//4,y,u-w//4,v,w=max(1,w//4))
   if depth>0:
    for side in (-1,1):limb(u,v,angle+side*r.uniform(.17,.72),n*r.uniform(.54,.87),max(1,int(w*.59)),depth-1)
   else:
    for j in range(5):
     xx=int(u)+R(-5,5);yy=int(v)+R(-3,4)
     line(r.choice(['354535','526044','596540','32413c','756440']),xx,yy,xx+R(1,4),yy-1,w=2)
  for j in range(4):line('2c241f',a,b-11,a+R(-17,15),b+R(-1,3),w=3)
  limb(a,b,1.57+r.uniform(-.28,.28),29*k,int(10*k),4)
 def fence(a,b,n,sl):
  for i in range(n):
   u=a+i*16;v=b+sl*i
   line('251b18',u,v-18,u,v,w=5);line('8d704d',u-1,v-18,u-1,v-2)
   if i:
    for h in [4,9,13]:
     line('281e19',u-18,v-h-sl,u+1,v-h,w=3)
     line('987150',u-18,v-h-sl-1,u+1,v-h-1)
 for a in range(5,W,22):
  tree(a,R(32,61),r.uniform(.7,1.45));tree(a,R(H+2,H+45),r.uniform(.7,1.45))
 for b in range(100,H,22):
  tree(R(0,48),b,r.uniform(.75,1.5));tree(R(W-47,W),b,r.uniform(.75,1.5))
 for a,b,n,s in [(390,334,7,-4),(776,557,9,3),(867,287,8,2),(464,606,6,-3),(80,506,9,2),(589,184,6,-4),(950,685,8,-2),(72,195,6,1),(991,408,4,4)]:
  fence(a,b,n,s)
 for a,b in [(444,295),(845,314),(810,605),(495,589),(117,242),(921,182),(990,639),(1140,375),(320,168),(640,760),(640,162),(115,605)]:
  for i in range(4):tree(R(a-41,a+41),R(b-18,b+13),r.uniform(.7,1.26))
 for a,b in [(474,317),(810,536),(192,500),(940,254),(556,155),(691,705)]:
  line(ink,a,b,a,b-43,w=5);line('967254',a-1,b-41,a-1,b-1)
  poly('331d20',a,b-40,a+22,b-37,a+19,b-6,a+2,b-10)
  poly('822d22',a+1,b-40,a+21,b-37,a+17,b-8,a+2,b-11)
  line('edbe6e',a+10,b-35,a+16,b-26,a+9,b-17,a+4,b-26,a+10,b-35)
  line('edbe6e',a+10,b-31,a+10,b-22)
 # Mark outer banks where the playable clearing ends.
 for i in range(3300):
  a=R(0,W-1);b=R(0,H-1)
  if min(a,b,W-a,H-b)>67:continue
  for j in range(12):
   line(r.choice(['313525','253126','343d32','464632','3b4641']),a+j,b,a+j-3,b-R(4,17),w=2)
 edge=np.minimum.reduce([x,y,W-x,H-y])
 shade=np.clip((edge-31)/34,.23,1)
 im=Image.fromarray(np.uint8(np.asarray(im)*shade[:,:,None]))
 im.save(out/'Wood.png')
def sprite(frame,who):
 global oy
 flip=[0,1,0,-1][frame]
 oy-=int(frame%2!=0)
 def foot(x,offset,cloth):
  box(ink,x-2,-7,x+2,offset);box(ink,x-1,offset-2,x+3,offset)
  box(cloth,x-1,-6,x+1,offset-3);line('927158',x-1,offset-2,x+1,offset-2)
 def shaft(col,x,y,u,v,n=3):
  line(ink,x,y,u,v,w=n);line(col,x,y,u,v)
 def steel():
  poly(ink,-7,-17,-5,-22,2,-23,6,-20,7,-16,9,-14,-8,-14)
  poly('5f6970',-6,-17,-4,-21,2,-22,5,-20,6,-17)
  line('bbc2b3',-5,-18,-3,-21,2,-21)
  line('aab0a6',-6,-16,7,-16)
  box('c68764',0,-14,5,-11);box(ink,3,-14,4,-13)
  line('d6d3bc',2,-19,2,-13)
  line('4c3025',-3,-11,5,-11)
 if who in [0,1,2,3]:
  tunic=['857058','b59d7b','7e5843','c1af87'][who]
  foot(-4,-flip,'463832');foot(3,flip,'5d4637')
  poly(ink,-8,-13,4,-15,8,-8,6,-3,1,-1,-9,-5)
  poly(tunic,-6,-12,4,-12,6,-6,2,-4,-7,-5)
  box('473631',-5,-7,4,-6)
  box(ink,0,-12,1,-6);box(ink,-3,-10,4,-9)
  if who==3:
   shaft('c69a66',-9,-34,-10,0)
   poly(ink,-10,-34,-25,-33,-23,-17,-10,-21)
   poly('c9b993',-11,-33,-23,-32,-22,-19,-11,-22)
   line(ink,-16,-31,-16,-22,w=2);line(ink,-21,-28,-12,-28,w=2)
   box(ink,-6,-24,7,-13);box('747b79',-5,-23,6,-14)
   box(ink,-5,-20,6,-19);line('d6c6a4',0,-23,0,-14,w=2)
   line('b5ada1',-5,-23,5,-23)
  else:steel()
  if who==1:
   shaft('b38660',-6,-4,18,-22)
   poly(ink,14,-22,22,-26,18,-19,14,-18)
   line('dad9ce',15,-20,20,-24,w=2)
  elif who==2:
   shaft('a56842',-4,-6,15,-14)
   line('1b1512',5,-20,13,-13,14,-5,w=3)
   line('dbaa62',5,-20,13,-13,14,-5);line('c5a77f',5,-20,1,-9,14,-5)
  else:
   shaft('c2c1ad',6,-6,15,-14)
   oval(ink,-11,-12,-2,-3);oval('6c4a31',-10,-11,-3,-4);box('b5b4a1',-8,-9,-6,-7)
  box('d69765',-4,-9,-2,-7)
  return
 foot(-4,-flip,'344344');foot(3,flip,'384343')
 if who==4:
  poly(ink,-9,-17,7,-19,10,-4,-9,-3)
  poly('5c3125',-7,-16,6,-17,8,-5,-8,-5)
  line('e98c40',-6,-15,-6,-6,7,-6)
  box('263535',-7,-12,5,-10);box(gold,0,-12,2,-10)
  oval(ink,-8,-29,7,-14);oval('b76c43',-6,-28,6,-17)
  poly('f4b670',-3,-27,4,-26,8,-20,0,-19)
  poly('4c271e',-7,-22,-4,-17,1,-12,7,-14,8,-20,2,-19,-1,-22)
  line('934937',0,-16,4,-14,6,-17);box(ink,3,-24,5,-23)
  box(ink,-7,-27,6,-25);line('efa93d',-7,-26,5,-26)
  oval(ink,-10,-18,-3,-9);oval('ebaa72',-9,-17,-4,-10)
  box('613b26',-9,-13,-4,-11)
  shaft('d49348',-6,-8,12,-23,4)
  poly(ink,4,-24,10,-30,20,-21,14,-15)
  poly('809096',6,-24,10,-28,18,-21,14,-17)
  line('e2e8d9',6,-24,10,-28,17,-22)
  line('eba946',10,-25,14,-21,w=2)
 elif who==5:
  poly(ink,-8,-20,7,-20,11,-3,-11,-3)
  poly('2a5c60',-6,-19,4,-19,8,-4,-9,-4)
  line('c6432b',-8,-6,7,-6);line('57776c',-1,-18,-4,-7)
  poly(ink,-4,-20,-16,-16,-12,-8,-6,-7,0,-13,10,-8,15,-17,5,-20)
  poly('f4dfb9',-4,-19,-15,-16,-11,-9,-7,-8,-1,-14,10,-9,14,-16,5,-19)
  line('a8392b',-13,-15,-9,-10,-5,-11);line('a8392b',10,-11,13,-16)
  box('eb9d6c',-17,-17,-15,-16);box('eb9d6c',14,-17,16,-16)
  oval(ink,-7,-30,7,-16);oval('422625',-6,-29,5,-19)
  poly('f1b079',-2,-26,4,-27,7,-23,5,-19,0,-19,-3,-21)
  box(ink,3,-24,4,-23);box('7b201b',4,-21,6,-20)
  line('c11916',-5,-27,-13,-30+flip,-21,-26+flip*2,w=3)
  line('ec3823',-6,-26,-13,-24-flip,-20,-20-flip*2,w=2)
  line('e64426',-6,-26,5,-27,w=3);line('ffecb4',-4,-26,3,-27)
  for x in [-4,3]:
   for i in range(4):oval('33231e',x-2+i%2,-21+i*2,x+1+i%2,-18+i*2)
   box('cc2821',x-1,-13,x+1,-12)
  oval(gold,-1,-17,2,-14)
 else:
  poly(ink,-8,-23,6,-19,12,-3,-12,-2)
  poly('543e39',-7,-21,4,-19,9,-5,-10,-4)
  line('966543',-7,-14,-9,-5,9,-6)
  oval(ink,-8,-31,6,-15);oval('ac8055',-6,-29,6,-17)
  poly('cec3a7',-9,-18,-4,-30,3,-30,-2,-25,-2,-16)
  poly('d1bf9c',-6,-23,6,-21,7,-11,3,-6,0,-10,-2,-8)
  line('836e56',-3,-18,1,-11,0,-15,4,-13)
  line(white,-7,-25,1,-23,8,-26,w=2);line(ink,1,-23,6,-23)
  oval(gold,-7,-19,-4,-16)
  shaft('b98b51',11,-1,12,-28)
  box(ink,7,-22,16,-19);box('d57d37',9,-22,15,-21)
  poly('e15224',9,-22,8,-29,11,-27,14,-34+flip,16,-24,14,-22)
  poly('ffcd53',10,-22,11,-27,12,-25,14,-29+flip,14,-22)
  box('e2a371',9,-14,12,-12)
def frames():
 im=Image.new('RGBA',(56*4,48*7)); 
 for who in range(7):
  for frame in range(4):
   setup(im,frame*56+28,who*48+42);sprite(frame,who)
 im.save(out/'Cast.png')
def fonts():
 chars=''.join(dict.fromkeys(''.join(chr(i) for i in range(32,127))+'ĄČĘĖĮŠŲŪŽąčęėįšųūž’“”·—–×◆„…'))
 faces=[('Sans-Bold',14),('Sans-Regular',17),('Sans-Bold',18),('Serif-Bold',24),('Serif-Bold',38),('Serif-Bold',68)]
 sheet=Image.new('RGBA',(2048,1024));dr=ImageDraw.Draw(sheet);info=[];x=y=0
 for face,size in faces:
  f=ImageFont.truetype('/usr/share/fonts/truetype/noto/Noto'+face+'.ttf',size)
  row={}
  for k in chars:
   w=math.ceil(f.getlength(k));h=round(size*1.6)
   if x+w+14>=2048:y+=h+4;x=0
   dr.text((x+4,y+int(size*1.2)),k,fill='white',font=f,anchor='ls')
   row[k]=[x,y,w+9,h,w];x+=w+12
  x=0;y+=h+4;info.append(row)
 assert y<1024,y
 sheet.save(out/'Type.png');(out/'Type.json').write_text(json.dumps(info))
terrain();frames();fonts()

