from reportlab.pdfgen import canvas
from reportlab.pdfbase import pdfmetrics as pm
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib import colors
from reportlab.lib.utils import ImageReader
from pathlib import Path
import math,random,os
from math import sin,cos,pi,sqrt
T=Path('tmp/pdfs')
target=Path('output/pdf/VELNIO-NESTI-Design.pdf')
W,H=936,612
c=canvas.Canvas(str(target),pagesize=(W,H),pageCompression=1)
c.setTitle('VELNIO NEŠTI  /  Core gameplay and tone')
c.setAuthor('VELNIO NEŠTI   •   Game design workshop')
c.setSubject('Core gameplay and tone for a Lithuanian folk-horror roguelite')
for f in ['Regular','SemiBold','Bold','Italic','cz600','cz800']:pm.registerFont(TTFont(f,str(T/'fonts'/(f+'.ttf'))))
for k,f in [('ui','Regular'),('med','Semibold'),('heavy','Bold')]:pm.registerFont(TTFont(k,'/usr/share/fonts/truetype/open-sans/OpenSans-'+f+'.ttf'))
C=colors.HexColor
night='#102228'; deeper='#0C191D'; teal='#1F4D51'; paper='#F3E9D4'; light='#FFF3D7'; ash='#B9C9C4'; dark='#17272A'; brown='#4C4D40'; rust='#943C27'; ochre='#DBA353'; aqua='#80D4C1'; gold='#F0B257'; red='#CE5A3D'; faint='#CABDA1'; sea='#376460'
art={n:ImageReader(str(sorted(Path('reference/art').glob('*.png'))[n-1])) for n in range(1,6)}
md=[]
def M(s):md.append(s)
def width(s,f,sz):return pm.stringWidth(s,f,sz)
def box(x,y,w,h,fill=None,stroke=None,lw=1):
 if fill:c.setFillColor(C(fill))
 if stroke:c.setStrokeColor(C(stroke));c.setLineWidth(lw)
 c.rect(x,H-y-h,w,h,fill=int(bool(fill)),stroke=int(bool(stroke)))
def rectclip(x,y,w,h):
 c.saveState();p=c.beginPath();p.rect(x,H-y-h,w,h);c.clipPath(p,stroke=0)
def pic(n,x,y,w,h,fx=.5,fy=.5):
 im=art[n];iw,ih=im.getSize();k=max(w/iw,h/ih);rectclip(x,y,w,h)
 c.drawImage(im,x-(iw*k-w)*fx,H-y-h-(ih*k-h)*(1-fy),iw*k,ih*k);c.restoreState()
def overlay(x,y,w,h,col,op):
 c.saveState();c.setFillColor(C(col));c.setFillAlpha(op);c.rect(x,H-y-h,w,h,fill=1,stroke=0);c.restoreState()
def rule(x,y,u,v,col,lw=.75,dash=None):
 c.saveState();c.setStrokeColor(C(col));c.setLineWidth(lw)
 if dash:c.setDash(dash)
 c.line(x,H-y,u,H-v);c.restoreState()
def poly(pts,fill=None,stroke=None,lw=1,closed=True):
 p=c.beginPath();p.moveTo(pts[0][0],H-pts[0][1])
 for a,b in pts[1:]: p.lineTo(a,H-b)
 if closed:p.close()
 if fill:c.setFillColor(C(fill))
 if stroke:c.setStrokeColor(C(stroke));c.setLineWidth(lw)
 c.drawPath(p,stroke=int(bool(stroke)),fill=int(bool(fill)))
def circ(x,y,r,fill=None,stroke=None,lw=1,dash=None):
 c.saveState()
 if dash:c.setDash(dash)
 if fill:c.setFillColor(C(fill))
 if stroke:c.setStrokeColor(C(stroke));c.setLineWidth(lw)
 c.circle(x,H-y,r,fill=int(bool(fill)),stroke=int(bool(stroke)));c.restoreState()
def dia(x,y,r,fill=None,stroke=None,lw=1):
 poly([(x,y-r),(x+r,y),(x,y+r),(x-r,y)],fill,stroke,lw)
def text(s,x,y,sz=15,f='Regular',col=dark,align='l',track=0):
 tw=width(s,f,sz)+max(0,len(s)-1)*track
 if align=='c':x-=tw/2
 if align=='r':x-=tw
 if x<-.1 or x+tw>W+.1:print('outside',s,x,tw)
 obj=c.beginText(x,H-y);obj.setFont(f,sz);obj.setFillColor(C(col));obj.setCharSpace(track);obj.textOut(s);obj.setCharSpace(0);c.drawText(obj)
 return tw
def wrap(s,w,f,sz):
 lines=[];line=''
 for v in s.split():
  q=(line+' '+v).strip()
  if width(q,f,sz)>w and line:lines.append(line);line=v
  else:line=q
 if line:lines.append(line)
 if len(lines)>1 and len(lines[-1])<=9:
  a=lines[-2].split()
  if len(a)>2 and width(a[-1]+' '+lines[-1],f,sz)<=w:lines[-1]=a.pop()+' '+lines[-1];lines[-2]=' '.join(a)
 return lines
def para(s,x,y,w,sz=15,f='Regular',col=dark,lead=None,record=True,limit=0,align='l'):
 if record:M(s)
 lead=lead or 1.33*sz
 lines=wrap(s,w,f,sz)
 for line in lines:
  text(line,x,y,sz,f,col,align);y+=lead
 if limit and y-lead>limit:print('long',page,s[:26],round(y-lead),'>',limit)
 return y
