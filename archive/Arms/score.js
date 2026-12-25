// A score is one staged exchange. All times are seconds, positions are 16 px per tile.
// It is intentionally seekable. No rendering result feeds back into the rules.
function score(work,b,index=0,opt={}){
 const {R}=work,{min,max,hypot,sin,cos,PI}=Math;
 const plain=!!opt.plain,multi=!!opt.multi,prime=opt.phase??0;
 if(plain)b={...b,nodes:[],slots:b.slots.map(a=>({skill:a.skill,links:[]}))};
 const state=R.check(b),focal=state.sets[index],nodes=new Set(b.nodes),slots=multi?[focal,...state.sets.filter(r=>r!==focal)]:[focal];
 const id=focal.skill.id;
 const wave=r=>['song','drum'].includes(r.skill.id),hasPair=slots.some(wave);
 const origin=[0,0],call=[-48,0],answer=[48,0];
 const foes=[[37,-9],[56,-7],[77,-6],[109,-6],[60,-43],[67,34],[107,34],[112,-44],[141,-12],[-82,-31],[-47,43],[-112,32],[17,-58],[24,56]];
 if(opt.dense)for(let y=-4;y<=4;y++)for(let x=-6;x<=7;x++){
   let p=[x*27+((y+5)*17+x*3)%11,y*22+((x+9)*9+y*7)%7];
   if(hypot(...p)>84&&foes.every(([a,c])=>hypot(a-p[0],c-p[1])>20)&&!((p[0]<-70&&p[1]<-15)))foes.push(p)
 }
 const events=[],strikes=[];
 const emit=(type,t,d,x,y,z={})=>events.push({type,t,d,x,y,...z});
 const point=(k)=>foes[k],at=(type,t,d,k,z)=>emit(type,t,d,...point(k),{k,...z});
 const hue=r=>r.f.has('lightning')?'bolt':r.f.has('cold')?'frost':r.f.has('fire')?'fire':({song:'song',sweep:'water',swarm:'honey',omen:'bone',eye:'eye',drum:'drum',jar:'water',bow:'bow',fork:'straw'})[r.skill.id]||'iron';
 const waveIndex=slots.findIndex(wave),baseTime=.54;
 let crossTime=waveIndex<0?baseTime+1.47:baseTime+waveIndex*.36+1.36;
 const tag=(k,skill,t,arc)=>{strikes.push({k,skill,t,arc})};
 const putPath=(a,z,t,d,style,col,more={})=>emit('flight',t,d,...a,{to:z,style,col,...more});
 const join=(k,h,t,style,col,d=.29)=>putPath(foes[k],foes[h],t,d,style,col);
 function push(r,k,t,dx,dy){at('shove',t,1.35,k,{dx,dy});at('dust',t+.26,.41,k,{dx,dy,col:'iron',count:8});}
 const act=(r,seq)=>{
  const skill=r.skill.id,a=k=>r.active.has(k),tal=k=>!plain&&nodes.has(k);
  const col=hue(r),isWave=wave(r),isJar=skill==='jar',isBow=skill==='bow',isSwarm=skill==='swarm',isHex=r.tags.has('hex');
  const radius=(a('widen')?1.45:a('focus')?.65:1)*(a('slow')?(skill==='altar'||isJar?.75:.78):1);
  const start=baseTime+seq*.36,orig=isWave?call:origin;
  const first=(isJar||isHex||skill==='altar')?2:0;
  let time=start+(isJar?.57:isBow?.23:isWave?1.34:isSwarm?.59:isHex?.42:0);
  const center=point(first);
  const doWet=a('rain')||isJar||tal('28')||(!plain&&state.shared.has('wet')&&(a('conduct')||a('frost')||skill==='altar'));
  const ready=prime===0||prime===4;
  if(seq===0)emit('lift',start-.48,.47,...orig,{col,heavy:a('heavy'),skill});
  if(a('blood'))emit('price',start-.19,.52,...orig,{col:'eye'});
  if(a('haste'))emit('speed',start-.31,.46,...orig,{col});
  if(a('silence')&&prime===3){emit('bank',start,1.5,...orig,{col});return}
  if(a('silence')&&ready){emit('bank',start-.53,.54,...orig,{col});at('star',time,.72,first,{col:'song',size:28})}
  const hit=(k,t,style=col,amp=1)=>{
   tag(k,skill,t,style);at('hit',t,.37,k,{col:style,size:amp,skill});
  };
  if(doWet){
   const dur=isJar?4:3;
   emit('pool',time-.14,dur,...center,{col:'water',rad:(isJar?48:41)*radius});
   if(a('rain'))emit('rain',time-.39,.71,...center,{col:'water',rad:52*radius});
  }
  if(isWave||tal('04')&&r.tags.has('impact')&&prime!==1&&prime!==3){
   const pulse=skill==='drum'?'drum':'song',t=start+(isWave?0:.12);
   const maxR=(a('slow')?112:144)*(a('widen')?1.45:a('focus')?.65:1);
   const dur=maxR/64;
   for(let j=0;j<2;j++){
    const O=j?answer:call;
    emit('front',t+j,dur,...O,{col:j?'answer':pulse,rad:maxR,drum:pulse==='drum',flip:j});
    if(isWave)for(let k=0;k<foes.length;k++){
     const [x,y]=point(k),distance=hypot(x-O[0],y-O[1]);
     if(distance<=maxR)hit(k,t+j+distance/64,j?'answer':pulse,.68)
    }
   }
   if(a('aidas'))emit('front',t+dur,dur,...call,{col:'song',rad:maxR,back:true,drum:pulse==='drum'});
   if(a('choir')){const old=[-90,31];emit('shade',t,2.1,...old,{col:'answer'});if(prime!==1)emit('front',t+.32,dur,...old,{rad:maxR,col:'answer',ghost:true})}
   if(a('ram')&&skill==='drum')push(r,0,time,47,-10);
   for(let k=0;k<foes.length;k++){
    const [x,y]=point(k),d1=hypot(x+48,y),d2=hypot(x-48,y);
    if(Math.abs(d1-d2-64)<=19.2&&max(d1,d2)<=maxR){
     let atT=t+max(d1/64,1+d2/64);
     at('knot',atT,.78,k,{col:a('confuse')?'eye':'song',double:a('darna')});
     if(a('darna'))at('star',atT,.6,k,{col:'answer',size:17});
     if(a('confuse')&&k<6)join(k,k===0?1:0,atT+.28,'feint','eye',.29);
    }
   }
   if(a('thunder')&&(prime===0||prime===3)){at('strike',t+.4,.38,10,{col:'bolt'});hit(10,t+.4,'bolt')}
  }
  if(['hammer','spear','sweep','fork'].includes(skill)){
   const size={hammer:48,spear:80,sweep:64,fork:48}[skill]*radius;
   emit('blow',start-.16,.69,0,0,{skill,col,size,heavy:a('heavy')});
   hit(0,start,col,a('heavy')?1.45:1);
   if(skill==='spear'){hit(1,start+.06);hit(2,start+.12)}
   if(skill==='sweep'){for(let k of [1,4,5,12,13])if(hypot(...point(k))<=size+10)hit(k,start+.04)}
   if(skill==='fork')for(let [k,d] of [[4,-1],[5,1]]){hit(k,start);push(r,k,start+.04,12,d*22)}
   if(skill==='sweep'||a('ram')){push(r,0,start+.05,a('ram')?57:29,-19);hit(a('ram')?7:4,start+.32,'iron')}
   if(skill==='fork'||skill==='spear')at('tines',start+.14,1.12,0,{col:'iron'})
  }
  if(skill==='altar'){
   emit('hearth',start,5,...center,{col:'fire',rad:48*radius});
   for(let j=0;j<5;j++)hit(first,time+j,'fire',.67);
  }
  if(isHex){
   const group=skill==='eye'?[first]:a('widen')?[first,7,5]:a('focus')?[first,1,3]:[first,4,6];
   for(let [j,k] of group.entries()){
    putPath([0,-14],point(k),start,.42+j*.075,skill,col,{bend:j===1?-15:8});
    at(skill,time+j*.075,1.53,k,{col});hit(k,time+j*.075,col,.6)
   }
   if(skill==='eye'&&prime!==1)for(let k of [4,6]){join(first,k,time+1.02,'thread','eye',.43);at('eye',time+1.42,.84,k,{col:'eye'})}
  }
  function paths(t,first,style,from,to){
   if(a('split')){for(let k of [4,5]){putPath(to,point(k),t,.27,'chip',col);hit(k,t+.27,col,.67)}}
   if(a('pierce')){let last=to;for(let [j,k] of (isJar?[3,8]:[1,2,3]).entries()){putPath(last,point(k),t+j*.13,.13,style,col);hit(k,t+.13*(j+1));last=point(k)}}
   if(a('chain')){join(first,4,t,style,col,.25);join(4,7,t+.25,style,col,.24);hit(4,t+.25);hit(7,t+.49)}
   if(a('return')){putPath(to,from,t+.17,.52,style,col,{back:true,bend:a('homing')?-22:0,lob:isJar?47:0});at('pin',t+.21,.96,first,{col:'iron'})}
  }
  if(isBow||isJar){
   const item=isJar?'jar':'arrow',src=[10,-13],dest=[center[0],center[1]-9];
   if(a('orbit')){
    time=start+.45;
    emit('orbit',start,2,0,0,{col,style:item,n:a('volley')?3:1});for(let j of [0,4,5])hit(j,time+(j===0?0:j===4?.65:1.26));
   }else{
    if(a('homing')){at('pin',start-.23,.74,first,{col:'eye'});time+=.13}
    putPath(src,dest,start,time-start,item,col,{bend:a('homing')?-22:0,lob:isJar?47:0});
    if(a('volley'))for(let d of [-1,1]){
     const z=[108,-13+d*34];putPath(src,z,start,.54,item,col,{lob:isJar?38:0,bend:a('homing')?d*13:0});
     hit(d===-1?7:6,start+.54,col,.8)
    }
    paths(time,first,isJar?'chip':'arrow',src,dest);hit(first,time);
   }
   if(isJar)at('dust',time,.65,first,{col:'water',count:18})
  }
  if(isSwarm){
   let count=tal('38')?2:a('hive')?5:3,life=4-Number(a('wax'))-Number(a('heir'));
   if(a('homing'))at('pin',start,.66,0,{col:'eye'});
   for(let j=0;j<count;j++){
    let t=start+.055*j,k=[0,1,4,5,2][j],end=life;
    const taken=a('tithe')&&j===0&&life>=2;
    if(taken)end=2;
    if(a('heir')&&j===1){end+=2;join(0,1,t+.84,'thread','eye');at('knot',t+.93,.43,k,{col:'honey'})}
    const dest=point(k);
    emit('bee',t,end,...dest,{col:a('wax')?'fire':col,j,k,seek:a('homing'),heir:a('heir')&&j===1});
    for(let beat=.59;beat<end;beat+=1)hit(k,t+beat,col,.43);
    if(taken)at('burst',t+end,.67,k,{rad:32,col:'answer'});
    if(a('wax'))at('burst',t+end,.59,k,{rad:21,col:'fire'});
    if(tal('48'))at('shatter',t+end,.56,k,{col:'iron',size:24});
   }
   if(tal('48')&&a('ram'))push(r,0,time,47,-10);
   if(tal('38')){
    paths(time,0,'dart',[0,-12],point(0));
    if(a('orbit'))emit('orbit',start,2,0,0,{style:'dart',col,n:a('volley')?3:1});
    if(a('volley'))for(const k of [4,5])join(0,k,time,'dart',col)
   }
  }
  if(a('heavy'))at('shatter',time,.45,first,{col:'iron',size:27});
  if(a('fracture'))at('break',time+.11,.7,first,{col:'iron'});
  const flint=a('crit')&&ready,amount=(a('shards')?(b.hero==='smith'&&b.choice===2?4:3):0)+(tal('18')&&r.tags.has('melee')?2:0)+(flint?2:0);
  if(flint)at('star',time,.43,first,{col:'honey',size:19});
  for(let n=0;n<amount;n++){
   const k=[4,6,5,7,3,13,12,1][n%8];
   const startT=time+.14+n*.017;
   join(first,k,startT,'shard','iron',.31);hit(k,startT+.31,'iron',.42);
   if(a('echo')){join(first,k,startT+.25,'copy','answer',.31);hit(k,startT+.56,'answer',.32)}
  }
  if(a('after')||tal('14')&&r.tags.has('impact')){
   const held=a('toll'),t=held?max(time+.35,crossTime):time+.6;
   if(held){at('store',time,t-time,first,{col:'honey'});at('knot',t,.56,0,{col:'honey',double:true})}
   if(['hammer','spear','fork','sweep'].includes(skill)&&!held)emit('blow',t-.13,.58,0,0,{skill,col,size:({hammer:48,sweep:64,spear:80,fork:48}[skill])*radius,repeat:true});
   else at('burst',t,.67,held?0:first,{col:held?'drum':'iron',rad:held?51:31});
   hit(held?0:first,t,col,held?1.25:.72)
  }
  if(a('conduct')){
   let last=first;
   for(let [i,k] of [4,7,6].entries()){
    const step=time+.06+.106*i;
    if(!tal('34'))at('pool',step-.26,.77,k,{col:'water',rad:12});
    join(last,k,step,'arc','bolt',.29);hit(k,step+.07,'bolt',.55);last=k
   }
  }
  if(a('charge')){
   const pop=a('release')&&prime!==1;
   at('charge',time,pop?.63:1.65,first,{col:'bolt',charged:prime===1?1:3});
   if(pop)at('burst',time+.61,.72,first,{col:'bolt',rad:48})
  }
  if(a('frost')&&doWet)at('ice',time,1,first,{col:'frost'});
  if(a('coals'))at('hearth',time+.05,2,first,{col:'fire',rad:32,minor:true});
  if(doWet&&(a('coals')||skill==='altar'||a('wax')))at('steam',time+.1,.9,first,{col:'bone'});
  for(const [key,shape,c] of [['mark','pin','eye'],['bleed','bleed','eye'],['skewer','tines','iron'],['plague','poison','moss'],['slow','slow','water']]){
   if(a(key))at(shape,time,1.38,first,{col:c,extra:key==='skewer'})
  }
  if(a('mark'))at('pin',time+.04,1.21,4,{col:'eye'});
  if(a('wake')&&prime!==1)at('burst',time+.98,.74,first,{rad:44,col:'answer'});
  if(isSwarm||skill==='eye')at('poison',time+.17,.89,first,{col:'moss',low:true});
  if(a('rain')||a('bolt')||a('frost'))at('dust',time,.43,first,{col,count:7})
 };
 slots.forEach(act);
 let end=Math.max(2.42,...events.map(e=>e.t+e.d))+.22;
 return {b,id,index,events:events.sort((a,b)=>a.t-b.t),strikes,foes,state,focal,end,hasPair,waveIndex,baseTime,call,answer,prime,slots}
}
if(typeof module!=='undefined')module.exports=score;

