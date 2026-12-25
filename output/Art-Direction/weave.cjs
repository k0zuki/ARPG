// VELNIO NEŠTI / Vaidilutė. Native-resolution indexed pixel drawings.
// Run using Node with pngjs. Creates a new sheet. No source artwork is processed.
const fs=require('fs'), {PNG}=require('pngjs');
const W=56,H=48,Ox=28,Oy=42;
const colors={
 '#':'141318','q':'281b20','k':'462b24','t':'734527','o':'a36d3e','a':'ca9756','g':'e1b870','w':'f2d394','i':'fff0c1',
 'u':'a44a33','f':'cc704e','s':'ec9a6b','l':'ffca8c','e':'ffdfa6',
 'B':'4e3431','D':'7d5545','T':'a67c56','V':'423238',
 'b':'162429','d':'203833','j':'2e5144','p':'41715f','v':'75a086',
 'A':'594034','M':'91705a','N':'b09a78','O':'d5bd98','P':'eed9b0','X':'ffedc5','Y':'fff6d2',
 'm':'641e23','r':'a12b24','R':'d13c23','E':'f0643b',
 'C':'fcaf36','J':'d47524','W':'fff6aa','H':'91d5cb'};
const ink=Object.fromEntries(Object.entries(colors).map(([k,v])=>[k,parseInt(v+'ff',16)]));
let px;
function dot(x,y,c){x=Math.round(x)+Ox;y=Math.round(y)+Oy-33;if(x<1||x>=W-1||y<1||y>=H-1)throw Error('outside frame '+x+','+y);px[y][x]=c}
function ln(c,x,y,u,v){let count=Math.max(Math.abs(x-u),Math.abs(y-v),1);for(let step=0;step<=count;step++)dot(x+(u-x)*step/count,y+(v-y)*step/count,c)}
function path(c,...xy){for(let j=2;j<xy.length;j+=2)ln(c,...xy.slice(j-2,j+2))}
function area(c,...v){
 const ys=v.filter((_,idx)=>idx%2);
 for(let y=Math.min(...ys);y<=Math.max(...ys);y++){
  let xx=[];
  for(let i=0;i<v.length;i+=2){const [x0,y0]=v.slice(i,i+2),[x1,y1]=v.slice((i+2)%v.length,(i+2)%v.length+2);
   if(y0==y1)continue;
   if(y>=Math.min(y0,y1)&&y<Math.max(y0,y1))xx.push(x0+(y-y0)*(x1-x0)/(y1-y0))}
  xx.sort((a,b)=>a-b);
  for(let j=1;j<xx.length;j+=2)ln(c,Math.round(xx[j-1]),y,Math.round(xx[j]),y);
 }path(c,...v,v[0],v[1])
}
function block(x,y,rows){rows.forEach((s,j)=>s.split('').forEach((ch,i)=>{if(ch!=='.')dot(x+i,y+j,ch)}))}
function head(x,y,vox){
 // forehead, pale plait, temple, cheek. Mouth, chin and neck have distinct values.
 block(x-6,y,[
 '....######....',
 '..##awgwwg##..',
 '.#gwaoggagwa#.',
 '.#atogwggotga#',
 '.#tllsaawgaat#',
 '.#flsslfotga#.',
 '.#ufsuqkfkgt#.',
 '.##lll#lsfak#.',
 '#slsfllsuoak#.',
 '.#smrssfkoa#..',
 '..#lssfufk#...',
 '...##ufss#....',
 '....#fsll#....'
 ]);
 if(vox){ln('t',x-4,y+6,x-2,y+6);ln('q',x-1,y+7,x+1,y+7);dot(x-4,y+9,'m');dot(x-3,y+9,'q');dot(x-3,y+10,'m');dot(x-4,y+10,'u');dot(x-2,y+9,'s')}
 dot(x+1,y+1,'i');dot(x-3,y+2,'w');dot(x+4,y+3,'w');dot(x-4,y+4,'l');
}
function braid(x,y,f,mode){
 const drift=Math.round(Math.sin(Math.PI*f/4));
 const arm=mode==2?2:mode==1?3:0;
 for(let j=4;j>=0;j--){
  let a=x+Math.round(j*arm/4)+(j>1?drift:0)+j%2;
  block(a-2,y+2*j,j%2?['#tog#','#agt#','.##..']:['#wgo#','#oat#','.##..'])
 }
 let end=x+arm+drift; block(end-2,y+10,['.mrm.','.ag#.','.ot#.','..#.'])
}
function belt(x,y,f,m){
 // two ends of the juosta, attached to the right hip.
 let t=Math.PI*f/4;
 for(const n of [1,0]){
 let len=(m===0?10:m===1?17:19)-n*3;
 for(let j=len;j>=0;j--){
   let lift=m===0?0:m===1?-2:-3;
   let a=j/len,h=y+Math.round((m==0?3:1)*a+n*a*5+Math.sin(j*.5+t+(n?.68:0))*a*1.65+lift*a);
   dot(x+j,h+1,'m');dot(x+j,h,'R');if(j+1<len)dot(x+j,h-1,j%5==1?'g':'E');
 }
 }
}
function draw(mode,f){
 px=Array.from({length:H},()=>Array(W).fill(''));
 let go=mode===1, call=mode===2;
 let y=go?[0,0,-1,-1,0,0,-1,-1][f]:call?[0,0,-1,-1,-1,-1,0,0][f]:f>2&&f<6?1:0;
 let dx=go?-2:0, flutter=Math.round(1.2*Math.sin(Math.PI*f/4));
 let foot=go?[-4,-3,0,3,4,3,0,-3][f]:-3;
 // legs and leather shoes
 for(let k=0;k<2;k++){
  let step=(k==0?foot:-foot),lift=go?Math.max(0,Math.round(2*Math.sin((k?f:f+4)*Math.PI/4))):0;
  let xx=Math.round(step*1.2)-(k===1?0:1);
  area('#',-3,23,2,23,xx+2,31-lift,xx-2,31-lift);
  block(xx-3,28-lift,['..#DT#','..#TB#','.#DBB#','#TDBB#','######']);
 }
 let skirt=go?3:0, e=flutter+(call?1:0);
 // hem, wet folds, deep green wool
 area('#',-4+dx,18,4,18,7+skirt,24,9+skirt+e,29,5+skirt,30,-6,30,-9,29,-7,24);
 area('d',-3+dx,18,3,18,6+skirt,24,8+skirt+e,28,5+skirt,29,-6,29,-8,28,-6,24);
 area('j',dx-3,18,1,18,3+skirt,28,-7,28);
 area('p',dx-3,19,dx-2,19,-4+skirt,27,-7,28);
 path('b',dx+1,19,1+skirt,24,1+e+skirt,29);
 path('p',dx+2,21,4+skirt,26,4+skirt+e,28);
 path('b',dx-2,20,-3+skirt,27);
 path('r',-7,27,-3,28,5+skirt,28,7+skirt+e,27);
 dot(-6,27,'R');dot(-2,28,'R');
 // shoulders, torso
 let arm=call?[1,3,5,6,6,6,5,2][f]:0;
 let swing=go?[2,1,-1,-2,-3,-1,1,2][f]:0;
 area('#',dx-4,11+y,dx+4,11+y,dx+7,15+y,dx+4,19+y,dx-4,19+y,dx-6,16+y);
 area('j',dx-3,11+y,dx+2,11+y,dx+3,18+y,dx-4,18+y);
 for(let side of [-1,1]){
    let ax=dx+side*4,ay=11+y;
    let xx=dx+side*(8+arm)+swing*side; if(!go&&!call)xx=dx+side*9;
    let yy=y+(call?19-Math.round(arm*.45):18)+Math.abs(swing<0?swing:0);
    if(go&&side==-1)yy-=2;
    let cx=dx+side*(10+arm)+flutter+(side==1&&go?4:0);
    let cy=y+(call?22-Math.round(arm*.3):20)+side;
    let shadow=side==1?'N':'O',tone=side==1?'P':'X';
    area('#',dx,ay,ax,ay-1,xx,yy-2,cx,cy,dx+side*5,cy+1,dx,ay+2);
    area(shadow,dx,ay,ax,ay,xx-side,yy-1,cx-side,cy-1,dx+side*5,cy,dx,ay+1);
    area(tone,dx,ay,ax,ay,xx-side,yy-1,dx+side*5,ay+5,dx,ay+1);
    path('Y',ax,ay,xx-side,yy-1);
    path('M',ax,ay+2,dx+side*5,ay+6,dx+side*6,cy-1);
    path('r',dx+side*4,cy-1,dx+side*6,cy-1,cx-side,cy-2);
    if(call&&arm>2){
      let dir=side;
      ln('d',xx-dir*2,yy,xx+dir,yy);ln('#',xx-dir*2,yy+1,xx+dir,yy+1);
      ln('#',xx,yy,xx+3*dir,yy-1);ln('#',xx,yy-1,xx+3*dir,yy-2);
      ln('s',xx+dir,yy,xx+3*dir,yy-1);dot(xx+dir,yy-1,'l');dot(xx+2*dir,yy-1,'l');
    }else{
      block(xx-1,yy-1,['#d#','#j#','#f#','#ls','#u#','.##'])
    }
 }
 block(dx-4,y+14,['#PObdjjbd','#Njpppjd#','#jpjpjdj#','#ppjjjdd#','#jppjddb#']);
 block(dx-5,y+18,['#mrrrRmrmr#','#RagogRagR#','.#rmmrmrm#']);
 belt(dx+4,19+y,f,mode);
 if(arm<3){
    // Crooked edge of the short wool mantle
    let x=dx+flutter;
    area('#',dx-4,9+y,dx-8,12+y,dx-10,17+y,dx-6,16+y,dx,14+y,x+9,18+y,x+10+(go?3:0),19+y,dx+8,12+y,dx+4,10+y);
    area('N',dx-3,10+y,dx-7,12+y,dx-9,16+y,dx-4,14+y,dx,13+y,x+9+(go?2:0),18+y,dx+7,12+y,dx+3,10+y);
    area('P',dx-3,10+y,dx-7,12+y,dx-9,15+y,dx-5,13+y,dx,13+y,x+8,16+y,dx+6,12+y,dx+2,10+y);
    path('X',dx-8,13+y,dx-5,11+y,dx-1,12+y,dx+3,11+y,dx+6,12+y);
    path('r',dx-9,16+y,dx-5,14+y,dx,13+y,dx+3,15+y,x+8,17+y);
    dot(dx+1,13+y,'M');dot(dx+2,13+y,'M');
 }
 head(dx-(go?1:0),y,call&&arm>2);
 // bronze ring brooch at the far collar and a lowered plait on the opposite side.
 block(dx-6,11+y,['.tCt.','#WqJ#','#Jqo#','.o.o.']);
 braid(dx+5,8+y,f,mode);
 return px;
}
function sheet(){
 const out=new PNG({width:8*W,height:H*3});out.data.fill(0);
 for(let m=0;m<3;m++)for(let f=0;f<8;f++){
   const pic=draw(m,f);pic.forEach((row,y)=>row.forEach((ch,x)=>{
    if(!ch)return;if(!ink[ch])throw Error(ch);
    out.data.writeUInt32BE(ink[ch],4*((m*H+y)*8*W+f*W+x))
   }))
 }
 fs.writeFileSync('output/Art-Direction/05-Vaidilute.png',PNG.sync.write(out))
}
sheet()