def label(s,x,y,col=rust,sz=9.4,track=1.5,align='l'):return text(s.upper(),x,y,sz,'heavy',col,align,track)
def sub(s,x,y,sz=19,col=dark):
 text(s,x,y,sz,'Bold',col);M('### '+s)
def knot(x,y,k=1,col=ochre):
 for i in [-1,1]:
  poly([(x+i*3*k,y),(x+i*8*k,y+5*k),(x+i*13*k,y),(x+i*8*k,y-5*k)],None,col,k*.9)
  dia(x+i*8*k,y,k*1.6,col)
 dia(x,y,k*6,None,col,1.3*k);dia(x,y,k*2.7,col)
def band(y,col=ochre):
 rule(0,y-4,W,y-4,col,.6);rule(0,y+4,W,y+4,col,.6)
 for i in range(-1,int(W/14)+2):
  x=i*14
  dia(x,y,3.8,None,col,.75);dia(x,y,1.3,col);rule(x+4,y,x+10,y,col,.6)
def folio(n,neg=False,left=44,right=892,txt='CORE GAMEPLAY   /   TONE'):
 col=ash if neg else brown;acc=ochre if neg else rust
 rule(left,565,right,565,'#3A5050' if neg else faint,.65)
 label('VELNIO NEŠTI',left,587,col,8.5,1.55)
 label(txt,(left+right)/2,587,col,8.1,1.35,'c')
 dia(right-29,583.5,3,None,acc,1.1);text('%02d'%n,right,587,10,'heavy',acc,'r',1)
def start(n,section,title,neg=False,foot=True,txt='CORE GAMEPLAY   /   TONE'):
 global page,fg,ac,minor,base
 page=n;fg=light if neg else dark;ac=gold if neg else rust;minor=ash if neg else brown;base=night if neg else paper
 box(0,0,W,H,base);c.bookmarkPage('page%d'%n);c.addOutlineEntry(title,'page%d'%n)
 if n>1:M('## '+title)
 if section:
  knot(56,38,.85,ac);label(section,80,41.5,ac)
 if foot:folio(n,neg,txt=txt)
def end():c.showPage()
def head(s,x,y,sz=36):text(s,x,y,sz,'Bold',fg)
def topic(a,b,x,y,w,limit=0,sz=15,col=None):
 label(a,x,y,ac);M('### '+a)
 return para(b,x,y+23,w,sz,'Regular',col or fg,limit=limit)
def cite(s,u,x,y,sz=10):
 t=text(s,x,y,sz,'med',sea);rule(x,y+2,x+t,y+2,sea,.5);c.linkURL(u,(x,H-y-3,x+t,H-y+sz),relative=0,thickness=0)
 return t
def page_title(s,t):
 head(s,44,87);para(t,45,116,845,16,'Italic',minor,limit=118)
start(1,None,'VELNIO NEŠTI',True,False)
pic(3,0,0,W,526)
for j in range(40):overlay(0,0,W,5*(j+1),deeper,.061*(1-j/42))
rule(43,37,335,37,ochre,.8);rule(601,37,893,37,ochre,.8)
label('ŽEMAITIJA     /     1259',468,40.5,light,10.4,2.4,'c')
text('VELNIO NEŠTI',468,108,66,'cz800',light,'c',2)
box(0,523,W,89,deeper);band(523)
text('The dead know the rest of your song.',44,577,25,'Italic',light)
label('Core gameplay & tone',892,559,gold,9.3,1.6,'r')
label('Design pass    /    01',892,582,ash,8.9,1.6,'r')
M('# VELNIO NEŠTI\n\n*The dead know the rest of your song.*\n\n**Žemaitija, 1259  •  Core gameplay and tone  •  Design pass 01**')
end()
# 2
start(2,None,'A voice under the water',False,False)
pic(4,0,0,383,612,.079,.5)
box(382,0,5,H,rust);rule(392,0,392,H,rust,.8)
x=429;w=461
knot(x+12,39,.84,rust);label('The premise   /   Vaidilutė',x+35,42)
head('A voice under the water',x,91,34.5)
para('Vaidilutė sings over a drowned man. She stops. A woman takes a breath under the water and finishes the line.',x,131,w,21,'Italic',rust,25.5,limit=187)
para('After the battle near Skuodas, the ferry cannot carry the dead away fast enough. Some walk home. Others answer the first living voice they hear. Tonight, that voice is yours.',x,224,w,15.3,'Regular',dark,20.2,limit=288)
topic('A fight', 'Use WASD or the left stick to slip between spears. You sing automatically. Each answer starts at your new position. Catch a soldier with both voices together and his guard breaks.',x,321,w,406)
topic('A run','Gather amber, choose how the song changes and decide which dead to take along. At the ferry, giving up a powerful voice can bring someone home for good.',x,433,w,517)
label('From the brief',x,544,rust,8.3,1.2);text('Setting, cast, chorus and ferry.',x+106,544,10,'med',brown)
label('Proposed',x,560,rust,8.3,1.2);text('Opening scene, passenger choice and all tuning below.',x+106,560,10,'med',brown)
M('**From the brief**  Setting, cast, chorus and ferry.\n\n**Proposed**  Opening scene, passenger choice and all tuning below. This is a design pass. No playtest results are implied.')
rule(x,573,892,573,faint);label('VELNIO NEŠTI',x,594,brown,8.4)
text('02',892,594,10,'heavy',rust,'r',1)
end()
# 3
start(3,'Combat   /   A worked example','Aim with your footsteps',True,True,'FIRST TUNING VALUES   /   STATIC TARGETS')
head('Aim with your footsteps',44,88)
para('Give the player one second to put the second voice somewhere useful.',45,118,850,17,'Italic',ash)
def shield(x,y,hit):
 if hit:dia(x,y,25,deeper,light,1.55)
 poly([(x-9,y-4),(x-7,y-11),(x-2,y-14),(x+3,y-14),(x+8,y-10),(x+9,y-4)],'#7A8780',light,.95)
 rule(x-10,y-4,x+10,y-4,light,1.6);rule(x-1,y-13,x-1,y-7,light,1)
 poly([(x-8,y),(x,y-2),(x+8,y),(x+6,y+9),(x,y+14),(x-6,y+9)],paper,deeper,.8)
 rule(x,y-1,x,y+11,deeper,2.3);rule(x-6,y+4,x+6,y+4,deeper,2)
