'use strict';
const q=id=>document.getElementById(id);
function canvas(w,h){let c=document.createElement('canvas');c.width=w;c.height=h;return c}
const screen=q('play'),hud=q('hud'),g=screen.getContext('2d',{alpha:false}),ui=hud.getContext('2d');
const art={},cache=new Map(),rand=randgen(SEED+12),mod=(x,m)=>(x%m+m)%m;
const GOLD='#e5b570',IVORY='#ffefca',BLUE='#a1d6db';
const me={x:100,y:68,step:0,right:false,moving:false},keys=new Set();
let local=0,sky=16.5,mode=0,wetness=0,light=0,wetUntil=-1,flash=!matchMedia('(prefers-reduced-motion: reduce)').matches,wind=0,thunderAt=0,flashAt=25;
let route=[],goalName='',base=0,distance=0,stopwatch=0,night=0,worldTime=0,trail=[],nextPrint=0,cool=0,response=0,sing=0,kind=0,pulses=[],notice='',until=0;
let cx=0,cy=0,phase='',boosts={},current=0,previous=-1,view='ground',paused=false,ready=false,rate=1,selected=0,guided=false,kit=0,hov=false,spin=0;
const sounds={on:false};
const vp=()=>[me.x,me.y],jumpCamera=()=>{cx=clamp(me.x*T-320,0,W*T-640);cy=clamp(me.y*T-205,0,H*T-360)};jumpCamera();
const birds=Array.from({length:11},()=>[rand()*640,rand()*360,rand()*60]);
const drops=Array.from({length:800},()=>[rand()*690,rand()*402,rand()*60,rand()]);
const mist=Array.from({length:16},()=>[rand()*1000,rand()*455,rand()*55,rand()]);
const globe=canvas(128,128);
{
 const ctx=globe.getContext('2d'),a=ctx.createRadialGradient(64,64,1,64,64,64);for(let i=0;i<9;i++)a.addColorStop(i/8,'rgba(255,255,255,'+pow(1-i/8,2.4)+')');ctx.fillStyle=a;ctx.fillRect(0,0,128,128)
}
function haze(x,y,w,h,tint,amount,mode='source-over'){
 if(amount<=.001)return;
 if(!cache.has(tint)){
 const c=canvas(128,128),z=c.getContext('2d');z.drawImage(globe,0,0);z.globalCompositeOperation='source-in';z.fillStyle=tint;z.fillRect(0,0,128,128);cache.set(tint,c)
 }
 g.globalCompositeOperation=mode;g.globalAlpha=clamp(amount);g.drawImage(cache.get(tint),round(x-w),round(y-h),w*2,h*2);g.globalAlpha=1;g.globalCompositeOperation='source-over'
}
function block(x,y,w,h,c){g.fillStyle=c;g.fillRect(round(x),round(y),round(w),round(h))}
function dot(x,y,c){block(x,y,1,1,c)}
function line(x,y,a,b,c,w=1){g.strokeStyle=c;g.lineWidth=w;g.beginPath();g.moveTo(x,y);g.lineTo(a,b);g.stroke()}
function ellipse(x,y,rx,ry,c,fill=true,w=1){g.fillStyle=g.strokeStyle=c;g.beginPath();g.ellipse(x,y,rx,ry,0,0,TAU);g.lineWidth=w;if(fill)g.fill();else g.stroke()}
function sprite(id,w,flip){
 let box=scene.boxes[id],ix=id%6;
 let [u,v,sw,sh,ax,ay]=box;
 const key=id*1e4+2*w+flip;
 if(!cache.has(key)){
 let h=round(w*sh/sw),c=canvas(w,h),z=c.getContext('2d');
 z.imageSmoothingQuality='high';
 if(flip){z.translate(w,0);z.scale(-1,1)}
 z.drawImage(art[['alder','timber','undergrowth'][floor(id/6)]],u+(ix%3)*512,v+floor(ix/3)*512,sw,sh,0,0,w,h);
 cache.set(key,{c,w,h,x:round((flip?1-ax:ax)*w),y:round(ay*h)})
 }
 return cache.get(key)
}
let props=[],visible=[],ground,near=[],shadows,windwood=[],shrubs=[];
function plan(){
 const bins=Array.from({length:H+1},()=>[]);
 for(let i=0;i<scene.sprites.length;i++){
  const [id,x,y,w,flip,shade,unique]=scene.sprites[i],s=sprite(id,max(6,unique?round(w*T):round(w*4)*4),flip);
  let p={id,x:round(x*T),y:round(y*T),shade,unique,s,i,alpha:1};props.push(p);bins[clamp(floor(y),0,H)].push(p);
 }
 near=bins;
 // Generate the distant far-bank canopy and understory shadows separately from the animated props.
 shadows=canvas(W*T,H*T);let a=shadows.getContext('2d');a.fillStyle='#061217';
 for(let p of props){
  const r=p.s.w*(p.id<5?.79:.58);
  a.globalAlpha=.24;a.beginPath();a.ellipse(p.x+r*.09,p.y,r*.38,r*.095,.1,0,TAU);a.fill();
  a.globalAlpha=.91;a.drawImage(globe,p.x-r*.92,p.y-r*.28,r*2.35,r*.61)
 }
 a.globalAlpha=1;a.globalCompositeOperation='source-in';a.fillStyle='#060f10';a.fillRect(0,0,shadows.width,shadows.height);
}
function cull(){
 visible.length=0;
 const row=clamp(floor(cy/16)-4,0,H),last=min(H,row+41);
 for(let y=row;y<=last;y++)for(let p of near[y]){
  let x=p.x-cx-p.s.x,y0=p.y-cy-p.s.y;
  if(x+p.s.w>0&&x<640&&y0<360&&y0+p.s.h>0)visible.push(p)
 }
}
function tree(p,t){
 const {id,x,y,s,i}=p,l=x-cx-s.x,b=y-cy-s.y;
 // Separate wind-driven branchlets. Trunks, doorways and other solids are fixed.
 if(id<5&&id!==1){
  const bend=sin(t*1.9+i)*1.3+wind*1.9;
  for(let j=0;j<(id===0?10:4);j++){
   let f=j%2,xx=l+s.w*(.28+f*.42+.09*cos(j*71+i)),yy=b+s.h*(.16+.11*sin(j*59)+.056*(j%4));
   if(id===4)continue;
   let dx=(f?1:-1)*s.w*.064;
   line(xx,yy,xx+dx+bend,yy-3+wind,'#211d19',.9);
   for(let z=0;z<5;z++)block(xx+dx+bend+sin(z*8)*3,yy-4+wind+cos(z*11+j)*2,z===2?3:2,z===3?2:1, (id===2||id===0)?(z===3?'#ae7140':'#704624'):(z===3?'#636036':'#343521'))
  }
 }
 if(id===0){
  let x0=l+s.w*.72,y0=b+.48*s.h;
  for(let j=0;j<2;j++)for(let k=0;k<20;k++){
   let dx=sin(t*3-k*.22+j)*k*.13+(wind*5+1)*k/20;
   block(x0+j*6+dx,y0+k,2,1.3,j?'#b59d75':k%4?'#a23b25':'#822a1c')
  }
 }
}
function drawProp(p,t){
 const {x,y,id,i,s,shade}=p;
 const dx=x-cx-s.x,dy=y-cy-s.y;
 let front=y>me.y*16+.8;
 let hide=front&&me.x*16-cx>=dx-3&&me.x*16-cx<dx+s.w+3&&me.y*16-cy>dy-4;
 const opacity=hide?(id<=9?.29:.56):1;
 g.globalAlpha=opacity*shade;
 g.drawImage(s.c,dx,dy);
 if(!hide&&id<5)tree(p,t);
 g.globalAlpha=1
}
function heat(x,y,m,t,id=0){
 const f=.84+sin(t*15+id)*.07+cos(t*27)*.11;
 haze(x,y-5*m,64*m,48*m,'#ff6826',(.48+night*.44)*f,'lighter');
 haze(x-1,y+4*m,29*m,8*m,'#fa621c',.62*f,'lighter');
 if(id>=47||id===32){
  for(let i=0;i<12;i++){
   let a=TAU*i/12,bx=x+cos(a)*11*m,by=y+sin(a)*4.5*m;
   ellipse(bx,by,(3.2+sin(7*i))*m,2.45*m,'#291e1a');
   ellipse(bx,by-.9*m,2.65*m,1.56*m,i%2?'#72523b':'#9c6745')
  }
 }
 ellipse(x,y,8*m,2.4*m,'#e96920');
 for(let i=0;i<31;i++){
   let a=t*4+i*8.15,j=mod(t*1.2+i*.374,1),h=j*(14+6*cos(i*7))*m;
   let xp=x+cos(i*4.93)*7*m*(1-j)+(sin(a+h*.16)*2+wind*2.5)*j*m;
   let c=j<.26?'#fff6ac':j<.46?'#ffbe41':j<.74?'#fa641f':'#b84013';
   block(xp-1.6*m,y-h,(1-j)*3.4*m+1,2.6*m,c)
 }
 for(let i=0;i<12;i++){
  let a=mod(t*.74+i*.389,1);dot(x+sin(i*4+a*7)*5*m+a*wind*10*m,y-m*(7+a*32),a<.6?'#ffb54d':'#cc6945')
 }
 for(let i=0;i<16;i++){
   let k=mod(t*.19+i/16,1),mixWind=sin(t*.6+i*.08+k)*8+6*k+wind*6;
   haze(x+k*(12+mixWind+sin(t+k*9)*7)*m,y-(14+67*k)*m,(6+k*19)*m,(9+k*16)*m,id<47?'#737578':'#cbc5b2',(id<47?.71:.39)*(1-k))
 }
}
function raven(x,y,t,k,scale=1){
 const frame=mod(floor(t*6+k),8);
 let dy=[-6,-4,-1,3,5,0,-1,-4][frame]*scale;
 const c='#0d151a';
 ellipse(x,y,3.8*scale,1.55*scale,c);block(x+2*scale,y-2*scale,2*scale,2*scale,c);block(x+4*scale,y-scale,2*scale,scale,c);
 for(let j of [-1,1]){
  let a=x-1.6*scale-j*1.25*scale,b=y+dy*j;
  line(x,y,a,b,c,2.4*scale);line(a,b,a-4*scale,b+dy*.48*j,c,1.65*scale);
  line(a,b,a-5*scale,b+(dy*.3*j+1),c,.9);
 }
}
function rider(x,y,t){
 // Grounded leg cycle for the horse. No rider ever enters the walking lanes.
 const dark='#121819',a=t*7,b=.65*cos(2*a);
 for(let i=0;i<4;i++){
 let h=x+(i<2?-5:5),phase=a+(i%2)*PI+(i<2?0:PI*.5);
 let k=h+cos(phase)*2.1,j=k+cos(phase+.7)*2;
 line(h,y-6+b,k,y-3+b,dark,1.9);line(k,y-3+b,j,y-min(1.7,max(0,sin(phase)*2)),dark,1.1)
 }
 ellipse(x,y-8+b,7.4,3.4,dark);
 line(x+5,y-8+b,x+8,y-14+b,dark,3.5);line(x+8,y-14+b,x+11,y-12+b,dark,2.5);
 line(x-6,y-9+b,x-11,y-6+sin(a),dark,2);line(x-1,y-9+b,x,y-16+b,dark,4.7);ellipse(x,y-18+b,2.1,2.6,dark);
 line(x,y-15,x-6,y-10+b,dark,3);line(x+2,y-14,x+7,y-11,dark,1);
}
function splash(t){
 for(let i=0;i<135;i++){
  let [u,v,z]=drops[i],x=floor(mod(u+cx,690)/690*670)-10,y=floor(v)-15;
  let k=cell((x+cx)/16,(y+cy)/16);
  if(k===2||k===3){
   let len=3+sin(t*2+z)*1.5;block(x+sin(t*1.65+z)*3,y,len,.9,'#94bfbe88')
  }
 }
 for(let [x,y,when] of trail){
  let t1=local-when;ellipse(x-cx,y-cy,2+t1*15,1+t1*6,'rgba(180,222,220,'+max(0,.64-t1*.6)+')',false)
 }
}
function drawHero(x,y){
 haze(x,y,25,11,'#090e10',.91);
 haze(x,y-14,31,34,'#e5a645',.088+night*.14,'lighter');
 ellipse(x,y,8,2.8,'#0b1115cc');ellipse(x,y,10,3.25,'#fde3a1df',false,.8);
 const row=sing>0?2:me.moving?1:0,n=me.moving?floor(me.step*1.83)%8:floor(local*6)%8;
 g.save();g.translate(round(x),round(y));if(me.right)g.scale(-1,1);g.imageSmoothingEnabled=false;
 g.drawImage(art.vaidilute,n*56,row*48,56,48,-31,-46,62,53);
 g.restore()
}
function strike(x,y,k){
 const tags=['spirit','fire','lightning'],v=[60,32,100][k],tag=tags[k],hit=round(v*(1+boosts[tag]/100));
 pulses.push({x,y,k,time:local,hit});sing=.62;
 if(k===0)response=local+1;
 if(sounds.on)chime(k)
}
function cast(k=kind){if(cool>0||paused||view!=='ground')return;
 kind=k;cool=.6;strike(me.x,me.y,k);
}
function effect(p,t){
 const age=local-p.time,x=p.x*T-cx,y=p.y*T-cy;
 if(p.k===0||p.k===3){
 let r=age*64,col=p.k===3?'#96ddde':GOLD;
 g.globalAlpha=clamp((2.26-age)*3);g.setLineDash([6,3]);ellipse(x,y,r,r,col,false,1.2);g.setLineDash([]);
 for(let k=0;k<12;k++){let a=TAU*k/12;block(x+r*cos(a)-1,y+r*sin(a)-1,3,3,col)}
 g.globalAlpha=1
 }else if(p.k===1){
  ellipse(x,y,48,48,'#d56b2240');ellipse(x,y,48,48,'#d3954e',false);
  for(let k=0;k<4;k++)heat(x+cos(k*2)*19,y+sin(k*2)*16,.65,t,k)
 }else if(age<.55){
   haze(x,y,90,81,'#63bccc',.54,'lighter');
   let a=x,b=y;for(let i=1;i<=16;i++){let u=x+sin(i*21+floor(t*8))*8-1.6*i;line(a,b,u,b-18,'#c7fcff',1.8);a=u;b-=18}
   ellipse(x,y,age*59,age*28,'#b2ddeb',false,2)
 }
}
function world(){
 const t=floor(local*12)/12,t2=floor(local*24)/24;
 const x=round(me.x*16)-cx,y=round(me.y*16)-cy;
 g.imageSmoothingEnabled=false;g.drawImage(art.floor,cx,cy,640,360,0,0,640,360);
 g.drawImage(shadows,cx,cy,640,360,0,0,640,360);
 splash(t);
 // A mounted figure slips past on the bank opposite the ford.
 for(let i of [0,1]){
  let u=mod(t*2.24-i*2.9+3,64);
  if(u>15||me.x<18)continue;
  const X=(18-u*.84)*T-cx,Y=(64.9+u*.175)*T-cy;
  if(X>-15&&X<662&&Y>-10&&Y<385){
   g.save();g.globalAlpha=.79*clamp(u/2)*clamp((15-u)/3)*clamp((me.x-18)*.4);
   g.translate(X,Y);g.scale(-1,1);rider(0,0,t+i);g.restore()
  }
 }
 cull();
 for(let p of visible)drawProp(p,t);
 // Fine grasses and leaves are stepped at twelve frames per second.
 for(let i=0;i<160;i++){
  let X=mod(floor(drops[i][0]+i*13)-cx,684)-20,Y=mod(floor(drops[i][1])-cy,405)-18;
  if(cell((X+cx)/16,(Y+cy)/16)!==0)continue;
  let ox=clamp(round((X+cx)/16),0,W-1),oy=clamp(round((Y+cy)/16),0,H-1);
  if(road[key(ox,oy)]<2.1)continue;
  for(let j=0;j<3;j++)line(X+j*2,Y,X+j*2+wind*1.4+sin(X*.02+t*2+j)*1.7,Y-2-(i+j)%5,j===0?'#423d28':'#968045b0',.8);
 }
 const blue=night;
 block(0,0,640,360,'rgba(7,22,44,'+(.068+blue*.52+wetness*.09)+')');
 const blush=max(0,1-abs(sky-(sky<12?6:18))/2.7);
 block(0,0,640,360,'rgba(152,72,25,'+blush*.118+')');
 for(let [u,v,z,a] of mist){
   let fx=mod(u-cx*.94+t2*(5+a*3),1070)-220,fy=mod(v-cy*.96,465)-53+sin(t*.38+z)*6;
   haze(fx,fy,159+60*a,17+12*a,'#b6ced0',.044+.065*blue+wetness*.033)
 }
 for(let [a,b,size] of scene.fires){let xx=a*16-cx,yy=b*16-cy;if(xx>-80&&xx<720&&yy>-60&&yy<500)heat(xx,yy,size,t,a)}
 for(let i=0;i<32;i++){
   let [u,v,z]=drops[i];
   let a=mod(u-cx+6*t+sin(t+z)*6,695)-30,b=mod(v-cy+9*t+cos(z+t)*3,402)-20;
   block(a,b,abs(cos(t*4+z))> .52?2:1,1,i%3?'#d6984ba8':'#d06926af')
 }
 for(let i=0;i<5;i++){
  let tt=mod(t+4.4,21),a=-174+tt*79-i*25,b=92+sin(tt*.7)*22+sin(i*82)*27-tt*4+i*3;
  if(a< -20||a>660)continue;
  g.globalAlpha=.34;ellipse(a-15,b+79,5,1.5,'#030d0e');g.globalAlpha=.94;raven(a,b,t,i*11,.95-i*.085);g.globalAlpha=1
 }
 if(route.length){
  let p=[x,y];g.strokeStyle='#eed19293';g.lineWidth=.85;g.setLineDash([2,5]);g.beginPath();g.moveTo(x,y);
  for(let [a,b] of route){p=[a*16-cx,b*16-cy];g.lineTo(...p)}g.stroke();g.setLineDash([]);ellipse(...p,6,3,IVORY,false);
 }
 for(let p of pulses)effect(p,t);
 drawHero(x,y);
 if(wetness>.02){
   g.strokeStyle='#aecdd878';g.lineWidth=.72;g.globalAlpha=.68*wetness;
   g.beginPath();
   for(let i=0;i<floor(580*wetness);i++){
     let [u,v,z,p]=drops[i],k=t2*(195+z*2.8),yy=mod(v+k-cy,402)-14,xx=mod(u-k*.28-cx,690)-15;
     g.moveTo(xx,yy);g.lineTo(xx-1.1-p*1.65,yy+3+p*6)
   }
   g.stroke();g.globalAlpha=1;
   for(let i=0;i<45*wetness;i++){let [u,v,z]=drops[i],j=mod(t*1.65+z,1);
    let xx=mod(u-cx,680)-18,yy=mod(v-cy,390)-15;
    if(j<.48&&cell((xx+cx)/16,(yy+cy)/16)!==1)ellipse(xx,yy,j*9,j*3,'rgba(158,194,204,'+(.38-j*.78)+')',false,.72)}
 }
 if(light>0&&flash){
  g.globalCompositeOperation='screen';block(0,0,640,360,'rgba(157,189,211,'+.33*light+')');g.globalCompositeOperation='source-over';
  haze(389,0,510,345,'#bbd7fd',.42*light,'lighter')
 }
 g.drawImage(vignette,0,0)
}
const vignette=canvas(640,360);
{let c=vignette.getContext('2d');c.scale(1,.6);let v=c.createRadialGradient(320,300,110,320,300,445);v.addColorStop(0,'#00000000');v.addColorStop(.64,'#04101838');v.addColorStop(1,'#02080dd9');c.fillStyle=v;c.fillRect(0,0,640,600)}


