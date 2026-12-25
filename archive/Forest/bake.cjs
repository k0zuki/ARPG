// Author the ground at 16 logical pixels per tile, then place solid and soft scenery.
const {PNG}=require('pngjs'),fs=require('fs'),f=require('./forest.js')
const {W,H,T,grid,border,road,depth,features,sites,fires,edges,side,clear,solid,cell,channel,Pt,stats,report,pathVia,randgen,clamp,mix,snap,dist,xy,key}=f;
const {floor,round,abs,min,max,sin,cos,hypot,sqrt,pow}=Math;
const random=randgen(1259),pick=a=>a[floor(random()*a.length)],m=(a,b)=>a+(b-a)*random();
const noiseData=Float32Array.from({length:1024*1024},()=>random()*2-1);
function noise(x,y){
 let a=floor(x),b=floor(y),u=x-a,v=y-b;
 u=u*u*(3-2*u);v=v*v*(3-2*v);
 const i=(b&1023)*1024,j=((b+1)&1023)*1024,c=a&1023,d=(a+1)&1023;
 return mix(mix(noiseData[i+c],noiseData[i+d],u),mix(noiseData[j+c],noiseData[j+d],u),v);
}
const width=W*T,height=H*T,im=new PNG({width,height}),d=im.data;
function col(x,y,r,g,b){
 if(x<0||y<0||x>=width||y>=height)return;
 const i=(y*width+x)*4;d[i]=clamp(r|0,0,255);d[i+1]=clamp(g|0,0,255);d[i+2]=clamp(b|0,0,255);d[i+3]=255
}
function p(x,y,add,rr=1,gg=1,bb=1){
 const i=4*(y*width+x);col(x,y,d[i]*rr+add,d[i+1]*gg+add,d[i+2]*bb+add)
}
function sample(a,x,y){x=clamp(x,.001,W-1.01);y=clamp(y,.001,H-1.01);let i=floor(y)*W+floor(x);
 return mix(mix(a[i],a[i+1],x%1),mix(a[i+W],a[i+W+1],x%1),y%1)}