cx,cy,s=250,343,21
for i in range(-9,12):
 for j in range(-8,9):
  if i%2==0 and j%2==0:circ(cx+i*s,cy+j*s,.85,'#395052')
circ(cx,cy,s*8,None,gold,1.65);circ(cx+6*s,cy,4*s,None,aqua,2.1,[7,4])
for deg in range(0,360,45):
 a=math.radians(deg);dia(cx+8*s*cos(a),cy+8*s*sin(a),3.7,night,gold,1.1)
dia(cx,cy,7,night,gold,1.7);dia(cx,cy,3,gold)
rule(cx+13,cy,cx+6*s-17,cy,light,1,[3,3]);poly([(cx+99,cy-4),(cx+107,cy),(cx+99,cy+4)],light)
b=cx+6*s
dia(b,cy,7,aqua);circ(b,cy,10.5,None,aqua,1)
label('Call',cx,cy-17,gold,9,1,'c');label('Answer',b,cy-17,aqua,9,1,'c')
text('6 tiles',cx+3.45*s,cy+18,11,'med',ash,'c')
for i,j in [(-7,1),(7,1),(7,-1)]:shield(cx+i*s,cy+j*s*sqrt(15),i==7)
label('2.00 s',45,163,ash,9,1.2);dia(86,536,5,None,light,1.1)
text('Two staggered',99,540,11,'med',light);text('One ordinary hit',265,540,11,'med',ash)
M('**Diagram at 2.00 s**  The call starts at (0, 0) and the answer at (6, 0). At radii 8 and 4, the fronts intersect near (7, ±3.87). Two stationary soldiers there stagger. A third at (-7, 3.87) takes a normal hit.')
rule(493,150,493,538,'#3B5353')
for i,(l,body) in enumerate([
('0.00 s    /    Call','Every three seconds a wave spreads at 4 tiles per second. Walk at 6. You can overtake its edge and set up a crossing. Each front travels 9 tiles.'),
('1.00 s    /    Answer','From level two, an answer leaves your new position one second later. Walk right for that second to put the two soldiers on your flank in both paths.'),
('2.00 s    /    Crossing','If call and answer hit the same soldier within 0.30 seconds, he staggers for half a second. Each front hits once per foe. Each pair staggers once per foe.'),
('When cornered    /    Break away','Press Space to slip 5 tiles through bodies every 7 seconds. Trees still block you. Holding still deals ordinary damage without the stagger.')]):
 topic(l,body,521,163+i*101,371,limit=245+i*101,sz=14.1)
