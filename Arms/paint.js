// Immediate-mode pixel compositor. Unit positions are foot anchors. Render order is
// ground, bodies, held objects, live effects, then any foreground weather.
function painter(canvas,art,atlas){
 const g=canvas.getContext('2d',{willReadFrequently:false}),{PI,sin,cos,min,max,hypot,floor,round,abs,pow,atan2}=Math,T=2*PI;
 const clamp=x=>max(0,min(1,x)),ease=x=>1-(1-clamp(x))**3,lerp=(x,y,n)=>x+(y-x)*n;
 const rnd=n=>{let v=sin(n*27.328+1.79)*5283.96;return v-floor(v)};
 const hues={iron:['#ffdd9c','#be7141','#754032'],bolt:['#e4faff','#7ccde7','#577fb4'],frost:['#eefced','#8dc4cd','#476e84'],song:['#ffe9b2','#e1b06f','#a9452d'],answer:['#cdffdf','#88c8b7','#427276'],honey:['#ffdc77','#e8a237','#784327'],fire:['#ffc065','#c75629','#752e21'],water:['#a4dde1','#679bb0','#405a6b'],eye:['#ffb998','#cb5041','#791e31'],drum:['#f5dab2','#b58d5d','#a05e42'],bone:['#f4edce','#b4b1a0','#736576'],bow:['#f5dfa4','#b6c693','#6b7b51'],straw:['#ffdc90','#c09454','#80502c'],moss:['#ccdf87','#94a34c','#556433']};
 const cream='#fff2ca',black='#141017',red='#bc4531';
 function rect(x,y,w,h,c){g.fillStyle=c;g.fillRect(round(x),round(y),max(1,round(w)),max(1,round(h)))}
 const dot=(x,y,c,r=1)=>rect(x-r/2,y-r/2,r,r,c);
 function line(x,y,X,Y,c,w=1){g.strokeStyle=c;g.lineWidth=w;g.beginPath();g.moveTo(x,y);g.lineTo(X,Y);g.stroke()}
 function path(pts,c,w=1,fill=false){g.beginPath();for(let [x,y] of pts)g.lineTo(x,y);
  if(fill){g.fillStyle=c;g.fill()}else{g.strokeStyle=c;g.lineWidth=w;g.stroke()}}
 function ell(x,y,rx,ry,c,w=1,fill=false,a=0,b=T){
  g.beginPath();g.ellipse(x,y,max(.05,rx),max(.05,ry),0,a,b);
  if(fill){g.fillStyle=c;g.fill()}else{g.lineWidth=w;g.strokeStyle=c;g.stroke()}
 }
 const disk=(x,y,rx,ry,c)=>ell(x,y,rx,ry,c,1,true);
 function alpha(v,fn){if(v<=0)return;g.save();g.globalAlpha*=clamp(v);fn();g.restore()}
 const spots=new Map();
 function glow(x,y,w,h,c,v=.3){
  if(v<=0)return;
  if(!spots.has(c)){
   let s=document.createElement('canvas');s.width=s.height=96;let z=s.getContext('2d'),f=z.createRadialGradient(48,48,1,48,48,48);f.addColorStop(0,c);f.addColorStop(.38,c+'62');f.addColorStop(1,c+'00');z.fillStyle=f;z.fillRect(0,0,96,96);spots.set(c,s)
  }
  g.save();g.globalAlpha*=clamp(v);g.globalCompositeOperation='screen';g.drawImage(spots.get(c),x-w,y-h,w*2,h*2);g.restore()
 }
 function diamond(x,y,r,c,w=1){path([[x,y-r],[x+r,y],[x,y+r],[x-r,y],[x,y-r]],c,w)}
 function star(x,y,r,c){
  path([[x-r,y],[x-1,y-1],[x,y-r*1.35],[x+1,y-1],[x+r,y],[x+1,y+1],[x,y+r*1.35],[x-1,y+1]],c,0,true)
 }
 function fracture(x,y,u,v,col,seed,w=1.35){
  let dx=u-x,dy=v-y,len=hypot(dx,dy),n=max(4,Math.ceil(len/6)),pts=[[x,y]];
  for(let i=1;i<n;i++){
   let f=i/n,h=(rnd(i+seed*3)-.5)*min(15,len*.25);
   let X=round(x+f*dx-dy*h/(len||1)),Y=round(y+f*dy+dx*h/(len||1));pts.push([X,Y]);
   if(i%4===2)line(X,Y,X+6*sin(8*i+seed),Y+9*cos(seed+i),col[1],.75)
  }
  pts.push([u,v]);path(pts,col[2]+'90',w+3.3);path(pts,col[1],w+1);path(pts,col[0],w)
 }
 function gear(id,x,y,theta,sz){
  const m=atlas.weapons[id];g.save();g.translate(round(x),round(y));g.rotate(theta-m.angle*PI/180);g.scale(sz,sz);g.drawImage(art.weapons,...m.rect,-m.grip[0],-m.grip[1],32,32);g.restore()
 }
 function dust(x,y,n,u,h,rg=1,seed=5){
  alpha(1-u,()=>{
   for(let j=0;j<n;j++){
    const a=6.28*rnd(j+seed),sp=(7+20*rnd(j+31))*rg,z=(6+19*rnd(j+93))*rg,dx=sp*cos(a),dy=sp*sin(a)*.56,px=x+dx*ease(u),py=y+dy*ease(u)-4*z*u*(1-u);
    if(j%3===0)line(px,py,px-dx*(1-u)*.13,py-(dy-2*z*(1-2*u))*.12,h[j%2],1.2);
    else rect(px,py,j%2+1,1+j%2,h[j%3])
   }
  })
 }
 function flame(x,y,h,t,n=0){
  glow(x,y-h*.33,h*1.2,h,'#eb662a',.26);
  for(let j=0;j<13;j++){const v=(j*.374+t*1.66+n*.67)%1;
   let px=x+cos(78*j)*h*.29*(1-v)+v*3*sin(j+t*4),py=y-v*h*(.64+rnd(j+1)*.52);
   rect(px,py,1+2*(1-v),2.1,hues.fire[v<.24?0:v<.7?1:2])}
 }
 function glint(x,y,h,r,a){
  for(let i=0;i<5;i++){let b=a+i*1.257;
    line(x+cos(b)*r*.36,y+sin(b)*r*.36,x+cos(b)*r,y+sin(b)*r,h[i%2],1)}
 }
 function front(r,u,a,h,e){
  const fade=clamp((1-u)*6)*clamp(u*15)*(e.ghost?.39:e.back?.68:1);
  alpha(fade,()=>{
   const p=1,q=e.drum?8:16;
   ell(0,0,r,r,h[2]+'99',3.3);
   ell(0,0,r,r,h[0]+'dd',1.25);
   ell(0,0,r-4,r-4,h[1]+'a2',.95);
   if(e.drum)ell(0,0,r+2,r+2,h[1],1.3);
   for(let i=0;i<q;i++){
    let f=(i+.5)*T/q+(e.drum?0:(e.flip?-1:1)*.12*a);
    const x=r*cos(f),y=r*sin(f);
    if(r>26){
     g.save();g.translate(x,y);g.rotate(f);
     if(e.drum){rect(-6,-2,7,5,h[2]);rect(-3,-1,5,2,h[0])}
     else{diamond(-2,0,i%2?2:4,h[1]);dot(-2,0,i%2?h[0]:red,2);
     if(i%4===0)path([[-2,-10],[2,-7],[-2,-4],[-6,-7],[-2,-10]],h[0],.85)}
     g.restore()
    }
    const a0=f+.055;
    if(i%2===0)ell(0,0,r+2,r+2,h[1]+'aa',1,false,a0,a0+.10);
    if(i%4===0)glow(x,y,11,11,h[1],.22)
   }
  })
 }
 function proj(e,u,a,h){
  const [dx,dy]=[e.to[0]-e.x,e.to[1]-e.y],angle=atan2(dy,dx);
  if(e.style==='arc'){
   alpha(min(1,(1-u)*2),()=>fracture(0,-10,dx,dy-10,h,floor(a*18)+dx,1.05));return
  }
  function pos(v){return [dx*v,dy*v+(e.bend||0)*sin(PI*v)-4*(e.lob||0)*v*(1-v)]}
  const [x,y]=pos(u),[px,py]=pos(max(0,u-.04)),bearing=atan2(y-py,x-px);
  if(['thread','eye','omen','feint'].includes(e.style)){
   const pts=[];
   for(let j=0;j<=16;j++){let v=u*j/16;pts.push([dx*v,dy*v-25*sin(v*PI)+sin(v*18)*3])}
   path(pts,h[1],1.15);let end=pts.at(-1);diamond(...end,3,h[0]);return
  }
  for(let j=0;j<6;j++){
   let w=max(0,u-j*.065),k=max(0,w-.065);
   alpha((1-j/6)*.65,()=>line(...pos(w),...pos(k),h[1],1+j*.16))
  }
  if(e.style==='jar'){gear('jar',x,y,u*5.4,.51);return}
  g.save();g.translate(x,y);g.rotate(bearing);
  if(e.style==='arrow'){
   line(-18,1,3,1,black,1.8);line(-18,0,3,0,h[0],1.5);
   path([[0,-2],[6,0],[0,2]],h[1],0,true);
   line(-13,0,-18,2,red,2);line(-13,0,-18,-2,cream,2)
  }else{
   path([[-7,-1],[0,-3],[4,0],[-4,3]],e.style==='copy'?h[1]:'#938e84',1,true);
   line(-4,-2,3,0,h[0],1.4)
  }
  g.restore()
 }
 function effect(e,t){
  const a=t-e.t;if(a<0||a>=e.d)return;
  const u=a/e.d,z=ease(u),h=hues[e.col]||hues.iron,F=clamp((1-u)*5),r=e.rad||32;
  g.save();g.translate(e.x,e.y);
  switch(e.type){
   case 'front':front(e.back?r*(1-u):r*u,u,a,h,e);break;
   case 'flight':proj(e,u,a,h);break;
   case 'orbit':
    ell(0,0,48,48,h[2]+'bf');for(let j=0;j<e.n;j++){let s=u*T+j*T/e.n;
     ell(0,0,48,48,h[1],1,false,s-.55,s);
     if(e.style==='jar')gear('jar',48*cos(s),48*sin(s),s,.4);
     else{g.save();g.translate(48*cos(s),48*sin(s));g.rotate(s+PI/2);line(-9,0,5,0,h[0],2);dot(6,0,h[1],3);g.restore()}
    }break;
   case 'pool':alpha(F,()=>{
     let R=r*ease(a*4);disk(0,0,R,R*.88,'#336c8163');ell(0,0,R,R*.88,'#7db7bb80',.9);
     for(let i=0;i<18;i++){const j=(a*1.2+i*.26)%1;let x=R*.78*cos(i*9)*rnd(i),y=R*.65*sin(i*9);
      alpha((1-j)*.76,()=>ell(x,y,1+j*8,1+j*2,h[0],1,false,.24,2.77))}
    });break;
   case 'rain':
    for(let i=1;i<34;i++){let j=(rnd(i+22)+u*1.7)%1,x=sin(i*4)*r*rnd(i)+10*(1-j),y=cos(i*4)*r*.65-66*(1-j);
     alpha(F*.84,()=>line(x,y,x-1.6,y+8,h[i%2]))}break;
   case 'blow':{
     const repeat=e.repeat,metal=e.col==='frost'||e.col==='bolt',wide=e.skill==='hammer'||e.skill==='sweep';
     let R=e.size,B=e.skill==='sweep'?1.396:.873,f=clamp((a-.16)*2.1);
     alpha((repeat?.62:1)*(1-f),()=>{
      if(wide){
       let tip=-B+2*B*ease(a/.23);
       if(a<.29){
        for(let i=0;i<10;i++)ell(0,0,R-i*1.6,(R-i*1.6)*.82,h[i<2?0:1]+(i<2?'df':'36'),1.8,false,max(-B,tip-1.58),tip+.001)
       }
       if(a>.14){
        let size=R*(.83+.18*ease(f));
        ell(0,0,size,size*.87,h[1]+'bf',1.4,false,-B,B);
        for(let j=0;j<9;j++){
         const q=-B+j*B/4,x=size*cos(q),y=size*.87*sin(q);
         if(e.skill==='hammer'){
          let pts=[[18,-3],[x*.5+sin(j)*3,y*.28],[x*.65,y*.5+cos(j*32)*6],[x*.86-4,y*.72],[x,y]];
          path(pts,'#1c1919',2.2);path(pts,h[1]+'a7',.8)
         }else {ell(x,y,5+f*4,2+f*2,h[0],1,false,.38,2.76)}
         rect(x+cos(q)*f*16,y+sin(q)*f*16-7*sin(PI*f),2,1.5,h[j%2])
        }
       }
      } else {
       let reach=R*ease(a*4.75);
       for(let s of e.skill==='fork'?[-1,1]:[0]){
        let y=5*s-8;
        line(6,y,reach,y,h[1]+'79',4);line(9,y,reach,y,h[0],1.35);
        path([[reach-8,y-3],[reach+4,y],[reach-8,y+3]],h[0],1.2)
       }
      }
      if(metal&&a>.14)fracture(10,-6,R,-6,h,8+round(12*f),1.1)
     });break}
   case 'lift':alpha(sin(u*PI)*.5,()=>{glow(7,-14,18,17,h[1],.49);if(e.heavy)ell(0,0,20-u*10,8-u*3,h[1],1.5,false,0,PI)});break;
   case 'hit':
    {const r=e.size;alpha(1-u,()=>{
     glow(0,-10,18*r,17*r,h[1],.59);glint(0,-10,h,(6+9*u)*r,1+e.k);
     if(u<.36)star(0,-10,7*r*(1-u),h[0])
    });dust(0,-6,5,u,h,r*.53,e.k+1);break}
   case 'dust':dust(e.dx||0,e.dy||0,e.count,u,h,1,8);break;
   case 'shatter':case 'break':
    if(e.type==='break')for(let j=0;j<5;j++){
     let x=cos(2*j)*19*z,y=sin(j*3)*6-12-17*sin(u*PI)+u*11;
     alpha(F,()=>{g.save();g.translate(x,y);g.rotate(j+u*6);rect(-2,-3,4,6,'#424554');rect(-2,-3,4,1,'#dcdac3');dot(1,0,'#a79c8f');g.restore()})
    }
    else alpha(1-u,()=>ell(0,0,26*z,15*z,h[0],1.5));
    dust(0,-6,14,u,h,.9);break;
   case 'strike':
    alpha(F,()=>{fracture(5,-125,0,-7,h,floor(a*14),2);glow(0,-10,35,32,h[1],.4)});
    break;
   case 'knot':
    alpha(F,()=>{glow(0,-13,22,22,h[1],.39);diamond(0,-13,6+7*z,h[0],1.3);diamond(0,-13,3+6*z,red,2);
     if(e.double)for(let y of [-20,20])diamond(0,y-13,4,h[0]);star(0,-13,6,h[0])});break;
   case 'star':alpha(1-u,()=>{star(0,-11,e.size*(1-u),h[0]);diamond(0,-11,19*z,h[1])});break;
   case 'burst':
    alpha((1-u)**.75,()=>{
     glow(0,-5,r,r,h[1],.42);ell(0,0,r*z,r*.93*z,h[1],1.75);
     for(let j=0;j<8;j++){
      const q=T*j/8,x=cos(q)*r*z,y=sin(q)*r*z*.93;
      if(e.col==='bolt')fracture(0,-7,x,y,h,j*4+floor(13*u),1);
      else if(e.col==='fire')flame(x,y,15*(1-u),a,j);
      else diamond(x,y,3,h[0])
     }
    });break;
   case 'hearth':
    alpha(F,()=>{
     disk(0,0,r,r*.75,'#53281677');glow(0,-2,r*1.24,r,h[1],.26);
     const pt=(a%1);
     alpha(.72-.65*pt,()=>ell(0,0,r*(.5+.5*pt),r*.75*(.5+.5*pt),h[1],1.3));
     for(let j=0;j<22;j++){
      let q=T*j/22,x=r*cos(q),y=.75*r*sin(q);
      if(!e.minor){rect(x-3,y-2,7,5,'#27222a');rect(x-3,y-2,5,2,j%2?'#9e7651':'#6d6055')}
      if(j%2===0)flame(x*.78,y*.78,6+8*rnd(j),t,3*j);
      else dot(x*.6,y*.6-23*((t+j*.37)%1),h[j%2])
     }
     flame(0,0,21,a);
    });break;
   case 'bee':{
    const j=e.j,k=clamp(a/(e.seek?.76:.59));
    let x=(-e.x+4)*(1-k)+12*cos(5*a+j*2),y=(-e.y-12)*(1-k)-k*16+sin(7*a+j*2)*8-sin(k*PI)*(12+j*4);
    if(e.heir&&a>.9){x+=30*ease(a-.9);y-=29*ease(a-.9)}
    for(let i=0;i<4;i++)alpha(.65-i*.12,()=>dot(x-i*2.7,y+sin(i+a*9)*2,h[0],1));
    glow(x,y,9,7,h[1],.27);rect(x-3,y-1,7,4,black);rect(x-2,y,4,2,h[0]);rect(x,y,1,2,black);
    rect(x-2,y-(floor(18*t+j)%2?3:1),3,2,'#efe8c9');dot(x+3,y,h[0]);break}
   case 'eye':case 'omen':case 'pin':
    alpha(F,()=>{
     const y=-32+sin(t*4)*1.6;
     if(e.type==='eye'){
      glow(0,y,16,11,red,.41);
      const H=7*min(1,a*8);
      path([[-13,y],[-5,y-H],[4,y-H],[13,y],[5,y+H],[-5,y+H],[-13,y]],black,0,true);
      path([[-13,y],[-5,y-H],[4,y-H],[13,y],[5,y+H],[-5,y+H],[-13,y]],h[1],1.55);
      diamond(0,y,4,h[0]);dot(0,y,h[0],2)
     }else if(e.type==='omen'){
      for(let j=-1;j<2;j++){line(j*4,y,j*9,y-9,h[0],2.65);dot(j*8,y-7,red,2)}
      diamond(0,y+3,4,red,1.4)
     }else{diamond(0,y,5,h[0]);line(-4,y-4,5,y+5,red,2);line(-4,y+4,5,y-5,red,2)}
    });break;
   case 'ice':alpha(F,()=>{disk(0,0,14,5,'#93b7c956');
    for(let j=0;j<6;j++){let x=j*4-10;
     let y=-ease(a*6)*(9+15*rnd(j+4));path([[x-3,1],[x-2,y*.45],[x+sin(j)*4,y],[x+3,-2]],h[j%2+1]+'aa',1,true);line(x-2,-1,x+sin(j)*4,y,h[0],1)}
   });break;
   case 'steam':for(let i=0;i<6;i++)alpha(.43*(1-u),()=>glow(sin(i)*14,-5-(22+4*i)*u,16,17,'#cee0d9',.83));break;
   case 'charge':
    for(let j=0;j<e.charged;j++)if(a>=.11*j)alpha(F,()=>{diamond(j*6-6,-30,3,h[0]);dot(j*6-6,-30,h[1],2)});break;
   case 'pinning':break;
   case 'bleed':case 'poison':
    for(let j=0;j<(e.low?3:6);j++){
     let v=(a*1.75+j*.47)%1;let x=sin(j*3.9)*10;
     alpha((1-v)*F,()=>e.type==='poison'?ell(x,-2-19*v,2,2,h[0]):line(x, -10+v*13,x-2,-6+v*13,h[1],1.8))
    }break;
   case 'tines':for(let j of e.extra?[-5,0,5]:[0])alpha(F,()=>{line(j-5,-19,j+1,-8,h[1],2);dot(j-6,-20,h[0],2)});break;
   case 'slow':alpha(.9*F,()=>{for(let j=0;j<3;j++)ell(0,-2*j,10+j,3+j,h[0],1,false,t*3+j,t*3+j+4)});break;
   case 'bank':case 'store':alpha(F,()=>{let y=e.type==='bank'?-39:-28;diamond(0,y,7,h[1]);diamond(0,y,4,h[0]);line(-3,y,3,y,h[0]);glow(0,y,11,12,h[1],.35)});break;
   case 'price':case 'speed':
    alpha(1-u,()=>{for(let j=-1;j<=1;j++){
     if(e.type==='speed')path([[-16,-12+j*6],[-7-6*u,-12+j*6]],h[0],1.6);
     else {let x=j*9*(1-u);let y=-16+sin(u*PI)*9;line(x,y,x-j*2,y+5,h[1],2)}
    }});break;
   case 'shade':alpha(F*.58,()=>{disk(0,-15,6,12,'#405654');ell(0,-21,5,6,h[0]);diamond(0,-12,7,h[1]);ell(0,0,10,3,h[1])});break
  }
  g.restore()
 }

 function figure(scene,t){
  const {id,b,hasPair}=scene,age=t-scene.baseTime;
  const wave=['drum','song'].includes(id),move=hasPair&&wave?clamp(age):0;
  let x=wave?lerp(-48,48,move):0,y=0;
  const phase=wave&&age>.53?age-1:age,melee=['spear','sweep','fork','hammer'].includes(id),attack=phase<.31&&phase>-.43;
  const n=phase<-.4?0:phase<-.125?1:phase<.1?2:phase<.28?3:phase<.52?4:0;
  const hero=atlas.actors[b.hero],grip=hero.hand[n];
  g.save();g.translate(round(x),y);
  glow(0,-12,24,28,'#f8ca75',.13);disk(0,0,10,3,'#15141cbb');ell(0,0,10,3,'#ffecbc',.96);
  if(id==='song'&&b.hero==='singer'){
   const f=floor(t*9)%8,row=move>0&&move<1?1:phase<.52?2:0;
   g.save();g.scale(-1,1);g.drawImage(art.vaidilute,f*56,row*48,56,48,-31,-46,62,53);g.restore()
  }else{
   const handX=grip[0]-20,handY=grip[1]-36;
   const heft=clamp((phase+.17)/.235),relax=ease((phase-.1)/.32);
   g.drawImage(art.actors,n*40,hero.row*40,40,40,-20,-36,40,40);
   let theta={hammer:-.92,sweep:-.86,fork:-.75,spear:-.68,bow:-.78,eye:-.72}[id]||0;
   if(melee&&attack){
    const from=id==='hammer'?-2.01:id==='sweep'?-1.35:-.32,to=id==='hammer'?.36:id==='sweep'?1.26:-.06;
    theta=lerp(lerp(from,to,heft*heft*(3-2*heft)),theta,relax)
   }
   if(id!=='song'&&!(id==='jar'&&age>=0&&age<1.6)&&!(id==='omen'&&age>=0&&age<1.5)){
    let scale={swarm:.54,eye:.59,drum:.6,altar:.53,jar:.49,omen:.45,hammer:.91,spear:1.32,sweep:1.17,bow:.73,fork:1.16}[id];
    if(id==='swarm')gear(id,-7,-13,0,scale);
    else gear(id,handX,handY,theta,scale);
    rect(handX-1,handY-1,3,3,'#c7794e');dot(handX,handY-1,cream)
   }
  }
  g.restore()
 }
 function paint(scene,t,opts={}){
  const {foes,strikes,events}=scene,stage=opts.stage||0;
  g.setTransform(1,0,0,1,0,0);g.imageSmoothingEnabled=false;g.clearRect(0,0,canvas.width,canvas.height);
  const camera=opts.camera||1;
  if(opts.center)g.translate(canvas.width/2,canvas.height/2);
  else g.translate(round(canvas.width*.421875),round(canvas.height*.55));
  g.scale(camera,camera);
  const mode=opts.layer||'full',full=mode==='full',onlyCast=mode==='cast';
  if(full){
   g.drawImage(art['set'+stage],-270,-198);
   if(stage===0||stage===3)flame(8,-23,10,t);
   if(stage===2){flame(-21,-37,14,t);flame(16,23,9,t)}
   for(let j=0;j<21;j++)alpha(.28+.1*sin(t*4+j),()=>dot(-241+(j*71+t*7)%540,-145+(j*119+t*4)%310,j%2?'#aa8549':cream));
  }
  const live=events.filter(e=>t>=e.t&&t<e.t+e.d);
  for(let e of live)if(['pool','hearth','lift','slow'].includes(e.type))effect(e,t);
  if(full)for(let [k,[x,y]] of foes.entries()){
   const mv=live.find(e=>e.type==='shove'&&e.k===k);
   if(mv){let q=ease((t-mv.t)/.33)*clamp((mv.t+mv.d-t)*3);x+=mv.dx*q;y+=mv.dy*q}
   const impact=strikes.findLast(h=>h.k===k&&t>=h.t&&t-h.t<.26);
   if(impact)x+=4*sin((t-impact.t)*PI/.26);
   const v=[3,0,1,0,2,1,4,0,3,1,2,0,0,1][k%14];x=round(x);y=round(y);
   g.save();g.translate(x,y);
   if(stage===3&&k%3===0)glow(0,-14,22,25,'#98c2ca',.13);
   if(x<0)g.scale(-1,1);
   disk(0,0,9,3,'#090d0fc0');
   if(impact)g.rotate(.15*(1-(t-impact.t)/.26));
   g.drawImage(art.units,stage===3&&k%3===0?(k%4)*40:v*40,stage===3&&k%3===0?80:k%2*40,40,40,-20,-36+(sin(t*3+k)>.8?1:0),40,40);
   g.restore()
  }
  if(full||onlyCast)figure(scene,t);
  for(const e of live)if(!['pool','hearth','lift','slow'].includes(e.type))effect(e,t);
  if(full&&stage===1)alpha(.34,()=>{for(let j=0;j<254;j++){
   let x=(rnd(j)*720+700-(t*57)%700)%700-270,y=(rnd(j+2)*460+t*235)%460-232;
   line(x,y,x-1,y+5,'#abc8d5',.7)
  }});
  g.setTransform(1,0,0,1,0,0)
 }
 return paint
}