const wood=grid.map(v=>v===1?1:0),water=grid.map(v=>v===2||v===3?1:0),ford=grid.map(v=>v===3?1:0);
// Blend on both sides of the collision contour. Ease the transition without
// painting a whole tile at a time along a diagonal bank or a dark stand of firs.
function soften(src){
 const result=new Float32Array(src);
 for(let i=W+1;i<grid.length-W-1;i++)
   result[i]=src[i]*.56+.09*(src[i+1]+src[i-1]+src[i+W]+src[i-W])+
    .02*(src[i+W+1]+src[i+W-1]+src[i-W+1]+src[i-W-1]);
 return result
}
const fringe=soften(wood),bounds=soften(soften(border)),shallows=soften(ford),bankField=soften(water);
const mud=new Uint8Array(width*height);
for(let y=0;y<height;y++)for(let x=0;x<width;x++){
 let X=x/T,Y=y/T,xx=clamp(round(X),0,W-1),yy=clamp(round(Y),0,H-1),k=yy*W+xx,kind=grid[k];
 const a=noise(x/82,y/63),b=noise(x/21+71,y/15),c=noise(x/5,y/3.5),e=noise(x/2,y/2),j=random()-.5;
 const path=sample(road,X,Y);
 const u=X+.19*b+.082*c+.064*e,v=Y+.22*noise(x/16+51,y/17)+.093*e;
 let trail=clamp((2.44-path+.98*a+.49*b+.32*c+.25*e)*.88),w=sample(fringe,u,v),bank=sample(bankField,u,v)+.094*c+.08*e;
 let edge=sample(depth,X,Y);
 const bridge=kind===4;
 if(bridge){
   const uv=(x+8)%10,row=floor((x+8)/10),across=(y+8)%80;
   const colr=uv===0?24:uv===1?134:92;
   const val=colr+round(noise(floor(x/2),y/17)*12)+noise(row,4)*10+6*b+round(j*11);
   if(abs((across-5)%69)<2&&uv>3&&uv<7)col(x,y,24,28,30);
   else col(x,y,val,val*.83,val*.69);
   continue
 }
 if(bank>.48){
   let shine=noise(x/7,y+100),fordMask=clamp(sample(shallows,u,v)*1.3-.14+.08*c);
   let shallow=max(fordMask,.37*clamp(1.12+edge*.9));
   const sheen=round((sin(.17*y+noise(x/55,y/31)*9)*5+shine*12+6*b+7*a+4*j)/3)*3;
   const glint=shine>.70?15:0;
   col(x,y,16+sheen+39*shallow+glint,38+sheen+35*shallow+glint,46+sheen+27*shallow+glint);
   if(fordMask>.45&&c+b*.35>.54)col(x,y,76+sheen,81+sheen,73+sheen)
   continue
 }
 const rip=bank>.24?-13:0;
 let wheel=abs(path-1.06-a*.22-b*.07),rut=wheel<.145&&w<.3&&a+.48*b>.03?-13:0;
 const patch=clamp(.24+.64*a+.51*b+.42*c+.18*e);
 const moss=clamp((1.12-trail*1.1-w*.78)*(.52+.6*b+.18*c+.32*e+.57*a+.2*noise(X/6,Y/8)));
 const lum=(1-w*.62)*(.76+.24*sample(bounds,u,v));
 const fleck=floor((10*a+9*b+9*c+8*e+10*j)/3)*3+rut+rip;
 let r=66+moss*3+patch*12+trail*32,g=64+patch*8+trail*15+moss*12,bv=53+patch*2+trail*9-moss*8;
 let dark=clamp((noise(X/8+5,Y/10)-.2)*.4+(.15-w*.15),0,.38);
 r=(r+fleck+3)*lum;g=(g+fleck+6)*lum;bv=(bv+fleck+6)*lum;
 r-=7*w;g+=3*w;bv+=5*w;
 let puddle=noise(x/23+87,y/9)+.25*c+.16*e+.14*a;
 if(puddle>.96&&trail>.4){r=46+6*c;g=61+7*c;bv=65+7*c;if(noise(x/5,y)>.64){r+=17;g+=17;bv+=17}}
 else if(!rut&&trail<.55&&w<.6)mud[x+y*width]=1+round(5*moss);
 col(x,y,r*(1-dark*.45),g*(1-dark*.22),bv+dark*7)
}
// Sparse pixel clusters break up mud, litter and the verge.
for(let i=0;i<width*height/29;i++){
 let x=floor(m(5,width-7)),y=floor(m(10,height-7)),k=x+y*width,t=cell(x/T,y/T);
 if(t===2||t===4)continue;
 let u=random();
 if(mud[k]&&u<.44){
  let count=mud[k]+floor(4*random()),hue=noise(x/38+25,y/33);
  for(let j=0;j<count;j++){
   let bx=x+floor(m(-3,4)),by=y+round(m(-1,1)),a=round(m(-1,2)),len=floor(m(1,4.2)+(mud[k]>4?1:0));
   p(bx,by,-13);
   for(let z=1;z<=len;z++)p(bx+round(a*z/len),by-z,z===len?18:2,hue>.4?1.21:1.04,1.013,.84);
  }
 }else if(u>.84){
  let q=round(m(1,3.8)),v=random();
  for(let j=0;j<q;j++){p(x+j,y+1,-17);p(x+j,y,v>.65?24:12,v>.65?1.25:1,.96,.78)}
 }else if(u>.68){
  p(x,y,11);p(x+1,y,8);p(x+1,y+1,-12);p(x,y+1,-8)
 }
}
// The blackened yard and burnt timbers give the farm its own footprint.
for(let y=21*T;y<48*T;y++)for(let x=26*T;x<59*T;x++){
 let a=noise(x/12,y/10),b=noise(x/3,y/4),r=hypot((x/T-42)*.78,y/T-34);
 let ash=clamp(1.35-r/7+.24*a+.14*b)*clamp((sample(depth,x/T,y/T)+.1)*1.7);
 const z=(y*width+x)*4;
 for(let c=0;c<3;c++)d[z+c]=mix(d[z+c],28+c*1.6+a*6+b*9+random()*11,ash*.84)
}
for(const [x0,y0,sign] of [[43,34,1],[174,66,-1]]){
 let r=randgen(x0);
 for(let i=0;i<41;i++){
  let a=r()*6.28,dist=20+r()*75;
  let x=round(x0*T+dist*cos(a)),y=round(y0*T+dist*.68*sin(a)),l=2+floor(r()*13),v=sign>0?42:81;
  const dy=(r()-.5)*1.3;
  for(let j=0;j<l;j++){
   let b=y+round(dy*j);col(x+j,b,v+24,v+9,v-7);
   col(x+j,b+1,v,v*.8,v*.64);col(x+j,b+2,v*.46,v*.44,v*.4)
  }
 }
}
// Worn fieldstones at the shallow crossing and piles at the old bridge.
for(let i=0;i<125;i++){
 let x=round(m(20,34)*T),y=round(m(68,79)*T);if(cell(x/T,y/T)!==3)continue;
 let r=m(1,4.4);for(let j=-3;j<4;j++)for(let h=-5;h<=5;h++)if(h*h+3*j*j<r*r){
 let v=74-j*15+h*3+random()*11;col(x+h,y+j,v+2,v+6,v+3)}
}
for(const Y of [44.5,49.5])for(let x=17;x<=34;x+=2){
 let y=round(Y*T);if(cell(x,47)!==4)continue;
 for(let j=-13;j<2;j++)for(let k=-2;k<=2;k++){let v=j<-11?91:40-k*10;col(x*T+k,y+j,v,v*.85,v*.68)}
}
const sprites=features.map(([id,x,y,w,rx])=>[id,x,y,w,0,1,1]);
function prop(id,x,y,w,flip=random()<.45?1:0,shade=m(.78,1.02),landmark=0){
 sprites.push([id,+x.toFixed(2),+y.toFixed(2),+w.toFixed(2),flip,+shade.toFixed(2),landmark])
}
const zones=[[-1,-1,1,9]];
// Short roots and scalloped tangles of briar follow real forest contact. Plant
// their bases inside the blocked side, leaving track openings and bridges free.
function plantRims(){
 const rand=randgen(3917),between=(a,b)=>a+rand()*(b-a);
 const spot=(x,y,n,pal)=>col(round(x),round(y),n*pal[0],n*pal[1],n*pal[2]);
 const bark=[1.11,.88,.62],twig=[.94,1,.59],reed=[1.13,.97,.56],stone=[.94,1,1.02];
 for(const [a,b,c,h,k] of f.rims){
  if(k===5)continue;
  const len=hypot(a-c,b-h),nx=(b-h)/len,ny=(c-a)/len;
  const near=cell((a+c)/2-nx*.57,(b+h)/2-ny*.57);
  if(near===4)continue;
  if(near===3&&k===2){
   // A narrow line of broken foam on the lip of the ford.
   for(let j=0;j<6;j++){
    const u=rand(),x=mix(a,c,u)*T+between(-2,2),y=mix(b,h,u)*T+between(-4,4);
    if(rand()<.74)for(let l=0;l<between(2,7);l++)p(round(x)+l,round(y),22,.95,1,1.03)
   }
   continue
  }
  const wet=k===2,thick=clamp(.65+.44*noise(a*.36,b*.32));
  for(let j=0;j<(wet?5:12)*len;j++){
   const u=rand(),depth=wet?between(-4,1):between(1,10);
   const x=mix(a,c,u)*T+nx*depth,y=mix(b,h,u)*T+ny*depth;
   const height=between(4,14)*thick,lean=between(-7,7),val=between(52,104);
   const pal=wet?reed:rand()<.48?bark:twig;
   if(wet&&rand()>.42)continue;
   if(rand()<.25){
    let r=between(1,4.2);
    for(let i=-r;i<=r;i++)for(let v=-r*.7;v<=r*.7;v++)
     if(i*i+2*v*v<=r*r)spot(x+i,y+v,53-v*13-i*4,rand()<.35?bark:stone)
   }
   for(let i=0;i<height;i++){
    const w=i/height,bx=x+lean*w+.48*sin(w*4.3),by=y-i;
    spot(bx+1,by,21,bark);spot(bx,by,val*(.54+.46*w),pal);
    if(i>2&&rand()<.32){
     const side=rand()<.5?1:-1;spot(bx+side,by-1,val*1.1,pal);
     if(!wet){spot(bx+side*2,by-1,val,pal);spot(bx+side*2,by-2,val*1.17,pal)}
    }
   }
  }
  if(k!==1)continue;
  const x=(a+c)*.5+nx*.65,y=(b+h)*.5+ny*.65;
  if(cell(x,y)!==1)continue;
  const perimeter=!border[key(round(x),round(y))];
  if(rand()<(perimeter?.38:.17)){
   const id=rand()<.28?14:rand()<.28?5:16;
   prop(id,x,y,between(1.13,2.1),rand()<.5?1:0,between(.74,.97));
  }
 }
}
for(let y=0;y<H;y++)for(let x=0;x<W;x++){
 let i=key(x,y),k=grid[i];let X=x+random()-.5,Y=y+random()-.5;
 if(k===1){
  const fringe=cell(x+1,y)!==1||cell(x-1,y)!==1||cell(x,y-1)!==1||cell(x,y+1)!==1;
  let chance=fringe?.22:.18;
  if(random()<chance){
    let id=pick(x>103?[1,1,1,1,2,2,3,4,5]:x<37?[2,3,3,4,4,5]:[1,1,2,3,3,3,4,5]);
    let w=[0,3.9,3.1,4.75,4.2,2.4][id]*m(.8,1.42);
    prop(id,X,Y,w,random()<.5?1:0,m(.60,.91));
  }
  if(random()<(fringe?.56:.13))prop(pick([5,5,16,17,14]),X,Y+.28,m(1.2,2.6));
 }else if(k===0){
  if(random()<.54&&depth[i]<1.4)prop(15,X,Y,m(1.1,2.35));
  if(random()<.13&&road[i]>2.3){
    let nearTree=cell(x+1,y)===1||cell(x-1,y)===1||cell(x,y+1)===1||cell(x,y-1)===1;
    let id=nearTree?pick([5,16,17,17,14]):pick([17,17,17,14,16]);
    prop(id,X,Y,nearTree?m(1,2.3):m(.44,1.1));
  }
 }
}
for(const [x,y,id,w] of [[85,62,2,3.9],[83,60,1,4.3],[116,63,3,4],[114,62,2,3],[87,78,3,5.4],[86,79,5,2.7],[117,78,4,5.6],[104,80,2,4.3],[101,61,17,2],[92,66.8,17,1.8],[95,66.6,17,1.2],[105,61,17,1.6],[112,61,16,1.7],[83,72,17,1.9],[33,66,4,5],[34,78,2,4],[34,79,15,2],[36,78.5,5,2],[31,80,15,1.75],[17,69,4,4.4],[40,31,4,4.5],[46,31,4,4.2],[50,32,2,3.9],[55,101,3,4.6],[54,104,17,2],[64,100,2,3.8],[147,26,1,4.1],[167,64,1,4.5],[184,69,4,4.8],[157,103,4,4.2],[156,104,17,2.4],[150,105,14,1.7]])prop(id,x,y,w,0,1);
plantRims();
sprites.sort((a,b)=>a[2]-b[2]||a[1]-b[1]);
const boxes=[[14,24,490,461,.48,.86],[83,11,356,481,.50,.96],[115,19,288,479,.42,.98],[20,12,484,482,.29,.97],[63,10,388,482,.37,.97],[10,100,492,355,.5,.9],[18,120,489,360,.5,.77],[115,20,316,489,.49,.9],[0,114,495,360,.5,.81],[27,40,426,449,.42,.84],[26,100,472,358,.5,.75],[11,71,466,386,.5,.63],[48,140,445,280,.5,.72],[23,143,466,272,.5,.92],[24,124,449,309,.5,.8],[50,36,485,403,.5,.93],[22,80,460,350,.5,.81],[11,76,474,350,.5,.85]];
const scene={seed:1259,width:W,height:H,tile:T,sites,fires,sprites,boxes,roads:edges,side,rims:f.rims,tiles:Array.from({length:H},(_,i)=>grid.slice(i*W,(i+1)*W).join('')),legend:['open','forest','deep','shallows','bridge','landmark']};
fs.writeFileSync('Forest/art/floor.png',PNG.sync.write(im,{colorType:2}));
fs.writeFileSync('Forest/scene.json',JSON.stringify(scene));
fs.writeFileSync('Forest/routes.json',JSON.stringify(report(),null,2));
console.log('baked',sprites.length,'props',report().percent,'%')