end()
# 4
start(4,'Encounter   /   Forest near Skuodas','Four minutes at the split oak',False,True,'ŽEMAITIJOS GIRIOS   /   ROUTE SKETCH')
page_title('Four minutes at the split oak','Draw the patrol away from the funeral party. Stay alive for four minutes while the ferryman takes them across.')
def forest_map():
 rng=random.Random(1259)
 def point(a,b):return (45+a*2.31,169+b*2.37)
 area=[(2,56),(9,35),(19,29),(24,17),(46,10),(70,13),(108,5),(132,9),(153,6),(175,19),(180,34),(193,46),(198,74),(189,91),(182,113),(155,123),(123,120),(105,126),(89,121),(69,128),(40,120),(23,104),(10,95),(7,80)]
 def rough(pts,f=1,span=18):
  res=[]
  for p,q in zip(pts,pts[1:]+pts[:1]):
   x,y=p;u,v=q;n=max(3,int(math.hypot(u-x,v-y)/span))
   for j in range(n):
    k=j/n;res.append((x+(u-x)*k+rng.uniform(-1,1)*f,y+(v-y)*k+rng.uniform(-1,1)*f))
  return res
 for sc,col in [(1.076,'#E7DABF'),(1.035,'#DFD1B2'),(1,'#D6C8A6')]:
  poly(rough([point((i-100)*sc+100,(j-68)*sc+68) for i,j in area],2.4,6),col,'#B09D79',.45)
 def tree(x,y,z):
  rule(x,y,x,y-13*z,sea,.95)
  for n in range(3):
   u=y-z*(15-n*3.4);d=z*(3.25+n*1.1)
   poly([(x,u),(x-d,u+6*z),(x,u+4.9*z),(x+d,u+6*z)],'#657657')
 for i,j,scale in [(33,22,.95),(57,18,.74),(79,23,.85),(119,15,1),(156,20,.82),(171,42,1),(60,54,1.1),(75,60,.85),(45,63,1),(128,55,1.15),(147,57,.8),(160,84,1.05),(120,83,.92),(141,86,1.2),(82,84,1.05),(58,79,.84),(37,96,.86),(82,118,.86),(170,109,.9),(99,113,1),(121,111,.95),(105,34,1)]:
  x,y=point(i,j)
  for dx,dy in [(-6,-5),(6,-3),(1,3)]:tree(x+dx,y+dy,scale*rng.uniform(.8,1.1))
 def path(pts,col,w,dash=None):
  ar=[point(i,j) for i,j in pts]
  p=c.beginPath();p.moveTo(ar[0][0],H-ar[0][1])
  for j in range(1,len(ar),3):
   (a,b),(d,e),(f,g)=ar[j:j+3];p.curveTo(a,H-b,d,H-e,f,H-g)
  c.saveState();c.setStrokeColor(C(col));c.setLineWidth(w);c.setLineCap(1)
  if dash:c.setDash(dash)
  c.drawPath(p);c.restoreState()
 creek=[(16,31),(42,41),(5,47),(27,73),(45,89),(14,87),(38,115)]
 for z,cc in [(12,'#9CAEA0'),(8,'#648D88'),(4,'#86AFA9'),(1,'#DFE0C1')]:path(creek,cc,z)
 routes=[[(46,37),(77,28),(113,40),(145,31)],[(61,105),(78,98),(122,116),(148,104)],[(27,73),(46,64),(81,78),(100,68),(125,60),(156,73),(177,69)],[(100,68),(82,37),(67,49),(46,37),(33,29),(31,61),(27,73),(23,87),(39,114),(61,105),(78,96),(92,95),(100,68)],[(100,68),(113,36),(125,48),(145,31),(162,18),(188,53),(177,69),(163,87),(179,105),(148,104),(124,105),(121,83),(100,68)]]
 for r in routes:path(r,paper,8)
 for k,r in enumerate(routes):path(r,[brown,brown,brown,rust,teal][k],1.3 if k<3 else 2.8,[2,4] if k<3 else None)
 for i,j,name,dy,tag,col in [(46,37,'Burned farm',17,'farm',rust),(27,73,'Ford',19,'ford',rust),(61,105,'Fallen idol',20,'idol',rust),(100,68,'Split oak',23,'oak',dark),(145,31,'Watch platform',18,'watch',teal),(177,69,'Cart',19,'cart',teal),(148,104,'Burial mound',20,'mound',teal)]:
  x,y=point(i,j);circ(x,y,13 if tag=='oak' else 10,paper,col,.85)
  if tag=='oak':
   poly([(x-7,y+6),(x-2,y+2),(x-4,y-8),(x-11,y-13),(x-14,y-20),(x-11,y-19),(x-9,y-14),(x-5,y-14),(x-8,y-25),(x-5,y-24),(x,y-9),(x+5,y-20),(x+2,y-26),(x+6,y-24),(x+8,y-16),(x+15,y-21),(x+12,y-15),(x+5,y-10),(x+2,y),(x+6,y+6)],dark)
   rule(x+6,y-17,x+16,y-14,rust,2)
  elif tag=='mound':
   poly([(x-8,y+5),(x-6,y+1),(x-2,y-2),(x+4,y-2),(x+8,y+5)],col);rule(x,y-2,x,y-7,col,1.5)
  elif tag=='cart':
   poly([(x-8,y-4),(x+5,y-4),(x+3,y+1),(x-5,y+1)],col)
   for a in [-4,3]:circ(x+a,y+3,2,paper,col,1.4)
  elif tag=='watch':
   for z in [-1,1]:rule(x+z*4,y+6,x+z*3,y-5,col,1.4)
   box(x-6,y-5,12,3,col);rule(x+3,y-1,x-3,y+4,col,1)
  elif tag=='ford':
   for z in [-4,0,4]:poly([(x+t,y+z+sin(t*.6)*.9) for t in range(-6,7)],None,sea,1.5,False)
  elif tag=='farm':
   box(x-6,y-1,12,6,col);poly([(x-8,y-1),(x-1,y-7),(x+8,y-1)],col);box(x-2,y+1,3,4,paper)
  else:dia(x,y-2,5,None,col,1.6);rule(x-5,y+5,x+5,y-6,col,1.4)
  tw=width(name,'heavy',10.2);box(x-tw/2-3,y+dy-9,tw+6,12,paper);text(name,x,y+dy,10.2,'heavy',col,'c')
 for x0,col,title in [(51,rust,'Shrine detour'),(206,teal,'Cart circuit'),(350,brown,'Crosscuts')]:
  rule(x0,505,x0+24,505,col,2 if x0<350 else 1.4,[2,3] if x0==350 else None);text(title,x0+32,509,10.6,'med',col)
forest_map()
text('200 × 135 tiles    /    Two loops, a central crossing and two bypasses',45,539,10,'med',brown)
M('**Route sketch**  The forest has two connected loops over 200 × 135 tiles. West runs from oak to farm, ford and idol. East runs from oak to platform, cart and mound. Central and outer crosscuts allow switching sides without backtracking.')
for j,(t,body) in enumerate([
('0:00   /   One voice','Start in control. A levy patrol bunches by the oak. A crossbow clicks and paints a firing lane. Sidestep the bolt as the first pulse reaches them.'),
('0:20   /   The first answer','The first patrol drops enough amber for level two. Pause for a choice of three supports. Two spearmen split around you as the answer enters.'),
('0:45   /   A fork','Red cloth marks the shrine. Two spears guard its narrow approach. East, a cart blocks bolts and leaves a wide escape past the burial mound.'),
('2:00   /   A change of ground','A crossbowman takes the high path. Draw his shot into the cart, then double back through a gap while the spears commit to their thrust.'),
('3:20   /   The standard','An elite rallies nearby levies behind its banner. Stagger the bearer to break ranks or run out the clock. At 4:00 an oar strikes wood. The road clears.')]):
 topic(t,body,538,158+81*j,356,limit=232+81*j,sz=13.1)