// The clock advances only during exploration. An eight-minute day spans two standard encounters.
const phaseNames=['Dawn','Day','Dusk','Night'];
const weather=['Passing front','Clear','Rain','Storm'];
const skillNames=['Sutartinė','Aukuras','Thunderstrike'];
function atmosphere(){
 phase=sky<5||sky>=20?'Night':sky<8?'Dawn':sky<17?'Day':'Dusk';
 night=clamp(sky<12?(8-sky)/3:(sky-17)/3);
 const ft=mod(local,112);
 const want=mode===0?clamp(min((ft-7)/6,(52-ft)/10)):mode===1?0:mode===2?.76:1;
 wetness=mix(wetness,want,.045);wind=sin(local*.94)*.6+cos(local*.36)*.3+wetness*1.1;
 if(wetness>.72&&(mode===3||mode===0)&&local>=flashAt){
   if(flash)light=1;thunderAt=local+.72+rand()*.65;flashAt=local+11+rand()*12
 }
 if(thunderAt&&local>thunderAt){if(sounds.on&&wetness>.35)thunder();thunderAt=0}
 const rain=wetness>.5?10:0;
 boosts={fire:round((1-night)*8),spirit:round(night*8),cold:rain,lightning:rain};
 if(sounds.on)ambient()
}
function inform(msg,dur=2.3){notice=msg;until=local+dur}
const describe=()=>{let parts=[];if(boosts.fire)parts.push('Fire +'+boosts.fire+'%');if(boosts.spirit)parts.push('Spirit +'+boosts.spirit+'%');if(boosts.cold)parts.push('Cold & lightning +10%');return parts.join('   ·   ')};
function changeTime(){sky=[6.5,12,18.5,23][(phaseNames.indexOf(phase)+1)%4];atmosphere();updateUI()}
function changeWeather(){mode=(mode+1)%4;flashAt=local+(mode===3?2.35:9);if(mode!==3)light=0;updateUI()}
function flashControl(){flash=!flash;light=0;updateUI()}
let pace=0;
function moveSpeed(){return SPEED*(1+pace*.25)}
function cancel(){route=[];goalName='';me.moving=false;guided=false}
function walkTo(point,name=''){
 let p=pathfind(vp(),point);
 if(p.length<2){cancel();return}
 route=p.slice(1);goalName=name;stopwatch=distance=0;guided=false
}
function go(i){
 let s=sites[i];cancel();me.x=s[1];me.y=s[2];current=i;selected=i;trail.length=pulses.length=0;response=0;sing=0;cool=0;wetUntil=-1;until=0;jumpCamera();view='ground';updateUI();draw()
}
const tours=[
 ['Both circuits',[0,1,2,3,0,4,5,6,0]],
 ['Western loop',[0,1,2,3,0]],
 ['Eastern loop',[0,4,5,6,0]],
 ['Farm road',[[11,73],2,1,[78,25],4,5,[190,68]]],
 ['Crossing via oak',[[11,73],2,0,5,[190,68]]],
 ['Idol and tower',[[11,73],2,3,0,4,5,[190,68]]],
 ['Northern bypass',[1,4]],['Southern bypass',[3,6]]];