end()
# 5
start(5,None,'Three bites for Žemyna',False,False)
box(0,0,382,H,night);box(382,0,4,H,rust);rule(391,0,391,H,rust,.8)
def offering():
 ox,oy=190,297
 rng=random.Random(137)
 def arc(a,b,r,n=60):
  return [(ox+r*math.cos(u),oy+r*math.sin(u)) for u in [a+(b-a)*i/n for i in range(n+1)]]
 for r,w in [(157,.5),(147,.75),(143,.6)]:circ(ox,oy,r,None,ochre,w)
 for i in range(36):
  x,y=arc(pi*i/18,pi*i/18,152,1)[0];dia(x,y,2.1,ochre)
 for a in range(0,360,45):
  x,y=arc(a*pi/180,a*pi/180,152,1)[0];dia(x,y,8,night,ochre,1);dia(x,y,3.8,ochre)
 for sign in (-1,1):
  for j in range(2):
   def stalk(t):
    return ox+sign*((95+28*j)*sin(1.95*t+.02)+11),oy+104-(171-17*j)*t
   stem=[stalk(i/50) for i in range(51)]
   poly(stem,None,ochre,1.3,False)
   for i in range(7):
    for side in [-1,1]:
     t=.66+i*.049+side*.009;x,y=stalk(t);a,b=stalk(t+.04);u,v=stalk(t+.077)
     q=side*sign
     poly([(x,y),(a+q*7,b+2),(u+q*10,v-2),(a+q*2,b-2)],gold if j==0 else ochre)
     rule(u+q*10,v-2,u+q*14-sign*4,v-15,ochre,.7)
   for t in [.22,.40]:
    x,y=stalk(t);poly([(x,y),(x+18*sign,y-26),(x+19*sign,y-47),(x+11*sign,y-20)],ochre)
 # Loaf and slices, graphic cross-section
 for piece in range(3):
  x=ox-48+piece*45;y=oy-12+(1 if piece!=1 else -1)*5
  mat=[(x-22,y+21),(x-25,y-3),(x-20,y-16),(x-10,y-24),(x+2,y-27),(x+17,y-24),(x+24,y-18),(x+30,y-9),(x+31,y+16),(x+25,y+23),(x-14,y+26)]
  poly(mat,'#AB5834',deeper,2)
  face=[(x-24,y-1),(x-20,y-14),(x-7,y-20),(x+7,y-20),(x+18,y-13),(x+22,y+2),(x+21,y+21),(x-10,y+23),(x-19,y+20)]
  poly(face,paper,night,1.5)
  for i in range(43):
   xx=rng.uniform(-18,17);yy=rng.uniform(-16,20)
   if (xx/20)**2+(yy/24)**2<1:rule(x+xx,y+yy,x+xx+1.4,y+yy-rng.random()*2,night,.6+rng.random()*.6)
  for k in range(6):rule(x+24,y+15-k*4,x+29,y+11-k*4,night,.85)
 for t in (-1,0,1):
  x=ox+44*t
  dia(x,oy+37,3.5,gold)
  for d in (-1,1):
   poly([(x,oy+43),(x,oy+54),(x+d*9,oy+65),(x+d*11,oy+75),(x+d*15,oy+85)],None,ochre,.95,False)
   rule(x+9*d,oy+65,x+18*d,oy+61,ochre,.9)
   rule(x+11*d,oy+75,x+5*d,oy+81,ochre,.7)
  rule(x,oy+52,x,oy+95-abs(t)*7,ochre,.95)
 for r in (16,8):dia(ox,oy-80,r,None,ochre,1.4)
 for i in range(8):
  a=i*pi/4
  rule(ox+20*cos(a),oy-80+20*sin(a),ox+31*cos(a),oy-80+31*sin(a),ochre,1.2)
 label('The fallen idol',190,77,gold,10.2,2.2,'c')
 text('“He never ate the heel.”',190,513,21,'Italic',light,'c')
 text('“Leave him the middle.”',190,539,21,'Italic',light,'c')
offering()
x=429;w=462
knot(x+12,39,.84,rust);label('Shrine   /   Optional encounter',x+35,42)
head('Three bites for Žemyna',x,91,34.5)
para('A woman in the rain holds out three pieces of rye bread. The flour on her sleeves is dry.',x,133,w,20,'Italic',rust,25,limit=186)
M('> “He never ate the heel.”\n>\n> “Leave him the middle.”')
para('The spearmen can be killed or drawn away. Reach the idol and press E to pause. Show the cost of each choice before the player commits.',x,214,w,15,'Regular',dark,20,limit=276)
topic('Eat the bread','Recover 30% of maximum health now. The woman brushes the crumbs off your coat. “You have a long walk.”',x,298,w,363,14.7)
topic('Lay it on the earth','Each fight, your first three crossings root nearby infantry for two seconds. Spend one morsel per wave pair that connects. Grains stitched into your hem show how many remain.',x,380,w,467,14.7)
rule(x,476,892,476,faint)
para('Leave freely and keep moving. Either choice earns the same quiet kindness. Let the player decide who needs feeding.',x,500,w,14.3,'Italic',teal,18,limit=542)
M('**Cultural note**  The offering draws on a later account of a wake. The woman, rite in this setting and combat effects are inventions.')
rule(x,565,892,565,faint);label('Fiction drawn from a later account   /   see p. 11',x,587,brown,8.2,1.1);text('05',892,587,10,'heavy',rust,'r',1)
end()
# 6
start(6,'Progression   /   Vaidilutė','Seven voices, two moving fronts',False,True,'A SUPPORT CHANGES THE ATTACK   /   A VOICE JOINS AT EVERY LEVEL')
page_title('Seven voices, two moving fronts','Let players hear the choir growing while they can still see the ground under their feet.')
label('What the song gains',45,156,rust)
M('### What the song gains')
for j,(name,body) in enumerate([
('Pradžia','One voice sends the call.'),
('Atgarsis','The answer makes a crossing possible.'),
('Rauda','The weaver’s low line marks foes hit by the song for the next arrow.'),
('Šauksmas','A high cry lets crossings interrupt a committed spear thrust.'),
('Užkalbėjimas','Each crossing makes a foe take 10% more damage. The curse stacks three times.'),
('Vėlių balsai','Once per phrase, a dying cursed foe sends a pulse. It cannot trigger another.'),
('Sutartinė','At three stacks the curse bursts, hits nearby foes and falls to one stack.')]):
 y=188+j*53.5
 if j<6:rule(58,y,58,y+54,'#B19B75',.9)
 dia(58,y,11.3,rust);text(str(j+1),58,y+3.4,9,'heavy',light,'c')
 text(name,82,y+4,15.2,'Bold',dark)
 para(body,82,y+20,339,12.5,'Regular',brown,15.2,False,y+37)
 M(str(j+1)+'. **'+name+'**  '+body)
rule(450,147,450,543,faint)
x=480;w=410
label('The first support   /   Pick one',x,156,rust)
M('### The first support  /  Pick one')
for j,(name,note,body) in enumerate([
('Aidas','Double back','The call returns for half damage. The outward call loses 20%. Lead pursuers back across its path.'),
('Darnumas','Cut across','Crossings add a full hit. Single hits deal 20% less. Aim for the space between two spearmen.'),
('Ilgesys','Hold a lane','Hits slow infantry for one second. Both fronts lose two tiles of range. Play close to cover.')]):
 y=191+j*80
 text(name,x,y,18,'Bold',teal);label(note,891,y-2,rust,8.4,1.2,'r')
 para(body,x,y+20,w,13.8,'Regular',dark,17.4,False,y+56)
 M('**'+name+' · '+note+'**  '+body)
rule(x,418,891,418,faint)
topic('Level three   /   A second weapon','The bow fires every two seconds at a marked foe, or the nearest if none are marked. Rauda makes its next hit 50% stronger. Aidas can mark a pursuer on the return.',x,441,w,518,13.8)
para('Later levels rotate answers and harmonies. Keep the two main fronts legible.',x,529,w,12.8,'Italic',teal,15.1,limit=546)
end()
# 7
start(7,None,'One seat left',True,True,'RUN STRUCTURE   /   THE WEAVER')
pic(2,0,0,W,222,.5,.5);band(221)
knot(56,253,.85,gold);label('Between fights   /   The ford',80,257,gold)
head('One seat left',44,308,38)
para('“That one with the low voice,” says the ferryman. “Her boy has been waiting on the other bank.”',45,339,847,18.3,'Italic',light,23.5,limit=363)
x=45
for title,body in [
('Send the weaver','Her line falls silent. Lose Rauda’s arrow bonus for one fight. Another voice then takes her part. Her pattern is safe in the village even if you die.'),
('Ask her to stay','Keep the bonus through the next fight. Win and she crosses with the next boat. Die and you must find her again on a later run.'),
('When the pattern is safe','Next run, start with a woven belt that widens the crossing window to 0.45 seconds, or keep the boots that cut two seconds off Break Away.')]:
 topic(title,body,x,389,260,490,13.7)
 x+=292
rule(45,500,892,500,'#3B5353')
para('Aim for four fights and two bosses across forest and bog in 20 to 25 minutes. The ferry never costs your first two voices. Death clears amber, levels and supports. Retry with one voice and any patterns the village has kept.',45,524,846,12.6,'ui',ash,17.2,limit=544)
M('**Continuity**  The call and answer stay for the rest of the run once earned. At a later ferry, use a different passenger if the weaver has already crossed.')
end()
# 8 branch
start(8,'A sample run   /   Branching roads','What lies on the other bank?',False,True,'ROUTE CHOICE   /   OUTSIDE THE BATTLEFIELD')
page_title('What lies on the other bank?','Show both roads before the ferry decision. A player can afford to be generous if they know what is coming.')
box(0,141,W,176,night)
def marker(x,y,kind,col):
 circ(x,y,16,night,col,1.1);circ(x,y,13.4,night,col,.55)
 if kind=='wood':
  for j in range(3):poly([(x,y-10+4*j),(x-4-j,y-3+4*j),(x+4+j,y-3+4*j)],col)
  rule(x,y+3,x,y+9,col,1.6)
 elif kind=='boat':
  poly([(x-10,y),(x+10,y-2),(x+5,y+5),(x-6,y+5)],col)
  rule(x-5,y-7,x+7,y+6,col,1.8)
 elif kind=='bow':
  poly([(x-6,y-9),(x+4,y-5),(x+6,y),(x+4,y+5),(x-6,y+9),(x-2,y)],None,col,1.1)
  rule(x-8,y,x+8,y,col,1.2);poly([(x+5,y-3),(x+10,y),(x+5,y+3)],col)
 elif kind=='bog':
  for j in range(3):poly([(x+i,y-4+4*j+1.6*math.cos(.55*i+j)) for i in range(-8,9)],None,col,1.6,False)
 elif kind=='relic':
  poly([(x-7,y-7),(x-7,y),(x-5,y+5),(x,y+9),(x+5,y+5),(x+7,y),(x+7,y-7)],None,col,1.2)
  rule(x,y-5,x,y+5,col,2);rule(x-4,y-2,x+4,y-2,col,2)
 elif kind=='idol':
  dia(x,y,8,None,col,1.3);dia(x,y,4,col);rule(x-8,y+7,x+8,y-7,col,1)
 else:
  for i in range(5):rule(x-6+i*3,y+6,x-8+i*4,y-7+abs(i-2)*1.5,col,1.5)
  rule(x-8,y+6,x+8,y+6,col,1.4)