let tour=0,walkTrace=[];
function walkTour(id){
 tour=id;
 const path=pathVia(tours[tour][1].map(n=>typeof n==='number'?Pt(n):n));
 cancel();me.x=path[0][0];me.y=path[0][1];trail=[];pulses=[];response=0;
 wetUntil=-1;jumpCamera();route=path.slice(1);goalName=tours[tour][0];distance=stopwatch=0;view='ground';paused=false;guided=true;updateUI()
}
function walk(dt){
 let u=(+keys.has('d')||+keys.has('arrowright'))-(+keys.has('a')||+keys.has('arrowleft'));
 let v=(+keys.has('s')||+keys.has('arrowdown'))-(+keys.has('w')||+keys.has('arrowup'));
 if(u||v)cancel();
 const initial=vp(),n=hypot(u,v),sp=moveSpeed();
 if(n){
   u*=dt*sp/n;v*=dt*sp/n;
   if(clear(me.x+u,me.y+v)){me.x+=u;me.y+=v}
   else if(u&&clear(me.x+u,me.y))me.x+=u;
   else if(v&&clear(me.x,me.y+v))me.y+=v;
 }else if(route.length){
   let budget=sp*dt;
   while(budget>1e-8&&route.length){
     let p=route[0],length=dist(vp(),p),delta=min(length,budget);
     let a=mix(me.x,p[0],length<.00001?1:delta/length),b=mix(me.y,p[1],length<.00001?1:delta/length);
     if(!clear(a,b)){cancel();inform('Path blocked');break}
     me.x=a;me.y=b;distance+=delta;budget-=delta;stopwatch+=delta/sp;
     if(length<=delta+.000001)route.shift();
     if(!route.length){if(goalName)inform(goalName+'   ·   '+stopwatch.toFixed(1)+' s',3.2);guided=false}
   }
 }
 const moved=dist(initial,vp());me.moving=moved>1e-7;if(abs(me.x-initial[0])>.001)me.right=me.x>initial[0];
 me.step+=moved;
 if(moved>0&&me.step>=nextPrint){nextPrint=me.step+.88;
 if(wet(cell(me.x,me.y)))trail.push([me.x*T,me.y*T,local])}
 let d=1e6;
 for(let i=0;i<sites.length;i++){let f=dist(Pt(i),vp());if(f<d){d=f;current=i}}
 let tx=clamp(me.x*T-320,0,W*T-640),ty=clamp(me.y*T-205,0,H*T-360);
 cx=round(mix(cx,tx,.24));cy=round(mix(cy,ty,.24));
}
function tick(dt){
 local+=dt;sky=mod(sky+dt*rate/20,24);light=max(0,light-dt*2.35);
 atmosphere();walk(dt);if(wet(cell(me.x,me.y)))wetUntil=local+3;
 cool=max(0,cool-dt);sing=max(0,sing-dt);
 if(response>0&&local>=response){
  pulses.push({k:3,time:local,x:me.x,y:me.y,hit:round(60*(1+boosts.spirit/100))});response=0;
  if(sounds.on)chime(0,1.33)
 }
 trail=trail.filter(s=>local-s[2]<1.05);pulses=pulses.filter(p=>local-p.time<[2.26,5,.9,2.26][p.k])
}
// Original synthetic wind, rain, fire and thunder. No audio until user opts in.
function noiseSource(type,freq,q,vol){
 const a=sounds.ctx,n=a.createBufferSource(),f=a.createBiquadFilter(),v=a.createGain();
 n.buffer=sounds.noise;n.loop=true;n.connect(f);f.type=type;f.frequency.value=freq;f.Q.value=q;
 f.connect(v);v.gain.value=vol;v.connect(sounds.out);n.start(0,rand()*3);return {n,v,f}
}
function toggleAudio(){
 if(!sounds.ctx){
  const a=sounds.ctx=new AudioContext(),b=sounds.noise=a.createBuffer(1,a.sampleRate*5,a.sampleRate);
  const values=b.getChannelData(0),prng=randgen(731);
  for(let i=0;i<values.length;i++)values[i]=prng()*2-1;
  sounds.out=a.createGain();sounds.out.gain.value=0;sounds.out.connect(a.destination);
  sounds.rain=noiseSource('bandpass',3500,.65,0);sounds.wind=noiseSource('lowpass',220,1,.10);
  sounds.fire=noiseSource('bandpass',750,1.6,0);
 }
 sounds.ctx.resume();sounds.on=!sounds.on;sounds.out.gain.setTargetAtTime(sounds.on?.65:0,sounds.ctx.currentTime,.065);updateUI()
}
function ambient(){
 const t=sounds.ctx.currentTime;
 sounds.wind.f.frequency.setTargetAtTime(270+wind*75,t,.17);
 sounds.rain.v.gain.setTargetAtTime(.15*wetness,t,.1);
 let d=min(...scene.fires.map(p=>dist(p,vp())));sounds.fire.v.gain.setTargetAtTime(.11*clamp(1-d/10)*(.62+rand()*.38),t,.08);
}
function thunder(){
 const t=sounds.ctx.currentTime;
 for(let i=0;i<3;i++){let o=noiseSource('lowpass',180-i*44,1.3,0);o.f.frequency.exponentialRampToValueAtTime(39,t+3.45);
 let dt=t+i*.35;o.v.gain.setValueAtTime(.001,dt);o.v.gain.linearRampToValueAtTime(.91-i*.19,dt+.14);o.v.gain.exponentialRampToValueAtTime(.001,dt+3.3);o.n.stop(t+4.1)}
}
function chime(k,mult=1){
 const a=sounds.ctx,t=a.currentTime;
 for(let harmonic of [1,2,3]){let s=a.createOscillator(),v=a.createGain();s.connect(v);v.connect(sounds.out);s.frequency.value=[246.94,130.81,329.63][k]*harmonic*mult;
 v.gain.setValueAtTime(0,t);v.gain.linearRampToValueAtTime(.119/harmonic,t+.09);v.gain.exponentialRampToValueAtTime(.001,t+1.55);s.start(t);s.stop(t+1.6)}
}