def track(nodes,col,w=1.1):
 poly(nodes,None,col,w,False)
track([(75,226),(223,226)],paper)
for d,col in [(-1,gold),(1,aqua)]:
 track([(223,226),(267,226),(322,226+43*d),(406,226+43*d),(455,226+43*d),(506,226),(544,226)],col,1.6)
track([(544,226),(847,226)],paper)
for x,y,k,col,t in [(75,226,'wood',light,'Split oak'),(223,226,'boat',light,'Ferry'),(384,183,'bow',gold,'Ridge road'),(384,269,'bog',aqua,'Reed ford'),(544,226,'relic',light,'The Holy Relic'),(697,226,'bog',light,'Two bog fights'),(847,226,'mother',light,'Bog Mother')]:
 marker(x,y,k,col)
 yy=y+34 if y!=183 else y-23
 text(t,x,yy,12.2,'med',col,'c')
M('**Example route**  Split oak → ferry → ridge road or reed ford → The Holy Relic → two bog fights → Bog Mother.')
for x,l,t,body in [
(45,'Ridge road    /    Hunt','Keep the weaver close','Kill the standard bearer before he reaches the farm. Crossbows cover the straight road. Rauda and the bow can reach him behind the levies. Win a barbed arrow that pins one target but takes longer to draw.'),
(493,'Reed ford    /    Hold','Let her take the boat','Hold a shallow crossing for three minutes. The drowned rise once. Aidas catches them on the return. Win a second song socket and fit Ilgesys beside it, trading reach for a slower pursuit.')]:
 label(l,x,351,rust);M('### '+l)
 text(t,x,381,21,'Bold',teal);M('**'+t+'**')
 para(body,x,405,393,14,'Regular',dark,18.3,limit=482)
rule(45,493,891,493,faint)
para('Shuffle which enemies and rewards appear on each road. Keep the terrain familiar. At each level, pause to offer three compatible rewards. Allow free swaps while paused. A new voice joins regardless of the choice.',45,518,844,12.7,'ui',brown,18,limit=543)
end()

# 8
start(9,'Writing   /   Gallows humour','The price of a return trip',False,True,'DIALOGUE STUDIES   /   THE FERRY')
page_title('The price of a return trip','Let people care about small things. Give the terrible thing in the same scene time to land.')
pic(1,44,154,432,288)
rule(44,443,476,443,rust,1.9)
label('Keltininkas   /   From the brief',44,473,rust,8.8)
text('„Gyvus keliu už pinigus. Mirusius irgi.“',44,504,19.5,'Italic',dark)
text('“I charge to ferry the living. The dead too.”',44,530,16,'Regular',brown)
M('### Keltininkas  /  From the brief\n\n> „Gyvus keliu už pinigus. Mirusius irgi.“\n>\n> “I charge to ferry the living. The dead too.”')
x=517;w=376
label('A returning customer   /   New scene',x,164,rust,9,1.13)
M('### A returning customer  /  New scene')
para('A drowned knight puts one dripping boot aboard. The ferryman holds out his palm.',x,192,w,15,'Regular',dark,20,limit=236)
for i,(who,said) in enumerate([('Knight','“I paid you yesterday.”'),('Ferryman','“Yesterday I took you across.”')]):
 label(who,x,258+30*i,teal,8.3,1)
 text(said,x+83,259+30*i,16.3,'Italic',dark)
 M('**'+who+'**  '+said)
para('The knight tips out his purse. A minnow lands on the plank. The ferryman slips it back into the river and steadies the boat for him.',x,323,w,14.7,'Regular',dark,19,limit=365)
rule(x,369,892,369,faint)
topic('Who gets the joke','The ferryman is particular about his trade. Give a knight the same dignity as anyone else in the queue. End on the hand that steadies the boat.',x,396,w,466,13.6)
topic('Where to keep quiet','On the player’s first death, cut the song mid-vowel. Let the queue make room. Save the fare dispute for a later visit.',x,490,w,550,13.6)
end()
# 9
start(10,'Art & sound   /   Readability','What survives the rain',True,True,'SUPPLIED CONCEPT ART   /   NIGHT SONG')
head('What survives the rain',44,88)
pic(5,44,124,564,317)
rule(44,442,608,442,ochre,1)
label('Vaidilutė   /   From the brief',44,473,gold,8.8,1.25)
text('„Aš viena. Balsų daugiau.“',44,507,22,'Italic',light)
text('“I’m alone. There are more voices.”',44,533,16,'Regular',ash)
M('> Vaidilutė, from the brief\n>\n> „Aš viena. Balsų daugiau.“\n>\n> “I’m alone. There are more voices.”')
for j,(l,b) in enumerate([
('Find her feet','Give the cream mantle two loose red ribbons and keep an ivory ellipse under her feet. Fade the canopy where it hides the player.'),
('Read the attack','A solid amber call and a broken turquoise answer cross. A woven diamond snaps shut on a stagger. Enemy shots draw a straight, narrowing lane.'),
('Hear the shot','Play the bowstring click over the voices. Let the rain recede for a new singer’s first two notes. Share one clock for sound and combat.'),
('Play in silence','A tightening stitch at her feet counts down to the answer. Keep it visible with effects reduced. No button needs to land on a beat.')]):
 topic(l,b,642,130+109*j,250,limit=228+109*j,sz=13.3)
end()
# 10
start(11,'History & folklore   /   Reference notes','What belongs to 1259?',False,True,'HISTORICAL ANCHORS   /   FICTIONAL TREATMENT')
page_title('What belongs to 1259?','Keep the conflict local. Give each borrowed tradition a place, a source and a reason to be here.')
def refs(items,x,y):
 for title,slug in items:
  u='https://www.vle.lt/straipsnis/'+slug+'/'
  size=cite(title,u,x,y,10.2);x+=size+20
  M('['+title+' · Visuotinė lietuvių enciklopedija]('+u+')')
cols=[(44,169,'A battle near Skuodas','Samogitians and the Livonian Order fought near Skuodas in early 1259. The Battle of Durbe followed in July 1260, in present-day Latvia.','Open after Skuodas. A lone rider leads a spare horse past a burned farm. Keep Durbe ahead of the characters. The blocked ferry is our fiction.',[('Skuodo mūšis','skuodo-musis'),('Durbės mūšis','durbes-musis')]),
(499,169,'A song from elsewhere','Sutartinės are associated with northeastern Lithuania. In one form, three voices enter in canon. Other forms alternate groups of singers.','The weaver learned her part farther east. Write original, interlocking lines. The battle song is a fantasy adaptation. Consult practitioners before recording.',[('Sutartinės','sutartines')]),
(44,376,'Earth and the dead','Later accounts associate Žemyna with the earth and describe an offering of three morsels of bread and meat, with beer poured out at a wake.','Borrow the three portions for the fallen idol. The choice, its battle effects and its placement in a 1259 forest are inventions. Play the woman’s hospitality straight.',[('Žemyna','zemyna')]),
(499,376,'A useful neighbour','In Lithuanian folklore, velnias can live under a stone or in a bog, help a wronged person and undertake difficult work such as building a bridge.','Let Velnias mend a bridge before he names his price. He wants the first sound across it. Take the shortcut and lose your opening call. The long way is free.',[('Velnias','velnias')])]
for x,y,t,a,b,sources in cols:
 sub(t,x,y,20,teal)
 ny=para(a,x,y+24,391,13.6,'Regular',dark,17.7,limit=y+66)
 ny=para(b,x,ny+6,391,13.6,'Italic',brown,17.7,False,limit=y+142);M('*'+b+'*')
 refs(sources,x,y+153)
rule(44,343,892,343,faint);rule(468,148,468,530,faint)
label('Linked sources   /   Visuotinė lietuvių enciklopedija',44,549,rust,8.4,1.1)
text('Roman type gives context. Italics mark the proposed fiction.',892,549,10,'med',brown,'r')
end()
# 11
start(12,None,'The second sidestep',True,False)
pic(4,551,0,385,H,.481,.5)
box(546,0,5,H,rust);rule(540,0,540,H,ochre,.85)
knot(56,39,.85,gold);label('First playtest   /   Proposed checks',80,42,gold,9.3)
head('The second sidestep',44,93,35.8)
para('The first time, you move to dodge a bolt. The second time, you move to put a voice behind a man.',45,132,463,19,'Italic',light,23.4,limit=183)
for j,(l,b) in enumerate([
('01     /     Can players aim the song?','Give five new players the same patrol. After one crossing, ask them to stagger a different pair. Can four of five do it within two tries? If they miss, show the next origin before adding damage.'),
('02     /     Does the route matter?','Replay with Aidas, then Darnumas. Watch where players turn. If both builds circle the oak, move cover or a firing lane before enlarging the map. Repeat one fight muted.'),
('03     /     Would they give up a voice?','Play the ferry scene twice, once with the weaver audible and once without. Ask what they lost and why they chose it. If they only remember a percentage, give her a line earlier.')]):
 topic(l,b,45,214+100*j,455,limit=293+100*j,sz=13.5)
rule(45,499,504,499,'#3B5353')
para('Start with one singer, one forest, one shrine and one ferry decision. Save the wider roster and campaign until this works.',45,521,461,11.3,'med',ash,15.2,limit=552)
text('Original concept plates supplied with the brief. Translations await native review.',45,560,10.2,'Italic',ash)
label('VELNIO NEŠTI',45,587,gold,8.5,1.45)
label('Design pass    /    01',275,587,ash,8.1,1.2,'c')
text('12',504,587,10,'heavy',gold,'r',1)
end()
M('---\n\n*Working title and reference art from the supplied VELNIO-NESTI production package. The portrait studies, cast, ford, ferry and song images are concept art. The illustrated PDF adds an original route sketch, crossing diagram and offering emblem. The two Lithuanian quotations are from the brief. English translations are drafts for native-speaker review. No historical performance, gameplay build or playtest data is represented.*')
c.save()
Path('output/VELNIO-NESTI-Design.md').write_text('\n\n'.join(md)+'\n')