const cmap=canvas(1000,675),mapctx=cmap.getContext('2d'),radar=q('radar').getContext('2d'),chart=q('chart').getContext('2d');
const pathGroups=tours.map(([title,via])=>pathVia(via.map(p=>typeof p==='number'?Pt(p):p)));
function label(c,txt,x,y,size,color=IVORY,align='left',type='Ink'){
 c.save();c.font=size+'px '+type+',Georgia,serif';c.textAlign=align;c.fillStyle=color;c.shadowColor='#030708';c.shadowBlur=4;c.shadowOffsetY=1;c.fillText(txt,x,y);c.restore()
}
function diamond(c,x,y,size,color,hollow=false){
 c.save();c.translate(x,y);c.rotate(PI*.25);c.fillStyle=c.strokeStyle=color;c.lineWidth=1.6;
 const w=size*1.414;if(hollow)c.strokeRect(-w/2,-w/2,w,w);else c.fillRect(-w/2,-w/2,w,w);c.restore()
}
function paintMap(){
 const c=mapctx,s=5/T;
 c.imageSmoothingQuality='high';c.drawImage(art.floor,0,0,1000,675);
 c.drawImage(shadows,0,0,1000,675);
 for(let p of props){const {x,y,id,s:o}=p;
 if(id>12&&id!==13)continue;
 c.drawImage(o.c,(x-o.x)*s,(y-o.y)*s,o.w*s,o.h*s)}
 c.fillStyle='#06161746';c.fillRect(0,0,1000,675);
 c.fillStyle='#041013ac';for(let k=0;k<border.length;k++)if(!border[k])c.fillRect(k%W*5-2.5,floor(k/W)*5-2.5,5,5);
 c.strokeStyle='#c8ad7952';c.lineWidth=1.25;c.setLineDash([4,4]);
 for(const e of edges){c.beginPath();for(let [x,y] of e.via)c.lineTo(x*5,y*5);c.stroke()}c.setLineDash([])
}
function mapView(print=false){
 const c=chart;
 c.fillStyle='#0c1416';c.fillRect(0,0,1000,710);c.drawImage(cmap,0,0);
 c.strokeStyle='#88683e';c.lineWidth=2;c.strokeRect(1,1,998,673);
 const drawPath=(path,col,width=3)=>{
 c.strokeStyle=col;c.lineWidth=width;c.lineJoin='round';c.beginPath();for(let p of path)c.lineTo(p[0]*5,p[1]*5);c.stroke();
 };
 if(print){
  for(let i=0;i<edges.length;i++){
   c.setLineDash(i>=8?[7,7]:[]);drawPath(edges[i].via,i<4?'#f0ab54':i<8?'#a1dbd6':'#dfd2b7',i<8?4:2.6)
  }
  c.setLineDash([]);
 }else{
  drawPath(pathGroups[tour],'#1b140e',6);drawPath(pathGroups[tour],GOLD,3);
  const a=pathGroups[tour][0];diamond(c,a[0]*5,a[1]*5,11,IVORY);
 }
 if(!print){
  c.strokeStyle='#f9e8bf99';c.lineWidth=1.5;c.strokeRect(cx*5/16,cy*5/16,200,112.5)
 }
 for(let [i,[name,x,y]] of sites.entries()){
  let xx=x*5,yy=y*5,up=[0,1,4,5].includes(i)?-36:43;
  c.font='19px Ink';let w=c.measureText(name).width+29;let off=clamp(xx,3+w/2,995-w/2);
  c.fillStyle='#081012ee';c.fillRect(round(off-w/2),yy+up-23,round(w),32);
  label(c,name,off,yy+up,19,IVORY,'center');
  diamond(c,xx,yy,17,'#0c1012');diamond(c,xx,yy,15,GOLD,true);
  label(c,(i+1).toString(),xx,yy+5,14,IVORY,'center','Salt')
 }
 if(!print){c.fillStyle='#fff3c8';c.beginPath();c.arc(me.x*5,me.y*5,5,0,TAU);c.fill();
 label(c,'Tap a point to walk there',6,703,17,'#dbd3bc');
 }else{
 label(c,'West circuit',0,703,17,GOLD);label(c,'East circuit',133,703,17,BLUE);label(c,'– –   Crosscuts',265,703,17,'#ded1b2')
 }
 label(c,'200 × 135 tiles     /     '+moveSpeed()+' tiles per second',990,703,17,'#cac3ae','right')
}
function drawMini(){
 radar.drawImage(cmap,0,0,200,135);radar.fillStyle='#dfb064';
 for(const [name,x,y] of sites)diamond(radar,x,y,3,'#e1ae6d');
 radar.lineWidth=1.3;radar.strokeStyle='#ffedb9a2';radar.strokeRect(cx/T,cy/T,40,22.5);
 diamond(radar,me.x,me.y,3.8,'#ffffe4')
}
function drawHUD(){
 const c=ui;c.clearRect(0,0,1280,720);
 let fog=c.createLinearGradient(0,0,0,124);fog.addColorStop(0,'#030c10ad');fog.addColorStop(1,'#030c1000');c.fillStyle=fog;c.fillRect(0,0,1280,124);
 c.fillStyle='#060e12bb';c.fillRect(0,630,1280,90);
 let low=c.createLinearGradient(0,630,0,720);
 c.clearRect(0,630,1280,90);low.addColorStop(0,'#03090d00');low.addColorStop(1,'#03080df0');c.fillStyle=low;c.fillRect(0,630,1280,90);
 label(c,'Ž E M A I T I J A     /     1 2 5 9',31,37,12,GOLD,'left','Salt');
 label(c,sites[current][0],29,75,29);
 label(c,describe(),32,693,17,'#f3d9a8');
 let state=route.length?(goalName||'Walking')+'    '+stopwatch.toFixed(1)+' s':local<until?notice:wet(cell(me.x,me.y))?'In the shallows   ·   Wet':wetUntil>local?'Wet   ·   '+Math.ceil(wetUntil-local)+' s':sites[current][3];
 label(c,state,1249,693,17,wet(cell(me.x,me.y))?BLUE:IVORY,'right');
 for(const p of pulses){
  let age=local-p.time;if(age>1.3)continue;
  const X=(p.x*T-cx)*2,Y=(p.y*T-cy)*2;
  c.globalAlpha=clamp((1.3-age)*2);
  label(c,[skillNames[0],skillNames[1],skillNames[2],'Answer'][p.k]+'   '+p.hit,X,Y-98-age*23,17,p.k>=2?BLUE:IVORY,'center','Salt');c.globalAlpha=1
 }
 if(route.length&&goalName&&goalName!=='Both circuits'){
  const [x,y]=route.at(-1),xx=(x*T-cx)*2,yy=(y*T-cy)*2;
  if(xx<0||yy<0||xx>1280||yy>720)diamond(c,clamp(xx,18,1260),clamp(yy,105,635),7,GOLD,true)
 }
}
function toggleView(which){
 view=view===which?'ground':which;
 keys.clear();updateUI();draw()
}
const set=(id,txt)=>{const a=q(id).querySelector('i');if(a.textContent!==txt)a.textContent=txt};
const pad=n=>String(n).padStart(2,'0');
function updateUI(){
 for(let [id,v] of [['cover','guide'],['guide','guide'],['overview','map'],['play','ground'],['mini','ground'],['hud','ground']])q(id).hidden=view!==v;
 q('stop').hidden=!paused||view!=='ground';
 q('map').setAttribute('aria-pressed',String(view==='map'));q('info').setAttribute('aria-pressed',String(view==='guide'));
 q('pause').lastChild.textContent=paused?' Resume':' Pause';q('route').value=tour;
 q('timing').textContent=(stats(pathGroups[tour]).length/moveSpeed()).toFixed(1)+' s  ·  '+moveSpeed()+' tiles/s';
 q('pace').textContent='Speed · '+['Base','+25%','+50%'][pace]+' ↻';
 set('time',phase+' · '+pad(floor(sky))+':'+pad(floor(sky*60)%60));
 set('weather',mode===0?'Auto · '+(wetness>.5?'Rain':'Dry'):weather[mode]);
 set('rate',rate+'×');set('cast',skillNames[kit]);set('audio',sounds.on?'On':'Off');set('flash',flash?'On':'Off');
 set('walk',route.length?'Stop walking':'Walk both loops');
 for(let i=0;i<sites.length;i++)q('sites').children[i].classList.toggle('on',i===current);
}
function stopTime(){view='ground';paused=!paused;keys.clear();updateUI();draw()}
function draw(){
 if(!ready)return;
 if(view==='ground'){world();drawHUD();drawMini()}
 else if(view==='map')mapView()
}
function resetRate(){rate=rate===1?6:1;updateUI()}
function testSkill(){view='ground';paused=false;cast(kit);kit=(kit+1)%3;updateUI()}
function both(){view='ground';paused=false;if(route.length)cancel();else walkTour(0);updateUI()}
for(let [i,[name]] of sites.entries()){
 const b=document.createElement('button');b.innerHTML='<span>0'+(i+1)+'</span>'+name;b.onclick=()=>{paused=false;go(i)};q('sites').append(b)
}
for(let [i,[name]] of tours.entries())q('route').append(new Option(name,i));
q('route').onchange=e=>{tour=Number(e.target.value);updateUI();mapView()};
q('pace').onclick=()=>{pace=(pace+1)%3;updateUI();mapView()};
q('begin').onclick=()=>walkTour(tour);
q('time').onclick=changeTime;q('weather').onclick=changeWeather;q('rate').onclick=resetRate;
q('audio').onclick=toggleAudio;q('flash').onclick=flashControl;q('cast').onclick=testSkill;q('walk').onclick=both;
q('pause').onclick=q('stop').onclick=stopTime;
q('info').onclick=q('back').onclick=()=>toggleView('guide');q('map').onclick=q('mini').onclick=()=>toggleView('map');
q('wide').onclick=()=>document.fullscreenElement?document.exitFullscreen():document.documentElement.requestFullscreen().catch(()=>inform('Fullscreen unavailable'));
const point=(e,el)=>{const r=el.getBoundingClientRect();return [(e.clientX-r.left)*el.width/r.width,(e.clientY-r.top)*el.height/r.height]};
screen.onpointerdown=e=>{if(view!=='ground'||paused||e.button!==0)return;const [x,y]=point(e,screen);walkTo([(x+cx)/16,(y+cy)/16])};
q('chart').onclick=e=>{let [x,y]=point(e,chart);if(y>=675)return;paused=false;
 for(let [i,[n,a,b]] of sites.entries())if(hypot(a*5-x,b*5-y)<20||abs(a*5-x)<68&&abs(b*5+([0,1,4,5].includes(i)?-43:36)-y)<16){go(i);return}
 view='ground';walkTo([x/5,y/5]);updateUI()
};
document.addEventListener('keydown',e=>{
 if(e.ctrlKey||e.altKey||e.metaKey||!ready)return;
 let k=e.key.toLowerCase();if(k==='escape'){if(view!=='ground')toggleView(view);else stopTime();return}
 if(e.target.tagName==='SELECT'&&view==='map'&&k!=='m')return;
 if(['w','a','s','d','arrowdown','arrowup','arrowright','arrowleft'].includes(k)){
 e.preventDefault();if(!paused&&view==='ground')keys.add(k);return}
 if(e.repeat)return;
 const b={m:'map',g:'info',t:'time',r:'weather',p:'pause',l:'flash',v:'audio',' ':'cast',f:'wide'};
 if(b[k]){e.preventDefault();q(b[k]).click();return}
 if(+k>=1&&+k<=7){if(view==='map'){paused=false;go(+k-1)}else if(+k<4){cast(+k-1);kit=(+k)%3;updateUI()}}
});
document.addEventListener('keyup',e=>keys.delete(e.key.toLowerCase()));window.addEventListener('blur',()=>keys.clear());
function play(now){
 if(!previous||previous===-1)previous=now;
 if(!document.hidden&&!paused&&view==='ground'){
   spin+=min(.14,max(0,(now-previous)/1000));
   while(spin>=1/60){tick(1/60);spin-=1/60}
   if(!me.moving&&now-lastRender<38){}else {draw();lastRender=now}
   if(now-lastMenu>200){updateUI();lastMenu=now}
 }
 previous=now;requestAnimationFrame(play)
}
let lastMenu=0,lastRender=0;
window.loaded=Promise.all([...Object.keys(assets).map(async k=>{
 let im=new Image();im.src=assets[k];art[k]=im;await im.decode()
}),document.fonts.load('14px Ink'),document.fonts.load('14px Salt')]).then(()=>{
 q('cover').src=art.title.src;plan();paintMap();atmosphere();updateUI();q('wait').hidden=true;ready=true;draw();
 if(!window.testing)requestAnimationFrame(play)
}).catch(e=>{q('loading').textContent='Could not load the forest. Extract the full folder first.';throw e})

